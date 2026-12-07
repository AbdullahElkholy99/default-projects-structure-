/**
 * EmptyState - Displayed when there's no data to show.
 * Supports different variants for various contexts.
 */
export function EmptyState({ variant, icon, title, subtitle }) {
  const variants = {
    default: (
      <div className="text-center py-12">
        <icon className="h-12 w-12 text-muted mx-auto mb-4" />
        <h3 className="text-sm font-semibold text-text-main mb-2">{title}</h3>
        <p className="text-muted/60">{subtitle}</p>
      </div>
    ),
    kpi: (
      <div className="flex flex-col items-center justify-center py-8">
        <icon className="h-8 w-8 text-muted mb-3" />
        <p className="text-muted/60">{title || "No data available"}</p>
      </div>
    ),
    chart: (
      <div className="rounded-2xl border border-surface-border p-8 text-center">
        <icon className="h-12 w-12 text-muted mx-auto mb-4" />
        <h3 className="text-sm font-semibold text-text-main mb-2">{title}</h3>
        <p className="text-muted/60">{subtitle}</p>
      </div>
    ),
  };

  return (
    <div>{variants[variant] || variants.default}</div>
  );
}