import { Link } from "react-router-dom";
import { ShieldAlert } from "lucide-react";

export default function Forbidden() {
  return (
    <div className="flex min-h-screen flex-col items-center justify-center gap-4 bg-surface-bg px-6 text-center">
      <ShieldAlert className="h-12 w-12 text-status-danger" aria-hidden="true" />
      <h1 className="text-2xl font-semibold text-text-main">403 - Access denied</h1>
      <p className="max-w-md text-sm text-text-muted">
        You are signed in, but you do not have permission to access this page.
      </p>
      <Link
        to="/dashboard"
        className="rounded-lg bg-primary px-4 py-2 text-sm font-semibold text-on-primary"
      >
        Back to dashboard
      </Link>
    </div>
  );
}
