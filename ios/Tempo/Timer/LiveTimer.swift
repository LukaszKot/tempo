import TempoAPI

nonisolated struct LiveTimer: Codable, Equatable, Sendable {
    private(set) var settings: TimerSettings
    private(set) var status: TimerStatus

    init(settings: TimerSettings, status: TimerStatus) {
        self.settings = settings
        self.status = status
    }

    init(settings: TimerSettings) {
        self.init(
            settings: settings,
            status: TimerStatus(phase: .session, state: .pending, cycleProgress: 1, remainingSeconds: 0)
        )
    }

    func applying(_ action: TimerAction, at now: Int64) -> LiveTimer {
        self
    }
}
