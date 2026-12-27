import { describe, expect, it } from 'vitest'
import {
  defaultSettings,
  editTime,
  effectiveTimerSettings,
  type Tag,
  type TimerSettings,
} from './records'

const preset: TimerSettings = {
  sessionMinutes: 50,
  shortBreakMinutes: 10,
  longBreakMinutes: 20,
  cycleLength: 3,
  autoStartBreaks: true,
  autoStartSessions: false,
}

const work: Tag = {
  id: 'work',
  title: 'Work',
  color: '#1E88E5',
  order: 0,
  preset: null,
  updatedAt: 0,
  deleted: false,
}

describe('editTime', () => {
  it('is the current time', () => {
    expect(editTime(5, 100)).toBe(100)
  })

  it('is later than the version being edited, even when the clock is behind', () => {
    expect(editTime(100, 5)).toBe(101)
    expect(editTime(100, 100)).toBe(101)
  })
})

describe('effectiveTimerSettings', () => {
  it("is the selected tag's preset", () => {
    expect(
      effectiveTimerSettings(defaultSettings, { ...work, preset }),
    ).toEqual(preset)
  })

  it("is the user's own settings without a tag or a preset", () => {
    expect(effectiveTimerSettings(defaultSettings, null)).toMatchObject({
      sessionMinutes: 25,
      cycleLength: 4,
    })
    expect(effectiveTimerSettings(defaultSettings, work)).toMatchObject({
      sessionMinutes: 25,
      cycleLength: 4,
    })
  })
})
