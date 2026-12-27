public struct AccountSettings: Codable, Hashable, Sendable {
    public var timer: TimerSettings
    public var sessionCompleteSound: PhaseEndSound
    public var breakCompleteSound: PhaseEndSound
    public var appearance: Appearance
    public var updatedAt: Int64

    public init(
        timer: TimerSettings = TimerSettings(),
        sessionCompleteSound: PhaseEndSound = PhaseEndSound(sound: .bell),
        breakCompleteSound: PhaseEndSound = PhaseEndSound(sound: .chime),
        appearance: Appearance = .system,
        updatedAt: Int64 = 0
    ) {
        self.timer = timer
        self.sessionCompleteSound = sessionCompleteSound
        self.breakCompleteSound = breakCompleteSound
        self.appearance = appearance
        self.updatedAt = updatedAt
    }
}
