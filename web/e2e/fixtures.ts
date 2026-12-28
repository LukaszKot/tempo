import { test as base, type Page } from '@playwright/test'

const authority = 'https://login.example.test/smoke-test'
const api = 'https://api.example.test/api/v1'
const userId = '00000000-0000-0000-0000-0000000000a1'
const tenantId = '00000000-0000-0000-0000-0000000000ff'

type Tag = {
  id: string
  title: string
  color: string
  order: number
  preset: object | null
  updatedAt: number
  deleted: boolean
}

export class FakeApi {
  settings: Record<string, unknown> & { updatedAt: number } = {
    sessionMinutes: 25,
    shortBreakMinutes: 5,
    longBreakMinutes: 30,
    cycleLength: 4,
    autoStartBreaks: false,
    autoStartSessions: false,
    sessionCompleteSound: 'bell',
    sessionCompleteVolume: 70,
    breakCompleteSound: 'chime',
    breakCompleteVolume: 70,
    appearance: 'system',
    updatedAt: 0,
  }
  tags: Tag[] = ['Work', 'Personal', 'Study'].map((title, order) => ({
    id: `00000000-0000-0000-0000-00000000000${order + 1}`,
    title,
    color: ['#1E88E5', '#43A047', '#FB8C00'][order],
    order,
    preset: null,
    updatedAt: 0,
    deleted: false,
  }))

  tag(title: string) {
    return this.tags.find((tag) => tag.title === title)
  }
}

function encode(value: object) {
  return Buffer.from(JSON.stringify(value)).toString('base64url')
}

async function mockSignIn(page: Page) {
  let nonce = ''
  const cors = { 'Access-Control-Allow-Origin': '*' }

  await page.route('**/common/discovery/instance?**', (route) =>
    route.fulfill({
      headers: cors,
      json: {
        tenant_discovery_endpoint: `${authority}/v2.0/.well-known/openid-configuration`,
        'api-version': '1.1',
        metadata: [
          {
            preferred_network: 'login.example.test',
            preferred_cache: 'login.example.test',
            aliases: ['login.example.test'],
          },
        ],
      },
    }),
  )
  await page.route(`${authority}/**`, async (route) => {
    const url = new URL(route.request().url())
    if (url.pathname.endsWith('/openid-configuration')) {
      return route.fulfill({
        headers: cors,
        json: {
          issuer: `${authority}/v2.0`,
          authorization_endpoint: `${authority}/oauth2/v2.0/authorize`,
          token_endpoint: `${authority}/oauth2/v2.0/token`,
          end_session_endpoint: `${authority}/oauth2/v2.0/logout`,
          jwks_uri: `${authority}/discovery/v2.0/keys`,
        },
      })
    }
    if (url.pathname.endsWith('/authorize')) {
      nonce = url.searchParams.get('nonce')!
      const target = `${url.searchParams.get('redirect_uri')}#code=code&state=${encodeURIComponent(url.searchParams.get('state')!)}`
      return route.fulfill({
        contentType: 'text/html',
        body: `<script>location.replace(${JSON.stringify(target)})</script>`,
      })
    }
    if (url.pathname.endsWith('/logout')) {
      const target = url.searchParams.get('post_logout_redirect_uri') ?? '/'
      return route.fulfill({
        contentType: 'text/html',
        body: `<script>location.replace(${JSON.stringify(target)})</script>`,
      })
    }
    const seconds = Math.floor(Date.now() / 1000)
    const claims = {
      aud: '00000000-0000-0000-0000-000000000000',
      iss: `${authority}/v2.0`,
      iat: seconds,
      nbf: seconds,
      exp: seconds + 3600,
      oid: userId,
      sub: userId,
      tid: tenantId,
      name: 'Ada Lovelace',
      preferred_username: 'ada@example.test',
      nonce,
      ver: '2.0',
    }
    return route.fulfill({
      headers: cors,
      json: {
        token_type: 'Bearer',
        scope: 'openid profile offline_access api://smoke-test/access_as_user',
        expires_in: 3600,
        ext_expires_in: 3600,
        access_token: 'token',
        refresh_token: 'refresh',
        id_token: `${encode({ alg: 'none', typ: 'JWT' })}.${encode(claims)}.signature`,
        client_info: encode({ uid: userId, utid: tenantId }),
      },
    })
  })
}

async function mockApi(page: Page, server: FakeApi) {
  const headers = {
    'Access-Control-Allow-Origin': '*',
    'Access-Control-Allow-Headers': '*',
    'Access-Control-Allow-Methods': '*',
  }
  const changes: string[] = server.tags.map((tag) => tag.id)

  await page.route(`${api}/**`, (route) => {
    const request = route.request()
    const url = new URL(request.url())
    const resource = url.pathname.replace('/api/v1/', '')
    if (request.method() === 'OPTIONS') {
      return route.fulfill({
        status: 204,
        headers: {
          ...headers,
          'Access-Control-Allow-Headers': 'authorization, content-type',
          'Access-Control-Allow-Methods': 'GET, PUT, POST',
        },
      })
    }
    if (resource === 'me') {
      return route.fulfill({
        headers,
        json: { id: userId, name: 'Ada Lovelace', email: 'ada@example.test' },
      })
    }
    if (resource === 'settings') {
      if (request.method() === 'PUT') {
        const sent = request.postDataJSON()
        if (sent.updatedAt >= server.settings.updatedAt) {
          server.settings = { ...server.settings, ...sent }
        }
      }
      return route.fulfill({ headers, json: server.settings })
    }
    if (request.method() === 'POST') {
      for (const tag of request.postDataJSON().tags as Tag[]) {
        server.tags = [...server.tags.filter(({ id }) => id !== tag.id), tag]
        changes.push(tag.id)
      }
      return route.fulfill({ status: 204, headers })
    }
    const since = Number(url.searchParams.get('since') ?? 0)
    const changed = new Set(changes.slice(since))
    return route.fulfill({
      headers,
      json: {
        cursor: String(changes.length),
        tags: server.tags.filter((tag) => changed.has(tag.id)),
      },
    })
  })
}

export async function mockServer(page: Page, server: FakeApi) {
  await mockSignIn(page)
  await mockApi(page, server)
}

export const test = base.extend<{ server: FakeApi }>({
  server: async ({ page }, provide) => {
    const server = new FakeApi()
    await mockServer(page, server)
    await provide(server)
  },
})

export async function signIn(page: Page) {
  await page.goto('/')
  await page.getByRole('button', { name: 'Sign in' }).click()
  await page.getByRole('navigation', { name: 'Sections' }).waitFor()
}
