import Foundation
import Observation
import SwiftData
import TempoAPI

@Observable
final class SyncStore {
    private(set) var settings = AccountSettings()
    private(set) var tags: [SessionTag] = []
    private(set) var editCount = 0

    var selectedTag: SessionTag? { nil }

    var timerSettings: TimerSettings { settings.timer }

    init(container: ModelContainer, api: any SyncAPI, now: @escaping () -> Date = Date.init) throws {}

    func changeSettings(_ change: (inout AccountSettings) -> Void) {}

    func addTag(_ draft: TagDraft) {}

    func editTag(_ id: SessionTag.ID, _ draft: TagDraft) {}

    func deleteTag(_ id: SessionTag.ID) {}

    func moveTags(from source: IndexSet, to destination: Int) {}

    func selectTag(_ id: SessionTag.ID?) {}

    func sync() async throws {}
}
