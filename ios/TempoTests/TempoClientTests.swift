import Foundation
import TempoAPI
import TempoAuth
import Testing

struct TempoClientTests {
    private static let adaJSON = #"{"id":"a1","name":"Ada Lovelace","email":"ada@example.test"}"#

    private func client(_ transport: StubTransport) throws -> TempoClient {
        TempoClient(baseURL: try #require(URL(string: "https://api.example.test")), transport: transport) { "token" }
    }

    @Test func `Asks for the caller with the access token`() async throws {
        let transport = StubTransport(json: Self.adaJSON)

        _ = try await client(transport).me()

        let request = try #require(await transport.request)
        #expect(request.path == "/api/v1/me")
        #expect(request.headerFields[.authorization] == "Bearer token")
        #expect(await transport.baseURL == URL(string: "https://api.example.test"))
    }

    @Test func `Reads the caller`() async throws {
        let me = try await client(StubTransport(json: Self.adaJSON)).me()

        #expect(me == Me(id: "a1", name: "Ada Lovelace", email: "ada@example.test"))
    }

    @Test func `Reads a caller with no name or email`() async throws {
        let me = try await client(StubTransport(json: #"{"id":"a1","name":null,"email":null}"#)).me()

        #expect(me == Me(id: "a1", name: nil, email: nil))
    }

    @Test func `Reports a rejected token`() async throws {
        let client = try client(StubTransport(status: .unauthorized))

        await #expect(throws: TempoClientError.unauthorized) { try await client.me() }
    }

    @Test func `Reports any other status`() async throws {
        let client = try client(StubTransport(status: .internalServerError))

        await #expect(throws: TempoClientError.unexpectedStatus(500)) { try await client.me() }
    }

    @Test func `Passes on a token error unchanged`() async throws {
        let baseURL = try #require(URL(string: "https://api.example.test"))
        let client = TempoClient(baseURL: baseURL, transport: StubTransport(json: Self.adaJSON)) {
            throw AuthenticatorError.interactionRequired
        }

        await #expect(throws: AuthenticatorError.interactionRequired) { try await client.me() }
    }
}
