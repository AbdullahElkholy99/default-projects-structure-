import { useCallback, useEffect, useRef, useState } from "react";
import { useLocation } from "react-router-dom";
import {
  AlertCircle,
  CheckCircle2,
  Eye,
  EyeOff,
  Loader2,
  Lock,
  Mail,
  Phone,
  Save,
  User,
} from "lucide-react";
import { useAuth } from "../context/useAuth";
import {
  profileService,
  resolveProfileImageUrl,
} from "../services/profileService";
import { getFieldErrors, getUserFriendlyError } from "../utils/apiErrors";
import ConfirmModal from "../components/common/ConfirmModal";
import "./profile.css";

const EMPTY_MESSAGE = { type: "", text: "" };
const PHONE_PATTERN = /^[+()\d\s-]{7,20}$/;
const MAX_IMAGE_BYTES = 5 * 1024 * 1024;
const ALLOWED_IMAGE_TYPES = [
  "image/jpeg",
  "image/jpg",
  "image/png",
  "image/webp",
];
const IMAGE_REQUIREMENTS =
  "JPEG, JPG, PNG, or WEBP images up to 5 MB.";

const EMPTY_PASSWORD_FORM = {
  currentPassword: "",
  newPassword: "",
  confirmPassword: "",
};

export default function Profile() {
  const { accessToken, loading: authLoading, refreshSession } = useAuth();
  const { hash } = useLocation();

  const [profile, setProfile] = useState(null);
  const [loadingProfile, setLoadingProfile] = useState(true);
  const [profileLoadError, setProfileLoadError] = useState("");

  const [busyAction, setBusyAction] = useState("");
  const [confirmRemoveOpen, setConfirmRemoveOpen] = useState(false);

  const [selectedFile, setSelectedFile] = useState(null);
  const [previewUrl, setPreviewUrl] = useState("");
  const [photoError, setPhotoError] = useState("");
  const [photoMessage, setPhotoMessage] = useState(EMPTY_MESSAGE);

  const [phoneNumber, setPhoneNumber] = useState("");
  const [phoneError, setPhoneError] = useState("");
  const [savingProfile, setSavingProfile] = useState(false);
  const [profileMessage, setProfileMessage] = useState(EMPTY_MESSAGE);

  const [passwordForm, setPasswordForm] = useState(EMPTY_PASSWORD_FORM);
  const [passwordErrors, setPasswordErrors] = useState({});
  const [changingPassword, setChangingPassword] = useState(false);
  const [passwordMessage, setPasswordMessage] = useState(EMPTY_MESSAGE);
  const [showPasswords, setShowPasswords] = useState({
    currentPassword: false,
    newPassword: false,
    confirmPassword: false,
  });

  const fileInputRef = useRef(null);
  const previewUrlRef = useRef("");

  const isBusy = Boolean(busyAction);
  const currentProfile = profile ?? {};
  const roles = Array.isArray(currentProfile.roles)
    ? currentProfile.roles
    : [];
  const fullName = [currentProfile.firstName, currentProfile.lastName]
    .filter(Boolean)
    .join(" ")
    .trim();
  const displayName = fullName || currentProfile.userName || "User";
  const imageSrc = resolveProfileImageUrl(currentProfile.profileImageUrl);
  const hasPhoto = Boolean(imageSrc);
  const initials = getInitials(displayName);

  const fetchProfile = useCallback(async ({ silent = false } = {}) => {
    if (!silent) setLoadingProfile(true);

    try {
      const result = await profileService.getMyProfile();
      setProfile(result ?? {});
      setProfileLoadError("");
    } catch (error) {
      setProfileLoadError(
        getUserFriendlyError(error, {
          fallback: "Unable to load your account details. Please try again.",
        }),
      );
    } finally {
      if (!silent) setLoadingProfile(false);
    }
  }, []);

  // Deep links from the avatar menu target real sections of this page.
  useEffect(() => {
    if (!hash || authLoading || loadingProfile) return;

    let targetId = hash.slice(1);
    try {
      targetId = decodeURIComponent(targetId);
    } catch {
      // Keep the raw hash when it is not valid URI-encoded text.
    }

    document
      .getElementById(targetId)
      ?.scrollIntoView?.({ behavior: "smooth", block: "start" });
  }, [hash, authLoading, loadingProfile]);

  useEffect(() => {
    if (authLoading) return;
    if (accessToken) fetchProfile();
    else setLoadingProfile(false);
  }, [authLoading, accessToken, fetchProfile]);

  // Keep the editable field in sync with whatever the API returned.
  useEffect(() => {
    setPhoneNumber(currentProfile.phoneNumber ?? "");
    setPhoneError("");
  }, [currentProfile.phoneNumber]);

  useEffect(
    () => () => {
      if (previewUrlRef.current) {
        URL.revokeObjectURL(previewUrlRef.current);
      }
    },
    [],
  );

  function releasePreview() {
    if (previewUrlRef.current) {
      URL.revokeObjectURL(previewUrlRef.current);
      previewUrlRef.current = "";
    }
    setPreviewUrl("");
  }

  function resetFileInput() {
    if (fileInputRef.current) fileInputRef.current.value = "";
  }

  function validateImageFile(file) {
    if (!ALLOWED_IMAGE_TYPES.includes(file.type)) {
      return "Choose a JPEG, JPG, PNG, or WEBP image.";
    }

    if (file.size > MAX_IMAGE_BYTES) {
      return "The image is larger than 5 MB. Choose a smaller file.";
    }

    return "";
  }

  function handleFileChange(event) {
    const file = event.target.files?.[0];
    if (!file) return;

    releasePreview();
    setSelectedFile(null);
    setPhotoError("");
    setPhotoMessage(EMPTY_MESSAGE);

    const validationError = validateImageFile(file);
    if (validationError) {
      setPhotoError(validationError);
      event.target.value = "";
      return;
    }

    const objectUrl = URL.createObjectURL(file);
    previewUrlRef.current = objectUrl;
    setPreviewUrl(objectUrl);
    setSelectedFile(file);
  }

  function cancelPhotoSelection() {
    releasePreview();
    setSelectedFile(null);
    setPhotoError("");
    setPhotoMessage(EMPTY_MESSAGE);
    resetFileInput();
  }

  async function refreshProfileAndSession() {
    let sessionIssue = "";

    try {
      await refreshSession();
    } catch {
      sessionIssue =
        "The photo was updated, but your session could not be refreshed. Please sign in again.";
    }

    await fetchProfile({ silent: true });
    return sessionIssue;
  }

  async function handleUploadPhoto() {
    if (!selectedFile || isBusy) return;

    const fileToUpload = selectedFile;
    setBusyAction("upload");
    setPhotoError("");
    setPhotoMessage(EMPTY_MESSAGE);

    try {
      const result = await profileService.uploadProfileImage(fileToUpload);
      const sessionIssue = await refreshProfileAndSession();
      const uploadedPath = result?.profileImageUrl ?? "";

      releasePreview();
      setSelectedFile(null);
      resetFileInput();
      setProfile((previous) => ({
        ...(previous ?? {}),
        profileImageUrl: uploadedPath,
      }));
      setPhotoMessage({
        type: sessionIssue ? "error" : "success",
        text: sessionIssue || "Profile photo updated.",
      });
    } catch (error) {
      setPhotoMessage({
        type: "error",
        text: getUserFriendlyError(error, {
          fallback: "Unable to upload the profile photo. Please try again.",
        }),
      });
    } finally {
      setBusyAction("");
    }
  }

  async function handleRemovePhoto() {
    if (!hasPhoto || isBusy) return;

    setConfirmRemoveOpen(false);
    setBusyAction("remove");
    setPhotoError("");
    setPhotoMessage(EMPTY_MESSAGE);

    try {
      await profileService.removeProfileImage();
      const sessionIssue = await refreshProfileAndSession();

      releasePreview();
      setSelectedFile(null);
      resetFileInput();
      setProfile((previous) => ({
        ...(previous ?? {}),
        profileImageUrl: "",
      }));
      setPhotoMessage({
        type: sessionIssue ? "error" : "success",
        text: sessionIssue || "Profile photo removed.",
      });
    } catch (error) {
      setPhotoMessage({
        type: "error",
        text: getUserFriendlyError(error, {
          fallback: "Unable to remove the profile photo. Please try again.",
        }),
      });
    } finally {
      setBusyAction("");
    }
  }

  function validatePhone(value) {
    const trimmed = value.trim();
    if (!trimmed) return "";
    if (!PHONE_PATTERN.test(trimmed)) {
      return "Enter a valid phone number (at least 7 digits).";
    }
    return "";
  }

  const phoneDirty =
    phoneNumber.trim() !== (currentProfile.phoneNumber ?? "").trim();
  const canSaveProfile =
    phoneDirty &&
    !validatePhone(phoneNumber) &&
    Boolean(accessToken) &&
    !savingProfile &&
    !isBusy;

  function handlePhoneChange(event) {
    const value = event.target.value;
    setPhoneNumber(value);
    setPhoneError(validatePhone(value));
    setProfileMessage(EMPTY_MESSAGE);
  }

  function cancelPhoneChanges() {
    setPhoneNumber(currentProfile.phoneNumber ?? "");
    setPhoneError("");
    setProfileMessage(EMPTY_MESSAGE);
  }

  async function handleSaveProfile(event) {
    event.preventDefault();

    const value = phoneNumber.trim();
    const validationError = validatePhone(value);

    setPhoneError(validationError);
    setProfileMessage(EMPTY_MESSAGE);

    if (validationError || !phoneDirty) return;

    try {
      setSavingProfile(true);

      await profileService.updateProfile({
        firstName: currentProfile.firstName ?? "",
        lastName: currentProfile.lastName ?? "",
        phoneNumber: value || null,
      });

      setProfile((previous) => ({
        ...(previous ?? {}),
        phoneNumber: value || null,
      }));
      setProfileMessage({
        type: "success",
        text: "Account details saved successfully.",
      });
    } catch (error) {
      const serverErrors = getFieldErrors(error, {
        fieldMap: { phone: "phoneNumber" },
      });
      setPhoneError(
        serverErrors.phoneNumber ||
          getUserFriendlyError(error, {
            fallback: "Unable to save your account details. Please try again.",
          }),
      );
      setProfileMessage({
        type: "error",
        text: getUserFriendlyError(error, {
          fallback: "Unable to save your account details. Please try again.",
        }),
      });
    } finally {
      setSavingProfile(false);
    }
  }

  function handlePasswordChange(event) {
    const { name, value } = event.target;

    setPasswordForm((previous) => ({ ...previous, [name]: value }));
    setPasswordErrors((previous) => ({ ...previous, [name]: "" }));
    setPasswordMessage(EMPTY_MESSAGE);
  }

  const isPasswordFormValid =
    Object.keys(validatePasswordForm(passwordForm)).length === 0;
  const canChangePassword =
    isPasswordFormValid &&
    Boolean(accessToken) &&
    !changingPassword &&
    !isBusy;

  async function handlePasswordSubmit(event) {
    event.preventDefault();

    const nextErrors = validatePasswordForm(passwordForm);
    setPasswordErrors(nextErrors);
    setPasswordMessage(EMPTY_MESSAGE);

    if (Object.keys(nextErrors).length > 0) return;

    try {
      setChangingPassword(true);

      await profileService.changePassword({
        currentPassword: passwordForm.currentPassword,
        newPassword: passwordForm.newPassword,
        confirmPassword: passwordForm.confirmPassword,
      });

      setPasswordForm(EMPTY_PASSWORD_FORM);
      setPasswordErrors({});
      setShowPasswords({
        currentPassword: false,
        newPassword: false,
        confirmPassword: false,
      });
      setPasswordMessage({
        type: "success",
        text: "Password changed successfully.",
      });
    } catch (error) {
      const serverErrors = getFieldErrors(error);
      setPasswordErrors((previous) => ({ ...previous, ...serverErrors }));
      setPasswordMessage({
        type: "error",
        text: getUserFriendlyError(error, {
          fallback: "Unable to change your password. Please try again.",
        }),
      });
    } finally {
      setChangingPassword(false);
    }
  }

  if (authLoading || loadingProfile) {
    return (
      <div dir="ltr" className="ui-page profile-page">
        <header className="ui-page-header">
          <div>
            <h1 className="ui-page-title">My Profile</h1>
            <p className="ui-page-description">
              Manage your account details and security settings.
            </p>
          </div>
        </header>
        <div className="ui-panel ui-empty" role="status">
          Loading profile...
        </div>
      </div>
    );
  }

  return (
    <div dir="ltr" className="ui-page profile-page">
      <header className="ui-page-header">
        <div>
          <h1 className="ui-page-title">My Profile</h1>
          <p className="ui-page-description">
            Manage your account details and security settings.
          </p>
        </div>
      </header>

      <InlineMessage message={{ type: "error", text: profileLoadError }} />

      <div className="profile-grid">
        <section
          className="ui-panel profile-overview"
          aria-labelledby="profile-overview-title"
        >
          <div className="ui-panel-head">
            <h2 id="profile-overview-title" className="ui-panel-title">
              Profile Overview
            </h2>
            <div className="profile-status-list">
              {typeof currentProfile.emailConfirmed === "boolean" && (
                <span
                  className={`ui-badge ${
                    currentProfile.emailConfirmed
                      ? "ui-badge--success"
                      : "ui-badge--neutral"
                  }`}
                >
                  {currentProfile.emailConfirmed
                    ? "Email confirmed"
                    : "Email not confirmed"}
                </span>
              )}
              <span
                className={`ui-badge ${
                  currentProfile.twoFactorEnabled
                    ? "ui-badge--success"
                    : "ui-badge--neutral"
                }`}
              >
                {currentProfile.twoFactorEnabled
                  ? "Two-factor: Enabled"
                  : "Two-factor: Not enabled"}
              </span>
            </div>
          </div>

          <div className="ui-panel-body profile-overview-body">
            <div className="profile-avatar" aria-hidden={!hasPhoto}>
              {hasPhoto ? (
                <img src={imageSrc} alt={`${displayName}'s profile photo`} />
              ) : (
                <span className="profile-avatar-fallback">{initials}</span>
              )}
            </div>

            <div className="profile-identity">
              <h3 className="profile-name">{displayName}</h3>
              <p className="profile-handle">
                {currentProfile.userName || "Not available"}
              </p>
              <p className="profile-email">
                {currentProfile.email || "Not available"}
              </p>
              <div className="profile-role-list">
                {roles.length > 0 ? (
                  roles.map((role) => (
                    <span className="ui-badge ui-badge--neutral" key={role}>
                      {role}
                    </span>
                  ))
                ) : (
                  <span className="profile-empty">Not available</span>
                )}
              </div>
            </div>

            <div className="profile-photo-actions">
              <input
                ref={fileInputRef}
                id="profile-photo-input"
                className="profile-file-input"
                type="file"
                accept="image/jpeg,image/jpg,image/png,image/webp"
                onChange={handleFileChange}
                disabled={isBusy}
                tabIndex={-1}
                aria-hidden="true"
              />
              <button
                type="button"
                className="ui-btn ui-btn--secondary ui-btn--sm"
                onClick={() => fileInputRef.current?.click()}
                disabled={isBusy}
                aria-describedby="profile-image-requirements"
              >
                {hasPhoto ? "Change Photo" : "Upload Photo"}
              </button>
              {hasPhoto && (
                <button
                  type="button"
                  className="ui-btn ui-btn--secondary ui-btn--sm"
                  onClick={() => setConfirmRemoveOpen(true)}
                  disabled={isBusy}
                >
                  Remove Photo
                </button>
              )}
              <p id="profile-image-requirements" className="profile-hint">
                {IMAGE_REQUIREMENTS}
              </p>
            </div>
          </div>

          {(photoError || photoMessage.text) && (
            <div className="profile-photo-feedback">
              {photoError && (
                <p className="profile-field-error" role="alert">
                  {photoError}
                </p>
              )}
              <InlineMessage message={photoMessage} />
            </div>
          )}

          {selectedFile && previewUrl && (
            <div className="profile-photo-selection">
              <img
                className="profile-photo-preview"
                src={previewUrl}
                alt="Selected profile photo preview"
              />
              <div className="profile-selection-details">
                <p className="profile-selection-name">{selectedFile.name}</p>
                <p className="profile-hint">{IMAGE_REQUIREMENTS}</p>
              </div>
              <div className="profile-selection-actions">
                <button
                  type="button"
                  className="ui-btn ui-btn--primary ui-btn--sm"
                  onClick={handleUploadPhoto}
                  disabled={isBusy}
                  aria-label="Save profile photo"
                >
                  {busyAction === "upload" ? (
                    <>
                      <Loader2 size={16} aria-hidden="true" />
                      Uploading...
                    </>
                  ) : (
                    "Save Changes"
                  )}
                </button>
                <button
                  type="button"
                  className="ui-btn ui-btn--secondary ui-btn--sm"
                  onClick={cancelPhotoSelection}
                  disabled={isBusy}
                >
                  Cancel
                </button>
              </div>
            </div>
          )}
        </section>

        <section
          id="account-settings"
          className="ui-panel"
          aria-labelledby="account-settings-title"
        >
          <div className="ui-panel-head">
            <h2 id="account-settings-title" className="ui-panel-title">
              Account Information
            </h2>
          </div>

          <div className="ui-panel-body">
            <div className="profile-info-grid">
              <InfoItem icon={<User size={17} />} label="Full Name">
                {fullName || currentProfile.userName || "Not available"}
              </InfoItem>
              <InfoItem icon={<User size={17} />} label="Username">
                {currentProfile.userName}
              </InfoItem>
              <InfoItem icon={<Mail size={17} />} label="Email Address">
                {currentProfile.email}
              </InfoItem>
              <InfoItem icon={<Phone size={17} />} label="Phone Number">
                {currentProfile.phoneNumber || "Not available"}
              </InfoItem>
              <InfoItem icon={<User size={17} />} label="Roles">
                {roles.length > 0 ? roles.join(", ") : "Not available"}
              </InfoItem>
              <InfoItem icon={<Lock size={17} />} label="Two-Factor Authentication">
                {currentProfile.twoFactorEnabled ? "Enabled" : "Not enabled"}
              </InfoItem>
            </div>

            <form className="profile-form" onSubmit={handleSaveProfile} noValidate>
              <div className="ui-field">
                <label className="ui-label" htmlFor="profile-phone">
                  Phone Number
                </label>
                <input
                  id="profile-phone"
                  name="phoneNumber"
                  className={`ui-control${phoneError ? " ui-control--invalid" : ""}`}
                  type="tel"
                  dir="ltr"
                  inputMode="tel"
                  autoComplete="tel"
                  value={phoneNumber}
                  onChange={handlePhoneChange}
                  placeholder="+20 100 000 0000"
                  aria-invalid={Boolean(phoneError)}
                  aria-describedby={`profile-phone-hint${
                    phoneError ? " profile-phone-error" : ""
                  }`}
                  disabled={savingProfile || isBusy}
                />
                {phoneError && (
                  <p id="profile-phone-error" className="profile-field-error" role="alert">
                    {phoneError}
                  </p>
                )}
                <p id="profile-phone-hint" className="profile-hint">
                  Other account details are read-only.
                </p>
              </div>

              <InlineMessage message={profileMessage} />

              <div className="profile-form-actions">
                <button
                  type="submit"
                  className="ui-btn ui-btn--primary"
                  aria-label="Save account details"
                  disabled={!canSaveProfile}
                >
                  {savingProfile ? (
                    <>
                      <Loader2 size={16} aria-hidden="true" />
                      Saving...
                    </>
                  ) : (
                    <>
                      <Save size={16} aria-hidden="true" />
                      Save Changes
                    </>
                  )}
                </button>
                <button
                  type="button"
                  className="ui-btn ui-btn--secondary"
                  onClick={cancelPhoneChanges}
                  disabled={!phoneDirty || savingProfile || isBusy}
                >
                  Cancel
                </button>
              </div>
            </form>
          </div>
        </section>

        <section
          id="change-password"
          className="ui-panel"
          aria-labelledby="change-password-title"
        >
          <div className="ui-panel-head">
            <h2 id="change-password-title" className="ui-panel-title">
              Change Password
            </h2>
          </div>

          <form className="ui-panel-body profile-form" onSubmit={handlePasswordSubmit} noValidate>
            <PasswordField
              id="current-password"
              label="Current Password"
              name="currentPassword"
              value={passwordForm.currentPassword}
              onChange={handlePasswordChange}
              show={showPasswords.currentPassword}
              onToggle={() =>
                setShowPasswords((previous) => ({
                  ...previous,
                  currentPassword: !previous.currentPassword,
                }))
              }
              error={passwordErrors.currentPassword}
              autoComplete="current-password"
              disabled={changingPassword || isBusy}
            />

            <PasswordField
              id="new-password"
              label="New Password"
              name="newPassword"
              value={passwordForm.newPassword}
              onChange={handlePasswordChange}
              show={showPasswords.newPassword}
              onToggle={() =>
                setShowPasswords((previous) => ({
                  ...previous,
                  newPassword: !previous.newPassword,
                }))
              }
              error={passwordErrors.newPassword}
              autoComplete="new-password"
              describedBy="profile-password-requirements"
              disabled={changingPassword || isBusy}
            />

            <PasswordField
              id="confirm-password"
              label="Confirm New Password"
              name="confirmPassword"
              value={passwordForm.confirmPassword}
              onChange={handlePasswordChange}
              show={showPasswords.confirmPassword}
              onToggle={() =>
                setShowPasswords((previous) => ({
                  ...previous,
                  confirmPassword: !previous.confirmPassword,
                }))
              }
              error={passwordErrors.confirmPassword}
              autoComplete="new-password"
              disabled={changingPassword || isBusy}
            />

            <div
              id="profile-password-requirements"
              className="profile-password-requirements"
            >
              <p className="profile-requirements-title">Password requirements</p>
              <ul>
                <li>At least 8 characters</li>
                <li>One uppercase letter</li>
                <li>One lowercase letter</li>
                <li>One digit</li>
                <li>Different from your current password</li>
                <li>Confirmation must match</li>
              </ul>
            </div>

            <InlineMessage message={passwordMessage} />

            <button
              type="submit"
              className="ui-btn ui-btn--primary profile-submit"
              aria-label="Change password"
              disabled={!canChangePassword}
            >
              {changingPassword ? (
                <>
                  <Loader2 size={16} aria-hidden="true" />
                  Saving...
                </>
              ) : (
                <>
                  <Lock size={16} aria-hidden="true" />
                  Change Password
                </>
              )}
            </button>
          </form>
        </section>
      </div>

      <ConfirmModal
        isOpen={confirmRemoveOpen}
        onClose={() => {
          if (!isBusy) setConfirmRemoveOpen(false);
        }}
        onConfirm={handleRemovePhoto}
        title="Remove profile photo?"
        message="This will remove your current profile photo. You can upload a new one at any time."
        confirmText="Remove Photo"
        cancelText="Cancel"
        loading={busyAction === "remove"}
      />
    </div>
  );
}

