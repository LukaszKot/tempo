import { createContext, useContext, useSyncExternalStore } from 'react'
import type { Api } from './api'
import type { SyncStore } from './syncStore'

export const SyncContext = createContext<{ api: Api; store: SyncStore } | null>(
  null,
)

export function useSync() {
  const sync = useContext(SyncContext)
  if (!sync) {
    throw new Error('useSync needs a SyncProvider.')
  }
  return sync
}

export function useSynced() {
  const { store } = useSync()
  const snapshot = useSyncExternalStore(store.subscribe, store.getSnapshot)
  return { store, ...snapshot }
}
