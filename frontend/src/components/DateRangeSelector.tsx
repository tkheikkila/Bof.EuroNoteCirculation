import { useState } from 'react';
import {
  Divider,
  Paper,
  Stack,
  ToggleButton,
  ToggleButtonGroup,
  Typography,
} from '@mui/material';
import { DatePicker } from '@mui/x-date-pickers/DatePicker';
import { useLanguage } from '../i18n/LanguageContext';
import type { DateRange } from '../types/euronotes';

interface Props {
  value: DateRange;
  onChange: (range: DateRange) => void;
}

function daysAgo(days: number): DateRange {
  const end = new Date();
  const start = new Date();
  start.setDate(start.getDate() - days);
  return { startDate: start, endDate: end };
}

function ytd(): DateRange {
  const end = new Date();
  const start = new Date(end.getFullYear(), 0, 1);
  return { startDate: start, endDate: end };
}

function yearsAgo(years: number): DateRange {
  const end = new Date();
  const start = new Date();
  start.setFullYear(start.getFullYear() - years);
  return { startDate: start, endDate: end };
}

const PRESETS: { label: string; range: () => DateRange }[] = [
  { label: '30d', range: () => daysAgo(30) },
  { label: '90d', range: () => daysAgo(90) },
  { label: '180d', range: () => daysAgo(180) },
  { label: 'YTD', range: ytd },
  { label: '1y', range: () => yearsAgo(1) },
  { label: '2y', range: () => yearsAgo(2) },
  { label: '5y', range: () => yearsAgo(5) },
  { label: '10y', range: () => yearsAgo(10) },
];

export default function DateRangeSelector({ value, onChange }: Props) {
  const { t } = useLanguage();
  const [activePreset, setActivePreset] = useState<string | null>('30d');

  function handlePreset(label: string, range: () => DateRange) {
    setActivePreset(label);
    onChange(range());
  }

  function handleStartDate(d: Date) {
    setActivePreset(null);
    onChange({ ...value, startDate: d });
  }

  function handleEndDate(d: Date) {
    setActivePreset(null);
    onChange({ ...value, endDate: d });
  }

  return (
    <Paper
      variant="outlined"
      sx={{
        mb: 3,
        px: 2,
        py: 1.5,
        display: 'flex',
        alignItems: 'center',
        gap: 2,
        flexWrap: 'wrap',
      }}
    >
      <Typography variant="body2" color="text.secondary" sx={{ fontWeight: 600, minWidth: 'max-content' }}>
        {t('dateRange.label')}
      </Typography>

      <Divider orientation="vertical" flexItem />

      <Stack direction="row" spacing={1} alignItems="center">
        <DatePicker
          label={t('dateRange.start')}
          value={value.startDate}
          maxDate={value.endDate}
          onChange={(d) => d && handleStartDate(d)}
          slotProps={{ textField: { size: 'small', sx: { width: 160 } } }}
        />
        <Typography color="text.secondary">–</Typography>
        <DatePicker
          label={t('dateRange.end')}
          value={value.endDate}
          minDate={value.startDate}
          onChange={(d) => d && handleEndDate(d)}
          slotProps={{ textField: { size: 'small', sx: { width: 160 } } }}
        />
      </Stack>

      <Divider orientation="vertical" flexItem />

      <ToggleButtonGroup
        size="small"
        exclusive
        value={activePreset}
        aria-label={t('dateRange.presetAria')}
      >
        {PRESETS.map(({ label, range }) => (
          <ToggleButton
            key={label}
            value={label}
            onClick={() => handlePreset(label, range)}
            sx={{ px: 1.5, textTransform: 'none', fontWeight: 600 }}
          >
            {label}
          </ToggleButton>
        ))}
      </ToggleButtonGroup>
    </Paper>
  );
}
