import SwiftData
import TempoAPI

extension SyncStore {
    static func preview(presetActive: Bool = false) -> SyncStore {
        do {
            let container = try ModelContainer(
                for: StoredRecord.self,
                configurations: ModelConfiguration(isStoredInMemoryOnly: true)
            )
            let store = try SyncStore(container: container, api: PreviewSyncAPI())
            store.addTag(TagDraft(title: "Work"))
            store.addTag(TagDraft(title: "Personal", color: TagColor.green.rawValue))
            store.addTag(TagDraft(
                title: "Study",
                color: TagColor.orange.rawValue,
                preset: TimerSettings(sessionMinutes: 50, shortBreakMinutes: 10, cycleLength: 3)
            ))
            if presetActive {
                store.selectTag(store.tags.last?.id)
            }
            return store
        } catch {
            fatalError("The preview store can't open: \(error)")
        }
    }
}
