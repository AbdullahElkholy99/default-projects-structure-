const { chromium } = require('playwright');
const fs = require('fs');

const accounts = {
  superadmin: { email: 'admin@medreptracking.com', password: 'Admin123!', roleLabel: 'SuperAdmin' },
  manager: { email: 'manager@medreptracking.com', password: 'Manager123!', roleLabel: 'Manager' },
  medrep: { email: 'medrep@medreptracking.com', password: 'MedRep123!', roleLabel: 'MedRep' },
  hr: { email: 'hr@medreptracking.com', password: 'Hr123456!', roleLabel: 'HR' },
};

function redact(u){ return u; }

(async () => {
  const out = { runs: {}, meta: {} };
  const browser = await chromium.launch({ headless: true });

  for (const [key, acct] of Object.entries(accounts)) {
    const run = { key, role: acct.roleLabel, steps: [], consoleErrors: [], pageErrors: [], api: [] };
    const context = await browser.newContext({ viewport: { width: 1280, height: 800 }, ignoreHTTPSErrors: true });
    const page = await context.newPage();
    page.on('console', m => { if (m.type()==='error') run.consoleErrors.push(m.text()); });
    page.on('pageerror', e => run.pageErrors.push(e.message));
    page.on('response', async res => {
      const u = res.url();
      if (u.includes('/api/')) {
        let body = null;
        try {
          if (u.includes('/api/visits') || u.includes('/api/auth/login')) body = await res.text();
        } catch {}
        run.api.push({ m: res.request().method(), s: res.status(), u: redact(u), body: u.includes('/api/auth/') ? '[REDACTED_AUTH]' : (body||'').slice(0,4000) });
      }
    });

    try {
      // login
      await page.goto('http://localhost:5173/login', { waitUntil: 'networkidle', timeout: 30000 });
      await page.fill('#login-email', acct.email);
      await page.fill('#login-password', acct.password);
      await Promise.all([
        page.waitForResponse(r => r.url().includes('/api/auth/login'), { timeout: 20000 }).catch(()=>null),
        page.click('button[type=submit]')
      ]);
      await page.waitForTimeout(3500);
      await page.waitForLoadState('networkidle', { timeout: 15000 }).catch(()=>{});
      run.steps.push({ name:'login', url: page.url() });
      await page.screenshot({ path: `test-results/smoke-416-${key}-after-login.png`, fullPage: true }).catch(()=>{});

      // route + list
      await page.goto('http://localhost:5173/visits', { waitUntil: 'domcontentloaded', timeout: 30000 }).catch(e=>run.steps.push({name:'goto-visits-naverr', err:e.message}));
      await page.waitForTimeout(3500);
      await page.waitForLoadState('networkidle', { timeout: 15000 }).catch(()=>{});
      run.steps.push({ name:'visits-route', url: page.url(), title: await page.title().catch(()=>''), body: (await page.evaluate(()=>document.body.innerText).catch(()=> '')).slice(0,3000) });
      await page.screenshot({ path: `test-results/smoke-416-${key}-visits.png`, fullPage: true }).catch(()=>{});

      // details
      await page.goto('http://localhost:5173/visits/aaaaaaaa-0000-0000-0000-000000000003', { waitUntil: 'domcontentloaded', timeout: 30000 }).catch(e=>run.steps.push({name:'goto-details-naverr', err:e.message}));
      await page.waitForTimeout(3500);
      await page.waitForLoadState('networkidle', { timeout: 15000 }).catch(()=>{});
      run.steps.push({ name:'details-route', url: page.url(), body: (await page.evaluate(()=>document.body.innerText).catch(()=> '')).slice(0,3000) });
      await page.screenshot({ path: `test-results/smoke-416-${key}-details-0003.png`, fullPage: true }).catch(()=>{});

    } catch (e) {
      run.fatal = e.message;
    }

    out.runs[key] = run;
    await context.close();
  }

  fs.writeFileSync('test-results/smoke-416-auth-matrix.json', JSON.stringify(out, null, 2));
  console.log('DONE_AUTH_MATRIX');
  for (const [k,r] of Object.entries(out.runs)) {
    console.log('ROLE='+k);
    console.log(JSON.stringify({steps:r.steps, consoleErrors:r.consoleErrors, pageErrors:r.pageErrors, api:r.api.map(a=>({m:a.m,s:a.s,u:a.u,body:a.body}))}, null, 2));
    console.log('---');
  }
  await browser.close();
})();
