import { afterEach, beforeEach, expect, it, vi } from 'vitest'
import { SignInRequiredError } from './api'
import { startSync } from './startSync'
import type { SyncStore } from './syncStore'

const sync = vi.fn<() => Promise<void>>()
const onSignInRequired = vi.fn()
const store = { sync, hasPulledTags: true, onEdit: () => {} }
let stop: () => void

function start() {
  stop = startSync(store as unknown as SyncStore, onSignInRequired)
}

beforeEach(() => {
  vi.useFakeTimers()
  sync.mockReset().mockResolvedValue()
  onSignInRequired.mockReset()
  store.hasPulledTags = true
})

afterEach(() => {
  stop()
  vi.useRealTimers()
})

it('syncs at start, when back online and when the tab is visible again', () => {
  start()
  expect(sync).toHaveBeenCalledTimes(1)

  window.dispatchEvent(new Event('online'))
  expect(sync).toHaveBeenCalledTimes(2)

  document.dispatchEvent(new Event('visibilitychange'))
  expect(sync).toHaveBeenCalledTimes(3)
})

it('syncs once after a burst of edits', async () => {
  start()
  store.onEdit()
  store.onEdit()

  await vi.advanceTimersByTimeAsync(1_000)

  expect(sync).toHaveBeenCalledTimes(2)
})

it("tries again while a new account's default tags aren't there, then gives up", async () => {
  store.hasPulledTags = false
  start()

  await vi.advanceTimersByTimeAsync(60_000)

  expect(sync).toHaveBeenCalledTimes(6)
})

it('asks for sign-in only when the API needs it', async () => {
  sync.mockRejectedValueOnce(new TypeError('Failed to fetch'))
  start()
  await vi.advanceTimersByTimeAsync(0)
  expect(onSignInRequired).not.toHaveBeenCalled()

  sync.mockRejectedValueOnce(new SignInRequiredError())
  window.dispatchEvent(new Event('online'))
  await vi.advanceTimersByTimeAsync(0)
  expect(onSignInRequired).toHaveBeenCalledTimes(1)
})

it('stops', async () => {
  start()
  store.onEdit()
  stop()

  await vi.advanceTimersByTimeAsync(60_000)
  window.dispatchEvent(new Event('online'))

  expect(sync).toHaveBeenCalledTimes(1)
})
