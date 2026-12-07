import { Navigate, Outlet } from "react-router-dom";
import BioverseLoader from "../BioverseLoader/BioverseLoader";
import { useFakeProgress } from "../../hooks/useFakeProgress";
import { useAuth } from "../../context/useAuth";

/** Roles allowed into /admin/* — mirrors the API's [Authorize(Roles = ...)] on the controller. */
export const ADMIN_ROLES = ["Admin", "SuperAdmin"];

/** The auth context is created untyped in JS, so narrow what this guard reads. */
interface AuthState {
  loading: boolean;
  isAuthenticated: boolean;
  role: string | null;
}

/**
 * Admin route guard: unauthenticated visitors go to /login, authenticated
 * non-admins to /forbidden.
 */
export default function AdminRoute() {
  const { loading, isAuthenticated, role } = useAuth() as unknown as AuthState;
  const progress = useFakeProgress(!loading);

  if (loading) {
    return <BioverseLoader progress={progress} />;
  }

  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  if (!role || !ADMIN_ROLES.includes(role)) {
    return <Navigate to="/forbidden" replace />;
  }

  return <Outlet />;
}
