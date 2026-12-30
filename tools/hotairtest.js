// Emberfall's hot air, played by a script: both ways up the tower, the foes, the finish, and what a save brings back.
// node tools/hotairtest.js   (server on 8123; PORT= for another)   SHOTS=<dir> also takes pictures
const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), shots = process.env.SHOTS;
  const p = await b.newPage({ viewport: { width: 1280, height: 720 } }), errs = []; p.on('pageerror', (e) => errs.push(e.message)); let fails = 0;
  const check = (n, ok, d) => { if (!ok) fails++; console.log(ok ? 'PASS' : 'FAIL', n, JSON.stringify(d)); };
  const open = async () => { await p.goto(`http://localhost:${process.env.PORT || 8123}/?fresh=1&give=1&cp=main&autostart=1&nodyn=1&sim=1&q=${shots ? 1 : 0}`); await p.waitForFunction(() => window.__G && __G.ready, null, { timeout: 120000 });
    await p.evaluate(() => { const G = __G, A = G.hot, pl = G.player, c = G.P('main', 0, 0); window.T = { A, c,
      st: (i) => A.stacks[i], d: (q) => Math.hypot(pl.pos.x - q.x, pl.pos.z - q.z), rel: () => [pl.pos.x - c.x, pl.pos.y, pl.pos.z - c.z].map((n) => +n.toFixed(1)),
      face: (q) => { __cam.yaw = Math.atan2(pl.pos.x - q.x, pl.pos.z - q.z); },
      // steer at q (holding the glide) until within r or the time is up; `fire`: a stack to light on the way
      fly: (q, r, n, fire) => { for (let i = 0; i < n; i++) { T.face(q); const press = i === 0 && pl.grounded ? ['jump'] : []; if (fire && !fire.on && T.d(fire.pos) < 32 && G.spells.cd.ember <= 0) press.push('spell1'); __sim(1, { axes: { moveY: -1 }, held: ['jump'], press }); if (T.d(q) < r) return i; } return -1; },
      rise: (q) => { let top = -99; for (let i = 0; i < 260; i++) { const far = T.d(q.pos) > 0.8; if (far) T.face(q.pos); __sim(1, { axes: far ? { moveY: -0.7 } : {}, held: ['jump'] }); if (pl.pos.y > top) top = pl.pos.y; else if (pl.pos.y > q.pos.y + q.rise * 0.8) break; } return +top.toFixed(1); },
      land: (q, n = 300) => { for (let i = 0; i < n; i++) { const far = T.d(q) > 1.5; if (far) T.face(q); __sim(1, { axes: far ? { moveY: -1 } : {}, held: far ? ['jump'] : [] }); if (pl.grounded) return true; } return false; } }; __sim(30); }); };
  let r; const only = process.env.ONLY; // ONLY=a|b|c plays one part
  if (!only || only === 'a') {
  await open();
  if (shots) { await p.evaluate(() => { __cam.yaw = 0; __cam.pitch = 0.16; __sim(20); }); await p.waitForTimeout(900); await p.screenshot({ path: shots + '/air-start.png' }); }
  r = await p.evaluate(() => { __G.peace = true; const pl = __G.player, q = T.st(0), out = { at: T.rel() }; T.fly(q.pos, 3.5, 300, q); out.lit = q.on; out.top = T.rise(q); const rock = { x: T.c.x + 13, z: T.c.z + 47 }; out.land = T.land(rock); out.pos = T.rel(); return out; });
  check('the first stack lifts you onto the rock', r.lit && r.land && r.pos[1] > 8, r);
  // the flyer's way: light the next one from the air, all the way
  r = await p.evaluate(() => { const o = []; let q = T.st(1); T.fly(q.pos, 3, 400, q); o.push(['path', q.on, T.rise(q)]); q = T.st(7); T.fly(q.pos, 2.4, 500, q); o.push(['pole 1', q.on, T.rel(), T.rise(q)]); q = T.st(8); T.fly(q.pos, 2.4, 500, q); o.push(['pole 2', q.on, T.rel(), T.rise(q)]); T.land(T.A.T, 500); { for (let i = 0; i < 300 && !__G.ui.dialogueActive(); i++) __sim(1); for (let i = 0; i < 200 && __G.ui.dialogueActive(); i++) __sim(4, { press: ['confirm'] }); __sim(10); } // Bram has to let go of it first
    return { o, pos: T.rel(), stage: T.A.stage, top: T.A.top }; });
  check('the flyer\'s way: fire to fire, up to the flame', r.stage === 1, r);
  if (shots) { await p.waitForTimeout(700); await p.evaluate(() => { __cam.yaw = Math.PI; __cam.pitch = 0.35; __sim(10); }); await p.waitForTimeout(900); await p.screenshot({ path: shots + '/air-top.png' }); }
  r = await p.evaluate(() => { const A = T.A, pl = __G.player, q = { x: T.c.x, z: T.c.z + 40 }; let n = 0; __cam.yaw = Math.PI; for (; n < 170; n++) __sim(1, { axes: { moveY: -1 }, held: ['jump'], press: n === 0 ? ['jump'] : [] }); return { y: T.rel(), stage: A.stage, w: A.w }; });
  if (shots) { await p.evaluate(() => { __cam.pitch = 0.4; for (let i = 0; i < 120; i++) __sim(1, { axes: { moveY: -1 }, held: ['jump'] }); }); await p.waitForTimeout(900); await p.screenshot({ path: shots + '/air-jump.png' }); }
  const f = await p.evaluate(() => { const A = T.A, pl = __G.player; let n = 0; while (!pl.grounded && n++ < 1500) __sim(1, { axes: { moveY: n < 200 ? -1 : -0.2 }, held: ['jump'] }); __sim(500); return { stage: A.stage, wave: __G.heart.wave, all: A.stacks.filter((q) => q.lv === 'main').every((q) => q.ever && q.on), foes: A.foes.filter((g) => !g.dead).length, secs: n / 60, saved: Object.keys(localStorage).filter((k) => k.includes('save')) }; });
  check('jumping with the flame wakes the island and lights every stack', r.stage === 2 && f.stage === 3 && f.wave > 90 && f.all && !f.foes, { r, f }); 
  await p.goto(`http://localhost:${process.env.PORT || 8123}/?autostart=1&nodyn=1&sim=1&q=0`); await p.waitForFunction(() => window.__G && __G.ready, null, { timeout: 120000 });
  r = await p.evaluate(() => { const G = __G; __sim(60); const q = G.hot.stacks[1], pl = G.player, V = pl.pos.constructor; pl.teleport(new V(q.pos.x + 3, q.pos.y + 0.5, q.pos.z)); __sim(60); const y0 = pl.pos.y, walk = pl.grounded; __sim(1, { press: ['jump'], held: ['jump'] }); let fly = 0; for (let i = 0; i < 90; i++) { __sim(1, { held: ['jump'] }); fly = Math.max(fly, pl.pos.y - y0); } return { walk, fly, heart: G.state.heart, stage: G.hot.stage, burning: G.hot.stacks.filter((q) => q.lv === 'main').every((q) => q.on && q.ever), foes: G.gloomlings.filter((g) => !g.dead && g.isle === 'main' && !g.chief).length, pip: !!G.pip, next: G.atlas.next()?.t }; });
  check('a save brings the woken isle back, fires and all', r.heart && r.stage === 3 && r.burning && !r.foes && r.pip && r.walk && r.fly > 9, r);
  }
  if (!only || only === 'b') {
  // the climber's way: tower foot, then ledge to ledge
  await open();
  r = await p.evaluate(() => { const G = __G, pl = G.player, o = []; G.peace = true; T.A.foes.forEach((g) => { g.dead = true; }); const V = pl.pos.constructor, q0 = T.st(4); pl.teleport(new V(q0.pos.x - 8, q0.pos.y + 1, q0.pos.z + 8)); __sim(30);
    let q = q0; T.fly(q.pos, 3, 200, q); o.push([q.on, T.rise(q)]); for (let k = 0; k < 3; k++) { const L = T.st(9 + k); const a = [2.2, 4.0, 5.8][k], c = { x: L.pos.x - Math.cos(a) * 2.8, z: L.pos.z - Math.sin(a) * 2.8 }; const ok = T.land(c, 300); o.push(['ledge', k + 1, ok, T.rel(), +(L.pos.y).toFixed(1)]); for (let i = 0; i < 60 && !L.on; i++) { T.face(L.pos); __sim(1, { axes: { moveY: i < 8 ? -0.3 : 0 }, press: i % 20 === 5 ? ['spell1'] : [] }); } o.push([L.on, T.rise(L)]); } T.land(T.A.T, 300); { for (let i = 0; i < 300 && !__G.ui.dialogueActive(); i++) __sim(1); for (let i = 0; i < 200 && __G.ui.dialogueActive(); i++) __sim(4, { press: ['confirm'] }); __sim(10); } return { o, pos: T.rel(), stage: T.A.stage }; });
  check('the climber\'s way: ledge to ledge', r.stage === 1, r);
  }
  if (!only || only === 'c') {
  // the foes
  await open();
  r = await p.evaluate(() => { const G = __G, A = T.A, pl = G.player, q = T.st(1), out = {}, V = pl.pos.constructor; G.peace = true; pl.teleport(new V(T.c.x + 40, 6, T.c.z + 30)); A.ignite(q); let n = 0; while (q.on && n++ < 1200) __sim(1); out.stamped = +(n / 60).toFixed(1); out.all = A.foes.length; out.alive = A.foes.filter((g) => !g.dead).length;
    G.peace = false; const g = A.foes[1]; A.foes.forEach((x) => { if (x !== g) { x.dead = true; x.obj.visible = false; } }); g.errand = null; g.mode = 'roam'; G.gloomTurn = null; pl.hp = pl.maxHp = 9; g.pos.set(q.pos.x, q.pos.y, q.pos.z + 6.4); pl.teleport(new V(q.pos.x + 3.6, q.pos.y + 0.3, q.pos.z + 1)); let k = 0; while (!q.on && k++ < 1200) { if (g.mode === 'tell') { pl.pos.x = q.pos.x; pl.pos.z = q.pos.z - q.r - 1.6; } else if (g.mode === 'stalk') { g.pos.x = q.pos.x; g.pos.z = q.pos.z + q.r + 1.8; pl.pos.x = q.pos.x + 1; pl.pos.z = q.pos.z - q.r - 0.7; } __sim(1); } out.lit = q.on; out.rocket = g.rocket !== undefined; __sim(120); out.gone = g.dead; out.nan = A.foes.some((x) => !isFinite(x.pos.x + x.pos.y)); return out; });
  check('a foe stamps a fire out', r.stamped < 15 && r.stamped > 3 && r.alive === r.all, r); check('a foe that lunges into a stack lights it and goes up with it', r.lit && r.rocket && r.gone && !r.nan, r);
  }
  console.log(errs.length ? errs.join('\n') : 'no page errors'); await b.close(); process.exit(fails || errs.length ? 1 : 0);
})();
