import SwiftUI

struct MainTabView: View {
    @State private var selection = AppTab.timer

    var body: some View {
        TabView(selection: $selection) {
            ForEach(AppTab.allCases) { tab in
                Tab(value: tab) {
                    NavigationStack {
                        tab.content
                            .navigationTitle(Text(tab.title))
                    }
                } label: {
                    Label {
                        Text(tab.title)
                    } icon: {
                        Image(systemName: tab.systemImage)
                    }
                }
            }
        }
    }
}

#Preview {
    MainTabView()
        .environment(AccountSession.preview(signedIn: true))
        .environment(SyncStore.preview())
        .environment(TimerStore.preview())
}
