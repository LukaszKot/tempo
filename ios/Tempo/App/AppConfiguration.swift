import Foundation

struct AppConfiguration: Equatable {
    let clientID: String
    let authority: URL
    let apiScope: String
    let apiBaseURL: URL

    init(values: [String: Any]) throws(ConfigurationError) {
        clientID = ""
        authority = URL(filePath: "/")
        apiScope = ""
        apiBaseURL = URL(filePath: "/")
    }
}
