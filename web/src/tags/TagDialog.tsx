import Button from '@mui/material/Button'
import Dialog from '@mui/material/Dialog'
import DialogActions from '@mui/material/DialogActions'
import DialogContent from '@mui/material/DialogContent'
import DialogTitle from '@mui/material/DialogTitle'
import TextField from '@mui/material/TextField'
import Typography from '@mui/material/Typography'
import { useId, useState } from 'react'
import SwitchSetting from '../settings/SwitchSetting'
import TimerSettingsFields from '../settings/TimerSettingsFields'
import type { Tag, TagDraft, TimerSettings } from '../sync/records'
import TagColorPicker from './TagColorPicker'
import { tagColors } from './tagColors'

type Props = {
  tag: Tag | null
  newPreset: TimerSettings
  onSave: (draft: TagDraft) => void
  onClose: () => void
}

export default function TagDialog({ tag, newPreset, onSave, onClose }: Props) {
  const titleId = useId()
  const [title, setTitle] = useState(tag?.title ?? '')
  const [color, setColor] = useState(tag?.color ?? tagColors[0].value)
  const [preset, setPreset] = useState(tag?.preset ?? null)

  return (
    <Dialog
      open
      fullWidth
      maxWidth="xs"
      onClose={onClose}
      aria-labelledby={titleId}
      slotProps={{
        paper: {
          component: 'form',
          onSubmit: (event: React.FormEvent) => {
            event.preventDefault()
            onSave({ title: title.trim(), color, preset })
            onClose()
          },
        },
      }}
    >
      <DialogTitle id={titleId}>{tag ? 'Edit tag' : 'Add tag'}</DialogTitle>
      <DialogContent>
        <TextField
          label="Title"
          fullWidth
          autoFocus
          margin="dense"
          value={title}
          onChange={(event) => setTitle(event.target.value)}
        />
        <TagColorPicker value={color} onChange={setColor} />
        <SwitchSetting
          label="Use a preset"
          checked={preset !== null}
          onChange={(on) => setPreset(on ? (tag?.preset ?? newPreset) : null)}
        />
        {preset ? (
          <TimerSettingsFields
            value={preset}
            onChange={(change) => setPreset({ ...preset, ...change })}
          />
        ) : (
          <Typography variant="body2" sx={{ color: 'text.secondary', mt: 1 }}>
            A preset replaces your timer settings while this tag is selected.
          </Typography>
        )}
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Cancel</Button>
        <Button type="submit" variant="contained" disabled={!title.trim()}>
          {tag ? 'Save' : 'Add'}
        </Button>
      </DialogActions>
    </Dialog>
  )
}
