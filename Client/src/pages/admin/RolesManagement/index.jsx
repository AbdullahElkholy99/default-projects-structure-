import { useEffect, useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { Plus, RefreshCw, Shield, X } from "lucide-react";
import toast from "react-hot-toast";
import { normalizeApiError } from "../../../api/users";
import {
  assignPermissionsToRole,
  createRole,
  deleteRole,
  getPermissions,
  getRoleById,
  getRoles,
  updateRole,
} from "../../../api/roles";

const btnPrimary = "inline-flex items-center justify-center gap-2 rounded-lg bg-primary px-4 py-2.5 text-sm font-semibold text-white shadow-sm transition hover:opacity-90 disabled:opacity-60";
const btnSecondary = "inline-flex items-center justify-center gap-2 rounded-lg border border-surface-border px-4 py-2.5 text-sm font-semibold text-text-main transition hover:bg-surface-hover disabled:opacity-60";
const btnDanger = "inline-flex items-center justify-center gap-2 rounded-lg border border-red-200 bg-red-50 px-3 py-2 text-sm font-semibold text-red-700 transition hover:bg-red-100 disabled:opacity-60";
const inputCls = "w-full rounded-lg border border-surface-border bg-surface-card px-3 py-2.5 text-sm text-text-main outline-none transition focus:border-primary focus:ring-2 focus:ring-primary/20";

function Modal({ title, onClose, children, wide = false }) {
  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4" role="dialog" aria-modal="true">
      <div className={`w-full ${wide ? "max-w-3xl" : "max-w-lg"} rounded-xl border border-surface-border bg-surface-card shadow-xl`}>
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

function groupPermissions(perms) {
  const map = new Map();
  for (const p of perms) {
    const key = p.group || "Other";
    if (!map.has(key)) map.set(key, []);
    map.get(key).push(p);
  }
  return Array.from(map.entries()).map(([group, items]) => ({ group, items }));
}

export default function RolesManagementPage() {
  const [roles, setRoles] = useState([]);
  const [permissions, setPermissions] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const [createOpen, setCreateOpen] = useState(false);
  const [createForm, setCreateForm] = useState({ name: "", description: "" });
  const [creating, setCreating] = useState(false);

  const [selected, setSelected] = useState(null);
  const [detailsLoading, setDetailsLoading] = useState(false);
  const [detailsOpen, setDetailsOpen] = useState(false);
  const [editDescription, setEditDescription] = useState("");
  const [selectedPermIds, setSelectedPermIds] = useState(new Set());
  const [savingMeta, setSavingMeta] = useState(false);
  const [savingPerms, setSavingPerms] = useState(false);

  async function loadAll() {
    setLoading(true);
    setError("");
    try {
      const [rolesData, permsData] = await Promise.all([getRoles(), getPermissions()]);
      setRoles(Array.isArray(rolesData) ? rolesData : []);
      setPermissions(Array.isArray(permsData) ? permsData : []);
    } catch (e) {
      setError(normalizeApiError(e));
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { loadAll(); }, []);

  async function openRole(id) {
    setDetailsOpen(true);
    setDetailsLoading(true);
    setSelected(null);
    try {
      const data = await getRoleById(id);
      setSelected(data);
      setEditDescription(data.description ?? "");
      setSelectedPermIds(new Set((data.permissionIds || []).map(String)));
    } catch (e) {
      toast.error(normalizeApiError(e));
      setDetailsOpen(false);
    } finally {
      setDetailsLoading(false);
    }
  }

  async function handleCreate(e) {
    e.preventDefault();
    setCreating(true);
    try {
      await createRole(createForm);
      toast.success("Role created.");
      setCreateOpen(false);
      setCreateForm({ name: "", description: "" });
      await loadAll();
    } catch (e2) {
      toast.error(normalizeApiError(e2));
    } finally {
      setCreating(false);
    }
  }

  async function handleUpdate() {
    if (!selected) return;
    setSavingMeta(true);
    try {
      await updateRole(selected.id, { description: editDescription });
      toast.success("Role updated.");
      await openRole(selected.id);
      await loadAll();
    } catch (e) {
      toast.error(normalizeApiError(e));
    } finally {
      setSavingMeta(false);
    }
  }

  async function handleSavePermissions() {
    if (!selected) return;
    setSavingPerms(true);
    try {
      await assignPermissionsToRole(selected.id, Array.from(selectedPermIds));
      toast.success("Role permissions updated.");
      await openRole(selected.id);
      await loadAll();
    } catch (e) {
      toast.error(normalizeApiError(e));
    } finally {
      setSavingPerms(false);
    }
  }

  async function handleDelete(role) {
    if (!window.confirm(`Delete role "${role.name}"?`)) return;
    try {
      await deleteRole(role.id);
      toast.success("Role deleted.");
      if (selected?.id === role.id) { setDetailsOpen(false); setSelected(null); }
      await loadAll();
    } catch (e) {
      toast.error(normalizeApiError(e));
    }
  }

  function togglePerm(id) {
    setSelectedPermIds((prev) => {
      const next = new Set(prev);
      const key = String(id);
      if (next.has(key)) next.delete(key); else next.add(key);
      return next;
    });
  }

  const grouped = useMemo(() => groupPermissions(permissions), [permissions]);
  const totalPerms = permissions.length;
  const selectedCount = selectedPermIds.size;

  return (
    <div className="space-y-6" dir="ltr">
      <header className="space-y-4">
        <nav aria-label="Breadcrumb">
          <ol className="flex flex-wrap items-center gap-2 text-sm text-text-muted">
            <li><Link to="/profile" className="transition hover:text-primary hover:underline">Home</Link></li>
            <li>/</li><li>Administration</li><li>/</li>
            <li aria-current="page" className="font-medium text-text-main">Roles & Permissions</li>
          </ol>
        </nav>
        <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
          <div className="space-y-1">
            <h1 className="text-2xl font-bold tracking-tight text-text-main sm:text-3xl">Roles & Permissions</h1>
            <p className="max-w-2xl text-sm text-text-muted sm:text-base">Manage generic roles and assign permissions using the existing backend authorization model.</p>
          </div>
          <div className="flex gap-2">
            <button type="button" className={btnSecondary} onClick={loadAll} aria-label="Refresh"><RefreshCw size={16} /></button>
            <button type="button" className={btnPrimary} onClick={() => setCreateOpen(true)}><Plus size={16} aria-hidden="true" /> Add Role</button>
          </div>
        </div>
      </header>

      {error ? <div className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700" role="alert">{error}</div> : null}

      <section className="rounded-xl border border-surface-border bg-surface-card shadow-sm">
        <div className="overflow-x-auto">
          <table className="min-w-full divide-y divide-surface-border text-sm">
            <thead className="bg-surface-muted/40 text-left text-text-muted">
              <tr>
                <th className="px-4 py-3 font-medium">Role</th>
                <th className="px-4 py-3 font-medium">Description</th>
                <th className="px-4 py-3 font-medium">Type</th>
                <th className="px-4 py-3 font-medium">Permissions</th>
                <th className="px-4 py-3 font-medium">Actions</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-surface-border">
              {loading ? (
                <tr><td className="px-4 py-8 text-center text-text-muted" colSpan={5}>Loading roles...</td></tr>
              ) : roles.length === 0 ? (
                <tr><td className="px-4 py-8 text-center text-text-muted" colSpan={5}>No roles found.</td></tr>
              ) : roles.map((r) => (
                <tr key={r.id} className="hover:bg-surface-hover/30">
                  <td className="px-4 py-3 font-medium text-text-main">{r.name}</td>
                  <td className="px-4 py-3 text-text-muted">{r.description || "—"}</td>
                  <td className="px-4 py-3">
                    <span className={`inline-flex rounded-full border px-2 py-0.5 text-xs font-semibold ${r.isSystem ? "bg-amber-50 text-amber-700 border-amber-200" : "bg-slate-100 text-slate-700 border-slate-200"}`}>
                      {r.isSystem ? "System" : "Custom"}
                    </span>
                  </td>
                  <td className="px-4 py-3 text-text-main">{(r.permissions || []).length}</td>
                  <td className="px-4 py-3">
                    <div className="flex gap-3">
                      <button type="button" className="text-sm font-semibold text-primary hover:underline" onClick={() => openRole(r.id)}>Manage</button>
                      {!r.isSystem ? <button type="button" className="text-sm font-semibold text-red-700 hover:underline" onClick={() => handleDelete(r)}>Delete</button> : null}
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>

      {createOpen ? (
        <Modal title="Add Role" onClose={() => setCreateOpen(false)}>
          <form className="space-y-4" onSubmit={handleCreate}>
            <label className="block">
              <span className="mb-1.5 block text-sm font-medium text-text-main">Role name <span className="text-status-danger-fg">*</span></span>
              <input className={inputCls} value={createForm.name} onChange={(e) => setCreateForm({ ...createForm, name: e.target.value })} required />
            </label>
            <label className="block">
              <span className="mb-1.5 block text-sm font-medium text-text-main">Description</span>
              <textarea className={inputCls} rows={3} value={createForm.description} onChange={(e) => setCreateForm({ ...createForm, description: e.target.value })} />
            </label>
            <div className="flex justify-end gap-3">
              <button type="button" className={btnSecondary} onClick={() => setCreateOpen(false)}>Cancel</button>
              <button type="submit" className={btnPrimary} disabled={creating}>{creating ? "Creating..." : "Create Role"}</button>
            </div>
          </form>
        </Modal>
      ) : null}

      {detailsOpen ? (
        <Modal title={selected ? `Manage Role: ${selected.name}` : "Manage Role"} onClose={() => setDetailsOpen(false)} wide>
          {detailsLoading || !selected ? (
            <p className="text-sm text-text-muted">Loading role details...</p>
          ) : (
            <div className="space-y-6">
              <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 text-sm">
                <div><span className="text-text-muted">Name:</span> <span className="font-medium text-text-main">{selected.name}</span></div>
                <div><span className="text-text-muted">Type:</span> <span className="font-medium text-text-main">{selected.isSystem ? "System" : "Custom"}</span></div>
              </div>

              <div className="border-t border-surface-border pt-4">
                <h3 className="mb-3 text-sm font-semibold text-text-main">Role Details</h3>
                <label className="block">
                  <span className="mb-1.5 block text-sm font-medium text-text-main">Description</span>
                  <textarea className={inputCls} rows={3} value={editDescription} onChange={(e) => setEditDescription(e.target.value)} />
                </label>
                <p className="mt-2 text-xs text-text-muted">Role name is immutable by backend contract.</p>
                <div className="mt-3">
                  <button type="button" className={btnPrimary} disabled={savingMeta} onClick={handleUpdate}>{savingMeta ? "Saving..." : "Save Role"}</button>
                </div>
              </div>

              <div className="border-t border-surface-border pt-4">
                <div className="mb-3 flex items-center justify-between gap-3">
                  <h3 className="text-sm font-semibold text-text-main">Permissions</h3>
                  <span className="text-xs text-text-muted">{selectedCount} of {totalPerms} selected</span>
                </div>
                {grouped.length === 0 ? (
                  <p className="text-sm text-text-muted">No permissions available.</p>
                ) : (
                  <div className="max-h-[45vh] space-y-4 overflow-auto rounded-lg border border-surface-border p-3">
                    {grouped.map(({ group, items }) => (
                      <div key={group}>
                        <div className="mb-2 flex items-center gap-2 text-xs font-semibold uppercase tracking-wide text-text-muted">
                          <Shield size={13} /> {group}
                        </div>
                        <div className="grid grid-cols-1 gap-2 sm:grid-cols-2">
                          {items.map((p) => (
                            <label key={p.id} className="flex items-start gap-2 rounded-md px-2 py-1.5 hover:bg-surface-hover/40">
                              <input type="checkbox" className="mt-1" checked={selectedPermIds.has(String(p.id))} onChange={() => togglePerm(p.id)} />
                              <span>
                                <span className="block text-sm text-text-main">{p.name}</span>
                                {p.description ? <span className="block text-xs text-text-muted">{p.description}</span> : null}
                              </span>
                            </label>
                          ))}
                        </div>
                      </div>
                    ))}
                  </div>
                )}
                <div className="mt-3 flex flex-wrap gap-2">
                  <button type="button" className={btnPrimary} disabled={savingPerms} onClick={handleSavePermissions}>{savingPerms ? "Saving..." : "Save Permissions"}</button>
                  <button type="button" className={btnSecondary} onClick={() => setSelectedPermIds(new Set(permissions.map((p) => String(p.id))))}>Select all</button>
                  <button type="button" className={btnSecondary} onClick={() => setSelectedPermIds(new Set())}>Clear all</button>
                </div>
                <p className="mt-2 text-xs text-text-muted">Saving sets the exact permission set for this role (backend replaces existing assignments).</p>
              </div>
            </div>
          )}
        </Modal>
      ) : null}
    </div>
  );
}
