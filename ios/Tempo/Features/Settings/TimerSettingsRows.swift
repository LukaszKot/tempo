import SwiftUI
import TempoAPI

struct TimerSettingsRows: View {
    @Binding var timer: TimerSettings

    var body: some View {
        MinutesPicker(title: "Session", presets: [15, 20, 25, 30, 45, 50, 60, 90], minutes: $timer.sessionMinutes)
        MinutesPicker(title: "Short Break", presets: [5, 10], minutes: $timer.shortBreakMinutes)
        MinutesPicker(title: "Long Break", presets: [15, 20, 30], minutes: $timer.longBreakMinutes)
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
