import SwiftUI
import TempoAPI

struct TagRow: View {
    let tag: SessionTag

    var body: some View {
        Label {
            VStack(alignment: .leading) {
                Text(tag.title)
                if let preset = tag.preset {
                    Text("Preset: \(preset.sessionMinutes) / \(preset.shortBreakMinutes) / \(preset.longBreakMinutes) min")
                        .font(.subheadline)
                        .foregroundStyle(.secondary)
                }
            }
        } icon: {
            TagSwatch(color: tag.color)
        }
    }
}
