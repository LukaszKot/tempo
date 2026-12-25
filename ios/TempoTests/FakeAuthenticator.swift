import TempoAuth

final class FakeAuthenticator: Authenticator {
    var hasAccount: Bool
    var signInError: (any Error)?
    var signOutError: (any Error)?

    init(hasAccount: Bool = false) {
        self.hasAccount = hasAccount
    }

    func signIn() async throws {
        if let signInError {
            throw signInError
        }
        hasAccount = true
    }

    func accessToken() async throws -> String {
        "token"
    }

    func signOut() async throws {
        if let signOutError {
            throw signOutError
        }
        hasAccount = false
    }
}
