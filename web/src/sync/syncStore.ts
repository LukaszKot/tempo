import { openDB, type DBSchema, type IDBPDatabase } from 'idb'
import type { Api } from './api'
import {
  defaultSettings,
  editTime,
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

type Stored<T> = { record: T; pending: boolean }

interface Schema extends DBSchema {
  settings: { key: string; value: Stored<Settings> }
  tags: { key: string; value: Stored<Tag> }
  device: { key: string; value: string | null }
}

const settingsKey = 'settings'
const cursorKey = 'cursor'
const selectedTagKey = 'selectedTag'

function merge<T extends { updatedAt: number }>(
  current: Stored<T> | undefined,
  received: T,
): Stored<T> {
  return current?.pending && current.record.updatedAt >= received.updatedAt
    ? current
    : { record: received, pending: false }
}

export class SyncStore {
  onEdit: () => void = () => {}
  hasPulledTags = false

  private readonly db: IDBPDatabase<Schema>
  private readonly api: SyncApi
  private readonly now: () => number
  private readonly listeners = new Set<() => void>()
  private snapshot: Snapshot = {
    settings: defaultSettings,
    tags: [],
    selectedTag: null,
  }
  private syncing = false
  private syncAgain = false

  private constructor(
    db: IDBPDatabase<Schema>,
    api: SyncApi,
    now: () => number,
  ) {
    this.db = db
    this.api = api
    this.now = now
  }

  static async open(
    accountId: string,
    api: SyncApi,
    now: () => number = Date.now,
  ): Promise<SyncStore> {
    const db = await openDB<Schema>(`tempo.${accountId}`, 1, {
      upgrade(db) {
        db.createObjectStore('settings')
        db.createObjectStore('tags')
        db.createObjectStore('device')
      },
    })
    const store = new SyncStore(db, api, now)
    await store.refresh()
    return store
  }

  getSnapshot = (): Snapshot => this.snapshot

  subscribe = (listener: () => void): (() => void) => {
    this.listeners.add(listener)
    return () => this.listeners.delete(listener)
  }

  async changeSettings(
    change: Partial<Omit<Settings, 'updatedAt'>>,
  ): Promise<void> {
    this.show({
      ...this.snapshot,
      settings: { ...this.snapshot.settings, ...change },
    })
    const tx = this.db.transaction('settings', 'readwrite')
    const current = (await tx.store.get(settingsKey))?.record ?? defaultSettings
    const record = {
      ...current,
      ...change,
      updatedAt: editTime(current.updatedAt, this.now()),
    }
    await tx.store.put({ record, pending: true }, settingsKey)
    await tx.done
    await this.edited()
  }

  async addTag({ title, color, preset }: TagDraft): Promise<void> {
    const last = this.snapshot.tags.at(-1)
    const tag: Tag = {
      id: crypto.randomUUID(),
      title,
      color,
      order: last ? last.order + 1 : 0,
      preset,
      updatedAt: this.now(),
      deleted: false,
    }
    await this.db.put('tags', { record: tag, pending: true }, tag.id)
    await this.edited()
  }

  async editTag(id: string, { title, color, preset }: TagDraft): Promise<void> {
    await this.changeTags(new Map([[id, { title, color, preset }]]))
  }

  async deleteTag(id: string): Promise<void> {
    await this.changeTags(new Map([[id, { deleted: true }]]))
  }

  async moveTag(id: string, by: -1 | 1): Promise<void> {
    const tags = [...this.snapshot.tags]
    const from = tags.findIndex((tag) => tag.id === id)
    const to = from + by
    if (from < 0 || to < 0 || to >= tags.length) {
      return
    }
    ;[tags[from], tags[to]] = [tags[to], tags[from]]
    const moved = tags
      .map((tag, order) => ({ tag, order }))
      .filter(({ tag, order }) => tag.order !== order)
    await this.changeTags(
      new Map(moved.map(({ tag, order }) => [tag.id, { order }])),
    )
  }

  async selectTag(id: string | null): Promise<void> {
    await this.db.put('device', id, selectedTagKey)
    await this.refresh()
  }

  async sync(): Promise<void> {
    if (this.syncing) {
      this.syncAgain = true
      return
    }
    this.syncing = true
    try {
      do {
        this.syncAgain = false
        await this.syncSettings()
        await this.syncTags()
      } while (this.syncAgain)
    } finally {
      this.syncing = false
    }
  }

  close(): void {
    this.db.close()
  }

  private async syncSettings() {
    const stored = await this.db.get('settings', settingsKey)
    const sent = stored?.pending ? stored.record : null
    const received = await (sent
      ? this.api.putSettings(sent)
      : this.api.getSettings())

    const tx = this.db.transaction('settings', 'readwrite')
    const current = await tx.store.get(settingsKey)
    const isSent = sent !== null && current?.record.updatedAt === sent.updatedAt
    await tx.store.put(
      merge(isSent ? undefined : current, received),
      settingsKey,
    )
    await tx.done
    await this.refresh()
  }

  private async syncTags() {
    const sent = (await this.db.getAll('tags'))
      .filter(({ pending }) => pending)
      .map(({ record }) => record)
    if (sent.length > 0) {
      await this.api.pushTagChanges(sent)
      const tx = this.db.transaction('tags', 'readwrite')
      for (const tag of sent) {
        const current = await tx.store.get(tag.id)
        if (current?.record.updatedAt === tag.updatedAt) {
          await tx.store.put({ ...current, pending: false }, tag.id)
        }
      }
      await tx.done
    }

    const since = (await this.db.get('device', cursorKey)) ?? null
    const { cursor, tags } = await this.api.getTagChanges(since)
    const tx = this.db.transaction(['tags', 'device'], 'readwrite')
    const store = tx.objectStore('tags')
    for (const tag of tags) {
      await store.put(merge(await store.get(tag.id), tag), tag.id)
    }
    await tx.objectStore('device').put(cursor, cursorKey)
    await tx.done
    await this.refresh()
  }

  private async changeTags(changes: Map<string, Partial<Tag>>) {
    const tx = this.db.transaction('tags', 'readwrite')
    for (const [id, change] of changes) {
      const current = await tx.store.get(id)
      if (current) {
        const record = {
          ...current.record,
          ...change,
          updatedAt: editTime(current.record.updatedAt, this.now()),
        }
        await tx.store.put({ record, pending: true }, id)
      }
    }
    await tx.done
    await this.edited()
  }

  private async edited() {
    await this.refresh()
    this.onEdit()
  }

  private async refresh() {
    const tx = this.db.transaction(['settings', 'tags', 'device'])
    const [settings, tags, selectedTagId] = await Promise.all([
      tx.objectStore('settings').get(settingsKey),
      tx.objectStore('tags').getAll(),
      tx.objectStore('device').get(selectedTagKey),
    ])
    const live = tags
      .map(({ record }) => record)
      .filter(({ deleted }) => !deleted)
      .sort((a, b) => a.order - b.order || a.id.localeCompare(b.id))
    this.hasPulledTags = tags.length > 0
    this.show({
      settings: settings?.record ?? defaultSettings,
      tags: live,
      selectedTag: live.find(({ id }) => id === selectedTagId) ?? null,
    })
  }

  private show(snapshot: Snapshot) {
    this.snapshot = snapshot
    this.listeners.forEach((listener) => listener())
  }
}
