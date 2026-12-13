import { beforeEach, describe, expect, it } from 'vitest'
import {
  appearanceStorageKey,
  loadAppearance,
  resolveTheme,
  saveAppearance,
} from './appearance'

describe('resolveTheme', () => {
  it.each([
    ['system', false, 'light'],
    ['system', true, 'dark'],
    ['light', true, 'light'],
    ['light', false, 'light'],
    ['dark', false, 'dark'],
    ['dark', true, 'dark'],
  ] as const)(
    '%s with system dark %s resolves to %s',
    (appearance, systemPrefersDark, theme) => {
      expect(resolveTheme(appearance, systemPrefersDark)).toBe(theme)
    },
  )
})

describe('loadAppearance and saveAppearance', () => {
  beforeEach(() => localStorage.clear())

  it('defaults to system when nothing is stored', () => {
    expect(loadAppearance(localStorage)).toBe('system')
  })

  it.each(['light', 'dark', 'system'] as const)(
    'restores a saved %s choice',
    (appearance) => {
      saveAppearance(localStorage, appearance)
      expect(loadAppearance(localStorage)).toBe(appearance)
    },
  )

  it('stores the choice under tempo.appearance', () => {
    saveAppearance(localStorage, 'dark')
    expect(localStorage.getItem(appearanceStorageKey)).toBe('dark')
  })

  it('reads an unknown stored value as system', () => {
    localStorage.setItem(appearanceStorageKey, 'sepia')
    expect(loadAppearance(localStorage)).toBe('system')
  })
})
