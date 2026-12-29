nonisolated enum TimerPhase: String, Codable, Sendable {
    case session
    case shortBreak
    case longBreak

    var presets: [Int] {
        switch self {
        case .session: [15, 20, 25, 30, 45, 50, 60, 90]
        case .shortBreak: [5, 10]
        case .longBreak: [15, 20, 30]
        }
    }
}
