import { InteractionStatus } from '@azure/msal-browser'
import { useMsal } from '@azure/msal-react'
import Container from '@mui/material/Container'
import useMediaQuery from '@mui/material/useMediaQuery'
import { useTheme } from '@mui/material/styles'
import { useCallback, useState } from 'react'
import { Route, Routes } from 'react-router'
import AppearanceSync from './components/AppearanceSync'
import { BottomTabBar, TopNavigation } from './components/Navigation'
import SettingsPage from './pages/SettingsPage'
import SignInPage from './pages/SignInPage'
import StatisticsPage from './pages/StatisticsPage'
import TagsPage from './pages/TagsPage'
import TimerPage from './pages/TimerPage'
import SyncProvider from './sync/SyncProvider'
import TimerProvider from './timer/TimerProvider'
import { useSettingsShortcut } from './timer/useShortcuts'

export default function App() {
  const { accounts, inProgress } = useMsal()
  const [signInRequired, setSignInRequired] = useState(false)
  const requireSignIn = useCallback(() => setSignInRequired(true), [])
  const account = accounts[0]

  if (account && !signInRequired) {
    return (
      <SyncProvider account={account} onSignInRequired={requireSignIn}>
        <AppearanceSync />
        <TimerProvider
          key={account.homeAccountId}
          accountId={account.homeAccountId}
        >
          <Shell />
        </TimerProvider>
      </SyncProvider>
    )
  }
  return inProgress === InteractionStatus.None ? <SignInPage /> : null
}

function Shell() {
  const theme = useTheme()
  const wide = useMediaQuery(theme.breakpoints.up('md'), { noSsr: true })
  useSettingsShortcut()

  return (
    <>
      {wide && <TopNavigation />}
      <Container
        component="main"
        maxWidth="md"
        sx={{
          pt: wide ? 5 : 4,
          pb: wide ? 5 : 'calc(56px + env(safe-area-inset-bottom) + 32px)',
        }}
      >
        <Routes>
          <Route path="/" element={<TimerPage />} />
          <Route path="/statistics" element={<StatisticsPage />} />
          <Route path="/settings" element={<SettingsPage />} />
          <Route path="/settings/tags" element={<TagsPage />} />
        </Routes>
      </Container>
      {!wide && <BottomTabBar />}
    </>
  )
}
