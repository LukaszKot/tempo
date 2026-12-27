import TempoAPI

struct PreviewSyncAPI: SyncAPI {
    func settings() async throws -> AccountSettings {
        AccountSettings()
    }

    func save(_ settings: AccountSettings) async throws -> AccountSettings {
        settings
    }

    func tagChanges(since cursor: String?) async throws -> TagChanges {
        TagChanges(cursor: "", tags: [])
    }

    func push(_ tags: [SessionTag]) async throws {}
}
