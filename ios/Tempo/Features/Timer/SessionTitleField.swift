import SwiftUI

struct SessionTitleField: View {
    @Environment(TimerStore.self) private var timer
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

    private func save() {
        if draft != timer.title {
            timer.rename(draft)
            showTitle()
        }
    }
}
