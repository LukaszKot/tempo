import TempoAPI

nonisolated enum TimerPhase: String, Codable, Identifiable, Sendable {
    case session
    case shortBreak
    case longBreak

    var id: Self { self }

    var presets: [Int] {
        switch self {
        case .session: [15, 20, 25, 30, 45, 50, 60, 90]
        case .shortBreak: [5, 10]
        case .longBreak: [15, 20, 30]
        }
    }

    func minutes(in settings: TimerSettings) -> Int {
        switch self {
        case .session: settings.sessionMinutes
        case .shortBreak: settings.shortBreakMinutes
        case .longBreak: settings.longBreakMinutes
        }
    }
}
