import AddRoundedIcon from '@mui/icons-material/AddRounded'
import ArrowDownwardRoundedIcon from '@mui/icons-material/ArrowDownwardRounded'
import ArrowUpwardRoundedIcon from '@mui/icons-material/ArrowUpwardRounded'
import ChevronLeftRoundedIcon from '@mui/icons-material/ChevronLeftRounded'
import DeleteOutlineRoundedIcon from '@mui/icons-material/DeleteOutlineRounded'
import EditOutlinedIcon from '@mui/icons-material/EditOutlined'
import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import IconButton from '@mui/material/IconButton'
import Typography from '@mui/material/Typography'
import { useState } from 'react'
import { Link, useSearchParams } from 'react-router'
import { timerSettingsOf, type Tag } from '../sync/records'
import { useSynced } from '../sync/syncContext'
import DeleteTagDialog from '../tags/DeleteTagDialog'
import TagDialog from '../tags/TagDialog'
import TagSwatch from '../tags/TagSwatch'

export default function TagsPage() {
  const { store, settings, tags } = useSynced()
  const [searchParams, setSearchParams] = useSearchParams()
  const [adding, setAdding] = useState(false)
  const [deleting, setDeleting] = useState<Tag | null>(null)
  const editing = tags.find(({ id }) => id === searchParams.get('edit'))
  const newPreset = timerSettingsOf(settings)

  return (
    <>
      <Button
        component={Link}
        to="/settings"
        startIcon={<ChevronLeftRoundedIcon />}
        sx={{ ml: -1, mb: 1 }}
      >
        Settings
      </Button>
      <Box
        sx={{
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'space-between',
          mb: 2,
        }}
      >
        <Typography variant="h1" id="tags-title">
          Tags
        </Typography>
        <Button
          variant="contained"
          startIcon={<AddRoundedIcon />}
          onClick={() => setAdding(true)}
        >
          Add tag
        </Button>
      </Box>
      {tags.length === 0 && (
        <Typography sx={{ color: 'text.secondary' }}>
          No tags yet. Add one to group your Sessions.
        </Typography>
      )}
      <Box
        component="ul"
        aria-labelledby="tags-title"
        sx={{ listStyle: 'none', m: 0, p: 0 }}
      >
        {tags.map((tag, index) => (
          <Box
            component="li"
            key={tag.id}
            sx={{
              display: 'flex',
              alignItems: 'center',
              gap: 1.5,
              py: 1,
              borderBottom: 1,
              borderColor: 'divider',
            }}
          >
            <TagSwatch color={tag.color} />
            <Box sx={{ flex: 1, minWidth: 0 }}>
              <Typography sx={{ overflowWrap: 'anywhere' }}>
                {tag.title}
              </Typography>
              {tag.preset && (
                <Typography variant="body2" sx={{ color: 'text.secondary' }}>
                  {`Preset: ${tag.preset.sessionMinutes} / ${tag.preset.shortBreakMinutes} / ${tag.preset.longBreakMinutes} min`}
                </Typography>
              )}
            </Box>
            <Box sx={{ display: 'flex', flexShrink: 0 }}>
              <IconButton
                aria-label={`Move ${tag.title} up`}
                disabled={index === 0}
                onClick={() => void store.moveTag(tag.id, -1)}
              >
                <ArrowUpwardRoundedIcon fontSize="small" />
              </IconButton>
              <IconButton
                aria-label={`Move ${tag.title} down`}
                disabled={index === tags.length - 1}
                onClick={() => void store.moveTag(tag.id, 1)}
              >
                <ArrowDownwardRoundedIcon fontSize="small" />
              </IconButton>
              <IconButton
                aria-label={`Edit ${tag.title}`}
                onClick={() => setSearchParams({ edit: tag.id })}
              >
                <EditOutlinedIcon fontSize="small" />
              </IconButton>
              <IconButton
                aria-label={`Delete ${tag.title}`}
                onClick={() => setDeleting(tag)}
              >
                <DeleteOutlineRoundedIcon fontSize="small" />
              </IconButton>
            </Box>
          </Box>
        ))}
      </Box>
      {adding && (
        <TagDialog
          tag={null}
          newPreset={newPreset}
          onSave={(draft) => void store.addTag(draft)}
          onClose={() => setAdding(false)}
        />
      )}
      {editing && (
        <TagDialog
          key={editing.id}
          tag={editing}
          newPreset={newPreset}
          onSave={(draft) => void store.editTag(editing.id, draft)}
          onClose={() => setSearchParams({}, { replace: true })}
        />
      )}
      {deleting && (
        <DeleteTagDialog
          tag={deleting}
          onDelete={() => void store.deleteTag(deleting.id)}
          onClose={() => setDeleting(null)}
        />
      )}
    </>
  )
}
