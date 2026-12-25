import SwiftUI

struct StatisticsView: View {
    var body: some View {
        ContentUnavailableView(
            "No statistics yet",
            systemImage: "chart.bar",
            description: Text("Statistics come in a later version.")
        )
    }
}

#Preview {
    StatisticsView()
}
