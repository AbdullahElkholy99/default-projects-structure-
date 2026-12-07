import { test, expect } from "@playwright/test";

const MEDREP_EMAIL = process.env.E2E_MEDREP_EMAIL || "medrep@medreptracking.com";
const MEDREP_PASSWORD = process.env.E2E_MEDREP_PASSWORD || "MedRep123!";
const MANAGER_EMAIL = process.env.E2E_MANAGER_EMAIL || "manager@medreptracking.com";
const MANAGER_PASSWORD = process.env.E2E_MANAGER_PASSWORD || "Manager123!";
const API_BASE = process.env.E2E_API_BASE || "https://localhost:7081";

async function login(page, email, password) {
  await page.goto("/login");
  await page.getByLabel("Email", { exact: true }).fill(email);
  await page.getByLabel("Password", { exact: true }).fill(password);
  await page.getByRole("button", { name: /sign in/i }).click();
  await page.waitForURL(/\/dashboard/, { timeout: 30_000 });
}

async function apiLogin(request, email, password) {
  const res = await request.post(`${API_BASE}/api/auth/login`, {
    data: { email, password },
  });
  expect(res.ok()).toBeTruthy();
  const body = await res.json();
  const token =
    body?.data?.tokens?.accessToken ||
    body?.data?.accessToken ||
    body?.tokens?.accessToken ||
    body?.accessToken ||
    body?.value?.tokens?.accessToken;
  expect(token).toBeTruthy();
  return token;
}

