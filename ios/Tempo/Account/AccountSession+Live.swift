import Foundation
import SwiftData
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
        return try AccountSession(authenticator: authenticator, fetchMe: client.me) { accountID in
            let container = try ModelContainer(
                for: StoredRecord.self,
                configurations: ModelConfiguration("tempo.\(accountID)", groupContainer: .none, cloudKitDatabase: .none)
            )
            return try AccountStores(container: container, api: client)
        }
    }
}
