/**
 * A single denomination entry for one issuing bank within a date range.
 */
export interface BankNoteDenomination {
  /** Face value of the banknote in euros (e.g. 5, 10, 20, 50, 100, 200, 500) */
  denomination: number;
  /** Total number of banknotes of this denomination released into circulation */
  totalCount: number;
  /** Total value released in EUR (denomination × totalCount) */
  totalValueEur: number;
  /** Total value converted to other currencies */
  otherCurrencies: CurrencyValue[];
}

export interface CurrencyValue {
  /** ISO 4217 currency code, e.g. "USD", "GBP", "SEK" */
  currencyCode: string;
  /** Converted total value */
  value: number;
}

/**
 * All denominations released by a single issuing national bank.
 */
export interface IssuingBankCirculation {
  /** ISO 3166-1 alpha-2 country code, e.g. "FI", "DE" */
  countryCode: string;
  /** Full name of the issuing bank, e.g. "Suomen Pankki – Finlands Bank" */
  bankName: string;
  denominations: BankNoteDenomination[];
}

/**
 * The full response for a circulation query over a date range.
 */
export interface CirculationResponse {
  startDate: string; // ISO-8601 date
  endDate: string;   // ISO-8601 date
  denominations: BankNoteDenomination[];
}

export interface DateRange {
  startDate: Date;
  endDate: Date;
}
