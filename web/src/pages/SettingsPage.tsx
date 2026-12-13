import FormControl from '@mui/material/FormControl'
import FormControlLabel from '@mui/material/FormControlLabel'
import FormLabel from '@mui/material/FormLabel'
import Radio from '@mui/material/Radio'
import RadioGroup from '@mui/material/RadioGroup'
import Typography from '@mui/material/Typography'
import { useColorScheme } from '@mui/material/styles'

type Appearance = 'system' | 'light' | 'dark'

const appearances: { value: Appearance; label: string }[] = [
  { value: 'system', label: 'System' },
  { value: 'light', label: 'Light' },
  { value: 'dark', label: 'Dark' },
]

export default function SettingsPage() {
  const { mode, setMode } = useColorScheme()

  return (
    <>
      <Typography variant="h4" component="h1" gutterBottom>
        Settings
      </Typography>
      {mode && (
        <FormControl>
          <FormLabel id="appearance-label">Appearance</FormLabel>
          <RadioGroup
            row
            aria-labelledby="appearance-label"
            name="appearance"
            value={mode}
            onChange={(event) => setMode(event.target.value as Appearance)}
          >
            {appearances.map((appearance) => (
              <FormControlLabel
                key={appearance.value}
                value={appearance.value}
                control={<Radio />}
                label={appearance.label}
              />
            ))}
          </RadioGroup>
        </FormControl>
      )}
    </>
  )
}
