import Foundation
import Observation
import SwiftData
import TempoAPI

@Observable
final class SyncStore {
    private static let settingsKey = "settings"
    private static let cursorKey = "cursor"
    private static let selectedTagKey = "selectedTag"
    private static let tagPrefix = "tag/"

    private(set) var settings = AccountSettings()
    private(set) var tags: [SessionTag] = []
    private(set) var hasPulledTags = false
    private(set) var editCount = 0
    private var selectedTagID: SessionTag.ID?

    @ObservationIgnored private let container: ModelContainer
    @ObservationIgnored private let api: any SyncAPI
    @ObservationIgnored private let now: () -> Date
    @ObservationIgnored private var isSyncing = false
    @ObservationIgnored private var shouldSyncAgain = false

    var selectedTag: SessionTag? {
        tags.first { $0.id == selectedTagID }
    }

    var selectedTagChoice: SessionTag.ID? {
        get { selectedTag?.id }
        set { selectTag(newValue) }
    }

    var timerSettings: TimerSettings {
        selectedTag?.preset ?? settings.timer
    }

    private var context: ModelContext { container.mainContext }

    init(container: ModelContainer, api: any SyncAPI, now: @escaping () -> Date = Date.init) throws {
        self.container = container
        self.api = api
        self.now = now
        try reload()
    }

    subscript<Value>(setting keyPath: WritableKeyPath<AccountSettings, Value>) -> Value {
        get { settings[keyPath: keyPath] }
        set { changeSettings { $0[keyPath: keyPath] = newValue } }
    }

    func changeSettings(_ change: (inout AccountSettings) -> Void) {
        var changed = settings
        change(&changed)
        guard changed != settings else {
            return
        }
        changed.updatedAt = editTime(after: settings.updatedAt)
        edit { try write(changed, to: Self.settingsKey, isPending: true) }
    }

    func addTag(_ draft: TagDraft) {
        let tag = SessionTag(
            id: UUID().uuidString.lowercased(),
            title: draft.title,
            color: draft.color,
            order: (tags.last?.order ?? -1) + 1,
            preset: draft.preset,
            updatedAt: editTime(after: 0)
        )
        edit { try write(tag, to: Self.tagPrefix + tag.id, isPending: true) }
    }

    func editTag(_ id: SessionTag.ID, _ draft: TagDraft) {
        change(tags.filter { $0.id == id }) { tag in
            tag.title = draft.title
            tag.color = draft.color
            tag.preset = draft.preset
        }
    }

    func deleteTag(_ id: SessionTag.ID) {
        change(tags.filter { $0.id == id }) { $0.isDeleted = true }
    }

    func moveTags(from source: IndexSet, to destination: Int) {
        var moved = tags
        moved.move(fromOffsets: source, toOffset: destination)
        let orders = Dictionary(uniqueKeysWithValues: moved.enumerated().map { ($1.id, $0) })
        change(tags.filter { orders[$0.id] != $0.order }) { $0.order = orders[$0.id] ?? $0.order }
    }

    func selectTag(_ id: SessionTag.ID?) {
        persist { try write(id, to: Self.selectedTagKey, isPending: false) }
    }

    func sync() async throws {
        guard !isSyncing else {
            shouldSyncAgain = true
            return
        }
        isSyncing = true
        defer { isSyncing = false }
        repeat {
            shouldSyncAgain = false
            try await syncSettings()
            try await syncTags()
        } while shouldSyncAgain
    }

    private func syncSettings() async throws {
        let received: AccountSettings
        if let sent = try pending(AccountSettings.self, with: Self.settingsKey).first {
            received = try await api.save(sent)
            try markSent(sent, at: Self.settingsKey, updatedAt: \.updatedAt)
        } else {
            received = try await api.settings()
        }
        try merge(received, into: Self.settingsKey, updatedAt: \.updatedAt)
        try commit()
    }

