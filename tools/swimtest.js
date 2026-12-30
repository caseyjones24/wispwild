// The lakes: he swims where it is deep, stands where it is not.
// node tools/swimtest.js   (server on 8123; PORT= for another)
const { chromium } = require('playwright'); (async () => { const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }); let fails = 0; const check = (n, ok, d) => { if (!ok) fails++; console.log(ok ? 'PASS' : 'FAIL', n, JSON.stringify(d)); };
  const p = await b.newPage({ viewport: { width: 480, height: 270 } }), errs = []; p.on('pageerror', (e) => errs.push(e.message)); await p.goto(`http://localhost:${process.env.PORT || 8123}/?fresh=1&give=2&cp=mist&autostart=1&awake=4&nodyn=1&sim=1&q=0`); await p.waitForFunction(() => window.__G && __G.ready, null, { timeout: 100000 });
  const r = await p.evaluate(() => { const G = __G, c = G.wonders.lakeC(), pl = G.player, V = pl.pos.constructor, o = {}; G.peace = true; __sim(400);
    const go = (x, z, r2, n) => { for (let i = 0; i < n; i++) { __cam.yaw = Math.atan2(pl.pos.x - x, pl.pos.z - z); __sim(1, { axes: { moveY: -1 } }); if (Math.hypot(pl.pos.x - x, pl.pos.z - z) < r2) return true; } return false; };
    pl.teleport(new V(c.x + 16, 5, c.z - 14)); __sim(90); o.tread = pl.swimming; go(c.x + 16, c.z + 14, 1, 60); o.crawl = pl.swimK > 0.9; o.under = pl.model.position.y; __sim(1, { press: ['jump'], held: ['jump'] }); __sim(6, { held: ['jump'] }); o.jump = !pl.grounded; __sim(120);
    pl.teleport(new V(c.x + 48, 12, c.z)); __sim(90); o.dry = !pl.swimming && pl.swimK < 0.01 && Math.abs(pl.model.position.z) < 0.01; return o; });
  check('he treads water, swims and jumps out of it; on land he stands', r.tread && r.crawl && r.jump && r.dry, r); check('no errors', !errs.length, errs);
  await b.close(); console.log(fails ? fails + ' failed' : 'all passed'); process.exit(fails ? 1 : 0); })();
