import { useEffect, useState } from 'react';
import {
  Alert,
  Box,
  CircularProgress,
  Container,
  Divider,
  Stack,
  ToggleButton,
  ToggleButtonGroup,
  Typography,
} from '@mui/material';
import DateRangeSelector from './components/DateRangeSelector';
import EuroNotesTable from './components/EuroNotesTable';
import { useEuroData } from './context/EuroDataContext';
import { useLanguage, type Language } from './i18n/LanguageContext';
import type { DateRange } from './types/euronotes';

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

export default function App() {
  const { language, setLanguage, t } = useLanguage();
  const { denominations, exchangeRates, loading, error, loadData } = useEuroData();
  const [range, setRange] = useState<DateRange>(getRangeFromQuery);

  useEffect(() => {
    loadData(range);
  }, [loadData, range]);

  useEffect(() => {
    document.title = t('app.title');
  }, [t]);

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
    <Container maxWidth="lg" sx={{ py: 4 }}>
        <Stack sx={{ mb: 2 }} spacing={2}>
          <Box>
            <Typography variant="h4" component="h1" gutterBottom fontWeight={700}>
              {t('app.title')}
            </Typography>
            <Typography variant="body1" color="text.secondary">
              {t('app.subtitle')}
            </Typography>
          </Box>

          <Stack
            direction="row"
            spacing={1}
            alignItems="center"
            justifyContent={{ xs: 'center', md: 'flex-end' }}
          >
            <Typography variant="body2" color="text.secondary" sx={{ fontWeight: 600 }}>
              {t('app.language')}
            </Typography>
            <ToggleButtonGroup
              size="small"
              exclusive
              value={language}
              sx={{
                '& .MuiToggleButton-root': {
                  minWidth: 44,
                  px: 0,
                  fontWeight: 600,
                },
              }}
              onChange={(_, nextValue: Language | null) => {
                if (nextValue) {
                  setLanguage(nextValue);
                }
              }}
            >
              <ToggleButton value="en">EN</ToggleButton>
              <ToggleButton value="fi">FI</ToggleButton>
              <ToggleButton value="se">SE</ToggleButton>
            </ToggleButtonGroup>
          </Stack>
        </Stack>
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
            <EuroNotesTable denominations={denominations} exchangeRates={exchangeRates} />
          </>
        )}
        {!loading && !error && denominations.length === 0 && (
          <Typography color="text.secondary" sx={{ mt: 2 }}>
            {t('app.noData')}
          </Typography>
        )}
    </Container>
  );
}



