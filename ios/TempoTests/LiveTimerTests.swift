import TempoAPI
import Testing

@testable import Tempo

@MainActor
struct LiveTimerTests {
    @Test func `Finds the shared vectors`() {
        #expect(TimerVector.files.count == 10)
    }

    @Test(arguments: TimerVector.all)
    func `Follows the shared vectors`(vector: TimerVector) throws {
        let timer = LiveTimer(settings: vector.settings, status: vector.given.timerStatus)

        let result = timer.applying(try #require(vector.action), at: TimerVector.milliseconds(vector.when.at))

        #expect(result.status == vector.then.timerStatus)
        #expect(result.settings == vector.when.settings ?? vector.settings)
    }

    @Test func `Starts as a pending Session 1`() {
        let timer = LiveTimer(settings: TimerSettings(sessionMinutes: 50))

        #expect(timer.status == TimerStatus(
            phase: .session, state: .pending, cycleProgress: 1, remainingSeconds: 3_000, willCompleteAt: nil
        ))
    }

    @Test(arguments: [1, 333, 999] as [Int64])
    func `Shows the full time at the moment it starts`(offset: Int64) {
        let now = 1_767_258_000_000 + offset

        let timer = LiveTimer(settings: TimerSettings()).applying(.start, at: now).applying(.tick, at: now)

        #expect(timer.status.state == .running)
        #expect(timer.status.remainingSeconds == 1_500)
    }
}
