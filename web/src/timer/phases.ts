import type { Phase } from './timer'

export const phaseNames: Record<Phase, string> = {
  session: 'Session',
  shortBreak: 'Short Break',
  longBreak: 'Long Break',
}

export function phaseColor(phase: Phase): 'primary' | 'secondary' {
  return phase === 'session' ? 'primary' : 'secondary'
}
