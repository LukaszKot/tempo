import TempoAPI

nonisolated enum TimerAction: Equatable, Sendable {
    case start
    case stop
    case skip
    case next
    case previous
    case restart
    case tick
    case setDuration(minutes: Int)
    case changeSettings(TimerSettings)
}
