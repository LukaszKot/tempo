import SwiftData
import TempoAPI

extension TimerStore {
    static func preview(
        settings: TimerSettings = TimerSettings(),
        title: String = defaultTitle,
        actions: [TimerAction] = []
    ) -> TimerStore {
        do {
            let container = try ModelContainer(
                for: StoredRecord.self,
                configurations: ModelConfiguration(isStoredInMemoryOnly: true)
            )
            let store = try TimerStore(container: container, settings: settings)
            store.rename(title)
            actions.forEach(store.act)
            return store
        } catch {
            fatalError("The preview timer can't open: \(error)")
        }
    }
}
