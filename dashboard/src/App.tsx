import { useEffect, useState } from "react";

type Alert = {
  id: number;
  attackType: string;
  sourceIp: string;
  severity: string;
  status: string;
  eventCount: number;
  firstSeen: string;
  lastSeen: string;
};

function position(time: string) {
  const hoursAgo = (Date.now() - new Date(time).getTime()) / 3600000;
  return 100 - (hoursAgo / 24) * 100;
}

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

  const openAlerts = alerts.filter((alert) => alert.status === "open");
  const mostActive = [...openAlerts].sort(
    (a, b) => b.eventCount - a.eventCount,
  )[0];

  return (
    <main>
      <h1>
        <img src="/logo.svg" alt="" height="22" />
        nightpike
      </h1>
      {failed ? (
        <p>Can't reach the API. Alert status unknown.</p>
      ) : (
        <h2>
          {openAlerts.length} open{" "}
          {openAlerts.length === 1 ? "alert" : "alerts"}
        </h2>
      )}
      {mostActive && (
        <p className="summary">
          Most active is {mostActive.sourceIp}, with {mostActive.eventCount}{" "}
          failed logins
        </p>
      )}
      <table>
        <thead>
          <tr>
            <th>Severity</th>
            <th>Source IP</th>
            <th>Attack</th>
            <th>Last 24 hours</th>
            <th>Failed logins</th>
            <th>Last seen</th>
            <th>Action</th>
          </tr>
        </thead>
        <tbody>
          {alerts.map((alert) => (
            <tr key={alert.id} className={alert.status}>
              <td className={alert.severity}>{alert.severity}</td>
              <td>{alert.sourceIp}</td>
              <td>
                <a
                  href="https://attack.mitre.org/techniques/T1110/"
                  target="_blank"
                  rel="noreferrer"
                >
                  Brute force (T1110)
                </a>
              </td>
              <td>
                <div className="lane">
                  <div
                    className={`bar ${alert.severity}`}
                    style={{
                      left: `${position(alert.firstSeen)}%`,
                      right: `${100 - position(alert.lastSeen)}%`,
                    }}
                  />
                </div>
              </td>
              <td>{alert.eventCount}</td>
              <td>{new Date(alert.lastSeen).toLocaleString()}</td>
              <td>
                {alert.status === "open" ? (
                  <button onClick={() => resolveAlert(alert.id)}>
                    Resolve
                  </button>
                ) : (
                  <span>Resolved</span>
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
