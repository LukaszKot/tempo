import TempoAuth

final class PreviewAuthenticator: Authenticator {
    private(set) var accountID: String?

    init(accountID: String?) {
        self.accountID = accountID
    }

    func signIn() async throws {
        accountID = "a1"
    }

    func accessToken() async throws -> String {
        ""
    }

    func signOut() async throws {
        accountID = nil
    }
}
