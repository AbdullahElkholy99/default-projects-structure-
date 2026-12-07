import { test, expect } from "@playwright/test";

const MEDREP_EMAIL = process.env.E2E_MEDREP_EMAIL || "medrep@medreptracking.com";
const MEDREP_PASSWORD = process.env.E2E_MEDREP_PASSWORD || "MedRep123!";
const MANAGER_EMAIL = process.env.E2E_MANAGER_EMAIL || "manager@medreptracking.com";
const MANAGER_PASSWORD = process.env.E2E_MANAGER_PASSWORD || "Manager123!";
const API_BASE = (process.env.E2E_API_BASE || "https://localhost:7081").replace(/\/+$/, "");

const state = {
  browser: null,
  context: null,
  page: null,
  api: null,
  managerToken: null,
  approvalRequestId: null,
  rejectionRequestId: null,
  dedupRequestId: null,
  audit: { consoleErrors: [], pageErrors: [], badApiResponses: [] },
};

async function login(page, email, password) {
  await page.goto("/login");
  await page.getByLabel("Email", { exact: true }).fill(email);
  await page.getByLabel("Password", { exact: true }).fill(password);
  await page.getByRole("button", { name: /sign in/i }).click();
  await page.waitForURL(/\/dashboard/, { timeout: 30_000 });
}

async function apiLogin(api, email, password) {
  const res = await api.post(`${API_BASE}/api/auth/login`, { data: { email, password } });
  expect(res.ok(), `login failed for ${email}: ${res.status()}`).toBeTruthy();
  const body = await res.json();
  const token = body?.tokens?.accessToken || body?.data?.tokens?.accessToken;
  expect(token, "access token missing from login response").toBeTruthy();
  return token;
}

async function installMonitor(context) {
  await context.addInitScript(() => {
    const NativeWebSocket = window.WebSocket;
    window.__drE2E = {
      notificationSockets: 0,
      receivedFrames: 0,
      replays: 0,
      appEvents: [],
    };

    window.addEventListener("app:notification", (event) => {
      const detail = event.detail || {};
      window.__drE2E.appEvents.push({
        id: detail.id,
        title: detail.title,
        data: detail.data,
      });
    });

    window.WebSocket = class extends NativeWebSocket {
      constructor(url, protocols) {
        super(url, protocols);
        if (!String(this.url).includes("/hubs/notifications")) return;

        window.__drE2E.notificationSockets += 1;
        this.addEventListener("message", (event) => {
          if (typeof event.data !== "string" || !event.data.includes("ReceiveNotification")) return;
          window.__drE2E.receivedFrames += 1;
          if (window.__drE2EReplayNext !== true) return;

          window.__drE2EReplayNext = false;
          window.__drE2E.replays += 1;
          const duplicate = event.data;
          setTimeout(() => {
            this.dispatchEvent(new MessageEvent("message", { data: duplicate }));
          }, 200);
        });
      }
    };
  });
}

function attachAudit(page) {
  page.on("pageerror", (error) => state.audit.pageErrors.push(error.message));
  page.on("console", (message) => {
    if (message.type() === "error") state.audit.consoleErrors.push(message.text());
  });
  page.on("response", (response) => {
    const url = response.url();
    const watched =
      url.includes("/api/doctor-requests") ||
      url.includes("/api/notifications") ||
      url.includes("/hubs/notifications");
    if (watched && response.status() >= 400) {
      state.audit.badApiResponses.push(`${response.status()} ${url}`);
    }
  });
}

async function expectNoHorizontalOverflow(page, label) {
  const size = await page.evaluate(() => ({
    scrollWidth: document.documentElement.scrollWidth,
    clientWidth: document.documentElement.clientWidth,
  }));
  expect(
    size.scrollWidth,
    `${label}: scrollWidth=${size.scrollWidth}, clientWidth=${size.clientWidth}`,
  ).toBeLessThanOrEqual(size.clientWidth + 1);
}

