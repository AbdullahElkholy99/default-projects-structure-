import { apiGet, apiPost, apiPut, apiDelete } from "./axios";
import { GENERIC_MESSAGES, getValidationErrors, getUserFriendlyError } from "../utils/apiErrors";

export const USER_STATUS_OPTIONS = [
  { value: "", label: "All statuses" },
  { value: "1", label: "Active" },
  { value: "2", label: "Inactive" },
  { value: "3", label: "Locked" },
];

export function getUsers(params = {}) {
  const query = {
    pageNumber: params.pageNumber ?? 1,
    pageSize: params.pageSize ?? 10,
    search: params.search?.trim() || undefined,
    status: params.status || undefined,
    role: params.role || undefined,
  };

  return apiGet("/api/users", { params: query });
}

export function getUserById(id) {
  return apiGet(`/api/users/${id}`);
}

export function createUser(payload) {
  return apiPost("/api/users", {
    userName: payload.userName ?? "",
    email: payload.email ?? "",
    password: payload.password ?? "",
    confirmPassword: payload.confirmPassword ?? "",
    firstName: payload.firstName ?? "",
    lastName: payload.lastName ?? "",
    phoneNumber: payload.phoneNumber ?? "",
    roleIds: Array.isArray(payload.roleIds) ? payload.roleIds : [],
  });
}

export function updateUser(id, payload) {
  return apiPut(`/api/users/${id}`, {
    firstName: payload.firstName ?? "",
    lastName: payload.lastName ?? "",
    phoneNumber: payload.phoneNumber ?? "",
  });
}

export function deleteUser(id) {
  return apiDelete(`/api/users/${id}`);
}

export function activateUser(id) {
  return apiPut(`/api/users/${id}/activate`);
}

export function deactivateUser(id) {
  return apiPut(`/api/users/${id}/deactivate`);
}

export function lockUser(id, lockoutMinutes = 0) {
  return apiPut(`/api/users/${id}/lock`, { lockoutMinutes });
}

export function unlockUser(id) {
  return apiPut(`/api/users/${id}/unlock`);
}

export function resetUserPassword(id, payload) {
  return apiPut(`/api/users/${id}/password-reset`, {
    newPassword: payload.newPassword ?? "",
    confirmPassword: payload.confirmPassword ?? "",
  });
}

export function assignRolesToUser(id, roleIds) {
  return apiPut(`/api/users/${id}/roles`, { roleIds: Array.isArray(roleIds) ? roleIds : [] });
}

export function assignPermissionsToUser(id, assignments) {
  return apiPut(`/api/users/${id}/permissions`, {
    assignments: Array.isArray(assignments) ? assignments : [],
  });
}

/** ASP.NET ProblemDetails -> one safe English message via the central catalog. */
export function normalizeApiError(error) {
  const message = getUserFriendlyError(error, {
    fallback: "Something went wrong. Please try again.",
  });
  if (message !== GENERIC_MESSAGES.validation) return message;

  const { fields, generalMessage } = getValidationErrors(error);
  return Object.values(fields)[0] || generalMessage || message;
}
