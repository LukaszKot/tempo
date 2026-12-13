import BarChartIcon from '@mui/icons-material/BarChart'
import SettingsIcon from '@mui/icons-material/Settings'
import TimerIcon from '@mui/icons-material/Timer'
import AppBar from '@mui/material/AppBar'
import BottomNavigation from '@mui/material/BottomNavigation'
import BottomNavigationAction from '@mui/material/BottomNavigationAction'
import Button from '@mui/material/Button'
import Paper from '@mui/material/Paper'
import Toolbar from '@mui/material/Toolbar'
import Typography from '@mui/material/Typography'
import { useLocation } from 'react-router'

const sections = [
  { name: 'Timer', path: '/', icon: <TimerIcon /> },
  { name: 'Statistics', path: '/statistics', icon: <BarChartIcon /> },
  { name: 'Settings', path: '/settings', icon: <SettingsIcon /> },
]

export function TopNavigation() {
  return (
    <AppBar position="sticky" color="default" elevation={0}>
      <Toolbar
        component="nav"
        aria-label="Sections"
        sx={{ gap: 1, borderBottom: 1, borderColor: 'divider' }}
      >
        <Typography variant="h6" component="span" sx={{ mr: 3 }}>
          Tempo
        </Typography>
        {sections.map((section) => (
          <Button
            key={section.path}
            href={section.path}
            color="inherit"
            sx={{ '&[aria-current="page"]': { color: 'primary.main' } }}
          >
            {section.name}
          </Button>
        ))}
      </Toolbar>
    </AppBar>
  )
}

export function BottomTabBar() {
  const { pathname } = useLocation()

  return (
    <Paper
      elevation={3}
      square
      sx={{
        position: 'fixed',
        bottom: 0,
        left: 0,
        right: 0,
        pb: 'env(safe-area-inset-bottom)',
      }}
    >
      <BottomNavigation
        showLabels
        component="nav"
        aria-label="Sections"
        value={pathname}
      >
        {sections.map((section) => (
          <BottomNavigationAction
            key={section.path}
            label={section.name}
            icon={section.icon}
            value={section.path}
            href={section.path}
          />
        ))}
      </BottomNavigation>
    </Paper>
  )
}
