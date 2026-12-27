import { expect, type Page } from '@playwright/test'
import { signIn, test } from './fixtures.ts'

async function choose(page: Page, name: string, option: string) {
  await page.getByRole('combobox', { name, exact: true }).click()
  await page.getByRole('option', { name: option, exact: true }).click()
}

test.beforeEach(async ({ page, server }) => {
  expect(server.settings.updatedAt).toBe(0)
  await signIn(page)
  await page
    .getByRole('navigation', { name: 'Sections' })
    .getByRole('link', { name: 'Settings' })
    .click()
})

test('timer settings are saved to the account', async ({ page, server }) => {
  await choose(page, 'Session', '50 min')
  await choose(page, 'Short Break', '10 min')
  await choose(page, 'Long Break', '20 min')
  await choose(page, 'Sessions per cycle', '3')
  await page.getByRole('switch', { name: 'Start Breaks automatically' }).click()

  await expect
    .poll(() => server.settings)
    .toMatchObject({
      sessionMinutes: 50,
      shortBreakMinutes: 10,
      longBreakMinutes: 20,
      cycleLength: 3,
      autoStartBreaks: true,
      autoStartSessions: false,
    })
})

test('a custom duration takes 1 to 90 minutes', async ({ page, server }) => {
  await choose(page, 'Session', 'Custom')
  const minutes = page.getByRole('spinbutton', { name: 'Session minutes' })

  await minutes.fill('91')
  await minutes.blur()
  await expect(page.getByText('Enter 1 to 90 minutes.')).toBeVisible()

  await minutes.fill('42')
  await minutes.blur()
  await expect.poll(() => server.settings.sessionMinutes).toBe(42)

  await page.reload()
  await expect(minutes).toHaveValue('42')
})

test('sounds and volume are saved to the account', async ({ page, server }) => {
  await choose(page, 'Session Complete', 'Marimba')
  await choose(page, 'Break Complete', 'None')
  await page
    .getByRole('slider', { name: 'Session Complete volume' })
    .press('End')

  await expect
    .poll(() => server.settings)
    .toMatchObject({
      sessionCompleteSound: 'marimba',
      sessionCompleteVolume: 100,
      breakCompleteSound: 'none',
    })
})

test('a setting changed on another device shows up on return', async ({
  page,
  server,
}) => {
  await expect(
    page.getByRole('combobox', { name: 'Session', exact: true }),
  ).toHaveText('25 min')
  server.settings = {
    ...server.settings,
    sessionMinutes: 60,
    appearance: 'dark',
    updatedAt: Date.now(),
  }

  await page.evaluate(() =>
    document.dispatchEvent(new Event('visibilitychange')),
  )

  await expect(
    page.getByRole('combobox', { name: 'Session', exact: true }),
  ).toHaveText('60 min')
  await expect(page.getByRole('radio', { name: 'Dark' })).toBeChecked()
})

test('an edit made offline is sent when the connection returns', async ({
  page,
  server,
  context,
}) => {
  await context.setOffline(true)
  await page.route('https://api.example.test/**', (route) => route.abort())
  await choose(page, 'Session', '45 min')
  await expect(
    page.getByRole('combobox', { name: 'Session', exact: true }),
  ).toHaveText('45 min')
  await page.waitForTimeout(1500)
  expect(server.settings.updatedAt).toBe(0)

  await page.unroute('https://api.example.test/**')
  await context.setOffline(false)

  await expect.poll(() => server.settings.sessionMinutes).toBe(45)
})

test('the account is shown and can sign out', async ({ page }) => {
  await expect(page.getByText('Signed in as Ada Lovelace')).toBeVisible()

  await page.getByRole('button', { name: 'Sign out' }).click()

  await expect(page.getByRole('button', { name: 'Sign in' })).toBeVisible()
})
