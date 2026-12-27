import Foundation

@MainActor
final class TestClock {
    var now = Date(timeIntervalSince1970: 1)
}
