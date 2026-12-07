import { Calendar, Pencil, X, BarChart2, ShieldCheck } from "lucide-react";
import { useEffect, useState } from "react";
import toast from "react-hot-toast";
import { getUserFriendlyError } from "../../utils/apiErrors";

export default function StudentPricingModal({
  isOpen,
  onClose,
  onSuccess,
}) {
  const [selectedPeriod, setSelectedPeriod] = useState("");
  const [periodOptions, setPeriodOptions] = useState([]);
  const [isLoading, setIsLoading] = useState(false);

  // Load period options
  useEffect(() => {
    if (!isOpen) return;

    const loadPeriods = async () => {
      try {
        setIsLoading(true);
        const res = await financeService.getPricingPeriods();
        const periodList = res?.data?.data || res?.data || res || [];
        setPeriodOptions(
          Array.isArray(periodList) ? periodList : [periodList],
        );
        setSelectedPeriod(periodOptions[0]?.id || "");
        setIsLoading(false);
      } catch (err) {
        console.error("Error loading pricing periods:", err);
        setIsLoading(false);
        toast.error("Failed to load pricing periods.");
      }
    };

    loadPeriods();
  }, [isOpen]);

  const handleSave = async () => {
    if (!selectedPeriod) {
      toast.error("Please select a period.");
      return;
    }

    setIsLoading(true);

    try {
      await financeService.savePricingSnapshot(selectedPeriod);
      setIsLoading(false);
      onSuccess();
      onClose();
      toast.success("Pricing snapshot saved.");
    } catch (err) {
      setIsLoading(false);
      toast.error(
        getUserFriendlyError(err, { fallback: "Unable to save the pricing snapshot. Please try again." }),
      );
    }
  };

  if (isLoading) {
    return (
      <div className="fixed inset-0 z-50 flex items-center justify-center">
        <div className="flex flex-col items-center gap-4">
          <div className="h-10 w-10 animate-spin rounded-full border-4 border-primary-border border-t-transparent" />
          <p className="text-text-main">Loading...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="fixed inset-0 z-50 bg-black/50 backdrop-blur-sm flex items-center justify-center p-4">
      <div
        className="fixed inset-0 bg-surface-bg"
        onClick={onClose}
        aria-label="Close modal backdrop"
      />
      <div
        className="fixed inset-0 z-50 overflow-y-auto sm:rounded-2xl sm:max-w-5xl w-full max-w-full m-4 transform overflow-hidden rounded-2xl bg-surface-card shadow-xl border border-surface-border"
      >
        <div className="px-6 py-4 border-b border-surface-border">
          <h2 className="text-xl font-bold text-text-main">
            Pricing Configuration
          </h2>
        </div>

        <form onSubmit={async (e) => {
          e.preventDefault();

          if (!selectedPeriod) {
            toast.error("Please select a period.");
            return;
          }

          setIsLoading(true);

          try {
            await financeService.savePricingSnapshot(selectedPeriod);
            setIsLoading(false);
            onSuccess();
            onClose();
            toast.success("Pricing snapshot saved.");
          } catch (err) {
            setIsLoading(false);
            toast.error(
              getUserFriendlyError(err, { fallback: "Unable to save the pricing snapshot. Please try again." }),
            );
          }
        }}>
          <div className="space-y-4 px-6 py-4">

            {/* Period Selection */}
            <div>
              <label className="block text-sm font-medium text-text-main mb-1.5">
                Period
              </label>
              <select
                className="w-full rounded-xl border border-surface-border bg-surface-card px-3 py-2 text-text-main focus:outline-none focus:border-primary-light focus:ring-2 focus:ring-primary-light/20"
                value={selectedPeriod}
                onChange={(e) => setSelectedPeriod(e.target.value)}
              >
                <option value="">-- Select Period --</option>
                {periodOptions.map((period) => (
                  <option key={period.id} value={period.id}>
                    {period.label || period.name || "Unnamed"}
                  </option>
                ))}
              </select>
            </div>
          </div>

          <div className="px-6 py-4 border-t border-surface-border">
            <button
              type="submit"
              className="w-full rounded-xl bg-primary px-4 py-2 text-sm font-semibold text-white transition-colors hover:bg-primary-hover disabled:cursor-not-allowed disabled:opacity-50"
            >
              Save Pricing
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}