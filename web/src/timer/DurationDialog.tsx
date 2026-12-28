import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Dialog from '@mui/material/Dialog'
import DialogActions from '@mui/material/DialogActions'
import DialogContent from '@mui/material/DialogContent'
import DialogTitle from '@mui/material/DialogTitle'
import TextField from '@mui/material/TextField'
import Typography from '@mui/material/Typography'
import { useId, useState } from 'react'
import {
  durationPresets,
  isDuration,
  maxMinutes,
  minMinutes,
} from '../settings/durations'
import { phaseNames } from './phases'
import type { Phase } from './timer'

type Props = {
  phase: Phase
  minutes: number
  onSave: (minutes: number) => void
  onClose: () => void
}

export default function DurationDialog({
  phase,
  minutes,
  onSave,
  onClose,
}: Props) {
  const titleId = useId()
  const [draft, setDraft] = useState(String(minutes))
  const [invalid, setInvalid] = useState(false)

  return (
    <Dialog
      open
      fullWidth
      maxWidth="xs"
      disableRestoreFocus
      onClose={onClose}
      aria-labelledby={titleId}
      slotProps={{
        paper: {
          component: 'form',
          onSubmit: (event: React.FormEvent) => {
            event.preventDefault()
            if (isDuration(Number(draft))) {
              onSave(Number(draft))
            } else {
              setInvalid(true)
            }
          },
        },
      }}
    >
      <DialogTitle id={titleId}>Set {phaseNames[phase]} time</DialogTitle>
      <DialogContent>
        <Typography variant="body2" sx={{ color: 'text.secondary', mb: 2 }}>
          Sets the time left, just this once. Your settings stay the same.
        </Typography>
        <Box sx={{ display: 'flex', flexWrap: 'wrap', gap: 1, mb: 3 }}>
          {durationPresets[phase].map((preset) => (
            <Button
              key={preset}
              variant="outlined"
              color="inherit"
              onClick={() => onSave(preset)}
              sx={{ borderColor: 'divider' }}
            >
              {preset} min
            </Button>
          ))}
        </Box>
        <TextField
          label="Minutes"
          type="number"
          size="small"
          margin="dense"
          autoFocus
          value={draft}
          error={invalid}
          helperText={
            invalid && `Enter ${minMinutes} to ${maxMinutes} minutes.`
          }
          onChange={(event) => setDraft(event.target.value)}
          slotProps={{
            htmlInput: { step: 'any' },
          }}
        />
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Cancel</Button>
        <Button type="submit" variant="contained">
          Set time
        </Button>
      </DialogActions>
    </Dialog>
  )
}
