/**
 * SelectField - renders a <select> element wrapped with label and error handling.
 * Uses FormInput for label/error structure, but renders a <select> with options.
 * Props:
 *  - label: string
 *  - value: string (controlled)
 *  - onChange: (optionValue: string) => void
 *  - name: string (for form registration)
 *  - options: Array<{value: string, label: string>}
 *  - placeholder: string (shown as first option until selected)
 *  - error: string | object (validation error)
 *  - disabled: boolean
 *  - getRegistered: (ref) => void (for react-hook-form integration)
 */
export const SelectField = ({
  label,
  name,
  value,
  onChange,
  options,
  placeholder = "Select an option",
  error,
  disabled = false,
  ...rest
}) => {
  return (
    <div {...rest} className="flex flex-col gap-1">
      <label className="text-sm font-medium text-text-main">{label}</label>
      <select
        name={name}
        value={value || ""}
        onChange={(e) => onChange(e.target.value)}
        disabled={disabled}
        className={`w-full px-3 py-2 border rounded-md focus:ring-1 focus:ring-primary-light/20 focus:outline-none transition-colors ${error ? "border-status-danger focus:ring-1 focus:ring-status-danger/20" : ""}`}
        aria-required={!!value}
      >
        <option value="" disabled>{placeholder}</option>
        {options.map((opt) => (
          <option
            key={opt.value}
            value={opt.value}
            selected={value === opt.value}
          >
            {opt.label}
          </option>
        ))}
      </select>
      {error && (
        <span className="text-xs text-status-danger-fg font-semibold mt-0.5">
          {error}
        </span>
      )}
    </div>
  );
};