// Times the start of the game in a real Edge on Windows (Direct3D, as on the Xbox). Run by .github/workflows/wintime.yml.
const { chromium } = require('playwright'), http = require('http'), fs = require('fs'), path = require('path');
const [,, dir, q = '1'] = process.argv, T = { '.js': 'text/javascript', '.html': 'text/html', '.css': 'text/css' };
(async () => {
  const srv = http.createServer((a, r) => { const f = path.join(dir, decodeURIComponent(a.url.split('?')[0]).replace(/\/$/, '/index.html')); fs.readFile(f, (e, d) => { r.writeHead(e ? 404 : 200, { 'content-type': T[path.extname(f)] || 'application/octet-stream' }); r.end(d); }); }).listen(0);
  const b = await chromium.launch({ channel: 'msedge', args: ['--ignore-gpu-blocklist', '--use-angle=d3d11-warp', '--enable-unsafe-swiftshader'] }), p = await b.newPage({ viewport: { width: 960, height: 540 } });
  p.on('pageerror', (e) => console.log('PAGE ERROR', e.message)); p.on('console', (m) => { if (m.type() === 'error') console.log('CONSOLE', m.text().slice(0, 600)); }); p.on('crash', () => console.log('CRASHED'));
  await p.addInitScript(() => { window.__m = []; let last = performance.now(); setInterval(() => { const n = performance.now(); if (n - last > 700) window.__m.push([Math.round(last), Math.round(n - last), document.querySelector('#load-note')?.textContent]); last = n; }, 20); });
  const t = Date.now(); await p.goto(`http://localhost:${srv.address().port}/?fresh=1&nodyn=1&awake=3&give=2&cp=mist&q=${q}`);
  let ok = true; try { await p.waitForFunction('window.__G && __G.ready', null, { timeout: 420000 }); } catch (e) { ok = false; } const ready = Date.now() - t; await p.evaluate(() => new Promise((r) => requestAnimationFrame(() => requestAnimationFrame(() => setTimeout(r, 0))))).catch((e) => console.log(String(e).slice(0, 200)));
  const i = await p.evaluate(() => { const g = document.createElement('canvas').getContext('webgl2'), e = g?.getExtension('WEBGL_debug_renderer_info'); return { gpu: e && g.getParameter(e.UNMASKED_RENDERER_WEBGL), par: !!g?.getExtension('KHR_parallel_shader_compile'), freezes: window.__m }; });
  i.titleFps = await p.evaluate(() => new Promise((r) => setTimeout(() => { let n = 0; const t = performance.now(), f = () => { n++; const d = performance.now() - t; if (d > 12000) r(+(n / d * 1000).toFixed(2)); else requestAnimationFrame(f); }; f(); }, 8000))); // how fast it runs once it is loaded
  console.log('RESULT', dir, 'q' + q, ok ? 'loaded' : 'NEVER LOADED', 'ready', ready, 'first pictures', Date.now() - t, JSON.stringify(i)); await p.screenshot({ path: `${path.basename(dir)}-${q}.png`, timeout: 120000 }).catch(() => {}); await b.close(); srv.close(); process.exit(0);
})();
