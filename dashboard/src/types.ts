export type AlertSeverity = 'Warning' | 'Critical';

export type OperationalSummary = {
  activeDevices: number;
  openAlerts: number;
  criticalAlerts: number;
  readingsLastHour: number;
  generatedAt: string;
};

export type AlertDto = {
  id: string;
  deviceId: string;
  deviceName: string;
  site: string;
  sensorType: string;
  severity: AlertSeverity;
  observedValue: number;
  threshold: number;
  summary: string;
  createdAt: string;
};

export type DeviceDto = {
  id: string;
  name: string;
  site: string;
  isActive: boolean;
  lastReadingAt: string | null;
};
