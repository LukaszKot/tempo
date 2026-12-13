import { useCallback, useEffect, useState } from 'react'

export type Appearance = 'system' | 'light' | 'dark'
export type Theme = 'light' | 'dark'

export const appearances: readonly Appearance[] = ['system', 'light', 'dark']
export const appearanceStorageKey = 'tempo.appearance'

const darkSchemeQuery = '(prefers-color-scheme: dark)'

export function resolveTheme(
  appearance: Appearance,
  systemPrefersDark: boolean,
): Theme {
  if (appearance === 'system') return systemPrefersDark ? 'dark' : 'light'
  return appearance
}

function isAppearance(value: string | null): value is Appearance {
  return appearances.some((appearance) => appearance === value)
}

export function loadAppearance(storage: Storage): Appearance {
  const stored = storage.getItem(appearanceStorageKey)
  return isAppearance(stored) ? stored : 'system'
}

export function saveAppearance(storage: Storage, appearance: Appearance) {
  storage.setItem(appearanceStorageKey, appearance)
}

export function applyTheme(theme: Theme) {
  document.documentElement.dataset.theme = theme
}

export function useAppearance() {
  const [appearance, setAppearanceState] = useState(() =>
    loadAppearance(localStorage),
  )

  useEffect(() => {
    const media = window.matchMedia(darkSchemeQuery)
    const update = () => applyTheme(resolveTheme(appearance, media.matches))
    update()
    media.addEventListener('change', update)
    return () => media.removeEventListener('change', update)
  }, [appearance])

  const setAppearance = useCallback((next: Appearance) => {
    saveAppearance(localStorage, next)
    setAppearanceState(next)
  }, [])

  return [appearance, setAppearance] as const
}
