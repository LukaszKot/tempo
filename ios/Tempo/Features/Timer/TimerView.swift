import SwiftUI
import TempoAPI

struct TimerView: View {
    @Environment(TimerStore.self) private var timer
    @Environment(\.verticalSizeClass) private var verticalSizeClass

    private var layout: AnyLayout {
        verticalSizeClass == .compact
            ? AnyLayout(HStackLayout(spacing: 32))
            : AnyLayout(VStackLayout(spacing: 40))
    }

    var body: some View {
        ScrollView {
            layout {
                VStack {
                    PhaseLabel()
                    ZStack {
                        if timer.status.phase == .session {
                            SessionTitleField()
                        }
                    }
                    .frame(minHeight: 44)
                    CountdownView()
                    CycleDots()
                }
                .frame(maxWidth: .infinity)
                VStack(spacing: 24) {
                    TimerControls()
                    TagMenu()
                }
                .frame(maxWidth: 480)
            }
            .padding()
        }
        .defaultScrollAnchor(.center, for: .alignment)
        .scrollBounceBehavior(.basedOnSize)
        .scrollDismissesKeyboard(.interactively)
        .toolbarVisibility(.hidden, for: .navigationBar)
    }
}

#Preview("Pending") {
    TimerView()
        .environment(SyncStore.preview(presetActive: true))
        .environment(TimerStore.preview())
}

#Preview("Landscape", traits: .landscapeLeft) {
    TimerView()
        .environment(SyncStore.preview())
        .environment(TimerStore.preview(
            settings: TimerSettings(cycleLength: 10),
            title: "Write the quarterly report",
            actions: [.next, .next, .start]
        ))
}

#Preview("Long Break") {
    TimerView()
        .environment(SyncStore.preview())
        .environment(TimerStore.preview(settings: TimerSettings(cycleLength: 1), actions: [.next, .start]))
}
