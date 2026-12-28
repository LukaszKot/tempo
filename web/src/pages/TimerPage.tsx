import Box from '@mui/material/Box'
import Typography from '@mui/material/Typography'
import { useRef } from 'react'
import TagSelector from '../tags/TagSelector'
import Countdown from '../timer/Countdown'
import CycleDots from '../timer/CycleDots'
import { phaseColor, phaseNames } from '../timer/phases'
import SessionTitle from '../timer/SessionTitle'
import TimerControls from '../timer/TimerControls'
import { useTimer } from '../timer/timerContext'
import { useStartStopShortcut } from '../timer/useShortcuts'

const visuallyHidden = {
  position: 'absolute',
  width: '1px',
  height: '1px',
  overflow: 'hidden',
  clipPath: 'inset(50%)',
  whiteSpace: 'nowrap',
}

export default function TimerPage() {
  const { settings, status } = useTimer()
  const start = useRef<HTMLButtonElement>(null)
  const focusStart = () => start.current?.focus()
  const isSession = status.phase === 'session'
  useStartStopShortcut()

  return (
    <Box
      sx={{
        display: 'flex',
        flexDirection: 'column',
        alignItems: 'center',
        pt: { xs: 3, md: 7 },
        '@media (hover: hover)': {
          '& [data-secondary-controls]': {
            opacity: 0,
            transition: 'opacity 150ms',
          },
          '&:hover [data-secondary-controls], & [data-secondary-controls]:focus-within':
            { opacity: 1 },
        },
      }}
    >
      <Typography variant="h1" sx={visuallyHidden}>
        Timer
      </Typography>
      <Typography
        data-testid="phase"
        sx={{ color: `${phaseColor(status.phase)}.main`, fontWeight: 600 }}
      >
        {isSession
          ? `Session ${status.cycleProgress} of ${settings.cycleLength}`
          : phaseNames[status.phase]}
      </Typography>
      <Box
        sx={{
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'center',
          width: '100%',
          minHeight: 48,
        }}
      >
        {isSession && <SessionTitle onSaved={focusStart} />}
      </Box>
      <Countdown onSaved={focusStart} />
      <Box sx={{ mt: 2, mb: 4 }}>
        <CycleDots />
      </Box>
      <TimerControls startRef={start} />
      <Box sx={{ mt: 3 }}>
        <TagSelector />
      </Box>
    </Box>
  )
}
