const { chromium } = require('playwright');
const fs = require('fs');

(async () => {
  const result = { steps: [], consoleErrors: [], pageErrors: [], api: [] };
  const browser = await chromium.launch({ headless: true });
  const context = await browser.newContext({ viewport: { width: 1280, height: 800 }, ignoreHTTPSErrors: true });
  const page = await context.newPage();
  page.on('console', m => { if (m.type()==='error') result.consoleErrors.push(m.text()); });
  page.on('pageerror', e => result.pageErrors.push(e.message));
  page.on('response', async res => {
    const u = res.url();
    if (u.includes('/api/visits')) {
      let body = null;
      try { body = (await res.text()).slice(0, 3000); } catch {}
      result.api.push({ m: res.request().method(), s: res.status(), u, body });
    }
  });

  async function shot(name, full=true){ try{ await page.screenshot({path:`test-results/smoke-416b-${name}.png`, fullPage:full}); }catch(e){ result.steps.push({shotFail:name,err:e.message}); } }
  function rec(step){ result.steps.push(step); console.log('STEP:'+JSON.stringify(step)); }

  try {
    await page.goto('http://localhost:5173/login', { waitUntil: 'networkidle', timeout: 30000 });
    await page.fill('#login-email','admin@medreptracking.com');
    await page.fill('#login-password','Admin123!');
    await Promise.all([
      page.waitForResponse(r=>r.url().includes('/api/auth/login'), {timeout:20000}).catch(()=>null),
      page.click('button[type=submit]')
    ]);
    await page.waitForTimeout(3500);
    await page.waitForLoadState('networkidle',{timeout:15000}).catch(()=>{});
    rec({name:'login', url: page.url()});

    await page.goto('http://localhost:5173/visits', { waitUntil: 'networkidle', timeout: 30000 });
    await page.waitForTimeout(2500);
    await shot('desktop-visits-real');
    const dom = await page.evaluate(() => ({
      sortableHeaders: Array.from(document.querySelectorAll('th')).map(th => ({ text:(th.innerText||'').trim(), ariaSort: th.getAttribute('aria-sort'), hasButton: !!th.querySelector('button,[role="button"],svg'), cursor: getComputedStyle(th).cursor, onclick: !!th.onclick })),
      buttons: Array.from(document.querySelectorAll('button')).map(b=>({text:(b.innerText||'').trim(), disabled:b.disabled, aria:b.getAttribute('aria-label')})),
      pageInfo: (document.body.innerText.match(/Showing[^\n]+visits/gi)||[]),
      overflowX: document.documentElement.scrollWidth > document.documentElement.clientWidth,
    }));
    rec({name:'baseline-dom', dom, body:(await page.evaluate(()=>document.body.innerText)).slice(0,2000)});

    // LOADING (intercept next visits request)
    let delayed = false;
    await page.route('**/api/visits**', async route => {
      if (!delayed && route.request().method()==='GET') {
        delayed = true;
        await new Promise(r=>setTimeout(r, 2500));
      }
      return route.continue();
    });
    const navPromise = page.waitForResponse(r => r.url().includes('/api/visits') && r.request().method()==='GET', { timeout: 15000 }).catch(()=>null);
    await page.getByRole('button', { name: 'Clear Filters' }).click();
    await page.waitForTimeout(350);
    const loadingVisible = await page.locator('text=Loading visits...').first().isVisible().catch(()=>false);
    const loadingText = await page.locator('text=Loading visits...').first().textContent().catch(()=>null);
    await shot('loading');
    await navPromise;
    await page.waitForTimeout(1500);
    await page.unroute('**/api/visits**').catch(()=>{});
    rec({name:'loading-state', loadingVisible, loadingText, url: page.url()});

    // EMPTY (mock)
    await page.route('**/api/visits**', async route => {
      if (route.request().method()==='GET') {
        return route.fulfill({ status:200, contentType:'application/json', body: JSON.stringify({ items:[], pageNumber:1, pageSize:20, totalCount:0, totalPages:1, hasNextPage:false }) });
      }
      return route.continue();
    });
    await page.fill('input[aria-label="Search visits"]', 'zzzz-no-match-mock');
    await page.waitForTimeout(1200);
    await page.waitForLoadState('networkidle',{timeout:10000}).catch(()=>{});
    await shot('empty');
    rec({name:'empty-state', body:(await page.evaluate(()=>document.body.innerText)).slice(0,1500), hasNoVisits: await page.locator('text=No visits found').isVisible().catch(()=>false)});
    await page.unroute('**/api/visits**').catch(()=>{});

    // ERROR + RETRY
    let fail = true;
    await page.route('**/api/visits**', async route => {
      if (route.request().method()==='GET' && fail) {
        return route.fulfill({ status:500, contentType:'application/json', body: JSON.stringify({ title:'Server Error', detail:'Forced test error' }) });
      }
      return route.continue();
    });
    await page.getByRole('button', { name: 'Clear Filters' }).click();
    await page.waitForTimeout(1800);
    await page.waitForLoadState('networkidle',{timeout:10000}).catch(()=>{});
    await shot('error');
    const retryVisible = await page.getByRole('button', { name: 'Retry' }).isVisible().catch(()=>false);
    rec({name:'error-state', retryVisible, body:(await page.evaluate(()=>document.body.innerText)).slice(0,1500), hasErrorText: await page.locator('text=Error loading visits').isVisible().catch(()=>false)});
    if (retryVisible) {
      fail = false;
      await page.getByRole('button', { name: 'Retry' }).click();
      await page.waitForTimeout(2500);
      await page.waitForLoadState('networkidle',{timeout:10000}).catch(()=>{});
      await shot('retry-recovered');
      rec({name:'retry-recovered', body:(await page.evaluate(()=>document.body.innerText)).slice(0,1500), showsTable: await page.locator('text=Showing 3 of 3 visits').isVisible().catch(()=>false)});
    }
    await page.unroute('**/api/visits**').catch(()=>{});

    // Responsive & RTL/theme emulation checks (validation-only, no source changes)
    // Desktop real details
    await page.goto('http://localhost:5173/visits/aaaaaaaa-0000-0000-0000-000000000003', { waitUntil:'networkidle', timeout:30000 });
    await page.waitForTimeout(2000);
    await shot('desktop-details-real');
    rec({name:'desktop-details', overflowX: await page.evaluate(()=>document.documentElement.scrollWidth > document.documentElement.clientWidth), body:(await page.evaluate(()=>document.body.innerText)).slice(0,1500)});

    // Tablet
    await page.setViewportSize({width:768,height:1024});
    await page.goto('http://localhost:5173/visits', { waitUntil:'networkidle', timeout:30000 });
    await page.waitForTimeout(2000);
    await shot('tablet-visits');
    rec({name:'tablet-visits', overflowX: await page.evaluate(()=>document.documentElement.scrollWidth > document.documentElement.clientWidth), body:(await page.evaluate(()=>document.body.innerText)).slice(0,1200)});
    await page.goto('http://localhost:5173/visits/aaaaaaaa-0000-0000-0000-000000000003', { waitUntil:'networkidle', timeout:30000 });
    await page.waitForTimeout(2000);
    await shot('tablet-details');
    rec({name:'tablet-details', overflowX: await page.evaluate(()=>document.documentElement.scrollWidth > document.documentElement.clientWidth)});

    // Mobile
    await page.setViewportSize({width:390,height:844});
    await page.goto('http://localhost:5173/visits', { waitUntil:'networkidle', timeout:30000 });
    await page.waitForTimeout(2000);
    await shot('mobile-visits');
    rec({name:'mobile-visits', overflowX: await page.evaluate(()=>document.documentElement.scrollWidth > document.documentElement.clientWidth), body:(await page.evaluate(()=>document.body.innerText)).slice(0,1200)});
    await page.goto('http://localhost:5173/visits/aaaaaaaa-0000-0000-0000-000000000003', { waitUntil:'networkidle', timeout:30000 });
    await page.waitForTimeout(2000);
    await shot('mobile-details');
    rec({name:'mobile-details', overflowX: await page.evaluate(()=>document.documentElement.scrollWidth > document.documentElement.clientWidth)});

    // RTL emulation (runtime DOM attribute, no source changes)
    await page.setViewportSize({width:1280,height:800});
    await page.goto('http://localhost:5173/visits', { waitUntil:'networkidle', timeout:30000 });
    await page.waitForTimeout(1500);
    await page.evaluate(()=>{ document.documentElement.setAttribute('dir','rtl'); document.body.setAttribute('dir','rtl'); });
    await page.waitForTimeout(800);
    await shot('rtl-emulated-visits');
    rec({name:'rtl-emulated-visits', dir: await page.evaluate(()=>document.documentElement.getAttribute('dir')), overflowX: await page.evaluate(()=>document.documentElement.scrollWidth > document.documentElement.clientWidth)});
    await page.goto('http://localhost:5173/visits/aaaaaaaa-0000-0000-0000-000000000003', { waitUntil:'networkidle', timeout:30000 });
    await page.waitForTimeout(1500);
    await page.evaluate(()=>{ document.documentElement.setAttribute('dir','rtl'); document.body.setAttribute('dir','rtl'); });
    await page.waitForTimeout(800);
    await shot('rtl-emulated-details');
    rec({name:'rtl-emulated-details', overflowX: await page.evaluate(()=>document.documentElement.scrollWidth > document.documentElement.clientWidth)});

    // Dark mode emulation probe
    await page.emulateMedia({ colorScheme: 'dark' });
    await page.goto('http://localhost:5173/visits', { waitUntil:'networkidle', timeout:30000 });
    await page.waitForTimeout(1500);
    await shot('dark-prefers-visits');
    const darkInfo = await page.evaluate(()=>{
      const hasDarkClass = document.documentElement.classList.contains('dark') || document.body.classList.contains('dark');
      const dataTheme = document.documentElement.getAttribute('data-theme') || document.body.getAttribute('data-theme');
      const bg = getComputedStyle(document.body).backgroundColor;
      const color = getComputedStyle(document.body).color;
      return { hasDarkClass, dataTheme, bg, color };
    });
    rec({name:'dark-emulation-probe', darkInfo});
    await page.goto('http://localhost:5173/visits/aaaaaaaa-0000-0000-0000-000000000003', { waitUntil:'networkidle', timeout:30000 });
    await page.waitForTimeout(1500);
    await shot('dark-prefers-details');

  } catch(e) {
    result.fatal = e.message;
    result.fatalStack = (e.stack||'').split('\n').slice(0,6).join('\n');
  }

  fs.writeFileSync('test-results/smoke-416-states-responsive.json', JSON.stringify(result, null, 2));
  console.log('DONE_416B');
  await browser.close();
})();
