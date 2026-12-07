import { test, expect } from "@playwright/test";

// Dedicated E2E-only accounts. Credentials are supplied at runtime so no
// secrets are stored in this repository or in test artifacts.
function requireEnv(name) {
  const value = process.env[name];
  if (!value) throw new Error(`Missing required environment variable ${name}`);
  return value;
}

const API_BASE = (process.env.E2E_API_BASE || "https://localhost:7081").replace(/\/+$/, "");
const MANAGER_EMAIL = requireEnv("E2E_NOTIF_MANAGER_EMAIL");
const MANAGER_PASSWORD = requireEnv("E2E_NOTIF_MANAGER_PASSWORD");
const MEDREP_EMAIL = requireEnv("E2E_NOTIF_MEDREP_EMAIL");
const MEDREP_PASSWORD = requireEnv("E2E_NOTIF_MEDREP_PASSWORD");
const ADMIN_EMAIL = requireEnv("E2E_NOTIF_ADMIN_EMAIL");
const ADMIN_PASSWORD = requireEnv("E2E_NOTIF_ADMIN_PASSWORD");

const RUN_TAG = `E2EN2-${Date.now()}`;
const PAGE_SIZE = 20;

const state = {
  api: null,
  tokens: {},
  lookups: null,
  contacts: [],
  notificationIds: { manager: [], medrep: [], admin: [] },
  audit: { consoleErrors: [], pageErrors: [], badResponses: [], rateLimitedResponses: [], warnings: [], websocketEvents: [] },
};

async function loginViaApi(email, password) {
  let res = await state.api.post(`${API_BASE}/api/auth/login`, {
    data: { email, password },
  });
  if (res.status() === 429) {
    await new Promise((resolve) => setTimeout(resolve, 65_000));
    res = await state.api.post(`${API_BASE}/api/auth/login`, {
      data: { email, password },
    });
  }
  expect(res.ok(), `login failed for ${email}: ${res.status()}`).toBeTruthy();
  const body = await res.json();
  const token = body?.tokens?.accessToken || body?.data?.tokens?.accessToken;
  expect(token, "access token missing from login response").toBeTruthy();
  return token;
}

async function apiGet(token, path) {
  const res = await state.api.get(`${API_BASE}${path}`, {
    headers: { Authorization: `Bearer ${token}` },
  });
  return { status: res.status(), body: await res.json().catch(() => null) };
}

async function apiPost(token, path, data) {
  return state.api.post(`${API_BASE}${path}`, {
    headers: { Authorization: `Bearer ${token}`, "Content-Type": "application/json" },
    data,
  });
}

async function apiDelete(token, path) {
  return state.api.delete(`${API_BASE}${path}`, {
    headers: { Authorization: `Bearer ${token}` },
  });
}

async function waitForNotification(token, predicate, timeout = 15_000) {
  const started = Date.now();
  while (Date.now() - started < timeout) {
    const { body } = await apiGet(token, "/api/notifications?pageNumber=1&pageSize=200");
    const found = (body?.items || []).find(predicate);
    if (found) return found;
    await new Promise((r) => setTimeout(r, 500));
  }
  return null;
}

async function createContact(index, tag = "GEN") {
  const name = `${RUN_TAG}-${tag}-${index}-${Date.now()}`;
  const res = await apiPost(state.tokens.medrep, "/api/contacts", {
    name,
    nameAr: name,
    account: "E2E Clinic",
    specialtyId: state.lookups.specialtyId,
    regionId: state.lookups.regionId,
    address: "E2E Address",
    grade: "A",
    shift: "AM",
    phone: `010${String(Date.now() + index).slice(-8)}`,
  });
  expect(res.ok(), `contact create failed: ${res.status()} ${await res.text()}`).toBeTruthy();
  const contact = await res.json();
  state.contacts.push({ id: contact.id, name });

  // Track every notification this workflow creates, including the side effect
  // on seeded SuperAdmin accounts, so cleanup can be exact and supported.
  const managerNotif = await waitForNotification(
    state.tokens.manager,
    (n) => (n.data || "").includes(contact.id),
  );
  expect(managerNotif, `manager notification missing for contact ${contact.id}`).toBeTruthy();
  state.notificationIds.manager.push(managerNotif.id);

  const adminNotif = await waitForNotification(
    state.tokens.admin,
    (n) => (n.data || "").includes(contact.id),
    5_000,
  );
  if (adminNotif) state.notificationIds.admin.push(adminNotif.id);

  return { contact, managerNotif };
}

