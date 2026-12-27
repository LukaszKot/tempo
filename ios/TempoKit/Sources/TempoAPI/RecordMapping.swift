extension AccountSettings {
    init(_ record: Components.Schemas.SettingsRecord) {
        self.init(
            timer: TimerSettings(
                sessionMinutes: Int(record.sessionMinutes),
                shortBreakMinutes: Int(record.shortBreakMinutes),
                longBreakMinutes: Int(record.longBreakMinutes),
                cycleLength: Int(record.cycleLength),
                autoStartBreaks: record.autoStartBreaks,
                autoStartSessions: record.autoStartSessions
            ),
            sessionCompleteSound: PhaseEndSound(
                sound: PhaseEndSound.Sound(rawValue: record.sessionCompleteSound) ?? .bell,
                volume: Int(record.sessionCompleteVolume)
            ),
            breakCompleteSound: PhaseEndSound(
                sound: PhaseEndSound.Sound(rawValue: record.breakCompleteSound) ?? .chime,
                volume: Int(record.breakCompleteVolume)
            ),
            appearance: Appearance(rawValue: record.appearance) ?? .system,
            updatedAt: record.updatedAt
        )
    }
}

extension Components.Schemas.ChangeSettingsCommand {
    init(_ settings: AccountSettings) {
        self.init(
            updatedAt: settings.updatedAt,
            sessionMinutes: Int32(settings.timer.sessionMinutes),
            shortBreakMinutes: Int32(settings.timer.shortBreakMinutes),
            longBreakMinutes: Int32(settings.timer.longBreakMinutes),
            cycleLength: Int32(settings.timer.cycleLength),
            autoStartBreaks: settings.timer.autoStartBreaks,
            autoStartSessions: settings.timer.autoStartSessions,
            sessionCompleteSound: settings.sessionCompleteSound.sound.rawValue,
            sessionCompleteVolume: Int32(settings.sessionCompleteSound.volume),
            breakCompleteSound: settings.breakCompleteSound.sound.rawValue,
            breakCompleteVolume: Int32(settings.breakCompleteSound.volume),
            appearance: settings.appearance.rawValue
        )
    }
}

extension TagChanges {
    init(_ changes: Components.Schemas.TagChanges) {
        self.init(cursor: changes.cursor, tags: changes.tags.map { SessionTag($0) })
    }
}

extension SessionTag {
    init(_ record: Components.Schemas.TagRecord) {
        self.init(
            id: record.id,
            title: record.title,
            color: record.color,
            order: Int(record.order),
            preset: record.preset.map { preset in
                TimerSettings(
                    sessionMinutes: Int(preset.sessionMinutes),
                    shortBreakMinutes: Int(preset.shortBreakMinutes),
                    longBreakMinutes: Int(preset.longBreakMinutes),
                    cycleLength: Int(preset.cycleLength),
                    autoStartBreaks: preset.autoStartBreaks,
                    autoStartSessions: preset.autoStartSessions
                )
            },
            updatedAt: record.updatedAt,
            isDeleted: record.deleted
        )
    }
}

extension Components.Schemas.TagRecord {
    init(_ tag: SessionTag) {
        self.init(
            id: tag.id,
            title: tag.title,
            color: tag.color,
            order: Int32(tag.order),
            preset: tag.preset.map { preset in
                .init(
                    sessionMinutes: Int32(preset.sessionMinutes),
                    shortBreakMinutes: Int32(preset.shortBreakMinutes),
                    longBreakMinutes: Int32(preset.longBreakMinutes),
                    cycleLength: Int32(preset.cycleLength),
                    autoStartBreaks: preset.autoStartBreaks,
                    autoStartSessions: preset.autoStartSessions
                )
            },
            updatedAt: tag.updatedAt,
            deleted: tag.isDeleted
        )
    }
}
