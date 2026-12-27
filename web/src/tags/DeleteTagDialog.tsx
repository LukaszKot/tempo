import Button from '@mui/material/Button'
import Dialog from '@mui/material/Dialog'
import DialogActions from '@mui/material/DialogActions'
import DialogContent from '@mui/material/DialogContent'
import DialogContentText from '@mui/material/DialogContentText'
import DialogTitle from '@mui/material/DialogTitle'
import { useId } from 'react'
import type { Tag } from '../sync/records'

type Props = { tag: Tag; onDelete: () => void; onClose: () => void }

export default function DeleteTagDialog({ tag, onDelete, onClose }: Props) {
  const titleId = useId()

  return (
    <Dialog open onClose={onClose} aria-labelledby={titleId}>
      <DialogTitle id={titleId}>Delete “{tag.title}”?</DialogTitle>
      <DialogContent>
        <DialogContentText>
          Sessions with this tag are kept, without a tag.
        </DialogContentText>
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Cancel</Button>
        <Button
          color="error"
          onClick={() => {
            onDelete()
            onClose()
          }}
        >
          Delete
        </Button>
      </DialogActions>
    </Dialog>
  )
}
