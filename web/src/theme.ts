import { createTheme } from '@mui/material/styles'
import RouterLink from './components/RouterLink'

export const appearanceStorageKey = 'tempo.appearance'

export const theme = createTheme({
  cssVariables: { colorSchemeSelector: 'data' },
  colorSchemes: {
    light: {
      palette: {
        primary: { main: '#D93A30' },
        secondary: { main: '#187A8C' },
        text: { primary: '#1D1F24', secondary: '#5F636B' },
        background: { default: '#F6F7F8', paper: '#FFFFFF' },
        divider: '#E3E5E8',
      },
    },
    dark: {
      palette: {
        primary: { main: '#FF6B5E' },
        secondary: { main: '#5CC4D6' },
        text: { primary: '#ECEDEF', secondary: '#A0A4AC' },
        background: { default: '#1A1C20', paper: '#22252A' },
        divider: '#33363C',
      },
    },
  },
  shape: { borderRadius: 10 },
  typography: {
    fontFamily:
      '-apple-system, BlinkMacSystemFont, "Segoe UI", system-ui, sans-serif',
    h1: { fontSize: '1.75rem', fontWeight: 600, letterSpacing: '-0.015em' },
    h2: { fontSize: '1.125rem', fontWeight: 600, letterSpacing: '-0.01em' },
    button: { textTransform: 'none', fontWeight: 500 },
  },
  components: {
    MuiButtonBase: {
      defaultProps: { LinkComponent: RouterLink, disableRipple: true },
    },
    MuiCssBaseline: {
      styleOverrides: (theme) => ({
        ':focus-visible': {
          outline: `2px solid ${theme.vars.palette.primary.main}`,
          outlineOffset: 2,
        },
      }),
    },
  },
})
