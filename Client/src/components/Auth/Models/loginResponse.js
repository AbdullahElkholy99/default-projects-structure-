/**
 * @typedef {Object} TokenPair
 * @property {string} accessToken  JWT used in the Authorization header.
 * @property {string} refreshToken Opaque token rotated on every refresh.
 * @property {string} expiresAtUtc ISO timestamp of the access-token expiry.
 */

/**
 * Mirrors the API's `LoginResult`.
 * When `requiresTwoFactor` is true, `tokens` is null and the client must retry
 * `POST /api/auth/login` with `twoFactorCode`.
 *
 * @typedef {Object} LoginResult
 * @property {boolean} requiresTwoFactor
 * @property {TokenPair|null} tokens
 */

/**
 * Mirrors the API's `ProblemDetails` error body.
 *
 * @typedef {Object} ApiProblem
 * @property {string} title   Machine-readable error code (e.g. `Auth.InvalidCredentials`).
 * @property {string} detail  Localized, user-facing message.
 * @property {number} status  HTTP status code.
 */

export {};
