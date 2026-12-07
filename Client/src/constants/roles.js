/**
 * Role names as issued by the API in the JWT `role` claim.
 * Keep every role check in the app pointing at these constants.
 */
export const ROLES = {
  SUPER_ADMIN: "SuperAdmin",
  ADMIN: "Admin",
  USER: "User",
};

// Preserve existing Admin/SuperAdmin distinction for admin-area access.
export const ADMIN_ROLES = [ROLES.ADMIN, ROLES.SUPER_ADMIN];

export const ALL_ROLES = [ROLES.SUPER_ADMIN, ROLES.ADMIN, ROLES.USER];

export function isAdminRole(role) {
  return ADMIN_ROLES.includes(role);
}
