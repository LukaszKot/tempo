export type Appearance = 'system' | 'light' | 'dark'
export type Theme = 'light' | 'dark'

export const appearances: readonly Appearance[] = ['system', 'light', 'dark']
export const appearanceStorageKey = 'tempo.appearance'

export function resolveTheme(
  _appearance: Appearance,
  _systemPrefersDark: boolean,
): Theme {
  return 'light'
}

export function loadAppearance(_storage: Storage): Appearance {
  return 'system'
}

export function saveAppearance(_storage: Storage, _appearance: Appearance) {}
