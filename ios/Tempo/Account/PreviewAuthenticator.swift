import TempoAuth

final class PreviewAuthenticator: Authenticator {
    private(set) var hasAccount: Bool

    init(hasAccount: Bool) {
        self.hasAccount = hasAccount
    }

    func signIn() async throws {
        hasAccount = true
    }

    func accessToken() async throws -> String {
        ""
    }

    func signOut() async throws {
        hasAccount = false
    }
}
