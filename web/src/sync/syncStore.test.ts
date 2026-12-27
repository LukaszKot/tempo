import 'fake-indexeddb/auto'
import { beforeEach, expect, it, vi } from 'vitest'
import {
  defaultSettings,
  type Settings,
  type Tag,
  type TagDraft,
} from './records'
import { SyncStore, type SyncApi } from './syncStore'

class FakeServer {
  settings: Settings = defaultSettings
  tags: Tag[] = []
  versions: string[] = []
  offline = false
  beforePush: () => Promise<void> = async () => {}
  readonly api = {
    getSettings: vi.fn(async () => this.reachable(this.settings)),
    putSettings: vi.fn(async (settings: Settings) => {
      this.reachable(null)
      await this.beforePush()
      if (settings.updatedAt >= this.settings.updatedAt) {
        this.settings = settings
      }
      return this.settings
    }),
    getTagChanges: vi.fn(async (since: string | null) => {
      this.reachable(null)
      const changed = new Set(this.versions.slice(Number(since ?? 0)))
      return {
        cursor: String(this.versions.length),
        tags: this.tags.filter((tag) => changed.has(tag.id)),
      }
    }),
    pushTagChanges: vi.fn(async (tags: Tag[]) => {
      this.reachable(null)
      await this.beforePush()
      tags.forEach((tag) => this.write(tag))
    }),
  } satisfies SyncApi

  write(tag: Tag) {
    const current = this.tags.find(({ id }) => id === tag.id)
    if (current && current.updatedAt > tag.updatedAt) {
      return
    }
    this.tags = [...this.tags.filter(({ id }) => id !== tag.id), tag]
    this.versions.push(tag.id)
  }

  private reachable<T>(value: T): T {
    if (this.offline) {
      throw new TypeError('Failed to fetch')
    }
    return value
  }
}

function tag(id: string, order: number, updatedAt = 0): Tag {
  return {
    id,
    title: id,
    color: '#1E88E5',
    order,
    preset: null,
    updatedAt,
    deleted: false,
  }
}

const reading: TagDraft = { title: 'Reading', color: '#43A047', preset: null }

let account = 0
let server: FakeServer
let now: number

function open(accountId = `account-${account}`) {
  return SyncStore.open(accountId, server.api, () => now)
}

function titles(store: SyncStore) {
  return store.getSnapshot().tags.map(({ title }) => title)
}

beforeEach(() => {
  account += 1
  server = new FakeServer()
  now = 1_000
})

it('starts with the default settings and no tags', async () => {
  const store = await open()

  expect(store.getSnapshot()).toEqual({
    settings: defaultSettings,
    tags: [],
    selectedTag: null,
  })
})

it('pulls settings and tags, in order', async () => {
  server.settings = { ...defaultSettings, sessionMinutes: 50, updatedAt: 5 }
  server.write(tag('Personal', 1))
  server.write(tag('Work', 0))
  const store = await open()

  await store.sync()

  expect(store.getSnapshot().settings.sessionMinutes).toBe(50)
  expect(titles(store)).toEqual(['Work', 'Personal'])
})

it('applies an edit at once, keeps it across a reload and sends it later', async () => {
  server.offline = true
  const first = await open()
  await first.changeSettings({ sessionMinutes: 50 })
  await first.addTag(reading)
  await expect(first.sync()).rejects.toThrow()
  first.close()

  const store = await open()
  expect(store.getSnapshot().settings).toMatchObject({
    sessionMinutes: 50,
    updatedAt: 1_000,
  })
  expect(titles(store)).toEqual(['Reading'])

  server.offline = false
  await store.sync()

  expect(server.settings.sessionMinutes).toBe(50)
  expect(server.tags).toMatchObject([{ title: 'Reading', updatedAt: 1_000 }])
})

it('sends an edit only once', async () => {
  const store = await open()
  await store.changeSettings({ sessionMinutes: 50 })
  await store.addTag(reading)

  await store.sync()
  await store.sync()

  expect(server.api.putSettings).toHaveBeenCalledTimes(1)
  expect(server.api.pushTagChanges).toHaveBeenCalledTimes(1)
})

