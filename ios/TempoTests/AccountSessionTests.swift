import Foundation
import SwiftData
import TempoAPI
import TempoAuth
import Testing

@testable import Tempo

@MainActor
struct AccountSessionTests {
    private static let ada = Me(id: "a1", name: "Ada Lovelace", email: "ada@example.test")

    private let authenticator = FakeAuthenticator()
    private let server = FakeServer()
    private let work = SessionTag(id: "work", title: "Work", color: "#1E88E5", order: 0)

    private func session(
        hasAccount: Bool = false,
        fetchMe: @escaping () async throws -> Me = { ada }
    ) throws -> AccountSession {
        authenticator.accountID = hasAccount ? "ada" : nil
        let server = server
        var containers: [String: ModelContainer] = [:]
        return try AccountSession(
            authenticator: authenticator,
            fetchMe: fetchMe,
            openStores: { accountID in
                let container = try containers[accountID] ?? ModelContainer(
                    for: StoredRecord.self,
                    configurations: ModelConfiguration(accountID, isStoredInMemoryOnly: true)
                )
                containers[accountID] = container
                return try AccountStores(container: container, api: server)
            },
            retryDelay: .zero
        )
    }

    @Test func `Without a cached account it is signed out`() throws {
        #expect(try !session().isSignedIn)
    }

    @Test func `With a cached account it is signed in at launch`() throws {
        #expect(try session(hasAccount: true).isSignedIn)
    }

    @Test func `Signing in opens the app`() async throws {
        let session = try session()

        await session.signIn()

        #expect(session.isSignedIn)
        #expect(!session.isSigningIn)
        #expect(!session.signInFailed)
    }

    @Test func `Cancelling sign-in stays signed out without an error`() async throws {
        let session = try session()
        authenticator.signInError = AuthenticatorError.cancelled

        await session.signIn()

        #expect(!session.isSignedIn)
        #expect(!session.isSigningIn)
        #expect(!session.signInFailed)
    }

    @Test func `A failed sign-in stays signed out and reports it`() async throws {
        let session = try session()
        authenticator.signInError = URLError(.notConnectedToInternet)

        await session.signIn()

        #expect(!session.isSignedIn)
        #expect(!session.isSigningIn)
        #expect(session.signInFailed)
    }

    @Test func `Signing in again clears the earlier failure`() async throws {
        let session = try session()
        authenticator.signInError = URLError(.notConnectedToInternet)
        await session.signIn()
        authenticator.signInError = nil

        await session.signIn()

        #expect(session.isSignedIn)
        #expect(!session.signInFailed)
    }

    @Test func `Being offline keeps a cached account signed in`() async throws {
        let session = try session(hasAccount: true) { throw URLError(.notConnectedToInternet) }

        await session.loadMe()

        #expect(session.isSignedIn)
        #expect(session.accountLabel == "Signed in")
    }

    @Test(arguments: [
        AuthenticatorError.interactionRequired as any Error,
        TempoClientError.unauthorized as any Error,
    ])
    func `A rejected account goes back to sign-in`(error: any Error) async throws {
        let session = try session(hasAccount: true) { throw error }
        #expect(session.isSignedIn)

        await session.loadMe()

        #expect(!session.isSignedIn)
    }

    @Test func `Signing out forgets the account`() async throws {
        let session = try session(hasAccount: true)
        await session.loadMe()

        await session.signOut()

        #expect(!session.isSignedIn)
        #expect(session.me == nil)
        #expect(authenticator.accountID == nil)
    }

    @Test func `A failed sign-out stays signed in and reports it`() async throws {
        let session = try session(hasAccount: true)
        authenticator.signOutError = CocoaError(.fileWriteUnknown)

        await session.signOut()

        #expect(session.isSignedIn)
        #expect(session.signOutFailed)
    }

    @Test(arguments: [
        (Me(id: "a1", name: "Ada Lovelace", email: "ada@example.test"), "Signed in as Ada Lovelace"),
        (Me(id: "a1", name: nil, email: "ada@example.test"), "Signed in as ada@example.test"),
        (Me(id: "a1", name: nil, email: nil), "Signed in as a1"),
    ])
    func `The label prefers the name, then the email, then the id`(me: Me, label: String) async throws {
        let session = try session(hasAccount: true) { me }

        await session.loadMe()

        #expect(session.accountLabel == label)
    }

    @Test func `Syncing brings the account's settings and tags`() async throws {
        server.write(work)
        let session = try session(hasAccount: true)

        await session.sync()

        #expect(session.stores?.sync.tags == [work])
    }

    @Test func `Being offline while syncing keeps the account signed in`() async throws {
        server.isOffline = true
        let session = try session(hasAccount: true)

        await session.sync()

        #expect(session.isSignedIn)
    }

    @Test(arguments: [
        AuthenticatorError.interactionRequired as any Error,
        TempoClientError.unauthorized as any Error,
    ])
    func `An account rejected while syncing goes back to sign-in`(error: any Error) async throws {
        server.failure = error
        let session = try session(hasAccount: true)

        await session.sync()

        #expect(!session.isSignedIn)
    }

    @Test func `A new account syncs again until its default tags are there`() async throws {
        let session = try session(hasAccount: true)
        server.beforePull = { [server, work] in
            if server.pullCount == 3 {
                server.write(work)
            }
        }

        await session.sync()

        #expect(session.stores?.sync.tags == [work])
        #expect(server.pullCount == 3)
    }

    @Test func `A new account stops waiting for default tags in the end`() async throws {
        let session = try session(hasAccount: true)

        await session.sync()

        #expect(server.pullCount == 6)
    }

    @Test func `An unsent edit survives signing out, and only for its own account`() async throws {
        server.isOffline = true
        let session = try session(hasAccount: true)
        session.stores?.sync.changeSettings { $0.timer.sessionMinutes = 50 }

        await session.signOut()
        authenticator.nextAccountID = "grace"
        await session.signIn()
        #expect(session.stores?.sync.settings.timer.sessionMinutes == 25)

        await session.signOut()
        authenticator.nextAccountID = "ada"
        await session.signIn()
        #expect(session.stores?.sync.settings.timer.sessionMinutes == 50)
    }

    @Test func `Each account keeps its own timer across signing out`() async throws {
        let session = try session(hasAccount: true)
        session.stores?.timer.act(.next)
        #expect(session.stores?.timer.status.phase == .shortBreak)

        await session.signOut()
        authenticator.nextAccountID = "grace"
        await session.signIn()
        #expect(session.stores?.timer.status.phase == .session)

        await session.signOut()
        authenticator.nextAccountID = "ada"
        await session.signIn()
        #expect(session.stores?.timer.status.phase == .shortBreak)
    }
}
