import {
  AlertCircle,
  ArrowRight,
  Eye,
  EyeOff,
  Loader2,
  Lock,
  Mail,
  ShieldCheck,
} from "lucide-react";
import { useEffect, useRef, useState } from "react";
import toast from "react-hot-toast";
import { useLocation, useNavigate } from "react-router-dom";
import { useAuth } from "../../../context/useAuth";
import { getUserFriendlyError } from "../../../utils/apiErrors";
import { LOGIN_COPY } from "./loginConstants";

const EMAIL_RE = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;
const MIN_PASSWORD_LENGTH = 6;

function validate({ email, password }) {
  const errors = {};
  const trimmedEmail = email.trim();

  if (!trimmedEmail) {
    errors.email = "Email is required.";
  } else if (!EMAIL_RE.test(trimmedEmail)) {
    errors.email = "Enter a valid email address.";
  }

  if (!password) {
    errors.password = "Password is required.";
  } else if (password.length < MIN_PASSWORD_LENGTH) {
    errors.password = `Password must be at least ${MIN_PASSWORD_LENGTH} characters.`;
  }

  return errors;
}

export default function LoginForm() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [remember, setRemember] = useState(false);
  const [errors, setErrors] = useState({ email: "", password: "" });
  const [loading, setLoading] = useState(false);
  const [shake, setShake] = useState(false);

  // The API answers `requiresTwoFactor` instead of issuing tokens for accounts
  // protected by an authenticator app; the form then reveals a code field.
  const [twoFactorRequired, setTwoFactorRequired] = useState(false);
  const [twoFactorCode, setTwoFactorCode] = useState("");

  const emailRef = useRef(null);
  const passwordRef = useRef(null);
  const twoFactorRef = useRef(null);

  const navigate = useNavigate();
  const location = useLocation();
  const { login } = useAuth();

  useEffect(() => {
    if (twoFactorRequired) {
      twoFactorRef.current?.focus();
    }
  }, [twoFactorRequired]);

  function handleEmailChange(event) {
    setEmail(event.target.value);
    if (errors.email) {
      setErrors((current) => ({ ...current, email: "" }));
    }
  }

  function handlePasswordChange(event) {
    setPassword(event.target.value);
    if (errors.password) {
      setErrors((current) => ({ ...current, password: "" }));
    }
  }

  async function handleSubmit(event) {
    event.preventDefault();

    const nextErrors = validate({ email, password });
    setErrors(nextErrors);

    if (nextErrors.email || nextErrors.password) {
      setShake(true);
      if (nextErrors.email) {
        emailRef.current?.focus();
      } else {
        passwordRef.current?.focus();
      }
      return;
    }

    setLoading(true);

    try {
      const result = await login(email.trim(), password, {
        rememberMe: remember,
        twoFactorCode: twoFactorCode.trim() || null,
      });

      // 2FA step: no tokens yet, ask for the authenticator code.
      if (result?.requiresTwoFactor) {
        setTwoFactorRequired(true);
        toast(LOGIN_COPY.twoFactorHint);
        return;
      }

      // The API issues the short `role` claim (e.g., SuperAdmin | Admin | User).
      toast.success("Signed in successfully.");
      const from = location.state?.from;
      let storedReturnTo = null;
      try {
        storedReturnTo = sessionStorage.getItem("mrt.returnTo");
        if (storedReturnTo) sessionStorage.removeItem("mrt.returnTo");
      } catch {
        storedReturnTo = null;
      }
      const target =
        typeof location.state?.returnTo === "string"
          ? location.state.returnTo
          : from && typeof from === "object"
            ? `${from.pathname || "/dashboard"}${from.search || ""}${from.hash || ""}`
            : storedReturnTo || "/dashboard";
      navigate(target || "/dashboard", { replace: true });
    } catch (error) {
      setShake(true);
      toast.error(
        getUserFriendlyError(error, {
          fallback: "Unable to sign in. Please try again.",
        }),
      );
    } finally {
      setLoading(false);
    }
  }

  return (
    <section className="flex flex-col justify-center px-6 py-8 sm:px-[30px] md:py-7">
      <div className="mx-auto w-full max-w-[400px]">
        <h1 className="m-0 text-[22px] font-semibold leading-tight text-text-main">
          {LOGIN_COPY.welcome}
        </h1>
        <p className="mb-[22px] mt-1 text-sm leading-5 text-text-muted">
          {LOGIN_COPY.welcomeSubtext}
        </p>

        <form
          onSubmit={handleSubmit}
          onAnimationEnd={() => setShake(false)}
          noValidate
          aria-busy={loading}
          className={shake ? "shake-anim" : undefined}
        >
          <div className="mb-3.5">
            <label
              htmlFor="login-email"
              className="mb-1.5 block text-[13px] font-medium text-text-main"
            >
              {LOGIN_COPY.emailLabel}
            </label>
            <div className="relative">
              <Mail
                size={18}
                aria-hidden="true"
                className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-text-muted"
              />
              <input
                ref={emailRef}
                id="login-email"
                name="email"
                type="email"
                inputMode="email"
                autoComplete="email"
                autoCapitalize="none"
                spellCheck={false}
                value={email}
                onChange={handleEmailChange}
                placeholder={LOGIN_COPY.emailPlaceholder}
                aria-invalid={Boolean(errors.email)}
                aria-describedby={
                  errors.email ? "login-email-error" : undefined
                }
                className={`login-field h-10 w-full rounded-md border pl-10 pr-3 text-sm text-text-main outline-none transition-[border-color,box-shadow] duration-150 placeholder:text-text-muted ${
                  errors.email
                    ? "border-status-danger focus:border-status-danger focus:ring-2 focus:ring-status-danger/20"
                    : "border-surface-border hover:border-text-muted/60 focus:border-primary-light focus:ring-2 focus:ring-primary-light/20"
                }`}
              />
            </div>
            {errors.email && (
              <p
                id="login-email-error"
                role="alert"
                className="login-error mt-1.5 flex items-center gap-1 text-xs"
              >
                <AlertCircle size={13} aria-hidden="true" />
                {errors.email}
              </p>
            )}
          </div>

          <div className="mb-3.5">
            <label
              htmlFor="login-password"
              className="mb-1.5 block text-[13px] font-medium text-text-main"
            >
              {LOGIN_COPY.passwordLabel}
            </label>
            <div className="relative">
              <Lock
                size={18}
                aria-hidden="true"
                className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-text-muted"
              />
              <input
                ref={passwordRef}
                id="login-password"
                name="password"
                type={showPassword ? "text" : "password"}
                autoComplete="current-password"
                value={password}
                onChange={handlePasswordChange}
                placeholder={LOGIN_COPY.passwordPlaceholder}
                aria-invalid={Boolean(errors.password)}
                aria-describedby={
                  errors.password ? "login-password-error" : undefined
                }
                className={`login-field h-10 w-full rounded-md border pl-10 pr-11 text-sm text-text-main outline-none transition-[border-color,box-shadow] duration-150 placeholder:text-text-muted ${
                  errors.password
                    ? "border-status-danger focus:border-status-danger focus:ring-2 focus:ring-status-danger/20"
                    : "border-surface-border hover:border-text-muted/60 focus:border-primary-light focus:ring-2 focus:ring-primary-light/20"
                }`}
              />
              <button
                type="button"
                onClick={() => setShowPassword((current) => !current)}
                aria-label={
                  showPassword ? "Hide password" : "Show password"
                }
                aria-pressed={showPassword}
                className="absolute right-1 top-1/2 flex h-9 w-9 -translate-y-1/2 items-center justify-center rounded-md text-text-muted transition-colors hover:text-text-main focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-primary-light/50"
              >
                {showPassword ? (
                  <EyeOff size={18} aria-hidden="true" />
                ) : (
                  <Eye size={18} aria-hidden="true" />
                )}
              </button>
            </div>
            {errors.password && (
              <p
                id="login-password-error"
                role="alert"
                className="login-error mt-1.5 flex items-center gap-1 text-xs"
              >
                <AlertCircle size={13} aria-hidden="true" />
                {errors.password}
              </p>
            )}
          </div>

          {twoFactorRequired && (
            <div className="mb-3.5">
              <label
                htmlFor="login-two-factor"
                className="mb-1.5 block text-[13px] font-medium text-text-main"
              >
                {LOGIN_COPY.twoFactorLabel}
              </label>
              <div className="relative">
                <ShieldCheck
                  size={18}
                  aria-hidden="true"
                  className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-text-muted"
                />
                <input
                  ref={twoFactorRef}
                  id="login-two-factor"
                  name="twoFactorCode"
                  type="text"
                  inputMode="numeric"
                  autoComplete="one-time-code"
                  maxLength={6}
                  value={twoFactorCode}
                  onChange={(event) =>
                    setTwoFactorCode(event.target.value.replace(/\D/g, ""))
                  }
                  placeholder={LOGIN_COPY.twoFactorPlaceholder}
                  aria-describedby="login-two-factor-hint"
                  className="login-field h-10 w-full rounded-md border border-surface-border pl-10 pr-3 text-sm tracking-[0.4em] text-text-main outline-none transition-[border-color,box-shadow] duration-150 placeholder:tracking-normal placeholder:text-text-muted hover:border-text-muted/60 focus:border-primary-light focus:ring-2 focus:ring-primary-light/20"
                />
              </div>
              <p
                id="login-two-factor-hint"
                className="mt-1.5 text-xs text-text-muted"
              >
                {LOGIN_COPY.twoFactorHint}
              </p>
            </div>
          )}

          <div className="-mt-0.5 mb-4 flex items-center justify-between text-[13px]">
            <label
              htmlFor="login-remember"
              className="-my-2 flex cursor-pointer items-center gap-2 py-2 text-text-muted"
            >
              <input
                id="login-remember"
                name="remember"
                type="checkbox"
                checked={remember}
                onChange={(event) => setRemember(event.target.checked)}
                className="h-3.5 w-3.5 rounded border-surface-border accent-primary focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-primary-light/50"
              />
              {LOGIN_COPY.rememberMe}
            </label>

            <a
              href="#"
              onClick={(event) => event.preventDefault()}
              className="login-link font-medium"
            >
              {LOGIN_COPY.forgotPassword}
            </a>
          </div>

          <button
            type="submit"
            disabled={loading}
            className="login-submit flex h-10 w-full items-center justify-center gap-2 rounded-lg px-4 text-sm font-medium text-white transition-[background-color,transform] duration-150 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-primary-light/50 disabled:cursor-not-allowed disabled:opacity-70"
          >
            {loading ? (
              <>
                <Loader2
                  size={18}
                  aria-hidden="true"
                  className="animate-spin"
                />
                {twoFactorRequired
                  ? LOGIN_COPY.verifying
                  : LOGIN_COPY.signingIn}
              </>
            ) : (
              <>
                {twoFactorRequired ? LOGIN_COPY.verify : LOGIN_COPY.signIn}
                <ArrowRight size={16} aria-hidden="true" />
              </>
            )}
          </button>
        </form>

        <p className="mb-0 mt-5 flex items-center justify-center gap-1.5 text-xs text-text-muted">
          <ShieldCheck
            size={15}
            aria-hidden="true"
            className="text-status-success"
          />
          {LOGIN_COPY.secureAccess}
        </p>
      </div>
    </section>
  );
}

