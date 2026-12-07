// apiFetch has been deprecated and removed.
// All HTTP calls now go through the axios instance (apiClient) in src/api/axios.js,
// which provides automatic Bearer token attachment, 401 refresh, and /login redirect.
// Use apiGet(), apiPost(), apiPut(), or apiDelete() from '../../api/axios' instead.