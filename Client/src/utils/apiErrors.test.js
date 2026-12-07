import { describe, expect, it } from "vitest";
import {
  GENERIC_MESSAGES,
  getErrorCode,
  getFieldErrors,
  getValidationErrors,
  getUserFriendlyError,
  isCancelledError,
  isNetworkError,
  isTimeoutError,
  isSafeUserMessage,
} from "./apiErrors";

const axiosError = (status, data, extra = {}) => ({
  name: "AxiosError",
  message: `Request failed with status code ${status}`,
  config: {},
  response: { status, data },
  ...extra,
});

describe("getUserFriendlyError - HTTP status mapping", () => {
  it.each([
    [400, GENERIC_MESSAGES.badRequest],
    [401, GENERIC_MESSAGES.unauthorized],
    [403, GENERIC_MESSAGES.forbidden],
    [404, GENERIC_MESSAGES.notFound],
    [409, GENERIC_MESSAGES.conflict],
    [422, GENERIC_MESSAGES.validation],
    [429, GENERIC_MESSAGES.tooManyRequests],
    [500, GENERIC_MESSAGES.serverError],
  ])("maps %i to a safe English message", (status, expected) => {
    // ProblemDetails without a usable detail must fall back to the status copy.
    expect(getUserFriendlyError(axiosError(status, { title: "Problem", detail: "System.Exception" }))).toBe(expected);
  });

  it("maps 504 to the timeout message", () => {
    expect(getUserFriendlyError(axiosError(504, {}))).toBe(GENERIC_MESSAGES.timeout);
  });

  it("uses a caller supplied fallback for unknown failures", () => {
    expect(getUserFriendlyError(null, { fallback: "Could not save the form." })).toBe(
      "Could not save the form.",
    );
  });
});

describe("business error mapping", () => {
  it("distinguishes a duplicate contact from an invalid approval transition", () => {
    const duplicate = getUserFriendlyError(
      axiosError(409, { code: "PhoneDuplicate", detail: "Phone number already exists" }),
    );
    const invalidTransition = getUserFriendlyError(
      axiosError(409, { code: "ContactApprovalInvalidStatus", detail: "Only pending contacts can be reviewed" }),
    );

    expect(duplicate).toBe("This contact already exists. Please check the existing contacts.");
    expect(invalidTransition).toBe("This request cannot be reviewed in its current state.");
    expect(duplicate).not.toBe(invalidTransition);
  });

  it("distinguishes an already reviewed contact from an already assigned one", () => {
    expect(
      getUserFriendlyError(axiosError(409, { title: "ContactApprovalConflict" })),
    ).toBe("This contact request has already been reviewed.");
    expect(
      getUserFriendlyError(axiosError(409, { code: "AlreadyAssigned" })),
    ).toBe("This contact has already been assigned.");
  });

  it("handles the raw Error object shape used by the contacts controller", () => {
    const error = axiosError(409, { code: "NameAccountDuplicate", description: "Duplicate", type: 3 });
    expect(getErrorCode(error)).toBe("nameaccountduplicate");
    expect(getUserFriendlyError(error)).toBe(
      "This contact already exists. Please check the existing contacts.",
    );
  });

  it("maps auth codes to English messages", () => {
    expect(
      getUserFriendlyError({ name: "AuthError", status: 401, code: "Auth.InvalidCredentials" }),
    ).toBe("The email or password is incorrect.");
  });

  it("falls back to the status message for an unknown business code", () => {
    expect(
      getUserFriendlyError(axiosError(409, { code: "BrandNewCode", detail: "System.Exception in repository" })),
    ).toBe(GENERIC_MESSAGES.conflict);
  });
});

