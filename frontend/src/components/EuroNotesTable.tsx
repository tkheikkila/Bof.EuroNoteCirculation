import {
  Accordion,
  AccordionDetails,
  AccordionSummary,
  Box,
  Paper,
  Stack,
  Typography,
} from '@mui/material';
import ArrowDropDownIcon from '@mui/icons-material/ArrowDropDown';
import ArrowDropUpIcon from '@mui/icons-material/ArrowDropUp';
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';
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
  rates: EurExchangeRate[],
): CurrencyRow[] {
  return rates
    .map((rate) => ({
      currency: rate.currency,
      displayName: rate.localizedNames.en || rate.currency,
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
  formatter: (value: number) => string;
}) {
  if (diff === 0) {
    return (
      <Typography component="span" color="text.secondary" sx={{ fontWeight: 700 }}>
        -
      </Typography>
    );
  }

  if (diff > 0) {
    return (
      <Box component="span" sx={{ display: 'inline-flex', alignItems: 'center', color: 'success.main', fontWeight: 700 }}>
        +{formatter(diff)}
        <ArrowDropUpIcon fontSize="small" />
      </Box>
    );
  }

  return (
    <Box component="span" sx={{ display: 'inline-flex', alignItems: 'center', color: 'error.main', fontWeight: 700 }}>
      -{formatter(Math.abs(diff))}
      <ArrowDropDownIcon fontSize="small" />
    </Box>
  );
}

function ColumnHeaders() {
  return (
    <Box
      sx={{
        display: 'grid',
        gridTemplateColumns: 'minmax(180px, 1fr) minmax(180px, 1fr) minmax(180px, 1fr)',
        columnGap: 1.5,
        mb: 0.25,
      }}
    >
      <Typography variant="caption" color="text.secondary" sx={{ lineHeight: 1.1 }}>
        From
      </Typography>
      <Typography variant="caption" color="text.secondary" sx={{ lineHeight: 1.1 }}>
        To
      </Typography>
      <Typography variant="caption" color="text.secondary" sx={{ lineHeight: 1.1 }}>
        Change
      </Typography>
    </Box>
  );
}

export default function EuroNotesTable({ denominations, exchangeRates }: Props) {
  if (denominations.length === 0) {
    return (
      <Typography color="text.secondary" sx={{ mt: 2 }}>
        No data available for the selected period.
      </Typography>
    );
  }

  const totalValueStartEur = denominations.reduce((sum, d) => sum + d.valueStartEur, 0);
  const totalValueEndEur = denominations.reduce((sum, d) => sum + d.valueEndEur, 0);
  const totalPiecesStart = denominations.reduce((sum, d) => sum + d.piecesStart, 0);
  const totalPiecesEnd = denominations.reduce((sum, d) => sum + d.piecesEnd, 0);
  const totalCurrencyRows = toCurrencyRows(
    totalValueStartEur,
    totalValueEndEur,
    exchangeRates,
  );

  return (
    <Paper variant="outlined" sx={{ p: 1 }}>
      <Stack spacing={1}>
        {denominations.map((d) => {
          const currencyRows = toCurrencyRows(
            d.valueStartEur,
            d.valueEndEur,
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
                    <ColumnHeaders />
                    <Box
                      sx={{
                        display: 'grid',
                        gridTemplateColumns: 'minmax(180px, 1fr) minmax(180px, 1fr) minmax(180px, 1fr)',
                        columnGap: 1.5,
                        alignItems: 'center',
                      }}
                    >
                      <Typography variant="body2" fontWeight={500}>
                        {formatCount(d.piecesStart)} ({formatEur(d.valueStartEur)})
                      </Typography>
                      <Typography variant="body2" fontWeight={500}>
                        {formatCount(d.piecesEnd)} ({formatEur(d.valueEndEur)})
                      </Typography>
                      <Typography variant="body2" component="span">
                        <DiffIndicator diff={piecesDiff} formatter={formatCount} />
                        {' ('}
                        <DiffIndicator diff={valueDiff} formatter={formatEur} />
                        {')'}
                      </Typography>
                    </Box>
                  </Box>
                </Box>
              </AccordionSummary>
              <AccordionDetails>
                <Typography variant="subtitle2" sx={{ fontWeight: 700, mb: 1 }}>
                  Value in foreign currencies
                </Typography>
                {currencyRows.length === 0 ? (
                  <Typography variant="body2" color="text.secondary">
                    No exchange rates available
                  </Typography>
                ) : (
                  <Stack spacing={1}>
                    {currencyRows.map((row) => (
                      <Box
                        key={row.currency}
                        sx={{
                          display: 'grid',
                          gridTemplateColumns: 'minmax(170px, 220px) 1fr',
                          alignItems: 'start',
                          gap: 2,
                        }}
                      >
                        <Typography variant="body2" color="text.secondary">
                          {row.currency} ({row.displayName})
                        </Typography>
                        <Box>
                          <ColumnHeaders />
                          <Box
                            sx={{
                              display: 'grid',
                              gridTemplateColumns: 'minmax(180px, 1fr) minmax(180px, 1fr) minmax(180px, 1fr)',
                              columnGap: 1.5,
                              alignItems: 'center',
                            }}
                          >
                            <Typography variant="body2" fontWeight={500}>
                              {formatCurrency(row.startValue, row.currency)}
                            </Typography>
                            <Typography variant="body2" fontWeight={500}>
                              {formatCurrency(row.endValue, row.currency)}
                            </Typography>
                            <Typography variant="body2" component="span">
                              <DiffIndicator
                                diff={row.endValue - row.startValue}
                                formatter={(value) => formatCurrency(value, row.currency)}
                              />
                            </Typography>
                          </Box>
                        </Box>
                      </Box>
                    ))}
                  </Stack>
                )}
              </AccordionDetails>
            </Accordion>
          );
        })}

        <Accordion disableGutters>
          <AccordionSummary
            expandIcon={<ExpandMoreIcon />}
            aria-controls="total-content"
            id="total-header"
            sx={{ bgcolor: 'action.hover' }}
          >
            {(() => {
              const totalPiecesDiff = totalPiecesEnd - totalPiecesStart;
              const totalValueDiff = totalValueEndEur - totalValueStartEur;

              return (
            <Box sx={{ width: '100%', display: 'grid', gridTemplateColumns: 'minmax(140px, 220px) 1fr', gap: 1, alignItems: 'center' }}>
              <Typography sx={{ fontWeight: 800 }}>TOTAL</Typography>
              <Box>
                <ColumnHeaders />
                <Box
                  sx={{
                    display: 'grid',
                    gridTemplateColumns: 'minmax(180px, 1fr) minmax(180px, 1fr) minmax(180px, 1fr)',
                    columnGap: 1.5,
                    alignItems: 'center',
                  }}
                >
                  <Typography variant="body2" fontWeight={600}>
                    {formatCount(totalPiecesStart)} ({formatEur(totalValueStartEur)})
                  </Typography>
                  <Typography variant="body2" fontWeight={600}>
                    {formatCount(totalPiecesEnd)} ({formatEur(totalValueEndEur)})
                  </Typography>
                  <Typography variant="body2" component="span" sx={{ fontWeight: 600 }}>
                    <DiffIndicator diff={totalPiecesDiff} formatter={formatCount} />
                    {' ('}
                    <DiffIndicator diff={totalValueDiff} formatter={formatEur} />
                    {')'}
                  </Typography>
                </Box>
              </Box>
            </Box>
              );
            })()}
          </AccordionSummary>
          <AccordionDetails>
            <Typography variant="subtitle2" sx={{ fontWeight: 700, mb: 1 }}>
              Value in foreign currencies
            </Typography>
            {totalCurrencyRows.length === 0 ? (
              <Typography variant="body2" color="text.secondary">
                No exchange rates available
              </Typography>
            ) : (
              <Stack spacing={1}>
                {totalCurrencyRows.map((row) => (
                  <Box
                    key={row.currency}
                    sx={{
                      display: 'grid',
                      gridTemplateColumns: 'minmax(170px, 220px) 1fr',
                      alignItems: 'start',
                      gap: 2,
                    }}
                  >
                    <Typography variant="body2" color="text.secondary">
                      {row.currency} ({row.displayName})
                    </Typography>
                    <Box>
                      <ColumnHeaders />
                      <Box
                        sx={{
                          display: 'grid',
                          gridTemplateColumns: 'minmax(180px, 1fr) minmax(180px, 1fr) minmax(180px, 1fr)',
                          columnGap: 1.5,
                          alignItems: 'center',
                        }}
                      >
                        <Typography variant="body2" fontWeight={500}>
                          {formatCurrency(row.startValue, row.currency)}
                        </Typography>
                        <Typography variant="body2" fontWeight={500}>
                          {formatCurrency(row.endValue, row.currency)}
                        </Typography>
                        <Typography variant="body2" component="span" sx={{ fontWeight: 700 }}>
                          <DiffIndicator
                            diff={row.endValue - row.startValue}
                            formatter={(value) => formatCurrency(value, row.currency)}
                          />
                        </Typography>
                      </Box>
                    </Box>
                  </Box>
                ))}
              </Stack>
            )}
          </AccordionDetails>
        </Accordion>
      </Stack>
    </Paper>
  );
}
