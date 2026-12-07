/**
 * Centralized, user-facing error handling for every API-driven screen.
 *
 * Rules:
 * - Raw Axios errors are never converted to strings inside an interceptor; callers
 *   pass the original error here and decide how to display the result.
 * - Technical details (status codes, exception text, URLs, stack traces) are
 *   deliberately ignored. Only stable error codes and curated English copy are
 *   allowed to reach the UI.
 * - All messages are English. No localization framework is introduced here.
 */

/** Default messages keyed by HTTP failure category. */
export const GENERIC_MESSAGES = Object.freeze({
  badRequest: "The submitted information is invalid. Please review your input.",
  unauthorized: "Your session has expired. Please sign in again.",
  forbidden: "You don't have permission to perform this action.",
  notFound: "The requested item could not be found.",
  conflict: "This action conflicts with the current state. Please refresh and try again.",
  validation: "Please review the highlighted fields and correct the information.",
  tooManyRequests: "Too many requests. Please wait a moment and try again.",
  serverError: "Something went wrong on our side. Please try again later.",
  network: "Unable to connect to the server. Check your connection and try again.",
  timeout: "The request took too long. Please try again.",
  unknown: "We couldn't complete this request. Please try again.",
  cancelled: "",
});

/**
 * Machine-readable backend codes -> professional English messages.
 * Keys are normalized (lower-cased, punctuation removed) at lookup time so
 * both "PhoneDuplicate" and "phone.duplicate" resolve consistently.
 */
