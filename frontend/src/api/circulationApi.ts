import type {
  CirculationResponse,
  ExchangeRatesResponse,
} from '../types/euronotes';

const API_BASE = '/api';

function toIsoDateString(value: Date): string {
  const year = value.getFullYear();
  const month = `${value.getMonth() + 1}`.padStart(2, '0');
  const day = `${value.getDate()}`.padStart(2, '0');
  return `${year}-${month}-${day}`;
}

export async function fetchCirculation(
  startDate: Date,
  endDate: Date,
): Promise<CirculationResponse> {
  const start = toIsoDateString(startDate);
  const end = toIsoDateString(endDate);

  const response = await fetch(
    `${API_BASE}/circulation?startDate=${start}&endDate=${end}`,
  );

  if (!response.ok) {
    throw new Error(`Failed to fetch circulation data: ${response.statusText}`);
  }

  return response.json() as Promise<CirculationResponse>;
}

export async function fetchExchangeRates(): Promise<ExchangeRatesResponse> {
  const response = await fetch(`${API_BASE}/fx`);

  if (!response.ok) {
    throw new Error(`Failed to fetch exchange rates: ${response.statusText}`);
  }

  return response.json() as Promise<ExchangeRatesResponse>;
}
