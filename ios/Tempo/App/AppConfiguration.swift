import Foundation

struct AppConfiguration: Equatable {
    let clientID: String
    let authority: URL
    let apiScope: String
    let apiBaseURL: URL

    init(values: [String: Any]) throws(ConfigurationError) {
        clientID = try Self.text("TempoAuthClientID", in: values)
        authority = try Self.webAddress("TempoAuthAuthority", in: values)
        apiScope = try Self.text("TempoAPIScope", in: values)
        apiBaseURL = try Self.webAddress("TempoAPIBaseURL", in: values)
    }

    private static func text(_ key: String, in values: [String: Any]) throws(ConfigurationError) -> String {
        guard let value = values[key] as? String, !value.isEmpty else {
            throw .missing(key)
        }
        return value
    }

    private static func webAddress(_ key: String, in values: [String: Any]) throws(ConfigurationError) -> URL {
        guard let url = URL(string: try text(key, in: values)), url.scheme == "https", url.host() != nil else {
            throw .invalidURL(key)
        }
        return url
    }
}
