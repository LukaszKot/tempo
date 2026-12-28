import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import type { Ref } from 'react'
import { phaseColor } from './phases'
import { useTimer } from './timerContext'

const secondary = [
  { label: 'Previous', type: 'previous' },
  { label: 'Restart cycle', type: 'restart' },
  { label: 'Skip', type: 'skip' },
  { label: 'Next', type: 'next' },
] as const

export default function TimerControls({
  startRef,
}: {
  startRef: Ref<HTMLButtonElement>
}) {
  const { store, status } = useTimer()
  const running = status.state === 'running'

  return (
    <Box
      sx={{
        display: 'flex',
        flexDirection: 'column',
        alignItems: 'center',
        gap: 2,
      }}
    >
      <Button
        ref={startRef}
        variant="contained"
        size="large"
        disableElevation
        color={phaseColor(status.phase)}
        onClick={() => store.act({ type: running ? 'stop' : 'start' })}
        sx={{
          minWidth: 176,
          minHeight: 56,
          borderRadius: 7,
          fontSize: '1.125rem',
          fontWeight: 600,
        }}
      >
        {running ? 'Stop' : 'Start'}
      </Button>
      <Box
        role="group"
        aria-label="More controls"
        data-secondary-controls
        sx={{ display: 'flex', flexWrap: 'wrap', justifyContent: 'center' }}
      >
        {secondary.map(({ label, type }) => (
          <Button
            key={type}
            onMouseDown={(event) => event.preventDefault()}
            onClick={() => store.act({ type })}
            sx={{
              color: 'text.secondary',
              minHeight: 44,
              px: 1.5,
              '&:hover': { color: 'text.primary' },
            }}
          >
            {label}
          </Button>
        ))}
      </Box>
    </Box>
  )
}
