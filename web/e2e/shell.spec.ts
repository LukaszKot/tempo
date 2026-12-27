import { expect, type Page } from '@playwright/test'
import { signIn, test } from './fixtures.ts'

const sections = [
  { name: 'Timer', path: '/' },
  { name: 'Statistics', path: '/statistics' },
  { name: 'Settings', path: '/settings' },
]

test('the app asks for sign-in and opens after it', async ({
  page,
  server,
}) => {
  expect(server.tags).toHaveLength(3)
  await page.goto('/settings')
  await expect(page.getByRole('navigation', { name: 'Sections' })).toBeHidden()

  await page.getByRole('button', { name: 'Sign in' }).click()

  await expect(page.getByRole('navigation', { name: 'Sections' })).toBeVisible()
})

test.describe('signed in', () => {
  test.beforeEach(async ({ page, server }) => {
    expect(server.tags).toHaveLength(3)
    await signIn(page)
  })

  test('navigation sits at the top on desktop and at the bottom on phone', async ({
    page,
  }, testInfo) => {
    await page.goto('/')
    const nav = page.getByRole('navigation', { name: 'Sections' })
    await expect(nav).toBeVisible()

    const box = await nav.boundingBox()
    const viewport = page.viewportSize()
    expect(box).not.toBeNull()
    expect(viewport).not.toBeNull()

    if (testInfo.project.name === 'phone') {
      expect(box!.y + box!.height).toBeGreaterThanOrEqual(viewport!.height - 1)
    } else {
      expect(box!.y).toBeLessThanOrEqual(1)
    }
  })

  test('each section is reachable from the navigation', async ({ page }) => {
    await page.goto('/')
    const nav = page.getByRole('navigation', { name: 'Sections' })

    for (const section of sections) {
      await nav.getByRole('link', { name: section.name }).click()
      await expect(page).toHaveURL(section.path)
      await expect(
        page.getByRole('heading', { level: 1, name: section.name }),
      ).toBeVisible()
      await expect(
        nav.getByRole('link', { name: section.name }),
      ).toHaveAttribute('aria-current', 'page')
    }
  })

  test('a deep link opens its section', async ({ page }) => {
    await page.goto('/settings')
    await expect(
      page.getByRole('heading', { level: 1, name: 'Settings' }),
    ).toBeVisible()
  })

  test('a chosen appearance applies and survives a reload', async ({
    page,
  }) => {
    await page.emulateMedia({ colorScheme: 'light' })
    await page.goto('/settings')
    const appearance = page.getByRole('radiogroup', { name: 'Appearance' })

    await appearance.getByRole('radio', { name: 'Dark' }).check()
    await expect.poll(() => colorScheme(page)).toBe('dark')

    await page.reload()
    await expect(appearance.getByRole('radio', { name: 'Dark' })).toBeChecked()
    await expect.poll(() => colorScheme(page)).toBe('dark')

    await appearance.getByRole('radio', { name: 'Light' }).check()
    await page.emulateMedia({ colorScheme: 'dark' })
    await expect.poll(() => colorScheme(page)).toBe('light')
  })

  test('system appearance follows the device setting', async ({ page }) => {
    await page.emulateMedia({ colorScheme: 'dark' })
    await page.goto('/settings')
    const appearance = page.getByRole('radiogroup', { name: 'Appearance' })
    await expect(
      appearance.getByRole('radio', { name: 'System' }),
    ).toBeChecked()
    await expect.poll(() => colorScheme(page)).toBe('dark')

    await page.emulateMedia({ colorScheme: 'light' })
    await expect.poll(() => colorScheme(page)).toBe('light')
  })
})

async function colorScheme(page: Page) {
  return page.evaluate(
    () => getComputedStyle(document.documentElement).colorScheme,
  )
}
