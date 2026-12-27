import { afterEach, beforeEach, expect, it, vi } from 'vitest'
import { createApi, SignInRequiredError } from './api'
import { defaultSettings } from './records'

const fetch = vi.fn()
const api = createApi(async () => 'token')

beforeEach(() => {
  vi.stubEnv('VITE_API_BASE_URL', 'https://api.example.test')
  vi.stubGlobal('fetch', fetch)
})

afterEach(() => {
  vi.unstubAllEnvs()
  vi.unstubAllGlobals()
  fetch.mockReset()
})

it('reads the caller with the access token', async () => {
  const ada = { id: 'ada-id', name: 'Ada Lovelace', email: null }
  fetch.mockResolvedValue(Response.json(ada))

  expect(await api.getMe()).toEqual(ada)
  expect(fetch).toHaveBeenCalledWith(
    'https://api.example.test/api/v1/me',
    expect.objectContaining({
      headers: expect.objectContaining({ Authorization: 'Bearer token' }),
    }),
  )
})

it('sends changed settings and returns the winning record', async () => {
  const winner = { ...defaultSettings, sessionMinutes: 50, updatedAt: 9 }
  fetch.mockResolvedValue(Response.json(winner))

  expect(await api.putSettings(defaultSettings)).toEqual(winner)

  const [url, request] = fetch.mock.calls[0]
  expect(url).toBe('https://api.example.test/api/v1/settings')
  expect(request.method).toBe('PUT')
  expect(request.headers['Content-Type']).toBe('application/json')
  expect(JSON.parse(request.body)).toEqual(defaultSettings)
})

it('asks for tag changes since the cursor', async () => {
  fetch.mockImplementation(async () => Response.json({ cursor: '7', tags: [] }))

  await api.getTagChanges(null)
  await api.getTagChanges('5')

  expect(fetch.mock.calls.map(([url]) => url)).toEqual([
    'https://api.example.test/api/v1/tags/changes',
    'https://api.example.test/api/v1/tags/changes?since=5',
  ])
})

it('pushes tags', async () => {
  fetch.mockResolvedValue(new Response(null, { status: 204 }))

  await api.pushTagChanges([])

  const [url, request] = fetch.mock.calls[0]
  expect(url).toBe('https://api.example.test/api/v1/tags/changes')
  expect(request.method).toBe('POST')
  expect(JSON.parse(request.body)).toEqual({ tags: [] })
})

it('asks for a new sign-in when the token is rejected', async () => {
  fetch.mockResolvedValue(new Response(null, { status: 401 }))

  await expect(api.getMe()).rejects.toBeInstanceOf(SignInRequiredError)
})

it('fails on any other error status', async () => {
  fetch.mockResolvedValue(new Response(null, { status: 409 }))

  await expect(api.pushTagChanges([])).rejects.toThrow(/409/)
})
