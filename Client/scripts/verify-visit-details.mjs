import { chromium } from "@playwright/test";
import fs from "node:fs";
import path from "node:path";

const BASE_URL = "http://127.0.0.1:5173";
const VISIT_ID = "3f8b1c2e-9d4a-4f6b-8c1e-2a7d5e9b0f31";
const OUT_DIR = path.resolve(process.cwd(), "../..", "Implementation-Screenshots");
fs.mkdirSync(OUT_DIR, { recursive: true });

const b64 = (value) => Buffer.from(JSON.stringify(value)).toString("base64url");
const ACCESS_TOKEN = [
  b64({ alg: "HS256", typ: "JWT" }),
  b64({
    sub: "11111111-1111-1111-1111-111111111111",
    unique_name: "qa.tester",
    email: "qa.tester@example.com",
    role: ["MedRep"],
    permission: ["Visits.Read"],
    exp: Math.floor(Date.now() / 1000) + 60 * 60,
  }),
  "testsignature",
].join(".");

const commonVisit = {
  id: VISIT_ID,
  visitType: 2,
  visitTypeLabel: "Other",
  visitDate: "2026-11-20T09:30:00Z",
  dayPeriod: 1,
  dayPeriodLabel: "AM",
  callType: 1,
  callTypeLabel: "Individual",
  nextCallDate: "2026-12-04T00:00:00Z",
  nextCallTime: "06:22",
  comment: "Discussed new product launch and agreed the follow-up plan.",
  contact: {
    id: "22222222-2222-2222-2222-222222222222",
    name: "Ahmed Hassan",
    nameAr: "أحمد حسن",
    account: "1012613453",
    specialty: "Cardiology",
    region: "Gaza",
    address: "12 Omar Street, Gaza",
    grade: "A",
    shift: "Morning",
    phone: "01012613453",
  },
  medRep: {
    id: "33333333-3333-3333-3333-333333333333",
    displayName: "Sarah Ali",
    userName: "sarah.ali",
  },
  createdAt: "2026-11-20T10:05:00Z",
  createdBy: "33333333-3333-3333-3333-333333333333",
  createdByDisplayName: "Sarah Ali",
  products: [
    {
      productId: "44444444-4444-4444-4444-444444444444",
      productName: "Cardio Tablet 500mg",
      size: "500 mg",
      unit: "Box",
      isSample: true,
      samples: 2,
    },
  ],
  gifts: [
    { giftId: "55555555-5555-5555-5555-555555555555", giftName: "Branded Pen", count: 3 },
  ],
};

const fullVisit = {
  ...commonVisit,
  callType: 2,
  callTypeLabel: "Double",
  doubleMedRep: {
    id: "66666666-6666-6666-6666-666666666666",
    displayName: "Mona Khaled",
    userName: "mona.khaled",
  },
  latitude: 31.5017,
  longitude: 34.4668,
  locationAccuracyMeters: 12,
  distanceFromSavedLocationMeters: 28.4,
  locationStatus: 2,
  locationStatusLabel: "Valid",
  isFirstLocationCapture: true,
};

const zeroLocationVisit = {
  ...commonVisit,
  latitude: 0,
  longitude: 0,
  locationAccuracyMeters: 0,
  distanceFromSavedLocationMeters: 0,
  locationStatus: 2,
  locationStatusLabel: "Valid",
  isFirstLocationCapture: false,
};

async function openApp(browser, { width, height, fixture, pathname, ready = "Visit Information" }) {
  const context = await browser.newContext({
    viewport: { width, height },
    deviceScaleFactor: 1,
    locale: "en-GB",
  });

  await context.addInitScript(({ token }) => {
    sessionStorage.setItem("mrt.refreshToken", "fake-refresh-token");
    window.__fakeAccessToken = token;
  }, { token: ACCESS_TOKEN });

  // Only intercept API-origin calls. Vite serves local modules such as
  // /src/api/queryClient.js, which must never be mocked.
  const isApiOrigin = (route) => new URL(route.request().url()).port !== "5173";

  // Catch-all first; the more specific handlers registered later take precedence.
  await context.route("**/api/**", (route) => {
    if (!isApiOrigin(route)) return route.continue();
    return route.fulfill({ status: 200, contentType: "application/json", body: "{}" });
  });
  await context.route("**/api/auth/refresh", (route) => {
    if (!isApiOrigin(route)) return route.continue();
    return route.fulfill({
      status: 200,
      contentType: "application/json",
      body: JSON.stringify({
        tokens: { accessToken: ACCESS_TOKEN, refreshToken: "fake-refresh-token" },
      }),
    });
  });
  await context.route("**/api/visits**", (route) => {
    const url = new URL(route.request().url());
    if (!isApiOrigin(route)) return route.continue();
    if (url.pathname === `/api/visits/${VISIT_ID}`) {
      return route.fulfill({
        status: 200,
        contentType: "application/json",
        body: JSON.stringify(fixture),
      });
    }
    return route.fulfill({
      status: 200,
      contentType: "application/json",
      body: JSON.stringify({ items: [fixture], totalCount: 1, pageNumber: 1, pageSize: 10 }),
    });
  });
  await context.route("**/hubs/**", (route) => route.abort());

  const page = await context.newPage();
  const errors = [];
  page.on("pageerror", (error) => errors.push(error.message));
  page.on("console", (message) => {
    if (message.type() !== "error") return;
    const text = message.text();
    // The hub is deliberately aborted in this offline fixture run.
    if (/ERR_FAILED|negotiation|Failed to start the connection|signalr/i.test(text)) return;
    errors.push(text);
  });

  await page.goto(`${BASE_URL}${pathname}`, { waitUntil: "domcontentloaded" });
  if (ready === "list") {
    await page.getByRole("button", { name: /Visit on/ }).first().waitFor({ state: "visible" });
  } else {
    await page.getByRole("heading", { name: ready }).waitFor({ state: "visible" });
  }
  return { context, page, errors };
}

