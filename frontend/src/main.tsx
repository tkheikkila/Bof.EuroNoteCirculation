import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { CssBaseline, ThemeProvider, createTheme } from '@mui/material'
import { LocalizationProvider } from '@mui/x-date-pickers'
import { AdapterDateFns } from '@mui/x-date-pickers/AdapterDateFns'
import './index.css'
import App from './App.tsx'
import { EuroDataProvider } from './context/EuroDataProvider'
import { LanguageProvider } from './i18n/LanguageContext'

const theme = createTheme({
  palette: {
    primary: { main: '#003399' },
    secondary: { main: '#FFCC00' },
  },
  typography: {
    fontFamily: '"Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif',
  },
})

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <LanguageProvider>
        <LocalizationProvider dateAdapter={AdapterDateFns}>
          <EuroDataProvider>
            <App />
          </EuroDataProvider>
        </LocalizationProvider>
      </LanguageProvider>
    </ThemeProvider>
  </StrictMode>,
)
