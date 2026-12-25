@MainActor
public protocol Authenticator: AnyObject, Sendable {
    var hasAccount: Bool { get }

    func signIn() async throws
    func accessToken() async throws -> String
    func signOut() async throws
}
