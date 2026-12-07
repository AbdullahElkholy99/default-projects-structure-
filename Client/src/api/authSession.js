/**
 * Raw authentication calls against the .NET API plus token persistence.
 *
 * This module has no React dependency so both the auth service and the axios
 * interceptor can share the same single-flight refresh logic.
 */
import { apiUrl } from "./config";
import { GENERIC_MESSAGES, getUserFriendlyError } from "../utils/apiErrors";
import {
  getRefreshToken,
  saveRefreshToken,
  clearAuthSession,
  setAccessToken,
} from "./authStorage";

export class AuthError extends Error {
  constructor(message, { status = 0, code = null, detail = null } = {}) {
    super(message);
    this.name = "AuthError";
    this.status = status;
    this.code = code;
    this.detail = detail;
  }
}

const DEVICE_LABEL =
  typeof navigator !== "undefined" ? navigator.userAgent.slice(0, 200) : null;

async function readPayload(response) {
  try {
    return await response.json();
  } catch {
    return null;
  }
}

function toAuthError(payload, status) {
  // All user-facing copy comes from the centralized English message catalog.
  // The technical payload is only used to choose the right message.
  const code = payload?.code ?? payload?.title ?? null;
  const detail = payload?.detail ?? payload?.message ?? null;
  const message = getUserFriendlyError(
    { response: { status, data: payload } },
    {
      fallback: status === 401
        ? "The email or password is incorrect."
        : GENERIC_MESSAGES.unknown,
    },
  );

  return new AuthError(message, { status, code, detail });
}

function persistTokens(tokens, remember) {
  if (!tokens?.accessToken || !tokens?.refreshToken) {
    throw new AuthError(GENERIC_MESSAGES.unknown);
  }

  setAccessToken(tokens.accessToken);
  saveRefreshToken(tokens.refreshToken, remember);
}

/**
 * Authenticates with email + password. Returns the raw `LoginResult`:
 * `{ requiresTwoFactor, tokens }`.
 */
export async function requestLogin({
  email,
  password,
  rememberMe = false,
  twoFactorCode = null,
  device = DEVICE_LABEL,
} = {}) {
  const response = await fetch(apiUrl("/api/auth/login"), {
    method: "POST",
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
      Accept: "application/json",
    },
    body: JSON.stringify({
      email,
      password,
      rememberMe,
      twoFactorCode: twoFactorCode || null,
      device,
    }),
  });

  const payload = await readPayload(response);

  if (!response.ok) {
    throw toAuthError(payload, response.status);
  }

  // Second factor pending: no tokens yet, the caller must collect the TOTP code.
  if (payload?.requiresTwoFactor) {
    return { requiresTwoFactor: true, tokens: null };
  }

  persistTokens(payload?.tokens, rememberMe);

  return { requiresTwoFactor: false, tokens: payload.tokens };
}

let refreshInFlight = null;

async function performRefresh() {
  const refreshToken = getRefreshToken();

  if (!refreshToken) {
    throw new AuthError(GENERIC_MESSAGES.unauthorized, {
      status: 401,
      code: "Auth.MissingRefreshToken",
    });
  }

  const response = await fetch(apiUrl("/api/auth/refresh"), {
    method: "POST",
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
      Accept: "application/json",
    },
    body: JSON.stringify({ refreshToken, device: DEVICE_LABEL }),
  });

  const payload = await readPayload(response);

  if (!response.ok) {
    clearAuthSession();
    throw toAuthError(payload, response.status);
  }

  // Rotation: the API revokes the old token and returns a fresh pair.
  const remember = localStorage.getItem("mrt.rememberMe") === "true";
  persistTokens(payload?.tokens, remember);

  return { requiresTwoFactor: false, tokens: payload.tokens };
}

/** Re-issues an access token from the stored refresh token (single-flight). */
export function requestRefresh() {
  if (!refreshInFlight) {
    refreshInFlight = performRefresh().finally(() => {
      refreshInFlight = null;
    });
  }

  return refreshInFlight;
}

/** Revokes the current refresh token server-side and clears local state. */
export async function requestRevoke() {
  const refreshToken = getRefreshToken();

  try {
    if (refreshToken) {
      await fetch(apiUrl("/api/auth/revoke"), {
        method: "POST",
        credentials: "include",
        headers: {
          "Content-Type": "application/json",
          Accept: "application/json",
        },
        body: JSON.stringify({ refreshToken }),
      });
    }
  } finally {
    clearAuthSession();
  }
}
