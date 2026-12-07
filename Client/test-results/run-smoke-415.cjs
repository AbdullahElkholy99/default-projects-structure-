const { chromium } = require('playwright');
const fs = require('fs');
(async () => {
  const out = { steps: [], consoleErrors: [], pageErrors: [], api: [] };
  const browser = await chromium.launch({ headless: true });
  const context = await browser.newContext({ viewport: { width: 1280, height: 800 }, ignoreHTTPSErrors: true });
  const page = await context.newPage();
  page.on('console', m => { if (m.type() === 'error') out.consoleErrors.push({ text: m.text(), loc: m.location() }); });
  page.on('pageerror', e => out.pageErrors.push(e.message));
  page.on('response', async res => {
    const u = res.url();
    if (u.includes('/api/')) {
      let body = null;
      try {
        if (u.includes('/api/visits') || u.includes('/api/auth/login')) body = (await res.text()).slice(0, 4000);
      } catch {}
      out.api.push({ m: res.request().method(), s: res.status(), u, body: u.includes('/api/auth/') ? '[REDACTED_AUTH]' : body });
    }
  });
  async function shot(name){ try{ await page.screenshot({path:'test-results/smoke-415-'+name+'.png', fullPage:true}); out.steps.push({shot:name}); }catch(e){ out.steps.push({shotFail:name,err:e.message}); } }
  async function step(name, fn){ try{ const r=await fn(); out.steps.push({name, ok:true, ...r}); }catch(e){ out.steps.push({name, ok:false, err:e.message}); } }

  try {
    await step('login', async () => {
      await page.goto('http://localhost:5173/login', { waitUntil: 'networkidle', timeout: 30000 });
      await page.fill('#login-email','admin@medreptracking.com');
      await page.fill('#login-password','Admin123!');
      await Promise.all([
        page.waitForResponse(r => r.url().includes('/api/auth/login'), { timeout: 20000 }).catch(()=>null),
        page.click('button[type=submit]')
      ]);
      await page.waitForTimeout(3000);
      await page.waitForLoadState('networkidle', { timeout: 15000 }).catch(()=>{});
      await shot('after-login');
      return { url: page.url() };
    });

    await step('open-visits', async () => {
      await page.goto('http://localhost:5173/visits', { waitUntil: 'networkidle', timeout: 30000 });
      await page.waitForTimeout(2500);
      await shot('visits-list');
      return { url: page.url(), body: (await page.evaluate(()=>document.body.innerText)).slice(0, 2500) };
    });

    await step('open-real-visit-0003', async () => {
      await page.goto('http://localhost:5173/visits/aaaaaaaa-0000-0000-0000-000000000003', { waitUntil: 'networkidle', timeout: 30000 });
      await page.waitForTimeout(2500);
      await shot('visit-0003-real');
      return { url: page.url(), body: (await page.evaluate(()=>document.body.innerText)).slice(0, 6000) };
    });

    await step('back-to-visits-real', async () => {
      await page.getByRole('button', { name: 'Back to Visits' }).click();
      await page.waitForTimeout(2000);
      await page.waitForLoadState('networkidle', { timeout: 10000 }).catch(()=>{});
      await shot('back-from-real');
      return { url: page.url() };
    });

    // Intercept details response to verify zero/decimal rendering in browser without creating data
    await step('open-visit-with-zero-and-decimals-intercepted', async () => {
      await page.route('**/api/visits/aaaaaaaa-0000-0000-0000-000000000003', async route => {
        if (route.request().method() !== 'GET') return route.continue();
        const real = await route.fetch();
        let json = {};
        try { json = await real.json(); } catch {}
        json = {
          ...json,
          id: 'aaaaaaaa-0000-0000-0000-000000000003',
          locationStatusLabel: json.locationStatusLabel || 'Valid',
          latitude: 0,
          longitude: 31.2345,
          locationAccuracyMeters: 0,
          distanceFromSavedLocationMeters: 12.3456,
          isFirstLocationCapture: false,
          visitTypeLabel: json.visitTypeLabel || 'Campaign',
          callTypeLabel: json.callTypeLabel || 'Individual',
          dayPeriodLabel: json.dayPeriodLabel || 'PM',
        };
        await route.fulfill({ status: 200, contentType: 'application/json', body: JSON.stringify(json) });
      });
      await page.goto('http://localhost:5173/visits/aaaaaaaa-0000-0000-0000-000000000003', { waitUntil: 'networkidle', timeout: 30000 });
      await page.waitForTimeout(2500);
      await shot('visit-0003-intercepted-zero-decimal');
      const body = (await page.evaluate(()=>document.body.innerText)).slice(0, 6000);
      await page.unroute('**/api/visits/aaaaaaaa-0000-0000-0000-000000000003');
      return { url: page.url(), body };
    });

  } catch (e) {
    out.fatal = e.message;
  }

  fs.writeFileSync('test-results/smoke-415-details.json', JSON.stringify(out, null, 2));
  console.log('DONE');
  console.log('STEPS=' + JSON.stringify(out.steps.map(s=>({name:s.name,ok:s.ok,url:s.url,err:s.err,shot:s.shot}))));
  console.log('CONSOLE=' + JSON.stringify(out.consoleErrors));
  console.log('PAGEERR=' + JSON.stringify(out.pageErrors));
  const rel = out.api.filter(a=>a.u.includes('/api/visits')||a.u.includes('/api/auth/login'));
  console.log('API=' + JSON.stringify(rel.map(a=>({m:a.m,s:a.s,u:a.u,body:a.body}))));
  await browser.close();
})();
