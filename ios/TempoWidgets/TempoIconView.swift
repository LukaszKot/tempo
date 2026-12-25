import SwiftUI
import WidgetKit

struct TempoIconView: View {
    var body: some View {
        ZStack {
            AccessoryWidgetBackground()
            Image(systemName: "timer")
                .font(.title)
                .accessibilityLabel("Open Tempo")
        }
        .containerBackground(.clear, for: .widget)
    }
}