export const BUSINESS_ERROR_MESSAGES = Object.freeze({
  // Contacts
  PhoneDuplicate: "This contact already exists. Please check the existing contacts.",
  NameAccountDuplicate: "This contact already exists. Please check the existing contacts.",
  SpecialtyNotExist: "Please select a valid specialty.",
  RegionNotExist: "Please select a valid region.",
  ContactNotFound: "The requested contact could not be found.",
  ContactNotExist: "The requested contact could not be found.",
  AlreadyAssigned: "This contact has already been assigned.",
  AssignFailed: "This contact could not be assigned. Please try again.",
  ContactApprovalConflict: "This contact request has already been reviewed.",
  ContactApprovalInvalidStatus: "This request cannot be reviewed in its current state.",
  ContactApprovalForbidden: "You don't have permission to review this contact.",

  // Weekly plans and plan approvals
  PlanNotFound: "The requested weekly plan could not be found.",
  PlanInvalidStatusTransition: "This plan cannot be reviewed in its current state.",
  PlanReviewNoteRequired: "Please enter a review note before continuing.",
  PlanReviewNoteMinLength: "The review note must contain at least 5 characters.",
  PlanReviewNoteMaxLength: "The review note is too long. Please shorten it.",
  PlanItemsEmpty: "A plan must contain at least one item.",
  PlanItemDoctorRequired: "Please select a doctor for this plan item.",
  PlanItemDoctorNotFound: "The selected doctor could not be found.",
  PlanItemInvalidShift: "Please select a valid visit shift.",
  PlanItemInvalidType: "Please select a valid item type.",
  PlanItemActivityRequired: "Please select a valid activity.",

  // Doctor requests
  RequestAlreadyExists: "A similar request already exists. Please check your requests.",
  RequestNotFound: "The requested item could not be found.",
  DoctorNotExist: "Please select a valid doctor.",
  ProductNotExist: "Please select a valid product.",
  DateCannotBeInThePast: "The date cannot be in the past.",
  ResponseDateBeforeRequestDate: "The expected response date must be after the request date.",
  RequestTypeInvalid: "Please select a valid request type.",
  RequestValueMustBePositive: "The request value must be greater than zero.",
  RequestValueTooLarge: "The request value is too large.",
  ExpectedRevenueCannotBeNegative: "The expected revenue cannot be negative.",
  ExpectedRevenueTooLarge: "The expected revenue is too large.",
  RequestDescriptionTooLong: "The description is too long.",
  MaxTwoDecimals: "Please use no more than two decimal places.",
  StatusInvalid: "Please select a valid status.",

  // Visits
  VisitNotFound: "The requested visit could not be found.",
  VisitForbidden: "You don't have permission to view this visit.",
  VisitTypeInvalid: "Please select a valid visit type.",
  CallTypeInvalid: "Please select a valid call type.",
  DayPeriodInvalid: "Please select a valid time of day.",
  VisitsDateRangeInvalid: "Please check the selected date range.",
  DuplicateProduct: "This product was already added to the visit.",
  ProductNotFound: "The selected product could not be found.",
  DuplicateGift: "This gift was already added to the visit.",
  GiftNotFound: "The selected gift could not be found.",
  VisitTooFar: "Your location is too far from the doctor to record this visit.",
  CommentTooLong: "The comment is too long.",

  // Administration
  CategoryDuplicateName: "A category with this name already exists.",
  ProductDuplicateName: "A product with this name already exists.",
  CityGovernorateNotFound: "Please select a valid governorate.",
  CategoryHasProducts: "This category still has products and cannot be deleted.",
  CityHasReferences: "This city is still in use and cannot be deleted.",
  GovernorateHasCities: "This governorate still has cities and cannot be deleted.",
  CityDuplicateName: "A city with this name already exists in the selected governorate.",
  GovernorateDuplicateName: "A governorate with this name already exists.",
  SpecialityDuplicateName: "A specialty with this name already exists.",
  AlreadyExists: "This item already exists. Please check the existing records.",
  CannotModifySystemRole: "System roles cannot be modified.",

  // Authentication and users
  "Auth.InvalidCredentials": "The email or password is incorrect.",
  "Auth.AccountLocked": "This account is temporarily locked. Please try again later.",
  "Auth.EmailNotConfirmed": "Please confirm your email address before signing in.",
  "Auth.UserInactive": "This account is not active. Please contact your administrator.",
  "Auth.InvalidTwoFactorCode": "The verification code is incorrect.",
  "Auth.InvalidRefreshToken": "Your session has expired. Please sign in again.",
  "Auth.RefreshTokenExpired": "Your session has expired. Please sign in again.",
  "Auth.UserNotFound": "We couldn't find this account. Please check the details and try again.",
  "Auth.EmailExists": "An account with this email already exists.",
  "Auth.UserNameExists": "This username is already in use.",
  "Auth.UserAlreadyExists": "An account with these details already exists.",
  "Auth.InvalidCurrentPassword": "The current password is incorrect.",
  "Auth.ChangePasswordFailed": "Unable to change your password. Please try again.",
  "Auth.ResetPasswordFailed": "Unable to reset your password. Please try again.",
  "Auth.RegisterFailed": "Unable to create the account. Please review the details and try again.",
  "Auth.EmailAlreadyConfirmed": "This email address is already confirmed.",
  "Auth.ExternalLoginFailed": "Unable to sign in with this external account. Please try again.",
  "Auth.InvalidToken": "This link is invalid or has expired. Please request a new one.",
  "Auth.TwoFactorAlreadyEnabled": "Two-factor authentication is already enabled.",
  MedRepProvisioningFailed: "The representative account could not be created. Please try again.",
  ManagerProvisioningFailed: "The manager account could not be created. Please try again.",
});

/** Stable codes that can be associated with a specific form field. */
export const BUSINESS_ERROR_FIELDS = Object.freeze({
  PhoneDuplicate: "phone",
  NameAccountDuplicate: "account",
  CategoryDuplicateName: "name",
  ProductDuplicateName: "name",
  CityDuplicateName: "name",
  GovernorateDuplicateName: "name",
  SpecialityDuplicateName: "name",
  CityGovernorateNotFound: "governorateId",
  SpecialtyNotExist: "specialty",
  RegionNotExist: "region",
  AlreadyAssigned: "contact",
  PlanReviewNoteRequired: "reason",
  PlanReviewNoteMinLength: "reason",
  PlanReviewNoteMaxLength: "reason",
  DoctorNotExist: "contact",
  ProductNotExist: "product",
  DateCannotBeInThePast: "date",
  ResponseDateBeforeRequestDate: "responseTime",
  RequestValueMustBePositive: "requestValue",
  RequestValueTooLarge: "requestValue",
  ExpectedRevenueCannotBeNegative: "expectedRevenue",
  ExpectedRevenueTooLarge: "expectedRevenue",
  RequestDescriptionTooLong: "description",
  MaxTwoDecimals: "requestValue",
  "Auth.InvalidCredentials": "password",
  "Auth.InvalidCurrentPassword": "currentPassword",
  "Auth.InvalidTwoFactorCode": "twoFactorCode",
  "Auth.EmailExists": "email",
  "Auth.UserNameExists": "userName",
});

