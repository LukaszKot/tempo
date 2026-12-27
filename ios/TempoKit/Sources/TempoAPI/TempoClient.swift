import Foundation
import OpenAPIRuntime
import OpenAPIURLSession

public struct TempoClient: Sendable {
    let client: Client

    public init(
        baseURL: URL,
        transport: any ClientTransport = URLSessionTransport(),
        accessToken: @escaping @Sendable () async throws -> String
    ) {
        client = Client(
            serverURL: baseURL,
            transport: transport,
            middlewares: [BearerTokenMiddleware(accessToken: accessToken)]
        )
    }

    public func me() async throws -> Me {
        try await reportingErrors {
            switch try await client.getApiV1Me() {
            case .ok(let response): try response.body.json
            case .undocumented(let statusCode, _): throw TempoClientError(statusCode: statusCode)
            }
        }
    }

    func reportingErrors<Value>(_ call: () async throws -> Value) async throws -> Value {
        do {
            return try await call()
        } catch let error as ClientError {
            throw error.underlyingError
        }
    }
}
