/**
 * StatCard - A styled card for KPI statistics.
 * Uses the existing KPI gradient tokens as background images. Tailwind's
 * `bg-[var(...)]` utility emits `background-color`, which cannot contain a
 * gradient, so the token must be applied through `backgroundImage`.
 */
export function StatCard({
  gradient,
  icon: Icon,
  label,
  value,
  unit,
  labelToday,
}) {
  const backgroundImage =
    gradient === "primary"
      ? "var(--color-kpi-gradient-primary)"
      : "var(--color-kpi-gradient-dark)";

  return (
    <div
      className="flex h-full min-w-0 flex-col rounded border border-surface-border p-6 transition-colors duration-200 hover:opacity-90"
      style={{ backgroundImage, minHeight: "148px" }}
    >
      <div className="flex min-w-0 items-start justify-between gap-3">
        <div className="flex min-w-0 flex-1 flex-col">
          <div className="mb-2 flex min-w-0 items-start gap-2">
            <Icon
              className="mt-0.5 h-5 w-5 shrink-0 text-white"
              aria-hidden="true"
            />
            <span className="min-w-0 break-words text-sm font-medium leading-5 text-white">
              {label}
            </span>
          </div>
          <div className="flex min-w-0 flex-wrap items-end justify-between gap-x-2 gap-y-1">
            <p className="min-w-0 break-words text-3xl font-bold leading-none tabular-nums text-white">
              {value}
            </p>
            <p className="text-xs leading-4 text-white/90">{unit}</p>
          </div>
        </div>
        <p className="max-w-[40%] shrink-0 break-words text-end text-xs leading-4 text-white/90">
          {labelToday}
        </p>
      </div>
    </div>
  );
}
