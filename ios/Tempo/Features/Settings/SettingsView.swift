import SwiftUI
import TempoAPI

struct SettingsView: View {
    @Environment(AccountSession.self) private var session
    @Environment(SyncStore.self) private var store

    var body: some View {
        @Bindable var session = session
        @Bindable var store = store

        Form {
            Section("Timer") {
                if let tag = store.selectedTag, let preset = tag.preset {
                    PresetActiveRow(tag: tag)
                    TimerSettingsRows(timer: .constant(preset))
                        .disabled(true)
                } else {
                    TimerSettingsRows(timer: $store[setting: \.timer])
                }
            }
            Section("Sounds") {
                SoundRows(title: "Session Complete", sound: $store[setting: \.sessionCompleteSound])
                SoundRows(title: "Break Complete", sound: $store[setting: \.breakCompleteSound])
            }
            Section("General") {
                Picker("Appearance", selection: $store[setting: \.appearance]) {
                    ForEach(Appearance.allCases, id: \.self) { appearance in
                        Text(appearance.title)
                    }
                }
                NavigationLink {
                    ManageTagsView()
                } label: {
                    LabeledContent("Tags", value: store.tags.count, format: .number)
                }
            }
            Section("Account") {
                Text(session.accountLabel)
                Button("Sign out") {
                    Task { await session.signOut() }
                }
            }
        }
        .alert("Couldn't sign out", isPresented: $session.signOutFailed) {
        } message: {
            Text("You're still signed in. Try again.")
        }
    }
}

#Preview {
    NavigationStack {
        SettingsView()
    }
    .environment(AccountSession.preview(signedIn: true))
    .environment(SyncStore.preview())
}

#Preview("Preset active") {
    NavigationStack {
        SettingsView()
    }
    .environment(AccountSession.preview(signedIn: true))
    .environment(SyncStore.preview(presetActive: true))
}
