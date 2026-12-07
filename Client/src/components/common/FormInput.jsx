

export const FormInput = ({ label, error, registration, ...inputProps }) => {
  return (
    <div className="flex flex-col gap-1 mb-4">
      <label className="text-sm font-medium text-text-main">{label}</label>
      <input
        {...registration}
        {...inputProps}
        className={`px-3 py-2 border rounded-md outline-none transition-all ${
          error
            ? "border-status-danger focus:ring-1 focus:ring-status-danger/20"
            : "border-surface-border focus:ring-1 focus:ring-primary-light/20"
        }`}
      />
      {error && (
        <span className="text-xs text-status-danger-fg font-semibold mt-0.5">
          {typeof error === "string" ? error : error?.message}
        </span>
      )}
    </div>
  );
};