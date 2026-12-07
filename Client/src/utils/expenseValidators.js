/**
 * Client-side validators mirroring backend expense rules.
 * Backend remains the source of truth.
 */

export const requiredIfEmpty = (value) =>
  value === "" || value == null ? { valid: false, message: "This field is required." } : { valid: true, message: "" };

export const amountValidator = (value) => {
  if (value === "" || value == null) return { valid: false, message: "Amount is required." };
  const num = Number(value);
  if (!Number.isFinite(num)) return { valid: false, message: "Enter a valid amount." };
  if (num <= 0) return { valid: false, message: "Amount must be greater than 0." };
  const str = String(value).trim();
  if (!/^\d+(\.\d{1,2})?$/.test(str)) return { valid: false, message: "Amount must have at most 2 decimal places." };
  return { valid: true, message: "" };
};

export const descriptionValidator = (value) => {
  if (value == null || value === "") return { valid: true, message: "" };
  return String(value).length <= 1000
    ? { valid: true, message: "" }
    : { valid: false, message: "Description must be 1000 characters or fewer." };
};

export const billReferenceValidator = (value) => {
  if (value == null || value === "") return { valid: true, message: "" };
  return String(value).length <= 100
    ? { valid: true, message: "" }
    : { valid: false, message: "Bill reference must be 100 characters or fewer." };
};

export const dateValidator = (value) => {
  if (!value) return { valid: false, message: "Date is required." };
  const d = new Date(value);
  if (Number.isNaN(d.getTime())) return { valid: false, message: "Enter a valid date." };
  return { valid: true, message: "" };
};

export const typeValidator = (value) => {
  if (value == null || value === "") return { valid: false, message: "Type is required." };
  return { valid: true, message: "" };
};

export const cityValidator = (value) => {
  if (!value) return { valid: false, message: "City is required." };
  return { valid: true, message: "" };
};

export const projectValidator = (value) => {
  if (!value) return { valid: false, message: "Project is required." };
  return { valid: true, message: "" };
};

export const managerValidator = (value, required = false) => {
  if (!required) return { valid: true, message: "" };
  if (!value) return { valid: false, message: "Please select a manager to review this expense." };
  return { valid: true, message: "" };
};

export function validateExpenseForm(values, options = {}) {
  const { requireManager = false } = options;
  const errors = {};
  const checks = {
    date: dateValidator(values.date),
    type: typeValidator(values.type),
    amount: amountValidator(values.amount),
    cityId: cityValidator(values.cityId),
    projectId: projectValidator(values.projectId),
    description: descriptionValidator(values.description),
    billReference: billReferenceValidator(values.billReference),
  };
  if (requireManager) {
    checks.managerId = managerValidator(values.managerId, true);
  }

  for (const [key, result] of Object.entries(checks)) {
    if (!result.valid) errors[key] = result.message;
  }

  return errors;
}
