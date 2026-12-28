import type { TimerSettings } from '../sync/records'
import { createTimer, type LiveTimer, type TimerAction } from './timer'

export const defaultTitle = 'Session'

export type TimerSnapshot = LiveTimer & { title: string }

export class TimerStore {
  private readonly snapshot: TimerSnapshot

  constructor(
    _accountId: string,
    settings: TimerSettings,
    _now: () => number = Date.now,
  ) {
    this.snapshot = { ...createTimer(settings), title: '' }
  }

  getSnapshot = (): TimerSnapshot => this.snapshot

  subscribe = (_listener: () => void): (() => void) => {
    return () => {}
  }

  run(): () => void {
    return () => {}
  }

  act(_action: TimerAction): void {}

  rename(_title: string): void {}
}
