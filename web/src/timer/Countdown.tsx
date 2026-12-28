import ButtonBase from '@mui/material/ButtonBase'
import { useRef, useState } from 'react'
import { flushSync } from 'react-dom'
import DurationDialog from './DurationDialog'
import type { Phase } from './timer'
import { useTimer } from './timerContext'

function format(seconds: number) {
  const pad = (value: number) => String(value).padStart(2, '0')
  return `${pad(Math.floor(seconds / 60))}:${pad(seconds % 60)}`
}

export default function Countdown({ onSaved }: { onSaved: () => void }) {
  const { store, status } = useTimer()
  const [editing, setEditing] = useState<{
    phase: Phase
    minutes: number
  } | null>(null)
  const button = useRef<HTMLButtonElement>(null)
  const time = format(status.remainingSeconds)

  function close() {
    flushSync(() => setEditing(null))
  }

  return (
    <>
      <ButtonBase
        ref={button}
        aria-label={`Change time, ${time} left`}
        onClick={() =>
          setEditing({
            phase: status.phase,
            minutes: Math.ceil(status.remainingSeconds / 60),
          })
        }
        sx={{
          fontFamily: 'inherit',
          fontSize: 'clamp(5.5rem, 27vw, 9rem)',
          fontWeight: 300,
          fontVariantNumeric: 'tabular-nums',
          lineHeight: 1,
          letterSpacing: '-0.045em',
          borderRadius: 3,
          px: 2,
          py: 1,
          '&:hover': { bgcolor: 'action.hover' },
        }}
      >
        {time}
      </ButtonBase>
      {editing && (
        <DurationDialog
          phase={editing.phase}
          minutes={editing.minutes}
          onSave={(minutes) => {
            store.act({ type: 'setDuration', minutes })
            close()
            onSaved()
          }}
          onClose={() => {
            close()
            button.current?.focus()
          }}
        />
      )}
    </>
  )
}
