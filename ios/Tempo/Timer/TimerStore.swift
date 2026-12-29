import Foundation
import Observation
import SwiftData
import TempoAPI

@Observable
final class TimerStore {
    static let defaultTitle = "Session"
    private static let key = "timer"

    private(set) var timer: LiveTimer
    private(set) var title: String

    @ObservationIgnored private let container: ModelContainer
    @ObservationIgnored private let now: () -> Date

    var status: TimerStatus { timer.status }
    var settings: TimerSettings { timer.settings }

    private var milliseconds: Int64 {
        Int64(now().timeIntervalSince1970 * 1_000)
    }

    init(container: ModelContainer, settings: TimerSettings, now: @escaping () -> Date = Date.init) throws {
        self.container = container
        self.now = now
        let saved = try container.mainContext.value(SavedTimer.self, at: Self.key)
        timer = saved?.timer ?? LiveTimer(settings: settings)
        title = saved?.title ?? Self.defaultTitle
        tick()
    }

    func act(_ action: TimerAction) {
        timer = timer.applying(action, at: milliseconds)
        save()
    }

    func rename(_ title: String) {
        let trimmed = title.trimmingCharacters(in: .whitespacesAndNewlines)
        self.title = trimmed.isEmpty ? Self.defaultTitle : trimmed
        save()
    }

    func tick() {
        let end = status.willCompleteAt
        timer = timer.applying(.tick, at: milliseconds)
        if status.willCompleteAt != end {
            save()
        }
    }

    func run() async {
        while !Task.isCancelled {
            tick()
            guard let end = status.willCompleteAt else {
                return
            }
            let untilNextSecond = (end - milliseconds) % 1_000
            try? await Task.sleep(for: .milliseconds(untilNextSecond > 0 ? untilNextSecond : 1_000))
        }
    }

    private func save() {
        do {
            let context = container.mainContext
            try context.write(SavedTimer(timer: timer, title: title), to: Self.key, isPending: false)
            try context.save()
        } catch {
            fatalError("Tempo can't write its local store: \(error)")
        }
    }
}