const results = [];
const record = (name, passed, detail = "") => {
  results.push({ name, passed, detail });
  console.log(`${passed ? "PASS" : "FAIL"}  ${name}${detail ? ` — ${detail}` : ""}`);
};

const browser = await chromium.launch({ headless: true });
try {
  // 1. Direct URL, desktop, full data (2 MedReps + valid coordinates).
  const desktop = await openApp(browser, {
    width: 1440,
    height: 900,
    fixture: fullVisit,
    pathname: `/visits/${VISIT_ID}`,
  });
  const bodyText = await desktop.page.locator("body").innerText();
  record("direct URL loads the correct visit", bodyText.includes("Ahmed Hassan"));
  record("no raw visit GUID in UI", !bodyText.includes(VISIT_ID));
  record(
    "single global page title",
    (await desktop.page.getByRole("heading", { name: "Visit Details" }).count()) === 1,
  );
  record("consistent date formatting", bodyText.includes("20 Nov 2026") && bodyText.includes("04 Dec 2026"));
  record("time includes AM/PM", bodyText.includes("06:22 AM"));
  record("phone numbers use one format", (bodyText.match(/\+970 101 261-3453/g) || []).length === 2);
  record(
    "Arabic name is RTL",
    (await desktop.page.locator('[dir="rtl"][lang="ar"]').count()) > 0,
  );
  record("two MedReps rendered", bodyText.includes("Sarah Ali") && bodyText.includes("Mona Khaled"));
  record("product/gift tables have headers", (await desktop.page.getByRole("columnheader").count()) >= 6);
  record("no unexpected page errors", desktop.errors.length === 0, desktop.errors.join(" | "));

  const desktopLayout = await desktop.page.evaluate(() => {
    const panels = [...document.querySelectorAll(".ui-panel")];
    const body = document.querySelector(".ui-panel-body");
    const head = document.querySelector(".ui-panel-head");
    const grid = document.querySelector("dl.grid");
    const label = grid?.querySelector("dt");
    const value = grid?.querySelector("dd");
    const container = document.querySelector(".ui-panel")?.closest(".space-y-4")?.parentElement;
    const cs = (element) => (element ? getComputedStyle(element) : null);
    const box = (element) => (element ? element.getBoundingClientRect() : null);

    return {
      panelCount: panels.length,
      headingCount: document.querySelectorAll(".ui-panel-head h2").length,
      bodyPadding: cs(body)?.padding,
      headBorder: cs(head)?.borderBottomWidth,
      panelRadius: cs(panels[0])?.borderRadius,
      panelBorder: cs(panels[0])?.borderTopWidth,
      cardGap: Math.round(box(panels[1]).top - box(panels[0]).bottom),
      containerWidth: Math.round(box(container).width),
      containerLeftGap: Math.round(box(container).left - box(container.parentElement).left),
      containerRightGap: Math.round(box(container.parentElement).right - box(container).right),
      gridColumns: cs(grid).gridTemplateColumns.split(" ").length,
      labelFontSize: cs(label).fontSize,
      valueFontSize: cs(value).fontSize,
      labelColor: cs(label).color,
      valueColor: cs(value).color,
      labelBottom: Math.round(box(label).bottom),
      valueTop: Math.round(box(value).top),
      backButtonBorder: cs(document.querySelector("button.ui-btn--secondary"))?.borderTopWidth,
      backButtonIcon: !!document.querySelector("button.ui-btn--secondary svg"),
      headerIcon: !!document.querySelector(".ui-panel-head h2 svg"),
    };
  });

  record("cards use 20px inner padding", desktopLayout.bodyPadding === "20px", desktopLayout.bodyPadding);
  record("card headings have divider + 12px radius", desktopLayout.headBorder === "1px" && desktopLayout.panelRadius === "12px");
  record("cards have 1px border token", desktopLayout.panelBorder === "1px", desktopLayout.panelBorder);
  record("16-20px gap between cards", desktopLayout.cardGap >= 16 && desktopLayout.cardGap <= 20, `${desktopLayout.cardGap}px`);
  record("content capped at 1100px and centered in main area", desktopLayout.containerWidth === 1100 && Math.abs(desktopLayout.containerLeftGap - desktopLayout.containerRightGap) <= 2, `${desktopLayout.containerWidth}px, gaps ${desktopLayout.containerLeftGap}/${desktopLayout.containerRightGap}px`);
  record("desktop fields use two columns", desktopLayout.gridColumns === 2, `${desktopLayout.gridColumns} columns`);
  record("label/value sizes are distinct", desktopLayout.labelFontSize === "12px" && desktopLayout.valueFontSize === "15px");
  record("muted label vs primary value color", desktopLayout.labelColor !== desktopLayout.valueColor);
  record("label and value never touch", desktopLayout.valueTop > desktopLayout.labelBottom, `${desktopLayout.valueTop - desktopLayout.labelBottom}px apart`);
  record("every card has an h2 heading", desktopLayout.headingCount === desktopLayout.panelCount, `${desktopLayout.headingCount}/${desktopLayout.panelCount}`);
  record("section icons + secondary back button rendered", desktopLayout.headerIcon && desktopLayout.backButtonIcon && desktopLayout.backButtonBorder === "1px");

  await desktop.page.screenshot({
    path: path.join(OUT_DIR, "visit-details-desktop.png"),
    fullPage: true,
  });

  // 2. Browser refresh keeps the same route and data.
  await desktop.page.reload({ waitUntil: "domcontentloaded" });
  await desktop.page.getByRole("heading", { name: "Visit Information" }).waitFor({ state: "visible" });
  record(
    "browser refresh preserves route and data",
    (await desktop.page.locator("body").innerText()).includes("Ahmed Hassan"),
  );

  // 3. Mobile viewport, same visit.
  const mobile = await openApp(browser, {
    width: 390,
    height: 844,
    fixture: fullVisit,
    pathname: `/visits/${VISIT_ID}`,
  });
  const overflow = await mobile.page.evaluate(
    () => document.documentElement.scrollWidth - window.innerWidth,
  );
  record("no horizontal overflow at 390px", overflow <= 1, `overflow=${overflow}px`);
  const mobileColumns = await mobile.page.evaluate(() => {
    const grid = document.querySelector("dl.grid");
    return getComputedStyle(grid).gridTemplateColumns.split(" ").length;
  });
  record("mobile fields stack in one column", mobileColumns === 1, `${mobileColumns} column`);
  await mobile.page.screenshot({
    path: path.join(OUT_DIR, "visit-details-mobile.png"),
    fullPage: true,
  });

  // 4. Zero coordinates must render the neutral empty state.
  for (const viewport of [
    { width: 1440, height: 900, file: "visit-details-no-location-desktop.png" },
    { width: 390, height: 844, file: "visit-details-no-location-mobile.png" },
  ]) {
    const view = await openApp(browser, {
      width: viewport.width,
      height: viewport.height,
      fixture: zeroLocationVisit,
      pathname: `/visits/${VISIT_ID}`,
    });
    const noLocText = await view.page.locator("body").innerText();
    record(
      `zero coordinates: empty state at ${viewport.width}px`,
      noLocText.includes("No location captured") &&
        (noLocText.match(/Not Available/g) || []).length >= 2,
    );
    record(
      `zero coordinates: no misleading Valid badge/map link at ${viewport.width}px`,
      !noLocText.includes("Valid") && (await view.page.getByRole("link", { name: /Google Maps/i }).count()) === 0,
    );
    await view.page.screenshot({ path: path.join(OUT_DIR, viewport.file), fullPage: true });
    await view.context.close();
  }

  // 5. Clicking a visit from the list navigates to the same details view.
  const list = await openApp(browser, {
    width: 1440,
    height: 900,
    fixture: fullVisit,
    pathname: "/visits",
    ready: "list",
  });
  await list.page.getByRole("button", { name: /Visit on/ }).first().click();
  await list.page.waitForURL(`**/visits/${VISIT_ID}`);
  await list.page.getByRole("heading", { name: "Visit Information" }).waitFor({ state: "visible" });
  record(
    "clicking a visit from the list opens details",
    (await list.page.locator("body").innerText()).includes("Ahmed Hassan"),
  );

  await desktop.context.close();
  await mobile.context.close();
  await list.context.close();
} finally {
  await browser.close();
}

const failures = results.filter((item) => !item.passed);
fs.writeFileSync(
  path.join(OUT_DIR, "verification.json"),
  JSON.stringify({ results, failures: failures.length }, null, 2),
);
console.log(`\n${results.length - failures.length}/${results.length} browser checks passed`);
console.log(`Screenshots: ${OUT_DIR}`);
if (failures.length) process.exitCode = 1;
