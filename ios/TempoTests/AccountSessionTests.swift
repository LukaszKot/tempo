import Foundation
import TempoAPI
import TempoAuth
import Testing

@testable import Tempo

@MainActor
struct AccountSessionTests {
    private static let ada = Me(id: "a1", name: "Ada Lovelace", email: "ada@example.test")

    private let authenticator = FakeAuthenticator()

    private func session(
        hasAccount: Bool = false,
        fetchMe: @escaping () async throws -> Me = { ada }
    ) -> AccountSession {
        authenticator.hasAccount = hasAccount
        return AccountSession(authenticator: authenticator, fetchMe: fetchMe)
    }

    @Test func `Without a cached account it is signed out`() {
        #expect(!session().isSignedIn)
    }

    @Test func `With a cached account it is signed in at launch`() {
        #expect(session(hasAccount: true).isSignedIn)
    }

    @Test func `Signing in opens the app`() async {
        let session = session()

        await session.signIn()

        #expect(session.isSignedIn)
        #expect(!session.isSigningIn)
        #expect(!session.signInFailed)
    }

    @Test func `Cancelling sign-in stays signed out without an error`() async {
        let session = session()
        authenticator.signInError = AuthenticatorError.cancelled

        await session.signIn()

        #expect(!session.isSignedIn)
        #expect(!session.isSigningIn)
        #expect(!session.signInFailed)
    }

    @Test func `A failed sign-in stays signed out and reports it`() async {
        let session = session()
        authenticator.signInError = URLError(.notConnectedToInternet)

        await session.signIn()

        #expect(!session.isSignedIn)
        #expect(!session.isSigningIn)
        #expect(session.signInFailed)
    }

    @Test func `Signing in again clears the earlier failure`() async {
        let session = session()
        authenticator.signInError = URLError(.notConnectedToInternet)
        await session.signIn()
        authenticator.signInError = nil

        await session.signIn()

        #expect(session.isSignedIn)
        #expect(!session.signInFailed)
    }

    @Test func `Being offline keeps a cached account signed in`() async {
        let session = session(hasAccount: true) { throw URLError(.notConnectedToInternet) }

        await session.loadMe()

        #expect(session.isSignedIn)
        #expect(session.accountLabel == "Signed in")
    }

    @Test(arguments: [
        AuthenticatorError.interactionRequired as any Error,
        TempoClientError.unauthorized as any Error,
    ])
    func `A rejected account goes back to sign-in`(error: any Error) async {
        let session = session(hasAccount: true) { throw error }
        #expect(session.isSignedIn)

        await session.loadMe()

        #expect(!session.isSignedIn)
    }

    @Test func `Signing out forgets the account`() async {
        let session = session(hasAccount: true)
        await session.loadMe()

        await session.signOut()

        #expect(!session.isSignedIn)
        #expect(session.me == nil)
        #expect(!authenticator.hasAccount)
    }

    @Test func `A failed sign-out stays signed in and reports it`() async {
        let session = session(hasAccount: true)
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
    func `The label prefers the name, then the email, then the id`(me: Me, label: String) async {
        let session = session(hasAccount: true) { me }

        await session.loadMe()

        #expect(session.accountLabel == label)
    }
}
