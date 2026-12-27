export const sounds = ['none', 'bell', 'chime', 'digital', 'marimba'] as const
export type Sound = (typeof sounds)[number]

export type Appearance = 'system' | 'light' | 'dark'

export type TimerSettings = {
  sessionMinutes: number
  shortBreakMinutes: number
  longBreakMinutes: number
  cycleLength: number
  autoStartBreaks: boolean
  autoStartSessions: boolean
}

export type Settings = TimerSettings & {
  sessionCompleteSound: Sound
  sessionCompleteVolume: number
  breakCompleteSound: Sound
  breakCompleteVolume: number
  appearance: Appearance
  updatedAt: number
}

export type Tag = {
  id: string
  title: string
  color: string
  order: number
  preset: TimerSettings | null
  updatedAt: number
  deleted: boolean
}

export type TagDraft = Pick<Tag, 'title' | 'color' | 'preset'>

export type TagChanges = { cursor: string; tags: Tag[] }

export const defaultSettings: Settings = {
  sessionMinutes: 25,
  shortBreakMinutes: 5,
  longBreakMinutes: 30,
  cycleLength: 4,
  autoStartBreaks: false,
  autoStartSessions: false,
  sessionCompleteSound: 'bell',
  sessionCompleteVolume: 70,
  breakCompleteSound: 'chime',
  breakCompleteVolume: 70,
  appearance: 'system',
  updatedAt: 0,
}

export function editTime(previous: number, now: number): number {
  return Math.max(now, previous + 1)
}

export function effectiveTimerSettings(
  settings: Settings,
  selectedTag: Tag | null,
): TimerSettings {
  return selectedTag?.preset ?? settings
}

export function timerSettingsOf(settings: TimerSettings): TimerSettings {
  return {
    sessionMinutes: settings.sessionMinutes,
    shortBreakMinutes: settings.shortBreakMinutes,
    longBreakMinutes: settings.longBreakMinutes,
    cycleLength: settings.cycleLength,
    autoStartBreaks: settings.autoStartBreaks,
    autoStartSessions: settings.autoStartSessions,
  }
}