/** Common backend property names mapped to the names used by our forms. */
export const FIELD_ALIASES = Object.freeze({
  nameeng: "name",
  nameenglish: "name",
  namear: "nameAr",
  accountname: "account",
  center: "account",
  specialtyid: "specialty",
  speciality: "specialty",
  specialityid: "specialty",
  regionid: "region",
  doctorid: "contact",
  doctor: "contact",
  productid: "product",
  requestvalue: "requestValue",
  expectedrevenue: "expectedRevenue",
  expectedresponsedate: "responseTime",
  previousrx: "previousRX",
  previousorders: "previousOrders",
  billreference: "billReference",
  cityid: "city",
  projectid: "project",
  managerid: "manager",
  currentpassword: "currentPassword",
  newpassword: "newPassword",
  confirmpassword: "confirmPassword",
  twfactorcode: "twoFactorCode",
  twofactorcode: "twoFactorCode",
  note: "reason",
  planid: "plan",
  request: "description",
  reason: "reason",
  rejectionreason: "reason",
  reviewnote: "reason",
  notes: "reason",
});

/** Error names whose `message` is authored by this application and safe to show. */
const TRUSTED_ERROR_NAMES = new Set([
  "AuthError",
  "DoctorRequestApiError",
  "UserFriendlyError",
]);

const GENERIC_TITLES = new Set([
  "bad request", "unauthorized", "forbidden", "not found", "conflict",
  "unprocessable entity", "validation failed", "internal server error",
  "an error occurred while processing your request.", "error", "faildtoadduser",
]);

/** ProblemDetails members that must never be mistaken for validation fields. */
const PROBLEM_DETAILS_KEYS = new Set([
  "type", "title", "status", "detail", "instance", "code", "errorcode",
  "traceid", "correlationid", "errors", "fielderrors", "message", "description",
  "error", "success", "value", "items", "totalcount", "pagenumber", "pagesize",
  "totalpages", "hasnextpage",
]);

const STATUS_MESSAGES = Object.freeze({
  400: GENERIC_MESSAGES.badRequest,
  401: GENERIC_MESSAGES.unauthorized,
  403: GENERIC_MESSAGES.forbidden,
  404: GENERIC_MESSAGES.notFound,
  409: GENERIC_MESSAGES.conflict,
  422: GENERIC_MESSAGES.validation,
  429: GENERIC_MESSAGES.tooManyRequests,
  500: GENERIC_MESSAGES.serverError,
  502: GENERIC_MESSAGES.serverError,
  503: GENERIC_MESSAGES.serverError,
  504: GENERIC_MESSAGES.timeout,
});

function normalizeCode(value) {
  if (typeof value !== "string") return "";
  const normalized = value.trim().replace(/[^a-z0-9]/gi, "").toLowerCase();
  return normalized && !GENERIC_TITLES.has(normalized) ? normalized : "";
}

function asPayload(error) {
  if (!error || typeof error !== "object") return null;
  const data = error.response?.data ?? error.data ?? error;
  // A raw string body is not a structured API error and must never be shown.
  return data && typeof data === "object" && !Array.isArray(data) ? data : null;
}

export function getErrorCode(error) {
  const payload = asPayload(error) ?? {};
  const candidates = [
    payload.code,
    payload.errorCode,
    payload.title,
    payload.error?.code,
    payload.errors?.code,
    error?.code,
  ];

  for (const candidate of candidates) {
    const code = normalizeCode(candidate);
    if (code) return code;
  }
  return "";
}

export function getErrorStatus(error) {
  const status = Number(error?.response?.status ?? error?.status ?? asPayload(error)?.status);
  return Number.isFinite(status) && status > 0 ? status : 0;
}

