public struct SessionTag: Codable, Hashable, Identifiable, Sendable {
    public let id: String
    public var title: String
    public var color: String
    public var order: Int
    public var preset: TimerSettings?
    public var updatedAt: Int64
    public var isDeleted: Bool

    public init(
        id: String,
        title: String,
        color: String,
        order: Int,
        preset: TimerSettings? = nil,
        updatedAt: Int64 = 0,
        isDeleted: Bool = false
    ) {
        self.id = id
        self.title = title
        self.color = color
        self.order = order
        self.preset = preset
        self.updatedAt = updatedAt
        self.isDeleted = isDeleted
    }
}
