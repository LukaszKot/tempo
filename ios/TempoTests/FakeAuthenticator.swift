import TempoAuth

final class FakeAuthenticator: Authenticator {
    var accountID: String?
    var nextAccountID = "ada"
    var signInError: (any Error)?
    var signOutError: (any Error)?

    func signIn() async throws {
        if let signInError {
            throw signInError
        }
        accountID = nextAccountID
    }

    func accessToken() async throws -> String {
        "token"
    }

    func signOut() async throws {
        if let signOutError {
            throw signOutError
        }
        accountID = nil
    }
}
