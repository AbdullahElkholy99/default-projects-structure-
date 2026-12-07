import { createContext, useEffect, useMemo, useState } from "react";
import { authService } from "../components/Auth/Services/auth-service";
import { decodeToken, getPermissions, getRole, getRoles } from "../utils/jwt";
import { getRefreshToken, clearAuthSession } from "../api/authStorage";

export const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [accessToken, setAccessTokenState] = useState(null);
  const [loading, setLoading] = useState(true);

  const user = useMemo(() => {
    if (!accessToken) return null;

    try {
      return decodeToken(accessToken);
    } catch {
      return null;
    }
  }, [accessToken]);

  const roles = useMemo(() => {
    if (!accessToken) return [];
    return getRoles(accessToken);
  }, [accessToken]);

  const permissions = useMemo(() => {
    if (!accessToken) return [];
    return getPermissions(accessToken);
  }, [accessToken]);

  const role = useMemo(() => {
    if (!accessToken) return null;
    return getRole(accessToken);
  }, [accessToken]);

  async function restoreSession() {
    // No persisted refresh token means there is nothing to restore; skip the
    // network round-trip (and its 401) entirely.
    if (!getRefreshToken()) {
      setAccessTokenState(null);
      setLoading(false);
      return;
    }

    try {
      const result = await authService.refreshToken();
      setAccessTokenState(result.tokens.accessToken);
    } catch {
      clearAuthSession();
      setAccessTokenState(null);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    restoreSession();
  }, []);

  /**
   * Returns `{ requiresTwoFactor: true, tokens: null }` when the account has
   * 2FA enabled and no code was supplied — the login screen then asks for one.
   * Otherwise returns the decoded user.
   */
  async function login(email, password, options = {}) {
    const result = await authService.login(email, password, options);

    if (result.requiresTwoFactor) {
      return result;
    }

    setAccessTokenState(result.tokens.accessToken);
    return { ...decodeToken(result.tokens.accessToken), requiresTwoFactor: false };
  }

  /** Re-issues the access token from the stored refresh token. */
  async function refreshSession() {
    const result = await authService.refreshToken();
    setAccessTokenState(result.tokens.accessToken);
    return result;
  }

  async function logout() {
    try {
      await authService.logout();
    } finally {
      clearAuthSession();
      setAccessTokenState(null);
    }
  }

  return (
    <AuthContext.Provider
      value={{
        accessToken,
        user,
        loading,
        login,
        logout,
        role,
        roles,
        permissions,
        setAccessToken: setAccessTokenState,
        refreshSession,
        isAuthenticated: !!accessToken,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}
