import Foundation
import SwiftData
import TempoAPI

struct AccountStores {
    let sync: SyncStore
    let timer: TimerStore

    init(container: ModelContainer, api: any SyncAPI, now: @escaping () -> Date = Date.init) throws {
        sync = try SyncStore(container: container, api: api, now: now)
        timer = try TimerStore(container: container, settings: sync.timerSettings, now: now)
    }

    init(sync: SyncStore, timer: TimerStore) {
        self.sync = sync
        self.timer = timer
    }
}
