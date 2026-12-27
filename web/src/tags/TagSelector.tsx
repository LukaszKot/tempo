import Box from '@mui/material/Box'
import ChoiceSelect from '../settings/ChoiceSelect'
import { useSynced } from '../sync/syncContext'
import TagSwatch from './TagSwatch'

export default function TagSelector() {
  const { store, tags, selectedTag } = useSynced()

  return (
    <ChoiceSelect
      label="Tag"
      value={selectedTag?.id ?? ''}
      options={[
        { value: '', label: 'No tag' },
        ...tags.map((tag) => ({
          value: tag.id,
          label: (
            <Box
              component="span"
              sx={{ display: 'flex', alignItems: 'center', gap: 1 }}
            >
              <TagSwatch color={tag.color} />
              {tag.title}
            </Box>
          ),
        })),
      ]}
      onChange={(id) => void store.selectTag(id || null)}
    />
  )
}
