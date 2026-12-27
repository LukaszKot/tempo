@MainActor
public protocol Authenticator: AnyObject, Sendable {
    var accountID: String? { get }

    func signIn() async throws
    func accessToken() async throws -> String
    func signOut() async throws
}
