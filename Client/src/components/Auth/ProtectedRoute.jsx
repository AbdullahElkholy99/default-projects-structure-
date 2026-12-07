import { Navigate, Outlet } from "react-router-dom";
import BioverseLoader from "../BioverseLoader/BioverseLoader";
import { useFakeProgress } from "../../hooks/useFakeProgress";
import { useAuth } from "../../context/useAuth";

export default function ProtectedRoute({ allowedRoles, redirectTo = "/forbidden" }) {
  const { loading, isAuthenticated, role } = useAuth();
  const progress = useFakeProgress(!loading);

  if (loading) {
    return <BioverseLoader progress={progress} />;
  }

  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  // Strict role protection: if role not in allowedRoles, redirect
  if (allowedRoles && !allowedRoles.includes(role)) {
    return <Navigate to={redirectTo} replace />;
  }

  return <Outlet />;
}
