import BarChartRoundedIcon from '@mui/icons-material/BarChartRounded'
import SettingsRoundedIcon from '@mui/icons-material/SettingsRounded'
import TimerRoundedIcon from '@mui/icons-material/TimerRounded'
import BottomNavigation from '@mui/material/BottomNavigation'
import BottomNavigationAction from '@mui/material/BottomNavigationAction'
import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Container from '@mui/material/Container'
import Typography from '@mui/material/Typography'
import { useLocation } from 'react-router'

const sections = [
  { name: 'Timer', path: '/', icon: <TimerRoundedIcon /> },
  { name: 'Statistics', path: '/statistics', icon: <BarChartRoundedIcon /> },
  { name: 'Settings', path: '/settings', icon: <SettingsRoundedIcon /> },
]

const translucentBar = {
  backgroundColor: 'rgba(var(--mui-palette-background-defaultChannel) / 0.8)',
  backdropFilter: 'saturate(180%) blur(16px)',
  zIndex: 'appBar',
}

export function TopNavigation() {
  return (
    <Box
      component="header"
      sx={{
        ...translucentBar,
        position: 'sticky',
        top: 0,
        borderBottom: 1,
        borderColor: 'divider',
      }}
    >
      <Container
        component="nav"
        aria-label="Sections"
        maxWidth="md"
        sx={{ display: 'flex', alignItems: 'center', gap: 0.5, height: 56 }}
      >
        <Typography
          component="span"
          sx={{
            fontWeight: 700,
            fontSize: '1.125rem',
            letterSpacing: '-0.02em',
            mr: 'auto',
          }}
        >
          Tempo
        </Typography>
        {sections.map((section) => (
          <Button
            key={section.path}
            href={section.path}
            sx={{
              color: 'text.secondary',
              px: 1.5,
              '&:hover': { color: 'text.primary', bgcolor: 'transparent' },
              '&[aria-current="page"]': {
                color: 'primary.main',
                fontWeight: 600,
              },
            }}
          >
            {section.name}
          </Button>
        ))}
      </Container>
    </Box>
  )
}

export function BottomTabBar() {
  const { pathname } = useLocation()

  return (
    <Box
      sx={{
        ...translucentBar,
        position: 'fixed',
        bottom: 0,
        left: 0,
        right: 0,
        borderTop: 1,
        borderColor: 'divider',
        pb: 'env(safe-area-inset-bottom)',
      }}
    >
      <BottomNavigation
        showLabels
        component="nav"
        aria-label="Sections"
        value={`/${pathname.split('/')[1]}`}
        sx={{ bgcolor: 'transparent' }}
      >
        {sections.map((section) => (
          <BottomNavigationAction
            key={section.path}
            label={section.name}
            icon={section.icon}
            value={section.path}
            href={section.path}
            sx={{
              color: 'text.secondary',
              '&.Mui-selected': { color: 'primary.main' },
              '& .MuiBottomNavigationAction-label.Mui-selected': {
                fontSize: '0.75rem',
                fontWeight: 600,
              },
            }}
          />
        ))}
      </BottomNavigation>
    </Box>
  )
}
