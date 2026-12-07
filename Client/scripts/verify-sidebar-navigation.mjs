import { chromium } from "@playwright/test";
import fs from "node:fs";
import path from "node:path";

const BASE_URL = "http://127.0.0.1:5173";
const VISIT_ID = "3f8b1c2e-9d4a-4f6b-8c1e-2a7d5e9b0f31";
const OUT_DIR = path.resolve(process.cwd(), "../..", "Implementation-Screenshots");
fs.mkdirSync(OUT_DIR, { recursive: true });

const b64 = (value) => Buffer.from(JSON.stringify(value)).toString("base64url");

function makeToken({ role, permissions = ["Visits.Read"] }) {
  return [
    b64({ alg: "HS256", typ: "JWT" }),
    b64({
      sub: "11111111-1111-1111-1111-111111111111",
      unique_name: "qa.tester",
      email: "qa.tester@example.com",
      role: [role],
      permission: permissions,
      exp: Math.floor(Date.now() / 1000) + 60 * 60,
    }),
    "testsignature",
  ].join(".");
}

const visit = {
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
  comment: "Discussed follow-up plan.",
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
  medRep: { id: "33333333-3333-3333-3333-333333333333", displayName: "Sarah Ali", userName: "sarah.ali" },
  createdAt: "2026-11-20T10:05:00Z",
  createdByDisplayName: "Sarah Ali",
  latitude: 31.5017,
  longitude: 34.4668,
  locationAccuracyMeters: 12,
  distanceFromSavedLocationMeters: 28.4,
  locationStatusLabel: "Valid",
  isFirstLocationCapture: true,
  products: [],
  gifts: [],
};

async function openApp(browser, { pathname, role = "MedRep", permissions = ["Visits.Read"] }) {
  const token = makeToken({ role, permissions });
  const context = await browser.newContext({ viewport: { width: 1440, height: 900 } });

  await context.addInitScript(() => {
    sessionStorage.setItem("mrt.refreshToken", "fake-refresh-token");
  });

  // Only intercept API-origin calls; Vite serves the app modules from port 5173.
  const isApiOrigin = (route) => new URL(route.request().url()).port !== "5173";

  await context.route("**/api/**", (route) => {
    if (!isApiOrigin(route)) return route.continue();
    return route.fulfill({ status: 200, contentType: "application/json", body: "{}" });
  });
  await context.route("**/api/auth/refresh", (route) => {
    if (!isApiOrigin(route)) return route.continue();
    return route.fulfill({
      status: 200,
      contentType: "application/json",
      body: JSON.stringify({ tokens: { accessToken: token, refreshToken: "fake-refresh-token" } }),
    });
  });
  await context.route("**/api/visits**", (route) => {
    if (!isApiOrigin(route)) return route.continue();
    const url = new URL(route.request().url());
    if (url.pathname === `/api/visits/${VISIT_ID}`) {
      return route.fulfill({ status: 200, contentType: "application/json", body: JSON.stringify(visit) });
    }
    return route.fulfill({
      status: 200,
      contentType: "application/json",
      body: JSON.stringify({ items: [visit], totalCount: 1, pageNumber: 1, pageSize: 10 }),
    });
  });
  await context.route("**/hubs/**", (route) => route.abort());

  const page = await context.newPage();
  const errors = [];
  page.on("pageerror", (error) => errors.push(error.message));
  page.on("console", (message) => {
    if (message.type() !== "error") return;
    const text = message.text();
    if (/ERR_FAILED|negotiation|Failed to start the connection|signalr/i.test(text)) return;
    errors.push(text);
  });

  await page.goto(`${BASE_URL}${pathname}`, { waitUntil: "domcontentloaded" });
  await page.getByRole("button", { name: "Actions", exact: true }).waitFor({ state: "visible" });
  return { context, page, errors };
}

async function directChildLabels(page) {
  return page.evaluate(() => {
    const actions = [...document.querySelectorAll("button.mr-item")].find(
      (button) => button.querySelector(".mr-item-label")?.textContent.trim() === "Actions",
    );
    const sub = actions?.nextElementSibling;
    if (!sub) return [];
    return [...sub.children].map(
      (child) => child.querySelector(".mr-item-label")?.textContent.trim() || child.textContent.trim(),
    );
  });
}

