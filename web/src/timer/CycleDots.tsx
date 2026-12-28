import Box from '@mui/material/Box'
import { phaseColor } from './phases'
import { useTimer } from './timerContext'

export default function CycleDots() {
  const { settings, status } = useTimer()
  const { cycleProgress, phase } = status
  const { cycleLength } = settings

  return (
    <Box
      role="img"
      aria-label={`Cycle: Session ${cycleProgress} of ${cycleLength}`}
      sx={{ display: 'flex', alignItems: 'center', gap: 1 }}
    >
      {Array.from({ length: cycleLength }, (_, index) => {
        const session = index + 1
        const current = session === cycleProgress
        return (
          <Box
            key={session}
            data-dot={current ? 'current' : ''}
            sx={{
              width: current ? 24 : 8,
              height: 8,
              borderRadius: 4,
              bgcolor:
                session <= cycleProgress
                  ? `${phaseColor(current ? phase : 'session')}.main`
                  : 'text.secondary',
              opacity: current ? 1 : session < cycleProgress ? 0.55 : 0.3,
              transition: 'width 200ms, background-color 200ms, opacity 200ms',
              '@media (prefers-reduced-motion: reduce)': { transition: 'none' },
            }}
          />
        )
      })}
    </Box>
  )
}
