import { useEffect, useState } from "react";

type Alert = {
  id: number;
  attackType: string;
  sourceIp: string;
  severity: string;
  status: string;
  eventCount: number;
  lastSeen: string;
};

function App() {
  const [alerts, setAlerts] = useState<Alert[]>([]);

  useEffect(() => {
    fetch("http://localhost:5196/api/alerts")
      .then((response) => response.json())
      .then((data) => setAlerts(data));
  }, []);

  return (
    <main>
      <h1>nightpike</h1>
      <p>Open alerts: {alerts.length}</p>
      <table>
        <thead>
          <tr>
            <th>Severity</th>
            <th>Source IP</th>
            <th>Failed logins</th>
            <th>Status</th>
          </tr>
        </thead>
        <tbody>
          {alerts.map((alert) => (
            <tr key={alert.id}>
              <td>{alert.severity}</td>
              <td>{alert.sourceIp}</td>
              <td>{alert.eventCount}</td>
              <td>{alert.status}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </main>
  );
}

export default App;
