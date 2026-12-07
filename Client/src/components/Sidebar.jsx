import { useEffect, useMemo, useState } from "react";
import { matchPath, NavLink, useLocation, useNavigate } from "react-router-dom";
import { LogOut } from "lucide-react";
import { useAuth } from "../context/useAuth";
import { getSidebarModel } from "../routes/navigation";
import Icon from "./Icon";

// Connector geometry — tune these to adjust the Shopify-style arrow.
const ROW_HEIGHT = 40;
const CONNECTOR_X = 38; // center of the parent icon
const CORNER_RADIUS = 10;
const ARROW_END_X = 54; // stops 6px before the label at x=60
const ARROW_WING = 4;
const CONNECTOR_WIDTH = 60;

function isWithinRoute(itemPath, pathname) {
  return Boolean(matchPath({ path: itemPath, end: false }, pathname));
}

function containsActiveRoute(item, pathname) {
  if (item.path && isWithinRoute(item.path, pathname)) return true;
  return (item.children || []).some((child) => containsActiveRoute(child, pathname));
}

function activeChildIndex(children, pathname) {
  let activeIndex = -1;
  let longestPath = -1;

  children.forEach((child, index) => {
    if (!child.path || !isWithinRoute(child.path, pathname)) return;
    if (child.path.length > longestPath) {
      longestPath = child.path.length;
      activeIndex = index;
    }
  });

  return activeIndex;
}

function SubmenuConnector({ items, pathname }) {
  const activeIndex = activeChildIndex(items, pathname);
  if (activeIndex < 0) return null;

  const y = activeIndex * ROW_HEIGHT + ROW_HEIGHT / 2;
  const height = items.length * ROW_HEIGHT;
  const line = `M${CONNECTOR_X} 0 V${y - CORNER_RADIUS} Q${CONNECTOR_X} ${y} ${
    CONNECTOR_X + CORNER_RADIUS
  } ${y} H${ARROW_END_X}`;
  const arrow = `M${ARROW_END_X - ARROW_WING} ${y - ARROW_WING} L${ARROW_END_X} ${y} L${
    ARROW_END_X - ARROW_WING
  } ${y + ARROW_WING}`;

  return (
    <svg
      className="mr-sub-connector"
      width={CONNECTOR_WIDTH}
      height={height}
      viewBox={`0 0 ${CONNECTOR_WIDTH} ${height}`}
      fill="none"
      stroke="currentColor"
      strokeWidth="1.5"
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden="true"
    >
      <path d={line} />
      <path d={arrow} />
    </svg>
  );
}

export default function Sidebar({ collapsed, onToggle }) {
  const { pathname } = useLocation();
  const navigate = useNavigate();
  const auth = useAuth();
  const { primary, groups } = useMemo(
    () => getSidebarModel(auth),
    [auth.isAuthenticated, auth.role, auth.roles, auth.permissions]
  );

  const [open, setOpen] = useState({});

  useEffect(() => {
    setOpen((prev) => {
      const next = { ...prev };
      groups.forEach((group) => {
        if (group.direct || !group.children?.length) return;
        const isActiveBranch = containsActiveRoute(group, pathname);
        if (next[group.id] === undefined) {
          next[group.id] = isActiveBranch;
        } else if (isActiveBranch) {
          next[group.id] = true;
        }
      });
      return next;
    });
  }, [groups, pathname]);

  const toggleGroup = (id) => setOpen((state) => ({ ...state, [id]: !state[id] }));

  const renderEntry = (entry) => {
    if (entry.direct) {
      return (
        <NavLink
          key={entry.id}
          to={entry.path}
          className={({ isActive }) => `mr-item mr-direct ${isActive ? "active" : ""}`}
        >
          <Icon name={entry.icon || "fileText"} />
          <span className="mr-item-label">{entry.label}</span>
        </NavLink>
      );
    }

    const isOpen = !!open[entry.id];

    return (
      <div key={entry.id} className="mr-group">
        <button
          type="button"
          className="mr-item mr-group-header"
          onClick={() => toggleGroup(entry.id)}
          aria-expanded={isOpen}
        >
          <Icon name={entry.icon || "folder"} />
          <span className="mr-item-label">{entry.label}</span>
          <span className={`mr-chev ${isOpen ? "is-open" : ""}`}>
            <Icon name="chevDown" size={16} />
          </span>
        </button>
        {isOpen && (
          <div className="mr-sub">
            {!collapsed && <SubmenuConnector items={entry.children} pathname={pathname} />}
            {entry.children.map((child) => (
              <NavLink
                key={child.id}
                to={child.path}
                className={({ isActive }) => `mr-subitem ${isActive ? "active" : ""}`}
              >
                {child.label}
              </NavLink>
            ))}
          </div>
        )}
      </div>
    );
  };

  const navigationEntries = [];
  const renderedSections = new Set();
  groups.forEach((entry) => {
    if (entry.section && !renderedSections.has(entry.section)) {
      renderedSections.add(entry.section);
      navigationEntries.push(
        <div key={`mr-section-${entry.section}`} className="mr-section">
          {entry.section}
        </div>
      );
    }
    navigationEntries.push(renderEntry(entry));
  });

  const [loggingOut, setLoggingOut] = useState(false);
  const handleLogout = async () => {
    setLoggingOut(true);
    try {
      await auth.logout();
    } catch {
      // auth.logout clears the local session in its finally block; a failed
      // server-side revoke must not leave the UI in an authenticated state.
    } finally {
      navigate("/login", { replace: true });
    }
  };

  return (
    <aside className={`mr-sidebar ${collapsed ? "is-collapsed" : ""}`}>
      <div className="mr-brand">
        <div className="mr-logo">
          <img src="/logo.png" alt="B" style={{ width: 40, height: 40, borderRadius: 10 }} />
        </div>
        {!collapsed && <span className="mr-brand-name">Bioverse</span>}
        <button
          className="mr-collapse-btn"
          onClick={onToggle}
          aria-label={collapsed ? "Expand sidebar" : "Collapse sidebar"}
        >
          <Icon name={collapsed ? "chevsRight" : "chevsLeft"} size={20} />
        </button>
      </div>

      <nav className="mr-nav">
        {primary.map((item) => (
          <NavLink
            key={item.id}
            to={item.path}
            className={({ isActive }) => `mr-item ${isActive ? "active" : ""}`}
          >
            <Icon name={item.icon || "grid"} />
            <span className="mr-item-label">{item.label}</span>
          </NavLink>
        ))}
        {navigationEntries}
      </nav>

      <div className="mr-sidebar-footer">
        <button
          type="button"
          className="mr-item mr-signout"
          onClick={handleLogout}
          disabled={loggingOut}
          aria-label="Sign Out"
          title={collapsed ? "Sign Out" : undefined}
        >
          <LogOut size={20} aria-hidden="true" />
          {!collapsed && <span className="mr-item-label">Sign Out</span>}
        </button>
      </div>
    </aside>
  );
}
