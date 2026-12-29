import SwiftUI

struct PhaseLabel: View {
    @Environment(TimerStore.self) private var timer

    private var text: LocalizedStringResource {
        timer.status.phase == .session
            ? "Session \(timer.status.cycleProgress) of \(timer.settings.cycleLength)"
            : timer.status.phase.title
    }

    var body: some View {
        Text(text)
            .font(.headline)
            .foregroundStyle(timer.status.phase.color)
    }
}
