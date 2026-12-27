import SwiftUI

struct MinutesPicker: View {
    let title: LocalizedStringResource
    let presets: [Int]
    @Binding var minutes: Int

    @State private var hasChosenCustom = false

    private var isCustom: Bool {
        hasChosenCustom || !presets.contains(minutes)
    }

    private var choice: Binding<Int?> {
        Binding {
            isCustom ? nil : minutes
        } set: { chosen in
            hasChosenCustom = chosen == nil
            if let chosen {
                minutes = chosen
            }
        }
    }

    var body: some View {
        Picker(selection: choice) {
            ForEach(presets, id: \.self) { preset in
                Text("\(preset) min").tag(Int?.some(preset))
            }
            Text("Custom").tag(Int?.none)
        } label: {
            Text(title)
        }
        if isCustom {
            Stepper(value: $minutes, in: 1...90) {
                Text("\(minutes) min")
                    .monospacedDigit()
            }
            .accessibilityLabel(Text("\(Text(title)) minutes"))
            .accessibilityValue(Text("\(minutes) min"))
        }
    }
}
