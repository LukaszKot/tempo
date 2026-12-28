import { expect, type Page } from '@playwright/test'
import { mockServer, signIn, test } from './fixtures.ts'

const isPhone = () => test.info().project.name === 'phone'

function button(page: Page, name: string) {
  return page.getByRole('button', { name, exact: true })
}

function countdown(page: Page) {
  return page.getByRole('button', { name: /^Change time/ })
}

function cycle(page: Page) {
  return page.getByRole('img', { name: /^Cycle/ })
}

function phase(page: Page) {
  return page.getByTestId('phase')
}

async function openSection(page: Page, name: string) {
  await page
    .getByRole('navigation', { name: 'Sections' })
    .getByRole('link', { name })
    .click()
}

async function rename(page: Page, title: string) {
  await page.getByRole('button', { name: /^Edit title/ }).click()
  const field = page.getByRole('textbox', { name: 'Session title' })
  await field.fill(title)
  await field.press('Enter')
}

test.beforeEach(async ({ page, server }) => {
  expect(server.tags).toHaveLength(3)
  await page.clock.install()
  await signIn(page)
})

test('Start and Stop run and pause the countdown', async ({ page }) => {
  await expect(phase(page)).toHaveText('Session 1 of 4')
  await expect(countdown(page)).toHaveText('25:00')

  await button(page, 'Start').click()
  await page.clock.fastForward('10:00')
  await expect(countdown(page)).toHaveText(/^1[45]:\d\d$/)

  await button(page, 'Stop').click()
  const stopped = await countdown(page).textContent()
  await page.clock.fastForward('05:00')
  await expect(countdown(page)).toHaveText(stopped!)
  await expect(button(page, 'Start')).toBeVisible()
})

test('secondary controls move through the cycle', async ({ page }) => {
  await button(page, 'Next').click()
  await expect(phase(page)).toHaveText('Short Break')
  await expect(countdown(page)).toHaveText('05:00')
  await expect(cycle(page)).toHaveAccessibleName('Cycle: Session 1 of 4')

  await button(page, 'Skip').click()
  await expect(phase(page)).toHaveText('Session 2 of 4')
  await expect(cycle(page)).toHaveAccessibleName('Cycle: Session 2 of 4')
  await expect(cycle(page).locator('[data-dot]')).toHaveCount(4)
  await expect(cycle(page).locator('[data-dot="current"]')).toHaveCount(1)

  await button(page, 'Previous').click()
  await expect(phase(page)).toHaveText('Short Break')

  await button(page, 'Skip').click()
  await button(page, 'Restart cycle').click()
  await expect(phase(page)).toHaveText('Session 1 of 4')
})

test('secondary controls show on hover with a mouse and always on touch', async ({
  page,
}) => {
  const secondary = page.getByRole('group', { name: 'More controls' })
  await expect(secondary).toHaveCSS('opacity', isPhone() ? '1' : '0')
  if (!isPhone()) {
    await countdown(page).hover()
    await expect(secondary).toHaveCSS('opacity', '1')
    await page.mouse.move(0, 0)
    await expect(secondary).toHaveCSS('opacity', '0')
    await button(page, 'Skip').focus()
    await expect(secondary).toHaveCSS('opacity', '1')
  }
})

test("clicking the countdown changes this phase's time only", async ({
  page,
}) => {
  await countdown(page).click()
  const dialog = page.getByRole('dialog', { name: 'Set Session time' })
  await dialog.getByRole('button', { name: '45 min' }).click()
  await expect(dialog).toBeHidden()
  await expect(countdown(page)).toHaveText('45:00')

  await countdown(page).click()
  await dialog.getByRole('spinbutton', { name: 'Minutes' }).fill('40')
  await page.keyboard.press('Enter')
  await expect(countdown(page)).toHaveText('40:00')
  await expect(button(page, 'Start')).toBeVisible()

  await button(page, 'Start').click()
  await countdown(page).click()
  const minutes = dialog.getByRole('spinbutton', { name: 'Minutes' })
  await minutes.fill('91')
  await dialog.getByRole('button', { name: 'Set time' }).click()
  await expect(dialog.getByText('Enter 1 to 90 minutes.')).toBeVisible()
  await minutes.fill('12')
  await minutes.press('Enter')
  await expect(countdown(page)).toHaveText(/^1[12]:\d\d$/)
  await expect(button(page, 'Stop')).toBeVisible()

  await openSection(page, 'Settings')
  await expect(
    page.getByRole('combobox', { name: 'Session', exact: true }),
  ).toHaveText('25 min')
})

