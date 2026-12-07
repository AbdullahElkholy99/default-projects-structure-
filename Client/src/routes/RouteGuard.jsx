import { Navigate, Outlet, useLocation } from "react-router-dom";
import BioverseLoader from "../components/BioverseLoader/BioverseLoader";
import { useFakeProgress } from "../hooks/useFakeProgress";
import { useAuth } from "../context/useAuth";
import { canAccess } from "../auth/authz";

function getReturnTo(location) {
  const path = `${location.pathname}${location.search || ""}${location.hash || ""}`;
  return path || "/dashboard";
}

export default function RouteGuard({ access = {}, children }) {
  const location = useLocation();
  const auth = useAuth();
  const {
    loading,
    isAuthenticated,
    role,
    roles = [],
    permissions = [],
  } = auth;

  const progress = useFakeProgress(!loading);
  const authState = { isAuthenticated, role, roles, permissions };

  // Do not redirect before authentication initialization completes.
  if (loading) {
    return <BioverseLoader progress={progress} />;
  }

  // Guest-only routes (e.g. login): authenticated users go to intended destination or dashboard.
  if (access.guestOnly && isAuthenticated) {
    const fallback = access.redirectAuthenticatedTo || "/dashboard";
    const from = location.state?.from;
    let storedReturnTo = null;
    try {
      storedReturnTo = sessionStorage.getItem("mrt.returnTo");
      if (storedReturnTo) sessionStorage.removeItem("mrt.returnTo");
    } catch {
      storedReturnTo = null;
    }
    const target =
      typeof location.state?.returnTo === "string"
        ? location.state.returnTo
        : from && typeof from === "object"
          ? `${from.pathname || fallback}${from.search || ""}${from.hash || ""}`
          : typeof from === "string"
            ? from
            : storedReturnTo || fallback;
    return <Navigate to={target || fallback} replace />;
  }

  // Public routes are always accessible once auth state is resolved.
  if (access.public) {
    return children ?? <Outlet />;
  }

  const requiresAuth = access.authenticated ?? true;

  if (requiresAuth && !isAuthenticated) {
    return (
      <Navigate
        to={access.redirectUnauthenticatedTo || "/login"}
        replace
        state={{ from: location, returnTo: getReturnTo(location) }}
      />
    );
  }

  if (!canAccess(authState, { ...access, authenticated: false })) {
    return <Navigate to={access.redirectForbiddenTo || "/forbidden"} replace />;
  }

  return children ?? <Outlet />;
}