export function isTimeoutError(error) {
  if (getErrorStatus(error) === 408 || getErrorStatus(error) === 504) return true;
  const code = typeof error?.code === "string" ? error.code.toUpperCase() : "";
  return code === "ECONNABORTED" || code === "ETIMEDOUT" || code === "ERR_TIMEOUT";
}

export function isNetworkError(error) {
  if (error?.response) return false;
  const code = typeof error?.code === "string" ? error.code.toUpperCase() : "";
  return code === "ERR_NETWORK" || error?.message === "Network Error";
}

export function isCancelledError(error) {
  const code = typeof error?.code === "string" ? error.code.toUpperCase() : "";
  return code === "ERR_CANCELED" || code === "ECONNABORTED" && error?.response === undefined && !isTimeoutError(error);
}

/**
 * Rejects anything that looks like an exception, stack trace, URL, JSON blob,
 * non-English copy or a raw Axios message. Curated validation copy is allowed.
 */
export function isSafeUserMessage(value) {
  if (typeof value !== "string") return false;
  const text = value.trim();
  if (!text || text.length > 240) return false;
  if (/[^\x20-\x7E\u00A0-\u024F]/.test(text)) return false;
  if (/https?:\/\/|www\.|Bearer\s+\S+|eyJ[A-Za-z0-9_-]{10,}/i.test(text)) return false;
  if (/\b\w*exception\w*\b|\b(stack\s*trace|traceback|sqlstatement|unhandled)\b/i.test(text)) return false;
  // Stack frames ("at Namespace.Type.Method(...)") and source locations.
  if (/\bat\s+[A-Za-z_$][\w$.]*\s*\(/i.test(text)) return false;
  if (/\b[\w-]+\.(cs|js|jsx|ts|tsx|java|py|rb|php|go|cshtml)\b|:\s*line\s*\d+/i.test(text)) return false;
  if (/\b0x[0-9a-f]{6,}\b/i.test(text)) return false;
  // Internal permission names and dotted machine codes are not user copy.
  if (/\b[A-Z][\w]*\.[A-Z][\w.]*(?:\s+(?:permission|access))?\b/.test(text)) return false;
  if (/^\s*(request failed with status code|network error|axioserror|error:\s*\d{3})/i.test(text)) return false;
  if (/^\d{3}\b/.test(text)) return false;
  if (/[{}[\]]/.test(text)) return false;
  return true;
}

function safeMessage(value) {
  return isSafeUserMessage(value) ? value.trim() : null;
}

const NORMALIZED_BUSINESS_MESSAGES = new Map(
  Object.entries(BUSINESS_ERROR_MESSAGES).map(([code, message]) => [normalizeCode(code), message]),
);

const NORMALIZED_BUSINESS_FIELDS = new Map(
  Object.entries(BUSINESS_ERROR_FIELDS).map(([code, field]) => [normalizeCode(code), field]),
);

function businessMessageFor(code) {
  const normalized = normalizeCode(code);
  return normalized ? NORMALIZED_BUSINESS_MESSAGES.get(normalized) ?? null : null;
}

function backendDetail(payload, error) {
  if (!payload) return null;
  const candidates = [payload.detail, payload.message, payload.description, payload.error?.message];
  for (const candidate of candidates) {
    const message = safeMessage(candidate);
    if (message) return message;
  }
  if (TRUSTED_ERROR_NAMES.has(error?.name)) return safeMessage(error?.message);
  return null;
}

/**
 * Converts any failure into one professional English sentence.
 * The original error object is left untouched so internal handling is intact.
 */
export function getUserFriendlyError(error, options = {}) {
  if (isCancelledError(error)) return options.cancelledMessage ?? GENERIC_MESSAGES.cancelled;

  const payload = asPayload(error);
  const code = getErrorCode(error);
  const business = businessMessageFor(code);
  if (business) return business;

  const validation = getValidationErrors(error, options);
  if (validation.hasFieldErrors) return GENERIC_MESSAGES.validation;

  if (isTimeoutError(error)) return GENERIC_MESSAGES.timeout;
  if (isNetworkError(error)) return GENERIC_MESSAGES.network;

  // A short, plain-English message authored by our API is more useful than a
  // category fallback. Anything technical is rejected by `isSafeUserMessage`.
  const detail = backendDetail(payload, error);
  if (detail) return detail;

  const status = getErrorStatus(error);
  const statusMessage = STATUS_MESSAGES[status];
  if (statusMessage) return statusMessage;

  return options.fallback || GENERIC_MESSAGES.unknown;
}

function normalizeFieldName(key, fieldMap = {}) {
  const raw = String(key ?? "").trim();
  if (!raw) return "";
  const lower = raw.toLowerCase();
  if (Object.prototype.hasOwnProperty.call(fieldMap, lower)) return fieldMap[lower];
  if (Object.prototype.hasOwnProperty.call(fieldMap, raw)) return fieldMap[raw];
  if (Object.prototype.hasOwnProperty.call(FIELD_ALIASES, lower)) return FIELD_ALIASES[lower];
  return raw.charAt(0).toLowerCase() + raw.slice(1);
}

function collectFieldEntries(payload, error) {
  const entries = [];
  const sources = [payload?.errors, payload?.fieldErrors, error?.fieldErrors];

  // The API's global exception handler writes FluentValidation failures as
  // top-level ProblemDetails extensions (e.g. { "Reason": ["..."] }).
  if (payload && !Array.isArray(payload)) {
    for (const [key, value] of Object.entries(payload)) {
      if (PROBLEM_DETAILS_KEYS.has(key.toLowerCase())) continue;
      if (Array.isArray(value) && value.length > 0 && value.every((item) => typeof item === "string")) {
        entries.push([key, value]);
      }
    }
  }

  for (const source of sources) {
    if (!source) continue;
    if (Array.isArray(source)) {
      source.forEach((item) => {
        if (!item || typeof item !== "object") return;
        entries.push([item.field ?? item.propertyName ?? item.key ?? "", item.message ?? item.error ?? ""]);
      });
      continue;
    }
    if (typeof source !== "object") continue;
    for (const [key, value] of Object.entries(source)) {
      if (key === "code" || key === "title" || key === "status") continue;
      if (Array.isArray(value)) {
        value.forEach((message) => entries.push([key, message]));
      } else if (typeof value === "object" && value !== null) {
        entries.push([key, value.message ?? ""]);
      } else {
        entries.push([key, value]);
      }
    }
  }
  return entries;
}

/**
 * Extracts field-level validation errors without ever returning raw JSON to
 * the UI. `fields` contains one safe message per form field; `fieldMessages`
 * keeps every message for forms that render a full list.
 */
export function getValidationErrors(error, options = {}) {
  const payload = asPayload(error);
  const code = getErrorCode(error);
  const fieldMap = options.fieldMap ?? {};
  const fields = {};
  const fieldMessages = {};
  const generalMessages = [];

  for (const [rawKey, rawMessage] of collectFieldEntries(payload, error)) {
    const message = safeMessage(
      Array.isArray(rawMessage) ? rawMessage[0] : typeof rawMessage === "string" ? rawMessage : rawMessage?.message,
    );
    if (!message) continue;

    const field = normalizeFieldName(rawKey, fieldMap);
    if (field) {
      if (!fields[field]) fields[field] = message;
      if (!fieldMessages[field]) fieldMessages[field] = [];
      if (!fieldMessages[field].includes(message)) fieldMessages[field].push(message);
    } else {
      generalMessages.push(message);
    }
  }

  const codedField = NORMALIZED_BUSINESS_FIELDS.get(normalizeCode(code));
  if (codedField && !fields[codedField]) {
    const message = businessMessageFor(code);
    if (message) {
      fields[codedField] = message;
      fieldMessages[codedField] = [message];
    }
  }

  const hasFieldErrors = Object.keys(fields).length > 0;
  const generalMessage = generalMessages[0] || (hasFieldErrors ? null : businessMessageFor(code) || null);

  return { fields, fieldMessages, generalMessage, hasFieldErrors, code, status: getErrorStatus(error) };
}

/** Convenience wrapper for callers that only need field errors. */
export function getFieldErrors(error, options = {}) {
  return getValidationErrors(error, options).fields;
}

export default getUserFriendlyError;
