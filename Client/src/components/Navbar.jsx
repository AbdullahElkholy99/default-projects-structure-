import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../context/useAuth";

function getInitials(user) {
  if (!user) return "U";
  const fn = user.given_name ?? user.firstName ?? "";
  const ln = user.family_name ?? user.lastName ?? "";
  const pair = `${fn.charAt(0)}${ln.charAt(0)}`.trim();
  if (pair) return pair.toUpperCase();
  const email = user.email ?? "";
  return (email.charAt(0) || "U").toUpperCase();
}

function getDisplayName(user) {
  if (!user) return "User";
  const fn = user.given_name ?? user.firstName ?? "";
  const ln = user.family_name ?? user.lastName ?? "";
  const full = `${fn} ${ln}`.trim();
  return full || user.email || "User";
}

export default function Navbar() {
  const navigate = useNavigate();
  const { user, logout } = useAuth();
  const [open, setOpen] = useState(false);

  const initials = getInitials(user);
  const displayName = getDisplayName(user);

  const handleLogout = async () => {
    setOpen(false);
    await logout();
    navigate("/login", { replace: true });
  };

  return (
    <header className="mr-navbar" role="banner">
      <div className="mr-navbar-left">
        <span className="mr-brand-mobile">Starter App</span>
      </div>
      <div className="mr-navbar-right">
        <div className="mr-profile">
          <button
            type="button"
            className="mr-avatar"
            aria-haspopup="dialog"
            aria-expanded={open}
            aria-label={`User profile: ${displayName}`}
            onClick={() => setOpen((v) => !v)}
          >
            {initials}
          </button>
          {open && (
            <div className="mr-popover" role="dialog" aria-label="User profile">
              <div className="mr-popover-user">
                <div className="mr-popover-name">{displayName}</div>
              </div>
              <button type="button" className="mr-popover-item" onClick={() => { setOpen(false); navigate("/profile"); }}>
                <span>Edit profile</span>
              </button>
              <button type="button" className="mr-popover-logout" onClick={handleLogout}>
                <span>Sign out</span>
              </button>
            </div>
          )}
        </div>
      </div>
    </header>
  );
}
