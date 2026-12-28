import { expect, type Page } from '@playwright/test'
import { signIn, test } from './fixtures.ts'

function section(page: Page, name: string) {
  return page
    .getByRole('navigation', { name: 'Sections' })
    .getByRole('link', { name })
}

async function openTags(page: Page) {
  await section(page, 'Settings').click()
  await page.getByRole('link', { name: 'Manage tags' }).click()
  await expect(
    page.getByRole('heading', { level: 1, name: 'Tags' }),
  ).toBeVisible()
}

test.beforeEach(async ({ page, server }) => {
  expect(server.tags).toHaveLength(3)
  await signIn(page)
})

test('a tag can be added, edited, moved and deleted', async ({
  page,
  server,
}) => {
  await openTags(page)
  const tags = page.getByRole('list', { name: 'Tags' }).getByRole('listitem')
  await expect(tags).toHaveText([/Work/, /Personal/, /Study/])

  await page.getByRole('button', { name: 'Add tag' }).click()
  const dialog = page.getByRole('dialog')
  await dialog.getByRole('textbox', { name: 'Title' }).fill('Reading')
  await dialog.getByRole('radio', { name: 'Purple' }).check()
  await dialog.getByRole('button', { name: 'Add' }).click()
  await expect(tags).toHaveText([/Work/, /Personal/, /Study/, /Reading/])

  await page.getByRole('button', { name: 'Edit Reading' }).click()
  await dialog.getByRole('textbox', { name: 'Title' }).fill('Books')
  await dialog.getByRole('button', { name: 'Save' }).click()
  await page.getByRole('button', { name: 'Move Books up' }).click()
  await expect(tags).toHaveText([/Work/, /Personal/, /Books/, /Study/])

  await page.getByRole('button', { name: 'Delete Work' }).click()
  await dialog.getByRole('button', { name: 'Delete' }).click()
  await expect(tags).toHaveText([/Personal/, /Books/, /Study/])

  await expect.poll(() => server.tag('Work')?.deleted).toBe(true)
  await expect
    .poll(() => server.tag('Books'))
    .toMatchObject({
      order: 2,
      preset: null,
    })
})

test('a tag needs a title', async ({ page }) => {
  await openTags(page)
  await page.getByRole('button', { name: 'Add tag' }).click()

  await expect(
    page.getByRole('dialog').getByRole('button', { name: 'Add' }),
  ).toBeDisabled()
})

test("selecting a tag applies its preset and deselecting it restores the user's settings", async ({
  page,
  server,
}) => {
  await openTags(page)
  await page.getByRole('button', { name: 'Edit Work' }).click()
  const dialog = page.getByRole('dialog')
  await dialog.getByRole('switch', { name: 'Use a preset' }).click()
  await dialog.getByRole('combobox', { name: 'Session', exact: true }).click()
  await page.getByRole('option', { name: '90 min' }).click()
  await dialog.getByRole('button', { name: 'Save' }).click()
  await expect
    .poll(() => server.tag('Work')?.preset)
    .toMatchObject({
      sessionMinutes: 90,
      shortBreakMinutes: 5,
      cycleLength: 4,
    })

  await section(page, 'Timer').click()
  await page.getByRole('combobox', { name: 'Tag' }).click()
  await page.getByRole('option', { name: 'Work' }).click()
  await expect(page.getByRole('button', { name: /^Change time/ })).toHaveText(
    '90:00',
  )
  await section(page, 'Settings').click()

  const session = page.getByRole('combobox', { name: 'Session', exact: true })
  await expect(page.getByText('Preset active')).toBeVisible()
  await expect(session).toHaveText('90 min')
  await expect(session).toBeDisabled()
  await page.getByRole('link', { name: 'Edit Work' }).click()
  await expect(dialog.getByRole('textbox', { name: 'Title' })).toHaveValue(
    'Work',
  )
  await dialog.getByRole('button', { name: 'Cancel' }).click()

  await section(page, 'Timer').click()
  await page.getByRole('combobox', { name: 'Tag' }).click()
  await page.getByRole('option', { name: 'No tag' }).click()
  await expect(page.getByRole('button', { name: /^Change time/ })).toHaveText(
    '25:00',
  )
  await section(page, 'Settings').click()

  await expect(page.getByText('Preset active')).toBeHidden()
  await expect(session).toHaveText('25 min')
  await expect(session).toBeEnabled()
})
