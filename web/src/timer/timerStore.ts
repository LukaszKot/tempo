import type { TimerSettings } from '../sync/records'
import {
  applyAction,
  createTimer,
  type LiveTimer,
  type TimerAction,
} from './timer'

export const defaultTitle = 'Session'

export type TimerSnapshot = LiveTimer & { title: string }

export class TimerStore {
  private readonly key: string
  private readonly now: () => number
  private readonly listeners = new Set<() => void>()
  private snapshot: TimerSnapshot
  private timeout: ReturnType<typeof setTimeout> | undefined
  private isRunning = false

  constructor(
    accountId: string,
    settings: TimerSettings,
    now: () => number = Date.now,
  ) {
    this.key = `tempo.timer.${accountId}`
    this.now = now
    this.snapshot = { ...createTimer(settings), title: defaultTitle }
    this.snapshot = this.advanced(this.load())
  }

  getSnapshot = (): TimerSnapshot => this.snapshot

  subscribe = (listener: () => void): (() => void) => {
    this.listeners.add(listener)
    return () => this.listeners.delete(listener)
  }

  run(): () => void {
    this.isRunning = true
    window.addEventListener('storage', this.followOtherTab)
    document.addEventListener('visibilitychange', this.tick)
    this.tick()

    return () => {
      this.isRunning = false
      clearTimeout(this.timeout)
      window.removeEventListener('storage', this.followOtherTab)
      document.removeEventListener('visibilitychange', this.tick)
    }
  }

  act(action: TimerAction): void {
    const current = this.load()
    this.save({ ...current, ...applyAction(current, action, this.now()) })
  }

  rename(title: string): void {
    this.save({
      ...this.advanced(this.load()),
      title: title.trim() || defaultTitle,
    })
  }

  private readonly followOtherTab = ({ key }: StorageEvent) => {
    if (key === this.key) {
      this.tick()
    }
  }

  private readonly tick = () => {
    const stored = this.load()
    const advanced = this.advanced(stored)
    if (advanced.status.willCompleteAt === stored.status.willCompleteAt) {
      this.show(advanced)
    } else {
      this.save(advanced)
    }
  }

  private advanced(snapshot: TimerSnapshot): TimerSnapshot {
    return {
      ...snapshot,
      ...applyAction(snapshot, { type: 'tick' }, this.now()),
    }
  }

  private load(): TimerSnapshot {
    const stored = localStorage.getItem(this.key)
    return stored ? (JSON.parse(stored) as TimerSnapshot) : this.snapshot
  }

  private save(snapshot: TimerSnapshot) {
    localStorage.setItem(this.key, JSON.stringify(snapshot))
    this.show(snapshot)
  }

  private show(snapshot: TimerSnapshot) {
    this.snapshot = snapshot
    this.scheduleTick()
    this.listeners.forEach((listener) => listener())
  }

  private scheduleTick() {
    clearTimeout(this.timeout)
    const { willCompleteAt } = this.snapshot.status
    if (this.isRunning && willCompleteAt !== null) {
      const untilNextSecond = (willCompleteAt - this.now()) % 1000 || 1000
      this.timeout = setTimeout(this.tick, untilNextSecond)
    }
  }
}
