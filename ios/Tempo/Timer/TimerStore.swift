import Foundation
import Observation
import SwiftData
import TempoAPI

@Observable
final class TimerStore {
    static let defaultTitle = "Session"

    private(set) var timer: LiveTimer
    private(set) var title = defaultTitle

    var status: TimerStatus { timer.status }
    var settings: TimerSettings { timer.settings }

    init(container: ModelContainer, settings: TimerSettings, now: @escaping () -> Date = Date.init) throws {
        timer = LiveTimer(settings: settings)
    }

    func act(_ action: TimerAction) {}

    func rename(_ title: String) {}

    func tick() {}

    func run() async {}
}