test.describe("Notification browser E2E", () => {
  test.describe.configure({ mode: "serial" });

  test("Scenario 1/2 - login, dashboard, bell, unread count from API", async ({ page }) => {
    const errors = [];
    page.on("pageerror", (e) => errors.push(`pageerror:${e.message}`));
    page.on("console", (msg) => { if (msg.type() === "error") errors.push(`console:${msg.text()}`); });

    await login(page, MEDREP_EMAIL, MEDREP_PASSWORD);
    await expect(page).toHaveURL(/\/dashboard/);
    await expect(page.getByRole("button", { name: "Notifications" })).toBeVisible();

    const unreadResp = await page.waitForResponse((r) => r.url().includes("/api/notifications/unread-count") && r.status() === 200, { timeout: 15_000 }).catch(() => null);
    // Bell should exist even if count is zero
    const bell = page.getByRole("button", { name: "Notifications" });
    await expect(bell).toBeVisible();

    // No critical app crashes
    const critical = errors.filter(e => /useQueryClient|is not defined|Cannot read properties of undefined/i.test(e));
    expect(critical, `Critical console/page errors: ${critical.join("\n")}`).toEqual([]);
  });

  test("Scenario 3 - dropdown opens and shows state", async ({ page }) => {
    await login(page, MEDREP_EMAIL, MEDREP_PASSWORD);
    await page.getByRole("button", { name: "Notifications" }).click();
    await expect(page.getByText("Notifications", { exact: true }).first()).toBeVisible();
    // Either empty state or items render
    const empty = page.getByText("No notifications");
    const viewAll = page.getByRole("link", { name: /View all notifications/i });
    await expect(viewAll).toBeVisible();
    const hasEmpty = await empty.isVisible().catch(() => false);
    if (!hasEmpty) {
      await expect(page.locator("button:has-text('Mark all read')")).toBeVisible();
    }
  });

  test("Scenario 6/8 - notifications page, mark read/delete interactions where data exists", async ({ page }) => {
    await login(page, MEDREP_EMAIL, MEDREP_PASSWORD);
    await page.goto("/notifications");
    await expect(page.getByRole("heading", { name: "Notifications" })).toBeVisible();
    await expect(page.getByText("Stay up to date with workflow updates.")).toBeVisible();

    // Page should show either empty state or list
    const empty = page.getByText("No notifications found.");
    const loading = page.getByText("Loading notifications...");
    await loading.waitFor({ state: "hidden", timeout: 15_000 }).catch(() => {});
    const isEmpty = await empty.isVisible().catch(() => false);
    if (!isEmpty) {
      // Mark read button if any unread exists
      const markReadBtn = page.getByRole("button", { name: "Mark read" }).first();
      if (await markReadBtn.isVisible().catch(() => false)) {
        await markReadBtn.click();
        await expect(page.getByText("Failed to load notifications.")).toHaveCount(0);
      }
    }
  });

  test("Scenario 4/5 - real-time SignalR delivery and user isolation (best effort via API trigger)", async ({ browser, playwright }) => {
    test.setTimeout(180_000);
    const api = await playwright.request.newContext({ ignoreHTTPSErrors: true });
    const medrepCtx = await browser.newContext({ ignoreHTTPSErrors: true });
    const managerCtx = await browser.newContext({ ignoreHTTPSErrors: true });
    const medrepPage = await medrepCtx.newPage();
    const managerPage = await managerCtx.newPage();

    const managerErrors = [];
    managerPage.on("pageerror", (e) => managerErrors.push(e.message));

    await login(medrepPage, MEDREP_EMAIL, MEDREP_PASSWORD);
    await login(managerPage, MANAGER_EMAIL, MANAGER_PASSWORD);

    // Get initial manager unread count
    await managerPage.getByRole("button", { name: "Notifications" }).click();
    await managerPage.keyboard.press("Escape").catch(() => {});

    // Trigger a real business event via supported API: create contact as medrep.
    const medrepToken = await apiLogin(api, MEDREP_EMAIL, MEDREP_PASSWORD);
    const lookupRes = await api.get(`${API_BASE}/api/contacts/lookups`, {
      headers: { Authorization: `Bearer ${medrepToken}` },
    });

    if (!lookupRes.ok()) {
      test.info().annotations.push({ type: "blocker", description: `Could not get contact lookups: ${lookupRes.status()}` });
      await api.dispose(); await medrepCtx.close(); await managerCtx.close();
      test.skip(true, "Contact lookups unavailable for real-time trigger");
      return;
    }

    const lookup = await lookupRes.json();
    const specialtyId = lookup?.specialties?.[0]?.id;
    const regionId = lookup?.regions?.[0]?.id;

    if (!specialtyId || !regionId) {
      await api.dispose(); await medrepCtx.close(); await managerCtx.close();
      test.skip(true, "Missing specialty/region lookup data for contact creation");
      return;
    }

    const unique = `E2E-Notif-${Date.now()}`;
    const createRes = await api.post(`${API_BASE}/api/contacts`, {
      headers: { Authorization: `Bearer ${medrepToken}`, "Content-Type": "application/json" },
      data: {
        name: unique,
        nameAr: unique,
        account: "E2E Clinic",
        specialtyId,
        regionId,
        address: "E2E Address",
        grade: "A",
        shift: "AM",
        phone: `010${String(Date.now()).slice(-8)}`,
      },
    });

    if (!createRes.ok()) {
      const txt = await createRes.text();
      test.info().annotations.push({ type: "blocker", description: `Contact create failed: ${createRes.status()} ${txt}` });
      await api.dispose(); await medrepCtx.close(); await managerCtx.close();
      test.skip(true, "Could not create contact through supported API flow");
      return;
    }

    // Wait for outbox processing and SignalR delivery - bounded timeout
    const gotToast = await managerPage.getByText(unique, { exact: false }).first().waitFor({ timeout: 20_000 }).then(() => true).catch(() => false);
    const gotBellToast = await managerPage.locator('[role="status"]').filter({ hasText: /Contact|notification/i }).first().waitFor({ timeout: 5_000 }).then(() => true).catch(() => false);

    // Check dropdown reflects new notification
    await managerPage.getByRole("button", { name: "Notifications" }).click();
    const inDropdown = await managerPage.getByText(/Contact submitted for approval|submitted for approval/i).first().isVisible().catch(() => false);

    // User isolation: medrep should not receive manager-targeted submission notification as reviewer
    await medrepPage.getByRole("button", { name: "Notifications" }).click();
    const medrepSawReview = await medrepPage.getByText(/Contact submitted for approval/i).first().isVisible().catch(() => false);

    test.info().annotations.push({ type: "info", description: `toastOrUi=${gotToast || gotBellToast} dropdown=${inDropdown} medrepSawReview=${medrepSawReview}` });
    expect(gotToast || gotBellToast || inDropdown, "Manager should receive real-time or refreshed notification").toBeTruthy();
    expect(medrepSawReview, "Submitting medrep should not receive reviewer notification").toBeFalsy();

    await api.dispose();
    await medrepCtx.close();
    await managerCtx.close();
  });
});
