import Foundation
import OpenAPIRuntime
import OpenAPIURLSession

public struct TempoClient: Sendable {
    private let client: Client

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
        do {
            switch try await client.getApiV1Me() {
            case .ok(let response):
                return try response.body.json
            case .undocumented(statusCode: 401, _):
                throw TempoClientError.unauthorized
            case .undocumented(let statusCode, _):
                throw TempoClientError.unexpectedStatus(statusCode)
            }
        } catch let error as ClientError {
            throw error.underlyingError
        }
    }
}
