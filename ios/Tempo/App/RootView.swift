import SwiftUI

struct RootView: View {
    @Environment(AccountSession.self) private var session

    var body: some View {
        if session.isSignedIn {
            MainTabView()
                .task { await session.loadMe() }
        } else {
            SignInView()
        }
    }
}

#Preview("Signed out") {
    RootView()
        .environment(AccountSession.preview(signedIn: false))
}

#Preview("Signed in") {
    RootView()
        .environment(AccountSession.preview(signedIn: true))
}
