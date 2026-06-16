import { useEffect, useMemo, useState } from 'react';
import { fetchOpenAlerts, fetchOperationsSummary, fetchDevices } from './api';
import type { AlertDto, DeviceDto, OperationalSummary } from './types';

type LoadState = 'idle' | 'loading' | 'ready' | 'error';

function App() {
  const [summary, setSummary] = useState<OperationalSummary | null>(null);
  const [alerts, setAlerts] = useState<AlertDto[]>([]);
  const [devices, setDevices] = useState<DeviceDto[]>([]);
  const [state, setState] = useState<LoadState>('idle');
  const [error, setError] = useState<string | null>(null);

  async function refresh() {
    setState('loading');
    setError(null);

    try {
      const [nextSummary, nextAlerts, nextDevices] = await Promise.all([
        fetchOperationsSummary(),
        fetchOpenAlerts(),
        fetchDevices(),
      ]);

      setSummary(nextSummary);
      setAlerts(nextAlerts);
      setDevices(nextDevices);
      setState('ready');
    } catch (err) {
      setState('error');
      setError(err instanceof Error ? err.message : 'Dashboard request failed.');
    }
  }

  useEffect(() => {
    void refresh();
  }, []);

  const latestCritical = useMemo(
    () => alerts.filter((alert) => alert.severity === 'Critical').slice(0, 3),
    [alerts],
  );

  return (
    <main className="shell">
      <header className="topbar">
        <div>
          <p className="eyebrow">SignalOps</p>
          <h1>Telemetry operations dashboard</h1>
        </div>
        <button type="button" onClick={refresh} disabled={state === 'loading'}>
          {state === 'loading' ? 'Refreshing' : 'Refresh'}
        </button>
      </header>

      {state === 'error' && (
        <section className="notice" role="alert">
          <strong>API unavailable.</strong>
          <span>{error}</span>
        </section>
      )}

      <section className="metrics" aria-label="Operational metrics">
        <Metric label="Active devices" value={summary?.activeDevices ?? '-'} tone="green" />
        <Metric label="Open alerts" value={summary?.openAlerts ?? '-'} tone="amber" />
        <Metric label="Critical alerts" value={summary?.criticalAlerts ?? '-'} tone="red" />
        <Metric label="Readings last hour" value={summary?.readingsLastHour ?? '-'} tone="blue" />
      </section>

      <section className="grid">
        <section className="panel">
          <div className="panel-heading">
            <h2>Open alerts</h2>
            <span>{alerts.length} active</span>
          </div>
          <div className="list">
            {alerts.length === 0 ? (
              <EmptyState label="No open alerts returned by the API." />
            ) : (
              alerts.map((alert) => <AlertRow key={alert.id} alert={alert} />)
            )}
          </div>
        </section>

        <aside className="panel">
          <div className="panel-heading">
            <h2>Watch list</h2>
            <span>{latestCritical.length} critical</span>
          </div>
          <div className="list compact">
            {latestCritical.length === 0 ? (
              <EmptyState label="No critical alerts in the current response." />
            ) : (
              latestCritical.map((alert) => <AlertRow key={alert.id} alert={alert} compact />)
            )}
          </div>
        </aside>
      </section>

      <section className="panel">
        <div className="panel-heading">
          <h2>Devices</h2>
          <span>{devices.length} tracked</span>
        </div>
        <div className="device-grid">
          {devices.length === 0 ? (
            <EmptyState label="No devices loaded. Start the API with seed data enabled." />
          ) : (
            devices.map((device) => <DeviceTile key={device.id} device={device} />)
          )}
        </div>
      </section>
    </main>
  );
}

function Metric({
  label,
  value,
  tone,
}: {
  label: string;
  value: string | number;
  tone: 'green' | 'amber' | 'red' | 'blue';
}) {
  return (
    <article className={`metric metric-${tone}`}>
      <span>{label}</span>
      <strong>{value}</strong>
    </article>
  );
}

function AlertRow({ alert, compact = false }: { alert: AlertDto; compact?: boolean }) {
  return (
    <article className={`alert-row ${compact ? 'compact-row' : ''}`}>
      <div>
        <span className={`severity ${alert.severity.toLowerCase()}`}>{alert.severity}</span>
        <h3>{alert.deviceName}</h3>
        <p>{alert.summary}</p>
      </div>
      <dl>
        <div>
          <dt>Site</dt>
          <dd>{alert.site}</dd>
        </div>
        <div>
          <dt>Observed</dt>
          <dd>{alert.observedValue}</dd>
        </div>
        <div>
          <dt>Threshold</dt>
          <dd>{alert.threshold}</dd>
        </div>
      </dl>
    </article>
  );
}

function DeviceTile({ device }: { device: DeviceDto }) {
  return (
    <article className="device-tile">
      <div>
        <h3>{device.name}</h3>
        <p>{device.site}</p>
      </div>
      <span className={device.isActive ? 'status-active' : 'status-inactive'}>
        {device.isActive ? 'Active' : 'Inactive'}
      </span>
      <small>
        Last reading:{' '}
        {device.lastReadingAt ? new Date(device.lastReadingAt).toLocaleString() : 'none yet'}
      </small>
    </article>
  );
}

function EmptyState({ label }: { label: string }) {
  return <p className="empty">{label}</p>;
}

export default App;
