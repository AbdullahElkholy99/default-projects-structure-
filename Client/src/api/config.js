/**
 * Centralized frontend runtime configuration.
 *
 * API_BASE_URL / HUB_API_URL come from Vite environment files and take
 * precedence over generic VITE_* aliases. Defaults keep local dev working out
 * of the box when no env file is present.
 */
const DEFAULT_API_BASE_URL = "https://localhost:7081";
const DEFAULT_HUB_URL = `${DEFAULT_API_BASE_URL}/hubs`;

const configuredBaseUrl =
  import.meta.env.API_BASE_URL || import.meta.env.VITE_API_BASE_URL;

const configuredHubUrl =
  import.meta.env.HUB_API_URL ||
  import.meta.env.VITE_HUB_URL ||
  import.meta.env.VITE_HUB_API_URL;

// Production bundles must never silently fall back to localhost.
if (import.meta.env.PROD && !configuredBaseUrl) {
  throw new Error("Production build requires API_BASE_URL (or VITE_API_BASE_URL).");
}
if (import.meta.env.PROD && !configuredHubUrl) {
  throw new Error("Production build requires HUB_API_URL (or VITE_HUB_API_URL).");
}

export const API_BASE_URL = (configuredBaseUrl || DEFAULT_API_BASE_URL).replace(
  /\/+$/,
  "",
);

export const HUB_URL = (configuredHubUrl || DEFAULT_HUB_URL).replace(/\/+$/, "");

/** Joins the base URL with an absolute API path (`/api/...`). */
export function apiUrl(path) {
  return `${API_BASE_URL}${path.startsWith("/") ? path : `/${path}`}`;
}

/** Joins the hub base URL with an absolute hub path (`/hubs/...`). */
export function hubUrl(path = "") {
  if (!path) return HUB_URL;
  return `${HUB_URL}${path.startsWith("/") ? path : `/${path}`}`;
}
