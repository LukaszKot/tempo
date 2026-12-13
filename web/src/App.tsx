import { Route, Routes } from 'react-router'
import { useAppearance } from './appearance'
import Navigation from './components/Navigation'
import SettingsPage from './pages/SettingsPage'
import StatisticsPage from './pages/StatisticsPage'
import TimerPage from './pages/TimerPage'

export default function App() {
  const [appearance, setAppearance] = useAppearance()

  return (
    <div className="shell">
      <Navigation />
      <main className="content">
        <Routes>
          <Route path="/" element={<TimerPage />} />
          <Route path="/statistics" element={<StatisticsPage />} />
          <Route
            path="/settings"
            element={
              <SettingsPage
                appearance={appearance}
                onAppearanceChange={setAppearance}
              />
            }
          />
        </Routes>
      </main>
    </div>
  )
}
