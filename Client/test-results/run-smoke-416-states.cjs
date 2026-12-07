const { chromium } = require('playwright');
const fs = require('fs');

(async () => {
  const out = { steps: [], consoleErrors: [], pageErrors: [], api: [], dom: {} };
  const browser = await chromium.launch({ headless: true });
  const context = await browser.newContext({ viewport: { width: 1280, height: 800 }, ignoreHTTPSErrors: true });
  const page = await context.newPage();
  page.on('console', m => { if (m.type()==='error') out.consoleErrors.push(m.text()); });
  page.on('pageerror', e => out.pageErrors.push(e.message));
  page.on('response', async res => {
    const u = res.url();
    if (u.includes('/api/visits')) {
      let body = null;
      try { body = (await res.text()).slice(0, 3000); } catch {}
      out.api.push({ m: res.request().method(), s: res.status(), u, body });
    }
  });

  async function login() {
    await page.goto('http://localhost:5173/login', { waitUntil: 'networkidle', timeout: 30000 });
    await page.fill('#login-email','admin@medreptracking.com');
    await page.fill('#login-password','Admin123!');
    await Promise.all([
      page.waitForResponse(r => r.url().includes('/api/auth/login'), { timeout: 20000 }).catch(()=>null),
      page.click('button[type=submit]')
    ]);
    await page.waitForTimeout(3000);
  }

  async function shot(name){ try{ await page.screenshot({path:`test-results/smoke-416-states-${name}.png`, fullPage:true}); out.steps.push({shot:name}); }catch(e){ out.steps.push({shotFail:name,err:e.message}); } }

  try {
    await login();

    // inspect sorting/pagination controls
    await page.goto('http://localhost:5173/visits', { waitUntil: 'networkidle', timeout: 30000 });
    await page.waitForTimeout(2500);
    out.dom.sortableHeaders = await page.evaluate(() => Array.from(document.querySelectorAll('th')).map(th => ({ text: (th.innerText||'').trim(), clickable: !!th.onclick, role: th.getAttribute('role'), hasButton: !!th.querySelector('button,[role="button"]'), ariaSort: th.getAttribute('aria-sort'), cursor: getComputedStyle(th).cursor })));
    out.dom.pagination = await page.evaluate(() => {
      const btns = Array.from(document.querySelectorAll('button')).map(b=>({text:(b.innerText||'').trim(), disabled:b.disabled, aria:b.getAttribute('aria-label')}));
      return { buttons: btns.filter(b=>/next|prev|page|previous/i.test(b.text)||/next|prev|page/i.test(b.aria||'')), allButtonTexts: btns.map(b=>b.text) };
    });
    out.dom.pageInfoText = await page.evaluate(() => (document.body.innerText.match(/Showing[^\n]+visits/gi)||[]));
    await shot('baseline');

    // LOADING: delay first list request after reload/navigation trigger
    let delayedOnce = false;
    await page.route('**/api/visits?**', async route => {
      if (route.request().method() === 'GET' && route.request().url().includes('pageNumber=1') && route.request().url().includes('pageSize=20') && !delayedOnce && route.request().url().includes('sortBy=visitDate')) {
        // only delay initial baseline-like call once? better target next explicit trigger
        return route.continue();
      }
      return route.continue();
    });
    // better: targeted delay on next call
    let loadingDeferred;
    await page.unroute('**/api/visits?**').catch(()=>{});
    await page.route('**/api/visits?**', async route => {
      if (route.request().method() === 'GET' && !delayedOnce && route.request().url().includes('sortBy=visitDate')) {
        delayedOnce = true;
        await new Promise(r => setTimeout(r, 2500));
      }
      return route.continue();
    });
    await page.getByRole('button', { name: 'Clear Filters' }).click().catch(()=>{});
    await page.waitForTimeout(300);
    const loadingVisible = await page.locator('text=Loading visits...').first().isVisible().catch(()=>false);
    await shot('loading-capture-attempt');
    await page.waitForTimeout(3000);
    out.steps.push({ name:'loading', loadingVisible, note:'captured during delayed /api/visits response' });
    await page.unroute('**/api/visits?**').catch(()=>{});

    // EMPTY
    await page.route('**/api/visits?**', async route => {
      if (route.request().method() === 'GET') {
        return route.fulfill({ status: 200, contentType: 'application/json', body: JSON.stringify({ items: [], pageNumber: 1, pageSize: 20, totalCount: 0, totalPages: 1, hasNextPage: false }) });
      }
      return route.continue();
    });
    await page.fill('input[aria-label="Search visits"]', 'zzzz-no-match-mock');
    await page.waitForTimeout(1200);
    await page.waitForLoadState('networkidle', { timeout: 10000 }).catch(()=>{});
    await shot('empty');
    out.steps.push({ name:'empty', body: (await page.evaluate(()=>document.body.innerText)).slice(0,2000), pageInfo: (await page.evaluate(()=> (document.body.innerText.match(/Showing[^\n]+visits/gi)||[]))) });
    await page.unroute('**/api/visits?**').catch(()=>{});

    // ERROR + RETRY
    let failMode = true;
    await page.route('**/api/visits?**', async route => {
      if (route.request().method() === 'GET' && failMode) {
        return route.fulfill({ status: 500, contentType: 'application/json', body: JSON.stringify({ title: 'Server Error', detail: 'Forced test error' }) });
      }
      return route.continue();
    });
    await page.getByRole('button', { name: 'Clear Filters' }).click();
    await page.waitForTimeout(1500);
    await page.waitForLoadState('networkidle', { timeout: 10000 }).catch(()=>{});
    await shot('error');
    const errorBody = (await page.evaluate(()=>document.body.innerText)).slice(0,2000);
    const retryVisible = await page.getByRole('button', { name: 'Retry' }).isVisible().catch(()=>false);
    out.steps.push({ name:'error', body: errorBody, retryVisible });
    if (retryVisible) {
      failMode = false;
      await page.getByRole('button', { name: 'Retry' }).click();
      await page.waitForTimeout(2000);
      await page.waitForLoadState('networkidle', { timeout: 10000 }).catch(()=>{});
      await shot('retry-recovered');
      out.steps.push({ name:'retry', body: (await page.evaluate(()=>document.body.innerText)).slice(0,2000), pageInfo: (await page.evaluate(()=> (document.body.innerText.match(/Showing[^\n]+visits/gi)||[]))) });
    }
    await page.unroute('**/api/visits?**').catch(()=>{});

  } catch(e) {
    out.fatal = e.message;
    out.fatalStack = (e.stack||'').split('\n').slice(0,5).join('\n');
  }

  fs.writeFileSync('test-results/smoke-416-states.json', JSON.stringify(out, null, 2));
  console.log('DONE_STATES');
  console.log(JSON.stringify({dom: out.dom, steps: out.steps, consoleErrors: out.consoleErrors, pageErrors: out.pageErrors, api: out.api}, null, 2));
  await browser.close();
})();
