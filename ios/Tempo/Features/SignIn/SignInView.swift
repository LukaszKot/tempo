import SwiftUI

struct SignInView: View {
    @Environment(AccountSession.self) private var session

    var body: some View {
        ContentUnavailableView {
            Label {
                Text("Tempo")
            } icon: {
                Image(systemName: "timer")
                    .foregroundStyle(.tint)
            }
        } description: {
            if session.signInFailed {
                Text("Couldn't sign in. Check your connection and try again.")
            } else {
                Text("Sign in to use your timer on iPhone and the web.")
            }
        } actions: {
            Button("Sign in") {
                Task { await session.signIn() }
            }
            .buttonStyle(.glassProminent)
            .controlSize(.large)
            .disabled(session.isSigningIn)
        }
    }
}

#Preview {
    SignInView()
        .environment(AccountSession.preview(signedIn: false))
}
