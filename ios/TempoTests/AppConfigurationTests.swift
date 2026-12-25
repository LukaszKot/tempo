import Foundation
import Testing

@testable import Tempo

@MainActor
struct AppConfigurationTests {
    private static let values = [
        "TempoAuthClientID": "client",
        "TempoAuthAuthority": "https://tenant.example.test/id",
        "TempoAPIScope": "api://tempo/access_as_user",
        "TempoAPIBaseURL": "https://api.example.test",
    ]

    @Test func `Reads every setting`() throws {
        let configuration = try AppConfiguration(values: Self.values)

        #expect(configuration.clientID == "client")
        #expect(configuration.authority == URL(string: "https://tenant.example.test/id"))
        #expect(configuration.apiScope == "api://tempo/access_as_user")
        #expect(configuration.apiBaseURL == URL(string: "https://api.example.test"))
    }

    @Test(arguments: ["TempoAuthClientID", "TempoAuthAuthority", "TempoAPIScope", "TempoAPIBaseURL"])
    func `Names a missing setting`(key: String) {
        var values = Self.values
        values[key] = nil

        #expect(throws: ConfigurationError.missing(key)) { try AppConfiguration(values: values) }
    }

    @Test func `Treats an empty setting as missing`() {
        var values = Self.values
        values["TempoAuthClientID"] = ""

        #expect(throws: ConfigurationError.missing("TempoAuthClientID")) { try AppConfiguration(values: values) }
    }

    @Test(arguments: ["TempoAuthAuthority", "TempoAPIBaseURL"])
    func `Names a setting that isn't a web address`(key: String) {
        var values = Self.values
        values[key] = "https:"

        #expect(throws: ConfigurationError.invalidURL(key)) { try AppConfiguration(values: values) }
    }
}