async function createRequestThroughUi(page, tag) {
  const unique = `${tag.slice(-1)}${Date.now().toString().slice(-9)}`;
  const dayOffset = 3 + (Date.now() % 365);
  const date = new Date(Date.now() + dayOffset * 24 * 60 * 60 * 1000).toISOString().slice(0, 10);
  const responseDate = new Date(Date.now() + (dayOffset + 2) * 24 * 60 * 60 * 1000)
    .toISOString()
    .slice(0, 10);
  const requestValue = String(10_000 + (Date.now() % 10_000));
  const expectedRevenue = String(50_000 + (Date.now() % 10_000));

  await page.goto("/doctor-requests");
  await expect(page.getByRole("heading", { name: /doctor requests/i }).first()).toBeVisible();
  await page.locator("#contact").selectOption({ index: 1 });
  await page.locator("#date").fill(date);
  await page.locator("#type").selectOption({ index: 1 });
  await page.locator("#requestValue").fill(requestValue);
  await page.locator("#expectedRevenue").fill(expectedRevenue);
  await page.locator("#responseTime").fill(responseDate);
  await page.locator("#product").selectOption({ index: 1 });
  await page.locator("#previousRX-no").click();
  await page.locator("#previousOrders-no").click();
  await page.locator("#description").fill(unique);

  const createResponsePromise = page.waitForResponse(
    (response) =>
      response.request().method() === "POST" &&
      /\/api\/doctor-requests\/?$/.test(new URL(response.url()).pathname),
  );
  await page.getByRole("button", { name: "Send request" }).click();
  const createResponse = await createResponsePromise;
  expect(
    createResponse.ok(),
    `create failed: ${createResponse.status()} ${await createResponse.text()}`,
  ).toBeTruthy();

  const created = await createResponse.json();
  const requestId = created.id || created?.data?.id;
  expect(requestId, "created request id missing").toBeTruthy();

  const row = page.locator(`[data-testid="doctor-request-row-${requestId}"]`);
  await expect(row).toBeVisible({ timeout: 20_000 });
  await expect(row.getByText("Pending", { exact: true })).toBeVisible();
  await expectNoHorizontalOverflow(page, `${tag} list`);

  return { requestId, unique };
}

async function reviewRequest(requestId, action, reason) {
  const response = await state.api.post(
    `${API_BASE}/api/doctor-requests/review/${requestId}/${action}`,
    {
      headers: { Authorization: `Bearer ${state.managerToken}` },
      data: reason ? { reason } : {},
    },
  );
  expect(
    response.ok(),
    `${action} failed: ${response.status()} ${await response.text()}`,
  ).toBeTruthy();
}

async function openNotificationAndNavigate(page, title, requestId) {
  await page.getByRole("button", { name: "Notifications" }).click();
  const item = page.getByRole("button").filter({ hasText: title }).first();
  await expect(item).toBeVisible({ timeout: 20_000 });
  await item.click();
  await page.waitForURL(
    (url) => new URL(url).pathname === `/doctor-requests/${requestId}`,
    { timeout: 20_000 },
  );
}

function requestIdFromEvent(event) {
  if (!event?.data) return null;
  try {
    return JSON.parse(event.data)?.requestId || null;
  } catch {
    const match = String(event.data).match(/[0-9a-f]{8}-[0-9a-f-]{27}/i);
    return match ? match[0] : null;
  }
}

async function waitForAppEvent(page, requestId, timeout = 20_000) {
  await expect
    .poll(
      async () =>
        page.evaluate((id) => {
          const events = window.__drE2E.appEvents || [];
          return events.filter((event) => {
            if (!event?.data) return false;
            try {
              return JSON.parse(event.data)?.requestId === id;
            } catch {
              return String(event.data).includes(id);
            }
          }).length;
        }, requestId),
      { timeout },
    )
    .toBeGreaterThan(0);
}

async function noManagerDecisionNotificationForRequest(requestId) {
  const response = await state.api.get(
    `${API_BASE}/api/notifications?pageNumber=1&pageSize=200`,
    { headers: { Authorization: `Bearer ${state.managerToken}` } },
  );
  expect(response.ok()).toBeTruthy();
  const body = await response.json();
  const leaked = (body?.items || []).filter(
    (item) =>
      String(item.data || "").includes(requestId) &&
      ["DoctorRequestApproved", "DoctorRequestRejected"].includes(item.type),
  );
  expect(leaked, `manager received a decision notification for ${requestId}`).toEqual([]);
}

