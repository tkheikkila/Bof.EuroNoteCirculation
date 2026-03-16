import { useCallback, useState, type ReactNode } from 'react';
import { fetchCirculation, fetchExchangeRates } from '../api/circulationApi';
import { useLanguage } from '../i18n/LanguageContext';
import { EuroDataContext } from './EuroDataContext';
import type {
  CirculationResponse,
  DateRange,
  DenominationSummary,
  EurExchangeRate,
} from '../types/euronotes';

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

export function EuroDataProvider({ children }: { children: ReactNode }) {
  const { t } = useLanguage();
  const [denominations, setDenominations] = useState<DenominationSummary[]>([]);
  const [exchangeRates, setExchangeRates] = useState<EurExchangeRate[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const loadData = useCallback(async (range: DateRange) => {
    setLoading(true);
    setError(null);

    try {
      const [circulation, exchangeRatesResponse] = await Promise.all([
        fetchCirculation(range.startDate, range.endDate),
        fetchExchangeRates(),
      ]);

      setDenominations(summarizeDenominations(circulation));
      setExchangeRates(exchangeRatesResponse.eurExchangeRates);
    } catch (e) {
      setError(e instanceof Error ? e.message : t('app.errorUnknown'));
      setDenominations([]);
      setExchangeRates([]);
    } finally {
      setLoading(false);
    }
  }, [t]);

  return (
    <EuroDataContext.Provider
      value={{
        denominations,
        exchangeRates,
        loading,
        error,
        loadData,
      }}
    >
      {children}
    </EuroDataContext.Provider>
  );
}

