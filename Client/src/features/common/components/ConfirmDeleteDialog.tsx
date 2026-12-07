import { X } from "lucide-react";

interface ConfirmDeleteDialogProps {
  open: boolean;
  onClose: () => void;
  onConfirm: () => void;
  isDeleting?: boolean;
  error?: string | null;
  title?: string;
  description?: string;
  confirmText?: string;
  cancelText?: string;
}

export function ConfirmDeleteDialog({
  open,
  onClose,
  onConfirm,
  isDeleting = false,
  error = null,
  title = "Confirm delete",
  description = "This action cannot be undone.",
  confirmText = "Delete",
  cancelText = "Cancel",
}: ConfirmDeleteDialogProps) {
  if (!open) return null;

  return (
    <div className="fixed inset-0 z-[10000] flex items-center justify-center bg-black/50 p-4 backdrop-blur-sm" role="dialog" aria-modal="true" aria-labelledby="confirm-delete-title">
      <div className="fixed inset-0" onClick={isDeleting ? undefined : onClose} aria-hidden="true" />
      <div className="relative z-10 w-full max-w-md overflow-hidden rounded-2xl border border-surface-border bg-surface-card shadow-xl">
        <div className="flex items-start justify-between border-b border-surface-border px-6 py-4">
          <div>
            <h2 id="confirm-delete-title" className="text-lg font-bold text-text-main">{title}</h2>
            <p className="mt-0.5 text-sm text-text-muted">{description}</p>
          </div>
          <button
            type="button"
            onClick={onClose}
            disabled={isDeleting}
            className="rounded-lg p-1.5 text-text-muted transition hover:bg-surface-muted hover:text-text-main disabled:opacity-50"
            aria-label="Close"
          >
            <X size={18} aria-hidden="true" />
          </button>
        </div>

        <div className="space-y-4 px-6 py-5">
          {error ? (
            <p className="rounded-lg border border-status-danger/20 bg-status-danger-bg px-3 py-2 text-sm font-medium text-status-danger-fg" role="alert">
              {error}
            </p>
          ) : null}

          <div className="flex flex-col-reverse gap-3 pt-1 sm:flex-row sm:items-center sm:justify-end">
            <button
              type="button"
              onClick={onClose}
              disabled={isDeleting}
              className="inline-flex items-center justify-center rounded-lg border border-surface-border px-4 py-2.5 text-sm font-semibold text-text-main transition hover:bg-surface-muted disabled:opacity-50"
            >
              {cancelText}
            </button>
            <button
              type="button"
              onClick={onConfirm}
              disabled={isDeleting}
              className="inline-flex items-center justify-center rounded-lg bg-status-danger px-4 py-2.5 text-sm font-semibold text-white transition hover:opacity-90 disabled:opacity-50"
            >
              {isDeleting ? "Deleting..." : confirmText}
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
