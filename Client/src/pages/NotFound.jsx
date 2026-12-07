import { FileQuestion } from "lucide-react";
import { Link } from "react-router-dom";

export default function NotFound() {
  return (
    <div className="flex min-h-screen items-center justify-center bg-surface-bg p-4 text-center">
      <div className="w-full max-w-md rounded-3xl border border-surface-border bg-white p-8 shadow-xl">
        <div className="relative mb-6 flex items-center justify-center">
          <span className="select-none text-8xl font-black text-primary/10">404</span>
          <div className="absolute inset-0 flex items-center justify-center">
            <div className="rounded-2xl bg-primary/10 p-4 text-primary">
              <FileQuestion className="h-12 w-12 stroke-[1.5]" />
            </div>
          </div>
        </div>

        <h1 className="mb-2 text-2xl font-bold text-text-main">Page not found</h1>
        <p className="mb-8 text-sm leading-relaxed text-text-muted">
          The page you are looking for does not exist or may have been moved.
        </p>

        <Link
          to="/dashboard"
          className="inline-flex rounded-lg bg-primary px-4 py-2 text-sm font-semibold text-on-primary"
        >
          Back to dashboard
        </Link>
      </div>
    </div>
  );
}
