import { useCallback, useEffect, useLayoutEffect, useMemo, useRef, useState } from "react";
import { createPortal } from "react-dom";
import { Link, useLocation, useNavigate } from "react-router-dom";
import { Lock, LogOut, Settings, User } from "lucide-react";
import { useAuth } from "../context/useAuth";
import "./profileDropdown.css";

const MENU_ID = "profile-dropdown-menu";
const CLOSE_MS = 140;
const GAP = 8;
const EDGE = 8;
const ESTIMATED_MENU_HEIGHT = 340;

const ROLE_LABELS = {
  superadmin: "SuperAdmin",
  admin: "Admin",
  user: "User",
};

function displayName(user) {
  return (
    user?.unique_name ||
    user?.name ||
    user?.email ||
    user?.["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"] ||
    "User"
  );
}

function initialsFor(name) {
  return (
    String(name)
      .split(/\s+/)
      .filter(Boolean)
      .slice(0, 2)
      .map((word) => word[0].toUpperCase())
      .join("") || "U"
  );
}

function roleLabels(role, roles) {
  const all = [...(Array.isArray(roles) ? roles : []), ...(role ? [role] : [])];
  return [...new Set(all.filter(Boolean).map((value) => ROLE_LABELS[String(value).toLowerCase()] || String(value)))];
}

function ProfileDropdownHeader({ user, roles }) {
  const name = displayName(user);
  const email =
    user?.email ||
    user?.["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"] ||
    "";
  const image = user?.picture || user?.imageUrl || null;

  return (
    <div className="pd-header">
      {image ? (
        <img className="pd-avatar" src={image} alt="" />
      ) : (
        <div className="pd-avatar pd-avatar--initials" aria-hidden="true">
          {initialsFor(name)}
        </div>
      )}
      <div className="pd-identity">
        <span className="pd-name">{name}</span>
        {email && <span className="pd-email">{email}</span>}
        {roles.length > 0 && <span className="pd-role">{roles.join(", ")}</span>}
      </div>
    </div>
  );
}

function ProfileDropdownItem({ icon: ItemIcon, label, to, onSelect, danger = false }) {
  const content = (
    <>
      <ItemIcon size={17} strokeWidth={1.9} aria-hidden="true" />
      <span>{label}</span>
    </>
  );

  if (to) {
    return (
      <Link role="menuitem" className={`pd-item${danger ? " pd-item--danger" : ""}`} to={to} onClick={onSelect}>
        {content}
      </Link>
    );
  }

  return (
    <button
      type="button"
      role="menuitem"
      className={`pd-item${danger ? " pd-item--danger" : ""}`}
      onClick={onSelect}
    >
      {content}
    </button>
  );
}

/**
 * Renders the profile menu in a portal so it never participates in the
 * navbar's layout or gets clipped by its containers. `renderTrigger` receives
 * the props that must be spread onto the existing avatar element.
 */
