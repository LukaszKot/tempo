import TempoAPI

struct TagDraft: Equatable {
    var title = ""
    var color = TagColor.blue.rawValue
    var preset: TimerSettings?
}

extension TagDraft {
    init(_ tag: SessionTag) {
        self.init(title: tag.title, color: tag.color, preset: tag.preset)
    }
}
