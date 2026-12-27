import Foundation
import MSAL
import UIKit

public final class MSALAuthenticator: Authenticator {
    private let application: MSALPublicClientApplication
    private let scopes: [String]

    public var accountID: String? { account?.identifier }

    private var account: MSALAccount? {
        try? application.allAccounts().first
    }

    public init(clientID: String, authority: URL, scope: String, bundleIdentifier: String) throws {
        let configuration = MSALPublicClientApplicationConfig(
            clientId: clientID,
            redirectUri: "msauth.\(bundleIdentifier)://auth",
            authority: try MSALCIAMAuthority(url: authority)
        )
        configuration.cacheConfig.keychainSharingGroup = bundleIdentifier
        MSALGlobalConfig.brokerAvailability = .none
        application = try MSALPublicClientApplication(configuration: configuration)
        scopes = [scope]
    }

    public func signIn() async throws {
        let parameters = MSALInteractiveTokenParameters(scopes: scopes, webviewParameters: try webviewParameters())
        let identifier: String? = try await withCheckedThrowingContinuation { continuation in
            application.acquireToken(with: parameters) { @Sendable result, error in
                continuation.resume(with: Self.outcome(result?.account.identifier, error))
            }
        }
        try removeAccounts { $0.identifier != identifier }
    }

    public func accessToken() async throws -> String {
        guard let account else {
            throw AuthenticatorError.interactionRequired
        }
        let parameters = MSALSilentTokenParameters(scopes: scopes, account: account)
        return try await withCheckedThrowingContinuation { continuation in
            application.acquireTokenSilent(with: parameters) { @Sendable result, error in
                continuation.resume(with: Self.outcome(result?.accessToken, error))
            }
        }
    }

    public func signOut() async throws {
        if let account, let webviewParameters = try? webviewParameters() {
            let parameters = MSALSignoutParameters(webviewParameters: webviewParameters)
            parameters.signoutFromBrowser = true
            await withCheckedContinuation { continuation in
                application.signout(with: account, signoutParameters: parameters) { @Sendable _, _ in
                    continuation.resume()
                }
            }
        }
        try removeAccounts { _ in true }
    }

    private func removeAccounts(where shouldRemove: (MSALAccount) -> Bool) throws {
        for account in try application.allAccounts() where shouldRemove(account) {
            try application.remove(account)
        }
    }

    private func webviewParameters() throws -> MSALWebviewParameters {
        let scenes = UIApplication.shared.connectedScenes.compactMap { $0 as? UIWindowScene }
        guard let root = scenes.compactMap(\.keyWindow?.rootViewController).first else {
            throw AuthenticatorError.noWindow
        }
        return MSALWebviewParameters(authPresentationViewController: root)
    }

    private nonisolated static func outcome<Value: Sendable>(_ value: Value?, _ error: (any Error)?) -> Result<Value, any Error> {
        if let value {
            return .success(value)
        }
        guard let error = error as NSError?, error.domain == MSALErrorDomain else {
            return .failure(error ?? AuthenticatorError.interactionRequired)
        }
        return switch MSALError(rawValue: error.code) {
        case .userCanceled: .failure(AuthenticatorError.cancelled)
        case .interactionRequired: .failure(AuthenticatorError.interactionRequired)
        default: .failure(error)
        }
    }
}
