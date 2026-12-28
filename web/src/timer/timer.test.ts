import { describe, expect, it } from 'vitest'
import type { TimerSettings } from '../sync/records'
import {
  applyAction,
  createTimer,
  type TimerAction,
  type TimerStatus,
} from './timer'

type VectorStatus = Omit<TimerStatus, 'willCompleteAt'> & {
  willCompleteAt: string | null
}

type VectorFile = {
  description: string
  cases: {
    name: string
    settings: TimerSettings
    given: VectorStatus
    when: {
      action: TimerAction['type']
      at: string
      minutes?: number
      settings?: TimerSettings
    }
    then: VectorStatus
  }[]
}

const files = import.meta.glob<VectorFile>(
  '../../../spec/timer-vectors/*.json',
  { eager: true, import: 'default' },
)

function status({ willCompleteAt, ...rest }: VectorStatus): TimerStatus {
  return {
    ...rest,
    willCompleteAt: willCompleteAt === null ? null : Date.parse(willCompleteAt),
  }
}

it('finds the vectors', () => {
  expect(Object.keys(files)).toHaveLength(10)
})

describe.each(Object.values(files))('$description', ({ cases }) => {
  it.each(cases)('$name', ({ settings, given, when, then }) => {
    const { action, at, ...values } = when

    const timer = applyAction(
      { settings, status: status(given) },
      { type: action, ...values } as TimerAction,
      Date.parse(at),
    )

    expect(timer).toEqual({
      settings: values.settings ?? settings,
      status: status(then),
    })
  })
})

it('starts as a pending Session 1', () => {
  const settings: TimerSettings = {
    sessionMinutes: 25,
    shortBreakMinutes: 5,
    longBreakMinutes: 30,
    cycleLength: 4,
    autoStartBreaks: false,
    autoStartSessions: false,
  }

  expect(createTimer(settings).status).toEqual({
    phase: 'session',
    state: 'pending',
    cycleProgress: 1,
    remainingSeconds: 1500,
    willCompleteAt: null,
  })
})
