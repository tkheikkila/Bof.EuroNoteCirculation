export interface DateRange {
  startDate: Date;
  endDate: Date;
}

export interface ValueObservation {
  date: string;
  valueEur: number;
}

export interface PiecesObservation {
  date: string;
  pieces: number;
}

export interface BankNoteInfo {
  denomination: number;
  observations: {
    values: ValueObservation[];
    pieces: PiecesObservation[];
  };
}

export interface CirculationResponse {
  denominations: BankNoteInfo[];
}

export interface EurExchangeRate {
  currency: string;
  rate: number;
  localizedNames: Record<string, string>;
}

export interface ExchangeRatesResponse {
  eurExchangeRates: EurExchangeRate[];
}

export interface DenominationSummary {
  denomination: number;
  valueStartEur: number;
  valueEndEur: number;
  valueObservationCount: number;
  piecesStart: number;
  piecesEnd: number;
  piecesObservationCount: number;
}

export interface CurrencyTotal {
  currency: string;
  displayName: string;
  value: number;
}