export default function ProfileDropdown({ renderTrigger }) {
  const { user, role, roles, logout, isAuthenticated } = useAuth() ?? {};
  const navigate = useNavigate();
  const location = useLocation();

  const triggerRef = useRef(null);
  const menuRef = useRef(null);
  const closeTimer = useRef(null);
  const openRef = useRef(false);

  const [open, setOpen] = useState(false);
  const [mounted, setMounted] = useState(false);
  const [closing, setClosing] = useState(false);
  const [position, setPosition] = useState({ top: 0, right: EDGE, ready: false });

  const clearCloseTimer = useCallback(() => {
    if (closeTimer.current) {
      clearTimeout(closeTimer.current);
      closeTimer.current = null;
    }
  }, []);

  const closeMenu = useCallback(
    (restoreFocus = false) => {
      if (!openRef.current) return;
      openRef.current = false;
      setOpen(false);
      setClosing(true);
      if (restoreFocus) triggerRef.current?.focus?.();

      clearCloseTimer();
      closeTimer.current = setTimeout(() => {
        setMounted(false);
        setClosing(false);
        closeTimer.current = null;
      }, CLOSE_MS);
    },
    [clearCloseTimer]
  );

  const openMenu = useCallback(() => {
    clearCloseTimer();
    if (openRef.current) return;
    openRef.current = true;
    setOpen(true);
    setMounted(true);
    setClosing(false);
    setPosition((current) => ({ ...current, ready: false }));
  }, [clearCloseTimer]);

  const toggleMenu = useCallback(() => {
    if (openRef.current) closeMenu(true);
    else openMenu();
  }, [closeMenu, openMenu]);

  useEffect(() => clearCloseTimer, [clearCloseTimer]);

  useEffect(() => {
    if (!open) return undefined;

    const onPointerDown = (event) => {
      if (menuRef.current?.contains(event.target)) return;
      if (triggerRef.current?.contains(event.target)) return;
      closeMenu(false);
    };
    const onKeyDown = (event) => {
      if (event.key === "Escape") closeMenu(true);
    };

    document.addEventListener("mousedown", onPointerDown);
    document.addEventListener("keydown", onKeyDown);
    return () => {
      document.removeEventListener("mousedown", onPointerDown);
      document.removeEventListener("keydown", onKeyDown);
    };
  }, [open, closeMenu]);

  // Any route change closes the menu, including navigation from a menu item.
  useEffect(() => {
    closeMenu(false);
  }, [location.pathname, location.search, location.hash, closeMenu]);

  useLayoutEffect(() => {
    if (!mounted) return undefined;

    const place = () => {
      const rect = triggerRef.current?.getBoundingClientRect();
      if (!rect) return;

      const menuHeight = menuRef.current?.offsetHeight || ESTIMATED_MENU_HEIGHT;
      const wouldOverflowBottom = rect.bottom + GAP + menuHeight + EDGE > window.innerHeight;
      const top = wouldOverflowBottom
        ? Math.max(EDGE, rect.top - menuHeight - GAP)
        : rect.bottom + GAP;
      const right = Math.max(EDGE, window.innerWidth - rect.right);

      setPosition({ top, right, ready: true });
    };

    place();
    window.addEventListener("resize", place);
    window.addEventListener("scroll", place, true);
    return () => {
      window.removeEventListener("resize", place);
      window.removeEventListener("scroll", place, true);
    };
  }, [mounted, open]);

  useLayoutEffect(() => {
    if (!open || !mounted) return undefined;
    const focusFirstItem = () => menuRef.current?.querySelector('[role="menuitem"]')?.focus?.();
    focusFirstItem();
    // Some browsers settle focus after the click's default action; re-apply on
    // the next frame so arrow-key navigation starts inside the menu.
    const frame = requestAnimationFrame(focusFirstItem);
    return () => cancelAnimationFrame(frame);
  }, [open, mounted]);

  const handleSignOut = useCallback(async () => {
    closeMenu(false);
    try {
      await logout?.();
    } catch {
      // The auth context clears the local session in its finally block; a
      // failed server-side revoke must not leave the UI authenticated.
    }
    navigate("/login", { replace: true });
  }, [closeMenu, logout, navigate]);

  const roleNames = useMemo(() => roleLabels(role, roles), [role, roles]);

  const menuItems = useMemo(() => {
    if (isAuthenticated === false) return [];
    return [
      { id: "profile", label: "My Profile", to: "/profile", icon: User },
      { id: "account-settings", label: "Account Settings", to: "/profile#account-settings", icon: Settings },
      { id: "change-password", label: "Change Password", to: "/profile#change-password", icon: Lock },
      { id: "sign-out", label: "Sign Out", icon: LogOut, danger: true, onSelect: handleSignOut },
    ];
  }, [handleSignOut, isAuthenticated]);

  const menuItemElements = () =>
    Array.from(menuRef.current?.querySelectorAll('[role="menuitem"]') ?? []);

  const handleMenuKeyDown = (event) => {
    if (event.key === "Escape") {
      event.stopPropagation();
      closeMenu(true);
      return;
    }

    const items = menuItemElements();
    if (!items.length) return;
    const current = items.indexOf(document.activeElement);

    if (event.key === "Tab") {
      const leavingAtStart = event.shiftKey && current <= 0;
      const leavingAtEnd = !event.shiftKey && current === items.length - 1;
      if (leavingAtStart || leavingAtEnd) {
        event.preventDefault();
        closeMenu(true);
      }
      return;
    }

    let next = current;
    if (event.key === "ArrowDown") next = current < 0 ? 0 : (current + 1) % items.length;
    else if (event.key === "ArrowUp") next = current < 0 ? items.length - 1 : (current - 1 + items.length) % items.length;
    else if (event.key === "Home") next = 0;
    else if (event.key === "End") next = items.length - 1;
    else return;

    event.preventDefault();
    items[next]?.focus?.();
  };

  const handleTriggerKeyDown = (event) => {
    if (event.key === "ArrowDown" || event.key === "Enter" || event.key === " ") {
      event.preventDefault();
      openMenu();
    } else if (event.key === "Escape") {
      closeMenu(true);
    }
  };

  const triggerProps = {
    ref: triggerRef,
    role: "button",
    tabIndex: 0,
    "aria-haspopup": "menu",
    "aria-expanded": open,
    "aria-controls": mounted ? MENU_ID : undefined,
    "aria-label": "Open profile menu",
    onClick: toggleMenu,
    onKeyDown: handleTriggerKeyDown,
  };

  return (
    <>
      {renderTrigger?.(triggerProps) ?? null}
      {mounted &&
        createPortal(
          <div
            ref={menuRef}
            id={MENU_ID}
            className="pd-menu"
            role="menu"
            aria-label="Profile menu"
            data-state={closing ? "closed" : "open"}
            style={{
              top: position.top,
              right: position.right,
              visibility: position.ready ? "visible" : "hidden",
            }}
            onKeyDown={handleMenuKeyDown}
          >
            <ProfileDropdownHeader user={user} roles={roleNames} />
            <div className="pd-divider" role="separator" />
            <div className="pd-items">
              {menuItems.map((item) => (
                <ProfileDropdownItem
                  key={item.id}
                  icon={item.icon}
                  label={item.label}
                  to={item.to}
                  danger={item.danger}
                  onSelect={item.onSelect || (() => closeMenu(false))}
                />
              ))}
            </div>
          </div>,
          document.body
        )}
    </>
  );
}
