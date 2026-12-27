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

export function createApi(_getAccessToken: () => Promise<string>): Api {
  const missing = () => Promise.reject(new Error('Not implemented.'))
  return {
    getMe: missing,
    getSettings: missing,
    putSettings: missing,
    getTagChanges: missing,
    pushTagChanges: missing,
  }
}
