public enum TempoClientError: Error, Equatable {
    case notImplemented
    case unauthorized
    case unexpectedStatus(Int)
}
