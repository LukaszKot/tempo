import Observation
import TempoAPI
import TempoAuth

@Observable
final class AccountSession {
    private static let defaultTagsAttempts = 5

    private(set) var stores: AccountStores?
    private(set) var isSigningIn = false
    private(set) var signInFailed = false
    var signOutFailed = false
    private(set) var me: Me?

    @ObservationIgnored private let authenticator: any Authenticator
    @ObservationIgnored private let fetchMe: () async throws -> Me
    @ObservationIgnored private let openStores: (String) throws -> AccountStores
    @ObservationIgnored private let retryDelay: Duration

    var isSignedIn: Bool { stores != nil }

    var accountLabel: String {
        guard let me else {
            return "Signed in"
        }
        return "Signed in as \(me.name ?? me.email ?? me.id)"
    }

    init(
        authenticator: any Authenticator,
        fetchMe: @escaping () async throws -> Me,
        openStores: @escaping (String) throws -> AccountStores,
        retryDelay: Duration = .seconds(2)
    ) throws {
        self.authenticator = authenticator
        self.fetchMe = fetchMe
        self.openStores = openStores
        self.retryDelay = retryDelay
        stores = try authenticator.accountID.map(openStores)
    }

    func signIn() async {
        isSigningIn = true
        signInFailed = false
        defer { isSigningIn = false }
        do {
            try await authenticator.signIn()
            stores = try authenticator.accountID.map(openStores)
            signInFailed = stores == nil
        } catch AuthenticatorError.cancelled {
            return
        } catch {
            signInFailed = true
        }
    }

    func loadMe() async {
        await leaveIfRejected {
            me = try await fetchMe()
        }
    }

    func sync() async {
        guard let store = stores?.sync else {
            return
        }
        await leaveIfRejected {
            try await store.sync()
            for _ in 0..<Self.defaultTagsAttempts where !store.hasPulledTags {
                try await Task.sleep(for: retryDelay)
                try await store.sync()
            }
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

    private func leaveIfRejected(_ request: () async throws -> Void) async {
        do {
            try await request()
        } catch AuthenticatorError.interactionRequired, TempoClientError.unauthorized {
            leave()
        } catch {
            return
        }
    }

    private func leave() {
        stores = nil
        me = nil
    }
}
