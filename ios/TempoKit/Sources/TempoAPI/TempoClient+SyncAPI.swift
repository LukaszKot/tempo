extension TempoClient: SyncAPI {
    public func settings() async throws -> AccountSettings {
        throw TempoClientError.unexpectedStatus(501)
    }

    public func save(_ settings: AccountSettings) async throws -> AccountSettings {
        throw TempoClientError.unexpectedStatus(501)
    }

    public func tagChanges(since cursor: String?) async throws -> TagChanges {
        throw TempoClientError.unexpectedStatus(501)
    }

    public func push(_ tags: [SessionTag]) async throws {
        throw TempoClientError.unexpectedStatus(501)
    }
}
