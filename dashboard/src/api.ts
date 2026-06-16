import type { AlertDto, DeviceDto, OperationalSummary } from './types';

async function getJson<T>(url: string): Promise<T> {
  const response = await fetch(url, {
    headers: {
      Accept: 'application/json',
    },
  });

  if (!response.ok) {
    throw new Error(`${url} returned ${response.status}`);
  }

  return response.json() as Promise<T>;
}

export function fetchOperationsSummary() {
  return getJson<OperationalSummary>('/api/operations/summary');
}

export function fetchOpenAlerts() {
  return getJson<AlertDto[]>('/api/alerts/open?limit=25');
}

export function fetchDevices() {
  return getJson<DeviceDto[]>('/api/devices');
}