async function nestedLabels(page, name) {
  return page.evaluate((groupName) => {
    const button = [...document.querySelectorAll("button.mr-subitem--group")].find(
      (item) => item.querySelector(".mr-item-label")?.textContent.trim() === groupName,
    );
    const sub = button?.parentElement?.querySelector(".mr-sub--nested");
    if (!sub) return [];
    return [...sub.children].map((child) => child.textContent.trim());
  }, name);
}

const results = [];
const record = (name, passed, detail = "") => {
  results.push({ name, passed, detail });
  console.log(`${passed ? "PASS" : "FAIL"}  ${name}${detail ? ` — ${detail}` : ""}`);
};

const expanded = async (page, name) =>
  (await page.getByRole("button", { name, exact: true }).getAttribute("aria-expanded")) === "true";

async function waitForExpanded(page, name) {
  await page.waitForFunction((label) => {
    const button = [...document.querySelectorAll("button.mr-item, button.mr-subitem--group")].find(
      (item) => item.querySelector(".mr-item-label")?.textContent.trim() === label,
    );
    return button?.getAttribute("aria-expanded") === "true";
  }, name);
}

const active = async (page, name) =>
  (await page.getByRole("link", { name, exact: true }).getAttribute("aria-current")) === "page";

async function waitForActive(page, name) {
  await page.waitForFunction((label) => {
    const link = [...document.querySelectorAll("a")].find(
      (item) => item.textContent.trim() === label,
    );
    return link?.getAttribute("aria-current") === "page";
  }, name);
}

