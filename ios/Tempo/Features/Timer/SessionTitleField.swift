import SwiftUI

struct SessionTitleField: View {
    @Environment(TimerStore.self) private var timer
    @Environment(\.scenePhase) private var scenePhase
    @State private var draft = ""
    @FocusState private var isFocused: Bool

    var body: some View {
        TextField("Session title", text: $draft)
            .font(.title2)
            .bold()
            .multilineTextAlignment(.center)
            .submitLabel(.done)
            .focused($isFocused)
            .frame(minHeight: 44)
            .onChange(of: timer.title, initial: true, showTitle)
            .onChange(of: isFocused, saveWhenDone)
            .onChange(of: scenePhase, saveWhenLeaving)
            .onDisappear(perform: save)
    }

    private func showTitle() {
        draft = timer.title
    }

    private func saveWhenDone() {
        if !isFocused {
            save()
        }
    }

    private func saveWhenLeaving() {
        if scenePhase != .active {
            save()
        }
    }

    private func save() {
        if draft != timer.title {
            timer.rename(draft)
            showTitle()
        }
    }
}
