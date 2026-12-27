public protocol SyncAPI: Sendable {
    func settings() async throws -> AccountSettings
    func save(_ settings: AccountSettings) async throws -> AccountSettings
    func tagChanges(since cursor: String?) async throws -> TagChanges
    func push(_ tags: [SessionTag]) async throws
}
