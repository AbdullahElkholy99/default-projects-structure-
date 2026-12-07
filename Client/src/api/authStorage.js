/**
 * In-memory access token + persisted refresh token.
 *
 * The access token deliberately lives only in memory (it is short-lived and is
 * re-issued on page load). The refresh token is persisted so a browser reload
 * can restore the session: localStorage when the user asked to be remembered,
 * sessionStorage otherwise.
 */
const REFRESH_TOKEN_KEY = "mrt.refreshToken";
const REMEMBER_KEY = "mrt.rememberMe";

let accessToken = null;

export const getAccessToken = () => accessToken;

export const setAccessToken = (token) => {
  accessToken = token || null;
};

export function getRefreshToken() {
  return (
    localStorage.getItem(REFRESH_TOKEN_KEY) ??
    sessionStorage.getItem(REFRESH_TOKEN_KEY)
  );
}

export function saveRefreshToken(refreshToken, remember = false) {
  clearRefreshToken();

  if (!refreshToken) return;

  if (remember) {
    localStorage.setItem(REMEMBER_KEY, "true");
    localStorage.setItem(REFRESH_TOKEN_KEY, refreshToken);
  } else {
    localStorage.removeItem(REMEMBER_KEY);
    sessionStorage.setItem(REFRESH_TOKEN_KEY, refreshToken);
  }
}

export function clearRefreshToken() {
  localStorage.removeItem(REFRESH_TOKEN_KEY);
  sessionStorage.removeItem(REFRESH_TOKEN_KEY);
}

/** Clears every trace of the session (used on logout / failed refresh). */
export function clearAuthSession() {
  setAccessToken(null);
  clearRefreshToken();
  localStorage.removeItem(REMEMBER_KEY);
}
