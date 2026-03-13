import { Box, Button, Stack, Typography } from '@mui/material';
import { DatePicker } from '@mui/x-date-pickers/DatePicker';
import type { DateRange } from '../types/euronotes';

interface Props {
  value: DateRange;
  onChange: (range: DateRange) => void;
}

export default function DateRangeSelector({ value, onChange }: Props) {
  return (
    <Box sx={{ mb: 3 }}>
      <Stack direction="row" spacing={2} alignItems="center" flexWrap="wrap">
        <Typography variant="subtitle1" sx={{ fontWeight: 600 }}>
          Date range:
        </Typography>
        <DatePicker
          label="Start date"
          value={value.startDate}
          maxDate={value.endDate}
          onChange={(d) => d && onChange({ ...value, startDate: d })}
          slotProps={{ textField: { size: 'small' } }}
        />
        <DatePicker
          label="End date"
          value={value.endDate}
          minDate={value.startDate}
          onChange={(d) => d && onChange({ ...value, endDate: d })}
          slotProps={{ textField: { size: 'small' } }}
        />
        <Button
          variant="outlined"
          size="small"
          onClick={() => {
            const end = new Date();
            const start = new Date();
            start.setDate(start.getDate() - 30);
            onChange({ startDate: start, endDate: end });
          }}
        >
          Last 30 days
        </Button>
      </Stack>
    </Box>
  );
}
