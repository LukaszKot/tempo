import WidgetKit

struct TempoIconProvider: TimelineProvider {
    func placeholder(in context: Context) -> TempoIconEntry {
        TempoIconEntry(date: .now)
    }

    func getSnapshot(in context: Context, completion: @escaping (TempoIconEntry) -> Void) {
        completion(TempoIconEntry(date: .now))
    }

    func getTimeline(in context: Context, completion: @escaping (Timeline<TempoIconEntry>) -> Void) {
        completion(Timeline(entries: [TempoIconEntry(date: .now)], policy: .never))
    }
}
