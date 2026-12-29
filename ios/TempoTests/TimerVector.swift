import Foundation
import TempoAPI
import Testing

@testable import Tempo

nonisolated struct TimerVector: Decodable, Sendable, CustomTestStringConvertible {
    struct Status: Decodable {
        let phase: TimerPhase
        let state: TimerStatus.State
        let cycleProgress: Int
        let remainingSeconds: Int
        let willCompleteAt: Date?

        var timerStatus: TimerStatus {
            TimerStatus(
                phase: phase,
                state: state,
                cycleProgress: cycleProgress,
                remainingSeconds: remainingSeconds,
                willCompleteAt: willCompleteAt.map(TimerVector.milliseconds)
            )
        }
    }

    struct Step: Decodable {
        let action: String
        let at: Date
        let minutes: Int?
        let settings: TimerSettings?
    }

    private struct File: Decodable {
        let cases: [TimerVector]
    }

    private final class BundleToken {}

    static let files = Bundle(for: BundleToken.self).urls(forResourcesWithExtension: "json", subdirectory: nil) ?? []

    static let all: [TimerVector] = files.flatMap { url in
        do {
            let decoder = JSONDecoder()
            decoder.dateDecodingStrategy = .iso8601
            return try decoder.decode(File.self, from: Data(contentsOf: url)).cases
        } catch {
            fatalError("\(url.lastPathComponent) isn't a vector file: \(error)")
        }
    }

    let name: String
    let settings: TimerSettings
    let given: Status
    let when: Step
    let then: Status

    var testDescription: String { name }

    var action: TimerAction? {
        switch when.action {
        case "start": .start
        case "stop": .stop
        case "skip": .skip
        case "next": .next
        case "previous": .previous
        case "restart": .restart
        case "tick": .tick
        case "setDuration": when.minutes.map(TimerAction.setDuration)
        case "changeSettings": when.settings.map(TimerAction.changeSettings)
        default: nil
        }
    }

    static func milliseconds(_ date: Date) -> Int64 {
        Int64((date.timeIntervalSince1970 * 1_000).rounded())
    }
}