async function loginInBrowser(page, email, password) {
  // The API applies a fixed-window auth rate limit per caller IP. Other local
  // test runs share that IP, so retry a throttled login within a bounded time.
  for (let attempt = 1; attempt <= 3; attempt += 1) {
    let throttled = false;
    const onResponse = (res) => {
      if (res.status() === 429 && res.url().includes("/api/auth/")) throttled = true;
    };
    page.on("response", onResponse);

    // Access tokens are memory-only; clear persisted refresh tokens so a second
    // login in the same page cannot silently reuse the previous session.
    await page.goto("/login");
    await page.evaluate(() => { localStorage.clear(); sessionStorage.clear(); });
    await page.goto("/login");
    await page.getByLabel("Email", { exact: true }).fill(email);
    await page.getByLabel("Password", { exact: true }).fill(password);
    await page.getByRole("button", { name: /sign in/i }).click();

    try {
      // The app may restore a previously requested route after login.
      await page.waitForURL(/\/(dashboard|notifications)(\?|$)/, { timeout: 30_000 });
      page.off("response", onResponse);
      return;
    } catch (error) {
      page.off("response", onResponse);
      if (throttled && attempt < 3) {
        await new Promise((resolve) => setTimeout(resolve, 65_000));
        continue;
      }
      throw error;
    }
  }
}

async function openNotificationsPage(page, email, password) {
  for (let attempt = 0; attempt < 2; attempt += 1) {
    await page.goto("/notifications");
    try {
      await expect(page.getByRole("heading", { name: "Notifications" })).toBeVisible({
        timeout: 15_000,
      });
      return;
    } catch (error) {
      if (page.url().includes("/login") && attempt === 0) {
        await loginInBrowser(page, email, password);
        continue;
      }
      throw error;
    }
  }
}

function notificationRows(page) {
  return page.locator("div.border-b.border-surface-border.p-4");
}

function attachAudit(page) {
  page.on("pageerror", (e) => state.audit.pageErrors.push(e.message));
  page.on("console", (msg) => {
    if (msg.type() === "error") state.audit.consoleErrors.push(msg.text());
    if (msg.type() === "warning") state.audit.warnings.push(msg.text());
  });
  page.on("response", (res) => {
    const url = res.url();
    if (res.status() === 429) state.audit.rateLimitedResponses.push(url);
    if (!url.includes("/api/notifications") && !url.includes("/hubs/notifications")) return;
    if (res.status() >= 400) state.audit.badResponses.push(`${res.status()} ${url}`);
  });
  page.on("websocket", (ws) => {
    if (!ws.url().includes("/hubs/notifications")) return;
    state.audit.websocketEvents.push(`opened:${ws.url()}`);
    ws.on("closecode", (code) => state.audit.websocketEvents.push(`closed:${code}`));
  });
}

// Test-only WebSocket monitor. It can replay one received SignalR frame so the
// frontend's at-least-once deduplication path is exercised without changing
// production delivery semantics.
function installWebSocketMonitor() {
  const NativeWebSocket = window.WebSocket;
  window.__e2eWs = { sockets: 0, replays: 0, received: 0, appEvents: 0, instances: [] };
  window.addEventListener("app:notification", () => { window.__e2eWs.appEvents += 1; });
  window.WebSocket = class extends NativeWebSocket {
    constructor(url, protocols) {
      super(url, protocols);
      if (String(this.url).includes("/hubs/notifications")) {
        window.__e2eWs.sockets += 1;
        window.__e2eWs.instances.push(this);
      }
      this.addEventListener("message", (event) => {
        if (typeof event.data !== "string" || !this.url.includes("/hubs/notifications")) return;
        window.__e2eWs.received += 1;
        if (
          window.__e2eReplayNext === true &&
          event.data.includes("ReceiveNotification")
        ) {
          window.__e2eReplayNext = false;
          window.__e2eWs.replays += 1;
          const copy = event.data;
          setTimeout(() => {
            this.dispatchEvent(new MessageEvent("message", { data: copy }));
          }, 250);
        }
      });
    }
  };
}

