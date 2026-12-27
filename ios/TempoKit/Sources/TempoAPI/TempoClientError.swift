public enum TempoClientError: Error, Equatable {
    case unauthorized
    case unexpectedStatus(Int)

    init(statusCode: Int) {
        self = statusCode == 401 ? .unauthorized : .unexpectedStatus(statusCode)
    }
}
