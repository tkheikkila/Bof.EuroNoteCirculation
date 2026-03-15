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
import { fetchCirculation, fetchExchangeRates } from './api/circulationApi';
import DateRangeSelector from './components/DateRangeSelector';
import EuroNotesTable from './components/EuroNotesTable';
import type {
  CirculationResponse,
  DateRange,
  DenominationSummary,
  EurExchangeRate,
} from './types/euronotes';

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

function parseIsoDate(value: string | null): Date | null {
  if (!value) {
    return null;
  }

  const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(value);
  if (!match) {
    return null;
  }

  const year = Number(match[1]);
  const month = Number(match[2]);
  const day = Number(match[3]);
  const parsed = new Date(year, month - 1, day);

  if (
    parsed.getFullYear() !== year ||
    parsed.getMonth() !== month - 1 ||
    parsed.getDate() !== day
  ) {
    return null;
  }

  return parsed;
}

function getRangeFromQuery(): DateRange {
  const fallback = defaultRange();
  const params = new URLSearchParams(window.location.search);
  const startDate = parseIsoDate(params.get('startDate'));
  const endDate = parseIsoDate(params.get('endDate'));

  if (!startDate || !endDate || startDate > endDate) {
    return fallback;
  }

  return { startDate, endDate };
}

function formatDate(value: Date): string {
  const year = value.getFullYear();
  const month = `${value.getMonth() + 1}`.padStart(2, '0');
  const day = `${value.getDate()}`.padStart(2, '0');
  return `${year}-${month}-${day}`;
}

function getBoundaryNumbers<T extends { date: string }>(
  rows: T[],
  selector: (row: T) => number,
): { start: number; end: number; count: number } {
  if (rows.length === 0) {
    return {
      start: 0,
      end: 0,
      count: 0,
    };
  }

  const ordered = [...rows].sort((a, b) => a.date.localeCompare(b.date));
  const first = ordered[0];
  const last = ordered[ordered.length - 1];

  return {
    start: selector(first),
    end: selector(last),
    count: ordered.length,
  };
}

function summarizeDenominations(response: CirculationResponse): DenominationSummary[] {
  return response.denominations
    .map((d) => {
      const valueRange = getBoundaryNumbers(
        d.observations.values,
        (item) => item.valueEur,
      );
      const piecesRange = getBoundaryNumbers(
        d.observations.pieces,
        (item) => item.pieces,
      );

      return {
        denomination: d.denomination,
        valueStartEur: valueRange.start,
        valueEndEur: valueRange.end,
        valueObservationCount: valueRange.count,
        piecesStart: piecesRange.start,
        piecesEnd: piecesRange.end,
        piecesObservationCount: piecesRange.count,
      };
    })
    .sort((a, b) => a.denomination - b.denomination);
}

export default function App() {
  const [range, setRange] = useState<DateRange>(getRangeFromQuery);
  const [denominations, setDenominations] = useState<DenominationSummary[]>([]);
  const [exchangeRates, setExchangeRates] = useState<EurExchangeRate[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async (r: DateRange) => {
    setLoading(true);
    setError(null);
    try {
      const [circulation, exchangeRates] = await Promise.all([
        fetchCirculation(r.startDate, r.endDate),
        fetchExchangeRates(),
      ]);

      const denominationSummary = summarizeDenominations(circulation);

      setDenominations(denominationSummary);
      setExchangeRates(exchangeRates.eurExchangeRates);
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Unknown error');
      setDenominations([]);
      setExchangeRates([]);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    load(range);
  }, [load, range]);

  useEffect(() => {
    const params = new URLSearchParams(window.location.search);
    params.set('startDate', formatDate(range.startDate));
    params.set('endDate', formatDate(range.endDate));

    const queryString = params.toString();
    const nextUrl = queryString.length > 0
      ? `${window.location.pathname}?${queryString}${window.location.hash}`
      : `${window.location.pathname}${window.location.hash}`;

    window.history.replaceState(null, '', nextUrl);
  }, [range]);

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

        {!loading && !error && denominations.length > 0 && (
          <>
            <Typography variant="subtitle1" color="text.secondary" sx={{ mb: 1 }}>
              {formatDate(range.startDate)} - {formatDate(range.endDate)}
            </Typography>

            <EuroNotesTable denominations={denominations} exchangeRates={exchangeRates} />
          </>
        )}
        {!loading && !error && denominations.length === 0 && (
          <Typography color="text.secondary" sx={{ mt: 2 }}>
            No data available for the selected period.
          </Typography>
        )}
      </Container>
    </ThemeProvider>
  );
}

