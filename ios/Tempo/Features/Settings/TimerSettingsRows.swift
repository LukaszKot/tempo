import SwiftUI
import TempoAPI

struct TimerSettingsRows: View {
    @Binding var timer: TimerSettings

    var body: some View {
        MinutesPicker(title: "Session", presets: TimerPhase.session.presets, minutes: $timer.sessionMinutes)
        MinutesPicker(title: "Short Break", presets: TimerPhase.shortBreak.presets, minutes: $timer.shortBreakMinutes)
        MinutesPicker(title: "Long Break", presets: TimerPhase.longBreak.presets, minutes: $timer.longBreakMinutes)
        Picker("Sessions per cycle", selection: $timer.cycleLength) {
            ForEach(1...10, id: \.self) { length in
                Text(length, format: .number)
            }
        }
        Toggle("Start Breaks automatically", isOn: $timer.autoStartBreaks)
        Toggle("Start Sessions automatically", isOn: $timer.autoStartSessions)
    }
}

#Preview {
    @Previewable @State var timer = TimerSettings(sessionMinutes: 37)

    Form {
        TimerSettingsRows(timer: $timer)
    }
}
