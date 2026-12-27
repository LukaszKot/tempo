public struct PhaseEndSound: Codable, Hashable, Sendable {
    public enum Sound: String, Codable, CaseIterable, Sendable {
        case none
        case bell
        case chime
        case digital
        case marimba
    }

    public var sound: Sound
    public var volume: Int

    public init(sound: Sound, volume: Int = 70) {
        self.sound = sound
        self.volume = volume
    }
}