    private func syncTags() async throws {
        let sent = try pending(SessionTag.self, with: Self.tagPrefix)
        if !sent.isEmpty {
            try await api.push(sent)
            for tag in sent {
                try markSent(tag, at: Self.tagPrefix + tag.id, updatedAt: \.updatedAt)
            }
            try commit()
        }
        let changes = try await api.tagChanges(since: try value(String.self, at: Self.cursorKey))
        for tag in changes.tags {
            try merge(tag, into: Self.tagPrefix + tag.id, updatedAt: \.updatedAt)
        }
        try write(changes.cursor, to: Self.cursorKey, isPending: false)
        try commit()
    }

    private func change(_ changing: [SessionTag], _ change: (inout SessionTag) -> Void) {
        guard !changing.isEmpty else {
            return
        }
        edit {
            for var tag in changing {
                change(&tag)
                tag.updatedAt = editTime(after: tag.updatedAt)
                try write(tag, to: Self.tagPrefix + tag.id, isPending: true)
            }
        }
    }

    private func editTime(after previous: Int64) -> Int64 {
        max(Int64(now().timeIntervalSince1970 * 1_000), previous + 1)
    }

    private func edit(_ writes: () throws -> Void) {
        persist(writes)
        editCount += 1
    }

    private func persist(_ writes: () throws -> Void) {
        do {
            try writes()
            try commit()
        } catch {
            fatalError("Tempo can't write its local store: \(error)")
        }
    }

    private func markSent<Value: Codable>(
        _ sent: Value, at key: String, updatedAt: KeyPath<Value, Int64>
    ) throws {
        guard let record = try record(at: key) else {
            return
        }
        let current = try JSONDecoder().decode(Value.self, from: record.value)
        if current[keyPath: updatedAt] == sent[keyPath: updatedAt] {
            record.isPending = false
        }
    }

    private func merge<Value: Codable>(
        _ received: Value, into key: String, updatedAt: KeyPath<Value, Int64>
    ) throws {
        if let record = try record(at: key), record.isPending {
            let current = try JSONDecoder().decode(Value.self, from: record.value)
            guard current[keyPath: updatedAt] < received[keyPath: updatedAt] else {
                return
            }
        }
        try write(received, to: key, isPending: false)
    }

    private func commit() throws {
        try context.save()
        try reload()
    }

    private func reload() throws {
        settings = try value(AccountSettings.self, at: Self.settingsKey) ?? AccountSettings()
        selectedTagID = try value(String?.self, at: Self.selectedTagKey) ?? nil
        let stored = try records(with: Self.tagPrefix).map { try JSONDecoder().decode(SessionTag.self, from: $0.value) }
        hasPulledTags = !stored.isEmpty
        tags = stored.filter { !$0.isDeleted }.sorted { ($0.order, $0.id) < ($1.order, $1.id) }
    }

    private func pending<Value: Decodable>(_ type: Value.Type, with prefix: String) throws -> [Value] {
        try records(with: prefix).filter(\.isPending).map { try JSONDecoder().decode(type, from: $0.value) }
    }

    private func value<Value: Decodable>(_ type: Value.Type, at key: String) throws -> Value? {
        try record(at: key).map { try JSONDecoder().decode(type, from: $0.value) }
    }

    private func write(_ value: some Encodable, to key: String, isPending: Bool) throws {
        let data = try JSONEncoder().encode(value)
        if let record = try record(at: key) {
            record.value = data
            record.isPending = isPending
        } else {
            context.insert(StoredRecord(key: key, value: data, isPending: isPending))
        }
    }

    private func record(at key: String) throws -> StoredRecord? {
        try context.fetch(FetchDescriptor<StoredRecord>(predicate: #Predicate { $0.key == key })).first
    }

    private func records(with prefix: String) throws -> [StoredRecord] {
        try context.fetch(FetchDescriptor<StoredRecord>(predicate: #Predicate { $0.key.starts(with: prefix) }))
    }
}
