import Foundation
import OpenAPIRuntime
import OpenAPIURLSession

public struct TempoClient: Sendable {
    public init(
        baseURL: URL,
        transport: any ClientTransport = URLSessionTransport(),
        accessToken: @escaping @Sendable () async throws -> String
    ) {}

    public func me() async throws -> Me {
        throw TempoClientError.notImplemented
    }
}
