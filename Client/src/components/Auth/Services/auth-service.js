import {
  requestLogin,
  requestRefresh,
  requestRevoke,
  AuthError,
} from "../../../api/authSession";
import { decodeToken } from "../../../utils/jwt";

/**
 * Thin facade over the auth API.
 *
 * `login` returns `{ requiresTwoFactor, tokens }`; when `requiresTwoFactor` is
 * true the caller must resubmit with a TOTP code. Tokens are persisted by the
 * session layer, so callers only need the decoded user.
 */
export const authService = {
  async login(email, password, options = {}) {
    return requestLogin({ email, password, ...options });
  },

  async refreshToken() {
    return requestRefresh();
  },

  async logout() {
    await requestRevoke();
  },

  decode(token) {
    return decodeToken(token);
  },

  AuthError,
};
