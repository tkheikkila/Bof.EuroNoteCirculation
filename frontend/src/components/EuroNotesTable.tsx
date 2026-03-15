import {
  Accordion,
  AccordionDetails,
  AccordionSummary,
  Box,
  Paper,
  Stack,
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableRow,
  Typography,
} from '@mui/material';
import type { ReactNode } from 'react';
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';
import { useLanguage } from '../i18n/LanguageContext';
import type { DenominationSummary, EurExchangeRate } from '../types/euronotes';
import { formatCount, formatCurrency, formatEur } from '../utils/numberFormats';

interface Props {
  denominations: DenominationSummary[];
  exchangeRates: EurExchangeRate[];
}

interface CurrencyRow {
  currency: string;
  displayName: string;
  startValue: number;
  endValue: number;
}

function toCurrencyRows(
  startEur: number,
  endEur: number,
  language: 'en' | 'fi' | 'se',
  rates: EurExchangeRate[],
): CurrencyRow[] {
  return rates
    .map((rate) => ({
      currency: rate.currency,
      displayName: rate.localizedNames[language] || rate.localizedNames.en || rate.currency,
      startValue: startEur * rate.rate,
      endValue: endEur * rate.rate,
    }))
    .sort((a, b) => a.currency.localeCompare(b.currency));
}

function DiffIndicator({
  diff,
  formatter,
}: {
  diff: number;
  formatter: (value: number) => ReactNode;
}) {
  if (diff === 0) {
    return (
      <Typography component="span" color="text.secondary">
        -
      </Typography>
    );
  }

  if (diff > 0) {
    return (
      <Box component="span" sx={{ display: 'inline-flex', alignItems: 'center', color: 'success.main', whiteSpace: 'nowrap' }}>
        +{formatter(diff)}
      </Box>
    );
  }

  return (
    <Box component="span" sx={{ display: 'inline-flex', alignItems: 'center', color: 'error.main', whiteSpace: 'nowrap' }}>
      -{formatter(Math.abs(diff))}
    </Box>
  );
}

function formatSignedEurByPiecesDirection(
  piecesDiff: number,
  valueDiff: number,
): string {
  const value = formatEur(Math.abs(valueDiff));

  if (piecesDiff > 0) {
    return `+${value}`;
  }

  if (piecesDiff < 0) {
    return `-${value}`;
  }

  return formatEur(valueDiff);
}


