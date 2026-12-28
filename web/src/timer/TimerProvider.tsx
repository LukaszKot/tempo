import { useEffect, useMemo, useState, type ReactNode } from 'react'
import { effectiveTimerSettings } from '../sync/records'
import { useSynced } from '../sync/syncContext'
import { TimerContext } from './timerContext'
import { TimerStore } from './timerStore'

type Props = { accountId: string; children: ReactNode }

export default function TimerProvider({ accountId, children }: Props) {
  const { settings, selectedTag } = useSynced()
  const {
    sessionMinutes,
    shortBreakMinutes,
    longBreakMinutes,
    cycleLength,
    autoStartBreaks,
    autoStartSessions,
  } = effectiveTimerSettings(settings, selectedTag)
  const effective = useMemo(
    () => ({
      sessionMinutes,
      shortBreakMinutes,
      longBreakMinutes,
      cycleLength,
      autoStartBreaks,
      autoStartSessions,
    }),
    [
      sessionMinutes,
      shortBreakMinutes,
      longBreakMinutes,
      cycleLength,
      autoStartBreaks,
      autoStartSessions,
    ],
  )
  const [store] = useState(() => new TimerStore(accountId, effective))

  useEffect(() => store.run(), [store])
  useEffect(
    () => store.act({ type: 'changeSettings', settings: effective }),
    [store, effective],
  )

  return <TimerContext value={store}>{children}</TimerContext>
}