function validatePasswordForm(form) {
  const errors = {};

  if (!form.currentPassword.trim()) {
    errors.currentPassword = "Current password is required.";
  }

  if (!form.newPassword.trim()) {
    errors.newPassword = "New password is required.";
  } else if (form.newPassword.length < 8) {
    errors.newPassword = "Password must be at least 8 characters.";
  } else if (!/[A-Z]/.test(form.newPassword)) {
    errors.newPassword = "Password must include an uppercase letter.";
  } else if (!/[a-z]/.test(form.newPassword)) {
    errors.newPassword = "Password must include a lowercase letter.";
  } else if (!/\d/.test(form.newPassword)) {
    errors.newPassword = "Password must include a digit.";
  } else if (form.currentPassword && form.newPassword === form.currentPassword) {
    errors.newPassword =
      "New password must be different from the current password.";
  }

  if (!form.confirmPassword.trim()) {
    errors.confirmPassword = "Confirm New Password is required.";
  } else if (form.confirmPassword !== form.newPassword) {
    errors.confirmPassword = "Passwords do not match.";
  }

  return errors;
}

function getInitials(name) {
  const parts = String(name || "User")
    .trim()
    .split(/\s+/)
    .filter(Boolean);

  if (parts.length === 0) return "U";
  if (parts.length === 1) return parts[0].slice(0, 2).toUpperCase();

  return `${parts[0][0]}${parts[parts.length - 1][0]}`.toUpperCase();
}

