function normalize(value) {
  return typeof value === "string" ? value.trim() : "";
}

function toList(value) {
  if (!value) return [];
  return Array.isArray(value) ? value.filter(Boolean).map(String) : [String(value)];
}

function includesValue(haystack, needle) {
  const target = normalize(needle).toLowerCase();
  if (!target) return false;
  return haystack.some((item) => normalize(item).toLowerCase() === target);
}

export function hasRole(auth, role) {
  if (!role) return true;
  const roles = Array.isArray(auth?.roles) ? auth.roles : auth?.role ? [auth.role] : [];
  return includesValue(roles, role);
}

export function hasAnyRole(auth, requiredRoles) {
  const list = toList(requiredRoles);
  if (list.length === 0) return true;
  const roles = Array.isArray(auth?.roles) ? auth.roles : auth?.role ? [auth.role] : [];
  return list.some((role) => includesValue(roles, role));
}

export function hasAllRoles(auth, requiredRoles) {
  const list = toList(requiredRoles);
  if (list.length === 0) return true;
  const roles = Array.isArray(auth?.roles) ? auth.roles : auth?.role ? [auth.role] : [];
  return list.every((role) => includesValue(roles, role));
}

export function hasPermission(auth, permission) {
  if (!permission) return true;
  const permissions = Array.isArray(auth?.permissions) ? auth.permissions : [];
  return includesValue(permissions, permission);
}

export function hasAnyPermission(auth, requiredPermissions) {
  const list = toList(requiredPermissions);
  if (list.length === 0) return true;
  const permissions = Array.isArray(auth?.permissions) ? auth.permissions : [];
  return list.some((permission) => includesValue(permissions, permission));
}

export function hasAllPermissions(auth, requiredPermissions) {
  const list = toList(requiredPermissions);
  if (list.length === 0) return true;
  const permissions = Array.isArray(auth?.permissions) ? auth.permissions : [];
  return list.every((permission) => includesValue(permissions, permission));
}

/**
 * Evaluates route access rules against the current auth state.
 * Supported shapes:
 * - roles: string[] (any-of by default)
 * - allRoles: string[] (all-of)
 * - permissions: string[] (any-of by default)
 * - allPermissions: string[] (all-of)
 * - permissionMode: "any" | "all" (applies to `permissions`)
 * - roleMode: "any" | "all" (applies to `roles`)
 */
export function canAccess(auth, access = {}) {
  if (!access) return true;

  if (access.authenticated && !auth?.isAuthenticated) {
    return false;
  }

  const roles = toList(access.roles);
  const allRoles = toList(access.allRoles);
  const permissions = toList(access.permissions);
  const allPermissions = toList(access.allPermissions);

  if (allRoles.length > 0 && !hasAllRoles(auth, allRoles)) return false;
  if (roles.length > 0) {
    const mode = access.roleMode === "all" ? "all" : "any";
    if (mode === "all" ? !hasAllRoles(auth, roles) : !hasAnyRole(auth, roles)) {
      return false;
    }
  }

  if (allPermissions.length > 0 && !hasAllPermissions(auth, allPermissions)) return false;
  if (permissions.length > 0) {
    const mode = access.permissionMode === "all" ? "all" : "any";
    if (
      mode === "all"
        ? !hasAllPermissions(auth, permissions)
        : !hasAnyPermission(auth, permissions)
    ) {
      return false;
    }
  }

  return true;
}
