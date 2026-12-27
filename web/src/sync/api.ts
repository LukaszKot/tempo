import { apiBaseUrl } from '../config'
import type { Settings, Tag, TagChanges } from './records'

export type Me = { id: string; name: string | null; email: string | null }

export type Api = {
  getMe: () => Promise<Me>
  getSettings: () => Promise<Settings>
  putSettings: (settings: Settings) => Promise<Settings>
  getTagChanges: (since: string | null) => Promise<TagChanges>
  pushTagChanges: (tags: Tag[]) => Promise<void>
}

export class SignInRequiredError extends Error {}

export function createApi(getAccessToken: () => Promise<string>): Api {
  async function send(method: string, path: string, body?: object) {
    const accessToken = await getAccessToken()
    const response = await fetch(`${apiBaseUrl()}/api/v1/${path}`, {
      method,
      headers: {
        Authorization: `Bearer ${accessToken}`,
        ...(body && { 'Content-Type': 'application/json' }),
      },
      body: body && JSON.stringify(body),
    })
    if (response.status === 401) {
      throw new SignInRequiredError('The API rejected the access token.')
    }
    if (!response.ok) {
      throw new Error(`${method} /api/v1/${path} returned ${response.status}.`)
    }
    return response
  }

  async function read<T>(method: string, path: string, body?: object) {
    return (await (await send(method, path, body)).json()) as T
  }

  return {
    getMe: () => read<Me>('GET', 'me'),
    getSettings: () => read<Settings>('GET', 'settings'),
    putSettings: (settings) => read<Settings>('PUT', 'settings', settings),
    getTagChanges: (since) =>
      read<TagChanges>(
        'GET',
        since === null
          ? 'tags/changes'
          : `tags/changes?since=${encodeURIComponent(since)}`,
      ),
    pushTagChanges: async (tags) => {
      await send('POST', 'tags/changes', { tags })
    },
  }
}
