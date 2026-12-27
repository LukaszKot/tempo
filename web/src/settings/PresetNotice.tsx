import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Typography from '@mui/material/Typography'
import type { Tag } from '../sync/records'
import TagSwatch from '../tags/TagSwatch'

export default function PresetNotice({ tag }: { tag: Tag }) {
  return (
    <Box
      role="status"
      sx={{
        display: 'flex',
        flexWrap: 'wrap',
        alignItems: 'center',
        gap: 1.5,
        p: 2,
        mb: 1,
        borderRadius: 1,
        bgcolor: 'background.paper',
        border: 1,
        borderColor: 'divider',
      }}
    >
      <TagSwatch color={tag.color} />
      <Box sx={{ flex: 1, minWidth: 200 }}>
        <Typography sx={{ fontWeight: 600 }}>Preset active</Typography>
        <Typography variant="body2" sx={{ color: 'text.secondary' }}>
          {tag.title} sets these while it’s selected. Deselect it to use your
          own settings.
        </Typography>
      </Box>
      <Button href={`/settings/tags?edit=${tag.id}`}>Edit {tag.title}</Button>
    </Box>
  )
}