it('never sends its own bookkeeping', async () => {
  const store = await open()
  await store.changeSettings({ sessionMinutes: 50 })
  await store.addTag(reading)

  await store.sync()

  expect(Object.keys(server.settings).sort()).toEqual(
    Object.keys(defaultSettings).sort(),
  )
  expect(Object.keys(server.tags[0]).sort()).toEqual(
    Object.keys(tag('any', 0)).sort(),
  )
})

it('takes a newer change from the server over its own unsent one', async () => {
  const store = await open()
  await store.changeSettings({ sessionMinutes: 50 })
  server.settings = { ...defaultSettings, sessionMinutes: 15, updatedAt: 2_000 }

  await store.sync()

  expect(store.getSnapshot().settings.sessionMinutes).toBe(15)
})

it('keeps an unsent tag edit over an older one from the server', async () => {
  server.write(tag('work', 0, 10))
  const store = await open()
  await store.sync()
  await store.editTag('work', { ...reading, title: 'Mine' })
  server.write({ ...tag('work', 0, 500), title: 'Theirs' })

  await store.sync()

  expect(titles(store)).toEqual(['Mine'])
  expect(server.tags[0].title).toBe('Mine')
})

it('keeps and later sends an edit made while the previous one was being sent', async () => {
  const store = await open()
  await store.changeSettings({ sessionMinutes: 50 })
  server.beforePush = async () => {
    server.beforePush = async () => {}
    now = 1_001
    await store.changeSettings({ sessionMinutes: 60 })
  }

  await store.sync()
  expect(store.getSnapshot().settings.sessionMinutes).toBe(60)
  await store.sync()

  expect(server.settings.sessionMinutes).toBe(60)
})

it('edits a tag', async () => {
  server.write(tag('work', 0, 10))
  const store = await open()
  await store.sync()

  await store.editTag('work', reading)

  expect(store.getSnapshot().tags).toMatchObject([
    { id: 'work', title: 'Reading', color: '#43A047', order: 0 },
  ])
})

it('hides a deleted tag, deselects it and tells the server', async () => {
  server.write(tag('work', 0, 10))
  const store = await open()
  await store.sync()
  await store.selectTag('work')

  await store.deleteTag('work')
  await store.sync()

  expect(store.getSnapshot()).toMatchObject({ tags: [], selectedTag: null })
  expect(server.tags).toMatchObject([{ id: 'work', deleted: true }])
})

it('moves a tag up and down, and not past either end', async () => {
  ;['a', 'b', 'c'].forEach((id, order) => server.write(tag(id, order)))
  const store = await open()
  await store.sync()

  await store.moveTag('c', -1)
  expect(titles(store)).toEqual(['a', 'c', 'b'])
  await store.moveTag('a', -1)
  expect(titles(store)).toEqual(['a', 'c', 'b'])
  await store.moveTag('a', 1)
  expect(titles(store)).toEqual(['c', 'a', 'b'])
})

it('adds a new tag at the end', async () => {
  server.write(tag('work', 4))
  const store = await open()
  await store.sync()

  await store.addTag(reading)

  expect(titles(store)).toEqual(['work', 'Reading'])
})

it('remembers the selected tag on this device only', async () => {
  server.write(tag('work', 0))
  const first = await open()
  await first.sync()
  await first.selectTag('work')
  first.close()

  const store = await open()

  expect(store.getSnapshot().selectedTag?.id).toBe('work')
  expect(server.api.pushTagChanges).not.toHaveBeenCalled()
})

it('keeps accounts apart', async () => {
  const ada = await open('ada')
  await ada.changeSettings({ sessionMinutes: 50 })

  const grace = await open('grace')

  expect(grace.getSnapshot().settings.sessionMinutes).toBe(25)
})

it('sees what another tab of the same account stored', async () => {
  const one = await open()
  const other = await open()
  await one.addTag(reading)
  await one.sync()

  await other.sync()

  expect(titles(other)).toEqual(['Reading'])
})

it('tells its subscribers and the scheduler about an edit', async () => {
  const store = await open()
  const listener = vi.fn()
  const onEdit = vi.fn()
  store.subscribe(listener)
  store.onEdit = onEdit

  await store.changeSettings({ sessionMinutes: 50 })

  expect(listener).toHaveBeenCalled()
  expect(onEdit).toHaveBeenCalledTimes(1)
})
