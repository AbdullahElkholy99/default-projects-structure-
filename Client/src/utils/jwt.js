import { jwtDecode } from "jwt-decode";

export function decodeToken(token) {
  if (!token) return null;

  try {
    return jwtDecode(token);
  } catch {
    return null;
  }
}

export function getRoles(token) {
  const payload = decodeToken(token);
  if (!payload) return [];

  const raw =
    payload.role ??
    payload.roles ??
    payload?.["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] ??
    [];

  if (Array.isArray(raw)) {
    return raw.filter(Boolean).map(String);
  }

  return raw ? [String(raw)] : [];
}

export function getRole(token) {
  const roles = getRoles(token);
  return roles[0] ?? null;
}

export function getPermissions(token) {
  const payload = decodeToken(token);
  if (!payload) return [];

  const raw = payload.permission ?? payload.permissions ?? [];

  if (Array.isArray(raw)) {
    return raw.filter(Boolean).map(String);
  }

  return raw ? [String(raw)] : [];
}

export function getUserId(token) {
  const payload = decodeToken(token);
  if (!payload) return null;

  return (
    payload.sub ??
    payload?.[
      "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
    ] ??
    null
  );
}

export function getEmail(token) {
  const payload = decodeToken(token);
  if (!payload) return null;

  return (
    payload.email ??
    payload?.["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"] ??
    null
  );
}

export function getDisplayName(token) {
  const payload = decodeToken(token);
  if (!payload) return null;

  return payload.unique_name ?? payload.name ?? payload.email ?? null;
}

export function isExpired(token) {
  const payload = decodeToken(token);

  if (!payload?.exp) return true;

  return payload.exp * 1000 < Date.now();
}
