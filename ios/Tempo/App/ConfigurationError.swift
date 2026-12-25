enum ConfigurationError: Error, Equatable {
    case missing(String)
    case invalidURL(String)
}
