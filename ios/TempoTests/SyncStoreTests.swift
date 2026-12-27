import Foundation
import SwiftData
import TempoAPI
import Testing

@testable import Tempo

@MainActor
struct SyncStoreTests {
    private static let reading = TagDraft(title: "Reading", color: "#43A047")

    private let server = FakeServer()
    private let container: ModelContainer
    private let clock = TestClock()

    init() throws {
        container = try ModelContainer(
            for: StoredRecord.self,
            configurations: ModelConfiguration(isStoredInMemoryOnly: true)
        )
    }

    private func open() throws -> SyncStore {
        try SyncStore(container: container, api: server) { [clock] in clock.now }
    }

    private func tag(_ id: String, order: Int = 0, updatedAt: Int64 = 0) -> SessionTag {
        SessionTag(id: id, title: id, color: "#1E88E5", order: order, updatedAt: updatedAt)
    }

    @Test func `Starts with the default settings and no tags`() throws {
        let store = try open()

        #expect(store.settings == AccountSettings())
        #expect(store.tags.isEmpty)
        #expect(store.selectedTag == nil)
    }

    @Test func `Pulls settings and tags, in order`() async throws {
        server.savedSettings = AccountSettings(timer: TimerSettings(sessionMinutes: 50), updatedAt: 5)
        server.write(tag("Personal", order: 1))
        server.write(tag("Work", order: 0))
        let store = try open()

        try await store.sync()

        #expect(store.settings.timer.sessionMinutes == 50)
        #expect(store.tags.map(\.title) == ["Work", "Personal"])
    }

    @Test func `Keeps an offline edit across a relaunch and sends it later`() async throws {
        server.isOffline = true
        let first = try open()
        first.changeSettings { $0.timer.sessionMinutes = 50 }
        first.addTag(Self.reading)
        await #expect(throws: URLError.self) { try await first.sync() }

        let store = try open()
        #expect(store.settings.timer.sessionMinutes == 50)
        #expect(store.settings.updatedAt == 1_000)
        #expect(store.tags.map(\.title) == ["Reading"])

        server.isOffline = false
        try await store.sync()

        #expect(server.savedSettings.timer.sessionMinutes == 50)
        #expect(server.savedTags.map(\.title) == ["Reading"])
        #expect(server.savedTags.map(\.updatedAt) == [1_000])
    }

    @Test func `Sends an edit only once`() async throws {
        let store = try open()
        store.changeSettings { $0.appearance = .dark }
        store.addTag(Self.reading)

        try await store.sync()
        try await store.sync()

        #expect(server.saveCount == 1)
        #expect(server.pushCount == 1)
    }

    @Test func `An edit is later than the version it changes, even when the clock is behind`() async throws {
        server.savedSettings = AccountSettings(updatedAt: 5_000)
        let store = try open()
        try await store.sync()

        store.changeSettings { $0.appearance = .dark }

        #expect(store.settings.updatedAt == 5_001)
    }

    @Test func `Takes a newer change from the server over its own unsent one`() async throws {
        let store = try open()
        store.changeSettings { $0.timer.sessionMinutes = 50 }
        server.savedSettings = AccountSettings(timer: TimerSettings(sessionMinutes: 15), updatedAt: 2_000)

        try await store.sync()

        #expect(store.settings.timer.sessionMinutes == 15)
    }

    @Test func `Keeps an unsent tag edit over an older one from the server`() async throws {
        server.write(tag("work", updatedAt: 10))
        let store = try open()
        try await store.sync()
        store.editTag("work", Self.reading)
        server.write(SessionTag(id: "work", title: "Theirs", color: "#1E88E5", order: 0, updatedAt: 500))

        try await store.sync()

        #expect(store.tags.map(\.title) == ["Reading"])
        #expect(server.savedTags.map(\.title) == ["Reading"])
    }

    @Test func `Keeps and sends an edit made while the previous one was being sent`() async throws {
        let store = try open()
        store.changeSettings { $0.timer.sessionMinutes = 50 }
        server.beforeSave = { [server, clock] in
            server.beforeSave = {}
            clock.now = Date(timeIntervalSince1970: 2)
            store.changeSettings { $0.timer.sessionMinutes = 60 }
        }

        try await store.sync()
        #expect(store.settings.timer.sessionMinutes == 60)
        try await store.sync()

        #expect(server.savedSettings.timer.sessionMinutes == 60)
    }

    @Test func `Hides a deleted tag, deselects it and tells the server`() async throws {
        server.write(tag("work", updatedAt: 10))
        let store = try open()
        try await store.sync()
        store.selectTag("work")

        store.deleteTag("work")
        try await store.sync()

        #expect(store.tags.isEmpty)
        #expect(store.selectedTag == nil)
        #expect(server.savedTags.map(\.isDeleted) == [true])
    }

    @Test func `Moves tags and adds new ones at the end`() async throws {
        for (order, id) in ["a", "b", "c"].enumerated() {
            server.write(tag(id, order: order))
        }
        let store = try open()
        try await store.sync()

        store.moveTags(from: IndexSet(integer: 2), to: 0)
        store.addTag(Self.reading)
        try await store.sync()

        #expect(store.tags.map(\.title) == ["c", "a", "b", "Reading"])
        #expect(server.savedTags.sorted { $0.order < $1.order }.map(\.title) == ["c", "a", "b", "Reading"])
    }

    @Test func `A new tag's id is written the way the API writes it`() throws {
        let store = try open()

        store.addTag(Self.reading)

        let id = try #require(store.tags.first?.id)
        #expect(UUID(uuidString: id) != nil)
        #expect(id == id.lowercased())
    }

    @Test func `A selected tag's preset applies until it is deselected`() async throws {
        let preset = TimerSettings(sessionMinutes: 90, cycleLength: 2)
        server.write(SessionTag(id: "work", title: "Work", color: "#1E88E5", order: 0, preset: preset))
        let store = try open()
        try await store.sync()

        store.selectTag("work")
        #expect(store.timerSettings == preset)
        #expect(store.settings.timer == TimerSettings())

        store.selectTag(nil)
        #expect(store.timerSettings == TimerSettings())
    }

    @Test func `Remembers the selected tag on this phone only`() async throws {
        server.write(tag("work"))
        let first = try open()
        try await first.sync()
        first.selectTag("work")

        let store = try open()
        try await store.sync()

        #expect(store.selectedTag?.id == "work")
        #expect(server.pushCount == 0)
    }

    @Test func `Counts edits but not pulled changes`() async throws {
        server.write(tag("work"))
        let store = try open()
        try await store.sync()
        #expect(store.editCount == 0)

        store.changeSettings { $0.appearance = .dark }

        #expect(store.editCount == 1)
    }
}
