import {
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Tooltip,
  Typography,
} from '@mui/material';
import type { BankNoteDenomination } from '../types/euronotes';

interface Props {
  denominations: BankNoteDenomination[];
}

const EUR_FMT = new Intl.NumberFormat('en-US', {
  style: 'currency',
  currency: 'EUR',
  maximumFractionDigits: 0,
});

const COUNT_FMT = new Intl.NumberFormat('en-US');

function formatCurrency(value: number, currency: string): string {
  try {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency,
      maximumFractionDigits: 0,
    }).format(value);
  } catch {
    return `${currency} ${COUNT_FMT.format(value)}`;
  }
}

export default function EuroNotesTable({ denominations }: Props) {
  if (denominations.length === 0) {
    return (
      <Typography color="text.secondary" sx={{ mt: 2 }}>
        No data available for the selected period.
      </Typography>
    );
  }

  return (
    <TableContainer component={Paper} variant="outlined">
      <Table size="small">
        <TableHead>
          <TableRow sx={{ '& th': { fontWeight: 700 } }}>
            <TableCell>Denomination (€)</TableCell>
            <TableCell align="right">Notes released</TableCell>
            <TableCell align="right">Total value (EUR)</TableCell>
            <TableCell align="right">Other currencies</TableCell>
          </TableRow>
        </TableHead>
        <TableBody>
          {denominations.map((d) => (
          <TableRow
            key={d.denomination}
            hover
            sx={{ '&:last-child td': { border: 0 } }}
          >
            <TableCell>
              <Typography fontWeight={600}>€{d.denomination}</Typography>
            </TableCell>
            <TableCell align="right">
              {COUNT_FMT.format(d.totalCount)}
            </TableCell>
            <TableCell align="right">
              {EUR_FMT.format(d.totalValueEur)}
            </TableCell>
            <TableCell align="right">
              {d.otherCurrencies.length === 0 ? (
                <Typography color="text.secondary" variant="body2">
                  —
                </Typography>
              ) : (
                <Tooltip
                  title={d.otherCurrencies
                    .map((c) => formatCurrency(c.value, c.currencyCode))
                    .join(' · ')}
                  placement="left"
                >
                  <Typography
                    variant="body2"
                    sx={{ cursor: 'help', textDecoration: 'underline dotted' }}
                  >
                    {d.otherCurrencies
                      .map((c) => formatCurrency(c.value, c.currencyCode))
                      .join(', ')}
                  </Typography>
                </Tooltip>
              )}
            </TableCell>
          </TableRow>
        ))}
        </TableBody>
      </Table>
    </TableContainer>
  );
}
