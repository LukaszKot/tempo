import SwiftUI

struct CountdownView: View {
    @Environment(TimerStore.self) private var timer
    @State private var editedPhase: TimerPhase?

    private var remaining: Duration {
        .seconds(timer.status.remainingSeconds)
    }

    private var remainingMinutes: Int {
        (timer.status.remainingSeconds + 59) / 60
    }

    var body: some View {
        Text(remaining, format: .time(pattern: .minuteSecond(padMinuteToLength: 2)))
            .font(.largeTitle.scaled(by: 2.8))
            .fontWeight(.light)
            .monospacedDigit()
            .lineHeight(.tight)
            .lineLimit(1)
            .minimumScaleFactor(0.3)
            .contentShape(.rect)
            .onLongPressGesture(perform: edit)
            .sensoryFeedback(.impact, trigger: editedPhase) { _, phase in phase != nil }
            .accessibilityLabel("Time left")
            .accessibilityValue(
                Text(remaining, format: .units(allowed: [.minutes, .seconds], width: .wide))
            )
            .accessibilityAddTraits(.updatesFrequently)
            .accessibilityAction(named: "Change time", edit)
            .sheet(item: $editedPhase) { phase in
                DurationSheet(phase: phase, minutes: remainingMinutes)
            }
    }

    private func edit() {
        editedPhase = timer.status.phase
    }
}
