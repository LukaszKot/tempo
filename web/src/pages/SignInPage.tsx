import { useMsal } from '@azure/msal-react'
import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Typography from '@mui/material/Typography'
import { authConfig } from '../config'

export default function SignInPage() {
  const { instance } = useMsal()

  return (
    <Box
      component="main"
      sx={{
        minHeight: '100dvh',
        display: 'flex',
        flexDirection: 'column',
        alignItems: 'center',
        justifyContent: 'center',
        textAlign: 'center',
        gap: 1,
        px: 3,
      }}
    >
      <Typography variant="h1">Tempo</Typography>
      <Typography sx={{ color: 'text.secondary', mb: 2 }}>
        Sign in to use your timer on iPhone and the web.
      </Typography>
      <Button
        variant="contained"
        size="large"
        onClick={() =>
          instance.loginRedirect({ scopes: [authConfig().apiScope] })
        }
      >
        Sign in
      </Button>
    </Box>
  )
}
