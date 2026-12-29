import SwiftUI

struct SignedInView: View {
    let stores: AccountStores

    @Environment(AccountSession.self) private var session
    @Environment(\.scenePhase) private var scenePhase

    private var store: SyncStore { stores.sync }
    private var timer: TimerStore { stores.timer }

    var body: some View {
        MainTabView()
            .environment(store)
            .environment(timer)
            .preferredColorScheme(store.settings.appearance.colorScheme)
            .task { await session.loadMe() }
            .task(id: scenePhase) { await syncWhenActive() }
            .task(id: store.editCount) { await syncAfterEdit() }
    }

    private func syncWhenActive() async {
        if scenePhase == .active {
            await session.sync()
        }
    }

    private func syncAfterEdit() async {
        guard store.editCount > 0, (try? await Task.sleep(for: .seconds(1))) != nil else {
            return
        }
        await session.sync()
    }
}
