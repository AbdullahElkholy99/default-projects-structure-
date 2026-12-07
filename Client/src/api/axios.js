import axios from "axios";
import { API_BASE_URL } from "./config";
import {
  getAccessToken,
  setAccessToken,
  clearAuthSession,
  getRefreshToken,
} from "./authStorage";
import { requestRefresh } from "./authSession";

export { getAccessToken, setAccessToken };

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  withCredentials: true,
  headers: {
    "Content-Type": "application/json",
    Accept: "application/json",
  },
});

apiClient.interceptors.request.use(
  (config) => {
    const token = getAccessToken();

    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    } else {
      delete config.headers.Authorization;
    }

    return config;
  },
  (error) => Promise.reject(error),
);

/** endpoints that should NOT trigger auth refresh */
const AUTH_ENDPOINTS = ["/api/auth/login", "/api/auth/refresh", "/api/auth/revoke"];

function isAuthEndpoint(url = "") {
  return AUTH_ENDPOINTS.some((endpoint) => url.includes(endpoint));
}

/**
 * Response interceptor:
 * - 401 + has token + not already retried + not auth endpoint → try refresh
 * - refresh success → retry original request with new token
 * - refresh fail → clear session + reject (caller redirects to /login)
 * - 401 without token or on already-retried request → reject cleanly
 */
apiClient.interceptors.response.use(
  (response) => response,
  async (error) => {
    const { config, response } = error;

    if (
      !response ||
      response.status !== 401 ||
      !config ||
      config._retried ||
      config._skipAuthRefresh ||
      isAuthEndpoint(config.url) ||
      !getAccessToken()
    ) {
      return Promise.reject(error);
    }

    config._retried = true;

    try {
      const result = await requestRefresh();
      config.headers = config.headers ?? {};
      config.headers.Authorization = `Bearer ${result.tokens.accessToken}`;
      return apiClient.request(config);
    } catch (refreshError) {
      // refresh failed (token expired/invalid, no refresh token, etc.)
      clearAuthSession();
      return Promise.reject(refreshError);
    }
  },
);

/**
 * Global error handler for API calls made through apiClient.
 * Catches 401 (unauthenticated) and redirects to /login.
 * Other errors (403, 404, 5xx) are thrown for the caller to handle.
 *
 * @param error - the axios error object
 * @returns never (always throws or redirects)
 */
function handleApiError(error) {
  const { response, config } = error;

    // 401 Unauthorized – clear session and redirect to login
  if (response && response.status === 401) {
    clearAuthSession();
    // Don't redirect if already on login page to avoid redirect loops
    if (window.location.pathname !== "/login") {
      try {
        const returnTo = `${window.location.pathname}${window.location.search}${window.location.hash}`;
        if (returnTo && returnTo !== "/login") {
          sessionStorage.setItem("mrt.returnTo", returnTo);
        }
      } catch {
        // Ignore storage failures; redirect still proceeds.
      }
      window.location.href = "/login";
    }
    return Promise.reject(error);
  }

  // 403 Forbidden – user is authenticated but lacks permission
  if (response && response.status === 403) {
    // Re-throw so the caller can show a friendly message
    return Promise.reject(error);
  }

  // Network errors, 5xx, etc.
  return Promise.reject(error);
}

/** Wrap a plain axios request so 401 → redirect to /login. */
async function apiCall(endpoint, options = {}) {
  try {
    const response = await apiClient({ url: endpoint, ...options });
    return response.data;
  } catch (error) {
    return handleApiError(error);
  }
}

/** Convenience: GET request with automatic error handling. */
export async function apiGet(endpoint, options = {}) {
  return apiCall(endpoint, { method: "GET", ...options });
}

/** Convenience: POST request with automatic error handling. */
export async function apiPost(endpoint, data = {}, options = {}) {
  return apiCall(endpoint, { method: "POST", data, ...options });
}

/** Convenience: PUT request with automatic error handling. */
export async function apiPut(endpoint, data = {}, options = {}) {
  return apiCall(endpoint, { method: "PUT", data, ...options });
}

/** Convenience: DELETE request with automatic error handling. */
export async function apiDelete(endpoint, options = {}) {
  return apiCall(endpoint, { method: "DELETE", ...options });
}

export default apiClient;