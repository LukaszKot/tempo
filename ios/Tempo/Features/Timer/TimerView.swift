import SwiftUI

struct TimerView: View {
    var body: some View {
        ContentUnavailableView(
            "No timer yet",
            systemImage: "timer",
            description: Text("The timer comes in a later version.")
        )
    }
}

#Preview {
    TimerView()
}
