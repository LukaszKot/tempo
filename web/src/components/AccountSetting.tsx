import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Typography from '@mui/material/Typography'
import { useIsAuthenticated, useMsal } from '@azure/msal-react'
import { useEffect, useState } from 'react'
import { apiBaseUrl, authConfig } from '../config'

type Me = { id: string; name: string | null; email: string | null }

export default function AccountSetting() {
  const { instance, accounts } = useMsal()
  const isAuthenticated = useIsAuthenticated()
  const [me, setMe] = useState<Me | null>(null)
  const [meFailed, setMeFailed] = useState(false)
  const account = accounts[0]

  useEffect(() => {
    if (!isAuthenticated || !account) {
      return
    }
    let cancelled = false
    instance
      .acquireTokenSilent({ scopes: [authConfig().apiScope], account })
      .then(({ accessToken }) =>
        fetch(`${apiBaseUrl()}/api/v1/me`, {
          headers: { Authorization: `Bearer ${accessToken}` },
        }),
      )
      .then((response) => {
        if (!response.ok) {
          throw new Error(`GET /api/v1/me returned ${response.status}.`)
        }
        return response.json() as Promise<Me>
      })
      .then((result) => {
        if (!cancelled) {
          setMe(result)
        }
      })
      .catch(() => {
        if (!cancelled) {
          setMeFailed(true)
        }
      })
    return () => {
      cancelled = true
    }
  }, [instance, account, isAuthenticated])

  return (
    <Box
      sx={{
        display: 'flex',
        flexWrap: 'wrap',
        alignItems: 'center',
        justifyContent: 'space-between',
        gap: 1.5,
        py: 2,
        borderBottom: 1,
        borderColor: 'divider',
      }}
    >
      <Typography component="span">
        {!isAuthenticated
          ? 'Account'
          : me
            ? `Signed in as ${me.name ?? me.email ?? me.id}`
            : meFailed && 'Signed in'}
      </Typography>
      {isAuthenticated ? (
        <Button variant="outlined" onClick={() => instance.logoutRedirect()}>
          Sign out
        </Button>
      ) : (
        <Button
          variant="contained"
          onClick={() =>
            instance.loginRedirect({ scopes: [authConfig().apiScope] })
          }
        >
          Sign in
        </Button>
      )}
    </Box>
  )
}
