import Observation
import TempoAPI
import TempoAuth

@Observable
final class AccountSession {
    private(set) var isSignedIn: Bool
    private(set) var isSigningIn = false
    private(set) var signInFailed = false
    var signOutFailed = false
    private(set) var me: Me?

    private let authenticator: any Authenticator
    private let fetchMe: () async throws -> Me

    var accountLabel: String {
        guard let me else {
            return "Signed in"
        }
        return "Signed in as \(me.name ?? me.email ?? me.id)"
    }

    init(authenticator: any Authenticator, fetchMe: @escaping () async throws -> Me) {
        self.authenticator = authenticator
        self.fetchMe = fetchMe
        isSignedIn = authenticator.hasAccount
    }

    func signIn() async {
        isSigningIn = true
        signInFailed = false
        defer { isSigningIn = false }
        do {
            try await authenticator.signIn()
            isSignedIn = true
        } catch AuthenticatorError.cancelled {
            return
        } catch {
            signInFailed = true
        }
    }

    func loadMe() async {
        do {
            me = try await fetchMe()
        } catch AuthenticatorError.interactionRequired, TempoClientError.unauthorized {
            leave()
        } catch {
            return
        }
    }

    func signOut() async {
        do {
            try await authenticator.signOut()
            leave()
        } catch {
            signOutFailed = true
        }
    }

    private func leave() {
        isSignedIn = false
        me = nil
    }
}
