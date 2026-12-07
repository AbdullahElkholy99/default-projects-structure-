import { AlertCircle, CheckCircle2, Info, X } from "lucide-react";
import toast, { resolveValue, Toaster } from "react-hot-toast";

/**
 * One application-wide toast host.
 *
 * - A single anchor position (top-center, offset from the top edge) so toasts
 *   never jump around the page.
 * - Fixed RTL layout keeps the icon and close button in place, while the
 *   message text follows its own direction (English LTR, Arabic RTL).
 * - One line when the text fits; the close button is always reachable and the
 *   rest of the card lets clicks through, so a visible toast can never block a
 *   control underneath it.
 * - Auto-dismisses (react-hot-toast timer) and keeps the error/success icon.
 */

const VARIANTS = {
  error: {
    icon: AlertCircle,
    wrap: "border-status-danger/40 bg-status-danger-bg",
    iconClass: "text-status-danger",
  },
  success: {
    icon: CheckCircle2,
    wrap: "border-status-success/40 bg-status-success-bg",
    iconClass: "text-status-success",
  },
  info: {
    icon: Info,
    wrap: "border-surface-border bg-surface-card",
    iconClass: "text-status-info",
  },
};

function ToastCard({ t }) {
  const variant = VARIANTS[t.type] ? t.type : "info";
  const { icon: Icon, wrap, iconClass } = VARIANTS[variant];

  return (
    <div
      dir="rtl"
      role="status"
      aria-live="polite"
      // Clicks pass through the card; only the close button is interactive.
      style={{ pointerEvents: "none" }}
      className={`flex w-[min(92vw,26rem)] items-start gap-2.5 rounded-xl border px-3.5 py-2.5 shadow-lg backdrop-blur transition-all duration-200 ${wrap} ${
        t.visible ? "translate-y-0 opacity-100" : "-translate-y-3 opacity-0"
      }`}
    >
      <Icon className={`mt-0.5 h-4 w-4 shrink-0 ${iconClass}`} />

      <div
        dir="auto"
        className="min-w-0 flex-1 break-words text-start text-sm font-semibold leading-6 text-text-main"
      >
        {resolveValue(t.message, t)}
      </div>

      <button
        type="button"
        onClick={() => toast.dismiss(t.id)}
        aria-label="Dismiss notification"
        style={{ pointerEvents: "auto" }}
        className="-me-1 mt-0.5 inline-flex h-6 w-6 shrink-0 items-center justify-center rounded-lg text-text-muted transition-colors hover:bg-surface-muted hover:text-text-main"
      >
        <X className="h-3.5 w-3.5" />
      </button>
    </div>
  );
}

export default function AppToaster() {
  return (
    <Toaster
      position="top-center"
      gutter={10}
      containerStyle={{ zIndex: 99999, top: 12, left: 12, right: 12 }}
      toastOptions={{ duration: 4000 }}
    >
      {(t) => <ToastCard t={t} />}
    </Toaster>
  );
}
