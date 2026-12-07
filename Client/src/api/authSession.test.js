import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import {
  AuthError,
  requestLogin,
  requestRefresh,
  requestRevoke,
} from "./authSession";
import {
  clearAuthSession,
  getAccessToken,
  getRefreshToken,
  setAccessToken,
} from "./authStorage";

const ok = (payload, status = 200) => ({
  ok: true,
  status,
  json: async () => payload,
});

const fail = (payload, status) => ({
  ok: false,
  status,
  json: async () => payload,
});

beforeEach(() => {
  clearAuthSession();
  vi.stubGlobal("fetch", vi.fn());
});

afterEach(() => {
  clearAuthSession();
  vi.unstubAllGlobals();
  vi.clearAllMocks();
});

describe("authSession error handling", () => {
  it("maps invalid credentials to a safe English message and never exposes the payload", async () => {
    fetch.mockResolvedValue(
      fail(
        {
          title: "Unauthorized",
          detail: "InvalidPasswordException at AuthController.cs:line 88",
          code: "Auth.InvalidCredentials",
        },
        401,
      ),
    );

    await expect(
      requestLogin({ email: "user@example.com", password: "secret" }),
    ).rejects.toMatchObject({
      name: "AuthError",
      message: "The email or password is incorrect.",
      status: 401,
    });

    const error = await requestLogin({ email: "u", password: "p" }).catch((e) => e);
    expect(error).toBeInstanceOf(AuthError);
    expect(error.message).not.toMatch(/Exception|AuthController|line 88|401|Unauthorized/i);
  });

  it("uses the localized session-expired catalog message for an unknown technical detail", async () => {
    fetch.mockResolvedValue(
      fail({ title: "Internal Server Error", detail: " stack trace at TokenService " }, 500),
    );

    await expect(requestLogin({ email: "u", password: "p" })).rejects.toMatchObject({
      message: "Something went wrong on our side. Please try again later.",
    });
  });

  it("clears the session and rejects with a friendly message when refresh is expired", async () => {
    setAccessToken("old-access");
    localStorage.setItem("mrt.refreshToken", "expired-refresh");
    fetch.mockResolvedValue(
      fail({ title: "Unauthorized", code: "Auth.InvalidRefreshToken" }, 401),
    );

    await expect(requestRefresh()).rejects.toMatchObject({
      message: "Your session has expired. Please sign in again.",
      status: 401,
    });

    expect(getAccessToken()).toBeNull();
    expect(getRefreshToken()).toBeNull();
    expect(fetch).toHaveBeenCalledTimes(1);
    expect(fetch.mock.calls[0][0]).toMatch(/\/api\/auth\/refresh$/);
  });

  it("does not call the network when no refresh token exists and reports a friendly session message", async () => {
    await expect(requestRefresh()).rejects.toMatchObject({
      message: "Your session has expired. Please sign in again.",
      status: 401,
      code: "Auth.MissingRefreshToken",
    });
    expect(fetch).not.toHaveBeenCalled();
  });

  it("rotates tokens successfully and reuses a single in-flight refresh", async () => {
    sessionStorage.setItem("mrt.refreshToken", "valid-refresh");
    fetch.mockResolvedValue(
      ok({ tokens: { accessToken: "new-access", refreshToken: "new-refresh" } }),
    );

    const [first, second] = await Promise.all([requestRefresh(), requestRefresh()]);

    expect(first).toEqual(second);
    expect(first.tokens.accessToken).toBe("new-access");
    expect(getAccessToken()).toBe("new-access");
    expect(getRefreshToken()).toBe("new-refresh");
    expect(fetch).toHaveBeenCalledTimes(1);
  });

  it("clears the session on revoke even when the server call fails", async () => {
    setAccessToken("access");
    sessionStorage.setItem("mrt.refreshToken", "refresh");
    fetch.mockRejectedValue(new Error("Network Error"));

    await expect(requestRevoke()).rejects.toThrow("Network Error");

    expect(getAccessToken()).toBeNull();
    expect(getRefreshToken()).toBeNull();
    expect(fetch).toHaveBeenCalledTimes(1);
  });
});
