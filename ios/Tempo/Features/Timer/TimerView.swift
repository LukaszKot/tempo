import SwiftUI

struct TimerView: View {
    var body: some View {
        ContentUnavailableView {
            Label("No timer yet", systemImage: "timer")
        } description: {
            Text("The timer comes in a later version.")
        } actions: {
            TagMenu()
        }
    }
}

#Preview {
    TimerView()
        .environment(SyncStore.preview(presetActive: true))
}
