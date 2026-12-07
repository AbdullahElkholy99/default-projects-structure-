import { chromium } from 'playwright';
import fs from 'fs';

function b64url(o) {
  return Buffer.from(JSON.stringify(o)).toString('base64url');
}

const accessToken = `${b64url({ alg: 'none', typ: 'JWT' })}.${b64url({ sub: 'u', role: 'MedRep', exp: Math.floor(Date.now() / 1000) + 86400 })}.sig`;
const refreshToken = 'rt';
const API = '**://localhost:7081/api/**';

const viewports = [
  { w: 1440, h: 900, name: '1440' },
  { w: 1024, h: 900, name: '1024' },
  { w: 768, h: 1024, name: '768' },
  { w: 390, h: 844, name: '390' },
];

const browser = await chromium.launch();
const results = { consoleErrors: [], pageErrors: [], pages: {}, assertions: {} };

async function newPage(context) {
  await context.addInitScript((rt) => {
    localStorage.setItem('mrt.refreshToken', rt);
    localStorage.setItem('mrt.rememberMe', 'true');
  }, refreshToken);

  const page = await context.newPage();
  await page.route(API, async (route) => {
    if (route.request().url().includes('/api/auth/refresh')) {
      return route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({ tokens: { accessToken, refreshToken } }),
      });
    }
    return route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify({ data: [], items: [], totalCount: 0, result: [] }),
    });
  });
  return page;
}

