import SwiftUI
import WidgetKit

struct TempoIconWidget: Widget {
    var body: some WidgetConfiguration {
        StaticConfiguration(kind: "TempoIcon", provider: TempoIconProvider()) { _ in
            TempoIconView()
        }
        .configurationDisplayName("Tempo Icon")
        .description("Opens Tempo from the Lock Screen.")
        .supportedFamilies([.accessoryCircular])
    }
}

#Preview(as: .accessoryCircular) {
    TempoIconWidget()
} timeline: {
    TempoIconEntry(date: .now)
}
