public struct TagChanges: Equatable, Sendable {
    public let cursor: String
    public let tags: [SessionTag]

    public init(cursor: String, tags: [SessionTag]) {
        self.cursor = cursor
        self.tags = tags
    }
}
