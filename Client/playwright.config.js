import { defineConfig } from "@playwright/test";

// Command-scoped defaults: Playwright output and browser binaries live on F:.
process.env.PLAYWRIGHT_BROWSERS_PATH ||= "F:/TrackingSystem/Playwright/browsers";
process.env.TEMP ||= "F:/TrackingSystem/Temp";
process.env.TMP ||= "F:/TrackingSystem/Temp";

export default defineConfig({
  testDir: "./e2e",
  outputDir: process.env.E2E_OUTPUT_DIR || "F:/TrackingSystem/Playwright/test-results",
  timeout: 120_000,
  expect: { timeout: 15_000 },
  retries: 0,
  workers: 1,
  reporter: [
    ["list"],
    ["html", { open: "never", outputFolder: process.env.E2E_REPORT_DIR || "F:/TrackingSystem/Playwright/html-report" }],
  ],
  use: {
    baseURL: process.env.E2E_BASE_URL || "http://localhost:5173",
    ignoreHTTPSErrors: true,
    trace: "retain-on-failure",
    screenshot: "only-on-failure",
    video: "retain-on-failure",
  },
  projects: [
    { name: "chromium", use: { browserName: "chromium" } },
  ],
});
