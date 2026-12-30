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
  const [failed, setFailed] = useState(false);

  function loadAlerts() {
    fetch("http://localhost:5196/api/alerts")
      .then((response) => response.json())
      .then((data) => {
        setAlerts(data);
        setFailed(false);
      })
      .catch(() => setFailed(true));
  }

  useEffect(() => {
    const timer = setInterval(loadAlerts, 5000);
    loadAlerts();
    return () => clearInterval(timer);
  }, []);

  function resolveAlert(id: number) {
    fetch(`http://localhost:5196/api/alerts/${id}/resolve`, {
      method: "PATCH",
    }).then(() => loadAlerts());
  }

  const openAlerts = alerts.filter((alert) => alert.status == "open");

  return (
    <main>
      <h1>nightpike</h1>
      {failed ? (
        <p>Can't reach the API. Alert status unknown.</p>
      ) : (
        <h2>
          {openAlerts.length} open{" "}
          {openAlerts.length === 1 ? "alert" : "alerts"}
        </h2>
      )}
      <table>
        <thead>
          <tr>
            <th>Severity</th>
            <th>Source IP</th>
            <th>Failed logins</th>
            <th>Status</th>
            <th>Last seen</th>
            <th>Action</th>
          </tr>
        </thead>
        <tbody>
          {alerts.map((alert) => (
            <tr key={alert.id} className={alert.status}>
              <td className={alert.severity}>{alert.severity}</td>
              <td>{alert.sourceIp}</td>
              <td>{alert.eventCount}</td>
              <td>{alert.status}</td>
              <td>{new Date(alert.lastSeen).toLocaleString()}</td>
              <td>
                {alert.status === "open" && (
                  <button onClick={() => resolveAlert(alert.id)}>
                    Resolve
                  </button>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </main>
  );
}

export default App;
