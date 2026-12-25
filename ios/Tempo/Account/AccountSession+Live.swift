import Foundation
import TempoAPI
import TempoAuth

extension AccountSession {
    static func live(bundle: Bundle = .main) throws -> AccountSession {
        let configuration = try AppConfiguration(values: bundle.infoDictionary ?? [:])
        let authenticator = try MSALAuthenticator(
            clientID: configuration.clientID,
            authority: configuration.authority,
            scope: configuration.apiScope,
            bundleIdentifier: bundle.bundleIdentifier ?? ""
        )
        let client = TempoClient(baseURL: configuration.apiBaseURL) {
            try await authenticator.accessToken()
        }
        return AccountSession(authenticator: authenticator, fetchMe: client.me)
    }
}
