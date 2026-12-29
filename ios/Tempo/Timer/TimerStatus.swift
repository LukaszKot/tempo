nonisolated struct TimerStatus: Codable, Equatable, Sendable {
    enum State: String, Codable, Sendable {
        case pending
        case running
        case paused
    }

    var phase: TimerPhase
    var state: State
    var cycleProgress: Int
    var remainingSeconds: Int
    var willCompleteAt: Int64?
}
