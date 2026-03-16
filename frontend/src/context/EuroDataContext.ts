import { createContext, useContext } from 'react';
import type { DateRange, DenominationSummary, EurExchangeRate } from '../types/euronotes';

export type EuroDataContextValue = {
  denominations: DenominationSummary[];
  exchangeRates: EurExchangeRate[];
  loading: boolean;
  error: string | null;
  loadData: (range: DateRange) => Promise<void>;
};

export const EuroDataContext = createContext<EuroDataContextValue | undefined>(undefined);

export function useEuroData(): EuroDataContextValue {
  const context = useContext(EuroDataContext);

  if (!context) {
    throw new Error('useEuroData must be used within EuroDataProvider');
  }

  return context;
}