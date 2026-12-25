import Foundation
import HTTPTypes
import OpenAPIRuntime

struct BearerTokenMiddleware: ClientMiddleware {
    let accessToken: @Sendable () async throws -> String

    func intercept(
        _ request: HTTPRequest,
        body: HTTPBody?,
        baseURL: URL,
        operationID: String,
        next: (HTTPRequest, HTTPBody?, URL) async throws -> (HTTPResponse, HTTPBody?)
    ) async throws -> (HTTPResponse, HTTPBody?) {
        var request = request
        request.headerFields[.authorization] = "Bearer \(try await accessToken())"
        return try await next(request, body, baseURL)
    }
}
