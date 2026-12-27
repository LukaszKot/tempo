import SwiftUI

struct VolumeSlider: View {
    let title: Text
    @Binding var volume: Int

    @State private var draft: Double
    @State private var isDragging = false

    init(title: Text, volume: Binding<Int>) {
        self.title = title
        _volume = volume
        _draft = State(initialValue: Double(volume.wrappedValue))
    }

    var body: some View {
        Slider(value: $draft, in: 0...100) {
            title
        } minimumValueLabel: {
            Image(systemName: "speaker.fill")
                .accessibilityHidden(true)
        } maximumValueLabel: {
            Image(systemName: "speaker.wave.3.fill")
                .accessibilityHidden(true)
        } onEditingChanged: { isEditing in
            isDragging = isEditing
            save()
        }
        .foregroundStyle(.secondary)
        .onChange(of: draft, save)
        .onChange(of: volume) { draft = Double(volume) }
    }

    private func save() {
        let rounded = Int(draft.rounded())
        if !isDragging, rounded != volume {
            volume = rounded
        }
    }
}
