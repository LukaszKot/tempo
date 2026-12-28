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

type Position = Pick<TimerStatus, 'phase' | 'cycleProgress'>

export function createTimer(settings: TimerSettings): LiveTimer {
  return { settings, status: pending(firstSession, settings) }
}

export function applyAction(
  timer: LiveTimer,
  action: TimerAction,
  now: number,
): LiveTimer {
  const { settings } = timer
  const status = advance(timer, now)

  switch (action.type) {
    case 'start':
      return { settings, status: start(status, now) }
    case 'stop':
      return { settings, status: stop(status) }
    case 'skip':
      return {
        settings,
        status: enter(next(status, settings), settings, now),
      }
    case 'next':
      return { settings, status: pending(next(status, settings), settings) }
    case 'previous':
      return { settings, status: pending(previous(status), settings) }
    case 'restart':
      return { settings, status: pending(firstSession, settings) }
    case 'setDuration':
      return { settings, status: setRemaining(status, action.minutes, now) }
    case 'changeSettings':
      return {
        settings: action.settings,
        status: changeSettings(status, settings, action.settings),
      }
    case 'tick':
      return { settings, status }
  }
}

const firstSession: Position = { phase: 'session', cycleProgress: 1 }

function secondsOf(phase: Phase, settings: TimerSettings): number {
  const minutes = {
    session: settings.sessionMinutes,
    shortBreak: settings.shortBreakMinutes,
    longBreak: settings.longBreakMinutes,
  }
  return minutes[phase] * 60
}

function next(
  { phase, cycleProgress }: Position,
  { cycleLength }: TimerSettings,
): Position {
  switch (phase) {
    case 'session':
      return {
        phase: cycleProgress >= cycleLength ? 'longBreak' : 'shortBreak',
        cycleProgress,
      }
    case 'shortBreak':
      return {
        phase: 'session',
        cycleProgress: Math.min(cycleProgress + 1, cycleLength),
      }
    case 'longBreak':
      return firstSession
  }
}

function previous({ phase, cycleProgress }: Position): Position {
  if (phase !== 'session') {
    return { phase: 'session', cycleProgress }
  }
  return cycleProgress > 1
    ? { phase: 'shortBreak', cycleProgress: cycleProgress - 1 }
    : firstSession
}

function pending(
  { phase, cycleProgress }: Position,
  settings: TimerSettings,
): TimerStatus {
  return {
    phase,
    state: 'pending',
    cycleProgress,
    remainingSeconds: secondsOf(phase, settings),
    willCompleteAt: null,
  }
}

function start(status: TimerStatus, now: number): TimerStatus {
  return status.state === 'running'
    ? status
    : {
        ...status,
        state: 'running',
        willCompleteAt: now + status.remainingSeconds * 1000,
      }
}

function stop(status: TimerStatus): TimerStatus {
  return status.state === 'running'
    ? { ...status, state: 'paused', willCompleteAt: null }
    : status
}

function enter(
  position: Position,
  settings: TimerSettings,
  startAt: number,
): TimerStatus {
  const autoStarts =
    position.phase === 'session'
      ? settings.autoStartSessions
      : settings.autoStartBreaks
  const status = pending(position, settings)
  return autoStarts ? start(status, startAt) : status
}

function advance({ settings, status }: LiveTimer, now: number): TimerStatus {
  let current = status
  while (current.willCompleteAt !== null && current.willCompleteAt <= now) {
    current = enter(next(current, settings), settings, current.willCompleteAt)
  }
  return current.willCompleteAt === null
    ? current
    : {
        ...current,
        remainingSeconds: Math.ceil((current.willCompleteAt - now) / 1000),
      }
}

function setRemaining(
  status: TimerStatus,
  minutes: number,
  now: number,
): TimerStatus {
  const remainingSeconds = minutes * 60
  return {
    ...status,
    remainingSeconds,
    willCompleteAt:
      status.state === 'running' ? now + remainingSeconds * 1000 : null,
  }
}

function changeSettings(
  status: TimerStatus,
  from: TimerSettings,
  to: TimerSettings,
): TimerStatus {
  const { phase, state } = status
  const position = {
    phase,
    cycleProgress:
      phase === 'longBreak'
        ? to.cycleLength
        : Math.min(status.cycleProgress, to.cycleLength),
  }
  return state === 'pending' && secondsOf(phase, from) !== secondsOf(phase, to)
    ? pending(position, to)
    : { ...status, ...position }
}
