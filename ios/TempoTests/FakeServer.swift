import Foundation
import TempoAPI

@MainActor
final class FakeServer: SyncAPI {
    var savedSettings = AccountSettings()
    var savedTags: [SessionTag] = []
    var isOffline = false
    var failure: (any Error)?
    var beforePull: () -> Void = {}
    var beforeSave: () -> Void = {}
    private(set) var pullCount = 0
    private(set) var saveCount = 0
    private(set) var pushCount = 0
    private var versions: [String] = []

    func write(_ tag: SessionTag) {
        if let current = savedTags.first(where: { $0.id == tag.id }), current.updatedAt > tag.updatedAt {
            return
        }
        savedTags.removeAll { $0.id == tag.id }
        savedTags.append(tag)
        versions.append(tag.id)
    }

    func settings() async throws -> AccountSettings {
        try reach()
        return savedSettings
    }

    func save(_ settings: AccountSettings) async throws -> AccountSettings {
        try reach()
        saveCount += 1
        beforeSave()
        if settings.updatedAt >= savedSettings.updatedAt {
            savedSettings = settings
        }
        return savedSettings
    }

    func tagChanges(since cursor: String?) async throws -> TagChanges {
        try reach()
        pullCount += 1
        beforePull()
        let changed = Set(versions.dropFirst(cursor.flatMap(Int.init) ?? 0))
        return TagChanges(cursor: String(versions.count), tags: savedTags.filter { changed.contains($0.id) })
    }

    func push(_ tags: [SessionTag]) async throws {
        try reach()
        pushCount += 1
        tags.forEach(write)
    }

    private func reach() throws {
        if let failure {
            throw failure
        }
        if isOffline {
            throw URLError(.notConnectedToInternet)
        }
    }
}
