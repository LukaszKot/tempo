import { useColorScheme } from '@mui/material/styles'
import { useEffect } from 'react'
import { useSynced } from '../sync/syncContext'

export default function AppearanceSync() {
  const { settings } = useSynced()
  const { setMode } = useColorScheme()

  useEffect(() => setMode(settings.appearance), [settings.appearance, setMode])

  return null
}