function InfoItem({ icon, label, children }) {
  return (
    <div className="profile-info-item">
      <div className="profile-info-label">
        {icon}
        <span className="ui-label">{label}</span>
      </div>
      <div className="profile-info-value">{children || "Not available"}</div>
    </div>
  );
}

function PasswordField({
  id,
  label,
  name,
  value,
  onChange,
  show,
  onToggle,
  error,
  autoComplete,
  describedBy,
  disabled,
}) {
  const errorId = `${id}-error`;
  const describedByValue = [describedBy, error ? errorId : ""]
    .filter(Boolean)
    .join(" ");

  return (
    <div className="profile-password-field">
      <label className="ui-label" htmlFor={id}>
        {label}
      </label>
      <div className="profile-password-control">
        <input
          id={id}
          name={name}
          className={`ui-control${error ? " ui-control--invalid" : ""}`}
          type={show ? "text" : "password"}
          value={value}
          onChange={onChange}
          autoComplete={autoComplete}
          aria-invalid={Boolean(error)}
          aria-describedby={describedByValue || undefined}
          disabled={disabled}
        />
        <button
          type="button"
          className="profile-password-toggle"
          onClick={onToggle}
          disabled={disabled}
          aria-label={`${show ? "Hide" : "Show"} ${label}`}
        >
          {show ? (
            <EyeOff size={18} aria-hidden="true" />
          ) : (
            <Eye size={18} aria-hidden="true" />
          )}
        </button>
      </div>
      {error && (
        <p id={errorId} className="profile-field-error" role="alert">
          {error}
        </p>
      )}
    </div>
  );
}

function InlineMessage({ message }) {
  if (!message?.text) return null;

  const isError = message.type === "error";
  return (
    <div
      className={`profile-message ${
        isError ? "profile-message--error" : "profile-message--success"
      }`}
      role={isError ? "alert" : "status"}
    >
      {isError ? (
        <AlertCircle size={18} aria-hidden="true" />
      ) : (
        <CheckCircle2 size={18} aria-hidden="true" />
      )}
      <span>{message.text}</span>
    </div>
  );
}
