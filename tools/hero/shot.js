// node shot.js outdir '[["name",{shot options}],...]' : pictures of the hero in tools/hero/view.html (needs the server on PORT or 8123)
const { chromium } = require('playwright'); (async () => { const [out, js] = process.argv.slice(2), b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), p = await b.newPage({ viewport: { width: 1300, height: 1000 } });
  p.on('pageerror', (e) => console.log('ERR', e.message)); p.on('console', (m) => ['error', 'warning'].includes(m.type()) && !/GPU stall/.test(m.text()) && console.log(m.text().slice(0, 700)));
  await p.goto(`http://localhost:${process.env.PORT || 8123}/tools/hero/view.html`); await p.waitForFunction('window.ready', null, { timeout: 60000 });
  for (const [n, o] of JSON.parse(js)) { console.log(n, JSON.stringify(await p.evaluate((o) => window.shot(o), o))); await p.locator('canvas').screenshot({ path: `${out}/${n}.png` }); } await b.close(); })();
