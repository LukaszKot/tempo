import TempoAPI

extension AccountSession {
    static func preview(signedIn: Bool) -> AccountSession {
        AccountSession(authenticator: PreviewAuthenticator(hasAccount: signedIn)) {
            Me(id: "a1", name: "Ada Lovelace", email: "ada@example.test")
        }
    }
}
