import { useEffect, useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { Plus, RefreshCw, Search, Shield, X } from "lucide-react";
import toast from "react-hot-toast";
import {
  activateUser,
  assignRolesToUser,
  createUser,
  deactivateUser,
  deleteUser,
  getUserById,
  getUsers,
  lockUser,
  normalizeApiError,
  resetUserPassword,
  unlockUser,
  updateUser,
  USER_STATUS_OPTIONS,
} from "../../../api/users";
import { getRoles } from "../../../api/roles";

const STATUS_LABELS = { 1: "Active", 2: "Inactive", 3: "Locked" };
const STATUS_STYLES = {
  1: "bg-emerald-50 text-emerald-700 border-emerald-200",
  2: "bg-slate-100 text-slate-700 border-slate-200",
  3: "bg-amber-50 text-amber-700 border-amber-200",
};

const EMPTY_CREATE = {
  userName: "",
  email: "",
  password: "",
  confirmPassword: "",
  firstName: "",
  lastName: "",
  phoneNumber: "",
  roleIds: [],
};

function fmtDate(value) {
  if (!value) return "—";
  const d = new Date(value);
  return Number.isNaN(d.getTime()) ? "—" : d.toLocaleString();
}

function userLabel(u) {
  const name = [u.firstName, u.lastName].filter(Boolean).join(" ").trim();
  return name || u.userName || u.email || u.id;
}

function Modal({ title, onClose, children, wide = false }) {
  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4" role="dialog" aria-modal="true">
      <div className={`w-full ${wide ? "max-w-2xl" : "max-w-lg"} rounded-xl border border-surface-border bg-surface-card shadow-xl`}>
        <div className="flex items-center justify-between border-b border-surface-border px-5 py-4">
          <h2 className="text-base font-semibold text-text-main">{title}</h2>
          <button type="button" onClick={onClose} className="rounded-md p-1 text-text-muted hover:bg-surface-hover hover:text-text-main" aria-label="Close">
            <X size={18} />
          </button>
        </div>
        <div className="px-5 py-4">{children}</div>
      </div>
    </div>
  );
}

function Field({ label, children, required = false }) {
  return (
    <label className="block">
      <span className="mb-1.5 block text-sm font-medium text-text-main">
        {label} {required ? <span className="text-status-danger-fg">*</span> : null}
      </span>
      {children}
    </label>
  );
}

const inputCls = "w-full rounded-lg border border-surface-border bg-surface-card px-3 py-2.5 text-sm text-text-main outline-none transition focus:border-primary focus:ring-2 focus:ring-primary/20";
const btnPrimary = "inline-flex items-center justify-center gap-2 rounded-lg bg-primary px-4 py-2.5 text-sm font-semibold text-white shadow-sm transition hover:opacity-90 disabled:opacity-60";
const btnSecondary = "inline-flex items-center justify-center gap-2 rounded-lg border border-surface-border px-4 py-2.5 text-sm font-semibold text-text-main transition hover:bg-surface-hover disabled:opacity-60";
const btnDanger = "inline-flex items-center justify-center gap-2 rounded-lg border border-red-200 bg-red-50 px-3 py-2 text-sm font-semibold text-red-700 transition hover:bg-red-100 disabled:opacity-60";

