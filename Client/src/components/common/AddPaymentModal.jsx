import { Calendar, Pencil, X } from "lucide-react";
import { useEffect, useState } from "react";
import toast from "react-hot-toast";
import { getUserFriendlyError } from "../../utils/apiErrors";
import StudentSearchSelect from "./StudentSearchSelect";
import PaymentBreakdownCard from "./PaymentBreakdownCard";

export default function AddPaymentModal({
  isOpen,
  onClose,
  onSuccess,
  paymentToEdit = null,
}) {
  const isEditMode = !!paymentToEdit;

  const [groups, setGroups] = useState([]);
  const [students, setStudents] = useState([]);
  const [sessions, setSessions] = useState([]);

  const [loadingStudentInfo, setLoadingStudentInfo] = useState(false);
  const [loadingSubmit, setLoadingSubmit] = useState(false);

  const [groupId, setGroupId] = useState("");
  const [studentId, setStudentId] = useState("");

  const [paymentInfo, setPaymentInfo] = useState(null);

  const [selectedSessionId, setSelectedSessionId] = useState("");
  const [selectedBillingPeriod, setSelectedBillingPeriod] = useState("");

  const [amount, setAmount] = useState("");
  const [paymentDate, setPaymentDate] = useState(
    new Date().toISOString().slice(0, 10),
  );

  const [notes, setNotes] = useState("");
  const [sessionsCount, setSessionsCount] = useState("");
  const [useFullMonth, setUseFullMonth] = useState(true);

  // =========================================================
  // Load Groups
  // =========================================================

  useEffect(() => {
    if (!isOpen) return;

    const loadGroups = async () => {
      try {
        const res = await examService.getGroups();

        const groupList = res?.data?.data || res?.data || res || [];

        setGroups(Array.isArray(groupList) ? groupList : []);
      } catch (err) {
        console.error("Error loading groups:", err);
        setGroups([]);
      }
    };

    loadGroups();
  }, [isOpen]);

  // =========================================================
  // Reset / Initialize Modal
  // =========================================================

  useEffect(() => {
    if (!isOpen) return;

    // =========================
    // Edit Mode
    // =========================
    if (paymentToEdit) {
      const payment = paymentToEdit;

      const currentGroupId = payment.groupId || payment.group?.id || "";

      const currentStudentId = payment.studentId || payment.student?.id || "";

      const currentSessionId = payment.sessionId || payment.session?.id || "";

      setGroupId(currentGroupId);
      setStudentId(currentStudentId);

      // BillingPeriod ممكن يرجع:
      // 2026-09-01
      // أو 2026-09-01T00:00:00
      // أو null
      if (payment.billingPeriod) {
        const date = new Date(payment.billingPeriod);

        if (!Number.isNaN(date.getTime())) {
          const year = date.getFullYear();
          const month = String(date.getMonth() + 1).padStart(2, "0");

          setSelectedBillingPeriod(`${year}-${month}`);
        }
      }

      // =========================
      // Load Data for Edit
      // =========================
      if (isEditMode) {
        const loadData = async () => {
          try {
            const res = await financeService.getPaymentDetails(
              paymentToEdit.id,
            );

            if (res?.data) {
              const detail = res.data;

              setAmount(detail.amount || "");
              setNotes(detail.notes || "");
              setSelectedBillingPeriod(detail.billingPeriod || "");
            }
          } catch (err) {
            console.error("Error loading payment details:", err);
          }
        };

        loadData();
      }
    } else {
      // =========================
      // New Mode - Set defaults
      // =========================
      setSelectedBillingPeriod(
        new Date().getFullYear() + "-" + String(new Date().getMonth() + 1).padStart(2, "0"),
      );
    }
  }, [isOpen, isEditMode, paymentToEdit]);

  // =========================================================
  // Load Students
  // =========================================================

  useEffect(() => {
    if (!isOpen) return;

    const loadStudents = async () => {
      try {
        const res = await financeService.getStudents();

        const studentList = res?.data?.data || res?.data || res || [];

        setStudents(Array.isArray(studentList) ? studentList : []);
      } catch (err) {
        console.error("Error loading students:", err);
        setStudents([]);
      }
    };

    loadStudents();
  }, [isOpen]);

  // =========================================================
  // Load Sessions
  // =========================================================

  useEffect(() => {
    if (!isOpen) return;

    const loadSessions = async () => {
      try {
        const res = await financeService.getSessions();

        const sessionList = res?.data?.data || res?.data || res || [];

        setSessions(Array.isArray(sessionList) ? sessionList : []);
      } catch (err) {
        console.error("Error loading sessions:", err);
        setSessions([]);
      }
    };

    loadSessions();
  }, [isOpen]);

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
            {isEditMode ? " تعديلpayment.title.edit" : "payment.title.new"}
          </h2>
        </div>

        <form
          onSubmit={async (e) => {
            e.preventDefault();

            if (!amount || !selectedSessionId || !selectedBillingPeriod) {
              toast.error("Please fill in all required fields.");
              return;
            }

            setLoadingSubmit(true);

            try {
              const paymentData = {
                groupId,
                studentId,
                sessionId: selectedSessionId,
                billingPeriod: selectedBillingPeriod,
                amount: parseFloat(amount),
                notes: notes,
              };

              if (isEditMode) {
                await financeService.updatePaymentPaymentToEdit.id, paymentData);
              } else {
                await financeService.addPayment(paymentData);
              }

              setLoadingSubmit(false);
              onSuccess();
              onClose();
              toast.success("payment.success");
            } catch (err) {
              setLoadingSubmit(false);
              toast.error(
                getUserFriendlyError(err, { fallback: "Unable to save the payment. Please try again." }),
              );
            }
          }}
        >
          <div className="space-y-4 px-6 py-4">

            {/* Group Selection */}
            <div>
              <label className="block text-sm font-medium text-text-main mb-1.5">
                مجموعة
              </label>
              <select
                className="w-full rounded-xl border border-surface-border bg-surface-card px-3 py-2 text-text-main focus:outline-none focus:border-primary-light focus:ring-2 focus:ring-primary-light/20"
                value={groupId}
                onChange={(e) => setGroupId(e.target.value)}
              >
                <option value="">-- اختر مجموعة --</option>
                {groups.map((group) => (
                  <option key={group.id} value={group.id}>
                    {group.groupName || group.name || "Non-named"}
                  </option>
                ))}
              </select>
            </div>

            {/* Student Selection */}
            <div>
              <label className="block text-sm font-medium text-text-main mb-1.5">
                طالب
              </label>
              <StudentSearchSelect
                students={students}
                value={studentId}
                onChange={(selected) => setStudentId(selected?.value || "")}
                placeholder="-- ابحث باسم الطالب --"
              />
            </div>

            {/* Session Selection */}
            <div>
              <label className="block text-sm font-medium text-text-main mb-1.5">
                جلسة
              </label>
              <select
                className="w-full rounded-xl border border-surface-border bg-surface-card px-3 py-2 text-text-main focus:outline-none focus:border-primary-light focus:ring-2 focus:ring-primary-light/20"
                value={selectedSessionId}
                onChange={(e) => setSelectedSessionId(e.target.value)}
              >
                <option value="">-- اختر جلسة --</option>
                {sessions.map((session) => (
                  <option key={session.id} value={session.id}>
                    {session.name || "Unnamed"}
                  </option>
                ))}
              </select>
            </div>

            {/* Billing Period */}
            <div>
              <label className="block text-sm font-medium text-text-main mb-1.5">
                فترة الفوترة
              </label>
              <select
                className="w-full rounded-xl border border-surface-border bg-surface-card px-3 py-2 text-text-main focus:outline-none focus:border-primary-light focus:ring-2 focus:ring-primary-light/20"
                value={selectedBillingPeriod}
                onChange={(e) => setSelectedBillingPeriod(e.target.value)}
              >
                <option value="">-- اختر فترة --</option>
                {[2024, 2025, 2026].map((year) => (
                  <>
                    {[1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12].map((month) => (
                      <option
                        key={`${year}-${month}`}
                        value={`${year}-${String(month).padStart(2, "0")}`
                      >
                        {`${year} - ${String(month).padStart(2, "0")}`}
                      </option>
                    ))}
                  </>
                ))}
              </select>
            </div>

            {/* Amount */}
            <div>
              <label className="block text-sm font-medium text-text-main mb-1.5">
                المبلغ
              </label>
              <input
                type="number"
                step="0.01"
                className="w-full rounded-xl border border-surface-border bg-surface-card px-3 py-2 text-text-main focus:outline-none focus:border-primary-light focus:ring-2 focus:ring-primary-light/20"
                value={amount}
                onChange={(e) => setAmount(e.target.value)}
                placeholder="0.00"
                aria-label="المبلغ"
              />
            </div>

            {/* Payment Date */}
            <div>
              <label className="block text-sm font-medium text-text-main mb-1.5">
                تاريخ الدفع
              </label>
              <input
                type="date"
                className="w-full rounded-xl border border-surface-border bg-surface-card px-3 py-2 text-text-main focus:outline-none focus:border-primary-light focus:ring-2 focus:ring-primary-light/20"
                value={paymentDate}
                onChange={(e) => setPaymentDate(e.target.value)}
                aria-label="تاريخ الدفع"
              />
            </div>

            {/* Notes */}
            <div>
              <label className="block text-sm font-medium text-text-main mb-1.5">
                ملاحظات
              </label>
              <textarea
                rows={3}
                className="w-full rounded-xl border border-surface-border bg-surface-card px-3 py-2 text-text-main focus:outline-none focus:border-primary-light focus:ring-2 focus:ring-primary-light/20 resize-y"
                value={notes}
                onChange={(e) => setNotes(e.target.value)}
                aria-label="ملاحظات"
              />
            </div>
          </div>

          <div className="px-6 py-4 border-t surface-border">
            <button
              type="submit"
              className="w-full rounded-xl bg-primary px-4 py-2 text-sm font-semibold text-white transition-colors hover:bg-primary-hover disabled:cursor-not-allowed disabled:opacity-50"
            >
              {isEditMode ? "تحديث الدفعة" : "إضافة دفعة"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}