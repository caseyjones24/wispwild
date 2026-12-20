// Debug helper: load the game with URL params, run a JS snippet file in the page, print the result.
// usage: node dbg.js "fresh=1&autostart=1&sim=1" snippet.js
const { chromium } = require('playwright'); const fs = require('fs');
(async () => {
  const [query, file] = process.argv.slice(2);
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const p = await b.newPage({ viewport: { width: 960, height: 540 } });
  p.on('pageerror', (e) => console.log('PAGEERROR: ' + e.message + '\n' + e.stack));
  await p.goto('http://localhost:' + (process.env.PORT || 8123) + '/index.html?' + query);
  await p.waitForFunction(() => window.__G && window.__G.ready, null, { timeout: 60000 });
  await p.evaluate(`window.T = {
    pos: () => { const q = __G.player.pos; return [+q.x.toFixed(2), +q.y.toFixed(2), +q.z.toFixed(2)]; },
    tp: (x, y, z) => { const V = __G.player.pos.constructor; __G.player.teleport(new V(x, y, z)); __sim(30); },
    face: (x, z) => { const q = __G.player.pos; __G.player.yaw = Math.atan2(x - q.x, z - q.z); __cam.yaw = __G.player.yaw - Math.PI; },
    runTo: (x, z, max = 600, held = []) => { for (let i = 0; i < max; i++) { const q = __G.player.pos; if (Math.hypot(x - q.x, z - q.z) < 1) return true; __cam.yaw = Math.atan2(x - q.x, z - q.z) - Math.PI; __sim(1, { axes: { moveY: -1 }, held }); } return false; },
  }; __G.peace = true;`);
  const r = await p.evaluate(fs.readFileSync(file, 'utf8')).catch((e) => 'EVAL ERR ' + e.message);
  console.log(JSON.stringify(r, null, 1));
  if (process.env.SHOT) await p.screenshot({ path: process.env.SHOT });
  await b.close();
})();