describe("field-level validation", () => {
  it("extracts several nested validation errors by field", () => {
    const error = axiosError(422, {
      title: "Validation Failed",
      errors: {
        Name: ["Contact name is required."],
        Phone: ["Please enter a valid phone number.", "Phone must be unique."],
        RegionId: ["Please select a valid region."],
      },
    });

    const { fields, fieldMessages, hasFieldErrors } = getValidationErrors(error);
    expect(hasFieldErrors).toBe(true);
    expect(fields).toEqual({
      name: "Contact name is required.",
      phone: "Please enter a valid phone number.",
      region: "Please select a valid region.",
    });
    expect(fieldMessages.phone).toEqual([
      "Please enter a valid phone number.",
      "Phone must be unique.",
    ]);
  });

  it("extracts top-level FluentValidation extensions", () => {
    const error = axiosError(422, {
      title: "Validation Failed",
      detail: "One or more validation errors occurred.",
      Reason: ["The rejection reason must contain at least 5 characters."],
    });

    expect(getFieldErrors(error)).toEqual({
      reason: "The rejection reason must contain at least 5 characters.",
    });
    expect(getUserFriendlyError(error)).toBe(GENERIC_MESSAGES.validation);
  });

  it("associates a known business validation code with its field", () => {
    const error = axiosError(422, { code: "PlanReviewNoteMinLength", detail: "Note too short" });
    expect(getFieldErrors(error)).toEqual({
      reason: "The review note must contain at least 5 characters.",
    });
  });

  it("uses a general message only when no field can be identified", () => {
    const result = getValidationErrors(
      axiosError(422, { errors: { UnexpectedThing: ["A general problem occurred."] } }),
      { fieldMap: { unexpectedthing: "" } },
    );
    expect(result.hasFieldErrors).toBe(false);
    expect(result.generalMessage).toBe("A general problem occurred.");
  });
});

describe("network, timeout, cancellation and malformed responses", () => {
  it("maps a network failure", () => {
    const error = { message: "Network Error", code: "ERR_NETWORK" };
    expect(isNetworkError(error)).toBe(true);
    expect(getUserFriendlyError(error)).toBe(GENERIC_MESSAGES.network);
  });

  it("maps a timeout without exposing the raw Axios text", () => {
    const error = { code: "ECONNABORTED", message: "timeout of 5000ms exceeded" };
    expect(isTimeoutError(error)).toBe(true);
    expect(getUserFriendlyError(error)).toBe(GENERIC_MESSAGES.timeout);
  });

  it("recognizes cancelled requests so callers can stay silent", () => {
    const error = { code: "ERR_CANCELED", message: "canceled" };
    expect(isCancelledError(error)).toBe(true);
    expect(getUserFriendlyError(error)).toBe("");
  });

  it.each([null, undefined, "", {}, { response: {} }, { response: { data: "not json" } }])(
    "returns the safe fallback for malformed errors",
    (error) => {
      expect(getUserFriendlyError(error)).toBe(GENERIC_MESSAGES.unknown);
    },
  );
});

describe("technical detail filtering", () => {
  it("never returns a raw Axios message, status code, stack trace or URL", () => {
    const cases = [
      axiosError(500, { detail: "System.Exception: connection refused at Db.Connect()" }),
      axiosError(400, { detail: "https://internal.api.local/error?sql=SELECT * FROM users" }),
      axiosError(409, { detail: "Request failed with status code 409" }),
      axiosError(403, { detail: "Missing Contacts.Approve permission" }),
      axiosError(422, { errors: { Name: ["{\"message\":\"boom\"}"] } }),
      { message: "Request failed with status code 404" },
    ];

    for (const error of cases) {
      const message = getUserFriendlyError(error);
      expect(message).not.toMatch(/Request failed with status code|Network Error|Exception|http|\{|\}|stack|at \w+\(/i);
      expect(message).toMatch(/^[\x20-\x7E]+$/);
    }
  });

  it("falls back to the status message when the API detail is an internal permission code", () => {
    expect(
      getUserFriendlyError(axiosError(403, { detail: "Missing Contacts.Approve permission" })),
    ).toBe(GENERIC_MESSAGES.forbidden);
    expect(isSafeUserMessage("Missing Contacts.Approve permission")).toBe(false);
  });

  it("rejects non-English and technical strings as safe messages", () => {
    expect(isSafeUserMessage("البريد الإلكتروني غير صحيح")).toBe(false);
    expect(isSafeUserMessage("Bearer eyJhbGciOiJIUzI1NiJ9.payload")).toBe(false);
    expect(isSafeUserMessage("Please enter a valid phone number.")).toBe(true);
  });

  it("emits English-only copy for every mapped case", () => {
    const errors = [
      axiosError(400, {}), axiosError(401, {}), axiosError(403, {}), axiosError(404, {}),
      axiosError(409, { code: "PhoneDuplicate" }), axiosError(409, { code: "ContactApprovalConflict" }),
      axiosError(409, { code: "AlreadyAssigned" }), axiosError(422, { errors: { Name: ["Required"] } }),
      axiosError(429, {}), axiosError(500, {}), { message: "Network Error" },
      { code: "ECONNABORTED" }, null,
    ];

    for (const error of errors) {
      const message = getUserFriendlyError(error);
      expect(message).toMatch(/^[\x20-\x7E.]*$/);
    }
  });
});