test('the title can be edited, and an empty one becomes Session', async ({
  page,
}) => {
  const title = page.getByRole('button', { name: /^Edit title/ })
  await expect(title).toHaveText('Session')

  await rename(page, 'Write the report')
  await expect(title).toHaveText('Write the report')
  await expect(button(page, 'Start')).toBeVisible()

  await title.click()
  await page.getByRole('textbox', { name: 'Session title' }).fill('Other')
  await page.keyboard.press('Escape')
  await expect(title).toHaveText('Write the report')

  await button(page, 'Next').click()
  await expect(title).toBeHidden()
  await button(page, 'Next').click()
  await expect(title).toHaveText('Write the report')

  await rename(page, ' ')
  await expect(title).toHaveText('Session')
})

test('Space starts and stops, and stays a space in the title', async ({
  page,
}) => {
  await page.keyboard.press('Space')
  await expect(button(page, 'Stop')).toBeVisible()
  await page.keyboard.press('Space')
  await expect(button(page, 'Start')).toBeVisible()

  await page.getByRole('button', { name: /^Edit title/ }).click()
  const field = page.getByRole('textbox', { name: 'Session title' })
  await field.fill('Write')
  await field.press('Space')
  await expect(field).toHaveValue('Write ')
  await expect(button(page, 'Start')).toBeVisible()
})

test('Space starts the timer right after another control was clicked', async ({
  page,
}) => {
  await button(page, 'Next').click()
  await page.keyboard.press('Space')
  await expect(phase(page)).toHaveText('Short Break')
  await expect(button(page, 'Stop')).toBeVisible()
  await button(page, 'Previous').click()

  await countdown(page).click()
  await page.getByRole('button', { name: '45 min' }).click()
  await page.keyboard.press('Space')
  await expect(page.getByRole('dialog')).toBeHidden()
  await expect(button(page, 'Stop')).toBeVisible()
})

test('Esc closes the dialog', async ({ page }) => {
  await countdown(page).click()
  await expect(page.getByRole('dialog')).toBeVisible()
  await page.keyboard.press('Escape')
  await expect(page.getByRole('dialog')).toBeHidden()
  await expect(countdown(page)).toHaveText('25:00')
})

test('S opens Settings from any page', async ({ page }) => {
  await page.keyboard.press('s')
  await expect(page).toHaveURL('/settings')

  await openSection(page, 'Statistics')
  await page.keyboard.press('s')
  await expect(page).toHaveURL('/settings')

  await openSection(page, 'Timer')
  await button(page, 'Start').click()
  await page.keyboard.press('s')
  await expect(page).toHaveURL('/settings')
})

test('S does nothing while typing, in a dialog or menu, or with a modifier', async ({
  page,
}) => {
  await page.getByRole('button', { name: /^Edit title/ }).click()
  const field = page.getByRole('textbox', { name: 'Session title' })
  await field.fill('Draft')
  await field.press('s')
  await expect(field).toHaveValue('Drafts')
  await field.press('Escape')

  await countdown(page).click()
  await page.getByRole('button', { name: 'Cancel' }).press('s')
  await expect(page.getByRole('dialog')).toBeVisible()
  await page.keyboard.press('Escape')

  await page.getByRole('combobox', { name: 'Tag' }).click()
  await page.getByRole('option', { name: 'No tag' }).press('s')
  await expect(page.getByRole('listbox')).toBeVisible()
  await page.keyboard.press('Escape')

  await button(page, 'Start').press('Alt+s')
  await expect(page).toHaveURL('/')
})

test('a running timer survives a reload', async ({ page }) => {
  await rename(page, 'Write the report')
  await button(page, 'Start').click()
  await page.clock.fastForward('10:00')
  await page.reload()

  await expect(countdown(page)).toHaveText(/^1[45]:\d\d$/)
  await expect(button(page, 'Stop')).toBeVisible()
  await expect(page.getByRole('button', { name: /^Edit title/ })).toHaveText(
    'Write the report',
  )
})

test('a phase that ends while the tab is closed is caught up', async ({
  page,
  server,
  context,
}) => {
  await button(page, 'Start').click()
  await expect(button(page, 'Stop')).toBeVisible()
  await page.close()

  const reopened = await context.newPage()
  await reopened.clock.install({ time: Date.now() + 26 * 60_000 })
  await mockServer(reopened, server)
  await signIn(reopened)

  await expect(phase(reopened)).toHaveText('Short Break')
  await expect(countdown(reopened)).toHaveText('05:00')
  await expect(button(reopened, 'Start')).toBeVisible()
})
