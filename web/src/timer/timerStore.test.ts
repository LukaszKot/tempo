import { afterEach, beforeEach, expect, it, vi } from 'vitest'
import { defaultSettings, timerSettingsOf } from '../sync/records'
import { TimerStore } from './timerStore'

const settings = timerSettingsOf(defaultSettings)
const minute = 60_000
const stops: (() => void)[] = []

function open(accountId = 'ada') {
  const store = new TimerStore(accountId, settings)
  stops.push(store.run())
  return store
}

function remaining(store: TimerStore) {
  return store.getSnapshot().status.remainingSeconds
}

beforeEach(() => {
  vi.useFakeTimers({ now: Date.parse('2026-01-01T09:00:00Z') })
  localStorage.clear()
})

afterEach(() => {
  stops.splice(0).forEach((stop) => stop())
  vi.useRealTimers()
})

it('starts as a pending Session named Session', () => {
  const { status, title } = open().getSnapshot()

  expect(title).toBe('Session')
  expect(status).toMatchObject({ phase: 'session', state: 'pending' })
  expect(status.remainingSeconds).toBe(1500)
})

it('counts down once a second while running', () => {
  const store = open()
  const listener = vi.fn()
  store.subscribe(listener)
  store.act({ type: 'start' })
  listener.mockClear()

  vi.advanceTimersByTime(3_000)

  expect(remaining(store)).toBe(1497)
  expect(listener).toHaveBeenCalledTimes(3)
})

it('does not tick while paused', () => {
  const store = open()
  store.act({ type: 'start' })
  vi.advanceTimersByTime(1_000)
  store.act({ type: 'stop' })
  const listener = vi.fn()
  store.subscribe(listener)

  vi.advanceTimersByTime(minute)

  expect(remaining(store)).toBe(1499)
  expect(listener).not.toHaveBeenCalled()
})

it('moves to the pending break when the Session ends', () => {
  const store = open()
  store.act({ type: 'start' })

  vi.advanceTimersByTime(25 * minute)

  expect(store.getSnapshot().status).toMatchObject({
    phase: 'shortBreak',
    state: 'pending',
    remainingSeconds: 300,
  })
})

it('keeps the timer and title when the app is opened again', () => {
  const store = open()
  store.rename('Write report')
  store.act({ type: 'start' })
  stops.splice(0).forEach((stop) => stop())
  vi.setSystemTime(Date.now() + 10 * minute)

  const reopened = open()

  expect(reopened.getSnapshot().title).toBe('Write report')
  expect(reopened.getSnapshot().status.state).toBe('running')
  expect(remaining(reopened)).toBe(900)
})

it('catches up on a phase that ended while the app was closed', () => {
  const store = open()
  store.act({ type: 'start' })
  stops.splice(0).forEach((stop) => stop())
  vi.setSystemTime(Date.now() + 60 * minute)

  expect(open().getSnapshot().status).toMatchObject({
    phase: 'shortBreak',
    state: 'pending',
  })
})

it('catches up when the tab becomes visible', () => {
  const store = open()
  store.act({ type: 'start' })
  vi.setSystemTime(Date.now() + 10 * minute)

  document.dispatchEvent(new Event('visibilitychange'))

  expect(remaining(store)).toBe(900)
})

it('follows a change made in another tab', () => {
  const first = open()
  const second = open()
  const listener = vi.fn()
  second.subscribe(listener)

  first.rename('Write report')
  first.act({ type: 'start' })
  window.dispatchEvent(new StorageEvent('storage', { key: 'tempo.timer.ada' }))

  expect(listener).toHaveBeenCalled()
  expect(second.getSnapshot()).toMatchObject({
    title: 'Write report',
    status: { state: 'running' },
  })
})

it("applies an action to another tab's latest change", () => {
  const first = open()
  const second = open()

  first.act({ type: 'next' })
  second.act({ type: 'start' })

  expect(second.getSnapshot().status).toMatchObject({
    phase: 'shortBreak',
    state: 'running',
  })
})

it('keeps one timer per account', () => {
  open('ada').act({ type: 'start' })

  expect(open('grace').getSnapshot().status.state).toBe('pending')
})

it('applies changed settings to a pending Session', () => {
  const store = open()

  store.act({
    type: 'changeSettings',
    settings: { ...settings, sessionMinutes: 50 },
  })

  expect(remaining(store)).toBe(3000)
})

it('trims the title and resets an empty one to Session', () => {
  const store = open()

  store.rename('  Write report ')
  expect(store.getSnapshot().title).toBe('Write report')

  store.rename('   ')
  expect(store.getSnapshot().title).toBe('Session')
})