export default function UserManagementPage() {
  const [users, setUsers] = useState([]);
  const [total, setTotal] = useState(0);
  const [pageNumber, setPageNumber] = useState(1);
  const [pageSize] = useState(10);
  const [search, setSearch] = useState("");
  const [searchInput, setSearchInput] = useState("");
  const [status, setStatus] = useState("");
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [roles, setRoles] = useState([]);

  const [createOpen, setCreateOpen] = useState(false);
  const [createForm, setCreateForm] = useState(EMPTY_CREATE);
  const [creating, setCreating] = useState(false);

  const [detailsOpen, setDetailsOpen] = useState(false);
  const [selected, setSelected] = useState(null);
  const [detailsLoading, setDetailsLoading] = useState(false);
  const [editForm, setEditForm] = useState({ firstName: "", lastName: "", phoneNumber: "" });
  const [saving, setSaving] = useState(false);
  const [roleIdToAssign, setRoleIdToAssign] = useState("");
  const [roleSaving, setRoleSaving] = useState(false);
  const [lockMinutes, setLockMinutes] = useState(0);
  const [resetPw, setResetPw] = useState({ newPassword: "", confirmPassword: "" });

  async function loadRoles() {
    try {
      const data = await getRoles();
      setRoles(Array.isArray(data) ? data : []);
    } catch {
      // roles are optional for list view; actions will show errors
    }
  }

  async function loadUsers(targetPage = pageNumber, targetSearch = search, targetStatus = status) {
    setLoading(true);
    setError("");
    try {
      const data = await getUsers({ pageNumber: targetPage, pageSize, search: targetSearch, status: targetStatus });
      setUsers(Array.isArray(data?.items) ? data.items : []);
      setTotal(Number(data?.totalCount ?? 0));
      setPageNumber(Number(data?.pageNumber ?? targetPage));
    } catch (e) {
      setError(normalizeApiError(e));
      setUsers([]);
      setTotal(0);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { loadRoles(); }, []);
  useEffect(() => { loadUsers(1, search, status); }, [search, status]); // eslint-disable-line react-hooks/exhaustive-deps

  const totalPages = Math.max(1, Math.ceil(total / pageSize));

  async function openDetails(id) {
    setDetailsOpen(true);
    setDetailsLoading(true);
    setSelected(null);
    try {
      const data = await getUserById(id);
      setSelected(data);
      setEditForm({ firstName: data.firstName ?? "", lastName: data.lastName ?? "", phoneNumber: data.phoneNumber ?? "" });
      setRoleIdToAssign(data.roles?.[0]?.id ?? "");
      setResetPw({ newPassword: "", confirmPassword: "" });
    } catch (e) {
      toast.error(normalizeApiError(e));
      setDetailsOpen(false);
    } finally {
      setDetailsLoading(false);
    }
  }

  async function refreshDetails() {
    if (selected?.id) await openDetails(selected.id);
    await loadUsers(pageNumber, search, status);
  }

  async function handleCreate(e) {
    e.preventDefault();
    setCreating(true);
    try {
      await createUser({ ...createForm, roleIds: createForm.roleIds.filter(Boolean) });
      toast.success("User created.");
      setCreateOpen(false);
      setCreateForm(EMPTY_CREATE);
      await loadUsers(1, search, status);
    } catch (e2) {
      toast.error(normalizeApiError(e2));
    } finally {
      setCreating(false);
    }
  }

  async function handleUpdate() {
    if (!selected) return;
    setSaving(true);
    try {
      await updateUser(selected.id, editForm);
      toast.success("User updated.");
      await refreshDetails();
    } catch (e) {
      toast.error(normalizeApiError(e));
    } finally {
      setSaving(false);
    }
  }

  async function handleRoleAssign() {
    if (!selected || !roleIdToAssign) return;
    setRoleSaving(true);
    try {
      await assignRolesToUser(selected.id, [roleIdToAssign]);
      toast.success("Role updated.");
      await refreshDetails();
    } catch (e) {
      toast.error(normalizeApiError(e));
    } finally {
      setRoleSaving(false);
    }
  }

  async function runAction(fn, successMsg) {
    try {
      await fn();
      toast.success(successMsg);
      await refreshDetails();
    } catch (e) {
      toast.error(normalizeApiError(e));
    }
  }

  async function handleResetPassword() {
    if (!selected) return;
    try {
      await resetUserPassword(selected.id, resetPw);
      toast.success("Password reset.");
      setResetPw({ newPassword: "", confirmPassword: "" });
    } catch (e) {
      toast.error(normalizeApiError(e));
    }
  }

  async function handleDelete() {
    if (!selected) return;
    if (!window.confirm(`Delete user "${userLabel(selected)}"? This is a soft delete.`)) return;
    try {
      await deleteUser(selected.id);
      toast.success("User deleted.");
      setDetailsOpen(false);
      setSelected(null);
      await loadUsers(pageNumber, search, status);
    } catch (e) {
      toast.error(normalizeApiError(e));
    }
  }

  const roleOptions = useMemo(() => roles.map((r) => ({ id: r.id, name: r.name })), [roles]);

  return (
    <div className="space-y-6" dir="ltr">
      <header className="space-y-4">
        <nav aria-label="Breadcrumb">
          <ol className="flex flex-wrap items-center gap-2 text-sm text-text-muted">
            <li><Link to="/profile" className="transition hover:text-primary hover:underline">Home</Link></li>
            <li>/</li><li>Administration</li><li>/</li>
            <li aria-current="page" className="font-medium text-text-main">User Management</li>
          </ol>
        </nav>
        <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
          <div className="space-y-1">
            <h1 className="text-2xl font-bold tracking-tight text-text-main sm:text-3xl">User Management</h1>
            <p className="max-w-2xl text-sm text-text-muted sm:text-base">Manage generic user accounts, roles, status, and security actions.</p>
          </div>
          <button type="button" className={btnPrimary} onClick={() => setCreateOpen(true)}>
            <Plus size={16} aria-hidden="true" /> Add User
          </button>
        </div>
      </header>

      <section className="rounded-xl border border-surface-border bg-surface-card p-4 shadow-sm">
        <div className="flex flex-col gap-3 md:flex-row md:items-center">
          <div className="relative flex-1">
            <Search size={16} className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-text-muted" />
            <input
              className={`${inputCls} pl-9`}
              placeholder="Search by name, email, or username"
              value={searchInput}
              onChange={(e) => setSearchInput(e.target.value)}
              onKeyDown={(e) => { if (e.key === "Enter") { setSearch(searchInput); } }}
            />
          </div>
          <select className={`${inputCls} md:w-48`} value={status} onChange={(e) => setStatus(e.target.value)} aria-label="Status filter">
            {USER_STATUS_OPTIONS.map((o) => <option key={o.value} value={o.value}>{o.label}</option>)}
          </select>
          <button type="button" className={btnSecondary} onClick={() => setSearch(searchInput)}>Search</button>
          <button type="button" className={btnSecondary} onClick={() => loadUsers(pageNumber, search, status)} aria-label="Refresh">
            <RefreshCw size={16} />
          </button>
        </div>
      </section>

      <section className="rounded-xl border border-surface-border bg-surface-card shadow-sm">
        {error ? <div className="border-b border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700" role="alert">{error}</div> : null}
        <div className="overflow-x-auto">
          <table className="min-w-full divide-y divide-surface-border text-sm">
            <thead className="bg-surface-muted/40 text-left text-text-muted">
              <tr>
                <th className="px-4 py-3 font-medium">User</th>
                <th className="px-4 py-3 font-medium">Email</th>
                <th className="px-4 py-3 font-medium">Roles</th>
                <th className="px-4 py-3 font-medium">Status</th>
                <th className="px-4 py-3 font-medium">Last login</th>
                <th className="px-4 py-3 font-medium">Actions</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-surface-border">
              {loading ? (
                <tr><td className="px-4 py-8 text-center text-text-muted" colSpan={6}>Loading users...</td></tr>
              ) : users.length === 0 ? (
                <tr><td className="px-4 py-8 text-center text-text-muted" colSpan={6}>No users found.</td></tr>
              ) : users.map((u) => (
                <tr key={u.id} className="hover:bg-surface-hover/30">
                  <td className="px-4 py-3">
                    <div className="font-medium text-text-main">{userLabel(u)}</div>
                    <div className="text-xs text-text-muted">@{u.userName}</div>
                  </td>
                  <td className="px-4 py-3 text-text-main">{u.email}</td>
                  <td className="px-4 py-3 text-text-main">{(u.roles || []).join(", ") || "—"}</td>
                  <td className="px-4 py-3">
                    <span className={`inline-flex rounded-full border px-2 py-0.5 text-xs font-semibold ${STATUS_STYLES[u.status] || "bg-slate-100 text-slate-700 border-slate-200"}`}>
                      {STATUS_LABELS[u.status] || `Status ${u.status}`}
                    </span>
                  </td>
                  <td className="px-4 py-3 text-text-muted">{fmtDate(u.lastLoginAt)}</td>
                  <td className="px-4 py-3">
                    <button type="button" className="text-sm font-semibold text-primary hover:underline" onClick={() => openDetails(u.id)}>Details</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
        <div className="flex items-center justify-between gap-3 border-t border-surface-border px-4 py-3 text-sm">
          <span className="text-text-muted">Total: {total}</span>
          <div className="flex items-center gap-2">
            <button type="button" className={btnSecondary} disabled={pageNumber <= 1 || loading} onClick={() => loadUsers(pageNumber - 1, search, status)}>Previous</button>
            <span className="text-text-muted">Page {pageNumber} of {totalPages}</span>
            <button type="button" className={btnSecondary} disabled={pageNumber >= totalPages || loading} onClick={() => loadUsers(pageNumber + 1, search, status)}>Next</button>
          </div>
        </div>
      </section>

      {createOpen ? (
        <Modal title="Add User" onClose={() => setCreateOpen(false)} wide>
          <form className="space-y-4" onSubmit={handleCreate}>
            <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
              <Field label="Username" required><input className={inputCls} value={createForm.userName} onChange={(e) => setCreateForm({ ...createForm, userName: e.target.value })} required /></Field>
              <Field label="Email" required><input className={inputCls} type="email" value={createForm.email} onChange={(e) => setCreateForm({ ...createForm, email: e.target.value })} required /></Field>
              <Field label="First name"><input className={inputCls} value={createForm.firstName} onChange={(e) => setCreateForm({ ...createForm, firstName: e.target.value })} /></Field>
              <Field label="Last name"><input className={inputCls} value={createForm.lastName} onChange={(e) => setCreateForm({ ...createForm, lastName: e.target.value })} /></Field>
              <Field label="Phone number"><input className={inputCls} value={createForm.phoneNumber} onChange={(e) => setCreateForm({ ...createForm, phoneNumber: e.target.value })} /></Field>
              <Field label="Role"><select className={inputCls} value={createForm.roleIds[0] ?? ""} onChange={(e) => setCreateForm({ ...createForm, roleIds: e.target.value ? [e.target.value] : [] })}>
                <option value="">Select a role</option>
                {roleOptions.map((r) => <option key={r.id} value={r.id}>{r.name}</option>)}
              </select></Field>
              <Field label="Password" required><input className={inputCls} type="password" value={createForm.password} onChange={(e) => setCreateForm({ ...createForm, password: e.target.value })} required /></Field>
              <Field label="Confirm password" required><input className={inputCls} type="password" value={createForm.confirmPassword} onChange={(e) => setCreateForm({ ...createForm, confirmPassword: e.target.value })} required /></Field>
            </div>
            <div className="flex justify-end gap-3 pt-2">
              <button type="button" className={btnSecondary} onClick={() => setCreateOpen(false)}>Cancel</button>
              <button type="submit" className={btnPrimary} disabled={creating}>{creating ? "Creating..." : "Create User"}</button>
            </div>
          </form>
        </Modal>
      ) : null}

      {detailsOpen ? (
        <Modal title="User Details" onClose={() => setDetailsOpen(false)} wide>
          {detailsLoading || !selected ? (
            <p className="text-sm text-text-muted">Loading user details...</p>
          ) : (
            <div className="space-y-6">
              <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 text-sm">
                <div><span className="text-text-muted">Username:</span> <span className="font-medium text-text-main">{selected.userName}</span></div>
                <div><span className="text-text-muted">Email:</span> <span className="font-medium text-text-main">{selected.email}</span></div>
                <div><span className="text-text-muted">Status:</span> <span className="font-medium text-text-main">{STATUS_LABELS[selected.status] || selected.status}</span></div>
                <div><span className="text-text-muted">Email confirmed:</span> <span className="font-medium text-text-main">{selected.emailConfirmed ? "Yes" : "No"}</span></div>
                <div><span className="text-text-muted">Created:</span> <span className="font-medium text-text-main">{fmtDate(selected.createdAt)}</span></div>
                <div><span className="text-text-muted">Last login:</span> <span className="font-medium text-text-main">{fmtDate(selected.lastLoginAt)}</span></div>
                <div className="sm:col-span-2"><span className="text-text-muted">Roles:</span> <span className="font-medium text-text-main">{(selected.roles || []).map((r) => r.name).join(", ") || "—"}</span></div>
              </div>

              <div className="border-t border-surface-border pt-4">
                <h3 className="mb-3 text-sm font-semibold text-text-main">Update Profile</h3>
                <div className="grid grid-cols-1 gap-3 sm:grid-cols-3">
                  <Field label="First name"><input className={inputCls} value={editForm.firstName} onChange={(e) => setEditForm({ ...editForm, firstName: e.target.value })} /></Field>
                  <Field label="Last name"><input className={inputCls} value={editForm.lastName} onChange={(e) => setEditForm({ ...editForm, lastName: e.target.value })} /></Field>
                  <Field label="Phone number"><input className={inputCls} value={editForm.phoneNumber} onChange={(e) => setEditForm({ ...editForm, phoneNumber: e.target.value })} /></Field>
                </div>
                <div className="mt-3"><button type="button" className={btnPrimary} disabled={saving} onClick={handleUpdate}>{saving ? "Saving..." : "Save Changes"}</button></div>
              </div>

              <div className="border-t border-surface-border pt-4">
                <h3 className="mb-3 text-sm font-semibold text-text-main">Role Assignment</h3>
                <div className="flex flex-col gap-3 sm:flex-row">
                  <select className={`${inputCls} sm:max-w-xs`} value={roleIdToAssign} onChange={(e) => setRoleIdToAssign(e.target.value)}>
                    <option value="">Select a role</option>
                    {roleOptions.map((r) => <option key={r.id} value={r.id}>{r.name}</option>)}
                  </select>
                  <button type="button" className={btnPrimary} disabled={roleSaving || !roleIdToAssign} onClick={handleRoleAssign}>{roleSaving ? "Updating..." : "Assign Role"}</button>
                </div>
                <p className="mt-2 text-xs text-text-muted">Role changes use the existing backend contract (single-role assignment).</p>
              </div>

              <div className="border-t border-surface-border pt-4">
                <h3 className="mb-3 text-sm font-semibold text-text-main">Account Actions</h3>
                <div className="flex flex-wrap gap-2">
                  <button type="button" className={btnSecondary} onClick={() => runAction(() => activateUser(selected.id), "User activated.")}>Activate</button>
                  <button type="button" className={btnSecondary} onClick={() => runAction(() => deactivateUser(selected.id), "User deactivated.")}>Deactivate</button>
                  <button type="button" className={btnSecondary} onClick={() => runAction(() => unlockUser(selected.id), "User unlocked.")}>Unlock</button>
                  <button type="button" className={btnDanger} onClick={handleDelete}>Delete</button>
                </div>
                <div className="mt-3 flex flex-col gap-2 sm:flex-row sm:items-end">
                  <Field label="Lock minutes (0 = indefinite)">
                    <input className={`${inputCls} sm:w-40`} type="number" min="0" value={lockMinutes} onChange={(e) => setLockMinutes(Number(e.target.value || 0))} />
                  </Field>
                  <button type="button" className={btnSecondary} onClick={() => runAction(() => lockUser(selected.id, lockMinutes), "User locked.")}>Lock</button>
                </div>
              </div>

              <div className="border-t border-surface-border pt-4">
                <h3 className="mb-3 text-sm font-semibold text-text-main">Reset Password</h3>
                <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
                  <Field label="New password"><input className={inputCls} type="password" value={resetPw.newPassword} onChange={(e) => setResetPw({ ...resetPw, newPassword: e.target.value })} /></Field>
                  <Field label="Confirm password"><input className={inputCls} type="password" value={resetPw.confirmPassword} onChange={(e) => setResetPw({ ...resetPw, confirmPassword: e.target.value })} /></Field>
                </div>
                <div className="mt-3"><button type="button" className={btnSecondary} onClick={handleResetPassword}>Reset Password</button></div>
              </div>
            </div>
          )}
        </Modal>
      ) : null}
    </div>
  );
}
