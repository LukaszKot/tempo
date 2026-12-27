extension TempoClient: SyncAPI {
    public func settings() async throws -> AccountSettings {
        try await reportingErrors {
            switch try await client.getApiV1Settings() {
            case .ok(let response): AccountSettings(try response.body.json)
            case .undocumented(let statusCode, _): throw TempoClientError(statusCode: statusCode)
            }
        }
    }

    public func save(_ settings: AccountSettings) async throws -> AccountSettings {
        try await reportingErrors {
            switch try await client.putApiV1Settings(body: .json(.init(settings))) {
            case .ok(let response): AccountSettings(try response.body.json)
            case .undocumented(let statusCode, _): throw TempoClientError(statusCode: statusCode)
            }
        }
    }

    public func tagChanges(since cursor: String?) async throws -> TagChanges {
        try await reportingErrors {
            switch try await client.getApiV1TagsChanges(query: .init(since: cursor)) {
            case .ok(let response): TagChanges(try response.body.json)
            case .undocumented(let statusCode, _): throw TempoClientError(statusCode: statusCode)
            }
        }
    }

    public func push(_ tags: [SessionTag]) async throws {
        try await reportingErrors {
            switch try await client.postApiV1TagsChanges(body: .json(.init(tags: tags.map { .init($0) }))) {
            case .noContent: break
            case .undocumented(let statusCode, _): throw TempoClientError(statusCode: statusCode)
            }
        }
    }
}