test.describe("Notification browser E2E - remaining scenarios", () => {
  test.describe.configure({ mode: "serial" });

  test.beforeAll(async ({ playwright }) => {
    test.info().setTimeout(240_000);
    state.api = await playwright.request.newContext({ ignoreHTTPSErrors: true });
    state.tokens.manager = await loginViaApi(MANAGER_EMAIL, MANAGER_PASSWORD);
    state.tokens.medrep = await loginViaApi(MEDREP_EMAIL, MEDREP_PASSWORD);
    state.tokens.admin = await loginViaApi(ADMIN_EMAIL, ADMIN_PASSWORD);

    const lookupsRes = await state.api.get(`${API_BASE}/api/contacts/lookups`, {
      headers: { Authorization: `Bearer ${state.tokens.medrep}` },
    });
    expect(lookupsRes.ok()).toBeTruthy();
    const lookups = await lookupsRes.json();
    state.lookups = {
      specialtyId: lookups?.specialties?.[0]?.id,
      regionId: lookups?.regions?.[0]?.id,
    };
    expect(state.lookups.specialtyId && state.lookups.regionId).toBeTruthy();
  });

  test.afterAll(async () => {
    if (!state.api) return;
    const summary = {
      runTag: RUN_TAG,
      contactsCreated: state.contacts.map((c) => ({ id: c.id, name: c.name })),
      notificationsDeleted: {},
    };
    for (const [owner, ids] of Object.entries(state.notificationIds)) {
      const deleted = [];
      for (const id of [...new Set(ids)]) {
        const res = await apiDelete(state.tokens[owner], `/api/notifications/${id}`);
        if (res.ok() || res.status() === 404) deleted.push(id);
      }
      summary.notificationsDeleted[owner] = deleted;
    }
    test.info().annotations.push({
      type: "e2e-cleanup",
      description: JSON.stringify(summary),
    });
    await state.api.dispose();
  });

  test("Scenario 1 - mark all as read persists in backend", async ({ page }) => {
    test.setTimeout(180_000);
    attachAudit(page);

    for (let i = 1; i <= 3; i += 1) await createContact(i, "MARKALL");

    const unreadBefore = await apiGet(state.tokens.manager, "/api/notifications/unread-count");
    expect(unreadBefore.body).toBeGreaterThanOrEqual(3);

    await loginInBrowser(page, MANAGER_EMAIL, MANAGER_PASSWORD);
    await page.goto("/notifications");
    await expect(page.getByRole("heading", { name: "Notifications" })).toBeVisible();
    await page.getByRole("button", { name: "Mark all as read" }).click();

    await expect.poll(async () => {
      const { body } = await apiGet(state.tokens.manager, "/api/notifications/unread-count");
      return body;
    }, { timeout: 20_000 }).toBe(0);

    for (const id of state.notificationIds.manager.slice(-3)) {
      const { body } = await apiGet(state.tokens.manager, `/api/notifications/${id}`);
      expect(body.isRead).toBeTruthy();
      expect(body.readAt).toBeTruthy();
    }

    await page.reload();
    // Verify persisted backend state; the SPA may need a moment to restore its
    // in-memory access token after a full reload.
    await expect.poll(async () => {
      const { body } = await apiGet(state.tokens.manager, "/api/notifications/unread-count");
      return body;
    }).toBe(0);
  });

  test("Scenario 2 - pagination, ordering and boundaries", async ({ page }) => {
    test.setTimeout(300_000);
    attachAudit(page);

    for (let i = 1; i <= 20; i += 1) await createContact(i, "PAGE");

    await expect.poll(async () => {
      const { body } = await apiGet(
        state.tokens.manager,
        `/api/notifications?pageNumber=1&pageSize=${PAGE_SIZE}`,
      );
      return body?.totalCount ?? 0;
    }, { timeout: 30_000 }).toBeGreaterThan(PAGE_SIZE);

    const pageRequests = [];
    page.on("response", (res) => {
      if (res.url().includes("/api/notifications?") && res.url().includes("pageNumber"))
        pageRequests.push(res.url());
    });

    await loginInBrowser(page, MANAGER_EMAIL, MANAGER_PASSWORD);
    await page.goto("/notifications");
    await expect(page.getByText(/Page 1 of \d+/)).toBeVisible();

    const first = await apiGet(state.tokens.manager, `/api/notifications?pageNumber=1&pageSize=${PAGE_SIZE}`);
    const second = await apiGet(state.tokens.manager, `/api/notifications?pageNumber=2&pageSize=${PAGE_SIZE}`);
    expect(first.body.items.length).toBe(PAGE_SIZE);
    expect(second.body.items.length).toBeGreaterThan(0);

    const times = first.body.items.map((n) => Date.parse(n.createdAt));
    expect([...times].sort((a, b) => b - a)).toEqual(times);
    const ids = [...first.body.items, ...second.body.items].map((n) => n.id);
    expect(new Set(ids).size).toBe(ids.length);

    await page.getByRole("button", { name: "Next" }).click();
    await expect(page.getByText(/Page 2 of \d+/)).toBeVisible();
    await page.getByRole("button", { name: "Previous" }).click();
    await expect(page.getByText(/Page 1 of \d+/)).toBeVisible();
    await expect(page.getByRole("button", { name: "Previous" })).toBeDisabled();

    // Empty final page is handled by the API/UI boundary.
    const empty = await apiGet(state.tokens.manager, `/api/notifications?pageNumber=3&pageSize=${PAGE_SIZE}`);
    expect(empty.body.items).toEqual([]);
    expect(pageRequests.length).toBeGreaterThan(0);
  });

  test("Scenario 3 - unread-only filter", async ({ page }) => {
    test.setTimeout(180_000);
    attachAudit(page);

    let unreadOnlyRequestSeen = false;
    page.on("request", (req) => {
      if (req.url().includes("/api/notifications?") && req.url().includes("unreadOnly=true"))
        unreadOnlyRequestSeen = true;
    });

    await loginInBrowser(page, MANAGER_EMAIL, MANAGER_PASSWORD);
    await page.goto("/notifications");
    await page.getByRole("button", { name: "Unread only" }).click();
    await expect(page.getByRole("button", { name: "Show all" })).toBeVisible();
    await expect.poll(() => unreadOnlyRequestSeen, { timeout: 15_000 }).toBeTruthy();

    const unreadApi = await apiGet(
      state.tokens.manager,
      `/api/notifications?pageNumber=1&pageSize=${PAGE_SIZE}&unreadOnly=true`,
    );
    expect(unreadApi.body.items.every((n) => !n.isRead)).toBeTruthy();
    expect(unreadApi.body.items.length).toBeGreaterThan(0);

    const target = unreadApi.body.items[0];
    await page.getByRole("button", { name: "Mark read" }).first().click();
    await expect.poll(async () => {
      const { body } = await apiGet(state.tokens.manager, `/api/notifications/${target.id}`);
      return body.isRead;
    }).toBeTruthy();
    await expect(page.getByText(target.message, { exact: false })).toHaveCount(0);

    await page.getByRole("button", { name: "Show all" }).click();
    await expect(page.getByRole("button", { name: "Unread only" })).toBeVisible();
    await expect(page.getByText(target.message, { exact: false })).toBeVisible();
  });

  test("Scenario 4 - delete only test-owned notification", async ({ page }) => {
    test.setTimeout(180_000);
    attachAudit(page);

    const { contact, managerNotif } = await createContact(1, "DELETE");
    // Another user's test-created notification must remain untouched.
    const otherUserNotifId = state.notificationIds.admin[0];

    let deletedId = null;
    const deleteRequests = [];
    page.on("request", (req) => {
      if (req.method() !== "DELETE") return;
      deleteRequests.push(req.url());
      const match = req.url().match(/\/api\/notifications\/([0-9a-f-]+)/i);
      if (match) deletedId = match[1];
    });

    await loginInBrowser(page, MANAGER_EMAIL, MANAGER_PASSWORD);
    await page.goto("/notifications");
    const row = notificationRows(page).filter({ hasText: contact.name });
    await expect(row).toHaveCount(1);
    const deleteButton = row.getByRole("button", { name: "Delete", exact: true });
    await expect(deleteButton).toHaveCount(1);
    await expect(deleteButton).toHaveText("Delete");
    await deleteButton.click();
    await expect(notificationRows(page).filter({ hasText: contact.name })).toHaveCount(0);

    test.info().annotations.push({
      type: "delete-requests",
      description: JSON.stringify(deleteRequests),
    });
    expect(deletedId, "UI did not issue a notification DELETE request").toBeTruthy();
    test.info().annotations.push({
      type: "delete-ids",
      description: JSON.stringify({ apiTrackedId: managerNotif.id, uiDeletedId: deletedId }),
    });

    // The list query is the UI's source of truth; poll until the backend has
    // committed the soft delete, then confirm by-ID also rejects the record.
    await expect.poll(async () => {
      const list = await apiGet(state.tokens.manager, "/api/notifications?pageNumber=1&pageSize=200");
      return list.body.items.some((n) => n.id === deletedId);
    }, { timeout: 15_000 }).toBeFalsy();

    await expect.poll(async () => {
      const response = await apiGet(state.tokens.manager, `/api/notifications/${deletedId}`);
      return response.status;
    }, { timeout: 15_000 }).toBe(404);

    if (otherUserNotifId) {
      const untouched = await apiGet(state.tokens.admin, `/api/notifications/${otherUserNotifId}`);
      expect(untouched.status).toBe(200);
    }
  });

  test("Scenario 5 - action URL navigation and protection", async ({ page }) => {
    test.setTimeout(180_000);
    attachAudit(page);

    // Create a contact-approved notification (different type) for the medrep.
    const approvalTarget = state.contacts.find((c) => c.name.includes("MARKALL"));
    const approveRes = await apiPost(
      state.tokens.manager,
      `/api/contacts/${approvalTarget.id}/approve`,
      {},
    );
    if (!approveRes.ok()) {
      test.info().annotations.push({
        type: "info",
        description: `contact approve returned ${approveRes.status()}`,
      });
    }
    const approved = await waitForNotification(
      state.tokens.medrep,
      (n) => (n.data || "").includes(approvalTarget.id) && n.type === "ContactApproved",
    );
    expect(approved, "medrep should receive ContactApproved notification").toBeTruthy();
    state.notificationIds.medrep.push(approved.id);
    expect(approved.actionUrl).toBe("/contacts");

    await loginInBrowser(page, MANAGER_EMAIL, MANAGER_PASSWORD);
    await page.getByRole("button", { name: "Notifications" }).click();
    await page.getByRole("button", { name: /Contact approval requested/ }).first().click();
    await expect(page).toHaveURL(/\/contacts$/);
    await expect(page.getByRole("heading", { name: "My contacts" })).toBeVisible();

    await loginInBrowser(page, MEDREP_EMAIL, MEDREP_PASSWORD);
    await page.getByRole("button", { name: "Notifications" }).click();
    await page.getByRole("button", { name: /Contact approved/ }).first().click();
    await expect(page).toHaveURL(/\/contacts$/);
    await expect(page.getByRole("heading", { name: "My contacts" })).toBeVisible();

    // Protected destination remains protected for the MedRep role.
    await page.goto("/admin/user-management");
    await expect(page).not.toHaveURL(/user-management/);
  });

  test("Scenario 6 - SignalR reconnection and resynchronization", async ({ browser }) => {
    test.setTimeout(180_000);
    const context = await browser.newContext({ ignoreHTTPSErrors: true });
    await context.addInitScript(installWebSocketMonitor);
    const page = await context.newPage();
    attachAudit(page);

    await loginInBrowser(page, MANAGER_EMAIL, MANAGER_PASSWORD);
    await page.goto("/notifications");
    await expect.poll(() => page.evaluate(() => window.__e2eWs?.received || 0), {
      timeout: 20_000,
    }).toBeGreaterThan(0);

    const beforeReconnect = await page.evaluate(() => window.__e2eWs.sockets);

    // Controlled transport interruption while a notification is created
    // server-side. Closing the socket is what triggers automatic reconnect;
    // Playwright's offline toggle alone does not close an established WS.
    await page.evaluate(() => {
      window.__e2eWs.instances.forEach((ws) => ws.close());
    });
    const { contact } = await createContact(1, "RECONNECT");

    await expect.poll(() => page.evaluate(() => window.__e2eWs?.sockets || 0), {
      timeout: 45_000,
    }).toBeGreaterThan(beforeReconnect);

    // REST/query synchronization on reconnect surfaces the missed notification.
    await expect(
      notificationRows(page).filter({ hasText: contact.name }),
    ).toHaveCount(1, { timeout: 20_000 });

    const { body } = await apiGet(
      state.tokens.manager,
      `/api/notifications?pageNumber=1&pageSize=200&unreadOnly=true`,
    );
    expect(body.items.filter((n) => (n.data || "").includes(contact.id)).length).toBe(1);

    await context.close();
  });

  test("Scenario 7 - duplicate SignalR event handling", async ({ browser }) => {
    test.setTimeout(180_000);
    const context = await browser.newContext({ ignoreHTTPSErrors: true });
    await context.addInitScript(installWebSocketMonitor);
    const page = await context.newPage();
    attachAudit(page);

    await loginInBrowser(page, MANAGER_EMAIL, MANAGER_PASSWORD);
    await page.goto("/notifications");
    await expect.poll(() => page.evaluate(() => window.__e2eWs?.received || 0), {
      timeout: 20_000,
    }).toBeGreaterThan(0);

    await page.evaluate(() => { window.__e2eReplayNext = true; });
    const { contact } = await createContact(1, "DUPLICATE");

    await expect.poll(() => page.evaluate(() => window.__e2eWs?.replays || 0), {
      timeout: 20_000,
    }).toBe(1);

    // Two identical SignalR frames must produce one application notification
    // event (frontend dedup set) and one list row.
    await expect.poll(() => page.evaluate(() => window.__e2eWs?.appEvents || 0), {
      timeout: 10_000,
    }).toBe(1);
    await expect(
      notificationRows(page).filter({ hasText: contact.name }),
    ).toHaveCount(1);

    const unread = await apiGet(state.tokens.manager, "/api/notifications/unread-count");
    expect(unread.body).toBeGreaterThanOrEqual(1);

    await context.close();
  });

  test("Scenario 8 - console, network and layout audit", async ({ page }) => {
    test.setTimeout(300_000);
    attachAudit(page);

    await loginInBrowser(page, MANAGER_EMAIL, MANAGER_PASSWORD);
    await openNotificationsPage(page, MANAGER_EMAIL, MANAGER_PASSWORD);

    const overflow = await page.evaluate(() => ({
      scrollWidth: document.documentElement.scrollWidth,
      innerWidth: window.innerWidth,
    }));
    expect(overflow.scrollWidth, "horizontal overflow on Notifications page").toBeLessThanOrEqual(
      overflow.innerWidth + 1,
    );

    const isExtension = (msg) => /chrome-extension|moz-extension|edge-extension/i.test(msg);
    const expectedSignalRNoise = (msg) =>
      /Connection lost|Failed to connect|WebSocket closed|attempting to reconnect/i.test(msg);
    // The local API throttles auth to 10 requests/minute per IP. When a login
    // in this suite is throttled, the browser logs a 429 and a SignalR
    // negotiation error; those are infrastructure noise, not app defects.
    const rateLimitNoise = (msg) =>
      state.audit.rateLimitedResponses.length > 0 &&
      (/429 \(\)|TooManyRequests|stopped during negotiation/i.test(msg));

    const appConsoleErrors = state.audit.consoleErrors.filter(
      (m) => !isExtension(m) && !expectedSignalRNoise(m) && !rateLimitNoise(m),
    );
    const appPageErrors = state.audit.pageErrors.filter((m) => !isExtension(m));
    const appBadResponses = state.audit.badResponses.filter((m) => !m.includes("404"));

    test.info().annotations.push({
      type: "browser-audit",
      description: JSON.stringify({
        consoleErrors: appConsoleErrors,
        pageErrors: appPageErrors,
        badNotificationResponses: appBadResponses,
        rateLimitedResponses: state.audit.rateLimitedResponses,
        warnings: state.audit.warnings.filter((m) => !isExtension(m)).slice(0, 20),
        websocketEvents: state.audit.websocketEvents.length,
      }),
    });

    expect(appPageErrors, `Page errors: ${appPageErrors.join("\n")}`).toEqual([]);
    expect(appConsoleErrors, `Console errors: ${appConsoleErrors.join("\n")}`).toEqual([]);
    expect(appBadResponses, `Notification API failures: ${appBadResponses.join("\n")}`).toEqual([]);
  });
});
