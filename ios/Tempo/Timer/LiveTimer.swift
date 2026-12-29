import TempoAPI

nonisolated struct LiveTimer: Codable, Equatable, Sendable {
    private struct Position {
        static let firstSession = Position(phase: .session, cycleProgress: 1)

        let phase: TimerPhase
        let cycleProgress: Int
    }

    private(set) var settings: TimerSettings
    private(set) var status: TimerStatus

    private var position: Position {
        Position(phase: status.phase, cycleProgress: status.cycleProgress)
    }

    private var nextPosition: Position {
        switch status.phase {
        case .session:
            Position(
                phase: status.cycleProgress >= settings.cycleLength ? .longBreak : .shortBreak,
                cycleProgress: status.cycleProgress
            )
        case .shortBreak:
            Position(phase: .session, cycleProgress: min(status.cycleProgress + 1, settings.cycleLength))
        case .longBreak:
            .firstSession
        }
    }

    private var previousPosition: Position {
        if status.phase != .session {
            Position(phase: .session, cycleProgress: status.cycleProgress)
        } else if status.cycleProgress > 1 {
            Position(phase: .shortBreak, cycleProgress: status.cycleProgress - 1)
        } else {
            .firstSession
        }
    }

    init(settings: TimerSettings, status: TimerStatus) {
        self.settings = settings
        self.status = status
    }

    init(settings: TimerSettings) {
        self.init(settings: settings, status: Self.pending(.firstSession, settings))
    }

    func applying(_ action: TimerAction, at now: Int64) -> LiveTimer {
        var timer = self
        timer.advance(to: now)
        switch action {
        case .start:
            timer.start(at: now)
        case .stop:
            timer.stop()
        case .skip:
            timer.enter(timer.nextPosition, at: now)
        case .next:
            timer.wait(at: timer.nextPosition)
        case .previous:
            timer.wait(at: timer.previousPosition)
        case .restart:
            timer.wait(at: .firstSession)
        case .tick:
            break
        case .setDuration(let minutes):
            timer.setRemaining(minutes: minutes, at: now)
        case .changeSettings(let settings):
            timer.change(to: settings)
        }
        return timer
    }

    private static func pending(_ position: Position, _ settings: TimerSettings) -> TimerStatus {
        TimerStatus(
            phase: position.phase,
            state: .pending,
            cycleProgress: position.cycleProgress,
            remainingSeconds: position.phase.minutes(in: settings) * 60
        )
    }

    private mutating func advance(to now: Int64) {
        while let end = status.willCompleteAt, end <= now {
            enter(nextPosition, at: end)
        }
        if let end = status.willCompleteAt {
            status.remainingSeconds = Int((end - now + 999) / 1_000)
        }
    }

    private mutating func wait(at position: Position) {
        status = Self.pending(position, settings)
    }

    private mutating func enter(_ position: Position, at time: Int64) {
        wait(at: position)
        if position.phase == .session ? settings.autoStartSessions : settings.autoStartBreaks {
            start(at: time)
        }
    }

    private mutating func start(at now: Int64) {
        guard status.state != .running else {
            return
        }
        status.state = .running
        status.willCompleteAt = now + Int64(status.remainingSeconds) * 1_000
    }

    private mutating func stop() {
        guard status.state == .running else {
            return
        }
        status.state = .paused
        status.willCompleteAt = nil
    }

    private mutating func setRemaining(minutes: Int, at now: Int64) {
        status.remainingSeconds = minutes * 60
        if status.state == .running {
            status.willCompleteAt = now + Int64(status.remainingSeconds) * 1_000
        }
    }

    private mutating func change(to changed: TimerSettings) {
        let phase = status.phase
        let durationChanged = phase.minutes(in: settings) != phase.minutes(in: changed)
        settings = changed
        status.cycleProgress = phase == .longBreak
            ? changed.cycleLength
            : min(status.cycleProgress, changed.cycleLength)
        if status.state == .pending, durationChanged {
            wait(at: position)
        }
    }
}
