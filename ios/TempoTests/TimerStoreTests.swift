import Foundation
import SwiftData
import TempoAPI
import Testing

@testable import Tempo

@MainActor
struct TimerStoreTests {
    private let container: ModelContainer
    private let clock = TestClock()

    init() throws {
        container = try ModelContainer(
            for: StoredRecord.self,
            configurations: ModelConfiguration(isStoredInMemoryOnly: true)
        )
    }

    private func open(settings: TimerSettings = TimerSettings()) throws -> TimerStore {
        try TimerStore(container: container, settings: settings) { [clock] in clock.now }
    }

    private func pass(minutes: Double) {
        clock.now += minutes * 60
    }

    private func savedData() throws -> [Data] {
        try container.mainContext.fetch(FetchDescriptor<StoredRecord>()).map(\.value)
    }

    @Test func `Starts as a pending Session named Session`() throws {
        let store = try open()

        #expect(store.title == "Session")
        #expect(store.status.phase == .session)
        #expect(store.status.state == .pending)
        #expect(store.status.remainingSeconds == 1_500)
    }

    @Test func `Keeps the timer and title across a relaunch`() throws {
        let first = try open()
        first.rename("Write report")
        first.act(.start)
        pass(minutes: 10)

        let store = try open()

        #expect(store.title == "Write report")
        #expect(store.status.state == .running)
        #expect(store.status.remainingSeconds == 900)
    }

    @Test func `Catches up on a phase that ended while the app was closed`() throws {
        try open().act(.start)
        pass(minutes: 60)

        let store = try open()

        #expect(store.status.phase == .shortBreak)
        #expect(store.status.state == .pending)
    }

    @Test func `Catches up through phases that start automatically`() throws {
        try open(settings: TimerSettings(autoStartBreaks: true, autoStartSessions: true)).act(.start)
        pass(minutes: 32)

        let store = try open()

        #expect(store.status.phase == .session)
        #expect(store.status.cycleProgress == 2)
        #expect(store.status.state == .running)
        #expect(store.status.remainingSeconds == 23 * 60)
    }

    @Test func `A tick counts down without saving`() throws {
        let store = try open()
        store.act(.start)
        let saved = try savedData()
        #expect(saved.count == 1)
        pass(minutes: 1)

        store.tick()

        #expect(store.status.remainingSeconds == 1_440)
        #expect(try savedData() == saved)
    }

    @Test func `A tick saves the end of a phase`() throws {
        let store = try open()
        store.act(.start)
        let saved = try savedData()
        pass(minutes: 25)

        store.tick()

        #expect(store.status.phase == .shortBreak)
        #expect(try savedData() != saved)
    }

    @Test func `Applies changed settings to a pending Session`() throws {
        let store = try open()

        store.act(.changeSettings(TimerSettings(sessionMinutes: 50)))

        #expect(store.status.remainingSeconds == 3_000)
        #expect(try open().settings.sessionMinutes == 50)
    }

    @Test func `Trims the title and resets an empty one`() throws {
        let store = try open()

        store.rename("  Write report ")
        #expect(store.title == "Write report")

        store.rename("   ")
        #expect(store.title == "Session")
    }

    @Test func `Running a timer that isn't counting catches up and returns`() async throws {
        let store = try open()
        store.act(.start)
        pass(minutes: 25)

        await store.run()

        #expect(store.status.phase == .shortBreak)
    }

    @Test func `Running a started timer counts down until it's cancelled`() async throws {
        let store = try TimerStore(container: container, settings: TimerSettings())
        store.act(.start)
        let countdown = Task { await store.run() }

        try await Task.sleep(for: .seconds(1.5))

        #expect(store.status.remainingSeconds < 1_500)
        countdown.cancel()
        await countdown.value
        #expect(store.status.state == .running)
    }
}
