import Foundation
import HTTPTypes
import OpenAPIRuntime

actor StubTransport: ClientTransport {
    private(set) var request: HTTPRequest?
    private(set) var baseURL: URL?
    private(set) var body = Data()

    private let status: HTTPResponse.Status
    private let json: String

    init(status: HTTPResponse.Status = .ok, json: String = "{}") {
        self.status = status
        self.json = json
    }

    func send(
        _ request: HTTPRequest,
        body: HTTPBody?,
        baseURL: URL,
        operationID: String
    ) async throws -> (HTTPResponse, HTTPBody?) {
        self.request = request
        self.baseURL = baseURL
        if let body {
            self.body = try await Data(collecting: body, upTo: 1_000_000)
        }
        return (HTTPResponse(status: status, headerFields: [.contentType: "application/json"]), HTTPBody(json))
    }
}
