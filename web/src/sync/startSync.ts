import { SignInRequiredError } from './api'
import type { SyncStore } from './syncStore'

const editDelay = 1_000
const defaultTagsDelay = 2_000
const defaultTagsAttempts = 5

export function startSync(
  store: SyncStore,
  onSignInRequired: () => void,
): () => void {
  let timer: ReturnType<typeof setTimeout> | undefined
  let attempts = 0
  let stopped = false

  function schedule(delay: number) {
    clearTimeout(timer)
    timer = setTimeout(run, delay)
  }

  async function run() {
    try {
      await store.sync()
      if (
        !stopped &&
        !store.hasPulledTags &&
        ++attempts <= defaultTagsAttempts
      ) {
        schedule(defaultTagsDelay)
      }
    } catch (error) {
      if (!stopped && error instanceof SignInRequiredError) {
        onSignInRequired()
      }
    }
  }

  function runWhenVisible() {
    if (document.visibilityState === 'visible') {
      void run()
    }
  }

  store.onEdit = () => schedule(editDelay)
  window.addEventListener('online', run)
  document.addEventListener('visibilitychange', runWhenVisible)
  void run()

  return () => {
    stopped = true
    clearTimeout(timer)
    store.onEdit = () => {}
    window.removeEventListener('online', run)
    document.removeEventListener('visibilitychange', runWhenVisible)
  }
}