const browser = await chromium.launch({ headless: true });
try {
  // 1. Visit Details: both parents must auto-expand and All Visits must be active.
  const details = await openApp(browser, { pathname: `/visits/${VISIT_ID}` });
  await waitForExpanded(details.page, "Visits");
  await details.page.getByRole("link", { name: "All Visits", exact: true }).waitFor();
  record("Actions expanded on Visit Details", await expanded(details.page, "Actions"));
  record("Visits submenu expanded on Visit Details", await expanded(details.page, "Visits"));
  record("All Visits highlighted on Visit Details", await active(details.page, "All Visits"));
  record("New Visit not highlighted on Visit Details", !(await active(details.page, "New Visit")));
  record(
    "Actions hierarchy order is exact",
    JSON.stringify(await directChildLabels(details.page)) ===
      JSON.stringify(["Visits", "Doctor Requests", "Expenses", "Weekly Plan", "My Contacts"]),
    JSON.stringify(await directChildLabels(details.page)),
  );
  record(
    "Visits submenu contains New Visit then All Visits",
    JSON.stringify(await nestedLabels(details.page, "Visits")) ===
      JSON.stringify(["New Visit", "All Visits"]),
    JSON.stringify(await nestedLabels(details.page, "Visits")),
  );
  record(
    "no duplicate Visits navigation entries",
    (await details.page.getByRole("link", { name: "New Visit", exact: true }).count()) === 1 &&
      (await details.page.getByRole("link", { name: "All Visits", exact: true }).count()) === 1,
  );
  record("no unexpected page errors on Visit Details", details.errors.length === 0, details.errors.join(" | "));
  await details.page.screenshot({
    path: path.join(OUT_DIR, "sidebar-visit-details.png"),
    fullPage: false,
  });

  // 2. New Visit route.
  const newVisit = await openApp(browser, { pathname: "/new-visit" });
  await waitForExpanded(newVisit.page, "Visits");
  await newVisit.page.getByRole("link", { name: "New Visit", exact: true }).waitFor();
  record("Actions expanded on /new-visit", await expanded(newVisit.page, "Actions"));
  record("Visits submenu expanded on /new-visit", await expanded(newVisit.page, "Visits"));
  record("New Visit highlighted on /new-visit", await active(newVisit.page, "New Visit"));
  record("All Visits not highlighted on /new-visit", !(await active(newVisit.page, "All Visits")));
  await newVisit.page.screenshot({
    path: path.join(OUT_DIR, "sidebar-new-visit.png"),
    fullPage: false,
  });

  // 3. All Visits route.
  const list = await openApp(browser, { pathname: "/visits" });
  await waitForExpanded(list.page, "Visits");
  await list.page.getByRole("link", { name: "All Visits", exact: true }).waitFor();
  record("Actions expanded on /visits", await expanded(list.page, "Actions"));
  record("Visits submenu expanded on /visits", await expanded(list.page, "Visits"));
  record("All Visits highlighted on /visits", await active(list.page, "All Visits"));
  record("New Visit not highlighted on /visits", !(await active(list.page, "New Visit")));
  await list.page.screenshot({
    path: path.join(OUT_DIR, "sidebar-all-visits.png"),
    fullPage: false,
  });

  // 4. Manual expand/collapse and in-app navigation.
  const interactive = await openApp(browser, { pathname: "/dashboard" });
  const actions = interactive.page.getByRole("button", { name: "Actions", exact: true });
  record("Actions starts collapsed away from visit routes", !(await expanded(interactive.page, "Actions")));
  await actions.click();
  record("Actions expands on click", await expanded(interactive.page, "Actions"));
  const visitsGroup = interactive.page.getByRole("button", { name: "Visits", exact: true });
  await visitsGroup.click();
  record("Visits submenu expands on click", await expanded(interactive.page, "Visits"));
  await interactive.page.getByRole("link", { name: "All Visits", exact: true }).click();
  await interactive.page.waitForURL("**/visits");
  await waitForActive(interactive.page, "All Visits");
  record("clicking All Visits navigates to /visits", new URL(interactive.page.url()).pathname === "/visits");
  record("All Visits stays highlighted after navigation", await active(interactive.page, "All Visits"));

  // 5. Sidebar collapse still works.
  const collapseButton = interactive.page.getByRole("button", { name: "Collapse sidebar" });
  await collapseButton.click();
  const collapsedClass = await interactive.page.locator("aside.mr-sidebar").getAttribute("class");
  record("sidebar collapses", collapsedClass.includes("is-collapsed"), collapsedClass);
  await interactive.page.getByRole("button", { name: "Expand sidebar" }).click();
  const expandedClass = await interactive.page.locator("aside.mr-sidebar").getAttribute("class");
  record("sidebar expands again", !expandedClass.includes("is-collapsed"), expandedClass);

  // 6. Manager permissions/routes are preserved.
  const manager = await openApp(browser, { pathname: "/dashboard", role: "Manager" });
  await manager.page.getByRole("button", { name: "Actions", exact: true }).click();
  const managerLabels = await directChildLabels(manager.page);
  record(
    "Manager-only entries remain available in Actions",
    managerLabels.includes("Doctor request reviews") &&
      managerLabels.includes("Plan Approvals") &&
      managerLabels.includes("Doctor Requests") &&
      managerLabels.includes("My Contacts"),
    JSON.stringify(managerLabels),
  );
  await manager.page.getByRole("link", { name: "Plan Approvals", exact: true }).click();
  await manager.page.waitForURL("**/plan-approvals");
  await waitForActive(manager.page, "Plan Approvals");
  record(
    "Plan Approvals link still navigates and highlights",
    new URL(manager.page.url()).pathname === "/plan-approvals" &&
      (await active(manager.page, "Plan Approvals")),
  );

  await details.context.close();
  await newVisit.context.close();
  await list.context.close();
  await interactive.context.close();
  await manager.context.close();
} finally {
  await browser.close();
}

const failures = results.filter((item) => !item.passed);
fs.writeFileSync(
  path.join(OUT_DIR, "sidebar-verification.json"),
  JSON.stringify({ results, failures: failures.length }, null, 2),
);
console.log(`\n${results.length - failures.length}/${results.length} sidebar checks passed`);
console.log(`Screenshots: ${OUT_DIR}`);
if (failures.length) process.exitCode = 1;
