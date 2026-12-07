import { useEffect, useState } from "react";
import { apiGet } from "../api/axios";
import "./dashboard.css";

const initialState = {
  totalUsers: 0,
  activeUsers: 0,
  inactiveUsers: 0,
  totalRoles: 0,
  totalPermissions: 0,
};

export default function Dashboard() {
  const [summary, setSummary] = useState(initialState);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    let mounted = true;
    (async () => {
      try {
        const data = await apiGet("/api/dashboard/summary");
        if (mounted) setSummary({ ...initialState, ...(data ?? {}) });
      } catch (err) {
        if (mounted) setError(err?.response?.data?.detail || "Failed to load dashboard summary.");
      } finally {
        if (mounted) setLoading(false);
      }
    })();
    return () => {
      mounted = false;
    };
  }, []);

  const cards = [
    { label: "Total Users", value: summary.totalUsers },
    { label: "Active Users", value: summary.activeUsers },
    { label: "Inactive Users", value: summary.inactiveUsers },
    { label: "Total Roles", value: summary.totalRoles },
    { label: "Total Permissions", value: summary.totalPermissions },
  ];

  return (
    <div className="dashboard-page">
      <div className="dashboard-header">
        <h1>Admin Dashboard</h1>
        <p>Generic system overview based on current application data.</p>
      </div>

      {loading && <p>Loading dashboard...</p>}
      {!loading && error && <p className="dashboard-error">{error}</p>}

      {!loading && !error && (
        <div className="dashboard-grid">
          {cards.map((card) => (
            <div key={card.label} className="dashboard-card">
              <div className="dashboard-card-label">{card.label}</div>
              <div className="dashboard-card-value">{card.value}</div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
