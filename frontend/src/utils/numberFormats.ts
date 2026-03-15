const LOCALE = 'fi-FI';

const EUR_FORMATTER = new Intl.NumberFormat(LOCALE, {
  style: 'currency',
  currency: 'EUR',
  maximumFractionDigits: 0,
});

const COUNT_FORMATTER = new Intl.NumberFormat(LOCALE);

export function formatEur(value: number): string {
  return EUR_FORMATTER.format(value);
}

export function formatCount(value: number): string {
  return COUNT_FORMATTER.format(value);
}

export function formatCurrency(value: number, currency: string): string {
  try {
    return new Intl.NumberFormat(LOCALE, {
      style: 'currency',
      currency,
      maximumFractionDigits: 0,
    }).format(value);
  } catch {
    return `${currency} ${formatCount(value)}`;
  }
}
