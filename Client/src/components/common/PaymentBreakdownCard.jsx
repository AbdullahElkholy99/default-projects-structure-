import { BadgePercent, CalendarCheck2, Gift, Wallet } from "lucide-react";
import { useEffect, useState } from "react";

const money = (v) =>
  `${Number(v ?? 0).toLocaleString("ar-EG", { maximumFractionDigits: 2 })} ج.م`;

export default function PaymentBreakdownCard({ info, amount }) {
  if (!info) return null;

  const typed = Number(amount) || 0;
  const afterThis = Math.max(0, (info.remainingAmount ?? 0) - typed);
  const isFreeMonth = Number(info.totalAmount) === 0;
  const isFullyPaid =
    Number(info.remainingAmount) === 0 && Number(info.previouslyPaid) > 0;
  const excessAmount = Number(info.excessAmount) || 0;

  return (
    <div className="rounded-2xl border border-primary-light/15 bg-primary-light/3 p-4 space-y-3">
      {isFreeMonth && (
        <div
          className="flex items-center gap-2 rounded-xl border-primary-subtle border-primary-light/20 px-3 py-2"
        >
          <Gift className="w-4 h-4 text-primary" />
          <p className="text-xs font-bold text-text-main">
            This month is free (100% discount) — payment recorded at zero
          </p>
        </div>
      )}

      {isFullyPaid && (
        <div
          className="flex items-center gap-2 rounded-xl border-success-bg border-success-fg/20 px-3 py-2"
        >
          <CalendarCheck2 className="w-4 h-4 text-success-fg" />
          <p className="text-xs font-bold text-success-fg">
            Month fully paid — no remaining amount
          </p>
        </div>
      )}

      {excessAmount > 0 && (
        <div
          className="flex items-center gap-2 rounded-xl border-accent-bg border-accent/20 px-3 py-2"
        >
          <Wallet className="w-4 h-4 text-accent" />
          <p className="text-xs font-bold text-accent">
            Excess amount {money(excessAmount)} — Please recalculate month then choose
            cash refund or transfer to next month
          </p>
        </div>
      )}

      {info.hasDiscount && (
        <div
          className="flex items-center gap-2 rounded-xl border-success-bg border-success-fg/20 px-3 py-2"
        >
          <BadgePercent className="w-4 h-4 text-success-fg" />
          <p className="text-xs font-bold text-success-fg">
            This student has a discount
            <span className="mx-1 text-success-fg">
              ({money(info.discountAmount)})
            </span>
          </p>
        </div>
      )}

      <div className="flex justify-between items-center text-xs">
        <span className="text-text-muted font-semibold">
          Base group price
        </span>
        <span
          className={
            info.hasDiscount
              ? "text-success-fg line-through font-bold"
              : "text-text-main font-bold"
          }
        >
          {money(info.groupMonthlyPrice)}
        </span>
      </div>

      {info.hasDiscount && (
        <div className="flex justify-between items-center text-xs">
          <span className="text-text-muted font-semibold">
            Student price after discount
          </span>
          <span className="text-success-fg font-bold">
            {money(info.monthlyPrice)}
          </span>
        </div>
      )}

      <div className="flex justify-between items-center text-xs">
        <span className="text-text-muted font-semibold flex items-center gap-1.5">
          <CalendarCheck2 className="w-3.5 h-3.5" />
          Sessions attended this month
        </span>
        <span className="text-primary font-bold">
          {info.attendedSessions} of {info.sessionsPerMonth}
        </span>
      </div>

      {/* Calculation text */}
      <div className="rounded-xl border-surface-border bg-surface-card px-3 py-2.5 flex items-center justify-between gap-3">
        <p className="text-[11px] text-text-muted font-semibold leading-relaxed">
          {info.calculationText}
        </p>
        <span className="font-extrabold text-primary whitespace-nowrap">
          {money(info.totalAmount)}
        </span>
      </div>

      {info.previouslyPaid > 0 && (
        <div className="flex justify-between items-center text-xs">
          <span className="text-text-muted font-semibold">
            Previously paid this month
          </span>
          <span className="text-text-main font-bold">
            {money(info.previouslyPaid)}
          </span>
        </div>
      )}

      <div className="flex justify-between items-center text-xs border-t border-surface-border pt-2.5">
        <span className="text-text-muted font-semibold flex items-center gap-1.5">
          <Wallet className="w-3.5 h-3.5" />
          Remaining
        </span>
        <span
          className={`font-extrabold ${
            info.remainingAmount > 0 ? "text-accent" : "text-success-fg"
          }`}
        >
          {money(info.remainingAmount)}
        </span>
      </div>

      {typed > 0 && (
        <div
          className={`rounded-xl px-3 py-2 text-[11px] font-bold ${
            afterThis === 0
              ? "border-success-bg text-success-fg border-success-fg/20"
              : "border-accent-bg text-accent border-accent/20"
          }`}
        >
          {afterThis === 0
            ? "After this payment: month fully paid"
            : `After this payment remaining ${money(afterThis)}`}
        </div>
      )}
    </div>
  );
}