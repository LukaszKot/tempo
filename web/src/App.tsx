import Container from '@mui/material/Container'
import useMediaQuery from '@mui/material/useMediaQuery'
import { useTheme } from '@mui/material/styles'
import { Route, Routes } from 'react-router'
import { BottomTabBar, TopNavigation } from './components/Navigation'
import SettingsPage from './pages/SettingsPage'
import StatisticsPage from './pages/StatisticsPage'
import TimerPage from './pages/TimerPage'

export default function App() {
  const theme = useTheme()
  const wide = useMediaQuery(theme.breakpoints.up('md'), { noSsr: true })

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
        </Routes>
      </Container>
      {!wide && <BottomTabBar />}
    </>
  )
}
