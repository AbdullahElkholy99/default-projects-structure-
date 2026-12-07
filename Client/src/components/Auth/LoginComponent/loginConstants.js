// Shared copy, sample data and map geometry for the login page.
// The animated story is a marketing panel only; every value below is display data.

export const BRAND_NAME = "Bioverse";

export const LOGIN_COPY = {
  headline: "Secure access. Clear visibility. Reliable operations.",
  subtext: "Sign in to manage your workspace with confidence.",
  welcome: "Welcome back",
  welcomeSubtext: "Sign in to your dashboard.",
  emailLabel: "Email",
  emailPlaceholder: "name@company.com",
  passwordLabel: "Password",
  passwordPlaceholder: "Enter your password",
  rememberMe: "Remember me",
  forgotPassword: "Forgot password?",
  signIn: "Sign in",
  signingIn: "Signing in...",
  twoFactorLabel: "Verification code",
  twoFactorPlaceholder: "123456",
  twoFactorHint: "Enter the 6-digit code from your authenticator app.",
  verify: "Verify",
  verifying: "Verifying...",
  secureAccess: "Secure access • Role-based permissions",
  liveBadge: "Secure sign-in",
  mapAriaLabel:
    "Animated map illustration showing a secure check-in workflow",
};

export const STAGES = [
  { id: 0, label: "Plan" },
  { id: 1, label: "Travel" },
  { id: 2, label: "Verify" },
  { id: 3, label: "Report" },
];

export const STAGE_DURATION_MS = 3400;
export const STAGE_COUNT = STAGES.length;

export const MAP_GEOMETRY = {
  viewBox: "0 0 310 230",
  routePath:
    "M40 195 C55 180 75 165 95 152 S135 128 160 118 S200 98 215 86 S245 66 262 52 S282 36 288 26",
  stops: [
    [40, 195],
    [95, 152],
    [160, 118],
    [215, 86],
    [262, 52],
    [288, 26],
  ],
  doctor: {
    x: 160,
    y: 118,
    name: "Main Location",
    shortName: "Location",
  },
  geofence: {
    cx: 160,
    cy: 118,
    radius: 40,
    thresholdMeters: 300,
  },
  // 40 SVG px geofence radius === 300 m
  metersPerPixel: 7.5,
};

export const KPI = {
  visits: { baseline: 13, verified: 14, total: 16 },
  compliance: { baseline: 81, verified: 88 },
};

export const STORY_TEXT = {
  plan: "Today's plan ready • 6 stops",
  travel: (distance) =>
    `Heading to ${MAP_GEOMETRY.doctor.name} • ${distance} m away`,
  outside: (distance) =>
    `Outside ${MAP_GEOMETRY.geofence.thresholdMeters} m • ${distance} m from ${MAP_GEOMETRY.doctor.shortName}`,
  inside: (distance) =>
    `Inside ${MAP_GEOMETRY.geofence.thresholdMeters} m • ${distance} m from ${MAP_GEOMETRY.doctor.shortName}`,
  report: "Check-in verified and logged • GPS ±12 m",
};

// Pin colours live in login.css (`.login-stop[data-state]`); the map component
// only toggles the state, so no colour value ever reaches the JS bundle.
export const AMBIENT_REPS = [
  {
    id: "login-ambient-a",
    path: "M20 70 C60 76 100 40 150 30 S240 20 296 90",
    tone: "a",
    duration: "11s",
  },
  {
    id: "login-ambient-b",
    path: "M300 196 C270 184 240 172 218 168 S160 196 110 190",
    tone: "b",
    duration: "9s",
  },
];
