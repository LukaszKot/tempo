import SwiftUI
import TempoAPI

struct SoundRows: View {
    let title: LocalizedStringResource
    @Binding var sound: PhaseEndSound

    var body: some View {
        Picker(selection: $sound.sound) {
            ForEach(PhaseEndSound.Sound.allCases, id: \.self) { sound in
                Text(sound.title)
            }
        } label: {
            Text(title)
        }
        if sound.sound != .none {
            VolumeSlider(title: Text("\(Text(title)) volume"), volume: $sound.volume)
        }
    }
}

#Preview {
    @Previewable @State var sound = PhaseEndSound(sound: .bell)

    Form {
        SoundRows(title: "Session Complete", sound: $sound)
    }
}
