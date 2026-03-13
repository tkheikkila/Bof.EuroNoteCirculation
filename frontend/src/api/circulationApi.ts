import type { CirculationResponse } from '../types/euronotes';

const API_BASE = '/api';

export async function fetchCirculation(
  startDate: Date,
  endDate: Date,
): Promise<CirculationResponse> {
  const start = startDate.toISOString().slice(0, 10);
  const end = endDate.toISOString().slice(0, 10);

  const response = await fetch(
    `${API_BASE}/circulation?startDate=${start}&endDate=${end}`,
  );

  if (!response.ok) {
    throw new Error(`Failed to fetch circulation data: ${response.statusText}`);
  }

  return response.json() as Promise<CirculationResponse>;
}
