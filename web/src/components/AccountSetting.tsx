import { useMsal } from '@azure/msal-react'
import Button from '@mui/material/Button'
import { useEffect, useState } from 'react'
import SettingRow from '../settings/SettingRow'
import type { Me } from '../sync/api'
import { useSync } from '../sync/syncContext'

export default function AccountSetting() {
  const { instance } = useMsal()
  const { api } = useSync()
  const [me, setMe] = useState<Me | null>(null)

  useEffect(() => {
    let cancelled = false
    api.getMe().then(
      (result) => {
        if (!cancelled) {
          setMe(result)
        }
      },
      () => {},
    )
    return () => {
      cancelled = true
    }
  }, [api])

  return (
    <SettingRow
      label={me ? `Signed in as ${me.name ?? me.email ?? me.id}` : 'Signed in'}
    >
      <Button variant="outlined" onClick={() => instance.logoutRedirect()}>
        Sign out
      </Button>
    </SettingRow>
  )
}
