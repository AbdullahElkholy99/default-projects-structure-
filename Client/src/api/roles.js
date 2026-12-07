import { apiGet, apiPost, apiPut, apiDelete } from "./axios";

export function getRoles() {
  return apiGet("/api/roles");
}

export function getRoleById(id) {
  return apiGet(`/api/roles/${id}`);
}

export function createRole(payload) {
  return apiPost("/api/roles", {
    name: payload.name ?? "",
    description: payload.description ?? "",
  });
}

export function updateRole(id, payload) {
  return apiPut(`/api/roles/${id}`, {
    description: payload.description ?? "",
  });
}

export function deleteRole(id) {
  return apiDelete(`/api/roles/${id}`);
}

export function assignPermissionsToRole(id, permissionIds) {
  return apiPut(`/api/roles/${id}/permissions`, {
    permissionIds: Array.isArray(permissionIds) ? permissionIds : [],
  });
}

export function getPermissions() {
  return apiGet("/api/permissions");
}
