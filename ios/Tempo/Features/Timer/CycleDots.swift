import SwiftUI

struct CycleDots: View {
    @Environment(TimerStore.self) private var timer
    @Environment(\.accessibilityReduceMotion) private var reduceMotion

    var body: some View {
        let current = timer.status.cycleProgress
        let length = timer.settings.cycleLength

        HStack {
            ForEach(1...length, id: \.self) { session in
                Capsule()
                    .fill(color(of: session, current: current))
                    .frame(width: session == current ? 24 : 8, height: 8)
            }
        }
        .animation(reduceMotion ? nil : .easeInOut(duration: 0.2), value: timer.status.cycleProgress)
        .accessibilityElement()
        .accessibilityLabel("Cycle: Session \(current) of \(length)")
    }

    private func color(of session: Int, current: Int) -> Color {
        if session == current {
            timer.status.phase.color
        } else if session < current {
            TimerPhase.session.color.opacity(0.55)
        } else {
            .secondary.opacity(0.3)
        }
    }
}
