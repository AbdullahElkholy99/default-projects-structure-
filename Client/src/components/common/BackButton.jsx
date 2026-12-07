import { ArrowRight } from "lucide-react";
import { useNavigate } from "react-router-dom";

/**
 * Reusable "back" navigation control.
 *
 * Two modes:
 *  - Pass `to` to always navigate to a fixed route (a logical parent, e.g. the
 *    reports hub). Use this for predictable, deep-link-safe navigation.
 *  - Omit `to` to pop browser history, falling back to `fallback` when there is
 *    no history to pop (e.g. the page was opened directly).
 *
 * `to={false}` disables rendering in the caller, not here.
 *
 * The arrow points right, which is "back" in this RTL app (the hub uses a
 * left chevron for "open / forward").
 */
export default function BackButton({
  to,
  label = "رجوع",
  fallback = "/",
  className = "",
}) {
  const navigate = useNavigate();

  const handleClick = () => {
    if (to) {
      navigate(to);
      return;
    }

    if (window.history.length > 1) {
      navigate(-1);
    } else {
      navigate(fallback);
    }
  };

  return (
    <button
      type="button"
      onClick={handleClick}
      className={`inline-flex items-center gap-1.5 rounded-lg border border-surface-border bg-surface-card px-3 py-2 text-sm font-medium text-text-main transition-colors hover:bg-surface-muted cursor-pointer ${className}`}
    >
      <ArrowRight className="h-4 w-4" />
      {label}
    </button>
  );
}
