import type { TimerSettings } from '../sync/records'

export type Phase = 'session' | 'shortBreak' | 'longBreak'

export type TimerStatus = {
  phase: Phase
  state: 'pending' | 'running' | 'paused'
  cycleProgress: number
  remainingSeconds: number
  willCompleteAt: number | null
}

export type LiveTimer = { settings: TimerSettings; status: TimerStatus }

export type TimerAction =
  | {
      type: 'start' | 'stop' | 'skip' | 'next' | 'previous' | 'restart' | 'tick'
    }
  | { type: 'setDuration'; minutes: number }
  | { type: 'changeSettings'; settings: TimerSettings }

export function createTimer(settings: TimerSettings): LiveTimer {
  return {
    settings,
    status: {
      phase: 'session',
      state: 'pending',
      cycleProgress: 1,
      remainingSeconds: 0,
      willCompleteAt: null,
    },
  }
}

export function applyAction(
  timer: LiveTimer,
  _action: TimerAction,
  _now: number,
): LiveTimer {
  return timer
}
