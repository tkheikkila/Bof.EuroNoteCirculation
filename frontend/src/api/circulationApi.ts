import type {
  CirculationResponse,
  ExchangeRatesResponse,
} from '../types/euronotes';

const API_BASE = '/api';
const inFlightRequests = new Map<string, Promise<unknown>>();
const responseCache = new Map<string, unknown>();

function toIsoDateString(value: Date): string {
  const year = value.getFullYear();
  const month = `${value.getMonth() + 1}`.padStart(2, '0');
  const day = `${value.getDate()}`.padStart(2, '0');
  return `${year}-${month}-${day}`;
}

function fetchJsonOnce<T>(url: string, errorMessage: string): Promise<T> {
  const cachedResponse = responseCache.get(url);
  if (cachedResponse !== undefined) {
    return Promise.resolve(cachedResponse as T);
  }

  const existingRequest = inFlightRequests.get(url) as Promise<T> | undefined;
  if (existingRequest) {
    return existingRequest;
  }

  const request = (async () => {
    const response = await fetch(url, {
      mode: 'cors'
    });

    if (!response.ok) {
      throw new Error(`${errorMessage}: ${response.statusText}`);
    }

    const json = (await response.json()) as T;
    responseCache.set(url, json);
    return json;
  })().finally(() => {
    inFlightRequests.delete(url);
  });

  inFlightRequests.set(url, request);
  return request;
}

export async function fetchCirculation(
  startDate: Date,
  endDate: Date,
): Promise<CirculationResponse> {
  const start = toIsoDateString(startDate);
  const end = toIsoDateString(endDate);

  return fetchJsonOnce<CirculationResponse>(
    `${API_BASE}/circulation?startDate=${start}&endDate=${end}`,
    'Failed to fetch circulation data',
  );
}

export async function fetchExchangeRates(): Promise<ExchangeRatesResponse> {
  return fetchJsonOnce<ExchangeRatesResponse>(
    `${API_BASE}/fx`,
    'Failed to fetch exchange rates',
  );
}
