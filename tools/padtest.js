// Fakes a standard-mapping gamepad and checks the real input path: A starts the game, left stick moves, A jumps.
const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const p = await b.newPage({ viewport: { width: 640, height: 360 } });
  p.on('pageerror', (e) => console.log('PAGEERROR: ' + e.message));
  await p.addInitScript(() => { window.__pad = { connected: true, mapping: 'standard', axes: [0, 0, 0, 0], buttons: Array.from({ length: 17 }, () => ({ pressed: false, value: 0 })) }; navigator.getGamepads = () => [window.__pad]; });
  await p.goto('http://localhost:' + (process.env.PORT || 8123) + '/index.html?fresh=1&nodyn=1&q=0');
  await p.waitForFunction(() => window.__G && window.__G.ready, null, { timeout: 60000 });
  const press = async (i, ms = 700) => { await p.evaluate((i) => { __pad.buttons[i] = { pressed: true, value: 1 }; }, i); await p.waitForTimeout(ms); await p.evaluate((i) => { __pad.buttons[i] = { pressed: false, value: 0 }; }, i); await p.waitForTimeout(500); };
  console.log('mode before', await p.evaluate(() => __G.mode));
  await p.evaluate(() => { __G.state.road.said.dawn = 1; }); // past the opening scene, which opentest.js plays: straight to walking about
  await press(0);
  console.log('mode after A', await p.evaluate(() => __G.mode));
  const a = await p.evaluate(() => [__G.player.pos.x, __G.player.pos.z]);
  await p.evaluate(() => { __pad.axes[1] = -1; }); await p.waitForTimeout(4000); await p.evaluate(() => { __pad.axes[1] = 0; });
  const c = await p.evaluate(() => [__G.player.pos.x, __G.player.pos.z]);
  console.log('moved', Math.hypot(c[0] - a[0], c[1] - a[1]).toFixed(2));
  const y0 = await p.evaluate(() => __G.player.pos.y); await p.evaluate(() => { __pad.buttons[0] = { pressed: true, value: 1 }; }); let up = 0; for (let k = 0; k < 12; k++) { await p.waitForTimeout(100); up = Math.max(up, await p.evaluate(() => __G.player.pos.y) - y0); } // the highest point: on a quick machine the jump is over by the end
  console.log('jump rise', up.toFixed(2));
  await p.evaluate(() => { __pad.buttons[0] = { pressed: false, value: 0 }; }); await p.waitForTimeout(1500);
  await p.evaluate(() => { __pad.axes[1] = -1; }); await p.waitForTimeout(300); await press(10, 300); const spr = await p.evaluate(() => __G.player.sprint); await p.evaluate(() => { __pad.axes[1] = 0; }); await p.waitForTimeout(600);
  console.log('sprint: left stick click starts it', spr, 'stopping ends it', !(await p.evaluate(() => __G.player.sprint)));
  const mapOpen = () => p.evaluate(() => __G.atlas.open);
  await press(8, 400); const v = await mapOpen(); await press(1, 400); const vc = !(await mapOpen());
  await press(12, 400); const d = await mapOpen(); await press(12, 400); const dc = !(await mapOpen());
  console.log('map: View opens', v, 'B closes', vc, 'd-pad up opens', d, 'and closes', dc);
  await press(9); console.log('pause open', await p.evaluate(() => !document.getElementById('pause').classList.contains('hidden')));
  await b.close();
})();
