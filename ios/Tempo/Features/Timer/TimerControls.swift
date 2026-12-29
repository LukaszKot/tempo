import SwiftUI

struct TimerControls: View {
    @Environment(TimerStore.self) private var timer
    @Environment(\.dynamicTypeSize) private var dynamicTypeSize

    private var isRunning: Bool {
        timer.status.state == .running
    }

    private var columns: [GridItem] {
        Array(
            repeating: GridItem(.flexible(), alignment: .top),
            count: dynamicTypeSize.isAccessibilitySize ? 2 : 4
        )
    }

    var body: some View {
        VStack(spacing: 24) {
            Button(action: startOrStop) {
                Text(isRunning ? "Stop" : "Start")
                    .font(.title3)
                    .bold()
                    .foregroundStyle(.background)
                    .frame(minWidth: 144)
            }
            .buttonStyle(.borderedProminent)
            .buttonBorderShape(.capsule)
            .controlSize(.extraLarge)
            .tint(timer.status.phase.color)

            LazyVGrid(columns: columns) {
                Button("Previous", systemImage: "backward.end") { timer.act(.previous) }
                Button("Restart cycle", systemImage: "arrow.counterclockwise") { timer.act(.restart) }
                Button("Skip", systemImage: "forward") { timer.act(.skip) }
                Button("Next", systemImage: "forward.end") { timer.act(.next) }
            }
            .labelStyle(IconAboveCaptionLabelStyle())
            .buttonStyle(.plain)
            .foregroundStyle(.secondary)
        }
    }

    private func startOrStop() {
        timer.act(isRunning ? .stop : .start)
    }
}
