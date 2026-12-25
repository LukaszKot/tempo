public enum TempoClientError: Error, Equatable {
    case unauthorized
    case unexpectedStatus(Int)
}
