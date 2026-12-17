import Box from '@mui/material/Box'
import Typography from '@mui/material/Typography'
import { useColorScheme } from '@mui/material/styles'
import AccountSetting from '../components/AccountSetting'
import SegmentedControl from '../components/SegmentedControl'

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
      <Typography variant="h1" sx={{ mb: 3 }}>
        Settings
      </Typography>
      {mode && (
        <Box
          sx={{
            display: 'flex',
            flexWrap: 'wrap',
            alignItems: 'center',
            justifyContent: 'space-between',
            gap: 1.5,
            py: 2,
            borderTop: 1,
            borderBottom: 1,
            borderColor: 'divider',
          }}
        >
          <Typography id="appearance-label" component="span">
            Appearance
          </Typography>
          <SegmentedControl
            name="appearance"
            labelledBy="appearance-label"
            options={appearances}
            value={mode}
            onChange={setMode}
          />
        </Box>
      )}
      <AccountSetting />
    </>
  )
}
