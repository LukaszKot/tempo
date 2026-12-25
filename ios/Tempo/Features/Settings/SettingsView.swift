import SwiftUI

struct SettingsView: View {
    @Environment(AccountSession.self) private var session

    var body: some View {
        @Bindable var session = session

        Form {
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
}
