import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router'
import './index.css'
import App from './App.tsx'
import { applyTheme, loadAppearance, resolveTheme } from './appearance'

applyTheme(
  resolveTheme(
    loadAppearance(localStorage),
    window.matchMedia('(prefers-color-scheme: dark)').matches,
  ),
)

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <BrowserRouter>
      <App />
    </BrowserRouter>
  </StrictMode>,
)
