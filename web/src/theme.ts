import { createTheme } from '@mui/material/styles'
import RouterLink from './components/RouterLink'

export const appearanceStorageKey = 'tempo.appearance'

export const theme = createTheme({
  cssVariables: { colorSchemeSelector: 'data' },
  colorSchemes: { light: true, dark: true },
  typography: { fontFamily: 'system-ui, sans-serif' },
  components: {
    MuiButtonBase: { defaultProps: { LinkComponent: RouterLink } },
  },
})
