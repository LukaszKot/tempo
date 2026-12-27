import Observation
import TempoAPI
import TempoAuth

@Observable
final class AccountSession {
    private static let defaultTagsAttempts = 5

    private(set) var store: SyncStore?
    private(set) var isSigningIn = false
    private(set) var signInFailed = false
    var signOutFailed = false
    private(set) var me: Me?

    @ObservationIgnored private let authenticator: any Authenticator
    @ObservationIgnored private let fetchMe: () async throws -> Me
    @ObservationIgnored private let openStore: (String) throws -> SyncStore
    @ObservationIgnored private let retryDelay: Duration

    var isSignedIn: Bool { store != nil }

    var accountLabel: String {
        guard let me else {
            return "Signed in"
        }
        return "Signed in as \(me.name ?? me.email ?? me.id)"
    }

    init(
        authenticator: any Authenticator,
        fetchMe: @escaping () async throws -> Me,
        openStore: @escaping (String) throws -> SyncStore,
        retryDelay: Duration = .seconds(2)
    ) throws {
        self.authenticator = authenticator
        self.fetchMe = fetchMe
        self.openStore = openStore
        self.retryDelay = retryDelay
        store = try authenticator.accountID.map(openStore)
    }

    func signIn() async {
        isSigningIn = true
        signInFailed = false
        defer { isSigningIn = false }
        do {
            try await authenticator.signIn()
            store = try authenticator.accountID.map(openStore)
            signInFailed = store == nil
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
        guard let store else {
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
        store = nil
        me = nil
    }
}
