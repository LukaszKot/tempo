import Box from '@mui/material/Box'
import { tagColors } from './tagColors'

type Props = { value: string; onChange: (color: string) => void }

export default function TagColorPicker({ value, onChange }: Props) {
  return (
    <Box
      role="radiogroup"
      aria-label="Colour"
      sx={{ display: 'flex', flexWrap: 'wrap', gap: 1.25, py: 1 }}
    >
      {tagColors.map((color) => (
        <Box
          key={color.value}
          component="input"
          type="radio"
          name="tag-color"
          aria-label={color.name}
          title={color.name}
          checked={color.value === value}
          onChange={() => onChange(color.value)}
          sx={{
            appearance: 'none',
            width: 32,
            height: 32,
            m: 0,
            borderRadius: '50%',
            bgcolor: color.value,
            cursor: 'pointer',
            '&:checked': {
              boxShadow:
                '0 0 0 2px var(--mui-palette-background-paper), 0 0 0 4px currentColor',
            },
            '&:focus-visible': { outlineOffset: 6 },
          }}
        />
      ))}
    </Box>
  )
}
