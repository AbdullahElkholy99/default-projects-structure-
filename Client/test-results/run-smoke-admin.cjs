const { chromium } = require('playwright');
const fs = require('fs');
const path = require('path');
function redactApi(entry){
  const e = {...entry};
  if (e.postData) e.postData = '[REDACTED]';
  if (e.body && typeof e.body === 'string') {
    if (e.u.includes('/api/auth/')) e.body = '[REDACTED_AUTH_BODY]';
    else if (e.body.length > 4000) e.body = e.body.slice(0,4000)+'...[truncated]';
  }
  return e;
}
(async()=>{
  const out = { role:'SuperAdmin', steps:[], consoleErrors:[], pageErrors:[], api:[] };
  const browser = await chromium.launch({ headless: true });
  const context = await browser.newContext({ viewport:{width:1280,height:800}, ignoreHTTPSErrors:true });
  const page = await context.newPage();
  page.on('console', m=>{ if(m.type()==='error') out.consoleErrors.push(m.text()); });
  page.on('pageerror', e=> out.pageErrors.push(e.message));
  page.on('response', async res=>{
    const u=res.url();
    if(u.includes('/api/')){
      let body=null;
      try{
        const ct = res.headers()['content-type']||'';
        if (u.includes('/api/visits') || u.includes('/api/auth/login') || u.includes('/api/auth/refresh')) {
          body = await res.text();
        } else if (ct.includes('json')) { body = (await res.text()).slice(0,2000); }
      }catch(e){ body = '<<read-error>>'; }
      out.api.push(redactApi({m:res.request().method(), s:res.status(), u, postData: res.request().postData(), body}));
    }
  });
  async function shot(name){ try{ await page.screenshot({path:path.join('test-results','smoke-414-sa-'+name+'.png'), fullPage:true}); out.steps.push({shot:name}); }catch(e){ out.steps.push({shotFail:name, err:e.message}); } }
  async function step(name, fn){ try{ const r=await fn(); out.steps.push({name, ok:true, ...r}); }catch(e){ out.steps.push({name, ok:false, err:e.message, stack:(e.stack||'').split('\n').slice(0,4).join('\n')}); } }
  try{
    await step('login', async()=>{
      await page.goto('http://localhost:5173/login',{waitUntil:'networkidle',timeout:30000});
      await page.fill('#login-email','admin@medreptracking.com');
      await page.fill('#login-password','Admin123!');
      await Promise.all([
        page.waitForResponse(r=>r.url().includes('/api/auth/login'), {timeout:20000}).catch(()=>null),
        page.click('button[type=submit]')
      ]);
      await page.waitForTimeout(3000);
      await page.waitForLoadState('networkidle',{timeout:15000}).catch(()=>{});
      await shot('after-login');
      return {url: page.url()};
    });
    await step('goto-visits', async()=>{
      await page.goto('http://localhost:5173/visits',{waitUntil:'networkidle',timeout:30000});
      await page.waitForTimeout(2500);
      await shot('visits-initial');
      const body = await page.evaluate(()=>document.body.innerText);
      return {url: page.url(), body: body.slice(0,4000)};
    });
    // search
    await step('search', async()=>{
      await page.fill('input[aria-label="Search visits"]','Legacy');
      await page.waitForTimeout(800); // debounce
      await page.waitForLoadState('networkidle',{timeout:10000}).catch(()=>{});
      await page.waitForTimeout(1000);
      await shot('visits-search-legacy');
      const body = await page.evaluate(()=>document.body.innerText);
      return {body: body.slice(0,2500)};
    });
    await step('clear-after-search', async()=>{
      await page.getByRole('button',{name:'Clear Filters'}).click();
      await page.waitForTimeout(1500);
      await shot('visits-cleared');
      return {body: (await page.evaluate(()=>document.body.innerText)).slice(0,2000)};
    });
    // filters
    await step('filter-visit-type', async()=>{
      await page.selectOption('select[aria-label="Filter by visit type"]','2');
      await page.waitForTimeout(1500);
      await shot('visits-filter-visittype-conference');
      return {body:(await page.evaluate(()=>document.body.innerText)).slice(0,2500)};
    });
    await step('clear-after-visittype', async()=>{ await page.getByRole('button',{name:'Clear Filters'}).click(); await page.waitForTimeout(1500); return {}; });
    await step('filter-call-type', async()=>{
      await page.selectOption('select[aria-label="Filter by call type"]','2');
      await page.waitForTimeout(1500);
      await shot('visits-filter-calltype-double');
      return {body:(await page.evaluate(()=>document.body.innerText)).slice(0,2500)};
    });
    await step('clear-after-calltype', async()=>{ await page.getByRole('button',{name:'Clear Filters'}).click(); await page.waitForTimeout(1500); return {}; });
    await step('filter-location-status', async()=>{
      await page.selectOption('select[aria-label="Filter by location status"]','1');
      await page.waitForTimeout(1500);
      await shot('visits-filter-location-valid');
      return {body:(await page.evaluate(()=>document.body.innerText)).slice(0,2500)};
    });
    await step('clear-after-location', async()=>{ await page.getByRole('button',{name:'Clear Filters'}).click(); await page.waitForTimeout(1500); return {}; });
    await step('filter-date-range', async()=>{
      await page.fill('input[aria-label="Filter visits from date"]','2026-11-02');
      await page.fill('input[aria-label="Filter visits to date"]','2026-11-03');
      await page.waitForTimeout(1500);
      await shot('visits-filter-daterange');
      return {body:(await page.evaluate(()=>document.body.innerText)).slice(0,2500)};
    });
    await step('clear-final', async()=>{ await page.getByRole('button',{name:'Clear Filters'}).click(); await page.waitForTimeout(1500); await shot('visits-after-clear-final'); return {body:(await page.evaluate(()=>document.body.innerText)).slice(0,2000)}; });
    // visit details
    await step('open-visit-details', async()=>{
      // click first row by role button in table body
      const row = page.locator('tbody tr[role="button"]').first();
      await row.waitFor({timeout:10000});
      await row.click();
      await page.waitForTimeout(2500);
      await page.waitForLoadState('networkidle',{timeout:10000}).catch(()=>{});
      await shot('visit-details-001');
      return {url: page.url(), body:(await page.evaluate(()=>document.body.innerText)).slice(0,5000)};
    });
    await step('back-to-visits', async()=>{
      await page.getByRole('button',{name:'Back to Visits'}).click();
      await page.waitForTimeout(2000);
      await shot('back-to-visits');
      return {url: page.url()};
    });
    await step('unknown-visit-id', async()=>{
      await page.goto('http://localhost:5173/visits/aaaaaaaa-0000-0000-0000-999999999999',{waitUntil:'networkidle',timeout:30000});
      await page.waitForTimeout(2500);
      await shot('visit-details-unknown');
      return {url: page.url(), body:(await page.evaluate(()=>document.body.innerText)).slice(0,3000)};
    });
    // regression: new visit
    await step('new-visit-page', async()=>{
      await page.goto('http://localhost:5173/new-visit',{waitUntil:'networkidle',timeout:30000});
      await page.waitForTimeout(4000);
      await page.waitForLoadState('networkidle',{timeout:15000}).catch(()=>{});
      await shot('new-visit-auth');
      return {url: page.url(), body:(await page.evaluate(()=>document.body.innerText)).slice(0,4000)};
    });
  }catch(e){ out.fatal=e.message; }
  fs.writeFileSync('test-results/smoke-414-admin-full.json', JSON.stringify(out,null,2));
  console.log('DONE_ADMIN');
  console.log('STEPS='+JSON.stringify(out.steps.map(s=>({name:s.name, ok:s.ok, url:s.url, err:s.err}))));
  console.log('CONSOLE='+JSON.stringify(out.consoleErrors));
  console.log('PAGEERR='+JSON.stringify(out.pageErrors));
  console.log('API='+JSON.stringify(out.api.filter(a=>a.u.includes('/api/visits')||a.u.includes('/api/auth/'))));
  await browser.close();
})();
