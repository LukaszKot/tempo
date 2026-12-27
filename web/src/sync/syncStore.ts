import type { Api } from './api'
import {
  defaultSettings,
  type Settings,
  type Tag,
  type TagDraft,
} from './records'

export type Snapshot = {
  settings: Settings
  tags: Tag[]
  selectedTag: Tag | null
}

export type SyncApi = Omit<Api, 'getMe'>

export class SyncStore {
  onEdit: () => void = () => {}

  static async open(
    _accountId: string,
    _api: SyncApi,
    _now: () => number = Date.now,
  ): Promise<SyncStore> {
    return new SyncStore()
  }

  getSnapshot = (): Snapshot => ({
    settings: defaultSettings,
    tags: [],
    selectedTag: null,
  })

  subscribe =
    (_listener: () => void): (() => void) =>
    () => {}

  async changeSettings(
    _change: Partial<Omit<Settings, 'updatedAt'>>,
  ): Promise<void> {}

  async addTag(_draft: TagDraft): Promise<void> {}

  async editTag(_id: string, _draft: TagDraft): Promise<void> {}

  async deleteTag(_id: string): Promise<void> {}

  async moveTag(_id: string, _by: -1 | 1): Promise<void> {}

  async selectTag(_id: string | null): Promise<void> {}

  async sync(): Promise<void> {}

  close(): void {}
}
