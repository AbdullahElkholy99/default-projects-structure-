

/**
 * TextAreaField - renders a <textarea> element wrapped with label and error handling.
 * Uses FormInput structure but renders a <textarea> for multi-line input.
 * Props:
 *  - label: string
 *  - value: string (controlled)
 *  - onChange: (text: string) => void
 *  - name: string (for form registration)
 *  - rows: number (number of visible rows, default 3)
 *  - error: string | object (validation error)
 *  - disabled: boolean
 *  - getRegistered: (ref) => void (for react-hook-form integration)
 */
export const TextAreaField = ({
  label,
  name,
  value,
  onChange,
  rows = 3,
  error,
  disabled = false,
  ...rest
}) => {
  return (
    <div {...rest} className="flex flex-col gap-1">
      <label className="text-sm font-medium text-text-main">{label}</label>
      <textarea
        name={name}
        value={value || ""}
        onChange={(e) => onChange(e.target.value)}
        rows={rows}
        disabled={disabled}
        className={`w-full px-3 py-2 border rounded-md focus:ring-1 focus:ring-primary-light/20 focus:outline-none transition-colors ${error ? "border-status-danger focus:ring-1 focus:ring-status-danger/20" : ""}`}
        aria-required={!!value}
        placeholder={error ? "" : "Enter description..."}
      />
      {error && (
        <span className="text-xs text-status-danger-fg font-semibold mt-0.5">
          {error}
        </span>
      )}
    </div>
  );
};