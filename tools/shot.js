// usage: node shot.js <outfile> <query> [waitMs] [evalJs]
const { chromium } = require('playwright');
(async () => {
  const [out, query = '', wait = '4000', ev = ''] = process.argv.slice(2);
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const p = await b.newPage({ viewport: { width: 1280, height: 720 }, deviceScaleFactor: +(process.env.DSF || 1) });
  const logs = []; p.on('console', (m) => { if (m.type() === 'error' || m.type() === 'warning') logs.push(m.type() + ': ' + m.text()); }); p.on('pageerror', (e) => logs.push('PAGEERROR: ' + e.message + '\n' + e.stack));
  await p.goto('http://localhost:' + (process.env.PORT || 8123) + '/index.html?' + query);
  await p.waitForFunction(() => window.__G && window.__G.ready, null, { timeout: 60000 }).catch((e) => logs.push('not ready: ' + e.message));
  await p.waitForTimeout(+wait);
  if (ev) { const r = await p.evaluate(ev).catch((e) => 'EVAL ERR ' + e.message); if (r !== undefined) console.log('eval:', JSON.stringify(r)); await p.waitForTimeout(1500); }
  await p.screenshot({ path: out });
  console.log(await p.evaluate(() => JSON.stringify({ fps: window.__G && window.__G.fps, err: document.getElementById('err').textContent, pos: window.__G && window.__G.player && window.__G.player.pos })));
  console.log(logs.slice(0, 12).join('\n'));
  await b.close();
})();
