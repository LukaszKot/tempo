import SwiftUI

@main
struct TempoApp: App {
    @State private var session: AccountSession

    init() {
        do {
            _session = State(initialValue: try .live())
        } catch {
            fatalError("Tempo can't start: \(error). See ios/README.md.")
        }
    }

    var body: some Scene {
        WindowGroup {
            RootView()
                .environment(session)
        }
    }
}
