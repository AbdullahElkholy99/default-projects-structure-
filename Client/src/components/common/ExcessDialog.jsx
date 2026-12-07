import { Calendar, Pencil, X } from "lucide-react";
import { useEffect, useState } from "react";
import toast from "react-hot-toast";
import { getUserFriendlyError } from "../../utils/apiErrors";

import StudentSearchSelect from "./StudentSearchSelect";
import PaymentBreakdownCard from "./PaymentBreakdownCard";

export default function ExcessDialog({
  isOpen,
  onClose,
  onSuccess,
  visitId = null,
}) {
  const [groups, setGroups] = useState([]);
  const [students, setStudents] = useState([]);
  const [selectedGroupId, setSelectedGroupId] = useState("");
  const [selectedStudentId, setSelectedStudentId] = useState("");
  const [amount, setAmount] = useState("");
  const [notes, setNotes] = useState("");
  const [billingPeriod, setBillingPeriod] = useState("");
  const [isEditing, setIsEditing] = useState(false);
  const [editingExcessId, setEditingExcessId] = useState("");

  // Load Groups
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

  // Load Students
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
            {isEditing ? "Edit Excess" : "Add Excess"}
          </h2>
        </div>

        <form
          onSubmit={async (e) => {
            e.preventDefault();

            if (!amount || !selectedGroupId || !selectedStudentId) {
              toast.error("Please fill in all required fields.");
              return;
            }

            setLoadingSubmit(true);

            try {
              const excessData = {
                groupId: selectedGroupId,
                studentId: selectedStudentId,
                amount: parseFloat(amount),
                notes: notes,
                billingPeriod,
                visitId,
              };

              if (isEditing) {
                await financeService.updateExcess(editingExcessId, excessData);
              } else {
                await financeService.addExcess(excessData);
              }

              setLoadingSubmit(false);
              onSuccess();
              onClose();
              toast.success("Excess saved successfully.");
            } catch (err) {
              setLoadingSubmit(false);
              toast.error(
                getUserFriendlyError(err, { fallback: "Unable to save the excess amount. Please try again." }),
              );
            }
          }}
        >
          <div className="space-y-4 px-6 py-4">

            {/* Group Selection */}
            <div>
              <label className="block text-sm font-medium text-text-main mb-1.5">
                Group
              </label>
              <select
                className="w-full rounded-xl border border-surface-border bg-surface-card px-3 py-2 text-text-main focus:outline-none focus:border-primary-light focus:ring-2 focus:ring-primary-light/20"
                value={selectedGroupId}
                onChange={(e) => setSelectedGroupId(e.target.value)}
              >
                <option value="">-- Select Group --</option>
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
                Student
              </label>
              <StudentSearchSelect
                students={students}
                value={selectedStudentId}
                onChange={(selected) => setSelectedStudentId(selected?.value || "")}
                placeholder="-- Search student --"
              />
            </div>

            {/* Amount */}
            <div>
              <label className="block text-sm font-medium text-text-main mb-1.5">
                Amount
              </label>
              <input
                type="number"
                step="0.01"
                className="w-full rounded-xl border border-surface-border bg-surface-card px-3 py-2 text-text-main focus:outline-none focus:border-primary-light focus:ring-2 focus:ring-primary-light/20"
                value={amount}
                onChange={(e) => setAmount(e.target.value)}
                placeholder="0.00"
                aria-label="Amount"
              />
            </div>

            {/* Notes */}
            <div>
              <label className="block text-sm font-medium text-text-main mb-1.5">
                Notes
              </label>
              <textarea
                rows={3}
                className="w-full rounded-xl border border-surface-border bg-surface-card px-3 py-2 text-text-main focus:outline-none focus:border-primary-light focus:ring-2 focus:ring-primary-light/20 resize-y"
                value={notes}
                onChange={(e) => setNotes(e.target.value)}
                aria-label="Notes"
              />
            </div>
          </div>

          <div className="px-6 py-4 border-t border-surface-border">
            <button
              type="submit"
              className="w-full rounded-xl bg-primary px-4 py-2 text-sm font-semibold text-white transition-colors hover:bg-primary-hover disabled:cursor-not-allowed disabled:opacity-50"
            >
              {isEditing ? "Update" : "Add Excess"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}