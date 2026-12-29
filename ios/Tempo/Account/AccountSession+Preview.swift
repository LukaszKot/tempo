import TempoAPI

extension AccountSession {
    static func preview(signedIn: Bool) -> AccountSession {
        do {
            return try AccountSession(
                authenticator: PreviewAuthenticator(accountID: signedIn ? "a1" : nil),
                fetchMe: { Me(id: "a1", name: "Ada Lovelace", email: "ada@example.test") },
                openStores: { _ in AccountStores(sync: .preview(), timer: .preview()) }
            )
        } catch {
            fatalError("The preview session can't start: \(error)")
        }
    }
}
