import SwiftUI

struct DurationSheet: View {
    let phase: TimerPhase

    @Environment(TimerStore.self) private var timer
    @Environment(\.dismiss) private var dismiss
    @ScaledMetric private var presetWidth = 76.0
    @State private var minutes: Int

    init(phase: TimerPhase, minutes: Int) {
        self.phase = phase
        _minutes = State(initialValue: minutes)
    }

    var body: some View {
        NavigationStack {
            ScrollView {
                VStack {
                    Text("Sets the time left, just this once. Your settings stay the same.")
                        .font(.subheadline)
                        .foregroundStyle(.secondary)
                        .frame(maxWidth: .infinity, alignment: .leading)
                    LazyVGrid(columns: [GridItem(.adaptive(minimum: presetWidth))]) {
                        ForEach(phase.presets, id: \.self) { preset in
                            Button {
                                set(preset)
                            } label: {
                                Text("\(preset) min")
                                    .lineLimit(1)
                                    .frame(maxWidth: .infinity, minHeight: 32)
                            }
                        }
                    }
                    .buttonStyle(.bordered)
                    .tint(.primary)
                    Picker("Minutes", selection: $minutes) {
                        ForEach(1...90, id: \.self) { minutes in
                            Text("\(minutes) min")
                        }
                    }
                    .pickerStyle(.wheel)
                }
                .padding(.horizontal)
            }
            .scrollBounceBehavior(.basedOnSize)
            .navigationTitle(Text("Set \(Text(phase.title)) time"))
            .navigationBarTitleDisplayMode(.inline)
            .toolbar {
                ToolbarItem(placement: .cancellationAction) {
                    Button("Cancel", role: .cancel) {
                        dismiss()
                    }
                }
                ToolbarItem(placement: .confirmationAction) {
                    Button("Set time") {
                        set(minutes)
                    }
                }
            }
        }
        .presentationDetents([.medium, .large])
    }

    private func set(_ minutes: Int) {
        timer.act(.setDuration(minutes: minutes))
        dismiss()
    }
}

#Preview {
    DurationSheet(phase: .session, minutes: 25)
        .environment(TimerStore.preview())
}
