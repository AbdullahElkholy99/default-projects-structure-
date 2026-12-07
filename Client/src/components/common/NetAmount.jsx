import { formatCurrency } from "../../utils/formatCurrency";

/**
 * Net-kept amount cell for finance tables (Arabic RTL).
 *
 * - No adjustment (net == original): renders exactly like the legacy cell
 *   (green bold amount) so untouched rows look identical.
 * - Adjusted (refund / carry-out anchored to the payment): original struck
 *   through in muted gray, net in green bold, plus a small badge
 *   ("مسترد X" / "محول X").
 *
 * RTL: the struck original comes first in reading order, spacing uses
 * logical margins, and the whole cell never wraps (currency unit included).
 */
export default function NetAmount({
  original,
  net,
  refundedAmount = 0,
  transferredOutAmount = 0,
  adjustmentReason = null,
  discountAmount = 0,
}) {
  const o = Number(original) || 0;
  const n = net === null || net === undefined ? o : Number(net);
  const refunded = Number(refundedAmount) || 0;
  const transferredOut = Number(transferredOutAmount) || 0;

  const adjusted = o !== n || adjustmentReason;

  if (!adjusted) {
    return (
      <span className="font-bold text-green-600 whitespace-nowrap">
        {formatCurrency(o)}
      </span>
    );
  }

  const tooltip =
    Number(discountAmount) > 0
      ? `سعر المجموعة خُفّض بخصم ${formatCurrency(discountAmount)} — الصافي بعد التسوية ${formatCurrency(n)}`
      : `المبلغ الأصلي ${formatCurrency(o)} — الصافي بعد التسوية ${formatCurrency(n)}`;

  return (
    <span className="whitespace-nowrap" title={tooltip}>
      <span className="me-1.5 text-gray-400 line-through font-semibold text-xs">
        {formatCurrency(o)}
      </span>
      <span className="font-bold text-green-600">{formatCurrency(n)}</span>
      {refunded > 0 && (
        <span
          title={`مبلغ مسترد نقداً ${formatCurrency(refunded)}`}
          className="ms-1.5 px-2 py-0.5 rounded-md text-[11px] font-bold bg-amber-100 text-amber-800 align-middle"
        >
          مسترد {formatCurrency(refunded)}
        </span>
      )}
      {transferredOut > 0 && (
        <span
          title={`فائض محول لشهر قادم ${formatCurrency(transferredOut)}`}
          className="ms-1.5 px-2 py-0.5 rounded-md text-[11px] font-bold bg-violet-100 text-violet-700 align-middle"
        >
          محول {formatCurrency(transferredOut)}
        </span>
      )}
    </span>
  );
}
