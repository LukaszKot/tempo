import { createContext, useContext, useSyncExternalStore } from 'react'
import type { TimerStore } from './timerStore'

export const TimerContext = createContext<TimerStore | null>(null)

export function useTimer() {
  const store = useContext(TimerContext)
  if (!store) {
    throw new Error('useTimer needs a TimerProvider.')
  }
  const snapshot = useSyncExternalStore(store.subscribe, store.getSnapshot)
  return { store, ...snapshot }
}