try {
  for (const vp of viewports) {
    const context = await browser.newContext({ viewport: { width: vp.w, height: vp.h } });
    const page = await newPage(context);
    page.on('console', (m) => {
      if (m.type() === 'error') results.consoleErrors.push(`[${vp.name}] ${m.text()}`);
    });
    page.on('pageerror', (e) => results.pageErrors.push(`[${vp.name}] ${e.message}`));

    await page.goto('http://localhost:5173/new-visit', { waitUntil: 'networkidle', timeout: 30000 });
    await page.waitForSelector('form', { timeout: 15000 });
    await page.waitForTimeout(600);

    const shot = `verify-newvisit-${vp.name}.png`;
    await page.screenshot({ path: shot, fullPage: true });

    const data = await page.evaluate(() => {
      const grid = Array.from(document.querySelectorAll('form')).find((f) => (f.className || '').includes('lg:grid-cols-12')) || null;
      const cs = grid ? getComputedStyle(grid) : null;
      const gridInfo = grid
        ? {
          display: cs.display,
          tracks: (cs.gridTemplateColumns || '').split(' ').filter(Boolean).length,
          columnGap: cs.columnGap,
          rowGap: cs.rowGap,
          width: Math.round(grid.getBoundingClientRect().width),
          children: grid.children.length,
        }
        : null;

      const firstRow = grid
        ? Array.from(grid.children)
          .slice(0, 3)
          .map((c) => {
            const r = c.getBoundingClientRect();
            return { top: Math.round(r.top), left: Math.round(r.left), w: Math.round(r.width), h: Math.round(r.height) };
          })
        : [];

      const btn = document.querySelector('button[aria-pressed="true"]');
      const activeBtn = btn
        ? (() => {
          const b = getComputedStyle(btn);
          return { text: btn.textContent.trim(), color: b.color, bg: b.backgroundColor };
        })()
        : null;

      const saveBtn = Array.from(document.querySelectorAll('button')).find((b) => /Save visit|Saving/.test(b.textContent || ''));
      const saveBtnInfo = saveBtn
        ? (() => {
          const b = getComputedStyle(saveBtn);
          return { color: b.color, bg: b.backgroundColor, disabled: saveBtn.disabled };
        })()
        : null;

      const truncated = [];
      document.querySelectorAll('select, input[type="date"], input[type="time"]').forEach((el) => {
        if (el.scrollWidth > el.clientWidth + 1) truncated.push({ id: el.id, scrollW: el.scrollWidth, clientW: el.clientWidth });
      });

      const hint = Array.from(document.querySelectorAll('span')).find((el) => (el.textContent || '').trim() === '(MedRep, pick one)');
      const hintInfo = hint
        ? (() => {
          const p = hint.parentElement;
          const ps = getComputedStyle(p);
          const hr = hint.getBoundingClientRect();
          const pr = p.getBoundingClientRect();
          return { display: ps.display, wrap: ps.flexWrap, sameRowAsLabel: Math.abs(hr.top - pr.top) < 20 };
        })()
        : null;

      const tables = Array.from(document.querySelectorAll('table')).map((t) => {
        const wrap = t.parentElement;
        const ws = getComputedStyle(wrap);
        return {
          wrapW: Math.round(wrap.getBoundingClientRect().width),
          overflowX: ws.overflowX,
          scrollable: wrap.scrollWidth > wrap.clientWidth + 1,
          cellsVisible: Array.from(t.querySelectorAll('tbody tr:first-child td')).every((td) => td.getBoundingClientRect().width > 0),
        };
      });

      const visitType = document.getElementById('visitType');

      return {
        url: location.href,
        gridInfo,
        firstRow,
        activeBtn,
        saveBtnInfo,
        truncated,
        controlFontSize: visitType ? getComputedStyle(visitType).fontSize : null,
        nextCallDateWidth: Math.round((document.getElementById('nextCallDate') || {}).getBoundingClientRect ? document.getElementById('nextCallDate').getBoundingClientRect().width : 0),
        tables,
        noHorizontalOverflow: document.documentElement.scrollWidth <= window.innerWidth + 1,
        hintInfo,
      };
    });

    results.pages[vp.name] = { screenshot: shot, data };
    await context.close();
  }

  for (const ref of [
    { path: '/contacts', name: 'contacts' },
    { path: '/dashboard', name: 'dashboard' },
    { path: '/doctor-requests', name: 'doctor-requests' },
  ]) {
    const context = await browser.newContext({ viewport: { width: 1440, height: 900 } });
    const page = await newPage(context);
    page.on('console', (m) => {
      if (m.type() === 'error') results.consoleErrors.push(`[ref-${ref.name}] ${m.text()}`);
    });
    page.on('pageerror', (e) => results.pageErrors.push(`[ref-${ref.name}] ${e.message}`));

    await page.goto(`http://localhost:5173${ref.path}`, { waitUntil: 'networkidle', timeout: 30000 });
    await page.waitForTimeout(1200);

    const shot = `verify-ref-${ref.name}-1440.png`;
    await page.screenshot({ path: shot, fullPage: true });
    results.pages[`ref_${ref.name}`] = {
      url: page.url(),
      screenshot: shot,
      h1: await page.locator('h1').first().textContent().catch(() => null),
    };
    await context.close();
  }

  const d = results.pages['1440'].data;
  const d1024 = results.pages['1024'].data;
  const d768 = results.pages['768'].data;
  const d390 = results.pages['390'].data;

  results.assertions = {
    '1440 grid is display:grid': d.gridInfo?.display === 'grid',
    '1440 grid has 12 tracks': d.gridInfo?.tracks === 12,
    '1440 grid width fills card (>1000px)': (d.gridInfo?.width ?? 0) > 1000,
    '1440 column-gap 20px': d.gridInfo?.columnGap === '20px',
    '1440 row-gap 24px': d.gridInfo?.rowGap === '24px',
    '1440 first row: 3 cells share one top': d.firstRow.length === 3 && new Set(d.firstRow.map((c) => c.top)).size === 1,
    '1440 first row: each cell >= 300px wide': d.firstRow.every((c) => c.w >= 300),
    'active Individual: white text': d.activeBtn?.color === 'rgb(255, 255, 255)',
    'active Individual: brand background': d.activeBtn?.bg === 'rgb(15, 107, 99)',
    'save button disabled uses muted token': d.saveBtnInfo?.disabled === true && d.saveBtnInfo?.color === 'rgb(75, 107, 114)',
    'controls keep text-[15px]': d.controlFontSize === '15px',
    '1440 no truncated controls': d.truncated.length === 0,
    '1440 tables fit without scrolling': d.tables.every((t) => !t.scrollable && t.cellsVisible),
    '1440 hint sits inline with its label': d.hintInfo?.display === 'flex' && d.hintInfo?.sameRowAsLabel === true,
    '1440 no horizontal overflow': d.noHorizontalOverflow,
    '1024 grid is display:grid': d1024.gridInfo?.display === 'grid',
    '1024 no truncated controls': d1024.truncated.length === 0,
    '1024 no horizontal overflow': d1024.noHorizontalOverflow,
    '768 grid is display:grid': d768.gridInfo?.display === 'grid',
    '768 no truncated controls': d768.truncated.length === 0,
    '768 no horizontal overflow': d768.noHorizontalOverflow,
    '390 single column (1 track)': d390.gridInfo?.tracks === 1,
    '390 no truncated controls': d390.truncated.length === 0,
    '768 next-call date field >= 140px': d768.nextCallDateWidth >= 140,
    '1024 next-call date field >= 140px': d1024.nextCallDateWidth >= 140,
    '390 next-call date field >= 140px': d390.nextCallDateWidth >= 140,
    '390 tables scroll instead of clipping': d390.tables.every((t) => t.overflowX !== 'hidden'),
    '390 no horizontal page overflow': d390.noHorizontalOverflow,
    'zero console/page errors': results.consoleErrors.length === 0 && results.pageErrors.length === 0,
  };
} finally {
  await browser.close();
}

fs.writeFileSync('verify-final.json', JSON.stringify(results, null, 2));
console.log(JSON.stringify({ assertions: results.assertions, consoleErrors: results.consoleErrors, pageErrors: results.pageErrors }, null, 2));
