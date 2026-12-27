public struct TimerSettings: Codable, Hashable, Sendable {
    public var sessionMinutes: Int
    public var shortBreakMinutes: Int
    public var longBreakMinutes: Int
    public var cycleLength: Int
    public var autoStartBreaks: Bool
    public var autoStartSessions: Bool

    public init(
        sessionMinutes: Int = 25,
        shortBreakMinutes: Int = 5,
        longBreakMinutes: Int = 30,
        cycleLength: Int = 4,
        autoStartBreaks: Bool = false,
        autoStartSessions: Bool = false
    ) {
        self.sessionMinutes = sessionMinutes
        self.shortBreakMinutes = shortBreakMinutes
        self.longBreakMinutes = longBreakMinutes
        self.cycleLength = cycleLength
        self.autoStartBreaks = autoStartBreaks
        self.autoStartSessions = autoStartSessions
    }
}
