import { useCallback, useEffect, useState } from 'react';
import {
  Alert,
  Box,
  CircularProgress,
  Container,
  CssBaseline,
  Divider,
  ThemeProvider,
  Typography,
  createTheme,
} from '@mui/material';
import { fetchCirculation } from './api/circulationApi';
import DateRangeSelector from './components/DateRangeSelector';
import EuroNotesTable from './components/EuroNotesTable';
import type { CirculationResponse, DateRange } from './types/euronotes';

const theme = createTheme({
  palette: {
    primary: { main: '#003399' }, // EU blue
    secondary: { main: '#FFCC00' }, // EU yellow
  },
  typography: {
    fontFamily: '"Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif',
  },
});

function defaultRange(): DateRange {
  const end = new Date();
  const start = new Date();
  start.setDate(start.getDate() - 30);
  return { startDate: start, endDate: end };
}

export default function App() {
  const [range, setRange] = useState<DateRange>(defaultRange);
  const [data, setData] = useState<CirculationResponse | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async (r: DateRange) => {
    setLoading(true);
    setError(null);
    try {
      const result = await fetchCirculation(r.startDate, r.endDate);
      setData(result);
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Unknown error');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    load(range);
  }, [load, range]);

  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <Container maxWidth="lg" sx={{ py: 4 }}>
        <Typography variant="h4" component="h1" gutterBottom fontWeight={700}>
          Euro Banknote Circulation
        </Typography>
        <Typography variant="body1" color="text.secondary" sx={{ mb: 3 }}>
          Banknotes released into circulation by Suomen Pankki – Bank of Finland.
        </Typography>
        <Divider sx={{ mb: 3 }} />

        <DateRangeSelector value={range} onChange={setRange} />

        {loading && (
          <Box sx={{ display: 'flex', justifyContent: 'center', mt: 4 }}>
            <CircularProgress />
          </Box>
        )}

        {error && (
          <Alert severity="error" sx={{ mt: 2 }}>
            {error}
          </Alert>
        )}

        {!loading && !error && data && data.denominations.length > 0 && (
          <>
            <Typography variant="subtitle1" color="text.secondary" sx={{ mb: 1 }}>
              {data.startDate} – {data.endDate}
            </Typography>
            <EuroNotesTable denominations={data.denominations} />
          </>
        )}
        {!loading && !error && data && data.denominations.length === 0 && (
          <Typography color="text.secondary" sx={{ mt: 2 }}>
            No data available for the selected period.
          </Typography>
        )}
      </Container>
    </ThemeProvider>
  );
}

