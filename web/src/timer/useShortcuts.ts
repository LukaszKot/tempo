import { useEffect } from 'react'
import { useNavigate } from 'react-router'
import { useTimer } from './timerContext'

const keepsSpace =
  'input, textarea, button, a, [role="combobox"], [role="presentation"], [role="dialog"]'

const keepsLetters = 'input, textarea, [role="presentation"], [role="dialog"]'

export function useStartStopShortcut() {
  const { store } = useTimer()

  useEffect(() => {
    function onKeyDown(event: KeyboardEvent) {
      const target = event.target as Element
      if (
        event.code !== 'Space' ||
        event.repeat ||
        event.metaKey ||
        event.ctrlKey ||
        event.altKey ||
        target.closest(keepsSpace)
      ) {
        return
      }
      event.preventDefault()
      const { state } = store.getSnapshot().status
      store.act({ type: state === 'running' ? 'stop' : 'start' })
    }
    document.addEventListener('keydown', onKeyDown)
    return () => document.removeEventListener('keydown', onKeyDown)
  }, [store])
}

export function useSettingsShortcut() {
  const navigate = useNavigate()

  useEffect(() => {
    function onKeyDown(event: KeyboardEvent) {
      const target = event.target as Element
      if (
        event.key.toLowerCase() === 's' &&
        !event.metaKey &&
        !event.ctrlKey &&
        !event.altKey &&
        !target.closest(keepsLetters)
      ) {
        void navigate('/settings')
      }
    }
    document.addEventListener('keydown', onKeyDown)
    return () => document.removeEventListener('keydown', onKeyDown)
  }, [navigate])
}
