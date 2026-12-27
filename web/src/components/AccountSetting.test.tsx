import { cleanup, fireEvent, render, screen } from '@testing-library/react'
import { afterEach, expect, it, vi } from 'vitest'
import type { Api } from '../sync/api'
import { SyncContext } from '../sync/syncContext'
import type { SyncStore } from '../sync/syncStore'
import AccountSetting from './AccountSetting'

const msal = vi.hoisted(() => ({ instance: { logoutRedirect: vi.fn() } }))

vi.mock('@azure/msal-react', () => ({ useMsal: () => msal }))

const getMe = vi.fn<Api['getMe']>()

function renderSetting() {
  render(
    <SyncContext
      value={{ api: { getMe } as unknown as Api, store: {} as SyncStore }}
    >
      <AccountSetting />
    </SyncContext>,
  )
}

afterEach(() => {
  cleanup()
  vi.clearAllMocks()
})

it('shows the signed-in user from the API', async () => {
  getMe.mockResolvedValue({
    id: 'ada-id',
    name: 'Ada Lovelace',
    email: 'ada@example.test',
  })

  renderSetting()

  expect(await screen.findByText('Signed in as Ada Lovelace')).toBeDefined()
})

it('still shows the account when the API is out of reach', async () => {
  getMe.mockRejectedValue(new TypeError('Failed to fetch'))

  renderSetting()

  expect(await screen.findByText('Signed in')).toBeDefined()
})

it('signs out', () => {
  getMe.mockReturnValue(new Promise(() => {}))
  renderSetting()

  fireEvent.click(screen.getByRole('button', { name: 'Sign out' }))

  expect(msal.instance.logoutRedirect).toHaveBeenCalled()
})