test.describe("Doctor request real-time browser verification A-D", () => {
  test.describe.configure({ mode: "serial" });

  test.beforeAll(async ({ browser, playwright }) => {
    state.browser = browser;
    state.context = await browser.newContext({
      ignoreHTTPSErrors: true,
      viewport: { width: 1440, height: 900 },
    });
    await installMonitor(state.context);
    state.page = await state.context.newPage();
    attachAudit(state.page);

    state.api = await playwright.request.newContext({ ignoreHTTPSErrors: true });
    state.managerToken = await apiLogin(state.api, MANAGER_EMAIL, MANAGER_PASSWORD);
    await login(state.page, MEDREP_EMAIL, MEDREP_PASSWORD);
  });

  test.afterAll(async () => {
    await state.api?.dispose();
    await state.context?.close();
  });

  test("A - MedRep creates a request and sees it in My requests", async () => {
    const created = await createRequestThroughUi(state.page, "PHASE3-A");
    state.approvalRequestId = created.requestId;
    await expect(state.page).toHaveURL(/\/doctor-requests$/);
  });

  test("B - approval updates the list live and notification opens owner details", async () => {
    const requestId = state.approvalRequestId;
    expect(requestId).toBeTruthy();

    await state.page.goto("/doctor-requests");
    await state.page.getByRole("tab", { name: /My requests/i }).click();
    const row = state.page.locator(`[data-testid="doctor-request-row-${requestId}"]`);
    await expect(row.getByText("Pending", { exact: true })).toBeVisible();

    await reviewRequest(requestId, "approve");
    await waitForAppEvent(state.page, requestId);
    await expect(row.getByText("Approved", { exact: true })).toBeVisible({ timeout: 20_000 });
    expect(new URL(state.page.url()).pathname).toBe("/doctor-requests");

    await openNotificationAndNavigate(state.page, "Doctor request approved", requestId);
    await expect(state.page.getByRole("heading", { name: "My doctor request" })).toBeVisible();
    await expect(state.page.getByText("Approved", { exact: true }).first()).toBeVisible();
    await expectNoHorizontalOverflow(state.page, "approved details");
    await noManagerDecisionNotificationForRequest(requestId);
  });

  test("C - rejection shows the reason and notification opens owner details", async () => {
    const reason = `Phase3 E2E rejection ${Date.now()}`;
    const created = await createRequestThroughUi(state.page, "PHASE3-C");
    state.rejectionRequestId = created.requestId;

    await reviewRequest(created.requestId, "reject", reason);
    await waitForAppEvent(state.page, created.requestId);

    const row = state.page.locator(`[data-testid="doctor-request-row-${created.requestId}"]`);
    await expect(row.getByText("Rejected", { exact: true })).toBeVisible({ timeout: 20_000 });
    await expect(row.getByText(reason, { exact: true })).toBeVisible();

    await openNotificationAndNavigate(state.page, "Doctor request rejected", created.requestId);
    await expect(state.page.getByRole("heading", { name: "My doctor request" })).toBeVisible();
    await expect(
      state.page.getByTestId("doctor-request-rejection-reason"),
    ).toContainText(reason);
    await expectNoHorizontalOverflow(state.page, "rejected details");
    await noManagerDecisionNotificationForRequest(created.requestId);
  });

  test("D - one notification hub, duplicate frame deduplicated, recipient isolated", async () => {
    const created = await createRequestThroughUi(state.page, "PHASE3-D");
    state.dedupRequestId = created.requestId;

    await expect
      .poll(() => state.page.evaluate(() => window.__drE2E.notificationSockets), { timeout: 20_000 })
      .toBeGreaterThan(0);
    expect(
      await state.page.evaluate(() => window.__drE2E.notificationSockets),
      "more than one notification hub connection was opened",
    ).toBe(1);

    const before = await state.page.evaluate(() => window.__drE2E.appEvents.length);
    await state.page.evaluate(() => {
      window.__drE2EReplayNext = true;
    });
    await reviewRequest(created.requestId, "approve");
    await waitForAppEvent(state.page, created.requestId);
    await expect
      .poll(() => state.page.evaluate(() => window.__drE2E.replays), { timeout: 20_000 })
      .toBeGreaterThan(0);

    await state.page.waitForTimeout(1_500);
    const events = await state.page.evaluate(() => window.__drE2E.appEvents);
    const relevant = events.filter((event) => requestIdFromEvent(event) === created.requestId);
    expect(relevant.length, `expected one app event for ${created.requestId}`).toBe(1);
    expect(events.length).toBeGreaterThan(before);

    await noManagerDecisionNotificationForRequest(created.requestId);
    expect(state.audit.pageErrors, `page errors: ${state.audit.pageErrors.join("\n")}`).toEqual([]);
    expect(
      state.audit.consoleErrors,
      `console errors: ${state.audit.consoleErrors.join("\n")}`,
    ).toEqual([]);
    expect(
      state.audit.badApiResponses,
      `bad API responses: ${state.audit.badApiResponses.join("\n")}`,
    ).toEqual([]);
    await expectNoHorizontalOverflow(state.page, "final list state");
  });
});