export default function EuroNotesTable({ denominations, exchangeRates }: Props) {
  const { language, t } = useLanguage();

  if (denominations.length === 0) {
    return (
      <Typography color="text.secondary" sx={{ mt: 2 }}>
        {t('table.noData')}
      </Typography>
    );
  }

  return (
    <Paper variant="outlined" sx={{ p: 1 }}>
      <Stack spacing={1}>
        {denominations.map((d) => {
          const currencyRows = toCurrencyRows(
            d.valueStartEur,
            d.valueEndEur,
            language,
            exchangeRates,
          );
          const piecesDiff = d.piecesEnd - d.piecesStart;
          const valueDiff = d.valueEndEur - d.valueStartEur;

          return (
            <Accordion key={d.denomination} disableGutters>
              <AccordionSummary
                expandIcon={<ExpandMoreIcon />}
                aria-controls={`denomination-content-${d.denomination}`}
                id={`denomination-header-${d.denomination}`}
              >
                <Box sx={{ width: '100%', display: 'grid', gridTemplateColumns: 'minmax(140px, 220px) 1fr', gap: 1, alignItems: 'center' }}>
                  <Typography sx={{ fontWeight: 700 }}>€{d.denomination}</Typography>
                  <Box>
                    <Box
                      sx={{
                        display: 'grid',
                        gridTemplateColumns: 'auto minmax(180px, 1fr) minmax(180px, 1fr) minmax(180px, 1fr)',
                        columnGap: 1.5,
                        alignItems: 'center',
                        mb: 0.25,
                      }}
                    >
                      <Box />
                      <Typography variant="caption" color="text.secondary">{t('table.from')}</Typography>
                      <Typography variant="caption" color="text.secondary">{t('table.to')}</Typography>
                      <Typography variant="caption" color="text.secondary">{t('table.change')}</Typography>
                    </Box>
                    <Box
                      sx={{
                        display: 'grid',
                        gridTemplateColumns: 'auto minmax(180px, 1fr) minmax(180px, 1fr) minmax(180px, 1fr)',
                        columnGap: 1.5,
                        alignItems: 'center',
                      }}
                    >
                      <Box />
                      <Typography variant="body2" fontWeight={500} sx={{ whiteSpace: 'nowrap' }}>
                        {formatCount(d.piecesStart)}{' '}
                        <Box component="span" sx={{ fontStyle: 'italic' }}>
                          ({formatEur(d.valueStartEur)})
                        </Box>
                      </Typography>
                      <Typography variant="body2" fontWeight={500} sx={{ whiteSpace: 'nowrap' }}>
                        {formatCount(d.piecesEnd)}{' '}
                        <Box component="span" sx={{ fontStyle: 'italic' }}>
                          ({formatEur(d.valueEndEur)})
                        </Box>
                      </Typography>
                      <Typography variant="body2" component="span" sx={{ whiteSpace: 'nowrap' }}>
                        <DiffIndicator
                          diff={piecesDiff}
                          formatter={(pieces) => (
                            <>
                              {formatCount(pieces)}
                              <Box component="span" sx={{ ml: 0.5 }}>
                                <Box component="span" sx={{ color: 'text.primary', fontStyle: 'italic' }}>(</Box>
                                <Box component="span" sx={{ fontStyle: 'italic' }}>
                                  {formatSignedEurByPiecesDirection(piecesDiff, valueDiff)}
                                </Box>
                                <Box component="span" sx={{ color: 'text.primary', fontStyle: 'italic' }}>)</Box>
                              </Box>
                            </>
                          )}
                        />
                      </Typography>
                    </Box>
                  </Box>
                </Box>
              </AccordionSummary>
              <AccordionDetails>
                {currencyRows.length === 0 ? (
                  <Typography variant="body2" color="text.secondary">
                    {t('table.noExchangeRates')}
                  </Typography>
                ) : (
                  <Table size="small">
                    <TableHead>
                      <TableRow>
                        <TableCell>{t('table.currency')}</TableCell>
                        <TableCell>{t('table.from')}</TableCell>
                        <TableCell>{t('table.to')}</TableCell>
                        <TableCell>{t('table.change')}</TableCell>
                      </TableRow>
                    </TableHead>
                    <TableBody>
                      {currencyRows.map((row) => (
                        <TableRow key={row.currency}>
                          <TableCell>
                            <Typography variant="body2" color="text.secondary">
                              {row.currency} ({row.displayName})
                            </Typography>
                          </TableCell>
                          <TableCell sx={{ whiteSpace: 'nowrap' }}>
                            <Typography variant="body2" fontWeight={500} sx={{ whiteSpace: 'nowrap' }}>
                              {formatCurrency(row.startValue, row.currency)}
                            </Typography>
                          </TableCell>
                          <TableCell sx={{ whiteSpace: 'nowrap' }}>
                            <Typography variant="body2" fontWeight={500} sx={{ whiteSpace: 'nowrap' }}>
                              {formatCurrency(row.endValue, row.currency)}
                            </Typography>
                          </TableCell>
                          <TableCell sx={{ whiteSpace: 'nowrap' }}>
                            <DiffIndicator
                              diff={row.endValue - row.startValue}
                              formatter={(value) => formatCurrency(value, row.currency)}
                            />
                          </TableCell>
                        </TableRow>
                      ))}
                    </TableBody>
                  </Table>
                )}
              </AccordionDetails>
            </Accordion>
          );
        })}
      </Stack>
    </Paper>
  );
}
