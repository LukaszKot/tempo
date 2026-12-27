import SwiftUI
import TempoAPI

struct PresetActiveRow: View {
    let tag: SessionTag

    @State private var isEditing = false

    var body: some View {
        VStack(alignment: .leading, spacing: 4) {
            Label {
                Text("Preset active")
                    .font(.headline)
            } icon: {
                TagSwatch(color: tag.color)
            }
            Text("\(tag.title) sets these while it’s selected. Deselect it to use your own settings.")
                .font(.subheadline)
                .foregroundStyle(.secondary)
        }
        .accessibilityElement(children: .combine)
        Button("Edit \(tag.title)") {
            isEditing = true
        }
        .sheet(isPresented: $isEditing) {
            TagEditView(tag: tag)
        }
    }
}
