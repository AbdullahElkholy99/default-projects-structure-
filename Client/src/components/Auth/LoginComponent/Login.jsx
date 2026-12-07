import LoginForm from "./LoginForm";
import VisitStoryPanel from "./VisitStoryPanel";
import "./login.css";

/**
 * Bioverse login — navy visit-story panel beside the sign-in form.
 * Every layout is English/LTR even though the rest of the app is RTL.
 */
export default function LoginPage() {
  return (
    <main
      dir="ltr"
      lang="en"
      className="login-page flex min-h-screen w-full items-center justify-center bg-surface-bg p-4 font-sans sm:p-6"
    >
      <div className="login-shell grid w-full max-w-[1080px] overflow-hidden rounded-xl border border-surface-border bg-surface-card md:min-h-[560px] md:grid-cols-[1.1fr_1fr]">
        <VisitStoryPanel />
        <LoginForm />
      </div>
    </main>
  );
}
