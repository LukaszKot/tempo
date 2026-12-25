import Observation
import TempoAPI
import TempoAuth

@MainActor
@Observable
final class AccountSession {
    private(set) var isSignedIn = false
    private(set) var isSigningIn = false
    private(set) var signInFailed = false
    var signOutFailed = false
    private(set) var me: Me?

    var accountLabel: String { "" }

    init(authenticator: any Authenticator, fetchMe: @escaping () async throws -> Me) {}

    func signIn() async {}

    func loadMe() async {}

    func signOut() async {}
}
