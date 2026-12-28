import ButtonBase from '@mui/material/ButtonBase'
import InputBase from '@mui/material/InputBase'
import { useState } from 'react'
import { flushSync } from 'react-dom'
import { useTimer } from './timerContext'

const text = {
  fontFamily: 'inherit',
  fontSize: '1.375rem',
  fontWeight: 600,
  lineHeight: 1.4,
  letterSpacing: '-0.01em',
  borderRadius: 1,
  px: 1.5,
  py: 0.5,
}

export default function SessionTitle({ onSaved }: { onSaved: () => void }) {
  const { store, title } = useTimer()
  const [draft, setDraft] = useState<string | null>(null)

  if (draft === null) {
    return (
      <ButtonBase
        aria-label={`Edit title: ${title}`}
        onClick={() => setDraft(title)}
        sx={{
          ...text,
          maxWidth: '100%',
          overflowWrap: 'anywhere',
          '&:hover': { bgcolor: 'action.hover' },
        }}
      >
        {title}
      </ButtonBase>
    )
  }

  return (
    <InputBase
      autoFocus
      fullWidth
      value={draft}
      onFocus={(event) => event.target.select()}
      onChange={(event) => setDraft(event.target.value)}
      onBlur={() => {
        store.rename(draft)
        setDraft(null)
      }}
      onKeyDown={(event) => {
        if (event.key === 'Enter' && !event.nativeEvent.isComposing) {
          event.preventDefault()
          store.rename(draft)
          flushSync(() => setDraft(null))
          onSaved()
        }
        if (event.key === 'Escape') {
          setDraft(null)
        }
      }}
      slotProps={{ input: { 'aria-label': 'Session title' } }}
      sx={{
        ...text,
        maxWidth: 420,
        bgcolor: 'action.hover',
        '& input': { p: 0, height: 'auto', textAlign: 'center' },
      }}
    />
  )
}
