// Scripted playthrough using the sim hook. Prints PASS/FAIL per check.
const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const p = await b.newPage({ viewport: { width: 1280, height: 720 }, deviceScaleFactor: 1 });
  const logs = []; p.on('pageerror', (e) => logs.push('PAGEERROR: ' + e.message + '\n' + e.stack)); p.on('console', (m) => { if (m.type() === 'error') logs.push(m.text()); });
  await p.goto('http://localhost:' + (process.env.PORT || 8123) + '/index.html?fresh=1&sim=1&nodyn=1&autostart=1&q=0');
  await p.waitForFunction(() => window.__G && window.__G.ready, null, { timeout: 60000 });
  const ev = (f, a) => p.evaluate(f, a);
  const check = (name, ok, extra = '') => console.log((ok ? 'PASS ' : 'FAIL ') + name + ' ' + extra);
  const shot = (n) => p.waitForTimeout(700).then(() => p.screenshot({ path: n + '.png' }));
  // helper inside page
  await ev(() => { window.T = {
    pos: () => { const q = __G.player.pos; return [+q.x.toFixed(2), +q.y.toFixed(2), +q.z.toFixed(2)]; },
    tp: (x, y, z) => { const V = __G.player.pos.constructor; for (const c of Object.values(__G.missions?.chiefs || {})) if (c && !c.dead) { c.dead = true; c.obj.visible = false; } /* chiefs stand aside: their own mission stays open */ for (let k = 0; k < 4; k++) { for (let w = 0; w < 60 && __G.ui.dialogueActive(); w++) __sim(3, { press: w % 2 ? [] : ['confirm'] }); for (let w = 0; w < 600 && __G.celeb; w++) __sim(1); } __G.player.teleport(new V(x, y, z)); __sim(30); }, // a thank-you blocks the helm and closing it can start a shard celebration, which freezes play: see both out first
    face: (x, z) => { const q = __G.player.pos; __G.player.yaw = Math.atan2(x - q.x, z - q.z); __cam.yaw = __G.player.yaw - Math.PI; },
    // look at one gloomling alone: the others are parked so they cannot steal the aim
    solo: (g) => { T.parked = __G.gloomlings.filter((x) => x !== g && !x.dead); T.parked.forEach((x) => { x.dead = true; }); },
    // plain movement for scripted jumps: no charms, no cloak, no boots (the bot's timings are tuned for these)
    plain: () => { const G = __G; T.saved = { charms: G.state.charms.slice(), gm: G.glideMul, gs: G.glideSpeedMul, run: G.runMul, hop: G.hopV, lm: G.longMul, sc: G.springcap }; G.state.charms.length = 0; Object.assign(G, { glideMul: 1, glideSpeedMul: 1, runMul: 1, hopV: 10.5, longMul: 1, springcap: false, slippers: false, bracers: false, blades: false }); G.player.airJumps = G.player.canDouble ? 1 : 0; },
    unplain: () => { const G = __G, k = T.saved; if (!k) return; G.state.charms.length = 0; G.state.charms.push(...k.charms); Object.assign(G, { glideMul: k.gm, glideSpeedMul: k.gs }); G.applyUpgrades(); T.saved = null; }, // the rest from the save, so a prize won while plain counts
    // Sable tells the turn of a chapter: stand by her tent, talk, see it out
    sable: () => { const G = __G, st = G.state.story, k = G.keeper.pos, was = st.told; for (let t = 0; t < 8 && st.told === was; t++) { for (let i = 0; i < 1200 && (G.celeb || G.road.placing); i++) __sim(1); T.tp(k.x + 1.5, k.y + 0.5, k.z); __sim(10); __sim(1, { press: ['interact'] }); for (let i = 0; i < 80 && G.ui.dialogueActive(); i++) { __sim(20); __sim(1, { press: ['confirm'] }); } __sim(10); } return st.told - was; },
    unsolo: () => { (T.parked || []).forEach((x) => { x.dead = false; }); T.parked = []; },
    runTo: (x, z, max = 600, held = []) => { for (let i = 0; i < max; i++) { const q = __G.player.pos; if (Math.hypot(x - q.x, z - q.z) < 1) return true; __cam.yaw = Math.atan2(x - q.x, z - q.z) - Math.PI; __sim(1, { axes: { moveY: -1 }, held }); } return false; },
  }; });
  await ev(() => { __G.peace = true; }); // test-only: gloomlings ignore the player except in the combat checks
  // 1 movement + jump
  let r = await ev(() => { const y0 = __G.player.pos.y; __sim(1, { press: ['jump'], held: ['jump'] }); let mx = 0; for (let i = 0; i < 80; i++) { __sim(1, { held: ['jump'] }); mx = Math.max(mx, __G.player.pos.y - y0); } return { mx, grounded: __G.player.grounded }; });
  check('jump height ~3', r.mx > 2.5 && r.mx < 3.6 && r.grounded, JSON.stringify(r));
  r = await ev(() => { const y0 = __G.player.pos.y; __sim(1, { press: ['jump'] }); let mx = 0; for (let i = 0; i < 80; i++) { __sim(1); mx = Math.max(mx, __G.player.pos.y - y0); } return mx; });
  check('short hop is lower', r < 2.0, String(r));
  r = await ev(() => { const a = T.pos(); __cam.yaw = 0; __sim(60, { axes: { moveY: -1 } }); const b = T.pos(); return { d: Math.hypot(b[0] - a[0], b[2] - a[2]), dz: b[2] - a[2] }; });
  check('run ~8 u/s forward (-z)', r.d > 7 && r.d < 9 && r.dz < -6, JSON.stringify(r));
  // 2 befriend ember
  r = await ev(() => { const w = __G.wisps.ember.obj.position; T.tp(w.x + 1.5, w.y + 1, w.z + 1.5); __sim(5); const pr = document.getElementById('prompt').textContent; __sim(1, { press: ['interact'] }); __sim(30); return { pr, wisps: __G.state.wisps, slot1: __G.state.slot1 }; });
  check('befriend ember', r.wisps.includes('ember') && r.slot1 === 'ember', JSON.stringify(r));
  await shot('s1-ember');
  // keeper talk
  r = await ev(() => { const k = __G.keeper.pos; T.tp(k.x + 2, k.y + 1, k.z + 2); __sim(5); __sim(1, { press: ['interact'] }); const act = document.getElementById('dialogue').className; let n = 0; while (!document.getElementById('dialogue').classList.contains('hidden') && n < 40) { __sim(20); __sim(1, { press: ['confirm'] }); n++; } return { act, n }; });
  check('keeper dialogue opens and closes', r.act === '' && r.n > 0 && r.n < 40, JSON.stringify(r));
  // 3 cross bridge on foot
  r = await ev(() => { T.tp(0, 1, -10); const e = __G.P('main', 0, 43); const ok = T.runTo(e.x, e.z, 900); return { ok, pos: T.pos(), cp: __G.state.checkpoint }; });
  check('walk across bridge', r.ok && r.cp === 'main', JSON.stringify(r));
  // the first haystack: ember lights it, its hot air lifts you
  r = await ev(() => { const q = __G.hot.stacks[0], pl = __G.player; T.tp(q.pos.x, q.pos.y + 1, q.pos.z + 9); T.face(q.pos.x, q.pos.z); __sim(2); __sim(1, { press: ['spell1'] }); __sim(40); const lit = q.on; T.tp(q.pos.x, q.pos.y + 2.5, q.pos.z); const y0 = pl.pos.y; let mx = 0; for (let i = 0; i < 120; i++) { __sim(1); mx = Math.max(mx, pl.pos.y - y0); } return { lit, mx }; });
  check('ember lights a haystack and its hot air lifts you', r.lit && r.mx > 6, JSON.stringify(r));
  await ev(() => __sim(240)); await shot('s2-brazier');
  // gloomling: hurts player, flees light, dies to 2 bolts
  r = await ev(() => { __G.peace = false; const g = __G.gloomlings[2]; T.tp(g.pos.x + 1, g.pos.y + 0.5, g.pos.z); const hp0 = __G.player.hp; let hp1 = hp0; for (let i = 0; i < 900 && hp1 === hp0; i++) { __sim(1); hp1 = __G.player.hp; } /* it crouches, then lunges */ __G.player.hp = 3; __G.player.iframes = 9; T.tp(g.pos.x + 7, g.pos.y + 0.5, g.pos.z); for (let i = 0; i < 6 && !g.dead; i++) { T.face(g.pos.x, g.pos.z); __sim(1, { press: ['spell1'] }); __sim(40); } __G.peace = true; return { hp0, hp1, dead: g.dead, left: g.hp, far: +g.pos.distanceTo(__G.player.pos).toFixed(1), down: !!g.down, motes: __G.state.motes }; });
  check('gloomling hurts, then dies to ember', r.hp1 < r.hp0 && r.dead, JSON.stringify(r));
  // the ring of thorns burns and the haystack inside it catches
  r = await ev(() => { [3, 5, 9].forEach((i) => __G.gloomlings[i].die(__G, false)); const q = __G.hot.stacks.find((x) => x.thorns); T.tp(q.pos.x, q.pos.y + 1.5, q.pos.z + 12); T.face(q.pos.x, q.pos.z); __sim(1, { press: ['spell1'] }); let caught = false; for (let i = 0; i < 420; i++) { __sim(1); caught = caught || q.on; } return { burnt: __G.brambles.filter((x) => x.state === 2).length, caught }; });
  check('fire spreads through brambles and lights the haystack inside', r.burnt >= 9 && r.caught, JSON.stringify(r));
  // gale
  r = await ev(() => { const w = __G.wisps.gale.obj.position; T.tp(w.x + 1, w.y, w.z + 1); __sim(10); __sim(1, { press: ['interact'] }); __sim(30); return { wisps: __G.state.wisps, glide: __G.player.canGlide, s2: __G.state.slot2 }; });
  check('befriend gale', r.glide && r.s2 === 'gale', JSON.stringify(r));
  // glide hill -> perch
  r = await ev(() => { const b = __G.hot.stacks[6]; { const h = __G.P('main', -26, -8); T.tp(h.x, h.y + 3, h.z); } __sim(20); T.face(b.pos.x, b.pos.z); const start = T.pos(); __sim(1, { press: ['jump'], held: ['jump'], axes: { moveY: -1 } }); let i = 0; for (; i < 600; i++) { __cam.yaw = Math.atan2(b.pos.x - __G.player.pos.x, b.pos.z - __G.player.pos.z) - Math.PI; __sim(1, { held: ['jump'], axes: { moveY: -1 } }); if (__G.player.grounded && i > 30) break; if (Math.hypot(b.pos.x - __G.player.pos.x, b.pos.z - __G.player.pos.z) < 5) break; } return { start, end: T.pos(), i, by: b.pos.y, hp: __G.player.hp, perch: [b.pos.x, b.pos.y, b.pos.z] }; });
  check('glide from hill reaches perch', Math.hypot(r.end[0] - r.perch[0], r.end[2] - r.perch[2]) < 9 && r.end[1] >= r.by - 0.5, JSON.stringify(r));
  await shot('s3-perch');
  r = await ev(() => { const H = __G.hot, q = H.stacks[6]; __sim(60); T.tp(q.pos.x + 5, q.pos.y + 1, q.pos.z); __sim(200); T.face(q.pos.x, q.pos.z); __sim(1, { press: ['spell1'] }); __sim(60); return { lit: q.on, next: __G.atlas.next().t }; });
  check('the haystack on the far perch lights too; the tower is next', r.lit && /tower/.test(r.next), JSON.stringify(r));
  // terra, on Galecrest
  r = await ev(() => { [6, 7, 8].forEach((i) => __G.gloomlings[i].die(__G, false)); const w = __G.wisps.terra.obj.position; T.tp(w.x + 1, w.y, w.z + 1); __sim(10); __sim(1, { press: ['interact'] }); __sim(30); const at = __G.level; { const q = __G.P('main', 0, 40); T.tp(q.x, q.y + 1, q.z); } return { w: __G.state.wisps, at }; });
  check('befriend terra on Galecrest', r.w.includes('terra') && r.at === 'gale', JSON.stringify(r));
  // pillar lift
  r = await ev(() => { T.tp(3, 2, 8); __sim(30); const y0 = __G.player.pos.y; __G.state.slot1 = 'terra'; __sim(1, { press: ['spell1'] }); let mx = 0; for (let i = 0; i < 90; i++) { __sim(1); mx = Math.max(mx, __G.player.pos.y - y0); } return { mx, rest: __G.player.pos.y - y0, on: !!__G.player.standingOn }; });
  check('terra pillar lifts player ~4.7+', r.mx > 4.6 && r.on, JSON.stringify(r));
  // combos
  r = await ev(() => { [0, 1, 2].forEach((i) => __G.gloomlings[i].die(__G, false)); __G.state.slot1 = 'ember'; __G.state.slot2 = 'gale'; { const q = __G.P('main', -10, 18); T.tp(q.x, q.y + 2, q.z); } __sim(30); const y0 = __G.player.pos.y; __sim(1, { press: ['combo'] }); __sim(20); const w = __G.spells.whirls[0]; T.runTo(w.pos.x, w.pos.z, 200); let mx = 0; for (let i = 0; i < 200; i++) { __sim(1, { held: ['jump'] }); mx = Math.max(mx, __G.player.pos.y - y0); } return { mx }; });
  check('firewhirl lifts player high', r.mx > 9, JSON.stringify(r));
  r = await ev(() => { __sim(300); __G.state.slot1 = 'gale'; __G.state.slot2 = 'terra'; T.tp(3, 2, 12); __sim(30); __G.player.yaw = 0; const a = T.pos(); __sim(1, { press: ['combo'] }); __sim(240); const b = T.pos(); return { a, b, on: !!__G.player.standingOn }; });
  check('skystone carries player', r.on && Math.hypot(r.b[0] - r.a[0], r.b[2] - r.a[2]) > 20 && r.b[1] - r.a[1] > 6, JSON.stringify(r));
  r = await ev(() => { __sim(400); __G.state.slot1 = 'ember'; __G.state.slot2 = 'terra'; __G.peace = false; const g = __G.gloomlings.find((x) => !x.dead); T.tp(g.pos.x, g.pos.y + 1, g.pos.z + 9); T.face(g.pos.x, g.pos.z); __sim(1, { press: ['combo'] }); __sim(120); __G.peace = true; return { dead: g.dead, m: __G.spells.meteors.length }; });
  check('meteor kills gloomling', r.dead, JSON.stringify(r));
  // fall off -> respawn
  r = await ev(() => { __sim(300); { const q = __G.P('main', 0, 28); T.tp(q.x, q.y + 2, q.z); } __sim(30); const hp = __G.player.hp; { const c = __G.P('main', 0, 0); T.tp(c.x + 118, 5, c.z); } __sim(260); return { hp, hp2: __G.player.hp, pos: T.pos() }; });
  check('falling costs a heart and returns to safe ground', r.hp2 === r.hp - 1 || r.hp2 === 3 || r.hp2 === 4, JSON.stringify(r));
  // heart
  r = await ev(() => { const H = __G.hot, pl = __G.player; T.tp(H.T.x + 2, H.top + 1, H.T.z); for (let i = 0; i < 300 && !__G.ui.dialogueActive(); i++) __sim(1); for (let i = 0; i < 200 && __G.ui.dialogueActive(); i++) __sim(4, { press: ['confirm'] }); __sim(20); /* Bram has to let go of it */ const took = H.stage === 1; __cam.yaw = Math.PI; __sim(1, { axes: { moveY: -1 }, held: ['jump'], press: ['jump'] }); for (let i = 0; i < 150; i++) __sim(1, { axes: { moveY: -1 }, held: ['jump'] }); return { took, stage: H.stage, air: !pl.grounded, wave: __G.heart.wave }; });
  check('take the last flame, jump, and the isle wakes under you', r.took && r.stage === 2 && r.air && r.wave > 20, JSON.stringify(r));
  await shot('s4-wave');
  r = await ev(() => { for (let i = 0; i < 1500 && __G.hot.stage < 3; i++) __sim(1, { axes: { moveY: i < 120 ? -1 : 0 }, held: ['jump'] }); __sim(60); return { stage: __G.hot.stage, burning: __G.hot.stacks.filter((q) => q.lv === 'main').every((q) => q.on), heart: __G.state.heart, cut: !!__G.cut, alive: __G.gloomlings.filter((g) => !g.dead && !g.chief && g.isle === 'main').length, saved: JSON.parse(localStorage.getItem('wispwild-save-v1')).heart }; });
  check('isle awake, every haystack burning, gloomlings gone, saved', r.stage === 3 && r.burning && r.heart && !r.cut && r.alive === 0 && r.saved, JSON.stringify(r));
  await ev(() => __sim(120)); await shot('s5-awake');
  // lighthouse
  r = await ev(() => { const G = __G; for (let i = 0; i < 1200 && (G.road.got() < 1 || G.celeb); i++) __sim(1); const got = G.road.got(), k = G.keeper.pos; T.tp(k.x + 2, k.y + 1, k.z + 2); __sim(5); __sim(1, { press: ['interact'] }); for (let i = 0; i < 1200 && (G.ui.dialogueActive() || G.road.placing || i < 60); i++) __sim(1, { press: i % 20 ? [] : ['confirm'] }); __sim(60); return { got, lh: G.state.lighthouse, placed: G.state.road.placed, maxHp: G.player.maxHp }; });
  check('the first piece of the sun lights the lighthouse', r.got === 1 && r.lh && r.placed === 1 && r.maxHp === 4, JSON.stringify(r));
  await ev(() => { T.tp(6, 3, 12); __cam.yaw = 0.9; __cam.pitch = 0.2; __sim(200); }); await shot('s6-home');
  // ---------- Mistmere ----------
  r = await ev(() => { const fs = __G.ferryStone; T.tp(fs.x - 4, fs.top + 1, fs.z); __sim(10); const pr = document.getElementById('prompt').textContent; __sim(1, { press: ['interact'] }); __sim(300); const mid = T.pos(); __sim(420); return { pr, mid, end: T.pos(), cp: __G.state.checkpoint, at: fs.at, ferry: !!__G.ferry }; });
  check('ferry carries player to Mistmere', r.cp === 'mist' && r.at === 'mist' && !r.ferry && r.end[0] > 115 && r.mid[1] > 3, JSON.stringify(r));
  await ev(() => { { const q = __G.P('mist', -38, 0); T.runTo(q.x, q.z, 400); } __cam.yaw = -1.3; __cam.pitch = 0.2; __sim(60); }); await shot('m1-arrive');
  // G.peace is a test-only switch: gloomlings ignore the player, so non-combat checks are not disturbed
  r = await ev(() => { const w = __G.wisps.tide.obj.position; T.tp(w.x + 1, w.y, w.z + 1); __sim(10); __sim(1, { press: ['interact'] }); __sim(30); return __G.state.wisps; });
  check('befriend tide', r.includes('tide'), JSON.stringify(r));
  r = await ev(() => { const W = __G.surf, pl = __G.player; __G.state.slot1 = 'tide'; __G.state.slot2 = 'ember'; const q = W.pt(W.up, 10); T.tp(q.x, __G.groundAt(q.x, q.z, 20) + 0.5, q.z + 8); T.face(q.x, q.z); __sim(1, { press: ['spell1'] }); __sim(50); const wet = !!W.up.wet; const a = W.pt(W.up, W.up.wet ? W.up.wet.a + 5 : 5); pl.teleport(new pl.pos.constructor(a.x, a.y + 0.3, a.z)); __sim(30); return { wet, riding: W.riding, v: W.cur?.v }; });
  check('tide thrown into the flume runs uphill and carries you', r.wet && r.riding, JSON.stringify(r));
  r = await ev(() => { const sd = __G.seeds; T.tp(sd[0].pos.x - 7, sd[0].pos.y + 1, sd[0].pos.z + 1); for (let i = 0; i < 3; i++) { T.tp(sd[i].pos.x - 6, sd[i].pos.y + 1, sd[i].pos.z + 1); T.face(sd[i].pos.x, sd[i].pos.z); __sim(1, { press: ['spell1'] }); __sim(90); } T.tp(sd[0].pos.x - 7, sd[0].pos.y + 1, sd[0].pos.z + 1); return sd.slice(0, 3).map((x) => x.grown); });
  check('water grows the three seed pads', r.every(Boolean), JSON.stringify(r));
  await ev(() => { __cam.yaw = -1.9; __cam.pitch = 0.15; __sim(30); }); await shot('m2-pads');
  r = await ev(() => {
    const sd = __G.seeds, pl = __G.player, led = __G.surf.lands[1].p, targets = [sd[0].pos, sd[1].pos, sd[2].pos, { x: led.x - 3.5, z: led.z + 0.3 }]; let stage = 0, maxY = -99;
    for (let i = 0; i < 1500; i++) {
      for (let k = 0; k < 3; k++) if (sd[k].plat.bounceT > 0.33 && stage === k) stage = k + 1;
      const t = targets[stage], dx = t.x - pl.pos.x, dz = t.z - pl.pos.z, d = Math.hypot(dx, dz), want = Math.min(1, d / 2.2);
      __cam.yaw = Math.atan2(dx, dz) - Math.PI; __sim(1, { axes: { moveY: -want } }); maxY = Math.max(maxY, pl.pos.y);
      if (stage === 3 && pl.grounded && pl.pos.y > led.y - 1) break;
    }
    return { stage, pos: T.pos(), ledgeY: led.y, maxY };
  });
  check('bounce pads carry player up to the ledge', r.stage === 3 && r.pos[1] > r.ledgeY - 1, JSON.stringify(r));
  r = await ev(() => { const W = __G.surf; __sim(30); const l = W.lands[1]; T.tp(l.base.x, l.base.y + 0.3, l.base.z); let m = -99; for (let i = 0; i < 200; i++) { __sim(1); m = Math.max(m, __G.player.pos.y); } return { on: l.on, up: m - l.p.y }; });
  check('the ledge landing keeps a geyser that brings you back up', r.on && r.up > 1, JSON.stringify(r));
  // the two tougher gloomlings, and freezing
  r = await ev(() => { const g = __G.gloomlings.find((x) => x.constructor.name === 'Gloomshell' && !x.dead); T.solo(g); __G.peace = false; __G.player.iframes = 999; __G.state.slot1 = 'ember'; __G.state.slot2 = 'terra'; T.tp(g.pos.x + 7, g.pos.y + 1, g.pos.z); T.face(g.pos.x, g.pos.z); __sim(1, { press: ['spell1'] }); __sim(40); const hpA = g.shellHp; T.tp(g.pos.x + 4.5, g.pos.y + 1, g.pos.z); T.face(g.pos.x, g.pos.z); __sim(1, { press: ['spell2'] }); __sim(100); const fl = g.shellHp <= 0; T.tp(g.pos.x + 7, g.pos.y + 1, g.pos.z); T.face(g.pos.x, g.pos.z); __sim(1, { press: ['spell1'] }); __sim(40); T.unsolo(); return { hpA, fl, hpB: g.hp }; });
  check('the pot crab: fire dents its pot, a pillar knocks it off, and then it burns', r.hpA === 3 && r.fl && r.hpB < 2, JSON.stringify(r));
  r = await ev(() => { const g = __G.gloomlings.find((x) => x.constructor.name === 'Gloomwing' && !x.dead); T.solo(g); __G.player.iframes = 999; __G.state.slot1 = 'ember'; __G.state.slot2 = 'gale'; T.tp(g.pos.x + 6, g.pos.y, g.pos.z); const up = g.pos.y - __G.player.pos.y; T.face(g.pos.x, g.pos.z); __sim(1, { press: ['spell2'] }); __sim(100); const down = g.stun > 0 && !g.air; for (let i = 0; i < 5 && !g.dead; i++) { T.tp(g.pos.x + 5, g.pos.y + 1, g.pos.z); T.face(g.pos.x, g.pos.z); __sim(1, { press: ['spell1'] }); __sim(30); } const dead = g.dead; T.unsolo(); return { up, down, dead }; });
  check('gust knocks a gloomwing out of the sky, fire finishes it', r.up > 2 && r.down && r.dead, JSON.stringify(r));
  r = await ev(() => { const g = __G.gloomlings.find((x) => x.constructor.name === 'Gloomling' && x.isle === 'mist' && !x.dead); T.solo(g); __G.player.iframes = 999; __G.state.slot1 = 'tide'; __G.state.slot2 = 'gale'; T.tp(g.pos.x + 6, g.pos.y + 1, g.pos.z); T.face(g.pos.x, g.pos.z); __sim(1, { press: ['spell1'] }); __sim(60); const soaked = g.soak > 0; T.face(g.pos.x, g.pos.z); __sim(1, { press: ['spell2'] }); __sim(40); const frozen = g.frozen > 0; __G.state.slot1 = 'ember'; T.face(g.pos.x, g.pos.z); __sim(1, { press: ['spell1'] }); __sim(40); const dead = g.dead; T.unsolo(); __G.peace = true; __G.player.iframes = 0; return { soaked, frozen, dead }; });
  check('water then wind freezes a gloomling; one hit shatters it', r.soaked && r.frozen && r.dead, JSON.stringify(r));
  r = await ev(() => { const G = __G, W = G.surf, pl = G.player; T.tp(W.cis.x + 4.8, W.cis.y + 0.5, W.cis.z); G.state.slot1 = 'tide'; T.face(W.cis.x, W.cis.z); __sim(1, { press: ['spell1'] }); __sim(60); const woke = W.stage; let n = 0, v = 0; while (W.stage < 2 && n++ < 1500) { v = Math.max(v, W.cur?.v || 0); __sim(1); } const h2 = G.state.heart2, air = !pl.grounded; for (let i = 0; i < 1500 && W.stage < 3; i++) __sim(1); __sim(60); return { woke, v, h2, air, stage: W.stage, springs: G.state.springs, cut: !!G.cut, alive: G.gloomlings.filter((g) => !g.dead && !g.chief && g.isle === 'mist').length }; });
  check('the last water wakes, carries you down, and Mistmere wakes as you fly', r.woke === 1 && r.v > 20 && r.h2 && r.air && r.stage === 3 && !r.cut && r.alive === 0, JSON.stringify(r));
  r = await ev(() => { __sim(600); const m = __G; const h = m.heart2.pos; T.tp(h.x - 12, h.y + 2, h.z); __sim(60); return { wade: T.pos(), wading: m.player.wading, lakeVisible: true }; });
  check('lake has filled and the player wades in it', r.wading && r.wade[1] > 2 && r.wade[1] < 4, JSON.stringify(r));
  await ev(() => { __cam.yaw = -1.57; __cam.pitch = 0.3; __sim(20); }); await shot('m3-lake');
  await ev(() => { const h = __G.heart2.pos; T.tp(h.x - 24, h.y + 4, h.z + 6); __cam.yaw = -1.3; __cam.pitch = 0.22; __sim(120); }); await shot('m4-awake');
  await ev(() => { __G.peace = false; });
  // the three Tide combinations
  r = await ev(() => { __G.state.slot1 = 'ember'; __G.state.slot2 = 'tide'; { const q = __G.P('mist', -32, 2); T.tp(q.x, q.y + 3, q.z); } __sim(40); const y0 = __G.player.pos.y; __sim(1, { press: ['combo'] }); let mx = 0; for (let i = 0; i < 120; i++) { __sim(1); mx = Math.max(mx, __G.player.pos.y - y0); } return mx; });
  check('geyser launches the player ~11 up', r > 9.5 && r < 13, String(r));
  r = await ev(() => { __sim(300); __G.state.slot1 = 'gale'; __G.state.slot2 = 'tide'; { const q = __G.P('mist', -32, 2); T.tp(q.x, q.y + 3, q.z); } __sim(40); const a = T.pos(); __cam.yaw = Math.PI / 2; __sim(1, { press: ['combo'] }); __sim(200, { axes: { moveY: -1 } }); const b = T.pos(); return { a, b, ices: __G.spells.ices.length, edge: __G.P('mist', -44, 2).x }; });
  check('frostpath lets the player walk out over open sky', r.b[0] < r.edge - 4 && Math.abs(r.b[1] - r.a[1]) < 0.6 && r.ices > 5, JSON.stringify(r));
  r = await ev(() => { __sim(500); __G.state.slot1 = 'terra'; __G.state.slot2 = 'tide'; { const q = __G.P('mist', -32, 2); T.tp(q.x, q.y + 3, q.z); } __sim(40); const y0 = __G.player.pos.y; __sim(1, { press: ['combo'] }); __sim(80); const b = __G.spells.bloom; return b ? { leaves: b.leaves.length, tops: b.leaves.map((l) => +(l.top - y0).toFixed(1)) } : null; });
  check('bloom grows five leaves up to ~11.5', r && r.leaves === 5 && r.tops[4] > 11, JSON.stringify(r));
  await ev(() => { __cam.yaw = 0.8; __cam.pitch = 0.1; __sim(10); }); await shot('m5-bloom');
  r = await ev(() => { __sim(400); const fs = __G.ferryStone; T.tp(fs.x + 4, fs.top + 1, fs.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(720); return { cp: __G.state.checkpoint, at: fs.at, pos: T.pos() }; });
  check('ferry returns home', r.cp === 'home' && r.at === 'home', JSON.stringify(r));

  // Pip's workshop and the double jump
  r = await ev(() => { __G.state.motes = 200; const k = __G.pip.pos; T.tp(k.x - 2.2, k.y + 1, k.z - 2.2); __sim(10); const pr = document.getElementById('prompt').textContent; __sim(1, { press: ['interact'] }); let n = 0; while (!document.getElementById('dialogue').classList.contains('hidden') && n < 40) { __sim(20); __sim(1, { press: ['confirm'] }); n++; } const open = !document.getElementById('pause').classList.contains('hidden'), title = document.getElementById('pause-title').textContent; for (let i = 0; i < 4; i++) __sim(1, { press: ['down'] }); __sim(1, { press: ['confirm'] }); __sim(1, { press: ['back'] }); __sim(5); const y0 = __G.player.pos.y; __sim(1, { press: ['jump'], held: ['jump'] }); __sim(22, { held: ['jump'] }); __sim(1, { press: ['jump'], held: ['jump'] }); let mx = 0; for (let i = 0; i < 30; i++) { __sim(1, { held: ['jump'] }); mx = Math.max(mx, __G.player.pos.y - y0); } return { pr, open, title, motes: __G.state.motes, dbl: __G.player.canDouble, mx }; });
  check('Pip sells the double jump for 60 motes', r.open && r.motes === 140 && r.dbl && r.mx > 4.5, JSON.stringify(r));

  // ---------- Galecrest: ride the vents, ring the bells with wind ----------
  const ferryTo = (downs) => ev((downs) => { { const G = __G; for (let i = 0; i < 2400 && (G.celeb || G.road.placing || G.ui.dialogueActive()); i++) __sim(1, { press: i % 20 || !G.ui.dialogueActive() ? [] : ['confirm'] }); } const fs = __G.ferryStone; T.tp(fs.x, fs.top + 1, fs.z); __sim(10); if (fs.at !== 'home') { __sim(1, { press: ['interact'] }); __sim(1300); T.tp(fs.x, fs.top + 1, fs.z); __sim(10); } __sim(1, { press: ['interact'] }); const title = document.getElementById('pause-title').textContent; for (let i = 0; i < downs; i++) __sim(1, { press: ['down'] }); __sim(1, { press: ['confirm'] }); __sim(1300); return { title, cp: __G.state.checkpoint, at: fs.at, pos: T.pos() }; }, downs);
  await ev(() => { window.T.ride = (v, c) => { const pl = __G.player; T.tp(v.pos.x, v.pos.y + 0.5, v.pos.z); for (let i = 0; i < 300 && pl.pos.y < v.pos.y + v.h - 1; i++) __sim(1, { held: ['jump'] }); for (let i = 0; i < 700; i++) { const q = pl.pos, d = Math.hypot(c.x - q.x, c.z - q.z); __cam.yaw = Math.atan2(c.x - q.x, c.z - q.z) - Math.PI; __sim(1, { held: d > 4 ? ['jump'] : [], axes: { moveY: d > 3.5 ? -1 : 0 } }); if (pl.grounded && d < 4.5) break; } return T.pos(); }; window.T.gust = (c) => { __G.state.slot1 = 'gale'; __G.state.slot2 = 'ember'; T.face(c.pos.x, c.pos.z); __sim(1, { press: ['spell1'] }); __sim(40); return c.lit; }; });
  r = await ferryTo(1);
  check('ferry menu takes the player to Galecrest', r.title === 'Where to?' && r.cp === 'gale', JSON.stringify(r));
  r = await ev(() => { const C = ['gc1', 'gc2', 'gc3'].map((c) => __G.P(c, 0, 0)), V = __G.vents, out = {}; __G.peace = true; // wandering gloomwings can knock the player out of a column; that is fair in play but makes this check random
    T.ride(V[0], C[0].clone().add({ x: -3, y: 0, z: 1 })); out.c0 = T.pos()[1] > C[0].y - 1;
    T.ride(V[1], C[1].clone().add({ x: -2.5, y: 0, z: 0 })); out.c1 = T.pos()[1] > C[1].y - 1;
    const m = __G.mills[0]; T.tp(m.x - 7, m.y + 1, m.z); __sim(5); __G.state.slot1 = 'gale'; __G.state.slot2 = 'ember'; T.face(m.x, m.z); __G.peal.aim = null; __sim(1, { press: ['spell1'] }); __sim(5); const timer = V[2].timer; if (__G.hang) __sim(200); T.runTo(V[2].pos.x, V[2].pos.z, 600);
    T.ride(V[2], C[2].clone().add({ x: 2.5, y: 0, z: 0 })); out.c2 = T.pos()[1] > C[2].y - 1; out.timer = timer; return { out }; });
  check('vents carry the player to all three crests; wind turns the mill', r.out.c0 && r.out.c1 && r.out.c2 && r.out.timer > 10, JSON.stringify(r));
  r = await ev(() => { const G = __G, W = G.peal, pl = G.player, q = G.P('gc3', 0, 0); T.tp(q.x, q.y + 1, q.z); __sim(20); let i = 15, n = 0; while (i < 25 && n++ < 2500) { const b = i === 24 ? W.great : W.bells[i]; T.face(b.pos.x, b.pos.z); __cam.yaw = Math.atan2(b.pos.x - pl.pos.x, b.pos.z - pl.pos.z) - Math.PI; __sim(1, { held: ['jump'] }); if (W.zip) continue; if (W.chain.includes(b) || W.stage) { i++; continue; } if (b.muff) { if (G.spells.cd.ember <= 0) G.spells.cast('ember'); } else if (W.aim === b && G.spells.cd.gale <= 0) G.spells.cast('gale'); }
    const o = { at: i, n, h4: G.state.heart4 }; n = 0; while (!G.ray.riding && n++ < 500) __sim(1); o.loft = G.ray.riding; __sim(420); if (G.ray.riding) { const h = G.heart4.pos; G.ray.pos.set(h.x + 12, h.y + 6, h.z + 12); G.ray.dismount(false); } for (let k = 0; k < 600 && W.stage < 3; k++) __sim(1); __sim(400); G.peace = false; return { ...o, stage: W.stage, cut: !!G.cut, alive: G.gloomlings.filter((g) => !g.dead && !g.chief && g.isle === 'gale').length }; });
  check('bell to bell without landing, the great bell rings, Loft catches you and Galecrest wakes', r.h4 && r.loft && r.stage === 3 && !r.cut && r.alive === 0, JSON.stringify(r));
  await ev(() => { const h = __G.heart4.pos; T.tp(h.x - 20, h.y + 3, h.z + 14); __cam.yaw = 2.2; __cam.pitch = 0.2; __sim(120); }); await shot('g1-awake');

  // ---------- Duskmoor: the dark hurts; gather the lost lights ----------
  r = await ferryTo(2);
  check('ferry menu takes the player to Duskmoor', r.cp === 'dusk', JSON.stringify(r));
  r = await ev(() => { __G.peace = false; T.parked = __G.gloomlings.filter((g) => !g.dead && !g.chief && g.isle === 'dusk'); T.parked.forEach((g) => { g.dead = true; }); const pl = __G.player; pl.hp = pl.maxHp; const safe = __G.lanterns[0].lit; __sim(300); const hpSpawn = pl.hp; const W = __G.glim, off = W.all.filter((g) => g.st !== 'held'); off.forEach((g) => { g.st = 'off'; }); W.count = 0; const dk = __G.lanterns[9].pos; T.tp(dk.x + 3, dk.y + 1, dk.z); __sim(300); const hpDark = pl.hp; pl.hp = pl.maxHp; off.forEach((g) => { g.st = 'wait'; }); return { safe, hpSpawn, hpDark, max: pl.maxHp }; });
  check('the jetty lantern keeps arrivals safe; the dark hurts', r.safe && r.hpSpawn === r.max && r.hpDark < r.max, JSON.stringify(r));
  r = await ev(() => { const G = __G, W = G.glim, pl = G.player; T.unsolo(); G.peace = true; const l = G.lanterns[1]; T.tp(l.pos.x + 5, l.pos.y + 1, l.pos.z); __sim(10); G.state.slot1 = 'ember'; G.state.slot2 = 'gale'; T.face(l.pos.x, l.pos.z); __sim(1, { press: ['spell1'] }); __sim(120); const shy = l.lit && l.shy.every((g) => g.st !== 'held'); const g = W.all.find((x) => x.st === 'wait'), n0 = W.n; T.tp(g.pos.x, g.pos.y - 0.6, g.pos.z); __sim(5); const n1 = W.n; const c = W.clots[8]; T.tp(c.pos.x, c.pos.y + 1, c.pos.z - c.r - 4); T.runTo(c.pos.x, c.pos.z, 90); const small = c.dead; for (const x of W.all) if (x.st === 'wait') x.st = 'with'; for (const q of W.clots) { __sim(2); if (W.n >= q.need) { T.tp(q.pos.x, q.pos.y + 1, q.pos.z - q.r - 1.5); T.runTo(q.pos.x, q.pos.z, 60); __sim(170); } } return { shy, n0, n1, small, big: c.dead, n: W.n, clots: W.clots.filter((q) => q.dead).length }; });
  check('fire brings shy lights out of a lantern, lights follow you, and a big enough light bursts the clots of dark', r.shy && r.n1 > r.n0 && !r.small && r.big && r.clots === 9, JSON.stringify(r));
  r = await ev(() => { const G = __G, W = G.glim, c = W.c, pl = G.player; for (const x of W.all) if (x.st !== 'with' && W.all.filter((q) => q.st === 'with').length < 101) x.st = 'with'; T.tp(c.x + 5, c.y + 1, c.z - 16.5); __sim(5); const n = W.n; T.runTo(c.x, c.z, 200); const o = { n, stage: W.stage, h5: G.state.heart5, d: Math.hypot(pl.pos.x - c.x, pl.pos.z - c.z), y: pl.pos.y - c.y, comet: W.comet, lv: G.level }; for (let i = 0; i < 1500 && W.stage < 3; i++) __sim(1); __sim(500); return { ...o, end: W.stage, cut: !!G.cut, alive: G.gloomlings.filter((g) => !g.dead && !g.chief && g.isle === 'dusk').length }; });
  check('a hundred lights break the dome and go up as stars: Duskmoor wakes', r.stage >= 2 && r.h5 && r.end === 3 && !r.cut && r.alive === 0, JSON.stringify(r));
  await ev(() => { const h = __G.heart5.pos; T.tp(h.x + 18, h.y + 3, h.z - 16); __cam.yaw = 0.8; __cam.pitch = 0.2; __sim(120); }); await shot('d1-awake');

  r = await ev(() => { __G.peace = false; const S = __G.spells, pl = __G.player, V = pl.pos.constructor; T.tp(0, 1, 8); pl.yaw = Math.PI; const g = __G.gloomlings.find((x) => !x.dead && !x.boss); const keep = g.pos.clone(); g.pos.set(pl.pos.x, pl.pos.y, pl.pos.z - 9); const over = new V(pl.pos.x + 0.3, pl.pos.y + 7, pl.pos.z - 1.5); __G.fires.push({ lit: false, top: over }); const t = S.aim(34, true); __G.fires.pop(); g.pos.set(pl.pos.x, pl.pos.y + 4.2, pl.pos.z - 7); const t2 = S.aim(11, false); g.pos.copy(keep); __G.peace = true; return { foe: !!t && Math.abs(t.y - over.y) > 1, wing: !!t2 }; });
  check('auto-aim prefers the foe in front over something overhead, still finds flyers', r.foe && r.wing, JSON.stringify(r));
  // ---------- sparklings and Sable's thanks ----------
  r = await ev(() => { const sp = __G.sparks.find((x) => x.id === 'home3'); T.tp(sp.pos.x + 3, sp.pos.y - 1, sp.pos.z); T.runTo(sp.pos.x, sp.pos.z, 200); __sim(5); const n = Object.keys(__G.state.sparks).length; return { taken: sp.taken, n, hud: document.getElementById('spark-count').textContent }; });
  check('a sparkling is picked up and counted', r.taken && r.n >= 1 && r.hud.startsWith(String(r.n)), JSON.stringify(r));
  r = await ev(() => { /* the pieces first: whatever you carry goes up before she talks of anything else */ { const G = __G, k = G.keeper.pos; T.tp(k.x + 2, k.y + 1, k.z + 2); for (let j = 0; j < 4; j++) { for (let i = 0; i < 1500 && (i < 260 || G.celeb || G.road.placing || G.ui.dialogueActive()); i++) __sim(1, { press: i % 20 || !G.ui.dialogueActive() ? [] : ['confirm'] }); if (G.road.waiting() > 0) __sim(1, { press: ['interact'] }); } } __G.sparks.slice(0, 12).forEach((sp) => { if (!sp.taken) __G.onSpark(sp); }); const tier0 = __G.state.sparkTier, k = __G.keeper.pos; T.tp(k.x + 2, k.y + 1, k.z + 2); __sim(5); __sim(1, { press: ['interact'] }); let n = 0; while (!document.getElementById('dialogue').classList.contains('hidden') && n < 40) { __sim(20); __sim(1, { press: ['confirm'] }); n++; } return { tier0, tier: __G.state.sparkTier }; });
  check('Sable gives a reward for enough sparklings', r.tier > r.tier0, JSON.stringify(r));

  // ---------- Hushpeak and the ending ----------
  r = await ferryTo(3);
  check('ferry menu takes the player to Hushpeak', r.title === 'Where to?' && r.cp === 'hush' && r.at === 'hush', JSON.stringify(r));
  await ev(() => { { const q = __G.P('hush', -25, 0); T.runTo(q.x, q.z, 300); } __cam.yaw = -1.57; __cam.pitch = -0.12; __sim(40); }); await shot('h1-arrive');
  r = await ev(() => {
    __G.peace = true; __G.state.slot1 = 'tide'; __G.state.slot2 = 'gale'; const pl = __G.player, sd = __G.seeds.slice(4), out = [];
    const targets = ['h1', 'h2', 'h3', 'h4', 'arena'].map((id, k) => { const q = id === 'arena' ? __G.heart3.pos : __G.seeds[5 + k].pos; return id === 'arena' ? { x: sd[4].pos.x + (q.x - sd[4].pos.x) * 0.42, z: sd[4].pos.z + (q.z - sd[4].pos.z) * 0.42, y: q.y } : { x: q.x, z: q.z, y: q.y }; });
    T.tp(sd[0].pos.x - 6, sd[0].pos.y + 1, sd[0].pos.z);
    for (let k = 0; k < 5; k++) {
      const pad = sd[k], tg = targets[k]; T.face(pad.pos.x, pad.pos.z); __sim(1, { press: ['spell1'] }); __sim(70); if (!pad.grown) { out.push('pad ' + k + ' did not grow'); break; }
      let bounced = false, ok = false;
      for (let i = 0; i < 700; i++) {
        if (pad.plat.bounceT > 0.3) bounced = true; const t = bounced ? tg : pad.pos, dx = t.x - pl.pos.x, dz = t.z - pl.pos.z, d = Math.hypot(dx, dz);
        __cam.yaw = Math.atan2(dx, dz) - Math.PI; __sim(1, { axes: { moveY: -Math.min(1, d / 2.2) } });
        if (bounced && pl.grounded && pl.pos.y > tg.y - 1.2) { ok = true; break; }
      }
      out.push(ok ? 'up ' + (k + 1) : 'stuck at ' + k + ' ' + JSON.stringify(T.pos())); if (!ok) break;
      if (k < 4) { const nx = sd[k + 1]; for (let i = 0; i < 300 && Math.hypot(nx.pos.x - pl.pos.x, nx.pos.z - pl.pos.z) > 4.2; i++) { __cam.yaw = Math.atan2(nx.pos.x - pl.pos.x, nx.pos.z - pl.pos.z) - Math.PI; __sim(1, { axes: { moveY: -0.6 } }); } __sim(10); }
    }
    __sim(30); return { out, pos: T.pos(), cp: __G.state.checkpoint };
  });
  check('five big pads carry the player up the tiers to the arena', r.out.length === 5 && r.out[4] === 'up 5' && r.cp === 'arena', JSON.stringify(r));
  r = await ev(() => { __G.peace = false; __sim(200); const h = __G.hush, pl = __G.player; const woke = h.state; let sawOrb = false, sawRing = false; for (let i = 0; i < 480; i++) { pl.iframes = 2; __sim(1); if (h.orbs.length) sawOrb = true; if (h.rings.length) sawRing = true; } __G.state.slot1 = 'ember'; __G.state.slot2 = 'tide'; T.face(h.pos.x, h.pos.z); __sim(1, { press: ['spell1'] }); __sim(40); return { woke, sawOrb, sawRing, hp: h.hp }; });
  check('the Hush wakes, attacks, and shrugs off a spell', r.woke === 'fight' && r.sawOrb && r.sawRing && r.hp === 8, JSON.stringify(r));
  await ev(() => { __cam.yaw = 3.14; __cam.pitch = 0.3; __sim(10); }); await shot('h2-boss');
  r = await ev(() => {
    const G = __G, h = G.hush, pl = G.player, P = G.peal, log = [], safe = () => { pl.iframes = 9; pl.hp = pl.maxHp; };
    for (let k = 0; k < 4 && h.phase === 0; k++) { const hp = h.hp; T.tp(h.pos.x, h.pos.y + 8, h.pos.z); for (let i = 0; i < 240 && h.hp === hp; i++) { safe(); T.face(h.pos.x, h.pos.z); __sim(1, { axes: { moveY: Math.hypot(h.pos.x - pl.pos.x, h.pos.z - pl.pos.z) > 0.8 ? -1 : 0 } }); } } log.push([h.phase, h.hp]);
    for (let i = 0; i < 4200 && h.phase === 1; i++) { safe(); T.face(h.pos.x, h.pos.z); const dx = h.pos.x - pl.pos.x, dz = h.pos.z - pl.pos.z, d = Math.hypot(dx, dz); __sim(1, { axes: { moveX: 1, moveY: d > 9 ? -0.5 : 0.4 } }); pl.yaw = Math.atan2(dx, dz); const k = h.frozen > 0 ? 'ember' : h.soak > 0 && d < 10 ? 'gale' : 'tide'; if (d < 13 && !(k === 'tide' && h.soak > 0) && G.spells.cd[k] <= 0) G.spells.cast(k); } log.push([h.phase, h.hp]);
    let stuck = 0, side = 1; const B = h.sky.bells; for (let n = 0, i = 0; n < 4200 && h.phase === 2; n++) { safe(); if (!P.chain.length) i = 0; const want = [5, 7][h.hits], b = i >= want ? h.sky.great : B[i]; T.face(b.pos.x, b.pos.z); __sim(1, { held: ['jump'] }); if (h.phase !== 2) break; if (n > 4000 && n % 40 === 0) log.push([i, h.hits, h.state, T.pos(), pl.grounded, P.aim ? P.aim.id ?? 'great' : null, P.chain.length, !!P.zip, !!G.spells.aim(11, false), +G.spells.cd.gale.toFixed(1), !!G.hang, !!G.ray?.riding]); if (P.chain.includes(b)) { i++; continue; } if (P.zip) continue; if (P.aim === b && G.spells.cd.gale <= 0) G.spells.cast('gale'); if (pl.grounded) { i = 0; if (Math.hypot(B[0].pos.x - pl.pos.x, B[0].pos.z - pl.pos.z) > (P.aim ? 9 : 2)) { const x = pl.pos.x, z = pl.pos.z; __sim(1, { axes: { moveY: -1 } }); if (Math.hypot(pl.pos.x - x, pl.pos.z - z) < 0.02 && ++stuck > 12) { stuck = 0; side = -side; for (let q = 0; q < 70; q++) { safe(); __sim(1, { axes: { moveX: side, moveY: q < 45 ? 0.6 : -0.3 } }); } } /* round a column, if it has run into one: back out, then past it on the other side than last time */ } } } log.push([h.phase, h.hp, h.night]);
    for (let i = 0; i < 700; i++) { safe(); __sim(1); } const W = h.last, came = W.all.filter((g) => g.st === 'wait' || g.st === 'with').length; for (const g of W.all) if (g.st === 'wait') g.st = 'with'; __sim(2); const n = W.n; for (let i = 0; i < 600 && !h.falling; i++) { safe(); T.face(h.pos.x, h.pos.z); __sim(1, { axes: { moveY: -1 } }); }
    { const D = h.dive; for (let i = 0; i < 60 * 45 && D?.on; i++) { const dx = D.fx - D.x, dz = D.fz - D.z, m = Math.max(1.5, Math.hypot(dx, dz)); __sim(2, { axes: { moveX: dx / m, moveY: dz / m }, held: ['jump'] }); } } /* and down out of the sky after it */ return { log, came, n, dead: h.dead, back: G.glim !== W };
  });
  check('over it, through its ice, up a tune of bells, and last the lights of every isle: the Hush is beaten', r.dead && r.back && r.came > 90 && JSON.stringify(r.log) === '[[1,6],[2,3],[3,1,true]]', JSON.stringify(r));
  r = await ev(() => { __sim(300); const mid = __G.cut ? __G.cut.isle : null; __sim(420); const open = __G.ui.dialogueActive(), title = document.getElementById('dlg-name').textContent; for (let i = 0; i < 30 && __G.ui.dialogueActive(); i++) { __sim(20); __sim(1, { press: ['confirm'] }); } __sim(30); return { mid, open, title, h3: __G.state.heart3, alive: __G.gloomlings.filter((g) => !g.dead && !g.chief && !['wick','cinder','cspout','craft','chollow','bloom','moon','dune','storm','prism','echo','cap','bub','tee','roll','ring','year','tind','weir','wool','trun','lode','slip','sway','span','mum','gliss'].includes(g.isle)).length, closed: !__G.ui.dialogueActive(), saved: JSON.parse(localStorage.getItem('wispwild-save-v1')).heart3 }; });
  check('dawn: every isle wakes and the Hush has its last word', r.mid === 'hush' && r.open && /Hush/.test(r.title) && r.h3 && r.alive === 0 && r.closed && r.saved, JSON.stringify(r));
  await ev(() => { __cam.yaw = 2.2; __cam.pitch = 0.18; __sim(120); }); await shot('h3-dawn');

  // pause menu
  r = await ev(() => { __sim(1, { press: ['pause'] }); const open = !document.getElementById('pause').classList.contains('hidden'); __sim(1, { press: ['pause'] }); return { open, closed: document.getElementById('pause').classList.contains('hidden') }; });
  check('pause opens and closes', r.open && r.closed, JSON.stringify(r));

  // heart blossom trials (after the ending, so all of them are open)
  r = await ev(() => { const G = __G, Q = G.quests, out = {}; G.peace = true; G.state.slot1 = 'ember'; G.state.slot2 = 'gale';
    const cast = (kind, t) => { T.face(t.x, t.z); G.spells.cd[kind] = 0; G.spells.cast(kind); __sim(50); };
    const tg = Q.groups.find((g) => g.id === 'main-torch'); for (const c of tg.charges) { T.tp(c.pos.x + 6, c.pos.y + 3, c.pos.z); cast('ember', c.top); }
    out.torches = tg.done; const c0 = Q.groups.find((g) => g.id === 'dusk-torch').charges[0]; T.tp(c0.pos.x + 6, c0.pos.y + 3, c0.pos.z); cast('ember', c0.top); const lit = c0.lit; cast('gale', c0.top); out.gustSnuffs = lit && !c0.lit;
    const ps = Q.plates[0], [a, b] = ps.plates; T.tp(a.pos.x, a.pos.y + 2, a.pos.z); __sim(20); G.spells.cd.terra = 0; G.spells.cast('terra'); __sim(40); T.runTo(b.pos.x, b.pos.z, 900); __sim(20); out.plates = ps.done;
    const n = Q.nests[0]; T.tp(n.pos.x + 8, n.pos.y + 2, n.pos.z); for (let k = 0; k < 20 && !n.dead; k++) cast('ember', n.top); out.nest = n.dead;
    const hp0 = G.player.maxHp; for (const id of ['main-torch', 'main-plates', 'mist-nest']) { const bl = Q.blossoms[id]; T.tp(bl.pos.x, bl.pos.y - 0.5, bl.pos.z); __sim(20); }
    const r0 = Q.runs[0]; T.tp(r0.start.x + 2, r0.start.y + 2, r0.start.z); __sim(10); const prompt = document.getElementById('prompt').textContent; r0.begin(G); for (const m of r0.rings) { T.tp(m.position.x, m.position.y - 0.9, m.position.z); __sim(2); } const bl = Q.blossoms[r0.id]; T.tp(bl.pos.x, bl.pos.y - 0.5, bl.pos.z); __sim(20);
    return { ...out, prompt, run: !!G.state.solved[r0.id] && G.state.runBest[r0.id] > 0, count: Q.count(), heart: G.player.maxHp === hp0 + 1 }; });
  check('blossom trials: torches, wind snuffs fire, plates with a pillar, a nest, a ring run; four blossoms give a heart', r.torches && r.gustSnuffs && r.plates && r.nest && r.run && /ring run/.test(r.prompt) && r.count === 4 && r.heart, JSON.stringify(r));

  // villagers, critters and the garden
  r = await ev(() => { const G = __G, H = G.home, out = {}; G.peace = true;
    const cast = (kind, t) => { T.face(t.x, t.z); G.spells.cd[kind] = 0; G.spells.cast(kind); __sim(50); };
    const talk = () => { __sim(1, { press: ['interact'] }); for (let i = 0; i < 40 && G.ui.dialogueActive(); i++) { __sim(1, { press: ['confirm'] }); __sim(8); } };
    for (const lv of ['main', 'mist', 'gale', 'dusk']) { const a = G.kin.a[lv]; if (!a) { out[lv] = 'nobody there'; continue; } T.tp(a.pos.x + 1.8, a.pos.y + 1, a.pos.z + 1); __sim(12); out.free = (out.free ?? true) && a.free; talk(); __sim(4); out[a.id] = !!G.state.villagers[a.id] && H.v[a.id].atHome && !G.kin.a[lv]; }
    const c = H.critters.puff; T.tp(c.pos.x - 5, c.pos.y + 2, c.pos.z); cast('tide', c.pos); T.runTo(c.pos.x + 1.2, c.pos.z, 300); __sim(5); talk(); out.puff = !!G.state.critters.puff && c.state === 'home';
    const p = H.plots[0]; T.tp(p.pos.x + 1.5, p.pos.y + 1, p.pos.z); __sim(10); talk(); out.planted = p.g === 0; T.tp(p.pos.x + 7, p.pos.y + 1, p.pos.z); cast('tide', p.pos); out.wet = p.wet > 60; __sim(60 * 46); T.tp(p.pos.x + 1.5, p.pos.y + 1, p.pos.z); __sim(10); const m0 = G.state.motes; talk(); out.harvest = G.state.motes - m0;
    G.state.motes += 40; const ws = H.v.wren.home; T.tp(ws.pos.x + 1.8, ws.pos.y + 1, ws.pos.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(2); __sim(1, { press: ['confirm'] }); __sim(2); G.ui.closePause(); out.compass = !!G.state.up.compass && H.trialBeams.length === G.quests.all.length;
    return out; });
  check('Bram, Wren, Nell and Moss wait by their heartstones and move home; befriend a critter, grow and harvest, buy from Wren', r.free && r.wren && r.bram && r.nell && r.moss && r.puff && r.planted && r.wet && r.harvest === 8 && r.compass, JSON.stringify(r));
  // the four trials in the wider islands
  r = await ev(() => { const G = __G, Q = G.quests, out = {}, pl = G.player, V = pl.pos.constructor; G.peace = true;
  const castAt = (kind, t) => { t = t.top || t; T.face(t.x, t.z); G.spells.cd[kind] = 0; G.spells.cast(kind); __sim(50); };
  const jumpTo = (t, top) => { T.face(t.x, t.z); __sim(1, { press: ['jump'], held: ['jump'] }); for (let i = 0; i < 55; i++) { const q = pl.pos, dd = Math.hypot(q.x - t.x, q.z - t.z); T.face(t.x, t.z); __sim(1, { axes: { moveY: dd < 0.25 ? 0 : -Math.min(1, dd / 1.5) }, held: i < 18 ? ['jump'] : [] }); } __sim(15); return +(pl.pos.y - top).toFixed(2); };
  // --- tower ---
  const k = Q.kindling[0], tw = G.platforms.find((p) => p.r === 2.7), ledges = G.platforms.filter((p) => p.r === 1.4 && Math.hypot(p.x - tw.x, p.z - tw.z) < 5).sort((a, b) => a.top - b.top);
  T.tp(k.pos.x + (k.pos.x - tw.x) * 0.6, k.pos.y + 2, k.pos.z + (k.pos.z - tw.z) * 0.6); castAt('ember', k); out.kLit = k.lit;
  T.tp(k.pos.x, k.pos.y + 1, k.pos.z); __sim(1, { press: ['jump'], held: ['jump'] }); let maxY = 0; for (let i = 0; i < 90; i++) { __sim(1, { held: ['jump'] }); maxY = Math.max(maxY, pl.pos.y); }
  out.rise = +(maxY - ledges[0].top).toFixed(2);
  // steer onto ledge 0 while still in the air column
  { const L = ledges[0]; for (let i = 0; i < 60; i++) { const dd = Math.hypot(pl.pos.x - L.x, pl.pos.z - L.z); T.face(L.x, L.z); __sim(1, { axes: { moveY: dd < 0.25 ? 0 : -Math.min(1, dd / 1.5) } }); } __sim(20); out.onL0 = +(pl.pos.y - L.top).toFixed(2); }
  out.climb = ledges.slice(1).map((L) => jumpTo(L, L.top)); out.top = jumpTo(tw, tw.top); __sim(10); out.towerSolved = !!G.state.solved['main-tower'];
  // --- grove ---
  const sp = Q.saplings, tree = Q.summits.find((m) => m.id === 'mist-grove');
  for (const p of sp) { T.tp(p.pos.x + 5, p.pos.y + 2, p.pos.z); castAt('tide', p); __sim(30); } out.grown = sp.map((p) => [p.grown, +(p.plat.top - p.pos.y).toFixed(1)]);
  const s3 = sp[2]; T.tp(s3.pos.x + (s3.pos.x - tree.pos.x) * 0.3, s3.pos.y + 1, s3.pos.z + (s3.pos.z - tree.pos.z) * 0.3);
  out.grove = [jumpTo(sp[2].plat, sp[2].plat.top), jumpTo(sp[1].plat, sp[1].plat.top), jumpTo(sp[0].plat, sp[0].plat.top), jumpTo(tree.pos, tree.pos.y)]; __sim(10); out.groveSolved = !!G.state.solved['mist-grove'];
  // --- boulders ---
  const ps = Q.plates.find((p) => p.id === 'gale-boulders'); out.boul = [];
  Q.boulders.slice(-2).forEach((b, i) => { const pt = ps.plates[i].pos; let n = 0; for (; n < 10; n++) { const dx = pt.x - b.pos.x, dz = pt.z - b.pos.z, d = Math.hypot(dx, dz); if (d < 1.3) break; T.tp(b.pos.x - dx / d * 3.5, b.pos.y + 2, b.pos.z - dz / d * 3.5); T.face(b.pos.x, b.pos.z); G.spells.cd.gale = 0; G.spells.cast('gale'); __sim(120); } out.boul.push([n, +Math.hypot(pt.x - b.pos.x, pt.z - b.pos.z).toFixed(2), ps.plates[i].down]); });
  __sim(10); out.boulSolved = !!G.state.solved['gale-boulders'];
  // --- bowls ---
  const bg = Q.groups.find((g) => g.id === 'dusk-bowls'), c = bg.charges;
  T.tp(c[0].pos.x - 5, c[0].pos.y + 2, c[0].pos.z); castAt('ember', c[0]); T.tp(c[0].pos.x - 3, c[0].pos.y + 1, c[0].pos.z); T.face(c[1].pos.x, c[1].pos.z); G.spells.cd.gale = 0; G.spells.cast('gale'); __sim(20);
  out.bowl1 = c.map((x) => x.lit);
  T.tp(c[2].pos.x, c[2].pos.y + 1, c[2].pos.z - 2.5); T.face(c[3].pos.x, c[3].pos.z); G.spells.cd.gale = 0; G.spells.cast('gale'); __sim(20);
  out.bowl2 = c.map((x) => x.lit); out.bowlSolved = bg.done;
  out.count = Q.all.filter((b) => b.shown).length;
  return out; });
  check('wide-isle trials: kindling lifts to the watchtower, watered saplings climb the grove, wind pushes boulders onto plates, wind carries fire along the bowls', r.towerSolved && r.groveSolved && r.boulSolved && r.bowlSolved && r.bowl1[2] && !r.bowl1[3], JSON.stringify(r));
  // a wind road: off Emberfall's edge, up every vent, glide to Mistmere; the cache; roads sleep until both isles are open
  r = await ev(() => { const G = __G, pl = G.player, out = {}; G.peace = true;
    const glideTo = (tx, tz, max = 900) => { for (let i = 0; i < max; i++) { T.face(tx, tz); const d = Math.hypot(pl.pos.x - tx, pl.pos.z - tz); __sim(1, { axes: { moveY: d < 1 ? 0 : -1 }, held: ['jump'], press: i === 0 ? ['jump'] : [] }); if (i > 20 && pl.grounded) break; } };
    const r = G.roadVents[0].road, vs = G.roadVents.filter((v) => v.road === r), i0 = r.islets[0], A = G.P(r.from, 0, 0), dx = i0.cx - A.x, dz = i0.cz - A.z, l = Math.hypot(dx, dz); let x = A.x, z = A.z;
    for (let t = 0; t < l; t += 0.5) { const gx = A.x + dx / l * t, gz = A.z + dz / l * t; if (!G.regionAt(gx, gz)) break; x = gx; z = gz; }
    T.tp(x - dx / l * 3, A.y + 6, z - dz / l * 3); __sim(30); glideTo(vs[0].pos.x, vs[0].pos.z); out.reached0 = Math.hypot(pl.pos.x - vs[0].pos.x, pl.pos.z - vs[0].pos.z) < 3;
    for (let k = 0; k < vs.length; k++) { const v = vs[k]; if (k) T.tp(v.pos.x, v.pos.y + 0.5, v.pos.z); for (let i = 0; i < 150; i++) { __sim(1, { held: ['jump'] }); if (pl.pos.y > v.pos.y + 15) break; } const nx = vs[k + 1] ? vs[k + 1].pos : G.P(r.to, 0, 0); glideTo(nx.x, nx.z); }
    out.arrived = G.regionAt(pl.pos.x, pl.pos.z, pl.pos.y) === r.to;
    const c = G.caches[0], m0 = G.state.motes; T.tp(c.pos.x + 1.6, c.pos.y + 1, c.pos.z); __sim(10); out.prompt = document.getElementById('prompt').textContent; __sim(1, { press: ['interact'] }); for (let i = 0; i < 40 && G.ui.dialogueActive(); i++) { __sim(1, { press: ['confirm'] }); __sim(8); } out.cache = G.state.motes - m0;
    const s = G.state, h2 = s.heart2; s.heart2 = false; const gv = G.roadVents.find((v) => v.road.to === 'gale'); __sim(80); out.sleeps = !gv.on; s.heart2 = h2; __sim(5); out.wakes = gv.on;
    return out; });
  check('wind road crosses to Mistmere, cache gives 15 motes, roads sleep until open', r.reached0 && r.arrived && r.cache === 15 && /wayfarer/.test(r.prompt) && r.sleeps && r.wakes, JSON.stringify(r));
  // the four wonders: ride a sky lantern to the Ember Tree, fish every kind, play the wind harp, light the stars and look through the telescope
  r = await ev(() => { const G = __G, W = G.wonders, pl = G.player, out = {}; G.peace = true;
    const L = W.lanterns[1], Tr = W.tree; L.ignite(G); T.tp(L.pos.x, L.pos.y + 2, L.pos.z); __sim(60 * 9); out.rode = +(pl.pos.y - L.home.y).toFixed(1);
    T.face(Tr.x, Tr.z); __sim(12, { axes: { moveY: -1 }, press: ['jump'], held: ['jump'] }); for (let i = 0; i < 60 && !pl.grounded; i++) { T.face(Tr.x, Tr.z); __sim(5, { axes: { moveY: Math.hypot(pl.pos.x - Tr.x, pl.pos.z - Tr.z) > 1.5 ? -1 : 0 }, held: ['jump'] }); }
    __sim(20); out.tree = !!G.state.solved['main-lantern'];
    for (let i = 0; i < 900 && !W.lakeFull(); i++) __sim(1); const tp = W.tip; T.tp(tp.x, tp.y + 1, tp.z); __sim(20); let n = 0;
    const lc = W.lakeC(); while (Object.keys(G.state.wonders.fish).length < 6 && n++ < 150) { if (n % 3 === 0) G.spells.waterAt(lc.clone().set(lc.x + (W.tip.x - lc.x) * 0.5, W.lakeY(), lc.z + (W.tip.z - lc.z) * 0.5), 3); for (let k = 0; k < 400 && !W.leaps.some((l) => l.t > 0.4 && !l.caught); k++) __sim(1); for (const l of W.leaps) if (l.t > 0.3 && !l.caught) W.catchLeap(l); __sim(50); }
    out.fish = Object.keys(G.state.wonders.fish).length; out.casts = n; out.fished = !!G.state.solved['mist-fish'];
    const h = W.harp; T.tp(h.pos.x, h.pos.y + 1, h.pos.z); __sim(20); __sim(2, { press: ['interact'] });
    for (let r = 0; r < 3; r++) { for (let k = 0; k < 600 && h.state !== 'listen'; k++) __sim(1); for (const i of h.song) { const c = W.chimes[i]; T.face(c.pos.x, c.pos.z); __sim(2); G.spells.cd.gale = 0; G.spells.cast('gale'); __sim(30); } }
    out.harp = !!G.state.solved['gale-harp'];
    for (const t of W.stones) { T.tp(t.pos.x + 5, t.pos.y + 1, t.pos.z); T.face(t.pos.x, t.pos.z); __sim(10); G.spells.cd.ember = 0; G.spells.cast('ember'); __sim(50); }
    out.stars = W.stones.filter((t) => t.lit).length; T.tp(W.door.x, W.door.y + 1, W.door.z); __sim(20); __sim(2, { press: ['interact'] }); __sim(60); out.view = !!G.camView; __sim(400); out.back = !G.camView && !pl.frozen;
    out.scope = !!G.state.solved['dusk-stars'] && W.planet.visible; out.blossoms = G.quests.all.length; return out; });
  check('wonders: lantern ride to the Ember Tree, six fish, the wind harp, five star stones and the telescope', r.tree && r.fish === 6 && r.fished && r.harp && r.stars === 5 && r.view && r.back && r.scope && r.blossoms === 49, JSON.stringify(r)); // 27, plus one on each of Bloomreach, Hollowmoon, Dunereach, Stormcrest, Prismhold, Echovale, Capwood, Bubblemere, Teeterfall, Tumbledown, Ringwold, Yearwood, Tinderfell, Weirholm, Woolbright, Trundlewick, Lodemoor, Slipdale, Swaybough, Spanfell and Mummerfold
  // the sky-ship: Sable points to it once the telescope has found Cinderglass; sail there, cross the lava, seal three vents, wake the Glass Heart, sail home
  r = await ev(() => { const G = __G, V = G.voyage, C = G.cinder, pl = G.player, s = G.state, out = {}; G.peace = false;
    { const L = G.loss, W = s; W.wick.gift = 1; W.reed.eel = W.down.mole = W.holl.land = 1; for (const k of ['wick', 'reed', 'down', 'holl', 'hush']) s.road.got[k] = 1; s.road.placed = Object.keys(s.road.got).length; L.S.supper = L.S.party = 1; s.fair.big = 1; s.road.got.fair = 1; // the night she came (losstest.js plays it properly)
      for (let i = 0; i < 60 * 200 && !s.ship; i += 4) __sim(4, { press: G.ui.dialogueActive() && i % 24 === 0 ? ['confirm'] : [] }); for (let i = 0; i < 40 && !L.S.done; i++) { __sim(30); __sim(1, { press: ['confirm'] }); } out.night = L.S.done && s.wisps.join(); for (const w of ['tide', 'terra', 'gale']) L.back(w); /* what happens in the four worlds she hasn't reached yet has coldtest.js; here it is their puzzles */ Object.assign(s.street, { done: 1, tide: 1, nan: 1 }); Object.assign(s.flame, { terra: 1, done: 1 }); Object.assign(s.toll, { gale: 1, done: 1 }); Object.assign(s.deep, { bow: 1, out: 1, open: 1, done: 1, wheel: 1 }); s.cold.isa = 1; G.ui.objective('', 0.1); __sim(30); }
    out.pieces = [G.road.got(), s.road.placed]; for (let i = 0; i < 600 && (G.road.placing || G.celeb); i++) __sim(1);
    out.ship = V.ship.visible;
    const sail = (id) => { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30 && ['clock', 'wisp', 'cinder', 'tide', 'rime'][V.map.sel] !== id; i++) { __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); };
    sail('cinder'); out.there = G.level === 'cinder' && G.region === 'cinder';
    const sl = [s.slot1, s.slot2]; s.slot1 = 'tide'; s.slot2 = 'terra'; pl.hp = pl.maxHp;
    const a = G.P('cinder', 0, 27); T.tp(a.x, a.y + 0.5, a.z); __sim(10); T.face(a.x, a.z - 10); G.spells.cd.tide = 0; __sim(1, { press: ['spell1'] }); __sim(90); const hp = pl.hp; T.runTo(a.x, G.P('cinder', 0, 15).z, 200); out.crossed = pl.hp === hp && pl.pos.z < a.z - 15;
    for (const v of C.vents) { pl.hp = pl.maxHp; const d = Math.hypot(C.heart.pos.x - v.pos.x, C.heart.pos.z - v.pos.z), st = v.pos.clone(); st.x += (C.heart.pos.x - v.pos.x) / d * 9; st.z += (C.heart.pos.z - v.pos.z) / d * 9; T.tp(st.x, st.y + 1, st.z); __sim(10);
      T.face(v.pos.x, v.pos.z); G.spells.cd.tide = 0; __sim(1, { press: ['spell1'] }); __sim(100); G.spells.cd.terra = 0; T.face(v.pos.x, v.pos.z); __sim(1, { press: ['spell2'] }); __sim(90); }
    out.vents = s.cinder.vents.join(''); const h = C.heart.pos, m0 = s.motes; T.tp(h.x + 4, h.y + 0.5, h.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(600); out.heart = !!s.heart6; out.motes = s.motes - m0;
    s.slot1 = sl[0]; s.slot2 = sl[1]; sail('wisp'); out.home = G.level === 'home' && s.checkpoint === 'home'; G.peace = true; return out; });
  check('sky-ship: Sable reveals it, sail to Cinderglass, cool the lava, seal three vents, wake the Glass Heart, sail home', r.ship && r.there && r.crossed && r.vents === '111' && r.heart && r.motes >= 40 && r.home, JSON.stringify(r));
  // Cinderglass's other isles: freeze three fountain runs and stoke the forges, sail a raft to each glass bell, douse the ember nests; wake all three hearts
  r = await ev(() => { const G = __G, V = G.voyage, CI = G.cisles, pl = G.player, s = G.state, out = {}; G.peace = true; const sl = [s.slot1, s.slot2];
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30 && V.map.sel !== 2; i++) { __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200);
    const hop = (x, z) => { for (let i = 0; i < 90; i++) { T.face(x, z); const d = Math.hypot(pl.pos.x - x, pl.pos.z - z); __sim(1, { axes: { moveY: d > 0.5 ? -1 : 0 }, held: ['jump'], press: i === 0 ? ['jump'] : [] }); if (i > 10 && pl.grounded) break; } __sim(5); };
    const wake = (id) => { const hp = CI.hearts[id].pos; T.tp(hp.x + 4, hp.y + 0.5, hp.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(600); };
    s.slot1 = 'tide'; s.slot2 = 'gale';
    for (let run = 0, tries = 0; run < 3; s.cisles.forge[run] || ++tries > 2 ? (run++, tries = 0) : 0) { /* a slip off a fountain is not a failure: up to three goes, as a player would */ const sp = CI.spouts.filter((q) => q.run === run), d0 = sp[0].pos, dx = (sp[1].pos.x - d0.x) / 3.6, dz = (sp[1].pos.z - d0.z) / 3.6; T.tp(d0.x - dx * 5.2, d0.y + 1, d0.z - dz * 5.2); __sim(20);
      for (let n = 0; n < 2000 && sp.some((q) => !q.frozen); n++) { const q = sp.find((q) => !q.frozen && CI.leap(q, G.time) > 0.6); if (!q) { __sim(1); continue; } T.face(q.pos.x, q.pos.z); G.spells.cd.tide = 0; __sim(1, { press: ['spell1'] }); __sim(45); }
      for (const q of sp) hop(q.pos.x, q.pos.z); const f = CI.forges[run]; hop(f.pos.x, f.pos.z); __sim(5); __sim(1, { press: ['interact'] }); __sim(10); }
    out.forges = s.cisles.forge.join(''); wake('cspout');
    for (const b of CI.bells) { const bx = b.pos.x, bz = b.pos.z, raft = CI.rafts.slice().sort((a, c) => Math.hypot(a.p.x - bx, a.p.z - bz) - Math.hypot(c.p.x - bx, c.p.z - bz))[0]; T.tp(raft.p.x, raft.p.top + 1, raft.p.z); __sim(20);
      for (let n = 0; n < 25 && !b.rung; n++) { T.face(bx, bz); G.spells.cd.gale = 0; __sim(1, { press: ['spell2'] }); __sim(40); } }
    out.bells = s.cisles.bells.join(''); wake('craft');
    for (const n of CI.nests) { T.tp(n.pos.x + 7, n.pos.y + 1, n.pos.z + 3); __sim(10); for (let k = 0; k < 8 && !n.out; k++) { T.face(n.pos.x, n.pos.z); G.spells.cd.tide = 0; __sim(1, { press: ['spell1'] }); __sim(45); } }
    out.nests = s.cisles.nests.join(''); const hp0 = s.maxHp; wake('chollow');
    out.hearts = [s.heart6, s.heart7, s.heart8, s.heart9].map(Boolean).join(); out.moreHp = s.maxHp - hp0; s.slot1 = sl[0]; s.slot2 = sl[1]; return out; });
  check('Cinderglass isles: three fountain runs climbed to the forges, a raft sailed to every bell, the ember nests doused; the whole world wakes', r.forges === '111' && r.bells === '111' && r.nests === '111' && r.hearts === 'true,true,true,true' && r.moreHp === 1, JSON.stringify(r));
  // Rimehollow: Cinderglass's waking puts it on the star map; sail there, feel the cold, cross the blizzard by fire and shelter,
  // freeze floes across the lake, build ice ledges up the mesa and the spire, light three watchfires, wake the Rime Heart, sail home
  r = await ev(() => { const G = __G, V = G.voyage, R = G.rime, pl = G.player, s = G.state, out = {}; G.peace = true; const sl = [s.slot1, s.slot2];
    out.found = !!s.wonders.rime;
    const sail = (sel) => { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); if (!V.map) throw Error('no star map at ' + V.at + ': ' + JSON.stringify([sel, __G.level, T.prompt?.(), !!V.travel, !!__G.cut, !!__G.celeb, __G.ui.dialogueActive(), T.pos?.(), document.querySelector('#dialogue')?.textContent.slice(0, 80), __G.mode, __G.ui.pause.open])); for (let i = 0; i < 30 && V.map.sel !== sel; i++) { __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); };
    sail(4); out.there = G.level === 'rime' && s.checkpoint === 'rime';
    // the cold: stand in the open long enough and it drives you back
    { const p = G.P('rime', -30, 18); T.tp(p.x, p.y + 0.5, p.z); __sim(10); const hp = pl.hp; let n = 0; while (n++ < 60 * 27 && pl.hp === hp) __sim(1); out.chilledAt = Math.round(n / 60); /* 20 seconds, less in a gust, more if something held the game still first */ out.chilled = pl.hp === hp - 1 && R.warmth > 0.5; out.cold = [hp, pl.hp, +R.warmth.toFixed(2), !!G.celeb, G.ui.dialogueActive()].join(); pl.hp = pl.maxHp; }
    const go = (x, z, max = 900) => { for (let i = 0; i < max; i++) { const q = pl.pos; if (Math.hypot(x - q.x, z - q.z) < 0.8) return true; __cam.yaw = Math.atan2(x - q.x, z - q.z) - Math.PI; __sim(1, { axes: { moveY: -1 } }); } return false; };
    const hop = (x, z) => { const p = pl.pos; __cam.yaw = Math.atan2(x - p.x, z - p.z) - Math.PI; __sim(1, { press: ['jump'], axes: { moveY: -1 } }); for (let i = 0; i < 70; i++) { const q = pl.pos, d = Math.hypot(x - q.x, z - q.z); __cam.yaw = Math.atan2(x - q.x, z - q.z) - Math.PI; __sim(1, { held: ['jump'], axes: { moveY: d > 0.35 ? -Math.min(1, d) : 0 } }); if (pl.grounded && i > 8) break; } __sim(10); };
    const kindle = () => { const it = R.interact(pl.pos); if (it) it.act(); __sim(10); };
    // north: light each bowl, wait out the gust in the stone's lee, go on
    s.slot1 = 'ember'; s.slot2 = 'tide'; { const sp = R.spring; T.tp(sp.x, sp.y + 1, sp.z); __sim(30); } let hp = pl.hp;
    for (const b of R.bowls.slice(0, 5)) { const st = R.stones.find((q) => Math.hypot(q.x - b.pos.x, q.z - (b.pos.z - 4.8)) < 1);
      go(b.pos.x + (st ? 0 : -3), b.pos.z + 7); T.face(b.pos.x, b.pos.z); __sim(2); G.spells.cd.ember = 0; __sim(1, { press: ['spell1'] }); __sim(30);
      go(st ? st.x + (b.pos.x > st.x ? -1.6 : 1.6) : b.pos.x - 2, st ? st.z + 2.6 : b.pos.z); for (let w = 0; w < 600 && (R.warmth < 0.97 || R.gusting); w++) __sim(1); }
    { const F = R.fires[0]; go(F.pos.x, F.pos.z + 2.5); kindle(); } out.north = pl.hp === hp && !!s.rime.fires[0];
    // the lake: freeze floes ahead and step across to the islet
    s.slot1 = 'tide'; s.slot2 = 'ember'; { const L = R.lake; T.tp(L.x - L.r - 1.2, G.groundAt(L.x - L.r - 1.2, L.z, 30) + 0.5, L.z); __sim(20); hp = pl.hp;
      for (let k = 0; k < 12; k++) { T.face(L.x, L.z); __sim(2); G.spells.cd.tide = 0; __sim(1, { press: ['spell1'] }); __sim(50); const p = pl.pos, d = Math.hypot(p.x - L.x, p.z - L.z); if (d < L.isle - 0.5) break; T.runTo(p.x + (L.x - p.x) / d * 3.4, p.z + (L.z - p.z) / d * 3.4, 40); __sim(10); }
      kindle(); out.lake = pl.hp === hp && !!s.rime.fires[2]; }
    // the walls: water a ledge a little above, jump onto it, again, until the top
    const climb = (W) => { const sx = W.x + W.r + 2.2; T.tp(sx, G.groundAt(sx, W.z, 40) + 0.5, W.z); __sim(20);
      for (let k = 0; k < 12; k++) { T.face(W.x, W.z); __sim(2); const n0 = R.made || 0; G.spells.cd.tide = 0; __sim(1, { press: ['spell1'] }); __sim(50); const L = R.ice[R.ice.length - 1];
        if ((R.made || 0) === n0 || pl.pos.y > W.top - 1) { const dx = W.x - pl.pos.x, dz = W.z - pl.pos.z, d = Math.hypot(dx, dz); hop(pl.pos.x + dx / d * Math.min(3, d), pl.pos.z + dz / d * Math.min(3, d)); break; }
        hop(L.x, L.z); }
      return pl.pos.y > W.top - 0.2; };
    out.mesa = climb(R.walls[0]); { const F = R.fires[1]; go(F.pos.x + 2.5, F.pos.z, 200); kindle(); } out.mesaFire = !!s.rime.fires[1];
    out.spire = climb(R.walls[1]) && !!s.solved['rime-spire'];
    const h = R.heart.pos, m0 = s.motes; T.tp(h.x + 4, h.y + 0.5, h.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(600); out.heart = !!s.heart10; out.motes = s.motes - m0;
    { const p = G.P('rime', -30, 18); T.tp(p.x, p.y + 0.5, p.z); hp = pl.hp; __sim(60 * 25); out.warmNow = pl.hp === hp && R.warmth === 1; }
    s.slot1 = sl[0]; s.slot2 = sl[1]; sail(1); out.home = G.level === 'home'; return out; });
  check('Rimehollow: found by waking Cinderglass; the cold bites; fire and shelter through the blizzard, floes across the lake, ice ledges up the mesa and spire, three watchfires, the Rime Heart', r.found && r.there && r.chilled && r.north && r.lake && r.mesa && r.mesaFire && r.spire && r.heart && r.motes >= 50 && r.warmNow && r.home, JSON.stringify(r));
  // Clockroot: waking Rimehollow puts it on the map; wind turns gears, gears drive a lift, cog stairs and a swing arm; wind three clocks, wake the Root Heart
  r = await ev(() => { const G = __G, V = G.voyage, C = G.clock, pl = G.player, s = G.state, out = {}; G.peace = true; const sl = [s.slot1, s.slot2];
    out.found = !!s.wonders.clock;
    const sail = (sel) => { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); if (!V.map) throw Error('no star map at ' + V.at + ': ' + JSON.stringify([sel, __G.level, T.prompt?.(), !!V.travel, !!__G.cut, !!__G.celeb, __G.ui.dialogueActive(), T.pos?.(), document.querySelector('#dialogue')?.textContent.slice(0, 80), __G.mode, __G.ui.pause.open])); for (let i = 0; i < 30 && V.map.sel !== sel; i++) { __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); };
    sail(0); out.there = G.level === 'clock' && s.checkpoint === 'clock';
    const go = (x, z, max = 600) => { for (let i = 0; i < max; i++) { const q = pl.pos; if (Math.hypot(x - q.x, z - q.z) < 0.6) return true; __cam.yaw = Math.atan2(x - q.x, z - q.z) - Math.PI; __sim(1, { axes: { moveY: -1 } }); } return false; };
    const hop = (x, z) => { const p = pl.pos; __cam.yaw = Math.atan2(x - p.x, z - p.z) - Math.PI; __sim(1, { press: ['jump'], axes: { moveY: -1 } }); for (let i = 0; i < 80; i++) { const q = pl.pos, d = Math.hypot(x - q.x, z - q.z); __cam.yaw = Math.atan2(x - q.x, z - q.z) - Math.PI; __sim(1, { held: ['jump'], axes: { moveY: d > 0.35 ? -Math.min(1, d) : 0 } }); if (pl.grounded && i > 8) break; } __sim(5); };
    const gust = (g) => { T.face(g.pos.x, g.pos.z); __sim(2); G.spells.cd.gale = 0; __sim(1, { press: ['spell1'] }); };
    const wind = () => { const it = C.interact(pl.pos); if (it) it.act(); __sim(10); };
    s.slot1 = 'gale'; s.slot2 = 'ember';
    // the lift: gust the gear beside it, step on before it engages
    { const g0 = C.gears[0], L = C.lift.p, mx = (g0.pos.x + L.x) / 2, mz = (g0.pos.z + L.z) / 2; T.tp(mx, G.groundAt(mx, mz, 30) + 0.5, mz); __sim(10); gust(g0); __sim(5); go(L.x, L.z); __sim(60 * 6); out.lift = pl.pos.y - C.lift.low > 10;
      const c0 = C.clocks[0]; go(c0.pos.x, c0.pos.z + 0.01, 200); hop(c0.pos.x + (L.x - c0.pos.x) * 0.15, c0.pos.z + (L.z - c0.pos.z) * 0.15); wind(); out.clock0 = !!s.clock.clocks[0];
      const t0 = C.towers[0]; go(t0.x + 2.2, t0.z, 100); __cam.yaw = Math.atan2(t0.x - pl.pos.x, t0.z - pl.pos.z) - Math.PI; __sim(1, { press: ['jump'], axes: { moveY: -1 } }); __sim(16, { held: ['jump'], axes: { moveY: -1 } }); G.spells.cd.gale = 0; __sim(1, { press: ['spell1'], held: ['jump'], axes: { moveY: -1 } });
      for (let i = 0; i < 60 && !pl.grounded; i++) { const q = pl.pos; __cam.yaw = Math.atan2(t0.x - q.x, t0.z - q.z) - Math.PI; __sim(1, { held: ['jump'], axes: { moveY: Math.hypot(t0.x - q.x, t0.z - q.z) > 0.3 ? -1 : 0 } }); } __sim(20); out.bell = !!s.solved['clock-bell']; }
    // the cog stairs: gust the gear, climb before they sink
    { const g1 = C.gears[1], c0 = C.cogs[0].p, x = c0.x + (g1.pos.x - c0.x) * 0.3, z = c0.z + (g1.pos.z - c0.z) * 0.3; T.tp(x, G.groundAt(x, z, 30) + 0.5, z); __sim(10); gust(g1); __sim(40);
      for (const c of C.cogs) hop(c.p.x, c.p.z); const t1 = C.towers[1]; hop(t1.x + (pl.pos.x - t1.x) * 0.4, t1.z + (pl.pos.z - t1.z) * 0.4); out.cogs = pl.pos.y > t1.top - 0.3;
      const cl = C.clocks[1]; go(cl.pos.x, cl.pos.z + 0.01, 200); wind(); out.clock1 = !!s.clock.clocks[1]; }
    // the swing arm: board it, gust the flat gear, ride out to the islet
    { const A = C.arm; T.tp(A.p.x, G.groundAt(A.p.x, A.p.z + 3, 30) + 0.5, A.p.z + 3); __sim(10); hop(A.p.x, A.p.z); gust(C.gears[2]);
      for (let i = 0; i < 900 && Math.cos(A.rot.rotation.y) > -0.98; i++) __sim(1); out.arm = pl.standingOn === A.p;
      const cl = C.clocks[2]; hop(cl.pos.x + (A.p.x - cl.pos.x) * 0.5, cl.pos.z + (A.p.z - cl.pos.z) * 0.5); go(cl.pos.x, cl.pos.z + 1.5, 200); wind(); out.clock2 = !!s.clock.clocks[2]; }
    const h = C.heart.pos, m0 = s.motes; T.tp(h.x + 4, h.y + 0.5, h.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(600); out.heart = !!s.heart11; out.motes = s.motes - m0; out.tide = !!s.wonders.tide;
    s.slot1 = sl[0]; s.slot2 = sl[1]; sail(1); out.home = G.level === 'home'; return out; });
  check('Clockroot: found by waking Rimehollow; wind turns gears: the lift, the cog stairs, the swing arm; three clocks, the bell, the Root Heart', r.found && r.there && r.lift && r.clock0 && r.bell && r.cogs && r.clock1 && r.arm && r.clock2 && r.heart && r.motes >= 50 && r.tide && r.home, JSON.stringify(r));
  // Tidewell: waking Clockroot puts it on the map. The sea breathes: the sandbar at low tide, Terra pillars over the deep, the rafts at high tide;
  // three conch shrines, the sea stack, the Tide Heart, and with every world awake, the last ending
  r = await ev(() => { const G = __G, V = G.voyage, D = G.tide, pl = G.player, s = G.state, out = {}; G.peace = true; const sl = [s.slot1, s.slot2];
    out.found = !!s.wonders.tide;
    const sail = (sel) => { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); if (!V.map) throw Error('no star map at ' + V.at + ': ' + JSON.stringify([sel, __G.level, T.prompt?.(), !!V.travel, !!__G.cut, !!__G.celeb, __G.ui.dialogueActive(), T.pos?.(), document.querySelector('#dialogue')?.textContent.slice(0, 80), __G.mode, __G.ui.pause.open])); for (let i = 0; i < 30 && V.map.sel !== sel; i++) { __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); };
    sail(3); out.there = G.level === 'tide' && s.checkpoint === 'tide';
    const go = (x, z, max = 900) => { for (let i = 0; i < max; i++) { const q = pl.pos; if (Math.hypot(x - q.x, z - q.z) < 0.7) return true; __cam.yaw = Math.atan2(x - q.x, z - q.z) - Math.PI; __sim(1, { axes: { moveY: -1 } }); } return false; };
    const hop = (x, z) => { const p = pl.pos; __cam.yaw = Math.atan2(x - p.x, z - p.z) - Math.PI; __sim(1, { press: ['jump'], axes: { moveY: -1 } }); for (let i = 0; i < 80; i++) { const q = pl.pos, d = Math.hypot(x - q.x, z - q.z); __cam.yaw = Math.atan2(x - q.x, z - q.z) - Math.PI; __sim(1, { held: ['jump'], axes: { moveY: d > 0.35 ? -Math.min(1, d) : 0 } }); if (pl.grounded && i > 8) break; } __sim(5); };
    const waitPhase = (ph) => { for (let i = 0; i < 60 * 60 && D.phase !== ph; i++) __sim(1); };
    const sound = () => { const it = D.interact(pl.pos); if (it) it.act(); __sim(10); };
    const L = (lx, lz) => G.P('tide', lx, lz), at = (lx, lz) => { const a = L(lx, lz); T.tp(a.x, a.y + 0.5, a.z); __sim(10); };
    s.slot1 = 'terra'; s.slot2 = 'gale';
    // east: walk the sandbar at low tide
    waitPhase('falling'); waitPhase('low'); at(7, 2); for (const [x, z] of [[9, 4], [15, 10], [22, 8], [27, 1], [27, -1.5]]) { const p = L(x, z); go(p.x, p.z); } sound(); out.east = !!s.tide.shrines[0];
    // stay on the bar as the tide comes in: swept back to dry ground
    { const p = L(15, 10); go(p.x, p.z); } waitPhase('high'); __sim(30); out.swept = Math.hypot(pl.pos.x - L(15, 10).x, pl.pos.z - L(15, 10).z) > 5 && pl.pos.y > D.seaY;
    // north: the rafts float up at high tide
    at(0, -7); for (const r of D.rafts) hop(r.p.x, r.p.z); { const c = D.shrines[2].pos; hop(pl.pos.x + (c.x - pl.pos.x) * 0.45, pl.pos.z + (c.z - pl.pos.z) * 0.45); go(c.x, c.z + 1.6, 200); } sound(); out.north = !!s.tide.shrines[2];
    // the sea stack, from a raft: a jump and a gust-hop
    { waitPhase('high'); const r = D.rafts[1].p, st = D.stack; T.tp(r.x, r.top + 1, r.z); __sim(30); __cam.yaw = Math.atan2(st.x - pl.pos.x, st.z - pl.pos.z) - Math.PI; __sim(1, { press: ['jump'], axes: { moveY: -1 } }); __sim(16, { held: ['jump'], axes: { moveY: -1 } }); G.spells.cd.gale = 0; __sim(1, { press: ['spell2'], held: ['jump'], axes: { moveY: -1 } });
      for (let i = 0; i < 70 && !pl.grounded; i++) { const q = pl.pos; __cam.yaw = Math.atan2(st.x - q.x, st.z - q.z) - Math.PI; __sim(1, { held: ['jump'], axes: { moveY: Math.hypot(st.x - q.x, st.z - q.z) > 0.3 ? -1 : 0 } }); } __sim(20); out.stack = !!s.solved['tide-stack']; }
    // west: Terra pillars find the old stones under the water
    { const W = D.shrines[1].pos; at(-7, -3); for (const st of D.stumps) { T.face(st.pos.x, st.pos.z); __sim(2); G.spells.cd.terra = 0; __sim(1, { press: ['spell1'] }); __sim(30); const pp = G.spells.pillars[G.spells.pillars.length - 1]; hop(pp.x, pp.z); }
      hop(pl.pos.x + (W.x - pl.pos.x) * 0.55, pl.pos.z + (W.z - pl.pos.z) * 0.55); go(W.x + 1.6, W.z, 200); sound(); out.west = !!s.tide.shrines[1]; }
    // the Tide Heart; every world is awake now, so the last ending opens
    const h = D.heart.pos, m0 = s.motes, hp0 = s.maxHp; T.tp(h.x + 4, h.y + 0.5, h.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(600); out.heart = !!s.heart12; out.motes = s.motes - m0;
    __sim(200); out.solar = !!s.solar && s.maxHp === hp0 + 1; out.quiet = !G.ui.pause.open; out.hid = !s.wonders.bloom;
    s.slot1 = sl[0]; s.slot2 = sl[1]; sail(1); out.home = G.level === 'home'; __sim(60); out.told = s.story.told; return out; });
  check('Tidewell: found by waking Clockroot; the sandbar at low tide, swept from it at high tide, rafts at high tide, Terra over the deep, the sea stack, the Tide Heart, and the end of the second chapter', r.found && r.there && r.east && r.swept && r.north && r.stack && r.west && r.heart && r.motes >= 50 && r.solar && r.quiet && r.told === 2 && r.home, JSON.stringify(r));
  // on that last way home Lark asks you to stay (dawntest.js plays both answers); no takes you to the night before the sun
  r = await ev(() => { const G = __G, D = G.dawn, o = {}, page = (n, ok) => { for (let i = 0; i < n && !ok(); i += 4) __sim(4, { press: G.ui.dialogueActive() && i % 24 === 0 ? ['confirm'] : [] }); return ok(); }; o.ask = page(3000, () => G.ui.pause.open); __sim(4, { press: ['down'] }); __sim(1); __sim(1, { press: ['confirm'] }); o.home = page(3000, () => D.S.at === 1); __sim(120); for (let i = 0; i < 60 && G.ui.dialogueActive(); i++) __sim(6, { press: ['confirm'] }); o.lv = G.level; return o; });
  check('Lark asks you to stay, and you say no', r.ask && r.home && r.lv === 'home', JSON.stringify(r));
  // the guardians: with each heart awake, a guardian wakes near it; each is beaten with its world's rule
  r = await ev(() => { const G = __G, V = G.voyage, pl = G.player, s = G.state, GU = G.guardians, out = { log: [] }; const sl = [s.slot1, s.slot2], hp0 = s.maxHp;
    const sail = (sel) => { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); if (!V.map) throw Error('no star map at ' + V.at + ': ' + JSON.stringify([sel, __G.level, T.prompt?.(), !!V.travel, !!__G.cut, !!__G.celeb, __G.ui.dialogueActive(), T.pos?.(), document.querySelector('#dialogue')?.textContent.slice(0, 80), __G.mode, __G.ui.pause.open])); for (let i = 0; i < 30 && V.map.sel !== sel; i++) { __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); };
    const near = (g) => { T.tp(g.home.x + 3, g.home.y + 0.5, g.home.z + 8); __sim(60 * 21); T.tp(g.home.x + 3, g.home.y + 0.5, g.home.z + 8); __sim(30); return g.state === 'fight'; };
    const fire = (slot, at) => { pl.hp = pl.maxHp; T.face(at.x, at.z); G.spells.cd.ember = 0; __sim(1, { press: [slot] }); __sim(22); };
    G.peace = false;
    // the Slag Titan: water cools it to stone, a Terra pillar under it breaks it
    s.slot1 = 'tide'; s.slot2 = 'terra'; sail(2); { const X = GU.by.cinder; out.tWoke = near(X); for (let k = 0; k < 4 && !X.dead; k++) {
      for (let j = 0; j < 6 && !X.open; j++) { pl.hp = pl.maxHp; T.face(X.pos.x, X.pos.z); G.spells.cd.tide = 0; __sim(1, { press: ['spell1'] }); __sim(30); }
      for (let j = 0; j < 4 && X.open; j++) { pl.hp = pl.maxHp; T.face(X.pos.x, X.pos.z); G.spells.cd.terra = 0; __sim(1, { press: ['spell2'] }); __sim(40); } pl.hp = pl.maxHp; __sim(120); } out.titan = X.dead; }
    s.slot1 = 'gale'; s.slot2 = 'ember';
    // the Brass Sentinel: gust its back gear from behind, then ember the open chest
    sail(0); { const S = GU.by.clock; out.sWoke = near(S); for (let k = 0; k < 3 && !S.dead; k++) { __sim(30); const bx = S.pos.x - Math.sin(S.yaw) * 5, bz = S.pos.z - Math.cos(S.yaw) * 5; T.tp(bx, G.groundAt(bx, bz, 30) + 0.5, bz); T.face(S.pos.x, S.pos.z); __sim(2); G.spells.cd.gale = 0; __sim(1, { press: ['spell1'] }); __sim(110);
      for (let j = 0; j < 6 && S.open; j++) fire('spell2', S.pos); pl.hp = pl.maxHp; __sim(120); } out.sentinel = S.dead; }
    // the Rimewarden: light a bowl, wait beside it for the warden, ember while its ice is melted
    s.slot1 = 'ember'; s.slot2 = 'gale'; sail(4); { const W = GU.by.rime; out.wWoke = near(W); for (let k = 0; k < 4 && !W.dead; k++) { const b = W.bowls[k], away = b.pos.clone().sub(W.pos).setY(0).normalize(), st = b.pos.clone().addScaledVector(away, 2.5); T.tp(st.x, G.groundAt(st.x, st.z, 30) + 0.5, st.z); T.face(b.pos.x, b.pos.z); __sim(2); G.spells.cd.ember = 0; __sim(1, { press: ['spell1'] }); __sim(30);
      for (let i = 0; i < 60 * 12 && !W.open; i++) { pl.hp = pl.maxHp; __sim(1); } for (let j = 0; j < 6 && W.open; j++) fire('spell1', W.pos); pl.hp = pl.maxHp; __sim(60); } out.warden = W.dead; }
    // the Leviathan: wait for the low tide, gust its hide dry, then ember
    sail(3); { const L = GU.by.tide, D = G.tide; out.lWoke = near(L); for (let k = 0; k < 3 && !L.dead; k++) { for (let i = 0; i < 60 * 60 && L.mode !== 'stranded'; i++) { pl.hp = pl.maxHp; __sim(1); }
      const hd = L.segs[0].position, dir = hd.clone().sub(L.c).setY(0).normalize(), st = hd.clone().addScaledVector(dir, -5); T.tp(st.x, G.groundAt(st.x, st.z, 30) + 0.5, st.z); T.face(hd.x, hd.z); __sim(2); G.spells.cd.gale = 0; __sim(1, { press: ['spell2'] }); __sim(5);
      for (let j = 0; j < 6 && L.open; j++) fire('spell1', hd); for (let i = 0; i < 60 * 40 && L.mode === 'stranded'; i++) { pl.hp = pl.maxHp; __sim(1); } } out.leviathan = L.dead; }
    out.hearts = s.maxHp - hp0; out.left = GU.left(); G.peace = true; s.slot1 = sl[0]; s.slot2 = sl[1]; sail(1); out.home = G.level === 'home'; return out; });
  check('guardians: the Slag Titan (cool it, then a pillar), the Brass Sentinel (wind its back gear), the Rimewarden (lure it to fire), the Leviathan (stranded at low tide, gust it dry, burn it); a heart each', r.tWoke && r.titan && r.sWoke && r.sentinel && r.wWoke && r.warden && r.lWoke && r.leviathan && r.hearts === 4 && r.home, JSON.stringify(r));
  // home grows with the solar system: every keepsake and guardian crown in the Hall of Worlds, and the plinth can be read
  r = await ev(() => { const G = __G, K = G.keepsakes, pl = G.player, p = K.plinths[2]; T.tp(p.pos.x + 1.6, p.pos.y + 0.5, p.pos.z); __sim(30); const it = K.interact(pl.pos);
    return { shown: K.plins = K.plinths.filter((q) => q.shown).length, crowns: K.plinths.filter((q) => q.crowned).length, planets: K.orbits.filter((o) => o.ball.visible).length, read: !!it, level: G.level }; });
  check('Hall of Worlds: five keepsakes, five crowns, five planets, a plinth to read', r.shown === 5 && r.crowns === 5 && r.planets >= 5 && r.read && r.level === 'home', JSON.stringify(r));
  // wisps evolve: bonds grown by the run so far, then every second form's spell
  r = await ev(() => { const G = __G, S = G.spells, pl = G.player, o = { natural: Object.keys(G.state.evo || {}).join(','), bonds: JSON.stringify(G.state.bond) };
    for (const k of G.state.wisps) G.bond.gain(k, 99); o.all = G.state.wisps.every((k) => G.state.evo[k] && G.wisps[k].ring?.visible); o.names = G.bond.line().includes('Torrent');
    o.drawn = G.state.wisps.every((k) => G.wisps[k].obj.layers.mask === 1);
    __sim(60); S.cd.ember = 0; S.cast('ember'); o.bolts = S.bolts.length;
    __sim(90); __sim(8, { press: ['jump'] }); __sim(8, { held: ['jump'] }); o.hops = 0; for (let i = 0; i < 3; i++) { S.cd.gale = 0; const y0 = pl.vel.y; S.cast('gale'); if (pl.vel.y > y0 + 1) o.hops++; __sim(6); }
    __sim(120); S.cd.terra = 0; S.cast('terra'); o.pillar = S.pillars.at(-1)?.r;
    T.tp(3, 1, 8); pl.yaw = Math.PI; __sim(60); S.cd.tide = 0; S.cast('tide'); const sp = S.splashes.at(-1); let bounced = false; for (let i = 0; i < 120 && S.splashes.includes(sp); i++) { __sim(1); if (sp.bounce === 0) bounced = true; } o.bounced = bounced;
    return o; });
  check('Wisps evolve: Blaze, Tempest, Crag and Torrent', r.all && r.names && r.drawn && r.bolts === 3 && r.hops === 2 && r.pillar === 2.3 && r.bounced, JSON.stringify(r));
  // the map and the on-screen checklist
  r = await ev(() => { const G = __G, o = {}; __sim(20); const tk = document.getElementById('tracker'); o.track = !tk.classList.contains('hidden') && tk.innerText.toUpperCase().includes('LANTERN REST');
    __sim(1, { press: ['map'] }); o.open = G.atlas.open && !document.getElementById('atlas').classList.contains('hidden'); o.title = document.getElementById('atlas-title').textContent;
    const p0 = G.player.pos.clone(); __sim(30, { axes: { moveY: -1 } }); o.frozen = G.player.pos.distanceTo(p0) < 0.01;
    __sim(1, { press: ['page2'] }); o.next = document.getElementById('atlas-title').textContent; __sim(1, { press: ['back'] }); o.closed = !G.atlas.open; return o; });
  check('map opens, holds the game still, pages through the worlds and closes; the checklist shows the isle', r.track && r.open && r.title === 'Wispwild' && r.frozen && r.next !== 'Wispwild' && r.closed, JSON.stringify(r));
  // Loft the skyray: meet it on Galecrest, fly, tire, rise on a vent, jump off, call it back, land
  r = await ev(() => { const G = __G, pl = G.player, R = G.ray, o = {}; G.state.ray = 0; o.waits = R.waiting();
    pl.teleport(R.rest.clone().setX(R.rest.x + 2).setY(G.groundAt(R.rest.x + 2, R.rest.z) + 0.1)); __sim(30); const q = R.interact(pl.pos); o.prompt = !!q; if (q) q.act(); __sim(5); o.met = !!G.state.ray && R.riding;
    const y0 = pl.pos.y; __sim(60, { axes: { moveY: 0.6 } }); o.climbs = pl.pos.y > y0 + 3; __sim(240); o.tires = R.stam < 0.9;
    const v = G.vents.find((v) => v.on && v.always); R.pos.set(v.pos.x, v.pos.y + 5, v.pos.z); R.sp = 8; __sim(30); o.rises = R.stam > 0.95;
    __sim(1, { press: ['dodge'] }); __sim(2); o.off = !R.riding; __sim(200); __sim(1, { press: ['call'] }); __sim(70); o.called = R.riding;
    for (let i = 0; i < 900 && R.riding; i++) __sim(1, { axes: { moveY: -0.5 } }); __sim(40); o.landed = !R.riding && pl.grounded; return o; });
  check('Loft the skyray: met on Galecrest, climbs, tires, rises on a vent, jump off, called back, lands', r.waits && r.prompt && r.met && r.climbs && r.tires && r.rises && r.off && r.called && r.landed, JSON.stringify(r));
  // guardian charms: the four beaten guardians left four charms; two are worn, and they bend their rules
  r = await ev(() => { const G = __G, S = G.spells, C = G.charms, o = { owned: C.owned().length, worn: G.state.charms.length };
    for (const k of [...G.state.charms]) C.toggle(k); C.toggle('brass'); C.toggle('rime'); S.cd.gale = 0; S.cast('gale'); o.brass = S.cd.gale < 0.4;
    const g = G.gloomlings.find((g) => !g.dead); if (g) { g.frozen = 0; S.waterAt(g.pos.clone(), 2); o.rime = g.frozen > 0; } else o.rime = true;
    C.toggle('pearl'); o.swap = G.state.charms.join() === 'rime,pearl'; o.menu = G.charms.line().includes('Pearl'); return o; });
  check('guardian charms: four found, two worn, Brass speeds Gale, Rime freezes, wearing a third swaps one out', r.owned === 4 && r.worn === 2 && r.brass && r.rime && r.swap && r.menu, JSON.stringify(r));
  // Bloomreach and Hollowmoon: found after Tidewell; vines up the mesas, sunflowers, the Bloom Heart; ghost bridges in lamplight, beacons, the Moon Heart
  r = await ev(() => { const G = __G, s = G.state, V = G.voyage, pl = G.player, o = {}, WORLDS_IDS = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune']; G.peace = true; o.found = !!s.wonders.bloom;
    const sail = (id) => { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && WORLDS_IDS[V.map.sel] === id) break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); };
    sail('bloom'); o.there = G.level === 'bloom'; const B = G.bloom, m = B.mesas[0];
    T.tp(m.bud.p.x + m.dir.x * 3, m.bud.p.y + 1, m.bud.p.z + m.dir.z * 3); G.spells.waterAt(m.bud.p.clone(), 1.5); __sim(150); o.vine = m.bud.state === 'grown';
    let lp = m.bud.plats.at(-1); T.tp(lp.x, lp.top + 0.5, lp.z); __sim(30); o.leaf = Math.abs(pl.pos.y - lp.top) < 0.3;
    G.spells.fireAt(B.thorns.position.clone().setY(B.thorns.position.y + 1), 1); G.spells.waterAt(B.mesas[1].bud.p.clone(), 1.5); __sim(5); o.thorns = !!s.bloom.thorns && B.mesas[1].bud.state !== 'bud';
    const e = B.mesas[2], f = e.bud.p.clone().sub(B.puff.p).setY(0).normalize(); B.gust({ pos: B.puff.p.clone().addScaledVector(f, -3) }, f); for (let i = 0; i < 240 && e.bud.state === 'soil'; i++) __sim(1); o.seed = e.bud.state !== 'soil';
    for (const mm of B.mesas) G.spells.fireAt(mm.head.getWorldPosition(mm.c.clone()), 1); __sim(5); o.flowers = s.bloom.flowers.join('');
    const h = B.heart.pos; T.tp(h.x + 3, h.y + 0.5, h.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart13; o.moonFound = !!s.wonders.moon;
    sail('moon'); o.moon = G.level === 'moon'; o.light = G.gravK === 0.5; const M = G.moon, b = M.bridges[0];
    for (const l of b.lamps) G.spells.fireAt(l.top.clone(), 1); __sim(300); T.tp(b.a.x, b.a.y + 0.5, b.a.z); for (let i = 0; i < 500; i++) { T.face(b.b.x, b.b.z); __sim(1, { axes: { moveY: -1 } }); if (Math.hypot(pl.pos.x - b.b.x, pl.pos.z - b.b.z) < 2) break; } o.crossed = Math.hypot(pl.pos.x - b.b.x, pl.pos.z - b.b.z) < 2.5 && pl.pos.y > b.b.y - 2;
    for (const br of M.bridges) G.spells.fireAt(br.beacon.top.clone(), 1); __sim(5); o.beacons = s.moon.beacons.join('');
    const hm = M.heart.pos; T.tp(hm.x + 3, hm.y + 0.5, hm.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.mheart = !!s.heart14; G.peace = true; return o; });
  check('Bloomreach and Hollowmoon: vines, thorns, seeds, three sunflowers, the Bloom Heart; ghost bridges in lamplight, three beacons, the Moon Heart', r.found && r.there && r.vine && r.leaf && r.thorns && r.seed && r.flowers === '111' && r.heart && r.moonFound && r.moon && r.light && r.crossed && r.beacons === '111' && r.mheart, JSON.stringify(r));
  // Dunereach: found by waking Hollowmoon; quicksand swallows you, water firms it, fire makes glass, three gusts blow the dune away, three sundials, the Dune Heart
  r = await ev(() => { const G = __G, s = G.state, V = G.voyage, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune']; G.peace = true; o.found = !!s.wonders.dune;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'dune') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'dune';
    const D = G.dune, pit = D.pits[2], hp = pl.hp; T.tp(pit.c.x, pit.c.y + 0.3, pit.c.z); __sim(200); o.swallowed = !D.pitAt(pl.pos.x, pl.pos.z) && pl.hp < hp; pl.hp = pl.maxHp;
    G.spells.waterAt(pit.c.clone().setY(pit.c.y + 0.5), 1); T.tp(pit.c.x, pit.c.y + 0.3, pit.c.z); __sim(120); o.firm = !!D.pitAt(pl.pos.x, pl.pos.z) && D.sink === 0; G.spells.fireAt(pit.c.clone().setY(pit.c.y + 0.5), 1); o.glass = s.dune.glass.length > 0;
    const c = D.dials[0].pos; for (let k = 0; k < 3; k++) { T.tp(c.x, c.y + 4, c.z + 10); T.face(c.x, c.z); G.spells.cd.gale = 0; G.spells.cast('gale'); __sim(30); } o.dune = s.dune.mound >= 3;
    for (const d of D.dials) G.spells.fireAt(d.top.clone(), 1); __sim(5); o.dials = s.dune.dials.join('');
    const hh = D.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart15; return o; });
  check('Dunereach: quicksand swallows, water firms it, fire makes glass, gusts blow the dune away, three sundials, the Dune Heart', r.found && r.there && r.swallowed && r.firm && r.glass && r.dune && r.dials === '111' && r.heart, JSON.stringify(r));
  // the Windward Spire: torches light the brazier and its hot air lifts you, saplings, pinwheels raise a stair, the garrison, the chest and the cloak
  r = await ev(() => { const G = __G, S = G.spire, pl = G.player, o = {}; G.peace = true; T.tp(S.C.x, S.y0 + 1, S.C.z + 7); __sim(30); o.level = G.level === 'spire';
    for (const c of S.torches) G.spells.fireAt(c.top.clone(), 1); __sim(5); o.f1 = !!G.state.spire.f1;
    T.tp(S.brazier.position.x + 0.5, S.brazier.position.y + 1.5, S.brazier.position.z); for (let i = 0; i < 200; i++) __sim(1, { held: ['jump'] }); o.lift = pl.pos.y > S.y0 + 14;
    for (const sp of S.saplings) G.spells.waterAt(sp.top.clone(), 1); __sim(60); o.grown = S.saplings.every((sp) => sp.grown);
    for (const c of S.wheels) { const f = c.pos.clone().sub(S.C).setY(0).normalize(); pl.pos.copy(S.C).setY(S.y0 + 27.6); S.gust(pl, f); } __sim(5); o.stair = !!G.state.spire.f3 && S.steps.every((st) => G.platforms.includes(st.plat));
    const top = S.steps.at(-1).p; T.tp(S.C.x + 2, S.y0 + 41.5, S.C.z + 2); __sim(30); o.guards = S.guards.length; for (const g of S.guards) g.die(G); __sim(20);
    const it = S.interact(S.chest.position.clone().add(new pl.pos.constructor(0, 0, 2))); o.prompt = !!it; it?.act(); __sim(300); o.done = !!G.state.spire.done && G.glideMul < 1; return o; });
  check('the Windward Spire: torches and hot air, saplings, pinwheels raise a stair, the garrison falls, the chest gives the cloak', r.level && r.f1 && r.lift && r.grown && r.stair && r.guards === 6 && r.prompt && r.done, JSON.stringify(r));
  // the Lantern Well under Hollowmoon: the hanging lamp holds the spiral, the lantern run, the deep lamps, the chest; then your own light holds a ghost slab
  r = await ev(() => { const G = __G, W = G.well, M = G.moon, pl = G.player, o = {}; G.peace = true; const V = G.voyage, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune'];
    if (G.level !== 'moon') { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'moon') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); }
    const L1 = W.C.clone().addScaledVector(new pl.pos.constructor(0.7071, 0, 0.7071), -8); T.tp(L1.x, W.y1 + 0.5, L1.z); __sim(30); o.landed = Math.abs(pl.pos.y - W.y1) < 0.5 && G.level === 'moon';
    G.spells.fireAt(W.lamp1.top.clone(), 1); G.spells.fireAt(W.lamp2.top.clone(), 1); __sim(300); o.spiral = M.sets[0].slabs.every((sl) => sl.on);
    const run = M.sets[1]; for (let k = 0; k < 12; k++) { const q = run.lantern.g.position; T.tp(q.x, run.a.y + (run.b.y - run.a.y) * run.lantern.t + 0.3, q.z); __sim(5); M.gust(pl, { x: run.dir.x, y: 0, z: run.dir.z }); __sim(40); } o.run = run.lantern.t > 0.9;
    for (const l of W.lamps3) G.spells.fireAt(l.top.clone(), 1); __sim(20); o.chest = W.chest.visible; for (const g of W.guards) g.die(G); __sim(10);
    const it = W.interact(W.chest.position.clone().add(new pl.pos.constructor(0, 0, 2))); it?.act(); __sim(300); o.done = !!G.state.well.done;
    for (const l of M.lamps) if (l.lit) l.snuff(); const s0 = M.bridges[0].slabs[5]; T.tp(s0.p.x, s0.p.y + 0.3, s0.p.z); __sim(30); o.carry = Math.abs(pl.pos.y - s0.p.y) < 0.5; return o; });
  check('the Lantern Well: the hanging lamp holds the spiral, the lantern run, three deep lamps, the chest, then your own light holds a ghost slab', r.landed && r.spiral && r.run && r.chest && r.done && r.carry, JSON.stringify(r));
  // Stormcrest: found by waking Dunereach; a fire bowl's hot air lifts a cloud you ride, three soakings make a thundercloud, gusts sail it over each rod, the Storm Heart
  r = await ev(() => { const G = __G, s = G.state, V = G.voyage, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm']; G.peace = true; o.found = !!s.wonders.storm;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'storm') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'storm';
    const S = G.storm, gust = () => S.gust(pl, { x: Math.sin(pl.yaw), y: 0, z: Math.cos(pl.yaw) });
    const run = (bi, ci, ri) => { const b = S.bowls[bi], c = S.clouds[ci], r = S.rods[ri]; G.spells.fireAt(b.top.clone(), 1); for (let k = 0; k < 3; k++) G.spells.waterAt(c.pos.clone(), 1);
      T.tp(c.pos.x, c.pos.y + 1, c.pos.z); __sim(30); for (let k = 0; k < 8; k++) { if (Math.hypot(b.pos.x - c.pos.x, b.pos.z - c.pos.z) < 3.5) break; T.face(b.pos.x, b.pos.z); gust(); __sim(50); }
      __sim(480); for (let k = 0; k < 20; k++) { if (r.lit) break; T.face(r.pos.x, r.pos.z); gust(); __sim(45); } __sim(30); return r.lit && pl.standingOn === c.plat; };
    o.rides = [run(0, 0, 0), run(1, 1, 1), run(2, 2, 2)].map(Number).join(''); o.rods = s.storm.rods.join('');
    const hh = S.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart16; return o; });
  check('Stormcrest: hot air lifts a cloud you ride, a thundercloud sailed over each of three rods, the Storm Heart', r.found && r.there && r.rides === '111' && r.rods === '111' && r.heart, JSON.stringify(r));
  // Prismhold, found by waking Stormcrest: an ember crystal's hot air to the mesa, a gale crystal's wind across the sky, a spout to a ledge and a stone column to the spire, three prism lamps, the Prism Heart
  r = await ev(() => { const G = __G, s = G.state, V = G.voyage, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism']; G.peace = true; T.plain(); o.found = !!s.wonders.prism;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'prism') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'prism';
    const Pr = G.prism, [cE, cW, cN, cL] = Pr.crystals, [L0, L1, L2] = Pr.lamps, P3 = (x, y, z) => new pl.pos.constructor(x, y, z);
    const hop = (to, n = 90, hold = 12) => { for (let w = 0; w < 500 && (G.celeb || pl.lockT > 0 || !pl.grounded); w++) __sim(1); for (let f = 0; f < n; f++) { T.face(to.x, to.z); const d = Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z); __sim(1, { axes: { moveY: d > 1.4 ? -1 : 0 }, held: f < hold ? ['jump'] : [], press: f === 1 ? ['jump'] : [] }); if (f > 8 && pl.grounded) break; } };
    G.spells.fireAt(Pr.gemAt(cE), 1); T.tp(cE.base.x - 2, cE.base.y + 0.5, cE.base.z); __sim(10);
    for (let f = 0; f < 400; f++) { const inCol = pl.pos.y < L0.pos.y + 1.5, tx = inCol ? cE.base.x : L0.pos.x, tz = inCol ? cE.base.z : L0.pos.z; T.face(tx, tz); __sim(1, { axes: { moveY: Math.hypot(pl.pos.x - tx, pl.pos.z - tz) > 0.4 ? -1 : 0 }, held: ['jump'], press: f === 3 ? ['jump'] : [] }); if (f > 30 && pl.grounded && pl.pos.y > L0.pos.y - 0.5) break; }
    o.mesa = pl.pos.y > L0.pos.y - 0.6 && Math.hypot(pl.pos.x - L0.pos.x, pl.pos.z - L0.pos.z) < 7; o.my = (pl.pos.y - L0.pos.y).toFixed(1) + '/' + Math.hypot(pl.pos.x - L0.pos.x, pl.pos.z - L0.pos.z).toFixed(1); G.spells.fireAt(L0.top.clone(), 1);
    const wq = cW.base, dw = P3(L1.pos.x - wq.x, 0, L1.pos.z - wq.z).normalize(); T.tp(wq.x - dw.x * 2.5, wq.y + 0.5, wq.z - dw.z * 2.5); __sim(10); T.face(L1.pos.x, L1.pos.z); Pr.gust(pl, { x: Math.sin(pl.yaw), y: 0, z: Math.cos(pl.yaw) });
    T.tp(wq.x + dw.x * 1.5, wq.y + 0.5, wq.z + dw.z * 1.5); __sim(5); for (let f = 0; f < 600; f++) { T.face(L1.pos.x, L1.pos.z); __sim(1, { axes: { moveY: -1 }, held: Math.hypot(pl.pos.x - L1.pos.x, pl.pos.z - L1.pos.z) > 5 ? ['jump'] : [], press: f === 2 ? ['jump'] : [] }); if (f > 20 && pl.grounded) break; if (pl.pos.y < wq.y - 30) break; }
    o.islet = Math.hypot(pl.pos.x - L1.pos.x, pl.pos.z - L1.pos.z) < 7 && pl.pos.y > L1.pos.y - 2; G.spells.fireAt(L1.top.clone(), 1);
    G.spells.waterAt(Pr.gemAt(cN), 1); T.tp(cN.base.x + 1.2, cN.base.y + 0.5, cN.base.z); for (let f = 0; f < 600; f++) { T.face(cN.base.x, cN.base.z); __sim(1, { axes: { moveY: Math.hypot(pl.pos.x - cN.base.x, pl.pos.z - cN.base.z) > 0.4 ? -1 : 0 } }); if (pl.pos.y > cN.base.y + 8) break; }
    hop(cL.base, 90, 10); o.ledge = Math.abs(pl.pos.y - cL.base.y) < 0.6; T.tp(cL.base.x, cL.base.y + 0.3, cL.base.z); G.spells.raisePillar(cL.base.x + 1.5, cL.base.y - 8, cL.base.z, 6, 1.1, 10); __sim(150); for (let w = 0; w < 900 && G.celeb; w++) __sim(1); __sim(150); // stand on it first: the stone crystal can finish the feat, and its celebration would hold you while the column rose
    hop(L2.pos, 90, 14); for (let k = 0; k < 2 && Math.abs(pl.pos.y - L2.pos.y) >= 0.6; k++) { G.spells.raisePillar(cL.base.x + 1.5, cL.base.y - 8, cL.base.z, 6, 1.1, 10); __sim(5); T.tp(cL.base.x, cL.base.y + 0.3, cL.base.z); __sim(150); hop(L2.pos, 90, 14); } o.spire = Math.abs(pl.pos.y - L2.pos.y) < 0.6; G.spells.fireAt(L2.top.clone(), 1); o.lamps = s.prism.lamps.join('');
    const hh = Pr.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart17; T.unplain(); return o; });
  check('Prismhold: crystals keep the last spell (ember lifts you to the mesa, gale carries you to the islet, a spout and a stone column up the spire), three prism lamps, the Prism Heart', r.found && r.there && r.mesa && r.islet && r.ledge && r.spire && r.lamps === '111' && r.heart, JSON.stringify(r));
  r = await ev(() => { const G = __G, pl = G.player, o = {}; G.peace = false; const g = G.guardians.by.prism; g.since = G.time - 30; const h = g.home; T.tp(h.x + 6, h.y + 0.5, h.z); __sim(30); o.woke = g.state === 'fight'; pl.hp = pl.maxHp;
    const hs = () => g.hitSphere().clone(), gust = () => { T.face(g.pos.x, g.pos.z); g.gust(pl, { x: Math.sin(pl.yaw), y: 0, z: Math.cos(pl.yaw) }); }, stone = () => { G.spells.raisePillar(g.pos.x + 1, g.pos.y, g.pos.z, 4, 1.1, 10); __sim(5); };
    G.spells.fireAt(hs(), 1); const a = g.hp; G.spells.fireAt(hs(), 1); o.glance = a - g.hp < 0.5; for (let k = 0; k < 2; k++) { G.spells.waterAt(hs(), 1); gust(); stone(); G.spells.fireAt(hs(), 1); } o.dead = g.dead; o.charm = !!G.state.guard.prism; G.peace = true; return o; });
  check('the Prism Golem: a spell it remembers glances off, changing spells cracks it, the Prism Charm', r.woke && r.glance && r.dead && r.charm, JSON.stringify(r));
  r = await ev(() => { const G = __G, K = G.kaleido, Pr = G.prism, pl = G.player, o = {}; G.peace = true; T.plain(); const [k0, k1, k2] = K.k, P3 = (x, y, z) => new pl.pos.constructor(x, y, z);
    T.tp(k0.base.x + K.side.x * 1.1, k0.base.y + 0.6, k0.base.z + K.side.z * 1.1); __sim(10); o.seen = !!K.S.seen; G.spells.waterAt(Pr.gemAt(k0), 1); for (let f = 0; f < 600; f++) { __sim(1); if (pl.pos.y > K.y0 + 8.3) break; }
    for (let f = 0; f < 90; f++) { T.face(K.f1.x, K.f1.z); __sim(1, { axes: { moveY: Math.hypot(pl.pos.x - K.f1.x, pl.pos.z - K.f1.z) > 1 ? -1 : 0 }, held: f < 10 ? ['jump'] : [], press: f === 1 ? ['jump'] : [] }); if (f > 8 && pl.grounded) break; } o.f1 = Math.abs(pl.pos.y - K.f1.y) < 0.5;
    const q = k1.base, d2 = P3(K.f2.x - q.x, 0, K.f2.z - q.z).normalize(); T.tp(q.x - d2.x * 2, q.y + 0.3, q.z - d2.z * 2); __sim(5); T.face(K.f2.x, K.f2.z); Pr.gust(pl, { x: Math.sin(pl.yaw), y: 0, z: Math.cos(pl.yaw) }); T.tp(q.x + d2.x * 1.4, q.y + 0.3, q.z + d2.z * 1.4); __sim(5);
    for (let f = 0; f < 400; f++) { T.face(K.f2.x, K.f2.z); __sim(1, { axes: { moveY: -1 }, held: Math.hypot(pl.pos.x - K.f2.x, pl.pos.z - K.f2.z) > 2.5 ? ['jump'] : [], press: f === 2 ? ['jump'] : [] }); if (f > 20 && pl.grounded) break; if (pl.pos.y < K.y0 - 5) break; } o.f2 = Math.abs(pl.pos.y - K.f2.y) < 0.5;
    G.spells.fireAt(Pr.gemAt(k2), 1); const Tp = K.top; T.tp(K.f2.x, K.f2.y + 0.3, K.f2.z); for (let f = 0; f < 600; f++) { const up = pl.pos.y < Tp.y + 1.5, tx = up ? k2.base.x : Tp.x, tz = up ? k2.base.z : Tp.z; T.face(tx, tz); __sim(1, { axes: { moveY: Math.hypot(pl.pos.x - tx, pl.pos.z - tz) > 0.5 ? -1 : 0 }, held: ['jump'], press: f === 3 ? ['jump'] : [] }); if (f > 30 && pl.grounded && pl.pos.y > Tp.y - 0.5) break; }
    const FC = Tp.clone().addScaledVector(K.dir, -1.2); for (let f = 0; f < 90; f++) { T.face(FC.x, FC.z); __sim(1, { axes: { moveY: Math.hypot(pl.pos.x - FC.x, pl.pos.z - FC.z) > 0.8 ? -1 : 0 } }); } o.top = Math.abs(pl.pos.y - Tp.y) < 0.5;
    __sim(30); o.guards = K.guards.length; for (const g of K.guards) g.die(G, true); __sim(30); const it = K.interact(pl.pos); it && it.act(); __sim(200); o.done = !!K.S.done; o.mul = G.moteMul; T.unplain(); return o; });
  check('the Kaleidoscope: a spout up, a gale crystal\'s wind across, ember hot air to the top, the garrison, the Prism Lens', r.seen && r.f1 && r.f2 && r.top && r.guards === 6 && r.done && r.mul === 2, JSON.stringify(r));
  // Echovale, found by waking Prismhold: echo stones cast a spell again four seconds later; twin bowls lit at once, a ward that drops while you stand on its plate, twin springs that raise a geyser
  r = await ev(() => { const G = __G, s = G.state, V = G.voyage, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo']; G.peace = true; T.plain(); o.found = !!s.wonders.echo;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'echo') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'echo';
    const E = G.echo, tpTo = (p, up = 0.3) => { T.tp(p.x, p.y + up, p.z); __sim(3); }, cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, waitEcho = (left) => { for (let f = 0; f < 300; f++) { if (!E.pending.length || E.pending[0].t < left) break; __sim(1); } };
    for (const g of G.gloomlings) if (g.isle === 'echo' && !g.dead) { g.dead = true; g.obj.visible = false; } // wandering foes steal the timed twin shot
    const [A, B] = E.twins; tpTo(E.stones[0].pos); T.face(A.pos.x, A.pos.z); cast('ember'); o.heard = E.pending.length === 1; __sim(20);
    for (let f = 0; f < 260; f++) { if (!E.pending.length || E.pending[0].t < 0.7) break; T.face(B.pos.x, B.pos.z); __sim(1, { axes: { moveY: -1 } }); } T.face(B.pos.x, B.pos.z); cast('ember'); __sim(90); o.twins = E.lamps[0].lit;
    const L1 = E.lamps[1]; tpTo(E.stones[1].pos); T.face(L1.pos.x, L1.pos.z); cast('ember'); __sim(40); o.ward = !L1.lit;
    for (let f = 0; f < 260; f++) { T.face(E.plate.pos.x, E.plate.pos.z); __sim(1, { axes: { moveY: Math.hypot(pl.pos.x - E.plate.pos.x, pl.pos.z - E.plate.pos.z) > 0.6 ? -1 : 0 } }); if (!E.pending.length && f > 30) break; } __sim(60); o.plate = L1.lit;
    const [S1, S2] = E.springs, L2 = E.lamps[2]; tpTo(E.stones[2].pos); T.face(S2.pos.x, S2.pos.z); cast('tide'); __sim(40); tpTo(S1.pos, 0.9); waitEcho(0.3); G.spells.waterAt(S1.top.clone(), 1); __sim(30); o.geyser = E.gT > 0;
    for (let f = 0; f < 300; f++) { __sim(1); if (E.gT > 0) o.geyser = true; if (pl.pos.y > L2.pos.y + 0.2) break; }
    for (let f = 0; f < 90; f++) { T.face(L2.pos.x, L2.pos.z); const d = Math.hypot(pl.pos.x - L2.pos.x, pl.pos.z - L2.pos.z); __sim(1, { axes: { moveY: d > 1.6 ? -1 : 0 }, held: f < 12 ? ['jump'] : [], press: f === 1 ? ['jump'] : [] }); if (f > 8 && pl.grounded) break; } o.top = Math.abs(pl.pos.y - L2.pos.y) < 0.6;
    G.spells.fireAt(L2.top.clone(), 1); o.lamps = s.echo.lamps.join(''); const hh = E.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart18; T.unplain(); return o; });
  check('Echovale: an echo stone casts again; twin bowls at once, the ward and its plate, twin springs and the geyser, the Echo Heart', r.found && r.there && r.heard && r.twins && r.ward && r.plate && r.geyser && r.top && r.lamps === '111' && r.heart, JSON.stringify(r));
  r = await ev(() => { const G = __G, E = G.echo, F = G.folk, pl = G.player, o = {}; G.peace = false; const g = G.guardians.by.echo; g.since = G.time - 30; const st = E.stones[4]; T.tp(st.pos.x, st.pos.y + 0.3, st.pos.z); __sim(30); o.woke = g.state === 'fight';
    G.spells.fireAt(g.hitSphere().clone(), 1); o.single = g.maxHp - g.hp < 0.5;
    for (let k = 0; k < 10 && !g.dead; k++) { const s = E.stones[4 + (k % 2)]; T.tp(s.pos.x, s.pos.y + 0.3, s.pos.z); __sim(2); T.face(g.pos.x, g.pos.z); G.spells.cd.ember = 0; G.spells.cast('ember'); T.tp(s.pos.x + 3, s.pos.y + 0.3, s.pos.z + 3);
      for (let f = 0; f < 400; f++) { pl.hp = pl.maxHp; if (!E.pending.length) break; __sim(1); } for (let f = 0; f < 60; f++) { __sim(1); if (G.time - g.lastHit < 0.02 && g.lastHit > 0) break; } G.spells.fireAt(g.hitSphere().clone(), 1); __sim(30); }
    o.dead = g.dead; o.charm = !!G.state.guard.echo; G.peace = true; pl.hp = pl.maxHp;
    const [b0, b1] = F.bells, bs = E.stones[E.stones.length - 1]; T.tp(bs.pos.x, bs.pos.y + 0.3, bs.pos.z); __sim(3); T.face(b0.p.x, b0.p.z); G.spells.cd.gale = 0; G.spells.cast('gale'); o.oneBell = !G.state.folk.talked.wynn;
    const q = b1.p.clone().add(b0.p.clone().sub(b1.p).setY(0).normalize().multiplyScalar(6)); T.tp(q.x, b1.p.y + 0.5, q.z); for (let f = 0; f < 400; f++) { if (!E.pending.length || E.pending[0].t < 0.1) break; __sim(1); } T.face(b1.p.x, b1.p.z); G.spells.cd.gale = 0; G.spells.cast('gale'); __sim(30); o.wynn = !!G.state.folk.talked.wynn; return o; });
  check('the Hollow Choir sings away one hit and cracks under two at once (you and an echo); Wynn\'s two bells rung as one', r.woke && r.single && r.dead && r.charm && r.oneBell && r.wynn, JSON.stringify(r));
  // Capwood, found by waking Echovale: tide grows a cap, ember shrinks it, a gust tilts it; three glowcaps lit by a ground pound
  r = await ev(() => { const G = __G, s = G.state, V = G.voyage, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap']; G.peace = true; T.plain(); o.found = !!s.wonders.cap;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'cap') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'cap';
    const Cp = G.cap, S = Cp.shrooms, L = Cp.lamps, P3 = (x, y, z) => new pl.pos.constructor(x, y, z), onCap = (m) => { pl.teleport(P3(m.base.x, m.plat.top + 0.6, m.base.z), 0); };
    const bounceTo = (m, to) => { onCap(m); for (let f = 0; f < 200; f++) { T.face(to.x, to.z); const d = Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z); __sim(1, { axes: { moveY: (pl.vel.y < 0 || pl.pos.y > to.y + 0.5) && d > 0.8 ? -1 : 0 } }); if (f > 20 && pl.grounded && pl.standingOn !== m.plat) break; } return Math.abs(pl.pos.y - to.y) < 2.2 && Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z) < 4; };
    const pound = (l) => { pl.teleport(P3(l.pos.x, l.top.y + 3, l.pos.z), 0); __sim(8); __sim(1, { press: ['dodge'] }); __sim(40); return l.lit; };
    G.spells.waterAt(Cp.capAt(S[0]), 0.5); G.spells.waterAt(Cp.capAt(S[0]), 0.5); o.east = bounceTo(S[0], L[0].pos) && pound(L[0]);
    G.spells.waterAt(Cp.capAt(S[1]), 0.5); G.spells.waterAt(Cp.capAt(S[1]), 0.5); const q = S[1].base; pl.teleport(P3(q.x + 3, q.y + 0.5, q.z), 0); __sim(5); T.face(L[1].pos.x, L[1].pos.z); Cp.gust(pl, { x: Math.sin(pl.yaw), y: 0, z: Math.cos(pl.yaw) });
    onCap(S[1]); for (let f = 0; f < 240; f++) { T.face(L[1].pos.x, L[1].pos.z); __sim(1, { axes: { moveY: -1 } }); if (f > 20 && pl.grounded && pl.standingOn !== S[1].plat) break; } o.fling = Math.hypot(pl.pos.x - L[1].pos.x, pl.pos.z - L[1].pos.z) < 7; o.west = pound(L[1]);
    const pf = S[2]; o.blocked = pf.size === 3; G.spells.fireAt(Cp.capAt(pf), 0.5); G.spells.fireAt(Cp.capAt(pf), 0.5); pl.teleport(P3(pf.base.x, pf.base.y + 0.5, pf.base.z + 5), 0); __sim(5); const inn = S[3].base;
    for (let f = 0; f < 200; f++) { T.face(inn.x, inn.z); if (Math.hypot(pl.pos.x - inn.x, pl.pos.z - inn.z) < 3.5) break; __sim(1, { axes: { moveY: -1 }, held: f % 20 < 6 ? ['jump'] : [], press: f % 20 === 0 ? ['jump'] : [] }); } o.through = Math.hypot(pl.pos.x - inn.x, pl.pos.z - inn.z) < 3.6;
    o.ledge = bounceTo(S[3], S[4].base); for (let k = 0; k < 3; k++) G.spells.waterAt(Cp.capAt(S[4]), 0.5); o.north = bounceTo(S[4], L[2].pos) && pound(L[2]); o.lamps = s.cap.lamps.join('');
    const hh = Cp.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart19; T.unplain(); return o; });
  check('Capwood: a grown cap bounces you onto the mesa, a tilted cap throws you to the islet, a burnt puffcap lets you through to grow a bud, three glowcaps, the Cap Heart', r.found && r.there && r.east && r.fling && r.west && r.blocked && r.through && r.ledge && r.north && r.lamps === '111' && r.heart, JSON.stringify(r));
  r = await ev(() => { const G = __G, F = G.folk, Cp = G.cap, pl = G.player, o = {}; G.peace = false; const g = G.guardians.by.cap; g.since = G.time - 30; const h = g.home; T.tp(h.x + 7, h.y + 0.5, h.z); o.woke = g.state === 'fight';
    G.spells.waterAt(g.hitSphere().clone(), 1); o.armour = g.maxHp - g.hp < 0.5;
    for (let k = 0; k < 6 && !g.dead; k++) { for (let b = 0; b < 3; b++) { G.spells.fireAt(g.hitSphere().clone(), 1); __sim(36); pl.hp = pl.maxHp; } g.pound(g.pos.clone()); __sim(5); G.spells.fireAt(g.hitSphere().clone(), 1); __sim(330); pl.hp = pl.maxHp; }
    o.dead = g.dead; o.owned = !!G.state.guard.cap; G.peace = true;
    const B = F.basket; for (const m of F.fcaps) { const away = m.base.clone().sub(B).setY(0).normalize(); pl.teleport(m.base.clone().addScaledVector(away, 3).setY(m.base.y + 0.5), 0); __sim(3); T.face(B.x, B.z); Cp.gust(pl, { x: Math.sin(pl.yaw), y: 0, z: Math.cos(pl.yaw) }); }
    __sim(5); o.fennel = !!G.state.folk.talked.fennel; return o; });
  check('the Sporeking: its cap turns blows until ember burns it bare; Fennel\'s caps tilted at her basket', r.woke && r.armour && r.dead && r.owned && r.fennel, JSON.stringify(r));
  r = await ev(() => { const G = __G, K = G.sporeway, Cp = G.cap, pl = G.player, o = {}; G.peace = true; T.plain(); const [m0, m1, m2] = K.m, P3 = (x, y, z) => new pl.pos.constructor(x, y, z);
    const ride = (m, to, n = 240) => { pl.teleport(P3(m.base.x, m.plat.top + 0.6, m.base.z), 0); for (let f = 0; f < n; f++) { T.face(to.x, to.z); const d = Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z); __sim(1, { axes: { moveY: (pl.vel.y < 0 || pl.pos.y > to.y + 0.5) && d > 0.8 ? -1 : 0 } }); if (f > 20 && pl.grounded && pl.standingOn !== m.plat) break; } return Math.abs(pl.pos.y - to.y) < 0.6 && Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z) < 3; };
    T.tp(K.from.x, K.from.y + 1, K.from.z); o.seen = !!G.state.sporeway.seen || G.level === 'cap';
    for (let k = 0; k < 3; k++) G.spells.waterAt(Cp.capAt(m0), 0.5); o.f1 = ride(m0, K.f1);
    for (let k = 0; k < 2; k++) G.spells.waterAt(Cp.capAt(m1), 0.5); T.face(K.f2.x, K.f2.z); const q = Cp.capAt(m1); pl.teleport(P3(q.x - Math.sin(pl.yaw) * 2.5, K.f1.y + 0.3, q.z - Math.cos(pl.yaw) * 2.5)); __sim(5); T.face(K.f2.x, K.f2.z); Cp.gust(pl, { x: Math.sin(pl.yaw), y: 0, z: Math.cos(pl.yaw) });
    pl.teleport(P3(m1.base.x, m1.plat.top + 0.6, m1.base.z), 0); for (let f = 0; f < 240; f++) { T.face(K.f2.x, K.f2.z); __sim(1, { axes: { moveY: -1 } }); if (f > 20 && pl.grounded && pl.standingOn !== m1.plat) break; } o.f2 = Math.abs(pl.pos.y - K.f2.y) < 0.6 && Math.hypot(pl.pos.x - K.f2.x, pl.pos.z - K.f2.z) < 3.4;
    o.tilted = !!m2.dir; for (let k = 0; k < 2; k++) G.spells.fireAt(Cp.capAt(m2), 0.5); o.straight = !m2.dir; for (let k = 0; k < 3; k++) G.spells.waterAt(Cp.capAt(m2), 0.5); o.top = ride(m2, K.top);
    for (let i = 0; i < 20; i++) __sim(30); o.guards = K.guards.length; for (const g of K.guards) g.die?.(G); __sim(60); T.tp(K.top.x, K.top.y + 0.3, K.top.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(200); o.done = !!G.state.sporeway.done; T.unplain(); o.spring = !!G.springcap; return o; });
  check('the Sporeway: a grown bud up, a tilted cap across, a crooked cap burnt bare grows back straight, the garrison, the Springcap', r.f1 && r.f2 && r.tilted && r.straight && r.top && r.guards === 6 && r.done && r.spring, JSON.stringify(r));
  // Bubblemere, found by waking Capwood: tide on an anemone blows a bubble that rises, hovers and pops; a gust pushes it
  r = await ev(() => { const G = __G, s = G.state, V = G.voyage, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub']; G.peace = true; T.plain(); o.found = !!s.wonders.bub;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'bub') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'bub';
    const B = G.bub, W = B.wells, L = B.lamps, P3 = (x, y, z) => new pl.pos.constructor(x, y, z);
    const ride = (w, to, sail) => { const b = B.blow(w); pl.teleport(P3(b.pos.x, b.plat.top + 0.5, b.pos.z), 0); __sim(3);
      for (let f = 0; f < 900; f++) { const on = pl.standingOn === b.plat, d = Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z); T.face(to.x, to.z);
        if (sail && on && b.pos.y >= w.pos.y + w.h - 0.1 && d > 4 && Math.hypot(b.vel.x, b.vel.z) < 1.5) B.gust(pl, { x: Math.sin(pl.yaw), y: 0, z: Math.cos(pl.yaw) });
        __sim(1, { axes: { moveY: pl.pos.y > to.y + 0.8 && (!sail || d < 5) ? -1 : 0 } }); if (f > 10 && pl.grounded && !on && Math.abs(pl.pos.y - to.y) < 0.6 && d < 3) break; if (!B.bubbles.includes(b) && pl.grounded) break; }
      return Math.abs(pl.pos.y - to.y) < 0.6 && Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z) < 3; };
    o.east = ride(W[0], L[0].pos); G.spells.fireAt(L[0].top.clone(), 1);
    o.west = ride(W[1], L[1].pos, true); G.spells.fireAt(L[1].top.clone(), 1);
    const b0 = B.blow(W[2]); for (let f = 0; f < 200 && B.bubbles.includes(b0); f++) __sim(1); o.kelpPops = !B.bubbles.includes(b0);
    G.spells.fireAt(B.kelp.pos.clone(), 1); o.north = ride(W[2], L[2].pos); G.spells.fireAt(L[2].top.clone(), 1); o.lamps = s.bub.lamps.join('');
    const hh = B.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart20; T.unplain(); return o; });
  check('Bubblemere: a bubble carries you up the sea stack, a bubble sailed by gusts to the islet, kelp pops bubbles until it burns, three pearl lamps, the Bubble Heart', r.found && r.there && r.east && r.west && r.kelpPops && r.north && r.lamps === '111' && r.heart, JSON.stringify(r));
  r = await ev(() => { const G = __G, F = G.folk, B = G.bub, pl = G.player, o = {}, P3 = (x, y, z) => new pl.pos.constructor(x, y, z); G.peace = false; const g = G.guardians.by.bub; g.since = G.time - 30; const h = g.home; T.tp(h.x, h.y + 0.5, h.z + 10); o.woke = g.state === 'fight';
    G.spells.fireAt(g.hitSphere().clone(), 1); o.armour = g.maxHp - g.hp < 0.5;
    for (let k = 0; k < 4 && !g.dead; k++) { for (let f = 0; f < 600 && !(g.phase === 'shut' && g.choke <= 0); f++) { __sim(1); pl.hp = pl.maxHp; }
      const w = g.wells[k % 2]; B.blow(w); for (let f = 0; f < 900 && g.choke <= 0; f++) { __sim(1); pl.hp = pl.maxHp; if (!w.bubble && g.phase === 'shut') B.blow(w); }
      g.pound(g.pos.clone()); __sim(10); G.spells.fireAt(g.hitSphere().clone(), 1); __sim(20); pl.hp = pl.maxHp; }
    o.dead = g.dead; o.owned = !!G.state.guard.bub; G.peace = true;
    for (const c of F.chimes) { const b = B.blow(c.well); for (let f = 0; f < 200 && b.pos.y < c.well.pos.y + c.well.h - 0.05; f++) __sim(1); const away = b.pos.clone().sub(c.at).setY(0).normalize(); pl.teleport(P3(b.pos.x + away.x * 3, c.well.pos.y + 0.5, b.pos.z + away.z * 3), 0); __sim(3);
      T.face(c.at.x, c.at.z); B.gust(pl, { x: Math.sin(pl.yaw), y: 0, z: Math.cos(pl.yaw) }); for (let f = 0; f < 180 && B.bubbles.includes(b); f++) __sim(1); }
    o.coral = !!G.state.folk.talked.coral; for (const w of B.wells.slice(0, 4)) B.blow(w); __sim(5); o.feat = !!G.state.solved['m-bub-feat'] || !!G.missions.done?.('bub', 'feat'); for (let w = 0; w < 600 && G.celeb; w++) __sim(1); return o; });
  check('the Brine Maw: its shell turns blows until it swallows a bubble; Coral\'s three chimes rung by bubbles; four bubbles afloat at once', r.woke && r.armour && r.dead && r.owned && r.coral && r.feat, JSON.stringify(r));
  r = await ev(() => { const G = __G, K = G.bell, B = G.bub, pl = G.player, o = {}, P3 = (x, y, z) => new pl.pos.constructor(x, y, z); G.peace = true; T.plain(); T.tp(pl.pos.x, pl.pos.y + 0.3, pl.pos.z); const [w0, w1, w2] = K.w; // closes Coral's thank-you first: an open dialogue froze the first ride
    const ride = (w, to, sail) => { const b = B.blow(w); pl.teleport(P3(b.pos.x, b.plat.top + 0.5, b.pos.z), 0); __sim(3);
      for (let f = 0; f < 900; f++) { const on = pl.standingOn === b.plat, d = Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z); T.face(to.x, to.z);
        if (sail && on && b.pos.y >= w.pos.y + w.h - 0.1 && d > 4 && Math.hypot(b.vel.x, b.vel.z) < 1.5) B.gust(pl, { x: Math.sin(pl.yaw), y: 0, z: Math.cos(pl.yaw) });
        __sim(1, { axes: { moveY: pl.pos.y > to.y + 0.8 && (!sail || d < 5) ? -1 : 0 } }); if (f > 10 && pl.grounded && !on && Math.abs(pl.pos.y - to.y) < 0.6 && d < 3.2) break; if (!B.bubbles.includes(b) && pl.grounded) break; }
      return Math.abs(pl.pos.y - to.y) < 0.6 && Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z) < 3.2; };
    o.f1 = ride(w0, K.f1); o.f2 = ride(w1, K.f2, true); o.ghost = !K.steps[0].plat.solid;
    const b = B.blow(w2); for (let f = 0; f < 120 && b.pos.y < w2.pos.y + w2.h - 0.05; f++) __sim(1); const dd = K.cradle.clone().sub(b.pos).setY(0).normalize(); pl.teleport(P3(b.pos.x - dd.x * 2.6, K.f2.y + 0.3, b.pos.z - dd.z * 2.6), 0); __sim(3);
    B.gust(pl, { x: dd.x, y: 0, z: dd.z }); for (let f = 0; f < 150 && !K.held; f++) __sim(1); o.held = !!K.held; __sim(20); o.stair = K.steps.every((st) => st.plat.solid);
    T.tp(K.f2.x, K.f2.y + 0.3, K.f2.z); for (const st of [...K.steps, { p: K.T }]) { for (let w = 0; w < 60 && !pl.grounded; w++) __sim(1);
      for (let f = 0; f < 70; f++) { T.face(st.p.x, st.p.z); const d = Math.hypot(pl.pos.x - st.p.x, pl.pos.z - st.p.z); __sim(1, { axes: { moveY: -Math.min(1, Math.max(0, d - 0.3) / 2.2) }, held: f < 10 ? ['jump'] : [], press: f === 1 ? ['jump'] : [] }); if (f > 8 && pl.grounded) break; } }
    o.top = Math.abs(pl.pos.y - K.T.y) < 0.6; for (let i = 0; i < 20; i++) __sim(30); o.guards = K.guards.length; for (const g of K.guards) g.die?.(G); __sim(60); T.tp(K.top.x, K.top.y + 0.3, K.top.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(200); o.done = !!G.state.bell.done; T.unplain();
    const hp = pl.hp; pl.pos.y = -60; __sim(3); o.ward = pl.hp === hp; return o; });
  check('the Diving Bell: a bubble up, a bubble sailed across, a bubble held in the cradle raises the coral stair, the garrison, the Bubble Ward', r.f1 && r.f2 && r.ghost && r.held && r.stair && r.top && r.guards === 6 && r.done && r.ward, JSON.stringify(r));
  // Teeterfall, found by waking Bubblemere: the heavier pan sinks; a counterweighted scale up the mesa, catapults to the islet and back,
  // a catapult to the north ledge and the stone puzzle that carries you to the lamp, the Scale Heart, the Anvil Toad, Quill's scale, the heaviest throw
  r = await ev(() => { const G = __G, s = G.state, V = G.voyage, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee']; G.peace = true; T.plain(); o.found = !!s.wonders.tee;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'tee') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'tee';
    const Te = G.tee, [E, W1, W2, N1, N2, B] = Te.scales, L = Te.lamps, P3 = (x, y, z) => new pl.pos.constructor(x, y, z);
    const cast = (k, to) => { T.face(to.x, to.z); __sim(1); G.spells.cd[k] = 0; G.spells.cast(k); __sim(k === 'tide' ? 50 : 12); };
    const walk = (to, n = 80) => { for (let f = 0; f < n; f++) { T.face(to.x, to.z); const d = Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z); __sim(1, { axes: { moveY: d > 0.5 ? -1 : 0 } }); if (d < 0.6 && pl.grounded) break; } };
    const near = (q, r = 3) => Math.abs(pl.pos.y - q.y) < 0.7 && Math.hypot(pl.pos.x - q.x, pl.pos.z - q.z) < r;
    const cat = (sc, n) => { const nr = sc.pans[sc.rope].g.position, fr = sc.pans[1 - sc.rope].g.position; T.tp(nr.x, nr.y + 0.5, nr.z); __sim(10); cast('terra', fr); for (let k = 0; k < n; k++) cast('tide', fr);
      G.spells.fireAt(nr.clone().add(sc.stake).multiplyScalar(0.5), 1); for (let f = 0; f < 300; f++) { __sim(1); if (f > 10 && pl.grounded) break; } return sc.to ? near(sc.to) : true; };
    // east: stand on the counterweighted pan, fill the other
    const e1 = E.pans[1].g.position; T.tp(e1.x, e1.y + 0.5, e1.z); __sim(10); for (let k = 0; k < 3; k++) cast('tide', E.pans[0].g.position); __sim(200); walk(Te.eTop); o.east = near(Te.eTop); G.spells.fireAt(L[0].top.clone(), 1);
    // west: a light load does not throw; a stone and two splashes throw you to the islet; the islet's catapult throws you back
    { const nr = W1.pans[0].g.position; T.tp(nr.x, nr.y + 0.5, nr.z); __sim(10); cast('tide', W1.pans[1].g.position); G.spells.fireAt(nr.clone().add(W1.stake).multiplyScalar(0.5), 1); __sim(60); o.light = near(nr, 1); __sim(80); o.retied = W1.tied; }
    o.west = cat(W1, 2); G.spells.fireAt(L[1].top.clone(), 1); o.back = cat(W2, 2);
    // north: the catapult to the ledge; gust the stone out of the far pan, a stone into the near one, step on, load the far pan, ride up
    o.ledge = cat(N1, 2); const C = N2.pans[1], D = N2.pans[0], ex = C.g.position.clone().sub(Te.ledge).setY(0).normalize(); T.tp(Te.ledge.x + ex.x * 2.2, Te.ledge.y + 0.3, Te.ledge.z + ex.z * 2.2);
    cast('gale', D.g.position); __sim(120); o.gusted = !N2.stone[0]; cast('terra', C.g.position); __sim(150); walk(C.g.position, 60); o.onC = pl.standingOn === C.plat;
    cast('terra', D.g.position); cast('tide', D.g.position); cast('tide', D.g.position); __sim(200); walk(Te.nTop); o.north = near(Te.nTop); G.spells.fireAt(L[2].top.clone(), 1); o.lamps = s.tee.lamps.join('');
    const hh = Te.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart21;
    // the heart blossom: only the heaviest throw reaches the column, and that is the feat too
    o.blossom = cat(B, 3) && !!s.solved['tee-high']; for (let w = 0; w < 600 && G.celeb; w++) __sim(1); o.feat = !!s.solved['m-tee-feat'] || !!G.missions.done?.('tee', 'feat');
    // Quill: a stone and two splashes balance the sack of four
    const q = G.folk.qsc, q1 = q.pans[1].g.position, q0 = q.pans[0].g.position; T.tp(q.pivot.x - q.side.x * 7, q0.y + 1, q.pivot.z - q.side.z * 7); __sim(20); cast('terra', q1); cast('tide', q1); cast('tide', q1); __sim(300); o.quill = !!s.folk.talked.quill;
    // the Anvil Toad: weigh down the pan it sits on, and it bounces off
    G.peace = false; const g = G.guardians.by.tee; g.since = G.time - 30; T.tp(g.home.x, g.home.y + 0.5, g.home.z + 10); __sim(30); o.woke = g.state === 'fight'; G.spells.fireAt(g.hitSphere().clone(), 1); o.armour = g.maxHp - g.hp < 0.5;
    for (let r = 0; r < 4 && !g.dead; r++) { for (let f = 0; f < 900 && g.phase !== 'sit'; f++) { __sim(1); pl.hp = pl.maxHp; } const k = g.k, qq = g.sc.pans[k].g.position.clone();
      Te.terraAt(Te.aimAt(g.sc, k)); for (let w = 0; w < 3; w++) Te.waterAt(qq.clone().setY(qq.y + 0.5), 1); for (let f = 0; f < 900 && g.phase !== 'lie'; f++) { __sim(1); pl.hp = pl.maxHp; }
      for (let k2 = 0; k2 < 3; k2++) { G.spells.fireAt(g.hitSphere().clone(), 1); __sim(5); } __sim(20); pl.hp = pl.maxHp; }
    o.toad = g.dead && !!s.guard.tee; G.peace = true; T.unplain(); return o; });
  check('Teeterfall: the heavier pan sinks; a scale up the mesa, catapults there and back (a light load does not throw), the stone puzzle to the north lamp, the Scale Heart, the heaviest throw to the blossom, Quill\'s scale, the Anvil Toad', r.found && r.there && r.east && r.light && r.retied && r.west && r.back && r.ledge && r.gusted && r.onC && r.north && r.lamps === '111' && r.heart && r.blossom && r.feat && r.quill && r.woke && r.armour && r.toad, JSON.stringify(r));
  // the Scalehouse, Teeterfall's dungeon: boil the drip scale dry, stone into the near pan, step on, load the far pan, ride up to the table; the table catapult throws you to the top
  r = await ev(async () => { const G = __G, K = G.scalehouse, Te = G.tee, pl = G.player, o = {}; G.peace = true; T.plain();
    const cast = (k, to) => { T.face(to.x, to.z); __sim(1); G.spells.cd[k] = 0; G.spells.cast(k); __sim(k === 'tide' ? 50 : 12); };
    const walk = (to, n = 80) => { for (let f = 0; f < n; f++) { T.face(to.x, to.z); const d = Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z); __sim(1, { axes: { moveY: d > 0.5 ? -1 : 0 } }); if (d < 0.6 && pl.grounded) break; } };
    const D = K.drop.pans[0], C = K.drop.pans[1], st = C.at.clone().addScaledVector(K.dir, 4); T.tp(st.x, K.y0 + 0.5, st.z); __sim(40); o.seen = !!G.state.scalehouse.seen; o.high = C.plat.top - K.y0 > 7;
    G.spells.fireAt(D.g.position.clone().setY(D.g.position.y + 0.3), 1); __sim(5); o.boiled = K.drop.water[0] === 0; cast('terra', C.g.position); __sim(60); walk(C.g.position); o.onC = pl.standingOn === C.plat;
    cast('terra', D.g.position); cast('tide', D.g.position); __sim(150); o.up = pl.pos.y - K.y0 > 7; walk(K.f1, 120); o.table = Math.abs(pl.pos.y - K.f1.y) < 0.3;
    const sc = K.cat, nr = sc.pans[0].g.position, fr = sc.pans[1].g.position; T.tp(nr.x, nr.y + 0.5, nr.z); __sim(10); cast('terra', fr); for (let k = 0; k < 3; k++) cast('tide', fr);
    G.spells.fireAt(nr.clone().add(sc.stake).multiplyScalar(0.5), 1); for (let k = 0; k < 300; k++) { __sim(1); if (k > 10 && pl.grounded) break; } for (let w = 0; w < 600 && G.celeb; w++) __sim(1);
    o.top = Math.abs(pl.pos.y - K.T.y) < 0.5 && Math.hypot(pl.pos.x - K.T.x, pl.pos.z - K.T.z) < 4; __sim(30); o.guards = K.guards.length === 6; for (const g of K.guards) g.dead = true; __sim(10);
    const c = K.chest.position; T.tp(c.x + 1.5, c.y + 0.5, c.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(30); await new Promise((res) => setTimeout(res, 80)); __sim(5); for (let w = 0; w < 900 && G.celeb; w++) __sim(1);
    o.done = !!G.state.scalehouse.done && !!G.sash; const sh = G.missions.shards['tee-scalehouse']; o.shard = !!G.state.solved['m-' + sh.id]; T.unplain(); return o; });
  check('the Scalehouse: boil the drip scale, weigh it down, ride up; the table catapult to the top; the garrison, the Tumbler\'s Sash and a shard', r.seen && r.high && r.boiled && r.onC && r.up && r.table && r.top && r.guards && r.done && r.shard, JSON.stringify(r));
  // Tumbledown, found by waking Teeterfall: boulders roll downhill and ring gongs. East: burn the gate, ride the boulder down when its chock burns (the feat);
  // north: mud stops a runaway boulder, a gust bowls it on into the gong; west: bowl boulders into three rope nets, the last across them to the islet gong.
  // Then the heart, the summit boulder through the hut door (the blossom), Tobin's strike, and the Rumbleback stopped by mud and a pillar
  r = await ev(async () => { const G = __G, s = G.state, V = G.voyage, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll']; G.peace = true; T.plain(); o.found = !!s.wonders.roll;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'roll') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'roll';
    const R = G.roll, P3 = (x, y, z) => new pl.pos.constructor(x, y, z), settle = (bs, n = 500) => { for (let f = 0; f < n; f++) { __sim(1); if (f > 30 && bs.every((b) => b.state !== 'rest' || Math.hypot(b.vel.x, b.vel.z) < 0.05)) break; } };
    const shove = (b, to) => { const dx = to.x - b.pos.x, dz = to.z - b.pos.z, d = Math.hypot(dx, dz); T.tp(b.pos.x - dx / d * 3.6, b.pos.y, b.pos.z - dz / d * 3.6); __sim(8); T.face(to.x, to.z); __sim(1); G.spells.cd.gale = 0; G.spells.cast('gale'); };
    // east: ride it in
    for (const gt of R.gates) G.spells.fireAt(gt.top.clone(), 1); __sim(20); const E = R.east; T.tp(E.pos.x, E.pos.y + 1.6, E.pos.z); __sim(20); o.onB = pl.standingOn === E.plat;
    G.spells.fireAt(E.chock.pos.clone(), 1); for (let f = 0; f < 500 && !s.roll.gongs[0]; f++) __sim(1); o.east = !!s.roll.gongs[0]; for (let w = 0; w < 900 && G.celeb; w++) __sim(1); __sim(5); await new Promise((res) => setTimeout(res, 80)); __sim(5); o.feat = !!s.solved['m-roll-feat'];
    // north: mud on the flats, then a gust
    { const N = R.north, C = R.heart.pos, gN = R.gongs[2], mp = P3(N.cradle.x, 0, C.z - 29 * 1.6); mp.y = R.snap(mp.clone().setY(30)).y; T.tp(mp.x + 4, mp.y + 1, mp.z + 3); __sim(10); R.mud(mp.x, mp.z); R.mud(mp.x, mp.z - 3);
      G.spells.fireAt(N.chock.pos.clone(), 1); settle([N], 420); o.mud = R.inMud(N.pos); shove(N, gN.pos); for (let f = 0; f < 360 && !s.roll.gongs[2]; f++) __sim(1); o.north = !!s.roll.gongs[2]; for (let w = 0; w < 900 && G.celeb; w++) __sim(1); }
    // west: three nets, then the islet gong
    for (let t = 0; t < 8 && !s.roll.gongs[1]; t++) { const net = R.nets.find((n) => !n.b), to = net ? net.pos : R.gongs[1].pos, cand = R.west.filter((b) => b.state === 'rest'); if (!cand.length) { __sim(200); continue; }
      cand.sort((a, b) => Math.hypot(a.pos.x - to.x, a.pos.z - to.z) - Math.hypot(b.pos.x - to.x, b.pos.z - to.z)); shove(cand[0], to); settle(R.west); }
    o.nets = s.roll.nets.join(''); o.west = !!s.roll.gongs[1]; for (let w = 0; w < 900 && G.celeb; w++) __sim(1);
    const hh = R.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart22;
    // the hut: bowl the summit boulder through its door
    { const b = R.summit, H = R.hutAt; for (let k = 0; k < 3 && !R.door.broken; k++) { if (k) settle([b], 600); shove(b, H); for (let f = 0; f < 300 && !R.door.broken; f++) __sim(1); } /* something may stand in its way: bowl it again */ o.door = R.door.broken; __sim(60); T.tp(H.x, H.y + 1, H.z - 4); __sim(10); T.face(H.x, H.z);
      for (let f = 0; f < 150 && !G.quests.blossoms['roll-hut'].taken; f++) __sim(1, { axes: { moveY: -1 } }); o.blossom = !!G.quests.blossoms['roll-hut'].taken; for (let w = 0; w < 600 && G.celeb; w++) __sim(1); }
    // Tobin: all six pins in one roll
    { const L = G.folk.lane; shove(L.b, L.end); for (let f = 0; f < 300 && !s.folk.talked.tobin; f++) __sim(1); o.tobin = !!s.folk.talked.tobin && L.pins.every((q) => !q.up); for (let f = 0; f < 200; f++) __sim(1, { press: f % 20 === 0 ? ['confirm'] : [] }); }
    // the Rumbleback: mud in its path, then a pillar
    G.peace = false; const g = G.guardians.by.roll; g.since = G.time - 30; T.tp(g.home.x, g.home.y + 0.5, g.home.z + 10); __sim(30); o.woke = g.state === 'fight'; G.spells.fireAt(g.hitSphere().clone(), 1); o.armour = g.maxHp - g.hp < 0.5;
    const how = []; for (let r2 = 0; r2 < 4 && !g.dead; r2++) { for (let f = 0; f < 600 && g.phase !== 'roll'; f++) { __sim(1); pl.hp = pl.maxHp; } __sim(10);
      if (r2 % 2 === 0) R.mud(g.pos.x + g.vel.x * 0.4, g.pos.z + g.vel.z * 0.4); else { const t = g.pos.clone().addScaledVector(g.vel, 0.35); G.spells.raisePillar(t.x, g.pos.y, t.z, 4.7, 1.75, 11); }
      for (let f = 0; f < 120 && g.phase !== 'dazed'; f++) { __sim(1); pl.hp = pl.maxHp; } how.push(g.phase); for (let k = 0; k < 3; k++) { G.spells.fireAt(g.hitSphere().clone(), 1); __sim(5); } pl.hp = pl.maxHp; }
    o.how = how.join(','); o.rumble = g.dead && !!s.guard.roll; o.charm = !!G.charms.on('tumble') || (s.charms || []).includes('tumble'); G.peace = true; T.unplain(); return o; });
  check('Tumbledown: a boulder ridden into the east gong (the feat), mud stops the north boulder and a gust bowls it in, three nets and the islet gong, the Roll Heart, the hut door broken for the blossom, Tobin\'s strike, the Rumbleback', r.found && r.there && r.onB && r.east && r.feat && r.mud && r.north && r.nets === '111' && r.west && r.heart && r.door && r.blossom && r.tobin && r.woke && r.armour && r.rumble, JSON.stringify(r));
  // the Rumble Mill, Tumbledown's dungeon: mud and a gust send the chute boulder into the gong (the portcullis rises); mud at the foot of the
  // second chute piles the stream up to climb over; mud under the overhang stops the floor's boulder there, a step up to the top
  r = await ev(async () => { const G = __G, M = G.mill, R = G.roll, pl = G.player, o = {}; G.peace = true; T.plain();
    const walk = (to, n = 120) => { for (let f = 0; f < n; f++) { T.face(to.x, to.z); const d = Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z); __sim(1, { axes: { moveY: d > 0.5 ? -1 : 0 } }); if (d < 0.6 && pl.grounded) break; } };
    const shove = (b, to) => { const dx = to.x - b.pos.x, dz = to.z - b.pos.z, d = Math.hypot(dx, dz); T.tp(b.pos.x - dx / d * 3.6, b.pos.y, b.pos.z - dz / d * 3.6); T.face(to.x, to.z); __sim(1); G.spells.cd.gale = 0; G.spells.cast('gale'); };
    const settle = (b, n = 300) => { for (let f = 0; f < n; f++) { __sim(1); if (f > 30 && Math.hypot(b.vel.x, b.vel.z) < 0.05) break; } };
    T.tp(M.B1.x - M.dir.x * 3, M.y0 + 1, M.B1.z - M.dir.z * 3 + 4); o.seen = !!G.state.mill.seen; o.shut = !G.state.mill.gate;
    const u1 = M.dir.clone().negate(), mp = M.B1.clone().addScaledVector(u1, 2.5); R.mud(mp.x, mp.z, M.y0 + 2); G.spells.fireAt(M.first.chock.pos.clone(), 1); settle(M.first); o.mud = R.inMud(M.first.pos);
    shove(M.first, M.gong.pos); for (let f = 0; f < 200 && !G.state.mill.gate; f++) __sim(1); o.gate = !!G.state.mill.gate; __sim(100);
    T.tp(M.B1.x, M.y0 + 1, M.B1.z); walk(M.f1, 200); o.f1 = Math.abs(pl.pos.y - M.f1.y) < 0.3;
    const u2 = M.u2, foot = M.B2.clone().addScaledVector(u2, 0.5), sd = new pl.pos.constructor(-u2.z, 0, u2.x); T.tp(M.B2.x + sd.x * 3.2 + u2.x * 1.5, M.f1.y + 0.5, M.B2.z + sd.z * 3.2 + u2.z * 1.5); R.mud(foot.x, foot.z, M.f1.y + 2); __sim(420);
    o.pile = M.stream.filter((b) => b.state === 'rest' && R.inMud(b.pos)).length; T.tp(M.B2.x + u2.x * 1.8, M.f1.y + 0.5, M.B2.z + u2.z * 1.8);
    for (let f = 0; f < 300; f++) { T.face(M.A2.x, M.A2.z); __sim(1, { axes: { moveY: -1 }, press: f % 14 === 2 ? ['jump'] : [] }); pl.hp = pl.maxHp; if (pl.pos.y > M.f2.y - 0.3 && pl.grounded) break; } o.f2 = Math.abs(pl.pos.y - M.f2.y) < 0.3;
    const L = M.lens, b3 = M.last; R.mud(L.x, L.z, M.f2.y + 2); shove(b3, L); settle(b3, 200); o.step = Math.hypot(b3.pos.x - L.x, b3.pos.z - L.z) < 3.5; // stopped under the overhang (onStep below is what counts)
    const back = b3.pos.clone().addScaledVector(M.dirT, -2.6); T.tp(back.x, M.f2.y + 0.5, back.z); T.face(b3.pos.x, b3.pos.z); __sim(1, { press: ['jump'], held: ['jump'] });
    for (let f = 0; f < 90; f++) { __sim(1, { axes: { moveY: Math.hypot(pl.pos.x - b3.pos.x, pl.pos.z - b3.pos.z) > 0.4 ? -1 : 0 }, held: f < 30 ? ['jump'] : [] }); if (pl.standingOn === b3.plat) break; }
    const ctr = b3.pos.clone().addScaledVector(M.dirT, 0.8); for (let f = 0; f < 30; f++) { T.face(ctr.x, ctr.z); __sim(1, { axes: { moveY: Math.hypot(pl.pos.x - ctr.x, pl.pos.z - ctr.z) > 0.3 ? -1 : 0 } }); } o.onStep = pl.standingOn === b3.plat;
    T.face(M.T.x, M.T.z); __sim(1, { press: ['jump'], held: ['jump'] }); for (let f = 0; f < 60; f++) { __sim(1, { axes: { moveY: -0.5 }, held: ['jump'] }); if (f > 10 && pl.grounded) break; } o.top = Math.abs(pl.pos.y - M.T.y) < 0.3;
    __sim(30); o.guards = M.guards.length === 6; for (const g of M.guards) g.dead = true; __sim(10);
    const c = M.chest.position; T.tp(c.x + 1.5, c.y + 0.5, c.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(30); await new Promise((res) => setTimeout(res, 80)); __sim(5); for (let w = 0; w < 900 && G.celeb; w++) __sim(1);
    o.done = !!G.state.mill.done && G.dodgeMul > 1.3; const sh = G.missions.shards['roll-mill']; o.shard = !!G.state.solved['m-' + sh.id]; T.unplain(); return o; });
  check('the Rumble Mill: mud and a gust ring the gong, the portcullis rises; mud piles the stream up to climb; a boulder stopped under the overhang is the step to the top; the garrison, the Millstone Greaves', r.seen && r.shut && r.mud && r.gate && r.f1 && r.pile >= 1 && r.f2 && r.step && r.onStep && r.top && r.guards && r.done && r.shard, JSON.stringify(r));
  // Ringwold, found by waking Tumbledown: what goes in at a ring's open face comes out of its twin's. East: two gusts turn the pen ring to face the
  // doorway, through it to the beacon pillar; north: ember at the court wall stops, ember in at the eye lights the brazier inside; west: through the
  // ring to the islet, a gust from the foot of the spire does nothing, a gust in at the eye spins the wheel on top; back again; the heart; Terra
  // raises the sunk ring, through it to the needle and the blossom; the endless lane (the feat); Wenna's lilies watered through her eye ring
  r = await ev(async () => { const G = __G, s = G.state, V = G.voyage, R = G.ring, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll', 'ring']; G.peace = true; T.plain(); o.found = !!s.wonders.ring;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'ring') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'ring';
    const walk = (to, n, stop) => { for (let f = 0; f < n; f++) { T.face(to.x, to.z); __sim(1, { axes: { moveY: -1 } }); if (stop && stop()) return true; } return false; }, cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); };
    const A0 = R.penRing; T.tp(A0.base.x - 8, A0.base.y + 1, A0.base.z); __sim(10); for (let k = 0; k < 2; k++) { T.face(A0.base.x, A0.base.z); R.gust(pl, pl.facing().clone()); __sim(50); } o.turned = Math.abs(A0.yaw + Math.PI / 2) < 0.05;
    o.up = walk(A0.base, 300, () => pl.pos.y > A0.base.y + 8); __sim(60); o.east = !!s.ring.lamps[0];
    const N = R.courtC; T.tp(N.x - 12, N.y + 1, N.z); __sim(10); T.face(N.x, N.z); cast('ember'); __sim(60); o.wall = !s.ring.lamps[1];
    const E = R.northEye; T.tp(E.c.x + E.n.x * 9, E.base.y + 1, E.c.z + E.n.z * 9); __sim(10); T.face(E.c.x, E.c.z); cast('ember'); __sim(80); o.north = !!s.ring.lamps[1];
    const W = R.westRing; T.tp(W.c.x + W.n.x * 5, W.base.y + 1, W.c.z + W.n.z * 5); __sim(10); o.islet = walk(W.base, 200, () => pl.pos.x < W.base.x - 20); __sim(30);
    const sp = R.spireTop; T.tp(sp.x + 3, R.wIslet.y + 1, sp.z); __sim(10); T.face(sp.x, sp.z); R.gust(pl, pl.facing().clone()); __sim(10); o.low = !s.ring.lamps[2];
    const IE = R.isleEye; T.tp(IE.c.x + IE.n.x * 5, IE.base.y + 1, IE.c.z + IE.n.z * 5); __sim(10); T.face(IE.c.x, IE.c.z); cast('gale'); __sim(30); o.west = !!s.ring.lamps[2];
    const IR = R.isleRing; T.tp(IR.c.x + IR.n.x * 5, IR.base.y + 1, IR.c.z + IR.n.z * 5); __sim(10); o.back = walk(IR.base, 200, () => pl.pos.x > IR.base.x + 20); o.lamps = s.ring.lamps.join('');
    const hh = R.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart23;
    const SR = R.sunk; T.tp(SR.base.x + SR.n.x * 5, SR.base.y + 1, SR.base.z + SR.n.z * 5); __sim(10); T.face(SR.base.x, SR.base.z); cast('terra'); __sim(120); o.raised = SR.sunk === 0;
    o.needle = walk(SR.base, 300, () => pl.pos.y > SR.base.y + 10); const bl = G.quests.blossoms['ring-needle']; __sim(30); walk(bl.pos, 120, () => bl.taken); o.blossom = bl.taken;
    const LA = R.laneA; T.tp(LA.c.x + LA.n.x * 4, LA.base.y + 1, LA.c.z + LA.n.z * 4); __sim(10); T.face(LA.c.x, LA.c.z); for (let f = 0; f < 600 && R.looped === undefined; f++) __sim(1, { axes: { moveY: -1 } }); o.looped = R.looped !== undefined; __sim(400); o.feat = !!s.solved['m-ring-feat'];
    const LE = G.folk.lilyEye; T.tp(LE.c.x + LE.n.x * 7, LE.base.y + 1, LE.c.z + LE.n.z * 7); __sim(10); for (let k = 0; k < 3; k++) { T.face(LE.c.x, LE.c.z); cast('tide'); __sim(90); } o.wenna = !!s.folk.talked.wenna;
    T.unplain(); return o; });
  check('Ringwold: two gusts turn the pen ring to face you and it takes you up the pillar, ember through an eye into the sealed court, a ring to the islet and a gust through an eye up the spire, the Ring Heart, Terra raises the sunk ring to the needle blossom, the endless lane, Wenna\'s lilies', r.found && r.there && r.turned && r.up && r.east && r.wall && r.north && r.islet && r.low && r.west && r.back && r.lamps === '111' && r.heart && r.raised && r.needle && r.blossom && r.looped && r.feat && r.wenna, JSON.stringify(r));
  r = await ev(() => { const G = __G, R = G.ring, pl = G.player, s = G.state, o = {}; G.peace = false; const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, g = G.guardians.by.ring, H0 = R.arenaC; g.since = G.time - 30; T.tp(H0.x + 9, H0.y + 1, H0.z + 3); __sim(5); o.woke = g.state === 'fight';
    __sim(60); const f = g.facing().clone(), hp0 = g.hp; G.spells.fireAt(new pl.pos.constructor(g.pos.x + f.x * 1.8, g.pos.y + 2.4, g.pos.z + f.z * 1.8), 0.5, 1); o.front = hp0 - g.hp < 0.5;
    for (let k = 0; k < 30 && !g.dead; k++) { const e = R.arena[(k % 4) * 2]; T.tp(e.c.x + e.n.x * 4, e.base.y + 1, e.c.z + e.n.z * 4); for (let w = 0; w < 400 && !(g.phase === 'watch' && Math.hypot(g.pos.x - H0.x, g.pos.z - H0.z) < 2.2); w++) { __sim(1); pl.hp = pl.maxHp; } __sim(70); pl.hp = pl.maxHp; T.face(e.c.x, e.c.z); cast('ember'); __sim(50); pl.hp = pl.maxHp; }
    o.dead = g.dead; o.charm = !!s.guard.ring; G.peace = true; return o; });
  check('the Ringhorn turns blows from the front; ember sent in at an eye ring comes out behind it', r.woke && r.front && r.dead && r.charm, JSON.stringify(r));
  // the Gyre east of Ringwold: the plank stops ember, ember in at the eye burns the rope behind it and the bridge falls; through the ring before
  // its twin is turned and you walk off the second floor; two gusts in at the little eye turn it; the chimney's hot air up to the ring out in the air
  r = await ev(() => { const G = __G, Y = G.gyre, pl = G.player, s = G.state, o = {}, y0 = Y.y0; G.peace = true; T.plain(); const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); };
    const walk = (to, n, stop) => { for (let f = 0; f < n; f++) { T.face(to.x, to.z); __sim(1, { axes: { moveY: -1 } }); if (stop && stop()) return true; } return false; };
    T.tp(Y.foot.x - Y.side.x * 3, Y.foot.y + 1, Y.foot.z - Y.side.z * 3); T.face(Y.hinge.x, Y.hinge.z); cast('ember'); __sim(60); o.plank = !s.gyre.bridge;
    const E = Y.e1; T.tp(E.c.x + E.n.x * 7, E.base.y + 1, E.c.z + E.n.z * 7); T.face(E.c.x, E.c.z); cast('ember'); __sim(120); o.bridge = !!s.gyre.bridge;
    T.tp(Y.foot.x - Y.dir.x * 2, Y.foot.y + 1, Y.foot.z - Y.dir.z * 2); o.ramp = walk(Y.hinge, 300, () => pl.pos.y > y0 + 5.5 && pl.grounded);
    walk(Y.f1, 60, () => Math.hypot(pl.pos.x - Y.f1.x, pl.pos.z - Y.f1.z) < 1.5); walk(Y.r1.base, 200, () => pl.pos.y > y0 + 8); for (let f = 0; f < 120 && pl.pos.y > y0 + 1; f++) __sim(1); o.off = pl.pos.y < y0 + 2;
    const E2 = Y.e2; for (let k = 0; k < 2; k++) { T.tp(E2.c.x + E2.n.x * 3.5, Y.f1.y + 0.5, E2.c.z + E2.n.z * 3.5); __sim(5); T.face(E2.c.x, E2.c.z); cast('gale'); __sim(60); } o.turns = s.ring.turns[Y.r1b.i] === 2;
    T.tp(Y.f1.x, Y.f1.y + 1, Y.f1.z); o.f2 = walk(Y.r1.base, 200, () => Math.hypot(pl.pos.x - Y.f2.x, pl.pos.z - Y.f2.z) < 5 && pl.pos.y > y0 + 11); __sim(30);
    T.face(Y.chim.x, Y.chim.z); cast('ember'); __sim(90); o.bowl = !!s.gyre.bowl;
    const w = Y.w, tgt = Y.r3.c; T.tp(Y.f2.x + w.x * 3.5, Y.f2.y + 0.5, Y.f2.z + w.z * 3.5); __sim(10); for (let f = 0; f < 20; f++) { T.face(Y.chim.x, Y.chim.z); __sim(1, { axes: { moveY: -1 }, held: ['jump'], press: f === 0 ? ['jump'] : [] }); }
    let top = false; for (let f = 0; f < 400 && !top; f++) { const up = pl.pos.y > Y.colP.y + 0.9, near = Math.hypot(pl.pos.x - Y.chim.x, pl.pos.z - Y.chim.z); T.face(tgt.x, tgt.z); __sim(1, { axes: { moveY: up || near > 1.8 ? -1 : 0 }, held: ['jump'] }); if (Math.hypot(pl.pos.x - Y.T.x, pl.pos.z - Y.T.z) < 6 && pl.pos.y > y0 + 16) top = true; } o.top = top;
    for (let i = 0; i < 10; i++) __sim(30); o.guards = Y.guards.length; for (const g of Y.guards) g.die(G); __sim(60); const ch = Y.chest.position; T.tp(ch.x + 1.8, ch.y + 0.5, ch.z); __sim(1, { press: ['interact'] }); __sim(200);
    o.done = !!s.gyre.done; o.band = pl.airJumps === (pl.canDouble ? 2 : 1); T.unplain(); o.after = pl.airJumps >= 1; o.seen = !!s.gyre.seen; return o; });
  check('the Gyre: the bridge stops ember, ember through an eye burns its rope; a ring whose twin faces off the edge; gusts through an eye turn it; hot air up to a ring in the air; the garrison, the Gyre Band', r.seen && r.plank && r.bridge && r.ramp && r.off && r.turns && r.f2 && r.bowl && r.top && r.guards === 6 && r.done && r.band && r.after, JSON.stringify(r));
  // Yearwood: every spell is a season (ember summer, tide spring, gale autumn, terra winter), cast at a season stone; the season rolls out from the stone.
  // North: across the frozen river, summer dries the pond, the lamp at its bottom. East: winter freezes the falls into ledges up the mesa. West: summer
  // grows sunflowers up the wall, autumn's wind carries a glide to the islet and back. The oak's hollow over an autumn leaf pile; the Year Heart.
  r = await ev(async () => { const G = __G, s = G.state, V = G.voyage, Y = G.year, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll', 'ring', 'year']; G.peace = true; o.found = !!s.wonders.year;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'year') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'year'; T.plain();
    const P3 = pl.pos.constructor, isl = Y.isl, W = (lx, lz) => new P3(isl.cx + lx * isl.S, 0, isl.cz + lz * isl.S), cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); };
    const walk = (to, n, stop) => { for (let f = 0; f < n; f++) { T.face(to.x, to.z); __sim(1, { axes: { moveY: -1 } }); if (stop && stop()) return true; if (Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z) < 0.6) return true; } return false; };
    const hop = (x, z) => { const p = pl.pos; __cam.yaw = Math.atan2(x - p.x, z - p.z) - Math.PI; __sim(1, { press: ['jump'], held: ['jump'], axes: { moveY: -1 } }); for (let i = 0; i < 80; i++) { const q = pl.pos, d = Math.hypot(x - q.x, z - q.z); __cam.yaw = Math.atan2(x - q.x, z - q.z) - Math.PI; __sim(1, { held: ['jump'], axes: { moveY: d > 0.35 ? -Math.min(1, d) : 0 } }); if (pl.grounded && i > 8) break; } __sim(4); };
    const glide = (to, at) => { T.face(to.x, to.z); __sim(1, { press: ['jump'], held: ['jump'], axes: { moveY: -1 } }); for (let f = 0; f < 900; f++) { T.face(to.x, to.z); __sim(1, { held: ['jump'], axes: { moveY: -1 } }); if (pl.grounded) return at(); if (pl.pos.y < -20) return false; } return false; };
    o.winter = s.year.season === 'winter';
    // north: over the frozen river, ember at the pond stone brings summer, the pond dries, the lamp at the bottom
    let a = W(10, -2); T.tp(a.x, 14, a.z); walk(W(10, -18), 400); o.crossed = (pl.pos.z - isl.cz) / isl.S < -15;
    const st1 = Y.stones[1]; T.face(st1.c.x, st1.c.z); cast('ember'); __sim(240); o.summer = s.year.season === 'summer';
    const L0 = Y.lamps[0]; walk(new P3(L0.pos.x + 4, 0, L0.pos.z), 500); T.face(L0.pos.x, L0.pos.z); cast('ember'); __sim(60); o.north = !!s.year.lamps[0];
    walk(W(4, -16), 500); o.out = pl.pos.y > isl.cy + 1.5;
    // east: winter freezes the falls; five ice ledges up the mesa; ember at the stone on top for summer, then the lamp
    walk(st1.pos.clone().add(new P3(-3, 0, 3)), 300); T.face(st1.c.x, st1.c.z); cast('terra'); __sim(300); o.frozen = s.year.season === 'winter' && Y.falls.fk > 0.9;
    a = W(13, -10); T.tp(a.x, 14, a.z); __sim(30); walk(new P3(Y.ledges[0].pf.x - 2.2, 0, Y.ledges[0].pf.z), 60); for (const L of Y.ledges) hop(L.pf.x, L.pf.z);
    const st2 = Y.stones[2]; hop(st2.pos.x - 3, st2.pos.z + 2); o.mesa = pl.pos.y > st2.pos.y - 0.6;
    walk(st2.pos.clone().add(new P3(-2.5, 0, 2.5)), 200); T.face(st2.c.x, st2.c.z); cast('ember'); __sim(200);
    const L1 = Y.lamps[1]; walk(new P3(L1.pos.x - 4, 0, L1.pos.z), 300); T.face(L1.pos.x, L1.pos.z); cast('ember'); __sim(60); o.east = !!s.year.lamps[1];
    // west: summer's sunflowers up the wall, autumn wind to the islet, its lamp, its stone's wind home
    const F = Y.flowers; a = W(-12, 6); T.tp(a.x, 14, a.z); walk(new P3(F[0].pf.x + 3, 0, F[0].pf.z + 1), 200); for (const f of F) hop(f.pf.x, f.pf.z);
    const st3 = Y.stones[3]; hop(st3.pos.x + 3, st3.pos.z); o.wall = pl.pos.y > st3.pos.y - 0.6;
    const isW = Y.wIslet, onW = () => Math.hypot(pl.pos.x - isW.x, pl.pos.z - isW.z) < 12 && pl.pos.y > isW.y - 3; T.tp(st3.pos.x - 6, st3.pos.y + 1, st3.pos.z); o.still = !glide(isW, onW);
    T.tp(st3.pos.x + 3, st3.pos.y + 1, st3.pos.z); T.face(st3.c.x, st3.c.z); cast('gale'); __sim(60); o.autumn = s.year.season === 'autumn';
    T.tp(st3.pos.x - 6, st3.pos.y + 1, st3.pos.z); o.islet = glide(isW, onW);
    const L2 = Y.lamps[2]; walk(new P3(L2.pos.x + 3.5, 0, L2.pos.z), 200); T.face(L2.pos.x, L2.pos.z); cast('ember'); __sim(60); o.west = !!s.year.lamps[2];
    const st4 = Y.stones[4]; walk(st4.pos.clone().add(new P3(-3, 0, 0)), 200); T.face(st4.c.x, st4.c.z); cast('gale'); __sim(60);
    walk(new P3(isW.x + 9, 0, isW.z), 200); o.back = glide(W(-30, 0), () => Math.hypot(pl.pos.x - isl.cx, pl.pos.z - isl.cz) < isl.R * isl.S);
    const hh = Y.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart24;
    // the old oak: autumn piles leaves under it, the pile bounces you up into the hollow
    const st0 = Y.stones[0]; T.tp(st0.pos.x + 3, st0.pos.y + 1, st0.pos.z + 4); T.face(st0.c.x, st0.c.z); cast('gale'); __sim(300);
    const pf = Y.pile.pf, O = Y.oakC; T.tp(pf.x + 3, O.y + 1, pf.z + 3); walk(new P3(pf.x, 0, pf.z), 120, () => !pl.grounded && pl.vel.y > 5);
    for (let f = 0; f < 150; f++) { T.face(O.x, O.z); const d = Math.hypot(O.x - pl.pos.x, O.z - pl.pos.z); __sim(1, { axes: { moveY: -Math.min(1, d * 0.8) } }); if (pl.grounded && f > 10) break; } __sim(60); o.oak = !!s.blossoms['year-oak'];
    // Aldo's tree: spring, summer, autumn in turn; the feat: all four seasons within fifteen seconds
    T.tp(st0.pos.x + 3, st0.pos.y + 1, st0.pos.z + 4); const at = (k) => { T.face(st0.c.x, st0.c.z); cast(k); __sim(60); }; at('tide'); at('ember'); at('gale'); __sim(150); o.aldo = !!s.folk.talked.aldo;
    T.tp(st0.pos.x + 3, st0.pos.y + 1, st0.pos.z + 4); at('terra'); at('tide'); at('ember'); at('gale'); __sim(200); o.feat = !!s.solved['m-year-feat'];
    T.unplain(); return o; });
  check('Yearwood: spells are seasons; over the frozen river and summer dries the pond; winter freezes the falls into ledges; summer grows sunflowers up the wall and autumn wind carries you to the islet and back; the Year Heart; the oak over the leaf pile; Aldo\'s year; all four seasons', r.found && r.there && r.winter && r.crossed && r.summer && r.north && r.out && r.frozen && r.mesa && r.east && r.wall && r.still && r.autumn && r.islet && r.west && r.back && r.heart && r.oak && r.aldo && r.feat, JSON.stringify(r));
  await ev(() => { const Y = __G.year; Y.setSeason('autumn', Y.stones[0]); __sim(300); const p = Y.stones[0].pos; __G.camView = { pos: p.clone().add(new p.constructor(30, 26, 30)), at: p.clone().add(new p.constructor(-10, 0, -10)) }; __sim(30); }); await shot('year-autumn');
  await ev(() => { __G.camView = null; __sim(5); });
  r = await ev(() => { const G = __G, Y = G.year, pl = G.player, s = G.state, o = {}; G.peace = false; const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, g = G.guardians.by.year;
    g.since = G.time - 30; T.tp(g.home.x + 8, g.home.y + 1, g.home.z + 4); __sim(10); o.woke = g.state === 'fight'; o.winter = s.year.season === 'winter';
    const hp0 = g.hp; T.face(g.pos.x, g.pos.z); cast('ember'); __sim(40); o.armour = hp0 - g.hp < 0.5;
    const st5 = Y.stones[5]; for (let k = 0; k < 12 && !g.dead; k++) { T.tp(st5.pos.x - 3, st5.pos.y + 1, st5.pos.z - 3); pl.hp = pl.maxHp; T.face(st5.c.x, st5.c.z); cast('ember'); __sim(90);
      for (let j = 0; j < 4 && !g.dead && s.year.season === 'summer'; j++) { const q = g.pos; T.tp(q.x + 6, q.y + 1, q.z + 3); pl.hp = pl.maxHp; T.face(q.x, q.z); cast('ember'); __sim(50); } }
    o.dead = g.dead; o.charm = !!s.guard.year; G.peace = true; return o; });
  check('the Frostbark: frost bark turns blows until summer, fire burns it, it roars the winter back', r.woke && r.winter && r.armour && r.dead && r.charm, JSON.stringify(r));
  // the Almanac east of Yearwood: thorns only burn when fire catches; summer sunflowers up; a dry fall freezes into nothing, spring fills its
  // cistern and winter freezes it into ledges; autumn at the second floor's stone: the leaf pile throws you up and its wind carries you to the top
  r = await ev(() => { const G = __G, A = G.alm, Y = G.year, pl = G.player, s = G.state, o = {}; G.peace = true; T.plain(); const P3 = pl.pos.constructor, cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); };
    const walk = (to, n) => { for (let f = 0; f < n; f++) { T.face(to.x, to.z); __sim(1, { axes: { moveY: -1 } }); if (Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z) < 0.6) return true; } return false; };
    const hop = (x, z) => { const p = pl.pos; __cam.yaw = Math.atan2(x - p.x, z - p.z) - Math.PI; __sim(1, { press: ['jump'], held: ['jump'], axes: { moveY: -1 } }); for (let i = 0; i < 80; i++) { const q = pl.pos, d = Math.hypot(x - q.x, z - q.z); __cam.yaw = Math.atan2(x - q.x, z - q.z) - Math.PI; __sim(1, { held: ['jump'], axes: { moveY: d > 0.35 ? -Math.min(1, d) : 0 } }); if (pl.grounded && i > 8) break; } __sim(4); };
    Y.setSeason('winter', Y.stones[0], true); s.alm.full = 0; A.fill = 0; const e = A.C.clone().addScaledVector(A.dir, -21); T.tp(e.x, A.y0 + 1, e.z); __sim(30);
    const s0 = Y.stones[A.st0], s1 = Y.stones[A.st1], s2 = Y.stones[A.st2], F = A.flowers, f1 = A.f1, f2 = A.f2, Tp = A.T, pf = A.pile.pf, nearF = new P3(F[0].pos.x - A.dir.x * 6, 0, F[0].pos.z - A.dir.z * 6);
    walk(nearF, 400); T.face(F[0].pos.x, F[0].pos.z); cast('ember'); __sim(60); o.cold = !s.alm.thorns;
    walk(s0.pos.clone().addScaledVector(A.dir, -3), 300); T.face(s0.c.x, s0.c.z); cast('ember'); __sim(200);
    walk(nearF, 300); T.face(F[0].pos.x, F[0].pos.z); cast('ember'); __sim(150); o.thorns = !!s.alm.thorns;
    walk(new P3(F[0].pos.x - A.dir.x * 2.5, 0, F[0].pos.z - A.dir.z * 2.5), 100); for (const f of F) hop(f.pf.x, f.pf.z); hop(f1.x - A.u.x * 0.5, f1.z - A.u.z * 0.5); o.f1 = Math.abs(pl.pos.y - f1.y) < 0.6;
    walk(f1.clone().addScaledVector(new P3(-A.u.z, 0, A.u.x), 0.6), 100); T.face(s1.c.x, s1.c.z); cast('terra'); __sim(150); o.dry = !A.ledges[0].pf.solid;
    T.face(s1.c.x, s1.c.z); cast('tide'); __sim(150); o.full = !!s.alm.full; T.face(s1.c.x, s1.c.z); cast('terra'); __sim(200); o.ledges = A.ledges.every((L) => L.pf.solid);
    walk(new P3(f1.x + A.u.x * 3.6, 0, f1.z + A.u.z * 3.6), 120); for (const L of A.ledges) hop(L.pf.x, L.pf.z); hop(f2.x - A.u.x * 3.5, f2.z - A.u.z * 3.5); o.f2 = Math.abs(pl.pos.y - f2.y) < 0.6;
    const leap = () => { T.tp(pf.x - A.v.x * 2.5, f2.y + 0.5, pf.z - A.v.z * 2.5); __sim(10); let up = false; for (let f = 0; f < 600; f++) { const tx = up ? Tp.x : pf.x, tz = up ? Tp.z : pf.z; T.face(tx, tz); const d = Math.hypot(tx - pl.pos.x, tz - pl.pos.z), over = up && d < 5;
      __sim(1, { held: up && !over ? ['jump'] : [], press: up && !over && f % 30 === 0 && !pl.gliding ? ['jump'] : [], axes: { moveY: (up && !over) || (!up && d > 0.3) ? -1 : 0 } }); if (pl.vel.y > 6) up = true; if (up && pl.grounded) break; if (pl.pos.y < A.y0 - 5) break; }
      return Math.abs(pl.pos.y - Tp.y) < 0.6 && Math.hypot(pl.pos.x - Tp.x, pl.pos.z - Tp.z) < 6; };
    Y.setSeason('autumn', Y.stones[0], true); __sim(30); o.short = !leap();
    T.tp(f2.x, f2.y + 0.5, f2.z); walk(s2.pos.clone().addScaledVector(A.v, 1.5).addScaledVector(new P3(-A.v.z, 0, A.v.x), -1.5), 100); T.face(s2.c.x, s2.c.z); cast('gale'); __sim(120); o.top = leap();
    for (let i = 0; i < 20; i++) __sim(30); o.guards = A.guards.length; for (const g of A.guards) g.die(G); __sim(60); const ch = A.chest.position; T.tp(ch.x + 1.8, ch.y + 0.5, ch.z); __sim(1, { press: ['interact'] }); __sim(200);
    o.done = !!s.alm.done; o.seen = !!s.alm.seen; T.unplain(); o.anklet = G.sprintMul === 1.2; return o; });
  check('the Almanac: thorns will not burn in winter; summer sunflowers up; a dry fall freezes to nothing, spring fills it and winter makes ledges; an autumn leaf pile and wind to the top; the garrison, the Hare\'s Anklet', r.seen && r.cold && r.thorns && r.f1 && r.dry && r.full && r.ledges && r.f2 && r.short && r.top && r.guards === 6 && r.done && r.anklet, JSON.stringify(r));
  // Tinderfell: the grass catches and the fire runs with the wind (fast with it, slowly across, never against); a gust turns the wind;
  // water wets grass; over burning grass the hot air lifts you, higher the more is alight. East: the wind drives a field fire to the
  // mesa's foot and you ride it up. The needle: only a blaze lit far upwind lifts you high enough. North: a hayrick's column, then a
  // glide with the wind to the islet, and the islet's rick home. West: thorns on the thatch bridge burn the bridge too unless the wind
  // blows away from it. Hollis's hives want smoke from upwind. The feat: sixty tufts alight at once.
  r = await ev(async () => { const G = __G, s = G.state, V = G.voyage, Tf = G.tind, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll', 'ring', 'year', 'tind']; G.peace = true; o.found = !!s.wonders.tind;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'tind') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'tind'; T.plain();
    const P3 = pl.pos.constructor, isl = Tf.isl, W = (lx, lz) => new P3(isl.cx + lx * isl.S, 0, isl.cz + lz * isl.S), cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); };
    const calm = () => { for (const c of Tf.cells) if (c.st !== 0) { c.st = 0; c.t = 0; Tf.drawCell(c); } Tf.burning.length = 0; Tf.timed.length = 0; Tf.flamesDirty = true; for (const c of Tf.cells) Tf.hideFlame(c); }; // test only: let everything grow back at once
    const windTo = (dx, dz) => { T.face(pl.pos.x + dx * 10, pl.pos.z + dz * 10); cast('gale'); __sim(30); };
    const walk = (to, n) => { for (let f = 0; f < n; f++) { T.face(to.x, to.z); __sim(1, { axes: { moveY: -1 } }); if (Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z) < 0.8) return true; } return false; };
    const ride = (to, top, stopR) => { let my = 0; for (let f = 0; f < 700; f++) { const p = pl.pos, d = Math.hypot(p.x - to.x, p.z - to.z); if (p.y > top + 1.0 || (!pl.grounded && my > top + 1.0)) { T.face(to.x, to.z); __sim(1, { held: ['jump'], axes: { moveY: d > 0.8 ? -1 : 0 } }); } else __sim(1); my = Math.max(my, pl.pos.y); if (pl.grounded && Math.abs(pl.pos.y - top) < 0.8 && d < stopR) return true; } return false; };
    const light = (L) => { walk(new P3(L.pos.x + 3, 0, L.pos.z + 1), 300); T.face(L.pos.x, L.pos.z); cast('ember'); __sim(60); };
    // the rule: a fire lit with the wind east runs east and not west
    const a = W(-24, 12); T.tp(a.x, isl.cy + 5, a.z); __sim(10); windTo(1, 0); o.windE = s.tind.wind === 0; T.face(a.x, a.z - 10); cast('ember'); __sim(30); const c0 = Tf.burning[0]; o.caught = !!c0; __sim(90);
    if (c0) { const xs = Tf.cells.filter((c) => c.st !== 0 && Math.abs(c.z - c0.z) < 4).map((c) => c.x - c0.x); o.downwind = Math.max(...xs) > 8; o.notUp = Math.min(...xs) > -1; }
    calm(); T.tp(a.x, isl.cy + 5, a.z); __sim(30); T.face(a.x, a.z - 10); cast('tide'); __sim(40); o.wet = Tf.cells.some((c) => c.st === 3);
    // east: the wind drives the fire to the mesa's foot and the hot air lifts you onto it
    calm(); const mc = W(28, -8), mt = Tf.mesaTop.y; T.tp(mc.x - 30, mt - 10, mc.z); __sim(10); windTo(1, 0); T.face(mc.x, mc.z); cast('ember'); __sim(5); T.tp(mc.x - 13.5, mt - 10, mc.z); __sim(5); o.mesa = ride(mc, mt, 10);
    light(Tf.lamps[0]); o.east = !!s.tind.lamps[0];
    // the needle: a fire lit at its foot is too small; one lit far upwind is a blaze that lifts you to the top
    const nt = Tf.needleTop; calm(); T.tp(nt.x + 5, nt.y - 20, nt.z); __sim(10); windTo(-1, 0); T.face(nt.x, nt.z); cast('ember'); __sim(5); o.short = !ride(nt, nt.y, 3.5); // lit at your feet, the needle blocks its run: too small
    calm(); T.tp(nt.x + 30, nt.y - 20, nt.z); __sim(10); windTo(-1, 0); T.face(nt.x, nt.z); cast('ember'); __sim(5); T.tp(nt.x + 5, nt.y - 20, nt.z); __sim(5); o.onNeedle = ride(nt, nt.y, 3.5); walk(nt, 60); __sim(60); o.needle = o.onNeedle && !!s.blossoms['tind-needle'];
    // north: the hayrick's column, then a glide with the wind to the islet; the islet's rick home
    calm(); const rk = Tf.rickN, ni = Tf.nIslet; T.tp(rk.x, rk.y + 1, rk.z + 7); __sim(10); windTo(0, -1); o.windN = s.tind.wind === 6; T.face(rk.x, rk.z); cast('ember'); __sim(20); o.rick = rk.st === 1;
    T.tp(rk.x, rk.y + 1, rk.z + 3.2); __sim(5); for (let f = 0; f < 300 && pl.pos.y < rk.y + 28.5; f++) __sim(1); o.rose = pl.pos.y > rk.y + 28;
    for (let f = 0; f < 1600; f++) { const d = Math.hypot(ni.x - pl.pos.x, ni.z - pl.pos.z); T.face(ni.x, ni.z); __sim(1, { held: ['jump'], axes: { moveY: d > 1.5 ? -1 : 0 } }); if (pl.grounded || pl.pos.y < ni.y - 6) break; } o.north = pl.grounded && Math.hypot(ni.x - pl.pos.x, ni.z - pl.pos.z) < 9;
    light(Tf.lamps[1]); o.nlamp = !!s.tind.lamps[1];
    const rh = Tf.rickHome; walk(new P3(rh.x, 0, rh.z - 4), 200); windTo(0, 1); T.face(rh.x, rh.z); cast('ember'); __sim(5); T.tp(rh.x, rh.y + 1, rh.z - 3.2); for (let f = 0; f < 300 && pl.pos.y < rh.y + 28.5; f++) __sim(1);
    const home = W(0, -30); for (let f = 0; f < 1600; f++) { const d = Math.hypot(home.x - pl.pos.x, home.z - pl.pos.z); T.face(home.x, home.z); __sim(1, { held: ['jump'], axes: { moveY: d > 1.5 ? -1 : 0 } }); if (pl.grounded || pl.pos.y < isl.cy - 6) break; } o.home = pl.grounded && Math.hypot(pl.pos.x - isl.cx, pl.pos.z - isl.cz) < isl.R * isl.S;
    // west: with the wind west, the thorns' fire takes the bridge too; with the wind east, the bridge is spared
    calm(); const th = Tf.thorns[2]; T.tp(th.x + 9, th.y + 1, th.z); __sim(10); windTo(-1, 0); T.face(th.x, th.z); cast('ember'); __sim(420); o.burnt = Tf.bridge.filter((c) => !c.pf.solid).length > 6;
    calm(); T.tp(th.x + 9, th.y + 1, th.z); __sim(10); windTo(1, 0); T.face(th.x, th.z); cast('ember'); __sim(420); o.cleared = Tf.thorns.slice(1, 4).every((c) => c.st === 2); o.spared = Tf.bridge.every((c) => c.pf.solid);
    T.tp(Tf.bridgeA.x + 3, Tf.bridgeA.y + 1, Tf.bridgeA.z); __sim(10); o.cross = walk(new P3(Tf.bridgeB.x - 3, 0, Tf.bridgeB.z), 600); light(Tf.lamps[2]); o.west = !!s.tind.lamps[2];
    const hh = Tf.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart25;
    // Hollis's hives: the wind east, grass lit west of each hive; its smoke drifts over
    calm(); for (const hv of G.folk.hives) { T.tp(hv.pos.x - 10, hv.pos.y + 1, hv.pos.z); __sim(10); windTo(1, 0); T.face(hv.pos.x, hv.pos.z); cast('ember'); __sim(120); } __sim(60); T.tp(pl.pos.x, pl.pos.y + 0.3, pl.pos.z); o.hollis = !!s.folk.talked.hollis && s.folk.hives.every(Boolean);
    // the feat: ride a grass fire's front for ten seconds without landing (follow its downwind edge)
    calm(); s.tind.wind = 4; for (const lz of [-12, -4, 4, 12]) { const p = W(34, lz), c = Tf.nearest(p.x, p.z, 4); if (c) Tf.ignite(c); } const st = W(30, 0); T.tp(st.x, isl.cy + 4, st.z); __sim(10);
    for (let f = 0; f < 1500 && !G.celeb; f++) { let lead = null, ld = -1e9; for (const c of Tf.burning) { if (Math.abs(c.z - pl.pos.z) > 10) continue; const a = pl.pos.x - c.x; if (c.age < 1.2 && a > ld) { ld = a; lead = c; } }
      const tx = lead ? lead.x + 3 : pl.pos.x - 5; T.face(tx, isl.cz); __sim(1, { held: pl.vel.y < 0 ? ['jump'] : [], axes: { moveY: pl.pos.x - tx > 1 ? -1 : 0 } }); }
    T.tp(pl.pos.x, pl.pos.y + 0.3, pl.pos.z); o.feat = !!s.solved['m-tind-feat'];
    calm(); T.unplain(); return o; });
  check('Tinderfell: fire runs with the wind and not against it, water wets the grass; a wind-driven fire lifts you onto the mesa; only a blaze lit far upwind reaches the needle; a hayrick and a glide with the wind to the north islet and back; the thorns burn the bridge unless the wind turns; the Tinder Heart; Hollis\'s hives; riding the fire front', r.found && r.there && r.windE && r.caught && r.downwind && r.notUp && r.wet && r.mesa && r.east && r.short && r.needle && r.windN && r.rick && r.rose && r.north && r.nlamp && r.home && r.burnt && r.cleared && r.spared && r.cross && r.west && r.heart && r.hollis && r.feat, JSON.stringify(r));
  await ev(() => { const G = __G, Tf = G.tind, isl = Tf.isl; G.tind.setWind(6, true); for (const lx of [-20, -10, 0, 10, 20]) { const c = Tf.nearest(isl.cx + lx * isl.S, isl.cz + 20 * isl.S, 4); if (c) Tf.ignite(c); } __sim(150); const P3 = G.player.pos.constructor; G.camView = { pos: new P3(isl.cx + 10, isl.cy + 16, isl.cz + 62), at: new P3(isl.cx - 5, isl.cy + 2, isl.cz + 5) }; __sim(5); }); await shot('tind-blaze');
  await ev(() => { const Tf = __G.tind; __G.camView = null; for (const c of Tf.cells) if (c.st !== 0) { c.st = 0; Tf.drawCell(c); } Tf.burning.length = 0; Tf.timed.length = 0; for (const c of Tf.cells) Tf.hideFlame(c); __sim(5); }); // put the blaze out, or it reaches the Haywarden
  // the Haywarden: soaked straw hisses at fire; gusts dry it, then it burns, runs for its trough and douses itself
  r = await ev(() => { const G = __G, Tf = G.tind, pl = G.player, s = G.state, o = {}; G.peace = false; const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, g = G.guardians.by.tind;
    g.since = G.time - 30; T.tp(g.home.x + 8, g.home.y + 1, g.home.z); __sim(20); o.woke = g.state === 'fight';
    const hp0 = g.hp; g.fireAt(g.hitSphere().clone(), 0.5); __sim(10); o.hiss = hp0 - g.hp < 0.5 && g.burnT <= 0; // (an ember at the grass by it would dry and light it: that is the other way)
    for (let k = 0; k < 6 && !g.dead; k++) { for (let j = 0; j < 8 && g.wetK > 0.01; j++) { const q = g.pos; T.tp(q.x + 7, q.y + 1, q.z); __sim(10); pl.hp = pl.maxHp; T.face(q.x, q.z); cast('gale'); __sim(14); }
      const q = g.pos; T.tp(q.x + 6, q.y + 1, q.z); __sim(10); T.face(q.x, q.z); cast('ember'); __sim(5); if (g.burnT > 0) o.lit = true; for (let t = 0; t < 600 && g.burnT > 0 && !g.dead; t++) { __sim(1); pl.hp = pl.maxHp; } __sim(100); pl.hp = pl.maxHp; }
    o.dead = g.dead; o.charm = !!s.guard.tind; G.peace = true; for (const c of Tf.cells) if (c.st !== 0) { c.st = 0; Tf.drawCell(c); } Tf.burning.length = 0; Tf.timed.length = 0; for (const c of Tf.cells) Tf.hideFlame(c); return o; });
  check('the Haywarden: soaked straw hisses at fire; gusts dry it, then it burns and runs for its trough', r.woke && r.hiss && r.lit && r.dead && r.charm, JSON.stringify(r));
  // the Granary east of Tinderfell: a field fire lifts you to the first floor; a fuse that burns only with the wind, turned at each
  // bend, lights the kiln whose hot air rises to the second floor; hornets sting you off unless smoke from upwind drowses them
  r = await ev(async () => { const G = __G, Gr = G.gran, Tf = G.tind, pl = G.player, s = G.state, o = {}, C = Gr.C, y0 = Gr.y0; G.peace = true; T.plain(); const P3 = pl.pos.constructor, cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); };
    const windTo = (dx, dz) => { T.face(pl.pos.x + dx * 10, pl.pos.z + dz * 10); cast('gale'); __sim(30); };
    const ride = (to, top, stopR) => { let my = 0; for (let f = 0; f < 700; f++) { const p = pl.pos, d = Math.hypot(p.x - to.x, p.z - to.z); if (p.y > top + 1.0 || (!pl.grounded && my > top + 1.0)) { T.face(to.x, to.z); __sim(1, { held: ['jump'], axes: { moveY: d > 0.8 ? -1 : 0 } }); } else __sim(1); my = Math.max(my, pl.pos.y); if (pl.grounded && Math.abs(pl.pos.y - top) < 0.8 && d < stopR) return true; } return false; };
    T.tp(C.x - Gr.dir.x * 22, y0 + 1, C.z - Gr.dir.z * 22); __sim(10); T.face(C.x, C.z); for (let f = 0; f < 200 && !s.gran.seen; f++) __sim(1, { axes: { moveY: -1 } }); o.seen = !!s.gran.seen;
    // the ground: wind east, the field lit at its west edge; wait at the first floor's west edge
    const f1 = Gr.f1; T.tp(C.x - 23, y0 + 1, C.z); __sim(10); windTo(1, 0); T.face(C.x, C.z); cast('ember'); __sim(10); o.lit = Tf.burning.length > 0; // from the landing, the field's upwind edge
    T.tp(f1.x - 9.3, y0 + 1, f1.z); o.f1 = ride(f1, f1.y, 8);
    // the fuse: lit at its end with the wind west; north at the first bend, east at the second
    const F = Gr.fuse, head = Gr.fuseHead, idx = () => { let m = -1; F.forEach((c, i) => { if (c.st !== 0) m = Math.max(m, i); }); return m; };
    T.tp(head.x + 2.5, f1.y + 0.5, head.z); __sim(10); windTo(-1, 0); T.face(head.x, head.z); cast('ember'); __sim(10); o.head = head.st === 1;
    for (let f = 0; f < 1500 && !s.gran.kiln; f++) { const i = idx(); if (i === 6 && s.tind.wind !== 6) { T.tp(F[8].x, f1.y + 0.5, F[8].z + 3); windTo(0, -1); } if (i === 10 && s.tind.wind !== 0) { T.tp(F[11].x - 3, f1.y + 0.5, F[11].z); windTo(1, 0); } __sim(1); }
    o.kiln = !!s.gran.kiln;
    // the kiln's hot air to the second floor
    const k = Gr.kilnAt, f2 = Gr.f2; T.tp(k.x, k.y + 2.8, k.z); __sim(5); o.f2 = ride(new P3(k.x + 4, 0, k.z), f2.y, 4);
    // the nest: wind north over the straw, burn it; its smoke drowses the hornets and its hot air carries you to the top
    const pc = Gr.patchAt, tc = Gr.topC; T.tp(pc.x, pc.y + 0.5, pc.z + 1.5); __sim(10); windTo(0, -1); T.face(pc.x, pc.z); cast('ember'); __sim(30); o.calm = Gr.calmT > 0; T.tp(pc.x, pc.y + 0.5, pc.z); const st0 = Gr.stings || 0; o.top = ride(tc, tc.y, 4.8); o.unstung = (Gr.stings || 0) === st0;
    __sim(30); o.guards = Gr.guards.length; for (const g of Gr.guards) g.die(G); __sim(30); const ch = Gr.chest.position; T.tp(ch.x, ch.y + 0.5, ch.z + 2); __sim(10); __sim(1, { press: ['interact'] }); __sim(30); await new Promise((res) => setTimeout(res, 80)); __sim(5); for (let w = 0; w < 900 && G.celeb; w++) __sim(1);
    o.done = !!G.state.gran.done && !!G.kite; const sh = G.missions.shards['tind-gran']; o.shard = !!sh && !!G.state.solved['m-' + sh.id]; T.unplain(); return o; });
  check('the Granary: a field fire to the first floor; a fuse that burns only with the wind lights the kiln; its hot air to the second floor; smoke drowses the hornets and the straw\'s hot air carries you to the top; the garrison; the Kiln Kite', r.lit && r.f1 && r.head && r.kiln && r.f2 && r.calm && r.top && r.unstung && r.guards === 6 && r.done && r.shard, JSON.stringify(r));
  // Weirholm: the spring splits its water evenly among the open channels; a Terra stone in a channel's mouth dams it and stands
  // while water presses on it (three at most: a fourth sinks the oldest; the test clears them between puzzles, as an evolved Crag holds four). East: all the water fills the lock and its float lifts
  // you to the beacon. North: the wheel lowers the drawbridge to the sea stack only with all the water, so the spill is dammed
  // too, and the stopped falls opens its alcove (a blossom). West: a gust opens the sluice gate; the flume raft to the islet, the
  // beacon and the pool lit from the raft; its steam home without a foot on the islet (the feat). Brook's troughs want the south
  // channel to run alone.
  r = await ev(async () => { const G = __G, s = G.state, V = G.voyage, Wr = G.weir, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll', 'ring', 'year', 'tind', 'weir']; G.peace = true; o.found = !!s.wonders.weir;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'weir') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'weir'; T.plain();
    const P3 = pl.pos.constructor, cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, E = (id) => Wr.edge(id), q = (id) => E(id).q, sp = Wr.spring, atSpring = new P3(sp.x - 2, sp.y, sp.z + 2.5), n1 = Wr.nodes.n1.p, atN1 = new P3(n1.x + 2.5, n1.y, n1.z - 1.5);
    const clear = () => { for (const p of G.spells.pillars) p.life = Math.min(p.life, 0.01); __sim(90); }, dam = (id, from) => { const d = E(id).dam; T.tp(from.x, from.y + 0.5, from.z); __sim(5); T.face(d.x, d.z); __sim(2); cast('terra'); __sim(30); return !!Wr.dammed(E(id)); };
    __sim(200); o.split = Math.abs(q('e') - 1 / 3) < 0.02 && Math.abs(q('s') - 1 / 3) < 0.02 && q('w') === 0;
    // east: the lock
    clear(); o.dams = dam('n', atSpring) && dam('s', atSpring); __sim(240); o.east = q('e') > 0.98; const lc = Wr.lockC; T.tp(lc.x, lc.y + 0.5, lc.z + 6); T.runTo(lc.x, lc.z, 200); o.aboard = pl.standingOn === Wr.floatPf;
    for (let i = 0; i < 900 && Wr.lockLevel < 21.9; i++) __sim(1); o.lock = pl.pos.y > lc.y + 21; const l0 = Wr.lamps[0].lamp.top; T.runTo(l0.x - 1.2, l0.z, 120); T.face(l0.x, l0.z); cast('ember'); __sim(30); o.l0 = !!s.weir.lamps[0];
    // north: the wheel wants all of the water, so the spill is dammed too
    clear(); dam('e', atSpring); dam('s', atSpring); dam('ns', atN1); __sim(300); o.wheel = q('nw') > 0.98 && !Wr.dammed(E('n')); o.bridge = Wr.bridgeA >= 1;
    const b = Wr.blossomAt; T.tp(Wr.fallsAt.x, Wr.fallsAt.y + 0.5, Wr.fallsAt.z - 3); T.runTo(b.x, b.z, 150); __sim(20); o.alcove = !!s.blossoms['weir-falls'];
    const hg = Wr.hinge, be = Wr.bridgeEnd; T.tp(hg.x, hg.y + 0.5, hg.z + 3); o.cross = T.runTo(be.x, be.z - 2, 500); const l1 = Wr.lamps[1].lamp.top; T.runTo(l1.x, l1.z + 2, 100); T.face(l1.x, l1.z); cast('ember'); __sim(30); o.l1 = !!s.weir.lamps[1];
    // west: open the gate, all the water down the flume, ride the raft out; the beacon and the steam from the raft, and home by air
    const g = Wr.gateAt; T.tp(g.x + 4, g.y + 0.5, g.z + 1); T.face(g.x, g.z); cast('gale'); __sim(20); o.gate = !!s.weir.gate;
    clear(); dam('n', atSpring); dam('s', atSpring); dam('e', atSpring); __sim(240); o.flume = q('w') > 0.98;
    const rf = Wr.raft; T.tp(rf.pos.x, rf.pos.y + 1.2, rf.pos.z); __sim(10); for (let t = 0; t < 1500 && rf.s < Wr.flumeLen + 3.3; t++) __sim(1); o.raft = pl.standingOn === rf.pf && Math.hypot(pl.pos.x - Wr.poolC.x, pl.pos.z - Wr.poolC.z) < 2;
    const l2 = Wr.lamps[2].lamp.top; T.face(l2.x, l2.z); cast('ember'); __sim(30); o.l2 = !!s.weir.lamps[2]; for (let i = 0; i < 300 && Wr.poolLevel < 0.65; i++) __sim(1);
    T.face(Wr.poolC.x - 5, Wr.poolC.z); cast('ember'); __sim(5); o.steam = Wr.steamT > 0; let top = 0; for (let i = 0; i < 400 && pl.pos.y < Wr.poolC.y + 32; i++) { __sim(1); top = Math.max(top, pl.pos.y); } o.rise = top > Wr.poolC.y + 28;
    const home = Wr.c; for (let f = 0; f < 2400 && !(pl.grounded && !pl.standingOn); f++) { T.face(home.x, home.z); __sim(1, { held: pl.vel.y < 0 ? ['jump'] : [], axes: { moveY: -1 } }); }
    __sim(30); for (let w = 0; w < 900 && G.celeb; w++) __sim(1); o.feat = !!s.solved['m-weir-feat'];
    // the heart
    const hh = Wr.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart26;
    // Brook: the south channel alone fills all three troughs
    clear(); dam('e', atSpring); dam('n', atSpring); dam('w', atSpring); __sim(200); o.south = q('s') > 0.98; for (let i = 0; i < 900 && !s.weir.troughs.every(Boolean); i++) __sim(1); T.tp(pl.pos.x, pl.pos.y + 0.3, pl.pos.z); o.brook = !!s.solved['m-weir-folk-brook'];
    T.unplain(); return o; });
  check('Weirholm: the spring splits evenly; Terra stones dam channels; all the water fills the lock to its beacon; the wheel lowers the drawbridge to the sea stack; the stopped spill opens its alcove; the sluice gate and the flume raft to the west islet; steam home without a foot on the islet; the Weir Heart; Brook\'s troughs', r.found && r.there && r.split && r.dams && r.east && r.aboard && r.lock && r.l0 && r.wheel && r.bridge && r.alcove && r.cross && r.l1 && r.gate && r.flume && r.raft && r.l2 && r.steam && r.rise && r.feat && r.heart && r.south && r.brook, JSON.stringify(r));
  await ev(() => { const G = __G, Wr = G.weir, P3 = G.player.pos.constructor, c = Wr.c; G.camView = { pos: new P3(c.x + 40, c.y + 30, c.z + 70), at: new P3(c.x - 4, c.y + 8, c.z - 6) }; __sim(5); }); await shot('weir-hill');
  await ev(() => { __G.camView = null; __sim(2); });
  // the Millwheel: its own two channels turn it and its paddles throw off every blow; dam both and it stops, then ember; it heaves and breaks the dams
  r = await ev(() => { const G = __G, pl = G.player, s = G.state, o = {}; G.peace = false; const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, g = G.guardians.by.weir;
    g.since = G.time - 30; T.tp(g.home.x, g.home.y + 1, g.home.z + 9); __sim(20); o.woke = g.state === 'fight'; T.face(g.home.x, g.home.z); const hp0 = g.hp; cast('ember'); __sim(20); o.shrug = hp0 - g.hp < 0.5;
    for (let k = 0; k < 6 && !g.dead; k++) { for (const c of g.chans) if (!g.dammed(c)) { T.tp(c.dam.x - c.e * 2, c.dam.y + 0.5, c.dam.z + 4); T.face(c.dam.x, c.dam.z); __sim(2); cast('terra'); pl.hp = pl.maxHp; __sim(20); }
      for (let i = 0; i < 120 && !g.open; i++) __sim(1); if (g.open) o.stopped = true; T.tp(g.home.x, g.home.y + 0.5, g.home.z + 7); pl.hp = pl.maxHp; for (let i = 0; i < 8 && g.open && !g.dead; i++) { T.face(g.home.x, g.home.z); cast('ember'); __sim(16); } pl.hp = pl.maxHp; __sim(90); }
    o.dead = g.dead; o.charm = !!s.guard.weir; G.peace = true; return o; });
  check('the Millwheel: its own water turns it and blows glance off; dam both its channels and it stops, then ember', r.woke && r.shrug && r.stopped && r.dead && r.charm, JSON.stringify(r));
  // the Waterstair east of Weirholm: each floor's spring splits its water among the open channels. The ground: dam the spill and
  // the pond and the lock's float lifts you to the first floor. The first floor: a gust opens the sluice gate, dam both spouts,
  // the pool fills; fire on it makes steam up to the second floor. The second floor: dam both spills and the wheel winds the lift
  // (with you on it) to the top. The garrison, the Rain Gourd
  r = await ev(async () => { const G = __G, D = G.wstair, pl = G.player, s = G.state, o = {}, C = D.C, y0 = D.y0; G.peace = true; T.plain(); const P3 = pl.pos.constructor, cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, E = (id) => D.edges.find((e) => e.id === id);
    for (const p of G.spells.pillars) p.life = Math.min(p.life, 0.01); __sim(90);
    const dam = (id) => { const d = E(id).dam, sp = E(id).sp.p; T.tp(sp.x + (sp.x - d.x) * 1.2 + 0.5, d.y + 0.5, sp.z + (sp.z - d.z) * 1.2 + 0.5); __sim(3); T.face(d.x, d.z); __sim(2); cast('terra'); __sim(30); return !!D.dammed(E(id)); };
    const walk = (to, n, stop) => { for (let f = 0; f < n; f++) { T.face(to.x, to.z); __sim(1, { axes: { moveY: -1 } }); if (stop && stop()) return true; if (Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z) < 0.6) return true; } return false; };
    T.tp(D.from.x, D.from.y + 1, D.from.z); __sim(10); T.face(C.x, C.z); for (let f = 0; f < 300 && !s.wstair.seen; f++) __sim(1, { axes: { moveY: -1 } }); o.seen = !!s.wstair.seen;
    o.split = Math.abs(D.q('lock') - 1 / 3) < 0.05;
    o.d1 = dam('spill') && dam('pond'); __sim(200); o.lockQ = D.q('lock') > 0.95;
    const lc = D.lockC; T.tp(lc.x - 6, lc.y + 0.5, lc.z); __sim(5); o.aboard = walk(new P3(lc.x, 0, lc.z), 200, () => pl.standingOn === D.floatPf); for (let i = 0; i < 900 && D.lockLevel < 13.9; i++) __sim(1);
    walk(new P3(D.f1.x, 0, D.f1.z), 300); o.f1 = pl.grounded && Math.abs(pl.pos.y - D.f1.y) < 0.8;
    const g = D.gateAt; T.tp(g.x + 3, g.y + 0.5, g.z + 2); __sim(3); T.face(g.x, g.z); cast('gale'); __sim(20); o.gate = !!s.wstair.gate;
    o.d2 = dam('south') && dam('east'); __sim(240); for (let i = 0; i < 600 && D.poolLevel < 0.65; i++) __sim(1); o.pool = D.poolLevel > 0.6;
    const pc = D.poolC, f2 = D.f2; T.tp(pc.x + 3.2, pc.y + 0.5, pc.z + 1); __sim(3); T.face(pc.x, pc.z); cast('ember'); __sim(5); o.steam = D.steamT > 0; walk(new P3(pc.x, 0, pc.z), 40);
    for (let i = 0; i < 400; i++) { const d = Math.hypot(pl.pos.x - f2.x, pl.pos.z - f2.z); if (pl.pos.y > f2.y + 1) { T.face(f2.x, f2.z); __sim(1, { held: ['jump'], axes: { moveY: d > 1 ? -1 : 0 } }); } else __sim(1); if (pl.grounded && pl.pos.y > f2.y - 1) break; } o.f2 = pl.grounded && Math.abs(pl.pos.y - f2.y) < 0.8;
    o.d3 = dam('north') && dam('eastF2'); __sim(240); o.wheel = D.q('wheel') > 0.95;
    const lp = D.liftAt; o.onLift = walk(new P3(lp.x, 0, lp.z), 200, () => pl.standingOn === D.liftPf); for (let i = 0; i < 900 && D.liftK < 1; i++) __sim(1);
    walk(new P3(D.topC.x, 0, D.topC.z + 1), 200); o.top = pl.grounded && Math.abs(pl.pos.y - D.topC.y) < 0.8;
    __sim(30); o.guards = D.guards.length; for (const gg of D.guards) gg.die(G); __sim(30); const ch = D.chest.position; T.tp(ch.x, ch.y + 0.5, ch.z + 2); __sim(10); __sim(1, { press: ['interact'] }); __sim(30); await new Promise((res) => setTimeout(res, 80)); __sim(5); for (let w = 0; w < 900 && G.celeb; w++) __sim(1);
    o.done = !!s.wstair.done && !!G.gourd; const sh = G.missions.shards['weir-wstair']; o.shard = !!sh && !!s.solved['m-' + sh.id]; for (const p of G.spells.pillars) p.life = Math.min(p.life, 0.01); T.unplain(); return o; });
  check('the Waterstair: all the ground spring\'s water lifts the lock to the first floor; the gate opened and the spouts dammed fill the pool, whose steam rises to the second floor; the wheel winds the lift to the top; the garrison; the Rain Gourd', r.seen && r.split && r.d1 && r.lockQ && r.aboard && r.f1 && r.gate && r.d2 && r.pool && r.steam && r.f2 && r.d3 && r.wheel && r.onLift && r.top && r.guards === 6 && r.done && r.shard, JSON.stringify(r));
  // Woolbright: lumbs (glowing sheep) come to water (a trough or a puddle) and bolt from fire; a lumb is a soft bounce. The tor:
  // a puddle draws a lumb to its foot and a bounce off its back reaches the blossom. East: burn the gorse on the ramp, fill the
  // trough on the mesa; the flock climbs to the cliff's foot and Terra lifts them onto the mesa, four in the fold for the beacon.
  // North: the fire bowl's hot air floats lumbs up past the crag's rim into its fold. West: burn the wolves' den on the islet,
  // fill the trough there and the flock crosses the causeway. Wendel's strays: a puddle by the wall's gap, then his trough.
  r = await ev(async () => { const G = __G, s = G.state, V = G.voyage, Wl = G.wool, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll', 'ring', 'year', 'tind', 'weir', 'wool']; G.peace = true; o.found = !!s.wonders.wool;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'wool') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'wool'; T.plain();
    const P3 = pl.pos.constructor, cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, grp = (g) => Wl.lumbs.filter((l) => l.grp === g), d2 = (a, b) => Math.hypot(a.x - b.x, a.z - b.z);
    const settle = () => { for (let i = 0; i < 150 && !pl.grounded; i++) __sim(1); }, wet = (x, z, y) => { G.spells.waterAt(new P3(x, Wl.floorAt(x, z, y + 2), z), 3); }, fill = (t, dx, dz) => { T.tp(t.p.x + dx, t.p.y + 1, t.p.z + dz); settle(); T.face(t.p.x, t.p.z); __sim(2); cast('tide'); __sim(40); return t.until > Wl.t; };
    // the tor
    { const tr = Wl.torAt, foot = new P3(tr.x - 3.4, 0, tr.z + 1.2); foot.y = Wl.floorAt(foot.x, foot.z, tr.y + 2); T.tp(foot.x - 3, foot.y + 1, foot.z - 6); __sim(5); wet(foot.x, foot.z, foot.y);
      let lb = null; for (let i = 0; i < 900 && !lb; i++) { __sim(1); lb = Wl.lumbs.find((l) => d2(l.pos, foot) < 1.6 && !l.float); } o.lumbAtTor = !!lb;
      if (lb) { __sim(30); T.tp(lb.pos.x, lb.pos.y + 4, lb.pos.z); for (let i = 0; i < 200 && !G.quests.blossoms['wool-tor'].taken; i++) { if (pl.vel.y < 4 && pl.pos.y > tr.y + 5) { T.face(tr.x, tr.z); __sim(1, { axes: { moveY: -1 }, held: ['jump'] }); } else __sim(1, { held: ['jump'] }); } }
      o.tor = !!G.quests.blossoms['wool-tor'].taken; }
    // Wendel's strays
    { const g = Wl.wallGap; T.tp(g.x + 2, g.y + 1, g.z + 6); __sim(5); const all = () => grp('stray').every((l) => Math.hypot(l.pos.x - g.x, l.pos.z - g.z - 1.5) < 3); for (let k = 0; k < 6 && !all(); k++) { const far = grp('stray').find((l) => Math.hypot(l.pos.x - g.x, l.pos.z - g.z - 1.5) > 18); if (far) { const q = 12 / Math.hypot(g.x - far.pos.x, g.z - far.pos.z), x = far.pos.x + (g.x - far.pos.x) * q, z = far.pos.z + (g.z - far.pos.z) * q; wet(x, z, far.pos.y); } else wet(g.x, g.z + 1.5, g.y); o.puddles = k + 1; for (let i = 0; i < 600; i++) { __sim(1); if (all()) break; } } /* a stray that wandered off gets a puddle nearer to it */
      o.atGap = grp('stray').map((l) => Math.round(Math.hypot(l.pos.x - g.x, l.pos.z - g.z) * 10) / 10).join(','); o.troughP = fill(Wl.troughP, -4, 3); for (let i = 0; i < 1200 && !s.wool.pen; i++) __sim(1); o.pen = !!s.wool.pen; o.inPen = Wl.pen.n; }
    // east
    { const E = grp('east'), g = Wl.gorse[1].p; T.tp(g.x - 5, g.y + 1, g.z + 4); settle(); T.face(g.x, g.z); __sim(2); cast('ember'); __sim(40); o.gorse = !!s.wool.gorse;
      o.troughE = fill(Wl.troughE, 3, 1); const sf = Wl.stepFoot; T.tp(sf.x + 4, sf.y + 1, sf.z + 3);
      for (let i = 0; i < 1500; i++) { __sim(1); if (E.filter((l) => d2(l.pos, sf) < 3.2 && Math.abs(l.pos.y - sf.y) < 1).length >= 3) break; }
      for (let k = 0; k < 5 && !s.wool.lamps[0]; k++) { if (Wl.troughE.until - Wl.t < 8) { fill(Wl.troughE, 3, 1); T.tp(sf.x + 4, sf.y + 1, sf.z + 3); } const w = Wl.waiting(); if (!w) { __sim(150); continue; } T.face(w.x, w.z); __sim(2); cast('terra'); __sim(200); }
      for (let i = 0; i < 600 && !s.wool.lamps[0]; i++) __sim(1); o.east = !!s.wool.lamps[0]; }
    // north: light the bowl, then a puddle beside it on the flock's side
    { const N = grp('north'), b = Wl.bowlAt; T.tp(b.x + 6, b.y + 1, b.z + 4); settle(); T.face(b.x, b.z); __sim(2); cast('ember'); __sim(30); o.bowl = Wl.bowl.lit;
      const fx = N.reduce((a, l) => a + l.pos.x, 0) / N.length, fz = N.reduce((a, l) => a + l.pos.z, 0) / N.length, d = Math.hypot(fx - b.x, fz - b.z), ux = (fx - b.x) / d, uz = (fz - b.z) / d, px = b.x + ux * 2.2, pz = b.z + uz * 2.2;
      T.tp(px + ux * 6, b.y + 1, pz + uz * 6); __sim(2); wet(px, pz, b.y); let up = 0;
      for (let i = 0; i < 2700 && !s.wool.lamps[1]; i++) { __sim(1); up = Math.max(up, Wl.floating()); if (i % 240 === 239 && !Wl.floating()) wet(px, pz, b.y); } // the lumbs wander: give them time
      o.floated = up; o.north = !!s.wool.lamps[1]; }
    // west: the den, its wolves, the trough on the islet
    { const dn = Wl.denAt; for (let k = 0; k < 3 && !s.wool.den; k++) { T.tp(dn.x + 6, dn.y + 1, dn.z + 3); settle(); T.face(dn.x, dn.z); __sim(2); cast('ember'); __sim(30); } o.den = !!s.wool.den;
      for (const w of Wl.wolves) for (let k = 0; k < 6 && !w.dead; k++) { T.tp(w.pos.x + 5, w.pos.y + 1, w.pos.z); T.face(w.pos.x, w.pos.z); __sim(2); cast('ember'); __sim(30); pl.hp = pl.maxHp; }
      o.troughW = fill(Wl.troughW, 4, 2); T.tp(Wl.cwA.x + 26, Wl.cwA.y + 1, Wl.cwA.z + 3);
      for (let i = 0; i < 2400 && !s.wool.lamps[2]; i++) { __sim(1); if (i === 1500 && !s.wool.lamps[2]) { fill(Wl.troughW, 4, 2); T.tp(Wl.cwA.x + 26, Wl.cwA.y + 1, Wl.cwA.z + 3); } }
      o.west = !!s.wool.lamps[2]; }
    const hh = Wl.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart27; T.unplain(); return o; });
  check('Woolbright: lumbs come to water and bolt from fire; a bounce off a lumb reaches the tor; Terra lifts the flock onto the mesa; the bowl\'s hot air floats them onto the crag; the den burnt, they cross the causeway; Wendel\'s strays penned; the Wool Heart',
    r.found && r.there && r.tor && r.gorse && r.east && r.bowl && r.north && r.den && r.west && r.pen && r.heart, JSON.stringify(r));

  // the Gloamhound: its gloom turns every blow; three lumbs close round it dazzle it (water at its feet draws them), then ember;
  // its howl scatters them a short way, and a puddle calls them back
  r = await ev(() => { const G = __G, pl = G.player, s = G.state, o = {}, Wl = G.wool, P3 = pl.pos.constructor; G.peace = false; const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, g = G.guardians.by.wool;
    g.since = G.time - 30; T.tp(g.home.x + 8, g.home.y + 1, g.home.z + 6); for (let i = 0; i < 120 && !g.awake; i++) __sim(1); o.woke = g.awake; G.peace = true; T.face(g.pos.x, g.pos.z); const hp0 = g.hp; g.dazT = 0; g.coolT = 2; /* lumbs may stand close already */ cast('ember'); __sim(30); o.shrug = hp0 - g.hp < 0.5; o.cycles = [];
    for (let c = 0; c < 6 && !g.dead; c++) { pl.hp = pl.maxHp;
      for (let i = 0; i < 900 && g.dazT <= 0; i++) { if (i % 300 === 0) { const q = g.pos; G.spells.waterAt(new P3(q.x + 1.5, Wl.floorAt(q.x + 1.5, q.z, q.y + 2), q.z), 3); } __sim(1); pl.hp = pl.maxHp; }
      const daz = g.dazT > 0, h0 = g.hp; for (let k = 0; k < 4 && g.dazT > 0 && !g.dead; k++) { const q = g.pos; T.tp(q.x + 7, q.y + 1, q.z + 2); T.face(q.x, q.z); cast('ember'); __sim(25); }
      o.cycles.push((daz ? 'D' : 'x') + (h0 - g.hp)); for (let i = 0; i < 300 && g.dazT > 0; i++) __sim(1); __sim(60); }
    o.dead = g.dead; o.charm = !!s.guard.wool; return o; });
  check('the Gloamhound: its gloom turns blows; three lumbs close round it dazzle it, then ember; its howl scatters them and a puddle calls them back', r.woke && r.shrug && r.dead && r.charm, JSON.stringify(r));

  // the Bellwether Barn east of Woolbright: its lumbs are Woolbright's own. Burn Bell's gorse gate, a puddle under the first
  // loft's rim draws her there, bounce off her onto the loft; light the hearth and splash beside it, and its hot air floats the
  // loft's two lumbs (and you) up to the second loft; gust them along the plank into the fold and the stair comes down round
  // the hay tower to the top. The garrison, the Ramshorn Gloves
  r = await ev(async () => { const G = __G, D = G.barn, Wl = G.wool, pl = G.player, s = G.state, o = {}, C = D.C; G.peace = true; T.plain();
    const P3 = pl.pos.constructor, cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, settle = () => { for (let i = 0; i < 150 && !pl.grounded; i++) __sim(1); }, d2 = (a, b) => Math.hypot(a.x - b.x, a.z - b.z);
    const walk = (to, n, stop) => { for (let f = 0; f < n; f++) { T.face(to.x, to.z); __sim(1, { axes: { moveY: -1 } }); if (stop && stop()) return true; if (Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z) < 0.6) return true; } return false; };
    const wet = (x, z, y) => G.spells.waterAt(new P3(x, Wl.floorAt(x, z, y + 0.5), z), 3);
    T.tp(D.from.x, D.from.y + 1, D.from.z); __sim(10); T.face(C.x, C.z); for (let f = 0; f < 300 && !s.barn.seen; f++) __sim(1, { axes: { moveY: -1 } }); o.seen = !!s.barn.seen;
    // the ground: the gate, Bell to the flagstone, the bounce
    const g = D.gateAt; T.tp(g.x + 5, g.y + 1, g.z + 2); settle(); T.face(g.x, g.z); __sim(2); cast('ember'); __sim(40); o.gate = !!s.barn.gate;
    const fl = D.flag; T.tp(fl.x - 3, fl.y + 1, fl.z + 6); settle(); __sim(60); wet(fl.x, fl.z, fl.y); for (let i = 0; i < 900 && d2(D.bell.pos, fl) > 0.9; i++) { __sim(1); if (i === 600) wet(fl.x, fl.z, fl.y); } o.bellAt = Math.round(d2(D.bell.pos, fl) * 10) / 10;
    { const b = D.bell.pos, f1 = D.f1; pl.teleport(new P3(b.x, b.y + 2.2, b.z)); for (let i = 0; i < 200; i++) { if (pl.pos.y > b.y + 3.5) { T.face(f1.x, f1.z); __sim(1, { axes: { moveY: -1 }, held: ['jump'] }); } else __sim(1, { held: ['jump'] }); if (pl.grounded && i > 10) break; } o.f1 = pl.grounded && Math.abs(pl.pos.y - f1.y) < 0.6; }
    // the first loft: light the hearth, a puddle beside it, the lumbs float up; ride the hot air
    { const h = D.hearthAt, f1 = D.f1, L1 = Wl.lumbs.filter((l) => l.grp === 'barn1'); T.tp(f1.x + 3, f1.y + 1, f1.z + 3); settle(); T.face(h.x, h.z); __sim(2); cast('ember'); __sim(30); o.hearth = D.hearth.lit; __sim(120);
      const fx = L1.reduce((a, l) => a + l.pos.x, 0) / 2, fz = L1.reduce((a, l) => a + l.pos.z, 0) / 2, dd = Math.hypot(fx - h.x, fz - h.z), ux = (fx - h.x) / dd, uz = (fz - h.z) / dd; wet(h.x + ux * 1.9, h.z + uz * 1.9, h.y);
      let up = 0; for (let i = 0; i < 1500; i++) { __sim(1); up = Math.max(up, L1.filter((l) => l.float).length); if (L1.every((l) => !l.float && l.pos.y > D.f2.y - 0.5)) break;
        if (i % 300 === 299) { const l = L1.find((q) => !q.float && q.pos.y < D.f2.y - 0.5); if (l) { const e = Math.hypot(l.pos.x - h.x, l.pos.z - h.z) || 1; wet(h.x + (l.pos.x - h.x) / e * 1.9, h.z + (l.pos.z - h.z) / e * 1.9, h.y); } } } // a splash on the side of the one still down
      o.floated = up; o.onF2 = L1.filter((l) => !l.float && Math.abs(l.pos.y - D.f2.y) < 0.5).length;
      walk(new P3(h.x - ux * 1.2, 0, h.z - uz * 1.2), 200, () => pl.pos.y > f1.y + 2); for (let i = 0; i < 300 && !(pl.grounded && pl.pos.y > D.f2.y - 0.5); i++) { T.face(D.f2.x, D.f2.z); __sim(1, { axes: { moveY: pl.pos.y > D.f2.y + 1 ? -1 : 0 } }); } o.f2 = pl.grounded && Math.abs(pl.pos.y - D.f2.y) < 0.6; }
    // the second loft: gust them along the plank into the fold
    { const L1 = Wl.lumbs.filter((l) => l.grp === 'barn1'), A = D.plankA, B = D.plankB, ux = B.x - A.x, uz = B.z - A.z, ul = Math.hypot(ux, uz);
      for (let k = 0; k < 30 && !s.barn.stair; k++) { if (L1.some((q) => q.float)) { __sim(60); continue; } const l = L1.filter((q) => Wl.foldOf(q) !== D.fold).sort((a, b) => d2(a.pos, B) - d2(b.pos, B))[0]; if (!l) { __sim(60); continue; }
        const rx = l.pos.x - A.x, rz = l.pos.z - A.z, lat = Math.abs(rx * uz - rz * ux) / ul, along = (rx * ux + rz * uz) / ul, lined = lat < 1.1 && along > -2.5; // in line with the plank: blow it along
        const aim = lined ? null : new P3(A.x - ux / ul * 1.2, 0, A.z - uz / ul * 1.2), dl = aim ? d2(l.pos, aim) || 1 : 1;
        const to = lined ? new P3(l.pos.x - ux / ul * 3, 0, l.pos.z - uz / ul * 3) : new P3(l.pos.x + (l.pos.x - aim.x) / dl * 3, 0, l.pos.z + (l.pos.z - aim.z) / dl * 3);
        if (d2(to, D.f2) > 5.4 && !lined) { const e = d2(to, D.f2); to.x = D.f2.x + (to.x - D.f2.x) / e * 5.2; to.z = D.f2.z + (to.z - D.f2.z) / e * 5.2; }
        T.tp(to.x, D.f2.y + 0.5, to.z); __sim(5); T.face(lined ? l.pos.x + ux : l.pos.x, lined ? l.pos.z + uz : l.pos.z); __sim(2); cast('gale'); __sim(90); }
      o.inFold = D.fold.n; o.stair = !!s.barn.stair; }
    // up the stair round the hay tower
    { __sim(120); const a0 = D.segs[0].A; walk(new P3(D.f2.x + (a0.x - D.f2.x) * 0.6, 0, D.f2.z + (a0.z - D.f2.z) * 0.6), 200); walk(new P3(a0.x, 0, a0.z), 100); for (const sg of D.segs) walk(new P3(sg.B.x, 0, sg.B.z), 160); walk(new P3(D.topC.x + 1.5, 0, D.topC.z + 1.5), 200); o.top = pl.grounded && Math.abs(pl.pos.y - D.topC.y) < 0.8; }
    __sim(30); o.guards = D.guards.length; for (const gg of D.guards) gg.die(G); __sim(30); const ch = D.chest.position; T.tp(ch.x, ch.y + 0.5, ch.z + 2); __sim(10); __sim(1, { press: ['interact'] }); __sim(30); await new Promise((res) => setTimeout(res, 80)); __sim(5); for (let w = 0; w < 900 && G.celeb; w++) __sim(1);
    o.done = !!s.barn.done && G.kickMul > 1; const sh = G.missions.shards['wool-barn']; o.shard = !!sh && !!s.solved['m-' + sh.id]; T.unplain(); return o; });
  check('the Bellwether Barn: the gate burnt, a puddle brings Bell under the loft and a bounce off her reaches it; the hearth floats the lumbs and you to the second loft; gusted along the plank into the fold, the stair comes down; the garrison; the Ramshorn Gloves', r.seen && r.gate && r.f1 && r.hearth && r.f2 && r.stair && r.top && r.guards === 6 && r.done && r.shard, JSON.stringify(r));
  // Trundlewick: carts roll on the rails under their own weight; a gust shoves one or throws the points; Tide fills a kettle,
  // Ember boils it and the cart runs under steam up any grade. East: steam up the incline to the beacon; gust the cart back
  // down, throw the points at the top, steam up again and the kicker throws you onto the needle (the blossom). North: Terra
  // props the broken span, a gust starts the cart over the trestle to the islet. West: gust both points of the yard and ride
  // the trunk down onto the viaduct. Bram's runaway cart: steam it up from the siding and it rolls home to the shed
  r = await ev(async () => { const G = __G, s = G.state, V = G.voyage, Tr = G.trun, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll', 'ring', 'year', 'tind', 'weir', 'wool', 'trun']; G.peace = true; o.found = !!s.wonders.trun;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'trun') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'trun'; T.plain();
    const P3 = pl.pos.constructor, cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, settle = () => { for (let i = 0; i < 150 && !pl.grounded; i++) __sim(1); };
    const fill = (c) => { const kp = Tr.kettleAt(c).clone(); T.tp(c.pos.x + 2.5, c.pos.y + 1, c.pos.z + 2); settle(); T.face(kp.x, kp.z); __sim(2); cast('tide'); __sim(40); return !!c.water; };
    const board = (c, ahead) => { pl.teleport(new P3(c.pos.x, c.pos.y + 1.5, c.pos.z)); settle(); const a = Tr.at(c.rail, Math.max(0, Math.min(c.rail.len, c.s + ahead)), new P3()); T.face(a.x, a.z); __cam.yaw = pl.yaw - Math.PI; __sim(2); return pl.standingOn === c.pf; };
    const ride = (c, max, stop) => { let still = 0; for (let i = 0; i < max; i++) { __sim(1); if (stop && stop()) break; still = Math.abs(c.v) < 0.05 ? still + 1 : 0; if (i > 90 && still > 20) break; } }; /* until it has stood still a moment (not just turned on a slope) */
    const lever = (i) => { const L = Tr.levers[i]; T.tp(L.pos.x + 2.5, L.pos.y + 1, L.pos.z + 2.5); settle(); T.face(L.pos.x, L.pos.z); __sim(2); cast('gale'); __sim(20); };
    const light = (i) => { const L = Tr.lamps[i]; T.face(L.lamp.top.x, L.lamp.top.z); __sim(2); cast('ember'); __sim(60); return !!s.trun.lamps[i]; };
    // east: the incline under steam
    { const c = Tr.carts[0]; o.eFill = fill(c); o.eOn = board(c, 6); cast('ember'); __sim(10); o.eSteam = c.steamT > 0; ride(c, 900); o.eTop = c.rail.id === 'T'; o.east = light(0);
      // back down, throw the points at the top, up again onto the kicker
      lever(2); o.sw2 = s.trun.sw[2]; { const q = c.pos, t = Tr.tan(c.rail, c.s, new P3()); T.tp(q.x + t.x * 2.6, q.y + 1, q.z + t.z * 2.6); settle(); T.face(q.x, q.z); __sim(2); cast('gale'); } /* from behind it, down the incline */ ride(c, 900); o.eDown = c.rail.id + '@' + Math.round(c.s);
      o.hot = c.fireT > 0; if (!o.hot) fill(c); board(c, 6); cast(o.hot ? 'tide' : 'ember'); __sim(10); o.eSteam2 = c.steamT > 0; /* water on a hot kettle is steam at once */ ride(c, 900, () => Tr.kickAt !== undefined); for (let i = 0; i < 200 && !G.quests.blossoms['trun-needle'].taken; i++) __sim(1); o.needle = !!G.quests.blossoms['trun-needle'].taken; }
    // north: prop the span, ride over the trestle
    { const c = Tr.carts[1], st = Tr.stump, e = Tr.nEdge; T.tp(e.x, e.y + 1, e.z + 1.5); settle(); T.face(st.x, st.z); __sim(2); cast('terra'); __sim(20); o.prop = Tr.propped();
      o.nOn = board(c, 5); cast('gale'); __sim(5); ride(c, 1500, () => c.off || c.s > c.rail.len - 0.5); o.nFell = c.off; o.north = light(1); o.mended = !!s.trun.mended; }
    // west: both points, the trunk, the viaduct
    { lever(0); lever(1); o.sw = s.trun.sw.slice(0, 2).join(''); const c = Tr.carts[2]; o.wOn = board(c, 5); cast('gale'); __sim(3); const seen = []; ride(c, 2400, () => { if (seen[seen.length - 1] !== c.rail.id) seen.push(c.rail.id); return false; }); o.wPath = seen.join('>'); o.west = light(2);
      fill(c); board(c, -5); cast('ember'); __sim(10); ride(c, 2400); o.wHome = c.rail.id === 'Y'; }
    // Bram's cart: the points back to the shed and the siding, steam it up, it rolls home
    { lever(0); lever(1); const b = Tr.carts[3]; fill(b); const kp = Tr.kettleAt(b); T.face(kp.x, kp.z); __sim(2); cast('ember'); for (let i = 0; i < 3600 && !s.trun.bram; i++) __sim(1); o.bram = !!s.trun.bram; for (let i = 0; i < 300 && !G.ui.dialogueActive(); i++) __sim(1); for (let w = 0; w < 60 && G.ui.dialogueActive(); w++) __sim(3, { press: w % 2 ? [] : ['confirm'] }); o.thanked = G.folk.done('bram'); }
    const hh = Tr.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart28; T.unplain(); return o; });
  check('Trundlewick: steam up the incline; the points at the top send the next run over the kicker onto the needle; Terra props the trestle; both points of the yard onto the viaduct; Bram\'s cart home; the Rail Heart',
    r.found && r.there && r.eSteam && r.eTop && r.east && r.needle && r.prop && !r.nFell && r.north && r.mended && r.west && r.wHome && r.bram && r.thanked && r.heart, JSON.stringify(r));

  // the Old Hauler: it runs its loop and turns every blow; a Terra pillar on its rails derails it, then ember
  r = await ev(() => { const G = __G, pl = G.player, s = G.state, o = {}; G.peace = false; const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, g = G.guardians.by.trun;
    g.since = G.time - 30; T.tp(g.home.x, g.home.y + 1, g.home.z + g.R + 3); for (let i = 0; i < 150 && !g.awake; i++) __sim(1); o.woke = g.awake; G.peace = true;
    for (let i = 0; i < 120; i++) __sim(1); { const hs = g.hitSphere(), h0 = g.hp; T.face(hs.x, hs.z); cast('ember'); __sim(30); o.shrug = h0 - g.hp < 0.5; }
    let derails = 0; for (let k = 0; k < 12 && !g.dead; k++) { pl.hp = pl.maxHp;
      if (g.offT <= 0) { let q = null; for (let i = 0; i < 600 && !(q = g.railAhead()); i++) { __sim(1); pl.hp = pl.maxHp; } if (!q) continue; T.face(q.x, q.z); __sim(1); cast('terra'); for (let i = 0; i < 300 && g.offT <= 0; i++) { __sim(1); pl.hp = pl.maxHp; } if (g.offT > 0) derails++; }
      if (g.offT > 0) for (let n = 0; n < 4 && g.offT > 0 && !g.dead; n++) { const hs = g.hitSphere(); T.face(hs.x, hs.z); __sim(1); cast('ember'); __sim(25); pl.hp = pl.maxHp; } }
    o.derails = derails; o.dead = g.dead; o.charm = !!s.guard.trun; return o; });
  check('the Old Hauler: its plate turns blows; a Terra pillar on its rails derails it, then ember', r.woke && r.shrug && r.derails >= 3 && r.dead && r.charm, JSON.stringify(r));

  // the Roundhouse east of Trundlewick: its carts are Trundlewick's own. Burn the brake cord from the cage and the cart
  // running down the chute hoists you to the first floor (and steamed back up, it brings the cage down); steam the spiral
  // cart and stop it beside the second floor with Terra on the corbel (unstopped, it runs off the broken end); a gust alone
  // cannot get the kettle-less wagon up the ramp, but the kettle cart steamed into it can, and the lip throws you onto the
  // water tower; the garrison, the Engineer's Goggles
  r = await ev(async () => { const G = __G, R = G.round, Tr = G.trun, pl = G.player, s = G.state, o = {}, P3 = pl.pos.constructor, y0 = R.y0, C = R.C; G.peace = true; T.plain();
    const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, settle = () => { for (let i = 0; i < 150 && !pl.grounded; i++) __sim(1); };
    const walk = (to, n = 120) => { for (let f = 0; f < n; f++) { T.face(to.x, to.z); const d = Math.hypot(pl.pos.x - to.x, pl.pos.z - to.z); __sim(1, { axes: { moveY: d > 0.5 ? -1 : 0 } }); if (d < 0.6 && pl.grounded) break; } };
    const board = (c, ahead) => { T.tp(c.pos.x, c.pos.y + 1.6, c.pos.z); settle(); const a = Tr.at(c.rail, Math.max(0, Math.min(c.rail.len, c.s + ahead)), new P3()); T.face(a.x, a.z); __cam.yaw = pl.yaw - Math.PI; __sim(2); return Tr.riding(c); };
    { const dx = R.from.x - C.x, dz = R.from.z - C.z, d = Math.hypot(dx, dz) || 1; T.tp(C.x + dx / d * 19, y0 + 2, C.z + dz / d * 19); settle(); walk(new P3(C.x + dx / d * 10, 0, C.z + dz / d * 10), 200); } o.seen = !!s.round.seen;
    // the cage goes up empty if you burn the cord from outside it; steam the cart back up and it comes down
    { T.tp(R.stake.x + 3, y0 + 1, R.stake.z + 3); settle(); T.face(R.stakeTop.x, R.stakeTop.z); __sim(2); cast('ember'); __sim(400); o.empty = R.cagePf.top - y0 > 8.5; const H = R.hoist, kp = Tr.kettleAt(H).clone();
      T.tp(H.pos.x + 2.5, H.pos.y + 1, H.pos.z + 2); settle(); T.face(kp.x, kp.z); __sim(2); cast('tide'); __sim(40); cast('ember'); for (let i = 0; i < 900 && !R.tied; i++) __sim(1); __sim(60); o.down = R.tied && R.cagePf.top - y0 < 0.5; }
    // the hoist: in the cage, burn the cord
    { const cg = R.cageAt; T.tp(cg.x, y0 + 1.5, cg.z); settle(); T.face(R.stakeTop.x, R.stakeTop.z); __sim(2); cast('ember'); __sim(400); walk(new P3(C.x + (cg.x - C.x) * 0.45, 0, C.z + (cg.z - C.z) * 0.45), 160); o.f1 = pl.grounded && Math.abs(pl.pos.y - (y0 + 9)) < 0.6; }
    // the spiral: unstopped, the cart runs off the broken end; stopped by a pillar on the corbel, it waits beside the second floor
    const L = R.lift; { board(L, 6); cast('tide'); __sim(40); cast('ember'); let off = false; for (let i = 0; i < 900 && !off; i++) { __sim(1); off = L.off; } o.broken = off; __sim(240); o.fell = pl.pos.y < y0 + 4 && !L.off && Math.abs(L.s - L.home.s) < 0.3;
      const cg = R.cageAt; T.tp(C.x + (cg.x - C.x) * 0.45, y0 + 10, C.z + (cg.z - C.z) * 0.45); settle(); }
    { board(L, 6); cast('tide'); __sim(40); o.lFull = !!L.water; cast('ember'); __sim(5); o.lSteam = L.steamT > 0; let cs = -1;
      for (let i = 0; i < 900; i++) { __sim(1); const cb = R.corbel, d = Math.hypot(cb.x - pl.pos.x, cb.z - pl.pos.z); if (cs < 0 && L.s < R.corbelS && d < 7.5 && Math.abs(cb.y - pl.pos.y) < 3) { cs = L.s; T.face(cb.x, cb.z); cast('terra'); } if (cs >= 0 && Math.abs(L.v) < 0.05 && i > 20) break; if (L.off) break; }
      o.stopped = !L.off && L.s > R.levelS - 3 && L.s < R.corbelS; walk(new P3(C.x + (pl.pos.x - C.x) * 0.5, 0, C.z + (pl.pos.z - C.z) * 0.5), 120); o.f2 = pl.grounded && Math.abs(pl.pos.y - (y0 + 18)) < 0.6; }
    // the wagon: a gust alone does not get it up the ramp; the kettle cart steamed into it does, and the lip throws you
    const W = R.wagon, K = R.kettleCart; { board(W, 6); cast('gale'); let th = false; for (let i = 0; i < 300; i++) { __sim(1); if (pl.cannonT > 0) th = true; } o.gustNo = !th && W.s < W.rail.len - 2; for (let i = 0; i < 400 && (Math.abs(W.s - W.home.s) > 0.3 || Math.abs(K.s - K.home.s) > 0.3); i++) __sim(1); }
    { board(W, 6); const kk = Tr.kettleAt(K).clone(); T.face(kk.x, kk.z); __sim(2); cast('tide'); __sim(40); o.kFull = !!K.water; cast('ember'); let th = false; for (let i = 0; i < 400; i++) { __sim(1); if (pl.cannonT > 0) th = true; if (th && pl.grounded) break; }
      o.thrown = th; o.top = pl.grounded && Math.abs(pl.pos.y - R.W.y) < 0.6; }
    __sim(30); o.guards = R.guards.length; for (const gg of R.guards) gg.die(G); __sim(30); const ch = R.chest.position; T.tp(ch.x, ch.y + 0.5, ch.z + 2); __sim(10); __sim(1, { press: ['interact'] }); __sim(30); await new Promise((res) => setTimeout(res, 80)); __sim(5); for (let w = 0; w < 900 && G.celeb; w++) __sim(1);
    o.done = !!s.round.done && G.reachMul > 1; const sh = G.missions.shards['trun-round']; o.shard = !!sh && !!s.solved['m-' + sh.id]; T.unplain(); return o; });
  check('the Roundhouse: the cord burnt from the cage hoists you, and steam brings the cage back; Terra on the corbel stops the spiral cart beside the second floor, and unstopped it runs off the broken end; a gust cannot push the wagon up the ramp, the kettle cart knocked into it does, and the lip throws you onto the water tower; the garrison; the Engineer\'s Goggles',
    r.seen && r.empty && r.down && r.f1 && r.broken && r.fell && r.lFull && r.lSteam && r.stopped && r.f2 && r.gustNo && r.kFull && r.thrown && r.top && r.guards === 6 && r.done && r.shard, JSON.stringify(r));

  // Lodemoor: a cool standing stone pulls iron within its ring (crates slide, slabs and the skiff float to its socket); ember
  // heats a stone and it lets go; Tide cools it. East: cool the forge stone, heat the stone holding the crate, and the crate
  // slides onto the first plate; gust the other crate to the third stone, and the portcullis rises. North: ride the skiff
  // from stone to stone across the sea stacks to the islet (Tide cools the hot stack stone). West: heat the keepers and their
  // slabs dock in the crag's sockets; cool the middle socket and gust the free slab in; climb. The arch: gust the slab you
  // ride until the lintel stone pulls it up. Feat: one Terra pillar holding all three of Hobb's chests; then cool his barrow
  // stone, heat the pillar, and they go to the barrow
  r = await ev(async () => { const G = __G, s = G.state, V = G.voyage, Lo = G.lode, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll', 'ring', 'year', 'tind', 'weir', 'wool', 'trun', 'lode']; G.peace = true; o.found = !!s.wonders.lode;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'lode') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'lode'; T.plain(); T.solo(null); /* a gloomling wandering by would steal the aim from the stones, about one run in two */
    const P3 = pl.pos.constructor, cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, iron = (k) => Lo.irons.find((q) => q.key === k), settle = (n = 400) => { for (let i = 0; i < n && Lo.inFlight(); i++) __sim(1); __sim(10); };
    const walk = (t, n = 400) => { for (let i = 0; i < n; i++) { if (Math.hypot(pl.pos.x - t.x, pl.pos.z - t.z) < 0.6) return true; T.face(t.x, t.z); __sim(1, { axes: { moveY: -1 } }); } return false; };
    const light = (i) => { const b = Lo.lamps[i].lamp.top; T.face(b.x, b.z); __sim(2); cast('ember'); __sim(60); return !!s.lode.lamps[i]; };
    // east: the court
    { const { A, B, C } = Lo.courtStones, c1 = iron('crate1'), c2 = iron('crate2');
      T.tp(B.pos.x - 7, B.pos.y + 1, B.pos.z - 3); __sim(5); T.face(B.pos.x, B.pos.z); __sim(2); cast('tide'); __sim(80); o.eCool = !B.hot;
      T.tp(A.pos.x - 6, A.pos.y + 1, A.pos.z + 2); __sim(5); T.face(A.pos.x, A.pos.z); __sim(2); cast('ember'); __sim(30); settle(); o.plate0 = Lo.plates[0].down;
      for (let k = 0; k < 3 && c2.held !== C; k++) { const dx = C.pos.x - c2.pos.x, dz = C.pos.z - c2.pos.z, d = Math.hypot(dx, dz); T.tp(c2.pos.x - dx / d * 3.5, c2.pos.y + 0.5, c2.pos.z - dz / d * 3.5); __sim(3); T.face(c2.pos.x, c2.pos.z); __sim(2); cast('gale'); __sim(90); }
      settle(); o.plate1 = Lo.plates[1].down; for (let i = 0; i < 240 && Lo.gateK <= 0.75; i++) __sim(1); o.gate = Lo.gateK > 0.75; const g = Lo.gate; T.tp(g.x - 6, Lo.court.y + 1, g.z); __sim(5); o.inside = walk(new P3(g.x + 4, 0, g.z), 300); o.east = light(0); }
    // north: the skiff ferry
    { const F = Lo.ferry, sk = iron('skiff'); T.tp(sk.pos.x, sk.pos.y + 1.2, sk.pos.z); __sim(20); o.aboard = Lo.rider() === sk; const at = [];
      const hop = (from, to, tide) => { if (tide) { T.face(to.pos.x, to.pos.z); __sim(2); cast('tide'); __sim(70); } cast('ember'); __sim(20); for (let i = 0; i < 600 && sk.held !== to; i++) __sim(1); for (let k = 0; k < 200 && sk.moving; k++) __sim(1); __sim(20); at.push((sk.held ? sk.held.key : '-') + (Lo.rider() === sk ? '' : '!')); };
      hop(F.D0, F.B1); hop(F.B1, F.B2, true); hop(F.B2, F.N); o.ferry = at.join('>'); const b = Lo.lamps[1].lamp.top; for (let i = 0; i < 200 && Math.hypot(pl.pos.x - b.x, pl.pos.z - b.z) > 5; i++) { T.face(b.x, b.z); __sim(1, { axes: { moveY: -1 } }); } o.north = light(1); }
    // west: the iron stair up the crag
    { const [S0, S1, S2] = Lo.sockets, [K0, K1] = Lo.keepers, Kc = Lo.crag;
      for (const K of [K0, K1]) { T.tp(K.pos.x + 5, K.pos.y + 1, K.pos.z + (K === K0 ? -2 : 2)); __sim(5); T.face(K.pos.x, K.pos.z); __sim(2); cast('ember'); __sim(20); settle(); }
      const ap = Lo.aimPt(S1); T.tp(Kc.x + 17, K0.pos.y + 1, Kc.z + 1); __sim(5); T.face(ap.x, ap.z); __sim(2); cast('tide'); __sim(80);
      const s2 = iron('slab2'); for (let k = 0; k < 3 && !s2.held; k++) { const dx = Kc.x - s2.pos.x, dz = Kc.z - s2.pos.z, d = Math.hypot(dx, dz); T.tp(s2.pos.x - dx / d * 3.5, s2.pos.y + 0.5, s2.pos.z - dz / d * 3.5); __sim(3); T.face(s2.pos.x, s2.pos.z); __sim(2); cast('gale'); __sim(120); }
      settle(); o.sockets = Lo.sockets.filter((m) => m.held && m.held.pos.distanceTo(m.dock) < 0.2).length;
      const steps = Lo.sockets.map((m) => m.held).filter(Boolean).sort((a, b) => a.pos.y - b.pos.y); T.tp(steps[0].pos.x + 3.5, steps[0].pos.y - 1.5, steps[0].pos.z); __sim(10);
      const hopTo = (t, ok) => { for (let tries = 0; tries < 4; tries++) { for (let i = 0; i < 200; i++) { const d = Math.hypot(pl.pos.x - t.x, pl.pos.z - t.z); if (ok()) return true; T.face(t.x, t.z); if (pl.grounded && d < (pl.standingOn ? 4.2 : 3.2)) break; __sim(1, { axes: { moveY: -1 } }); }
          T.face(t.x, t.z); __sim(1, { press: ['jump'], held: ['jump'], axes: { moveY: -1 } }); for (let k = 0; k < 70; k++) { const d = Math.hypot(pl.pos.x - t.x, pl.pos.z - t.z); T.face(t.x, t.z); __sim(1, { held: k < 14 ? ['jump'] : [], axes: { moveY: d > 0.4 ? -1 : 0 } }); if (pl.grounded && k > 5) break; } __sim(5); if (ok()) return true; } return ok(); };
      o.climb = steps.map((it) => hopTo(it.pos, () => pl.standingOn === it.pf)).filter(Boolean).length; o.top = hopTo(new P3(Lo.lamps[2].pos.x + 2.5, Lo.cragTop, Lo.lamps[2].pos.z), () => pl.grounded && pl.pos.y > Lo.cragTop - 0.3); o.west = light(2); }
    // the arch: ride the slab, gust it until the lintel stone has it
    { const sl = iron('slabA'), L = Lo.lintel, A = Lo.arch; T.tp(sl.pos.x, sl.pos.y + 1.2, sl.pos.z); __sim(20);
      for (let k = 0; k < 6 && sl.held !== L; k++) { T.face(L.dock.x, L.dock.z); __sim(2); cast('gale'); for (let i = 0; i < 90 && sl.held !== L; i++) __sim(1); } for (let i = 0; i < 400 && (sl.moving || sl.pos.distanceTo(L.dock) > 0.1); i++) __sim(1); __sim(10); o.lifted = sl.held === L && Lo.rider() === sl;
      for (let i = 0; i < 120 && !s.blossoms?.['lode-arch']; i++) { T.face(A.x, A.z); __sim(1, { axes: { moveY: Math.hypot(pl.pos.x - A.x, pl.pos.z - A.z) > 0.3 ? -1 : 0 } }); } __sim(30); o.arch = !!(s.blossoms && s.blossoms['lode-arch']); }
    // Hobb's chests: a pillar among them is the feat; then cool the barrow, heat the pillar
    { const Hb = Lo.hobb, H = Hb.H, cx = Hb.chests.reduce((a, c) => a + c.pos.x, 0) / 3, cz = Hb.chests.reduce((a, c) => a + c.pos.z, 0) / 3; T.tp(cx, Hb.chests[1].pos.y + 1, cz + 5); __sim(5); T.face(cx, cz); __sim(2); cast('terra');
      for (let i = 0; i < 200 && !s.solved['m-lode-feat']; i++) __sim(1); o.feat = !!s.solved['m-lode-feat'] || !!G.missions.done?.('lode', 'feat'); for (let w = 0; w < 400 && G.celeb; w++) __sim(1);
      T.tp(H.pos.x + 4, H.pos.y + 1, H.pos.z - 3); __sim(5); T.face(H.pos.x, H.pos.z); __sim(2); cast('tide'); __sim(80); const pil = G.spells.pillars.find((q) => q.life > 0 && Hb.chests.some((c) => c.held && c.held.pillar === q));
      if (pil) { T.tp(pil.x + 5, pil.top, pil.z + 2); __sim(5); T.face(pil.x, pil.z); __sim(2); cast('ember'); } for (let i = 0; i < 600 && !s.lode.hobb; i++) __sim(1); o.hobb = !!s.lode.hobb;
      for (let i = 0; i < 300 && !G.ui.dialogueActive() && !G.folk.done('hobb'); i++) __sim(1); for (let w = 0; w < 60 && G.ui.dialogueActive(); w++) __sim(3, { press: w % 2 ? [] : ['confirm'] }); for (let w = 0; w < 400 && G.celeb; w++) __sim(1); o.thanked = G.folk.done('hobb'); }
    T.unsolo(); const hh = Lo.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart29; __sim(60); o.chief = !s.solved['m-lode-chief'] && !!G.missions.chiefs.lode && !G.missions.chiefs.lode.dead; /* the dawn does not take the chief */ T.unplain(); return o; });
  check('Lodemoor: cool and heat the stones and the crates slide onto the plates; the skiff from stone to stone to the islet; the keepers\' slabs and a gusted one make a stair up the crag; the lintel stone lifts the slab you ride; one pillar holds Hobb\'s three chests, then his barrow takes them; the Lode Heart, and its chief outlives the dawn',
    r.found && r.there && r.eCool && r.plate0 && r.plate1 && r.gate && r.inside && r.east && r.aboard && r.ferry === 'B1>B2>N' && r.north && r.sockets === 3 && r.climb === 3 && r.top && r.west && r.lifted && r.arch && r.feat && r.hobb && r.thanked && r.heart && r.chief, JSON.stringify(r));

  // the Iron Ram: every blow rings off it; cool one of the stones round its field and it is dragged in and pinned, then ember
  r = await ev(() => { const G = __G, pl = G.player, s = G.state, o = {}; G.peace = false; const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, g = G.guardians.by.lode;
    g.since = G.time - 30; T.tp(g.home.x + 10, g.home.y + 1, g.home.z + 2); for (let i = 0; i < 150 && !g.awake; i++) __sim(1); o.woke = g.awake;
    { const hs = g.hitSphere(); T.face(hs.x, hs.z); __sim(2); cast('ember'); __sim(30); o.shrug = g.maxHp - g.hp < 0.5; }
    let pins = 0; for (let c = 0; c < 6 && !g.dead; c++) { pl.hp = pl.maxHp; const st = g.stones().filter((m) => m.hot).sort((a, b) => a.pos.distanceTo(pl.pos) - b.pos.distanceTo(pl.pos))[0]; if (!st) break;
      T.tp(st.pos.x + (st.pos.x - g.home.x) * 0.35, st.pos.y + 1, st.pos.z + (st.pos.z - g.home.z) * 0.35); __sim(3); T.face(st.pos.x, st.pos.z); __sim(2); cast('tide'); __sim(40);
      for (let i = 0; i < 900 && !g.open; i++) { __sim(1); pl.hp = pl.maxHp; } if (g.open) pins++;
      for (let k = 0; k < 4 && g.open && !g.dead; k++) { const hs = g.hitSphere(); T.face(hs.x, hs.z); __sim(2); cast('ember'); __sim(25); pl.hp = pl.maxHp; } for (let k = 0; k < 120 && g.open; k++) __sim(1); }
    G.peace = true; o.pins = pins; o.dead = g.dead; o.charm = !!s.guard.lode; return o; });
  check('the Iron Ram: blows ring off it; a cooled stone of its field drags it in and pins it, then ember', r.woke && r.shrug && r.pins >= 3 && r.dead && r.charm, JSON.stringify(r));

  // the Lodestar east of Lodemoor: the lift (cool the socket's fire, heat the stone under you), a pillar on the ring draws the hanging slabs into a stair, the ladder of sockets round the needle, the garrison, the Brooch
  r = await ev(async () => { const G = __G, D = G.lstar, Lo = G.lode, pl = G.player, s = G.state, o = {}, P3 = pl.pos.constructor; G.peace = true; T.plain(); const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); };
    for (const q of G.spells.pillars) q.life = 0; __sim(20);
    const settle = (n = 400) => { for (let i = 0; i < n && Lo.inFlight(); i++) __sim(1); __sim(10); };
    const hopTo = (t, ok) => { for (let tries = 0; tries < 4; tries++) { for (let i = 0; i < 200; i++) { const d = Math.hypot(pl.pos.x - t.x, pl.pos.z - t.z); if (ok()) return true; T.face(t.x, t.z); if (pl.grounded && d < (pl.standingOn ? 4.2 : 3.2)) break; __sim(1, { axes: { moveY: -1 } }); }
      T.face(t.x, t.z); __sim(1, { press: ['jump'], held: ['jump'], axes: { moveY: -1 } }); for (let k = 0; k < 70; k++) { const d = Math.hypot(pl.pos.x - t.x, pl.pos.z - t.z); T.face(t.x, t.z); __sim(1, { held: k < 14 ? ['jump'] : [], axes: { moveY: d > 0.4 ? -1 : 0 } }); if (pl.grounded && k > 5) break; } __sim(5); if (ok()) return true; } return ok(); };
    const y0 = D.y0, A = D.liftA, B = D.liftB, sl = D.lift;
    { const fr = D.from; T.tp(fr.x - D.dir.x * 2, fr.y + 1, fr.z - D.dir.z * 2); __sim(30); }
    // the lift: heating the stone under you while the socket burns does nothing; put its fire out, then heat
    { T.tp(sl.pos.x, sl.pos.y + 1.2, sl.pos.z); __sim(20); cast('ember'); __sim(20); settle(); o.stuck = sl.held !== B && pl.pos.y < y0 + 3; A.hot = false; Lo.look(A); __sim(60);
      const bw = B.bowl.obj.position; T.tp(bw.x - 5, y0 + 1, bw.z - 2); __sim(10); T.face(bw.x, bw.z); __sim(2); cast('tide'); __sim(60); o.bCool = !B.hot;
      T.tp(sl.pos.x, sl.pos.y + 1.2, sl.pos.z); __sim(20); cast('ember'); __sim(20); settle(); o.up = sl.held === B && Lo.rider() === sl && pl.pos.y > y0 + 7.5; }
    // the first floor: a pillar on the ring draws both slabs into a stair
    { const m = D.mark; o.f1 = hopTo(new P3(m.x - D.dir.x * 3, 0, m.z - D.dir.z * 3), () => pl.grounded && !pl.standingOn?.iron && Math.abs(pl.pos.y - (y0 + 8)) < 0.4); o.seen = !!s.lstar.seen;
      const st = new P3(m.x - D.dir.x * 4.5, 0, m.z - D.dir.z * 4.5); for (let i = 0; i < 300 && Math.hypot(pl.pos.x - st.x, pl.pos.z - st.z) > 0.5; i++) { T.face(st.x, st.z); __sim(1, { axes: { moveY: -1 } }); }
      T.face(m.x + D.dir.x * 5, m.z + D.dir.z * 5); __sim(3); cast('terra'); __sim(20); settle(); o.stair = D.stair.every((q) => q.held?.pillar);
      const [s0, s1] = D.stair.slice().sort((a, b) => a.pos.y - b.pos.y); o.s0 = hopTo(s0.pos, () => pl.standingOn === s0.pf); o.s1 = hopTo(s1.pos, () => pl.standingOn === s1.pf);
      const n = D.needle; o.f2 = hopTo(new P3(n.x - D.dir.x * 4.5, 0, n.z - D.dir.z * 4.5), () => pl.grounded && Math.abs(pl.pos.y - (y0 + 15)) < 0.4); }
    // the ladder: cool the burning arm from the floor, ride, heat each socket in turn
    { const R2 = D.rungs[2], bw = R2.bowl.obj.position; T.face(bw.x, bw.z); __sim(2); cast('tide'); __sim(60); o.r2Cool = !R2.hot;
      const ld = D.ladder; for (let i = 0; i < 400 && !(pl.standingOn === ld.pf && Math.hypot(pl.pos.x - ld.pos.x, pl.pos.z - ld.pos.z) < 0.5); i++) { T.face(ld.pos.x, ld.pos.z); __sim(1, { axes: { moveY: -1 } }); } __sim(20);
      let rung = 0; for (let k = 0; k < 3; k++) { cast('ember'); __sim(20); settle(); if (ld.held?.rung === k + 1) rung++; } o.rungs = rung;
      const ch = D.chest.position; o.top = hopTo(new P3(ch.x, 0, ch.z), () => pl.grounded && pl.pos.y > y0 + 24.8 && !pl.standingOn?.iron); }
    __sim(30); o.guards = D.guards.length; for (const g of D.guards) if (!g.dead) g.die(G); __sim(30); const ch = D.chest.position; T.tp(ch.x + 1.8, ch.y + 0.5, ch.z); __sim(10); T.face(ch.x, ch.z); __sim(2); __sim(1, { press: ['interact'] }); __sim(30); await new Promise((res) => setTimeout(res, 80)); __sim(5); for (let w = 0; w < 900 && G.celeb; w++) __sim(1);
    o.done = !!s.lstar.done && G.lodestar; const sh = G.missions.shards['lode-lstar']; o.shard = !!sh && !!s.solved['m-' + sh.id];
    const fr = D.from; T.tp(fr.x - D.dir.x * 30, fr.y + 1, fr.z - D.dir.z * 30); const nx0 = __G.atlas.next, goal = __G.lode.lamps?.[0]?.pos || __G.lode.heart.pos; __G.atlas.next = () => ({ at: goal.clone(), text: 'test' }); D.guideT = 0; /* a goal on this world, whatever the story says */ __sim(60); o.beam = D.guideBeam.visible; __G.atlas.next = nx0; T.unplain(); return o; });
  check('the Lodestar: heat the stone under the lift only once the socket\'s fire is out; a pillar on the ring draws the hanging slabs into a stair; the ladder of sockets round the needle, the burning arm cooled first; the garrison; the Lodestar Brooch\'s beam',
    r.seen && r.stuck && r.bCool && r.up && r.f1 && r.stair && r.s0 && r.s1 && r.f2 && r.r2Cool && r.rungs === 3 && r.top && r.guards === 6 && r.done && r.shard && r.beam, JSON.stringify(r));

  // Slipdale: soft clay columns lean a step for each gust until they rest on something, bake hard with ember, soften with
  // Tide, give under you while soft, and Terra raises one on an empty bed. East: walk on a soft one and it slumps; raise it,
  // bake it mid-lean (the feat), soften it, lean it onto the mesa's rim, bake, walk up. North: raise one at the edge and lay it
  // across to the islet. West: soften the baked one, stand it up, lean it onto the stack; on the stack raise one and lay it out
  // over the islet; the islet's own leans back onto the stack. The blossom: exactly two steps over. Ottilie's jugs; the heart.
  r = await ev(async () => { const G = __G, s = G.state, V = G.voyage, Sl = G.slip, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll', 'ring', 'year', 'tind', 'weir', 'wool', 'trun', 'lode', 'slip']; G.peace = true; o.found = !!s.wonders.slip;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'slip') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'slip'; T.plain();
    const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, P3 = pl.pos.constructor;
    const walkAlong = (c, goal, ok, n = 600) => { const a = c.ramp.a, b = c.ramp.b, L = Math.hypot(b.x - a.x, b.z - a.z), ux = (b.x - a.x) / L, uz = (b.z - a.z) / L; T.tp(a.x - ux * 4.5, c.bed.y + 1, a.z - uz * 4.5); __sim(10);
      for (let i = 0; i < n && !ok(); i++) { const t = pl.pos, k = (t.x - a.x) * ux + (t.z - a.z) * uz; T.face(k < L + 1 ? a.x + ux * (k + 3) : goal.x, k < L + 1 ? a.z + uz * (k + 3) : goal.z); __sim(1, { axes: { moveY: -1 } }); } return ok(); };
    const lightAt = (i) => { const l = Sl.lamps[i], d = Math.hypot(pl.pos.x - l.pos.x, pl.pos.z - l.pos.z); if (d < 6) { const ux = (pl.pos.x - l.pos.x) / (d || 1), uz = (pl.pos.z - l.pos.z) / (d || 1); for (let j = 0; j < 120 && Math.hypot(pl.pos.x - l.pos.x, pl.pos.z - l.pos.z) < 6.5; j++) { T.face(pl.pos.x + ux, pl.pos.z + uz); __sim(1, { axes: { moveY: -1 } }); } }
      T.face(l.pos.x, l.pos.z); __sim(2); cast('ember'); __sim(60); return !!s.slip.lamps[i]; };
    const gusts = (c, n) => { for (let k = 0; k < n; k++) { cast('gale'); __sim(50); } return c.lean; }, at = (c, back, side = 0) => { T.tp(c.bed.x - c.dir.x * back + c.dir.z * side, c.bed.y + 1, c.bed.z - c.dir.z * back - c.dir.x * side); __sim(10); T.face(c.bed.x, c.bed.z); __sim(2); };
    const onTop = (I, r) => () => pl.grounded && pl.pos.y > I.cy - 0.3 && Math.hypot(pl.pos.x - I.cx, pl.pos.z - I.cz) < r;
    // east
    { const c = Sl.colE; at(c, 5); gusts(c, 2); o.walkable = c.ramp.w > 0; const a = c.ramp.a; T.tp(a.x - c.dir.x * 1.5, c.bed.y + 1, a.z - c.dir.z * 1.5); __sim(10);
      for (let i = 0; i < 200 && c.state === 'up'; i++) { T.face(Sl.mesa.x, Sl.mesa.z); __sim(1, { axes: { moveY: -1 } }); } o.slump = c.state === 'mound';
      __sim(30); at(c, 5); cast('terra'); __sim(60); o.raised = c.state === 'up' && c.k === 1 && c.lean === 0;
      cast('gale'); __sim(3); const mid = c.moving; cast('ember'); for (let i = 0; i < 30 && c.soft; i++) __sim(1); o.caught = mid && !c.soft && c.lean > 0.02 && c.lean < Math.PI / 8 - 0.02;
      for (let i = 0; i < 200 && !s.solved['m-slip-feat']; i++) __sim(1); o.feat = !!s.solved['m-slip-feat']; for (let w = 0; w < 400 && G.celeb; w++) __sim(1);
      at(c, 5); const l0 = c.lean; cast('gale'); __sim(20); o.hard = Math.abs(c.lean - l0) < 0.01; cast('tide'); __sim(40); o.softened = c.soft; gusts(c, 3); o.rest = c.rest; cast('ember'); __sim(40);
      o.east = walkAlong(c, Sl.mesa, () => pl.grounded && pl.pos.y > Sl.mesaTop - 0.3 && !Sl.riding(c)) && lightAt(0); }
    // north
    { const c = Sl.colN; at(c, 5); cast('terra'); __sim(60); gusts(c, 4); o.nRest = c.rest; cast('ember'); __sim(40); const L = Sl.lamps[1].pos;
      o.north = walkAlong(c, L, () => pl.grounded && pl.pos.z < L.z + 12 && !Sl.riding(c)) && lightAt(1); }
    // west
    { const c = Sl.colW, SI = Sl.stackI; at(c, -6); cast('tide'); __sim(40); o.wSoft = c.soft; cast('gale'); __sim(50); o.wUp = c.lean < 0.02;
      gusts(c, 4); o.wRest = c.rest && c.dir.x < -0.9; cast('ember'); __sim(40); o.stack = walkAlong(c, new P3(SI.cx, 0, SI.cz), onTop(SI, 5.5));
      const cs = Sl.colS; at(cs, 3.5); cast('terra'); __sim(60); at(cs, 3.5); gusts(cs, 4); cast('ember'); __sim(40); const L = Sl.lamps[2].pos;
      o.out = walkAlong(cs, L, () => pl.grounded && pl.pos.y < cs.bed.y - 5 && Math.hypot(pl.pos.x - L.x, pl.pos.z - L.z) < 12, 700); o.west = lightAt(2);
      const cb = Sl.colB; at(cb, 5); gusts(cb, 3); o.bRest = cb.rest; cast('ember'); __sim(40); o.back = walkAlong(cb, new P3(SI.cx, 0, SI.cz), onTop(SI, 5.5)); }
    // the blossom: two steps, no more
    { const c = Sl.colX; at(c, 5); gusts(c, 2); cast('ember'); __sim(40); o.two = Math.abs(c.lean - Math.PI / 4) < 0.02; walkAlong(c, Sl.blossomAt, () => !!s.blossoms?.['slip-high'], 400); o.blossom = !!s.blossoms?.['slip-high']; }
    // Ottilie: wet, throw, fire
    { const wh = Sl.ott; for (const w of wh) { const ix = Sl.isl.cx - w.pos.x, iz = Sl.isl.cz - w.pos.z, il = Math.hypot(ix, iz); T.tp(w.pos.x + ix / il * 4, w.pos.y + 0.5, w.pos.z + iz / il * 4); /* from the island side */ __sim(10); T.face(w.pos.x, w.pos.z); __sim(2); cast('tide'); __sim(40); cast('gale'); __sim(40); cast('ember'); __sim(40); }
      o.jugs = wh.filter((w) => w.st === 'fired').length; o.ott = !!s.slip.ott; for (let i = 0; i < 300 && !G.ui.dialogueActive() && !G.folk.done('ottilie'); i++) __sim(1); for (let w = 0; w < 60 && G.ui.dialogueActive(); w++) __sim(3, { press: w % 2 ? [] : ['confirm'] }); for (let w = 0; w < 400 && G.celeb; w++) __sim(1); o.thanked = G.folk.done('ottilie'); }
    const hh = Sl.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart30; T.unplain(); return o; });
  check('Slipdale: a gust leans soft clay until it rests on something, ember bakes it (once mid-lean: the feat), Tide softens it, it slumps under you, Terra raises one on a bed; columns onto the mesa, across to the north islet, onto the stack and out to the west islet and back; the blossom at two steps; Ottilie\'s jugs; the Kiln Heart',
    r.found && r.there && r.walkable && r.slump && r.raised && r.caught && r.feat && r.hard && r.softened && r.rest && r.east && r.nRest && r.north && r.wSoft && r.wUp && r.wRest && r.stack && r.out && r.west && r.bRest && r.back && r.two && r.blossom && r.jugs === 3 && r.thanked && r.heart, JSON.stringify(r));

  // the Daubgiant: blows sink into soft clay; ember bakes it hard and brittle, then anything cracks it; Tide softens it again
  r = await ev(async () => { const G = __G, pl = G.player, s = G.state, o = {}; G.peace = false; const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, g = G.guardians.by.slip;
    g.since = G.time - 30; T.tp(g.home.x + 10, g.home.y + 1, g.home.z + 2); for (let i = 0; i < 150 && !g.awake; i++) __sim(1); o.woke = g.awake;
    { const hs = g.hitSphere(); T.face(hs.x, hs.z); __sim(2); cast('gale'); __sim(30); o.shrug = g.maxHp - g.hp < 0.5; }
    { const hs = g.hitSphere(); T.face(hs.x, hs.z); __sim(2); cast('ember'); __sim(25); o.baked = g.open; T.face(g.hitSphere().x, g.hitSphere().z); __sim(2); cast('tide'); __sim(30); o.wet = !g.open && g.hp === g.maxHp; }
    let bakes = 0; for (let c = 0; c < 8 && !g.dead; c++) { pl.hp = pl.maxHp; const hs = g.hitSphere(); T.tp(hs.x + 7, g.pos.y + 1, hs.z + 1); __sim(3); T.face(hs.x, hs.z); __sim(2); cast('ember'); __sim(25); if (g.open) bakes++;
      for (let k = 0; k < 4 && g.open && !g.dead; k++) { const h2 = g.hitSphere(); T.face(h2.x, h2.z); __sim(2); cast('ember'); __sim(25); pl.hp = pl.maxHp; } for (let k = 0; k < 300 && g.open; k++) { __sim(1); pl.hp = pl.maxHp; } }
    o.bakes = bakes; o.dead = g.dead; o.charm = !!s.guard.slip;
    // the Daub Charm: a dodge leaves a clay double, and a gloomling near it goes for it
    const worn = s.charms.slice(); s.charms = ['daub']; const { Gloomling } = await import('./src/entities.js'), sp = g.home.clone().setX(g.home.x + 30); sp.y = G.groundAt ? G.groundAt(sp.x, sp.z, sp.y + 4) : sp.y;
    const gl = new Gloomling(sp, G.scene, 'slip'); gl.fearless = true; gl.obj.userData.level = 'slip'; G.gloomlings.push(gl); G.peace = false; /* fearless: the woken isle is all light */
    pl.hp = pl.maxHp; T.tp(gl.pos.x + 6, gl.pos.y + 1, gl.pos.z); __sim(10); __sim(1, { press: ['dodge'], axes: { moveX: 1 } }); __sim(1); o.decoy = !!G.decoy; const dp = G.decoy?.pos.clone(); T.tp(gl.pos.x + 14, gl.pos.y + 1, gl.pos.z + 9);
    __sim(50); pl.hp = pl.maxHp; o.drawn = dp ? Math.hypot(gl.pos.x - dp.x, gl.pos.z - dp.z) < 2 && Math.hypot(gl.pos.x - pl.pos.x, gl.pos.z - pl.pos.z) > 8 : false; /* at the double, not at you */ gl.dead = true; gl.obj.visible = false;
    G.peace = true; s.charms = worn; return o; });
  check('the Daubgiant: blows sink into soft clay; ember bakes it brittle and anything cracks it; Tide softens it; the Daub Charm\'s clay double draws gloomlings',
    r.woke && r.shrug && r.baked && r.wet && r.bakes >= 3 && r.dead && r.charm && r.decoy && r.drawn, JSON.stringify(r));

  // the Bottle Kiln: the hearth sets soft clay near it in a few breaths. Raise a column by it and wait: it sets upright.
  // Soften it, put the fire out, lean it onto the first floor's rim at leisure, and the rekindled hearth sets it there.
  // Ride a column raised under your own feet up to the second floor. Leaned at the chimney, the column rests on the baked
  // post in its way; soften the post and knock it flat, and the column leans on onto the chimney's rim. The Kiln Mitts.
  r = await ev(async () => { const G = __G, s = G.state, D = G.skiln, Sl = G.slip, pl = G.player, o = {}, y0 = D.y0; G.peace = true; T.plain(); const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); };
    const walkAlong = (c, goal, ok, n = 600) => { const a = c.ramp.a, b = c.ramp.b, L = Math.hypot(b.x - a.x, b.z - a.z), ux = (b.x - a.x) / L, uz = (b.z - a.z) / L; T.tp(a.x - ux * 4.5, c.bed.y + 1, a.z - uz * 4.5); __sim(10);
      for (let i = 0; i < n && !ok(); i++) { const t = pl.pos, k = (t.x - a.x) * ux + (t.z - a.z) * uz; T.face(k < L + 1 ? a.x + ux * (k + 3) : goal.x, k < L + 1 ? a.z + uz * (k + 3) : goal.z); __sim(1, { axes: { moveY: -1 } }); } return ok(); };
    // the hearth
    { const c = D.colG; T.tp(c.bed.x - c.dir.x * 4, c.bed.y + 1, c.bed.z - c.dir.z * 4); __sim(10); T.face(c.bed.x, c.bed.z); __sim(2); cast('terra'); for (let i = 0; i < 500 && c.soft; i++) __sim(1); o.setUp = !c.soft && c.lean < 0.02;
      cast('tide'); __sim(40); const h = D.hearth.top; T.tp(h.x - D.dir.x * 5, h.y + 1, h.z - D.dir.z * 5); __sim(10); T.face(h.x, h.z); __sim(2); cast('tide'); __sim(40); o.out = !D.hearth.lit && c.soft; /* the column stands between you and the hearth: douse it from the side */
      T.tp(c.bed.x - c.dir.x * 4, c.bed.y + 1, c.bed.z - c.dir.z * 4); __sim(10);
      for (let k = 0; k < 3; k++) { T.face(c.bed.x, c.bed.z); __sim(2); cast('gale'); __sim(90); } o.rest = c.rest && c.soft && c.lean > 0.8; for (let i = 0; i < 1200 && c.soft; i++) __sim(1); o.relit = D.hearth.lit && !c.soft && c.lean > 0.8;
      o.f1 = walkAlong(c, D.f1, () => pl.grounded && Math.abs(pl.pos.y - (y0 + 8)) < 0.4 && Math.hypot(pl.pos.x - D.f1.x, pl.pos.z - D.f1.z) < 6.5 && !Sl.riding(c)); __sim(5); o.seen = !!s.skiln.seen; }
    // the first floor: a column raised under your feet
    { const c = D.colR; for (let i = 0; i < 300 && Math.hypot(pl.pos.x - c.bed.x, pl.pos.z - c.bed.z) > 0.4; i++) { T.face(c.bed.x, c.bed.z); __sim(1, { axes: { moveY: -1 } }); } __sim(5);
      cast('terra'); for (let i = 0; i < 80 && c.state !== 'up'; i++) __sim(1); o.lifted = c.state === 'up' && pl.pos.y > y0 + 14.8; const f2 = D.f2; for (let i = 0; i < 40; i++) { T.face(f2.x, f2.z); __sim(1, { axes: { moveY: -1 } }); } __sim(30);
      o.f2 = pl.grounded && Math.abs(pl.pos.y - (y0 + 15)) < 0.4; }
    // the second floor: the post stops it short; soften the post, knock it flat, lean on
    { const P = D.post, c = D.colT, behind = () => { T.tp(c.bed.x - D.dir.x * 4, y0 + 16, c.bed.z - D.dir.z * 4); __sim(10); T.face(c.bed.x, c.bed.z); __sim(2); };
      behind(); for (let k = 0; k < 3; k++) { cast('gale'); __sim(50); } o.blocked = c.rest && c.lean > 0.3 && c.lean < 0.7 && c.ramp.w < 0;
      T.tp(P.bed.x - D.side.x * 4, y0 + 16, P.bed.z - D.side.z * 4); __sim(10); T.face(P.bed.x, P.bed.z); __sim(2); cast('tide'); __sim(40); o.pSoft = P.soft; for (let k = 0; k < 4; k++) { cast('gale'); __sim(50); } o.flat = P.lean > 1.3;
      behind(); for (let k = 0; k < 2; k++) { cast('gale'); __sim(50); } o.onChim = c.rest && c.lean > 0.75 && c.lean < 0.95; cast('ember'); __sim(40);
      o.top = walkAlong(c, D.chim, () => pl.grounded && pl.pos.y > y0 + 22.7 && !Sl.riding(c)); }
    __sim(30); o.guards = D.guards.length; for (const g of D.guards) if (!g.dead) g.die(G); __sim(30); const ch = D.chest.position; T.tp(ch.x + 1.8, ch.y + 0.5, ch.z); __sim(10); T.face(ch.x, ch.z); __sim(2); __sim(1, { press: ['interact'] }); __sim(30); await new Promise((res) => setTimeout(res, 80)); __sim(5); for (let w = 0; w < 900 && G.celeb; w++) __sim(1);
    o.done = !!s.skiln.done && G.kilnMitts; const sh = G.missions.shards['slip-skiln']; o.shard = !!sh && !!s.solved['m-' + sh.id];
    // the Kiln Mitts: a ground pound sets the ground alight
    { const f0 = G.spells.fireAt; let hits = 0; G.spells.fireAt = function (...a) { hits++; return f0.apply(this, a); }; const fr = D.from; T.tp(fr.x, fr.y + 1, fr.z); __sim(20); __sim(1, { press: ['jump'], held: ['jump'] }); __sim(14, { held: ['jump'] }); __sim(1, { press: ['dodge'] }); __sim(60); G.spells.fireAt = f0; o.mitts = hits > 0; }
    T.unplain(); return o; });
  check('the Bottle Kiln: the hearth sets a column upright unless you are quick; soften it, douse the fire, lean it and the rekindled hearth sets it on the rim; ride a column raised under your feet; the baked post stops the column short until it is softened and knocked flat; the Kiln Mitts',
    r.setUp && r.out && r.rest && r.relit && r.f1 && r.seen && r.lifted && r.f2 && r.blocked && r.pSoft && r.flat && r.onChim && r.top && r.guards === 6 && r.done && r.shard && r.mitts, JSON.stringify(r));

  // Swaybough: a forest of great trees hung with lianas. Jump into one to catch hold and swing (the stick pumps, A lets go with a lift);
  // Tide grows a liana longer, Ember burns it shorter. East: grow the liana by the Old Ash twice and swing onto the lantern bough.
  // North: burn the basket up four times, jump into the liana over the gap and swing onto the sea stack. West: grow the far liana,
  // burn the near one free of the thorns, then three lianas in a row to the islet (and back first: five without touching the ground,
  // the feat). The blossom: a full swing on the crown liana from the bough. Pim's planks; the heart.
  r = await ev(async () => { const G = __G, s = G.state, V = G.voyage, W = G.sway, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll', 'ring', 'year', 'tind', 'weir', 'wool', 'trun', 'lode', 'slip', 'sway']; G.peace = true; o.found = !!s.wonders.sway;
    const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'sway') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); o.there = G.level === 'sway'; T.plain();
    const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, V3 = pl.pos.constructor;
    const standAt = (q, d, ux, uz) => { T.tp(q.x + ux * d, W.y0 + 1, q.z + uz * d); __sim(12); T.face(q.x, q.z); __sim(2); };
    const catchVine = (l, ux, uz, back = 5, jd = 3.5) => { if (W.cur) W.letGo(false); T.tp(l.T.x + ux * back, W.y0 + 1, l.T.z + uz * back); __sim(12); let j = -1; for (let i = 0; i < 90 && W.cur !== l; i++) { T.face(l.T.x, l.T.z); const go = j < 0 && Math.hypot(l.T.x - pl.pos.x, l.T.z - pl.pos.z) < jd; if (go) j = i; __sim(1, { axes: { moveY: -1 }, press: go ? ['jump'] : [], held: j >= 0 && i < j + 16 ? ['jump'] : [] }); } return W.cur === l; }; /* jump a few strides short of the tip */
    // where a let-go now would come down: onto a spot (x, z within r, at top), or into a liana's rope
    const flyTo = (p, v, test) => { let x = p.x, y = p.y, z = p.z, vx = v.x, vz = v.z, vy = Math.max(v.y, -3) + 4.5; for (let t = 0; t < 2.5; t += 1 / 60) { vy -= (vy > 0 ? 31 : 44) / 60; x += vx / 60; y += vy / 60; z += vz / 60; const r = test(x, y, z, vy); if (r !== null) return r; } return false; };
    const onto = (q, r, top) => (x, y, z, vy) => { if (vy < 0 && Math.hypot(x - q.x, z - q.z) < r - 0.7 && y < top + 0.25 && y > top - 0.7) return true; if (vy < 0 && y < top - 1) return false; return null; };
    const into = (l) => (x, y, z, vy) => { const hh = new V3(x, y + 1.6, z); if (W.near(l, hh, new V3()) < 1.0 && hh.distanceTo(l.A) > 2.5) return true; if (y < l.T.y - 6) return false; return null; };
    const swingTo = (gx, gz, test, n = 900) => { let r = 'timeout'; for (let i = 0; i < n; i++) { if (!W.cur) { r = 'off'; break; } const p = pl.pos; __cam.yaw = Math.atan2(gx - p.x, gz - p.z) - Math.PI;
        if (i > 20 && flyTo(p, W.cur.V, test)) { __sim(1, { press: ['jump'] }); r = 'go'; break; } __sim(1, { axes: { moveY: -1 } }); }
      if (r === 'go') for (let i = 0; i < 150 && !pl.grounded && !W.cur; i++) { const p = pl.pos; __cam.yaw = Math.atan2(gx - p.x, gz - p.z) - Math.PI; __sim(1, { axes: { moveY: -1 } }); } return r; };
    const light = (i) => { const L = W.lamps[i].lamp.top; for (let k = 0; k < 40 && Math.hypot(pl.pos.x - L.x, pl.pos.z - L.z) < 3.6; k++) { T.face(2 * pl.pos.x - L.x, 2 * pl.pos.z - L.z); __sim(1, { axes: { moveY: -0.5 } }); } /* step back from the post */ T.face(L.x, L.z); __sim(2); cast('ember'); __sim(50); return !!s.sway.lamps[i]; };
    // east
    { const E = W.lianaE, D = W.deck; standAt(E.T, 10, -1, 0); for (let k = 0; k < 2; k++) { T.face(E.T.x, E.T.z); __sim(2); cast('tide'); __sim(40); } __sim(60); o.grown = E.L === E.init.L + 6;
      o.eCaught = catchVine(E, -1, 0); swingTo(D.x, D.z, onto(D, 3.6, D.y)); __sim(20); o.bough = pl.grounded && Math.abs(pl.pos.y - D.y) < 0.3; o.east = o.bough && light(0);
      // the blossom: from the bough, a full swing on the crown liana
      const C = W.lianaC; T.tp(D.x + 1.5, D.y + 1, D.z); __sim(20); let jt = -1; for (let i = 0; i < 90 && W.cur !== C; i++) { T.face(C.T.x, C.T.z); const at = Math.hypot(pl.pos.x - D.x, pl.pos.z - D.z) > 3 && jt < 0; if (at) jt = i; __sim(1, { axes: { moveY: -1 }, press: at ? ['jump'] : [], held: jt >= 0 && i < jt + 20 ? ['jump'] : [] }); }
      o.cCaught = W.cur === C; swingTo(W.nest.x, W.nest.z, onto(W.nest, 2, W.nest.y), 600); o.blossom = !!s.blossoms?.['sway-nest']; if (W.cur) W.letGo(false); }
    // north
    { const B = W.basket, N = W.lianaN; T.tp(W.eN.x, W.eN.y + 1, W.eN.z + 3); __sim(15); for (let i = 0; i < 60 && pl.standingOn?.sway !== B; i++) { T.face(B.T.x, B.T.z); __sim(1, { axes: { moveY: -1 } }); } __sim(20); o.inBasket = pl.standingOn?.sway === B;
      const b0 = B.pf.top; for (let k = 0; k < 4; k++) { T.face(N.T.x, N.T.z); __sim(2); cast('ember'); __sim(70); } o.lifted = B.pf.top > b0 + 11.5 && pl.standingOn?.sway === B;
      for (let i = 0; i < 70 && W.cur !== N; i++) { T.face(N.T.x, N.T.z); __sim(1, { axes: { moveY: -1 }, press: i === 3 ? ['jump'] : [], held: i < 20 ? ['jump'] : [] }); } o.nCaught = W.cur === N;
      const st = W.lamps[1].pos, top = st.y - 3.3; /* the lantern post stands on the top */ swingTo(st.x, st.z, onto({ x: st.x, z: st.z }, 6.5, top)); __sim(30); o.stack = pl.grounded && Math.abs(pl.pos.y - top) < 0.6; o.north = o.stack && light(1); }
    // west
    { const e = W.eW, W1 = W.lianaW1, W2 = W.lianaW2, W3 = W.lianaW3; T.tp(e.x + 2, e.y + 1, e.z + 3); __sim(15); for (let k = 0; k < 2; k++) { T.face(W2.T.x, W2.T.z); __sim(2); cast('tide'); __sim(70); } o.w2 = W2.L === W2.init.L + 8;
      T.tp(e.x + 6, e.y + 1, e.z + 1); __sim(15); T.face(W1.snag.x, W1.snag.z); __sim(2); cast('ember'); __sim(160); o.free = !W1.snag;
      // the feat first: across and back, five lianas
      o.w1 = catchVine(W1, 1, 0, 8.5); o.f = [swingTo(W2.T.x, W2.T.z, into(W2)), swingTo(W3.T.x, W3.T.z, into(W3))]; o.w3 = W.cur === W3; o.f.push(swingTo(W2.T.x, W2.T.z, into(W2)), swingTo(W1.T.x, W1.T.z, into(W1))); o.chain = W.chainMax;
      for (let w = 0; w < 400 && G.celeb; w++) __sim(1); o.feat = !!s.solved['m-sway-feat'];
      if (W.cur) W.letGo(false); T.tp(e.x + 8, e.y + 1, e.z + 1); __sim(240); /* the lianas come to rest */ o.t2 = [catchVine(W1, 1, 0, 8.5), swingTo(W2.T.x, W2.T.z, into(W2)), swingTo(W3.T.x, W3.T.z, into(W3))]; const isl = W.lamps[2].pos; o.t2.push(swingTo(isl.x, isl.z, onto({ x: isl.x, z: isl.z }, 9.5, isl.y - 3.3))); __sim(30);
      o.islet = pl.grounded && Math.hypot(pl.pos.x - isl.x, pl.pos.z - isl.z) < 10; o.west = o.islet && light(2); }
    // Pim's planks: water the high one, burn the low two
    { const P = W.planks, e1 = P[0].A.clone().addScaledVector(P[1].A.clone().sub(P[0].A).normalize(), -2.6); T.tp(e1.x, W.pimY + 1, e1.z); __sim(15); T.face(P[0].T.x, P[0].T.z); __sim(2); cast('tide'); __sim(60);
      const onP = (i) => { for (let k = 0; k < 60 && pl.standingOn?.sway !== P[i]; k++) { T.face(P[i].T.x, P[i].T.z); __sim(1, { axes: { moveY: -0.6 } }); } for (let k = 0; k < 30 && Math.hypot(P[i].T.x - pl.pos.x, P[i].T.z - pl.pos.z) > 0.3; k++) { T.face(P[i].T.x, P[i].T.z); __sim(1, { axes: { moveY: -0.4 } }); } __sim(10); };
      onP(0); T.face(P[1].T.x, P[1].T.z); __sim(2); cast('ember'); __sim(60); onP(1); T.face(P[2].T.x, P[2].T.z); __sim(2); cast('ember'); __sim(60); cast('ember'); __sim(60);
      o.pim = !!s.sway.pim; for (let i = 0; i < 300 && !G.ui.dialogueActive() && !G.folk.done('pim'); i++) __sim(1); for (let w = 0; w < 60 && G.ui.dialogueActive(); w++) __sim(3, { press: w % 2 ? [] : ['confirm'] }); for (let w = 0; w < 400 && G.celeb; w++) __sim(1); o.thanked = G.folk.done('pim'); }
    const hh = W.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart31; T.unplain(); return o; });
  check('Swaybough: catch a liana and swing; Tide grows one, Ember burns one shorter; swing onto the lantern bough, burn the basket up and swing to the stack, three lianas to the islet and five without touching the ground (the feat), the nest blossom, Pim\'s planks, the heart',
    r.found && r.there && r.grown && r.eCaught && r.bough && r.east && r.cCaught && r.blossom && r.inBasket && r.lifted && r.nCaught && r.stack && r.north && r.w2 && r.free && r.w1 && r.w3 && r.chain >= 5 && r.feat && r.islet && r.west && r.pim && r.thanked && r.heart, JSON.stringify(r));

  // the Canopy King: up in its vines blows glance off; it eyes another vine before it leaps, and a vine burnt before it lands drops it on its back
  r = await ev(async () => { const G = __G, pl = G.player, s = G.state, W = G.sway, o = {}; G.peace = false; const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, g = G.guardians.by.sway;
    g.since = G.time - 30; T.tp(g.home.x + 12, g.home.y + 1, g.home.z + 3); for (let i = 0; i < 200 && !g.awake; i++) __sim(1); o.woke = g.awake;
    for (let i = 0; i < 300 && g.mode !== 'hang'; i++) { pl.hp = pl.maxHp; __sim(1); } { const hs = g.hitSphere(); T.face(hs.x, hs.z); __sim(2); cast('ember'); __sim(25); o.shrug = g.maxHp - g.hp < 0.5; }
    let falls = 0; for (let round = 0; round < 6 && !g.dead; round++) { for (let i = 0; i < 1000 && g.mode !== 'eye' && !g.dead; i++) { pl.hp = pl.maxHp; __sim(1); } if (g.mode !== 'eye') break;
      const v = W.kingVines[g.next], dx = v.A.x - g.home.x, dz = v.A.z - g.home.z, dl = Math.hypot(dx, dz); T.tp(g.home.x + dx / dl * 16, g.home.y + 1, g.home.z + dz / dl * 16); /* out past the vine it eyes, the trunk not in the way */ __sim(3); T.face(v.T.x, v.T.z); __sim(2); cast('ember'); for (let i = 0; i < 200 && g.mode !== 'down'; i++) { pl.hp = pl.maxHp; __sim(1); } if (g.mode === 'down') falls++; const hp0 = g.hp;
      for (let k = 0; k < 4 && g.open && !g.dead; k++) { const hs = g.hitSphere(); T.face(hs.x, hs.z); __sim(2); cast('ember'); __sim(22); pl.hp = pl.maxHp; } (o.rounds ||= []).push(g.mode + (hp0 - g.hp)); }
    o.falls = falls; o.dead = g.dead; for (let w = 0; w < 300 && (G.ui.dialogueActive() || G.celeb); w++) __sim(2, { press: w % 2 ? [] : ['confirm'] }); o.charm = !!s.guard.sway;
    // the Crown Charm: a higher jump
    G.peace = true; const worn = s.charms.slice(), jump = () => { const y0 = pl.pos.y; __sim(1, { press: ['jump'], held: ['jump'] }); let mx = 0; for (let i = 0; i < 80; i++) { __sim(1, { held: ['jump'] }); mx = Math.max(mx, pl.pos.y - y0); } return mx; };
    { const hh = W.heart.pos; T.tp(hh.x + 4, hh.y + 0.5, hh.z + 4); } __sim(20); s.charms = []; /* away from its vines */ G.applyUpgrades(); const plain = jump(); s.charms = ['crown']; G.applyUpgrades(); __sim(20); const crown = jump(); o.jumps = [+plain.toFixed(2), +crown.toFixed(2)]; o.higher = crown > plain * 1.2;
    s.charms = worn; G.applyUpgrades(); return o; });
  check('the Canopy King: blows glance off it in the vines; burn the vine it eyes and it falls, open to anything; the Crown Charm\'s higher jump',
    r.woke && r.shrug && r.falls >= 2 && r.dead && r.charm && r.higher, JSON.stringify(r));

  // the Hollow Oak east of Swaybough: water lowers the basket, fire lifts it; douse the brazier and grow the liana it withers, swing up; set the hanging planks into a stair; the Bark Bracers
  r = await ev(async () => { const G = __G, W = G.sway, pl = G.player, s = G.state, o = {}; G.peace = true; T.plain(); const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); };
    const V3 = pl.pos.constructor;
    const flyTo = (p, v, test) => { let x = p.x, y = p.y, z = p.z, vx = v.x, vz = v.z, vy = Math.max(v.y, -3) + 4.5; for (let t = 0; t < 2.5; t += 1 / 60) { vy -= (vy > 0 ? 31 : 44) / 60; x += vx / 60; y += vy / 60; z += vz / 60; const r = test(x, y, z, vy); if (r !== null) return r; } return false; };
    const onto = (q, r, top) => (x, y, z, vy) => { if (vy < 0 && Math.hypot(x - q.x, z - q.z) < r - 0.7 && y < top + 0.25 && y > top - 0.7) return true; if (vy < 0 && y < top - 1) return false; return null; };
    const swingTo = (gx, gz, test, n = 900) => { let r = 'timeout'; for (let i = 0; i < n; i++) { if (!W.cur) { r = 'off'; break; } const p = pl.pos; __cam.yaw = Math.atan2(gx - p.x, gz - p.z) - Math.PI;
        if (i > 20 && flyTo(p, W.cur.V, test)) { __sim(1, { press: ['jump'] }); r = 'go'; break; } __sim(1, { axes: { moveY: -1 } }); }
      if (r === 'go') for (let i = 0; i < 150 && !pl.grounded && !W.cur; i++) { const p = pl.pos; __cam.yaw = Math.atan2(gx - p.x, gz - p.z) - Math.PI; __sim(1, { axes: { moveY: -1 } }); } return r; };
    const D = G.oak, y0 = D.y0, B = D.basket, Vn = D.vine, P = D.planks;
    // the ground: lower the basket, stand in it, lift it
    { const q = B.T, ux = q.x - D.C.x, uz = q.z - D.C.z, ul = Math.hypot(ux, uz); T.tp(q.x + ux / ul * 6, y0 + 1, q.z + uz / ul * 6); __sim(15); for (let k = 0; k < 2; k++) { T.face(q.x, q.z); __sim(2); cast('tide'); __sim(60); } __sim(30); o.down = +B.pf.top.toFixed(2);
      for (let i = 0; i < 80 && pl.standingOn?.sway !== B; i++) { T.face(B.T.x, B.T.z); __sim(1, { axes: { moveY: -0.7 } }); } __sim(20); o.inB = pl.standingOn?.sway === B;
      for (let k = 0; k < 2; k++) { T.face(D.f1.x, D.f1.z); __sim(2); cast('ember'); __sim(60); } __sim(30); o.up = +B.pf.top.toFixed(2); o.inB2 = pl.standingOn?.sway === B;
      for (let i = 0; i < 60; i++) { T.face(D.f1.x, D.f1.z); __sim(1, { axes: { moveY: -1 } }); if (Math.hypot(pl.pos.x - D.f1.x, pl.pos.z - D.f1.z) < 2.5) break; } __sim(10); o.f1 = pl.grounded && Math.abs(pl.pos.y - (y0 + 8)) < 0.3; }
    // the first floor: douse, grow, catch, swing
    { const bz = D.braz.top; const ox = D.f1.x - bz.x, oz = D.f1.z - bz.z, ol = Math.hypot(ox, oz); T.tp(bz.x + ox / ol * 3.5, y0 + 9, bz.z + oz / ol * 3.5); __sim(15); T.face(bz.x, bz.z); __sim(2); cast('tide'); __sim(40); o.doused = !D.braz.lit;
      for (let k = 0; k < 2; k++) { T.face(Vn.T.x, Vn.T.z); __sim(2); cast('tide'); __sim(50); } __sim(40); o.vineL = Vn.L; o.tip = +(Vn.T.y - y0).toFixed(1);
      // catch it: from the far side of the floor, run at it and jump
      let j = -1; for (let i = 0; i < 90 && W.cur !== Vn; i++) { T.face(Vn.T.x, Vn.T.z); const go = j < 0 && Math.hypot(Vn.T.x - pl.pos.x, Vn.T.z - pl.pos.z) < 2.2; if (go) j = i; __sim(1, { axes: { moveY: -1 }, press: go ? ['jump'] : [], held: j >= 0 && i < j + 16 ? ['jump'] : [] }); } o.caught = W.cur === Vn;
      const f2 = D.f2; o.sw = swingTo(f2.x, f2.z, onto({ x: f2.x, z: f2.z }, 5, y0 + 14)); __sim(30); o.f2 = pl.grounded && Math.abs(pl.pos.y - (y0 + 14)) < 0.3; }
    // the second floor: set the planks into a stair, from the step below each
    { const onP = (i) => { const q = P[i].T; for (let k = 0; k < 90 && pl.standingOn?.sway !== P[i]; k++) { T.face(q.x, q.z); const d = Math.hypot(q.x - pl.pos.x, q.z - pl.pos.z); __sim(1, { axes: { moveY: d < 1 ? -0.3 : -1 }, press: k === 0 || (pl.grounded && d < 3.2 && k % 20 === 0) ? ['jump'] : [], held: ['jump'] }); } __sim(20); return pl.standingOn?.sway === P[i]; };
      const fire = (i, n) => { for (let k = 0; k < n; k++) { T.face(P[i].T.x, P[i].T.z); __sim(2); cast('ember'); __sim(50); } }, water = (i) => { T.face(P[i].T.x, P[i].T.z); __sim(2); cast('tide'); __sim(60); };
      fire(0, 1); __sim(20); o.p0 = +(P[0].pf.top - P[0].want).toFixed(2); o.on0 = onP(0); fire(1, 2); __sim(20); o.p1 = +(P[1].pf.top - P[1].want).toFixed(2); o.on1 = onP(1); water(2); __sim(20); o.p2 = +(P[2].pf.top - P[2].want).toFixed(2); o.on2 = onP(2);
      const tp = D.topAt; let jk = -1; for (let k = 0; k < 120 && !(pl.grounded && pl.pos.y > tp.y - 0.3); k++) { T.face(tp.x, tp.z); __sim(1, { axes: { moveY: -1 }, press: jk < 0 && Math.hypot(pl.pos.x - tp.x, pl.pos.z - tp.z) < 8.2 ? (jk = k, ['jump']) : [], held: jk >= 0 && k < jk + 16 ? ['jump'] : [] }); /* a stride, then jump */ } __sim(20); o.top = pl.grounded && Math.abs(pl.pos.y - tp.y) < 0.4; }
    __sim(30); o.guards = D.guards.length; for (const g of D.guards) if (!g.dead) g.die(G); __sim(30); const ch = D.chest.position; T.tp(ch.x + 1.8, ch.y + 0.5, ch.z); __sim(10); T.face(ch.x, ch.z); __sim(2); __sim(1, { press: ['interact'] }); __sim(30); await new Promise((res) => setTimeout(res, 80)); __sim(5); for (let w = 0; w < 900 && G.celeb; w++) __sim(1);
    o.done = !!s.oak.done && G.bracers; const sh = G.missions.shards['sway-oak']; o.shard = !!sh && !!s.solved['m-' + sh.id];
    // the Bark Bracers: jump against the oak's trunk and you cling, sliding slowly
    { const c = D.C, fr = D.from; const ux = fr.x - c.x, uz = fr.z - c.z, ul = Math.hypot(ux, uz); T.tp(c.x + ux / ul * 8, y0 + 1, c.z + uz / ul * 8); __sim(20); let t = 0, air = 0;
      for (let i = 0; i < 200; i++) { T.face(c.x, c.z); __sim(1, { axes: { moveY: -1 }, press: i === 6 ? ['jump'] : [], held: i < 20 ? ['jump'] : [] }); if (i > 6) { if (pl.grounded) break; air++; if (pl.vel.y >= -1.6 && pl.vel.y < -1.2) t++; } } o.cling = t; o.air = air; }
    T.unplain(); return o; });
  check('the Hollow Oak: water lowers the basket and fire lifts it; douse the brazier, grow its liana and swing to the second floor; fire and water set the planks into a stair; the chest, the shard and the Bark Bracers\' cling',
    r.down < 8.6 && r.inB && r.up > 16 && r.inB2 && r.f1 && r.doused && r.caught && r.f2 && r.on0 && r.on1 && r.on2 && r.top && r.guards === 6 && r.done && r.shard && r.cling > 20, JSON.stringify(r));

  // Spanfell: a high moor strung with old ropeways. Jump into a line to catch a pulley; it runs downhill and you come to rest in its dip
  // (B drops you). Terra raises a tower a step and you with it; Ember tightens a hemp line, Tide lets it sag. East: raise the tower by the
  // landing three steps and its line runs down to the mesa. North: two Tides and the line's dip sets you over the sea stack; the stack's own
  // tower raised three steps runs home; the taut line runs to the pylon (the blossom), whose tower runs home. West: tighten the hill line,
  // too slow until its tower is raised; its open end throws you to the islet; raised all the way, the feat. Posy's parcels; the heart.
  r = await ev(async () => { const G = __G, s = G.state, V = G.voyage, S = G.span, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll', 'ring', 'year', 'tind', 'weir', 'wool', 'trun', 'lode', 'slip', 'sway', 'span']; G.peace = true; o.found = !!s.wonders.span;
    if (G.level !== 'span') { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 40; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'span') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); }
    o.there = G.level === 'span'; T.plain();
    const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); };
    const standOn = (t) => { if (S.cur) S.letGo(false); T.tp(t.base.x, t.y + 0.15, t.base.z); __sim(15); return pl.standingOn?.span === t; };
    const raise = (t, n) => { for (let k = 0; k < n; k++) { cast('terra'); __sim(100); } return t.k; };
    const catchLine = (l, to) => { T.face(to.x, to.z); __sim(2); __sim(1, { press: ['jump'], held: ['jump'] }); for (let i = 0; i < 50 && !S.cur; i++) __sim(1, { held: ['jump'] }); return S.cur?.l === l; };
    const rideOut = (n = 1200) => { for (let i = 0; i < n && S.cur; i++) __sim(1); for (let i = 0; i < 240 && !pl.grounded; i++) __sim(1); __sim(10); };
    const near = (q, r) => Math.hypot(pl.pos.x - q.x, pl.pos.z - q.z) < r;
    const light = (i) => { const L = S.lamps[i].lamp.top; for (let k = 0; k < 40 && Math.hypot(pl.pos.x - L.x, pl.pos.z - L.z) < 3.6; k++) { T.face(2 * pl.pos.x - L.x, 2 * pl.pos.z - L.z); __sim(1, { axes: { moveY: -0.5 } }); } T.face(L.x, L.z); __sim(2); cast('ember'); __sim(50); return !!s.span.lamps[i]; };
    // east: up the tower three steps, then the line runs down to the mesa
    { o.onE0 = standOn(S.tE0); T.face(S.tE1.base.x, S.tE1.base.z); __sim(2); o.e0k = raise(S.tE0, 3); o.risen = Math.abs(pl.pos.y - S.tE0.y) < 0.3 && pl.standingOn?.span === S.tE0;
      o.eCaught = catchLine(S.lineE, S.tE1.base); rideOut(); o.mesa = pl.grounded && near(S.tE1.base, 4) && Math.abs(pl.pos.y - S.tE1.y) < 0.5; o.east = o.mesa && light(0); }
    // north: two Tides let the line sag; its dip sets you down on the stack; the stack's tower raised three steps runs home
    { const N = S.lineN; o.onN = standOn(S.tN); T.face(S.tP.base.x, S.tP.base.z); __sim(2); for (let k = 0; k < 2; k++) { cast('tide'); __sim(70); } o.sag = N.sag;
      o.nCaught = catchLine(N, S.tP.base); { let i = 0; for (; i < 900 && S.cur && !(i > 120 && Math.abs(S.cur.v) < 0.2); i++) __sim(1); o.restU = S.cur ? +S.cur.u.toFixed(2) : null; __sim(1, { press: ['dodge'] }); } rideOut(); o.stack = pl.grounded && near(S.lamps[1].pos, 9) && pl.pos.y < 2; o.north = o.stack && light(1);
      o.onS = standOn(S.tS); T.face(S.tRN.base.x, S.tRN.base.z); __sim(2); raise(S.tS, 3); o.sCaught = catchLine(S.lineS, S.tRN.base); rideOut(); o.home = pl.grounded && near(S.tRN.base, 4);
      // the blossom: Ember twice and the taut line runs all the way to the pylon; its own tower home
      standOn(S.tN); T.face(S.tP.base.x, S.tP.base.z); __sim(2); for (let k = 0; k < 2; k++) { cast('ember'); __sim(70); } o.taut = N.sag;
      catchLine(N, S.tP.base); rideOut(); o.pylon = pl.grounded && near(S.tP.base, 4); T.runTo(S.blossomAt.x, S.blossomAt.z, 200); __sim(30); o.blossom = !!s.blossoms?.['span-pylon'];
      standOn(S.tPR); T.face(S.tRP.base.x, S.tRP.base.z); __sim(2); raise(S.tPR, 3); catchLine(S.lineP, S.tRP.base); rideOut(); o.pHome = pl.grounded && near(S.tRP.base, 4); }
    // west: two Embers make the hill line taut; not fast enough until its tower is raised; thrown to the islet; home on the islet's line; the feat
    { const Wl = S.lineW; o.onW = standOn(S.tW); T.face(S.tW1.base.x, S.tW1.base.z); __sim(2); for (let k = 0; k < 2; k++) { cast('ember'); __sim(70); } o.wSag = Wl.sag;
      catchLine(Wl, S.tW1.base); rideOut(); o.short = pl.grounded && near(S.tW1.base, 4);
      standOn(S.tW); T.face(S.tW1.base.x, S.tW1.base.z); __sim(2); raise(S.tW, 1); o.wCaught = catchLine(Wl, S.tW1.base); rideOut(); o.islet = pl.grounded && near(S.lamps[2].pos, 10); o.west = o.islet && light(2);
      standOn(S.tWR); T.face(S.tWE.base.x, S.tWE.base.z); __sim(2); raise(S.tWR, 1); catchLine(S.lineWR, S.tWE.base); rideOut(); o.wHome = pl.grounded && near(S.tWE.base, 4);
      standOn(S.tW); T.face(S.tW1.base.x, S.tW1.base.z); __sim(2); raise(S.tW, 2); o.wk = S.tW.k; catchLine(Wl, S.tW1.base); rideOut(); for (let w = 0; w < 400 && G.celeb; w++) __sim(1); o.feat = !!s.solved['m-span-feat']; }
    // Posy's parcels: a gust sends each; the uphill one needs its mast raised, the slack one two Embers, the last both
    { const pc = S.postAt, P = S.posy, gustP = (i) => { const c = P[i], m = c.l.a.base, u = c.l.b.base.clone().sub(m).setY(0).normalize(), sd = { x: -u.z, z: u.x }; T.tp(m.x - u.x + sd.x * 2, m.y + 1, m.z - u.z + sd.z * 2); __sim(15); T.face(pl.pos.x + u.x, pl.pos.z + u.z); __sim(2); cast('gale'); __sim(240); return c.done; };
      const atMast = (i) => { const m = P[i].l.a.base, u = P[i].l.b.base.clone().sub(m).setY(0).normalize(); T.tp(m.x - u.z * 3, m.y + 1, m.z + u.x * 3); __sim(15); T.face(m.x, m.z); __sim(2); };
      const atLine = (i) => { const l = P[i].l, q = S.at(l, 0.45).clone(), u = l.b.base.clone().sub(l.a.base).setY(0).normalize(); T.tp(q.x - u.z * 5, groundAtP(q) + 1, q.z + u.x * 5); __sim(15); T.face(q.x, q.z); __sim(2); };
      function groundAtP(q) { return pc.y; }
      o.p0fail = !gustP(0); atMast(0); cast('terra'); __sim(100); o.m0 = P[0].l.a.k; o.p0 = gustP(0);
      atLine(1); cast('ember'); __sim(70); cast('ember'); __sim(70); o.l1 = P[1].l.sag; o.p1 = gustP(1);
      atMast(2); cast('terra'); __sim(100); atLine(2); cast('ember'); __sim(70); o.l2 = [P[2].l.a.k, P[2].l.sag]; o.p2 = gustP(2);
      for (let i = 0; i < 300 && !G.ui.dialogueActive() && !G.folk.done('posy'); i++) __sim(1); for (let w = 0; w < 60 && G.ui.dialogueActive(); w++) __sim(3, { press: w % 2 ? [] : ['confirm'] }); for (let w = 0; w < 400 && G.celeb; w++) __sim(1); o.thanked = G.folk.done('posy'); }
    const hh = S.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart32; T.unplain(); return o; });
  check('Spanfell: Terra raises a tower and you with it; a line carries you down to the mesa; two Tides and the north line\'s dip sets you over the stack; raised towers run home; the taut line to the pylon blossom; tightened and raised, the hill line throws you to the islet, at full speed the feat; Posy\'s parcels; the heart',
    r.found && r.there && r.onE0 && r.e0k === 3 && r.risen && r.eCaught && r.mesa && r.east && r.onN && r.sag === 7 && r.nCaught && r.stack && r.north && r.sCaught && r.home && r.taut === 1 && r.pylon && r.blossom && r.pHome && r.onW && r.wSag === 0 && r.short && r.wCaught && r.islet && r.west && r.wHome && r.wk === 3 && r.feat && r.p0fail && r.p0 && r.p1 && r.p2 && r.thanked && r.heart, JSON.stringify(r));

  // the Hornback: blows glance off it on its crag; raise a tower two steps and ride its line in fast, and it is knocked off onto its back
  r = await ev(async () => { const G = __G, pl = G.player, s = G.state, S = G.span, o = {}; G.peace = false; const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, g = G.guardians.by.span;
    const standOn = (t) => { if (S.cur) S.letGo(false); T.tp(t.base.x, t.y + 0.15, t.base.z); __sim(15); return pl.standingOn?.span === t; };
    const heal = (n) => { for (let i = 0; i < n; i++) { pl.hp = pl.maxHp; __sim(1); } };
    g.since = G.time - 30; T.tp(g.home.x + 11, g.home.y - 7, g.home.z + 1); for (let i = 0; i < 200 && !g.awake; i++) __sim(1); o.woke = g.awake;
    { const hs = g.hitSphere(); T.face(hs.x, hs.z); __sim(2); cast('ember'); heal(30); o.shrug = g.maxHp - g.hp < 0.5; }
    // too slow: one step raised, the line still runs uphill; then two steps and it runs down fast enough
    let rams = 0; for (let round = 0; round < 5 && !g.dead; round++) { const t = S.kingTowers[round % 4], l = S.kingLines[round % 4]; for (let i = 0; i < 400 && g.mode !== 'stand'; i++) heal(1);
      standOn(t); T.face(g.home.x, g.home.z); __sim(2); const k0 = t.k; for (let k = 0; k < 2; k++) { cast('terra'); heal(100); }
      T.face(g.home.x, g.home.z); __sim(2); __sim(1, { press: ['jump'], held: ['jump'] }); for (let i = 0; i < 50 && !S.cur; i++) __sim(1, { held: ['jump'] }); const caught = S.cur?.l === l;
      for (let i = 0; i < 600 && S.cur; i++) heal(1); for (let i = 0; i < 90 && g.mode === 'fall'; i++) heal(1); if (g.mode === 'down') rams++; const hp0 = g.hp;
      if (g.mode === 'down') { const c = S.crag, dx = g.pos.x - c.x, dz = g.pos.z - c.z, dl = Math.hypot(dx, dz) || 1; T.tp(g.pos.x + dx / dl * 6, g.pos.y + 1, g.pos.z + dz / dl * 6); __sim(5); } /* down off the crag after it */
      if (round === 0 && g.open) { T.tp(g.pos.x + 1.5, g.pos.y + 6, g.pos.z); __sim(3); __sim(1, { press: ['dodge'] }); heal(60); o.pound = hp0 - g.hp; } /* a ground pound beside it: two */
      for (let k = 0; k < 5 && g.open && !g.dead; k++) { const hs = g.hitSphere(); T.face(hs.x, hs.z); __sim(2); cast('ember'); heal(22); }
      (o.rounds ||= []).push([k0, t.k, caught, g.mode, hp0 - g.hp].join(':')); }
    o.rams = rams; o.dead = g.dead; for (let w = 0; w < 300 && (G.ui.dialogueActive() || G.celeb); w++) __sim(2, { press: w % 2 ? [] : ['confirm'] }); o.charm = !!s.guard.span;
    // the Horn Charm: a blow does not knock you back
    G.peace = true; { const hh = S.heart.pos; T.tp(hh.x + 4, hh.y + 0.5, hh.z + 4); } __sim(20); const worn = s.charms.slice(), V3 = pl.pos.constructor, knock = () => { pl.iframes = 0; pl.hp = pl.maxHp; const p0 = pl.pos.clone(); pl.hurt(p0.clone().add(new V3(1, 0, 0)), G); __sim(20); return +Math.hypot(pl.pos.x - p0.x, pl.pos.z - p0.z).toFixed(2); };
    s.charms = []; G.applyUpgrades(); o.plain = knock(); __sim(60); s.charms = ['horn']; G.applyUpgrades(); o.horn = knock(); o.steady = o.horn < 0.3 && o.plain > 1.5; s.charms = worn; G.applyUpgrades();
    return o; });
  check('the Hornback: blows glance off it; ride a crag line in fast and it falls on its back, open to anything (a ground pound twice); it stamps the towers down; the Horn Charm keeps you steady',
    r.woke && r.shrug && r.rams >= 3 && r.pound >= 2 && r.dead && r.charm && r.steady, JSON.stringify(r));

  // the Spindle east of Spanfell: a fast line's bare post flings you up; rest in a line's dip and drop; a gust carries you out of a shallow dip; the Spyglass
  r = await ev(async () => { const G = __G, S = G.span, D = G.spin, pl = G.player, s = G.state, o = {}; G.peace = true; T.plain(); const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); };
    const y0 = D.y0, standOn = (t) => { if (S.cur) S.letGo(false); T.tp(t.base.x, t.y + 0.15, t.base.z); __sim(15); return pl.standingOn?.span === t; };
    const raise = (t, n) => { for (let k = 0; k < n; k++) { cast('terra'); __sim(100); } return t.k; };
    const catchLine = (l, to) => { T.face(to.x, to.z); __sim(2); __sim(1, { press: ['jump'], held: ['jump'] }); for (let i = 0; i < 50 && !S.cur; i++) __sim(1, { held: ['jump'] }); return S.cur?.l === l; };
    const rideOut = (n = 1200) => { for (let i = 0; i < n && S.cur; i++) __sim(1); for (let i = 0; i < 240 && !pl.grounded; i++) __sim(1); __sim(10); };
    const rest = () => { let calm = 0; for (let i = 0; i < 900 && S.cur && calm < 40; i++) { __sim(1); calm = Math.abs(S.cur?.v ?? 9) < 0.15 ? calm + 1 : 0; } return S.cur ? +S.cur.u.toFixed(2) : null; };
    const onDeck = (f, r, h) => pl.grounded && Math.hypot(pl.pos.x - f.x, pl.pos.z - f.z) < r && Math.abs(pl.pos.y - (y0 + h)) < 0.6;
    // the ground: slack, the line sets you down short of the post; tight and raised twice, the post flings you onto the first floor
    { const tG = D.tG, L = D.lineG; o.onG = standOn(tG); T.face(D.tO.base.x, D.tO.base.z); __sim(2); o.slackCaught = catchLine(L, D.tO.base); rideOut(); o.short = pl.grounded && pl.pos.y < y0 + 2;
      standOn(tG); T.face(D.tO.base.x, D.tO.base.z); __sim(2); o.gk = raise(tG, 2); cast('ember'); __sim(80); o.gSag = L.sag; o.gCaught = catchLine(L, D.tO.base); rideOut(); o.f1 = onDeck(D.f1, 4.5, 9); }
    // the first floor: raise the tower all the way, let the line sag once; rest in the dip over the second floor and drop
    { const t1 = D.t1, L = D.line1; o.on1 = standOn(t1); T.face(D.pole.base.x, D.pole.base.z); __sim(2); o.k1 = raise(t1, 3); cast('tide'); __sim(80); o.sag1 = L.sag;
      o.c1 = catchLine(L, D.pole.base); o.u1 = rest(); __sim(1, { press: ['dodge'] }); rideOut(); o.f2 = onDeck(D.f2, 4.5, 17); }
    // the second floor: raise the tower once; deep in the slack line's dip a gust cannot carry you out; tightened, it can
    { const t2 = D.t2, L = D.line2; o.on2 = standOn(t2); T.face(D.tP.base.x, D.tP.base.z); __sim(2); o.k2 = raise(t2, 1);
      o.c2 = catchLine(L, D.tP.base); rest(); for (let g = 0; g < 2 && S.cur; g++) { T.face(D.tP.base.x, D.tP.base.z); __sim(1); cast('gale'); __sim(150); } rest(); o.deep = !!S.cur && S.cur.u < 0.8; if (S.cur) S.letGo(false); rideOut();
      standOn(t2); T.face(D.tP.base.x, D.tP.base.z); __sim(2); cast('ember'); __sim(80); o.sag2 = L.sag; o.c2b = catchLine(L, D.tP.base); o.u2 = rest(); T.face(D.tP.base.x, D.tP.base.z); __sim(1); cast('gale'); rideOut(); o.top = onDeck(D.topAt, 6, 25); }
    // the garrison, the chest, the shard and the Spyglass
    __sim(30); o.guards = D.guards.length; for (const g of D.guards) if (!g.dead) g.die(G); __sim(30); const ch = D.chest.position; T.tp(ch.x + 1.8, ch.y + 0.5, ch.z); __sim(10); T.face(ch.x, ch.z); __sim(2); __sim(1, { press: ['interact'] }); __sim(30); await new Promise((res) => setTimeout(res, 80)); __sim(5); for (let w = 0; w < 900 && G.celeb; w++) __sim(1);
    o.done = !!s.spin.done; const sh = G.missions.shards['span-spin']; o.shard = !!sh && !!s.solved['m-' + sh.id];
    { const left = G.sparks.filter((q) => !s.sparks[q.id]).length; G.atlas.show(); __sim(3); o.marks = (G.atlas.marks || []).filter((m) => m.kind === 'spark').length; o.left = left; G.atlas.hide(); __sim(5); }
    T.unplain(); return o; });
  check('the Spindle: a tight line off a raised tower flings you up from the post; raised all the way and slackened once, rest over the second floor and drop; tightened, a gust carries you out of the dip to the top; the chest, the shard and the Spyglass\'s sparkling marks',
    r.short && r.gSag === 0 && r.f1 && r.k1 === 3 && r.f2 && r.deep && r.sag2 === 0.5 && r.top && r.guards === 6 && r.done && r.shard && r.marks === r.left && r.left > 0, JSON.stringify(r));
  // Mummerfold: bronze mummers copy your steps once ember wakes them (a silver mask mirrors you); Tide puts one to sleep, a gust turns it a quarter turn; only a mummer presses a plate
  r = await ev(async () => { const G = __G, s = G.state, V = G.voyage, M = G.mum, S = s.mum, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll', 'ring', 'year', 'tind', 'weir', 'wool', 'trun', 'lode', 'slip', 'sway', 'span', 'mum']; G.peace = true; o.found = !!s.wonders.mum;
    if (G.level !== 'mum') { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 40; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'mum') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); }
    o.there = G.level === 'mum'; T.plain(); M.reset();
    const X = (dx) => M.W(dx, 0).x, Z = (dz) => M.W(0, dz).z, rel = (m, c) => [+(m.pos.x - c.x).toFixed(2), +(m.pos.z - c.z).toFixed(2)];
    const cast = (k, m) => { G.spells.cd[k] = 0; G.spells.cast(k); for (let i = 0; i < 150; i++) { __sim(1); if (m && m.awake === (k === 'ember')) break; } __sim(5); };
    const look = (q) => { const p = pl.pos; __cam.yaw = Math.atan2(q.x - p.x, q.z - p.z) - Math.PI; __sim(2); };
    const walkTo = (x, z, tol = 0.25) => { for (let i = 0; i < 600; i++) { const q = pl.pos, d = Math.hypot(x - q.x, z - q.z); if (d < tol) return true; __cam.yaw = Math.atan2(x - q.x, z - q.z) - Math.PI; __sim(1, { axes: { moveY: d < 1.5 ? -0.35 : -1 } }); } return false; };
    // east: the yard's mummer mirrors you; walk it into the corner plate, put it to sleep, and the portcullis stays up
    T.tp(X(18), M.y0 + 1, Z(36)); look(M.mE.pos); cast('ember', M.mE); o.eAwake = M.mE.awake;
    T.runTo(X(18), Z(24.5)); T.runTo(X(33), Z(24.5)); o.ePressed = M.plateE.pressed; look(M.mE.pos); cast('tide', M.mE); o.eSleep = !M.mE.awake; __sim(150); o.gate = M.gateK > 0.9;
    T.runTo(X(16), Z(24.5)); T.runTo(X(16), Z(-9.6)); T.runTo(X(36), Z(-9.6)); T.runTo(X(41), Z(-9.6)); o.inCourt = M.inCourt(pl.pos); look(M.lamps[0].lamp.top); cast('ember'); o.l0 = S.lamps[0];
    // north: the maze's mummer copies you only from the gallery, which runs east-west; two gusts turn it round the maze onto its plate
    T.tp(X(-11), M.y0 + 1, Z(-38)); look(M.mN.pos); cast('ember', M.mN); T.runTo(X(5), Z(-38)); look(M.mN.pos); G.spells.cd.gale = 0; G.spells.cast('gale'); __sim(20); o.t1 = M.mN.turn;
    T.runTo(X(16.5), Z(-38)); look(M.mN.pos); G.spells.cd.gale = 0; G.spells.cast('gale'); __sim(20); o.t2 = M.mN.turn; T.runTo(X(32), Z(-38)); o.nPressed = M.plateN.pressed; __sim(240); o.cage = M.cageK > 0.9;
    look(M.lamps[1].lamp.top); cast('ember'); o.l1 = S.lamps[1];
    // west: one copies you, one mirrors you, and their plates are in opposite corners: one has to sleep while the other goes on
    T.tp(X(-50), M.y0 + 1, Z(17)); look(M.mA.pos); cast('ember', M.mA); look(M.mB.pos); cast('ember', M.mB); walkTo(X(-31), Z(17));
    look(M.mB.pos); cast('tide', M.mB); walkTo(X(-31), Z(9)); look(M.mA.pos); cast('tide', M.mA); look(M.mB.pos); cast('ember', M.mB); walkTo(X(-31), Z(15)); look(M.mB.pos); cast('tide', M.mB);
    o.w = [M.mA, M.mB].map((m) => rel(m, M.W(0, 0)).join(',') + (m.awake ? '!' : '')).join(' ');
    o.wPressed = M.plateA.pressed && M.plateB.pressed; __sim(180); o.stones = M.stones.every((t) => Math.abs(t.pf.top - t.hi) < 0.05);
    T.tp(M.edgeW.x + 2, M.edgeW.y + 1, M.edgeW.z); const L2 = M.lamps[2].pos; o.crossed = T.runTo(M.stones.at(-1).x - 3, M.stones.at(-1).z, 900) && T.runTo(L2.x + 3, L2.z, 300); look(M.lamps[2].lamp.top); cast('ember'); o.l2 = S.lamps[2];
    const hh = M.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart33;
    for (let w = 0; w < 300 && (G.ui.dialogueActive() || G.celeb); w++) __sim(2, { press: w % 2 ? [] : ['confirm'] });
    // Marlo's stage: three mummers (copy, mirror, and one turned) onto their marks against the backcloth
    const c = M.stageAt, [S0, S1, S2] = M.cast3;
    T.tp(c.x - 6.5, c.y + 1, c.z + 12); look(S0.pos); cast('ember', S0); walkTo(c.x - 4, c.z + 12); walkTo(c.x - 4, c.z + 5); look(S0.pos); cast('tide', S0);
    look(S1.pos); cast('ember', S1); walkTo(c.x - 4, c.z + 12); look(S1.pos); cast('tide', S1);
    look(S2.pos); cast('ember', S2); walkTo(c.x + 3, c.z + 12); walkTo(c.x + 3, c.z + 9.5); look(S2.pos); cast('tide', S2);
    __sim(10); o.marks = M.marks.filter((q) => q.pressed).length; for (let w = 0; w < 300 && (G.ui.dialogueActive() || G.celeb); w++) __sim(2, { press: w % 2 ? [] : ['confirm'] }); o.marlo = !!s.folk.talked.marlo;
    // the feat: three mummers walking with you at once
    for (const m of M.cast3) M.wake(m); walkTo(c.x + 9.5, c.z + 13); o.feat = M.feat; for (const m of M.cast3) M.sleep(m); for (let w = 0; w < 600 && G.celeb; w++) __sim(1);
    // the tor: a pillar under the old mummer, and its cap is the step up
    const mT = M.mT, tp = M.tor; T.tp(mT.pos.x - 6, mT.pos.y + 1, mT.pos.z); look(mT.pos); G.spells.kind = 'terra'; G.spells.cd.terra = 0; G.spells.cast('terra'); __sim(40); o.lifted = mT.pos.y > M.y0 + 4.5;
    pl.teleport(mT.pos.clone().setY(mT.pos.y + 3.3), 0); __sim(10); const yawTo = () => { __cam.yaw = Math.atan2(tp.x - pl.pos.x, tp.z - pl.pos.z) - Math.PI; }; yawTo();
    __sim(1, { press: ['jump'], held: ['jump'], axes: { moveY: -1 } }); for (let i = 0; i < 16; i++) { yawTo(); __sim(1, { held: ['jump'], axes: { moveY: -1 } }); } __sim(1, { press: ['jump'], held: ['jump'], axes: { moveY: -1 } }); for (let i = 0; i < 40; i++) { yawTo(); __sim(1, { held: ['jump'], axes: { moveY: -0.6 } }); } __sim(60);
    o.blossom = !!s.blossoms?.['mum-tor']; for (let w = 0; w < 300 && (G.ui.dialogueActive() || G.celeb); w++) __sim(2, { press: w % 2 ? [] : ['confirm'] });
    T.unplain(); return o; });
  check('Mummerfold: ember wakes a mummer and it copies your steps (silver mirrors), Tide sleeps it, gusts turn it; plates lift the portcullis and the cage and raise the stepping stones; the Mask Heart; Marlo\'s stage, the feat, the tor',
    r.found && r.there && r.eAwake && r.ePressed && r.eSleep && r.gate && r.inCourt && r.l0 && r.t1 === 1 && r.t2 === 2 && r.nPressed && r.cage && r.l1 && r.wPressed && r.stones && r.crossed && r.l2 && r.heart && r.marks === 3 && r.marlo && r.feat && r.lifted && r.blossom, JSON.stringify(r));
  // the Masquer: it always stands across its ring from you and blows glance off its mask; light a bowl, stand opposite, and it walks into the fire
  r = await ev(async () => { const G = __G, pl = G.player, s = G.state, M = G.mum, o = {}; G.peace = false; const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, g = G.guardians.by.mum;
    const heal = (n) => { for (let i = 0; i < n; i++) { pl.hp = pl.maxHp; __sim(1); } };
    g.since = G.time - 30; T.tp(g.home.x + 8, g.home.y + 1, g.home.z + 1); for (let i = 0; i < 200 && !g.awake; i++) __sim(1); o.woke = g.awake;
    { const hs = g.hitSphere(); T.face(hs.x, hs.z); __sim(2); cast('ember'); heal(40); o.shrug = g.maxHp - g.hp < 0.5; }
    { heal(120); const c = g.home; o.across = +Math.hypot(g.pos.x - (2 * c.x - pl.pos.x), g.pos.z - (2 * c.z - pl.pos.z)).toFixed(2); }
    o.rounds = []; for (let round = 0; round < 5 && !g.dead; round++) { const b = g.bowls[round % 4], c = g.home, dx = b.pos.x - c.x, dz = b.pos.z - c.z;
      const ang = Math.atan2(dz, dx), at = (a, r) => T.runTo(c.x + Math.cos(a) * r, c.z + Math.sin(a) * r, 300);
      at(ang, 6.5); heal(5); T.face(b.top.x, b.top.z); __sim(2); cast('ember'); heal(50); const lit = b.lit;
      at(ang + Math.PI / 2, 7); at(ang + Math.PI, 9.2); for (let i = 0; i < 200 && g.mode !== 'open'; i++) heal(1); const op = g.mode, hp0 = g.hp;
      if (round === 0 && g.open) { pl.teleport(new pl.pos.constructor(g.pos.x + 2, g.pos.y + 6, g.pos.z), 0); __sim(8); __sim(1, { press: ['dodge'] }); heal(60); o.pound = hp0 - g.hp; }
      for (let k = 0; k < 5 && g.open && !g.dead; k++) { const hs = g.hitSphere(); T.face(hs.x, hs.z); __sim(2); cast('ember'); heal(30); }
      o.rounds.push([lit, op, hp0 - g.hp, b.lit].join(':')); for (let i = 0; i < 400 && g.open; i++) heal(1); }
    o.dead = g.dead; for (let w = 0; w < 300 && (G.ui.dialogueActive() || G.celeb); w++) __sim(2, { press: w % 2 ? [] : ['confirm'] }); o.charm = !!s.guard.mum;
    // the Mask Charm: stand still and gloomlings lose sight of you
    G.peace = true; const worn = s.charms.slice(); s.charms = ['mask']; G.applyUpgrades(); { const hh = M.heart.pos; T.tp(hh.x + 4, hh.y + 0.5, hh.z + 4); } __sim(60); o.hidden = !!G.masked;
    T.runTo(pl.pos.x + 4, pl.pos.z, 60); o.seenMoving = !G.masked; s.charms = worn; G.applyUpgrades(); __sim(10);
    return o; });
  check('the Masquer: it stands across its ring from you and blows glance off; walk it into a lit bowl and its mask cracks (a ground pound twice); the Mask Charm hides you while you stand still',
    r.woke && r.shrug && r.across < 1 && r.pound >= 2 && r.dead && r.charm && r.hidden && r.seenMoving, JSON.stringify(r));
  // the Playhouse east of Mummerfold: walk the track's mummer a stage's width at a time; sleep it, a pillar under it; turn the canopied one so the walk to the lift drives it onto its plate; a square walked on the lift with a gust at each corner
  r = await ev(async () => { const G = __G, P = G.play, M = G.mum, pl = G.player, s = G.state, o = {}; G.peace = true; T.plain(); M.reset(); const C = P.C, y0 = P.y0;
    const cast = (k, m) => { G.spells.cd[k] = 0; G.spells.cast(k); for (let i = 0; i < 150; i++) { __sim(1); if (m && m.awake === (k === 'ember')) break; } __sim(5); };
    const look = (q) => { const p = pl.pos; __cam.yaw = Math.atan2(q.x - p.x, q.z - p.z) - Math.PI; __sim(2); };
    const walkTo = (x, z, tol = 0.25) => { for (let i = 0; i < 600; i++) { const q = pl.pos, d = Math.hypot(x - q.x, z - q.z); if (d < tol) return true; __cam.yaw = Math.atan2(x - q.x, z - q.z) - Math.PI; __sim(1, { axes: { moveY: d < 1.5 ? -0.35 : -1 } }); } return false; };
    const at = (dx, dz) => [C.x + dx, C.z + dz], go = (dx, dz, tol) => walkTo(C.x + dx, C.z + dz, tol);
    // the ground: the track's mummer copies you only on the little stage; across it, off it, round, and on again
    T.tp(...[C.x - 14.7, y0 + 1, C.z + 6]); look(P.m0.pos); cast('ember', P.m0); o.a0 = P.m0.awake; o.passes = 0;
    for (let k = 0; k < 4 && P.m0.pos.x < C.x + 5.2; k++) { o.passes++; go(-14.7, 6); go(-9.2, 6); go(-7, 6); go(-7, 10.5); go(-17.5, 10.5); go(-17.5, 6); }
    o.x0 = +(P.m0.pos.x - C.x).toFixed(2); go(-2, -4); look(P.m0.pos); cast('tide', P.m0); o.s0 = !P.m0.awake;
    const m0 = P.m0; pl.teleport(new pl.pos.constructor(m0.pos.x, m0.pos.y + 3.3, m0.pos.z), 0); __sim(20); o.onCap = pl.standingOn === m0.pf;
    G.spells.cd.terra = 0; G.spells.cast('terra'); __sim(60); o.capY = +(m0.pos.y + 3 - y0).toFixed(2);
    __cam.yaw = -Math.PI / 2; __sim(2); __sim(1, { press: ['jump'], held: ['jump'], axes: { moveY: -1 } }); for (let i = 0; i < 60 && !(pl.grounded && i > 5); i++) __sim(1, { held: ['jump'], axes: { moveY: -0.6 } }); __sim(10);
    o.f1 = pl.grounded && Math.abs(pl.pos.y - (y0 + 10)) < 0.5;
    // the first floor: the canopy keeps the rain off; one gust and the walk to the lift drives it into its plate's corner
    go(7.6, -9); look(P.m1.pos); cast('ember', P.m1); look(P.m1.pos); cast('tide'); o.dry = P.m1.awake; look(P.m1.pos); G.spells.cd.gale = 0; G.spells.cast('gale'); __sim(20); o.t1 = P.m1.turn;
    go(15.45, 0.2, 0.3); o.p1 = P.plate1.pressed; for (let i = 0; i < 300 && P.lift1.top < y0 + 18.95; i++) __sim(1); __sim(10); o.f2 = Math.abs(pl.pos.y - (y0 + 19)) < 0.5;
    // the second floor: a square on the lift, a gust at each corner
    go(12, 2); look(P.m2.pos); cast('ember', P.m2); go(9.4, 3.6, 0.2); go(9.4, 7.4, 0.2); look(P.m2.pos); G.spells.cd.gale = 0; G.spells.cast('gale'); __sim(15); o.t2 = P.m2.turn;
    go(5.6, 7.4, 0.2); look(P.m2.pos); G.spells.cd.gale = 0; G.spells.cast('gale'); __sim(15); go(5.6, 3.6, 0.2); __sim(60); o.k = +((P.m2.pos.z - P.z2a) / (P.z2b - P.z2a)).toFixed(2); o.liftY = +(P.lift2.top - y0).toFixed(2);
    go(2.2, 1.6); __sim(20); o.top = pl.grounded && Math.abs(pl.pos.y - (y0 + 27)) < 0.5;
    // the garrison, the chest, the shard and the Slippers
    __sim(30); o.guards = P.guards.length; for (const g of P.guards) if (!g.dead) g.die(G); __sim(30); const ch = P.chest.position; T.tp(ch.x + 1.8, ch.y + 0.5, ch.z); __sim(10); T.face(ch.x, ch.z); __sim(2); __sim(1, { press: ['interact'] }); __sim(30); await new Promise((res) => setTimeout(res, 80)); __sim(5); for (let w = 0; w < 4 && G.celeb; w++) { __sim(1, { press: ['interact'] }); __sim(60); }
    o.done = !!s.play.done; const sh = G.missions.shards['mum-play']; o.shard = !!sh && !!s.solved['m-' + sh.id]; o.slip = !!G.slippers;
    // the Slippers: a jump just as you land goes higher
    { T.tp(C.x - 18, y0 + 1, C.z - 4); __sim(20); const hi = () => { let top = pl.pos.y; for (let i = 0; i < 150; i++) { __sim(1, i < 14 ? { held: ['jump'] } : {}); top = Math.max(top, pl.pos.y); if (pl.grounded && i > 4) break; } return top; };
      const g0 = pl.pos.y; __sim(1, { press: ['jump'], held: ['jump'] }); const h1 = hi() - g0; __sim(1, { press: ['jump'], held: ['jump'] }); const h2 = hi() - g0; o.h = [+h1.toFixed(2), +h2.toFixed(2)]; }
    T.unplain(); return o; });
  check('the Playhouse: the track\'s mummer walked a stage\'s width at a time, put to sleep and raised on a pillar; the canopied mummer turned so the walk to the lift drives it onto its plate; a square on the lift; the chest, the shard and the Dancer\'s Slippers',
    r.a0 && r.x0 > 5 && r.s0 && r.onCap && r.capY > 7.3 && r.f1 && r.dry && r.t1 === 1 && r.p1 && r.f2 && r.t2 === 1 && r.k > 0.99 && r.top && r.guards === 6 && r.done && r.shard && r.slip && r.h[1] > r.h[0] + 0.4, JSON.stringify(r));

  // Glissmere: ice blocks slide until something stops them (a gust shoves one, Tide freezes water a while, Ember melts drifts, Terra raises a stud);
  // the needle, the frozen lane, the causeway ride; the Floe Heart; the floe stack, Ivo's ice-house and the feat
  r = await ev(async () => { const G = __G, s = G.state, V = G.voyage, Gl = G.gliss, S = s.gliss, pl = G.player, o = {}, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll', 'ring', 'year', 'tind', 'weir', 'wool', 'trun', 'lode', 'slip', 'sway', 'span', 'mum', 'gliss']; G.peace = true; o.found = !!s.wonders.gliss;
    if (G.level !== 'gliss') { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 40; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'gliss') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); }
    o.there = G.level === 'gliss'; T.plain(); Gl.reset();
    const look = (q) => { const p = pl.pos; __cam.yaw = Math.atan2(q.x - p.x, q.z - p.z) - Math.PI; pl.yaw = __cam.yaw + Math.PI; __sim(2); };
    const gust = (q) => { look(q); G.spells.cd.gale = 0; G.spells.cast('gale'); __sim(4); };
    const at = (R, i, j, dy = 1) => { const c = Gl.cellPos(R, i, j); return c.setY(c.y + dy); };
    const tpc = (R, i, j, dx = 0, dz = 0) => { const c = at(R, i, j, 0.5); T.tp(c.x + dx, c.y, c.z + dz); };
    const bk = (R, i, j) => Gl.blocks.find((b) => b.R === R && b.home[0] === i && b.home[1] === j);
    const slide = (b) => { for (let i = 0; i < 200 && b.dir; i++) __sim(1); return b.i + ',' + b.j; };
    const tide = (q) => { look(q); G.spells.cd.tide = 0; G.spells.cast('tide'); __sim(50); };
    const jumpTo = (q, dj = 14) => { const yawTo = () => { __cam.yaw = Math.atan2(q.x - pl.pos.x, q.z - pl.pos.z) - Math.PI; }; yawTo(); __sim(1, { press: ['jump'], held: ['jump'], axes: { moveY: -1 } }); for (let i = 0; i < dj; i++) { yawTo(); __sim(1, { held: ['jump'], axes: { moveY: -1 } }); }
      if (dj > 14) __sim(1, { press: ['jump'], held: ['jump'], axes: { moveY: -1 } }); for (let i = 0; i < 40; i++) { yawTo(); __sim(1, { held: ['jump'], axes: { moveY: Math.hypot(q.x - pl.pos.x, q.z - pl.pos.z) > 0.8 ? -0.7 : 0 } }); } __sim(30); };
    // east: a stud stops the block in the needle's line; then it stops beside the needle, and a double jump from it reaches the top
    const E = Gl.rinks.east, bE = bk(E, 8, 1); tpc(E, 5, 1); G.spells.kind = 'terra'; G.spells.cd.terra = 0; G.spells.cast('terra'); __sim(40); o.stud = Gl.studs.length > 0;
    tpc(E, 9, 1); __sim(10); gust(Gl.bpos(bE).clone()); o.e1 = slide(bE); tpc(E, 6, 0); __sim(10); gust(Gl.bpos(bE).clone()); o.e2 = slide(bE);
    { const bp = Gl.bpos(bE).clone(); pl.teleport(bp.clone().setY(bp.y + 2.6)); __sim(20); } jumpTo(Gl.needle, 22); o.top = Math.abs(pl.pos.y - Gl.needle.y) < 0.3; o.l0 = S.lamps[0];
    // north: melt the drift (from the side: Ember at the block melts it), freeze the lane, shove the block onto the plate; the cage lifts
    const N = Gl.rinks.north, bN = bk(N, 4, 6); tpc(N, 1, 5); look(at(N, 4, 5, 0)); G.spells.cd.ember = 0; G.spells.cast('ember'); __sim(40); o.drift = Gl.kind(N, 4, 5) === '.';
    tpc(N, 6, 7); tide(at(N, 4, 3, 0)); o.lane = Gl.kind(N, 4, 3) + Gl.kind(N, 4, 4); tpc(N, 4, 7); gust(Gl.bpos(bN).clone()); o.n1 = slide(bN); __sim(120); o.cage = Gl.cageK[0] > 0.99;
    tpc(N, 7, 5); look(Gl.lamps[1].lamp.top); G.spells.cd.ember = 0; G.spells.cast('ember'); __sim(60); o.l1 = S.lamps[1];
    // west: freeze the first gap from the dock, ride the block west, freezing the gaps ahead; on the islet's plate it lifts the cage
    const C = Gl.rinks.cause, bW = bk(C, 46, 0); tpc(C, 44, 0); tide(at(C, 40, 0, 0)); o.g40 = Gl.kind(C, 40, 0);
    { const bp = Gl.bpos(bW).clone(); pl.teleport(bp.clone().setY(bp.y + 2.6)); __sim(20); } look(at(C, 0, 0, 0)); G.spells.cd.gale = 0; G.spells.cast('gale'); __sim(2); o.rode = !!bW.dir;
    for (let i = 0; i < 900 && (bW.dir || i < 5); i++) { __cam.yaw = Math.PI / 2; pl.yaw = 3 * Math.PI / 2; if (G.spells.cd.tide <= 0) G.spells.cast('tide'); __sim(1); if (bW.sinkT > 0 || bW.gone) break; }
    o.w = bW.i + ',' + bW.j; o.wP = !!Gl.plates.find((q) => q.R === C).pressed; __sim(200); const L2 = Gl.lamps[2].pos; T.runTo(L2.x + 1.8, L2.z, 400); __sim(30); if (!S.lamps[2]) { look(Gl.lamps[2].lamp.top); G.spells.cd.ember = 0; G.spells.cast('ember'); __sim(60); } o.l2 = S.lamps[2]; o.frozen = Gl.kind(C, 24, 0) === '=';
    const hh = Gl.heart.pos; T.tp(hh.x + 3, hh.y + 0.5, hh.z); __sim(10); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!s.heart34;
    for (let w = 0; w < 300 && (G.ui.dialogueActive() || G.celeb); w++) __sim(2, { press: w % 2 ? [] : ['confirm'] });
    // the lead: freeze out to the floe stack a patch at a time, a stud on the ice beside it, and up (the blossom)
    const L = Gl.rinks.lead; tpc(L, 6, 13, 0, 4); o.steps = [];
    for (let k = 0; k < 6; k++) { tide(at(L, 6, 8, 0)); let jj = 99; for (let j = 13; j >= 8; j--) { if (Gl.kind(L, 6, j) === 'f') jj = j; else break; } o.steps.push(jj); if (jj === 99) break; tpc(L, 6, jj); __sim(20); if (jj === 8) break; }
    G.spells.kind = 'terra'; G.spells.cd.terra = 0; G.spells.cast('terra'); __sim(40); jumpTo(Gl.floe); o.blossom = !!s.blossoms?.['gliss-floe'];
    for (let w = 0; w < 300 && (G.ui.dialogueActive() || G.celeb); w++) __sim(2, { press: w % 2 ? [] : ['confirm'] });
    // Ivo's ice-house: five shoves fill the three bays
    const I = Gl.rinks.ivo, A = bk(I, 2, 5), B = bk(I, 3, 2), Cb = bk(I, 6, 3); const shove = (b, si, sj) => { tpc(I, si, sj); __sim(5); gust(Gl.bpos(b).clone()); return slide(b); };
    o.ivoBays = [shove(A, 2, 6), shove(B, 3, 3), shove(B, 2, 1), shove(B, 4, 2), shove(Cb, 6, 4)].join(' '); __sim(10); o.ivo = !!S.ivo;
    for (let w = 0; w < 300 && (G.ui.dialogueActive() || G.celeb); w++) __sim(2, { press: w % 2 ? [] : ['confirm'] }); o.ivoDone = !!s.folk.talked.ivo;
    // the feat: a stud raised in a sliding block's path stops it
    const bF = bk(E, 4, 6); tpc(E, 3, 6); gust(Gl.bpos(bF).clone()); { const c = at(E, 8, 6, 0.3); pl.teleport(c); __sim(1); } G.spells.kind = 'terra'; G.spells.cd.terra = 0; G.spells.cast('terra'); o.fs = slide(bF); o.feat = Gl.feat;
    for (let w = 0; w < 600 && (G.ui.dialogueActive() || G.celeb); w++) __sim(2, { press: w % 2 ? [] : ['confirm'] });
    T.unplain(); return o; });
  check('Glissmere: a gust shoves an ice block until something stops it; a stud stops it beside the needle, a melted drift and a frozen lane let it onto the north plate, Tide freezes the causeway\'s gaps ahead of the block you ride; the Floe Heart; the floe stack, Ivo\'s bays, the feat',
    r.found && r.there && r.stud && r.e1 === '6,1' && r.e2 === '6,3' && r.top && r.l0 && r.drift && r.lane === 'ff' && r.n1 === '4,2' && r.cage && r.l1 && r.g40 === 'f' && r.rode && r.w === '1,0' && r.wP && r.l2 && r.frozen && r.heart && r.blossom && r.ivoBays === '2,0 3,1 4,1 4,0 6,0' && r.ivo && r.ivoDone && r.fs === '7,6' && r.feat, JSON.stringify(r));
  // the Floe Tusker: blows glance off its hide; melt the cracked ice in its charge's path and it founders (anything hurts it, a ground pound twice); the Floe Charm freezes foes round a ground pound
  r = await ev(async () => { const G = __G, Gl = G.gliss, pl = G.player, s = G.state, o = {}; G.peace = false; const cast = (k) => { G.spells.cd[k] = 0; G.spells.cast(k); }, g = G.guardians.by.gliss, A = Gl.rinks.arena;
    const heal = (n) => { for (let i = 0; i < n; i++) { pl.hp = pl.maxHp; __sim(1); } };
    const at = (i, j, dy = 0) => { const c = Gl.cellPos(A, i, j); return c.setY(c.y + dy); }, cell = (v) => Math.round(v / 3 - 0.5), cl = (v, a, b) => Math.max(a, Math.min(b, v));
    const look = (q) => { const p = pl.pos; __cam.yaw = Math.atan2(q.x - p.x, q.z - p.z) - Math.PI; pl.yaw = __cam.yaw + Math.PI; __sim(1); };
    g.since = G.time - 30; { const c = at(5, 8, 0.5); T.tp(c.x, c.y, c.z); } for (let i = 0; i < 200 && !g.awake; i++) __sim(1); o.woke = g.awake;
    { const hs = g.hitSphere(); look(hs); cast('ember'); heal(30); o.shrug = g.maxHp - g.hp < 0.5; } o.opens = 0;
    for (let round = 0; round < 5 && !g.dead && g.hp > 0; round++) {
      const gi = cl(cell(g.pos.x - A.x0), 1, 8), gj = cell(g.pos.z - A.z0), me = at(gi, Math.min(9, gj + 4), 0.5); T.tp(me.x, me.y, me.z); heal(1); look(at(gi, Math.min(8, gj + 2))); cast('ember'); heal(20);
      for (let i = 0; i < 400 && !g.open; i++) heal(1); if (!g.open) continue; o.opens++; const hp0 = g.hp;
      if (round === 0) { pl.teleport(new pl.pos.constructor(g.pos.x + 2.5, g.pos.y + 6, g.pos.z), 0); __sim(8); __sim(1, { press: ['dodge'] }); heal(60); o.pound = hp0 - g.hp; }
      for (let k = 0; k < 5 && g.open && g.hp > 0; k++) { look(g.hitSphere()); cast('ember'); heal(25); } for (let i = 0; i < 400 && g.open; i++) heal(1); }
    o.dead = g.dead; for (let w = 0; w < 300 && (G.ui.dialogueActive() || G.celeb); w++) __sim(2, { press: w % 2 ? [] : ['confirm'] }); o.charm = !!s.guard.gliss;
    // the Floe Charm: a ground pound freezes the gloomlings round you
    G.peace = true; const worn = s.charms.slice(); s.charms = ['floe']; G.applyUpgrades(); const hh = Gl.heart.pos; T.tp(hh.x + 6, hh.y + 0.5, hh.z + 6); __sim(10);
    const GC = G.gloomlings.find((x) => x.constructor.name === 'Gloomling').constructor, foe = new GC(new pl.pos.constructor(pl.pos.x + 2.5, pl.pos.y, pl.pos.z), G.scene, 'gliss'); foe.obj.userData.level = 'gliss'; foe.hp = 6; G.gloomlings.push(foe); __sim(2); /* a fresh one (the heart's wave took the isle's own), tough enough to stand the blast and the Kiln Mitts' fire */
    pl.teleport(new pl.pos.constructor(pl.pos.x, pl.pos.y + 6, pl.pos.z), 0); __sim(8); __sim(1, { press: ['dodge'] }); __sim(40); o.frozen = !!foe && foe.frozen > 0; foe.dead = true; foe.obj.visible = false; s.charms = worn; G.applyUpgrades(); __sim(10);
    return o; });
  check('the Floe Tusker: blows glance off its hide; melt the cracked ice in its charge and it founders (a ground pound beside it twice); the Floe Charm freezes the gloomlings round a ground pound',
    r.woke && r.shrug && r.opens >= 2 && r.pound >= 2 && r.dead && r.charm && r.frozen, JSON.stringify(r));

  // the Rimelight east of Glissmere: sink the block in a warm spring to plug it, then over the plug to the plate and up the lift;
  // a stud stops the first floor's block under the gangway, a double jump from it; a stud and two plates grow the stair; the chest and the Skater's Blades
  r = await ev(async () => {
    const G = __G, s = G.state, Gl = G.gliss, RL = G.rlight, S = s.rlight, pl = G.player, o = {};
    o.level = G.level; T.plain(); Gl.reset();
    const look = (q) => { const p = pl.pos; __cam.yaw = Math.atan2(q.x - p.x, q.z - p.z) - Math.PI; pl.yaw = __cam.yaw + Math.PI; __sim(2); };
    const gust = (q) => { look(q); G.spells.cd.gale = 0; G.spells.cast('gale'); __sim(4); };
    const at = (R, i, j, dy = 1) => { const c = Gl.cellPos(R, i, j); return c.setY(c.y + dy); };
    const tpc = (R, i, j, dx = 0, dz = 0) => { const c = at(R, i, j, 0.5); T.tp(c.x + dx, c.y, c.z + dz); };
    const bk = (R, i, j) => Gl.blocks.find((b) => b.R === R && b.home[0] === i && b.home[1] === j);
    const slide = (b) => { for (let i = 0; i < 200 && b.dir; i++) __sim(1); return b.i + ',' + b.j; };
    const shove = (R, b, i, j) => { tpc(R, i, j); __sim(10); gust(Gl.bpos(b).clone()); return slide(b); };
    const jumpTo = (q, dj = 14) => { const yawTo = () => { __cam.yaw = Math.atan2(q.x - pl.pos.x, q.z - pl.pos.z) - Math.PI; }; yawTo(); __sim(1, { press: ['jump'], held: ['jump'], axes: { moveY: -1 } }); for (let i = 0; i < dj; i++) { yawTo(); __sim(1, { held: ['jump'], axes: { moveY: -1 } }); }
      if (dj > 14) __sim(1, { press: ['jump'], held: ['jump'], axes: { moveY: -1 } }); for (let i = 0; i < 40; i++) { yawTo(); __sim(1, { held: ['jump'], axes: { moveY: Math.hypot(q.x - pl.pos.x, q.z - pl.pos.z) > 0.8 ? -0.7 : 0 } }); } __sim(30); };
    // the ground: sink the block in a warm spring, then over the plug to the plate by the lift; ride the lift up
    const R0 = Gl.rinks.l0, b0 = bk(R0, 4, 4); o.g1 = shove(R0, b0, 4, 6); __sim(10); o.plug = Gl.kind(R0, 4, 2); for (let i = 0; i < 400 && (b0.sinkT > 0 || b0.gone || b0.i !== 4 || b0.j !== 4); i++) __sim(1); o.back = b0.i + ',' + b0.j;
    o.g2 = shove(R0, b0, 4, 6); o.g3 = shove(R0, b0, 2, 0); __sim(5); o.p0 = !!RL.plate0.pressed;
    { const L = RL.lift; T.tp(L.x, L.top + 0.5, L.z); __sim(10); for (let i = 0; i < 400 && L.top < RL.F1 - 0.01; i++) __sim(1); __sim(10); o.lift = !!S.lift; o.atF1 = +(pl.pos.y - RL.F1).toFixed(2); }
    // the first floor: down, west, down, a stud at the middle of the south edge, east into it
    const R1 = Gl.rinks.l1, b1 = bk(R1, 2, 0); o.f1 = [shove(R1, b1, 2, -1), shove(R1, b1, 3, 2), shove(R1, b1, 1, 1)];
    tpc(R1, 3, 6); G.spells.kind = 'terra'; G.spells.cd.terra = 0; G.spells.cast('terra'); __sim(40); o.stud = Gl.studs.length;
    o.f1.push(shove(R1, b1, 0, 6));
    { const bp = Gl.bpos(b1).clone(); pl.teleport(bp.clone().setY(bp.y + 2.6)); __sim(20); } jumpTo(RL.gangTip, 22); o.gang = +(pl.pos.y - RL.F2).toFixed(2);
    T.runTo(RL.gangTip.x, RL.gangTip.z + 9, 300); __sim(10); o.f2 = !!S.f2;
    // the second floor: the stud route, both plates
    const R2 = Gl.rinks.l2, bA = bk(R2, 5, 0), bB = bk(R2, 6, 4); o.f2m = [shove(R2, bA, 6, 0), shove(R2, bA, 0, -1)];
    tpc(R2, 6, 1); G.spells.cd.terra = 0; G.spells.cast('terra'); __sim(40); o.f2m.push(shove(R2, bB, 6, 5), shove(R2, bB, 7, 2)); __sim(10); o.stair = !!S.stair;
    __sim(200); o.steps = RL.steps.filter((x) => x.on).length;
    // up the stair
    { const s0 = RL.steps[0].p; T.tp(s0.x, RL.steps[0].y + 0.5, s0.z); __sim(10); for (const st of RL.steps) T.runTo(st.p.x, st.p.z, 120); T.runTo(RL.topAt.x + 2, RL.topAt.z, 200); __sim(20); o.top = +(pl.pos.y - RL.TOPy).toFixed(2); }
    __sim(30); o.guards = RL.guards.length; for (const g of RL.guards) if (!g.dead) g.die(G); __sim(30); const ch = RL.chest.position; T.tp(ch.x + 1.8, ch.y + 0.5, ch.z); __sim(10); T.face(ch.x, ch.z); __sim(2); __sim(1, { press: ['interact'] }); __sim(30); await new Promise((res) => setTimeout(res, 80)); __sim(5); for (let w = 0; w < 4 && G.celeb; w++) { __sim(1, { press: ['interact'] }); __sim(60); }
    o.done = !!s.rlight.done; const sh = G.missions.shards['gliss-rlight']; o.shard = !!sh && !!s.solved['m-' + sh.id]; o.blades = !!G.blades;
    T.unplain(); return o;
  });
  check('the Rimelight: a sunk block plugs a warm spring and the next crosses it to the plate; the lift; a stud stops the block under the gangway and a double jump from it reaches the second floor; two plates grow the stair; the chest, the shard and the Skater\'s Blades',
    r.level === 'gliss' && r.plug === '=' && r.g3 === '6,0' && r.p0 && r.lift && Math.abs(r.atF1) < 0.3 && r.stud >= 1 && r.f1[3] === '2,6' && Math.abs(r.gang) < 0.3 && r.f2 && r.stair && r.steps === 12 && Math.abs(r.top) < 0.3 && r.guards === 6 && r.done && r.shard && r.blades, JSON.stringify(r));
  // the Clocktower east of Clockroot: the gear bridge, the lift, the pistons, the cog steps, the garrison, the compass
  r = await ev(() => { const G = __G, Tw = G.tower, pl = G.player, o = {}, V = G.voyage, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm']; G.peace = true;
    if (G.level !== 'clock') { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'clock') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); }
    const gust = () => Tw.gust(pl, { x: Math.sin(pl.yaw), y: 0, z: Math.cos(pl.yaw) }), g0 = Tw.gears[0];
    T.tp(Tw.bridgeAt.x, Tw.bridgeAt.y + 0.5, Tw.bridgeAt.z); __sim(20); T.face(g0.pos.x, g0.pos.z); gust(); __sim(5); T.face(Tw.C.x, Tw.C.z);
    for (let i = 0; i < 600; i++) { __sim(1, { axes: { moveY: -1 } }); if (Math.hypot(pl.pos.x - Tw.C.x, pl.pos.z - Tw.C.z) < 9) break; } o.bridge = Math.hypot(pl.pos.x - Tw.C.x, pl.pos.z - Tw.C.z) < 9.5 && Math.abs(pl.pos.y - Tw.y0) < 1;
    const L = Tw.lift.p; T.tp(L.x, L.top + 0.5, L.z); __sim(10); T.face(Tw.gears[1].pos.x, Tw.gears[1].pos.z); gust(); __sim(400); o.lift = pl.pos.y > Tw.y0 + 11.5;
    Tw.gears[2].spin = 11; __sim(60); o.pistons = Tw.pistons.every((q, i) => q.plat.top - (i ? Tw.pistons[i - 1].plat.top : Tw.y0 + 12) < 2.8) && Tw.pistons.at(-1).plat.top > Tw.y0 + 24 - 2.8;
    Tw.gears[3].spin = 12; __sim(150); o.cogs = Tw.cogs.every((c) => c.on);
    T.tp(Tw.C.x - 3, Tw.y0 + 36.5, Tw.C.z); __sim(30); o.guards = Tw.guards.length; for (const g of Tw.guards) g.die(G); __sim(20);
    const it = Tw.interact(Tw.chest.position.clone().add(new pl.pos.constructor(0, 0, 2))); it?.act(); __sim(300); o.done = !!G.state.tower.done; return o; });
  check('the Clocktower: a gear bridge, a lift, pistons and cog steps, the garrison, the Wayfarer\'s Compass', r.bridge && r.lift && r.pistons && r.cogs && r.guards === 6 && r.done, JSON.stringify(r));
  // the Ember Forge by the Cinderglass hub: lava burns, water cools a path, fire and bellows lift you, water sets the lavafalls to climb, the garrison, the gauntlet
  r = await ev(() => { const G = __G, Fg = G.forge, pl = G.player, o = {}, V = G.voyage, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm']; G.peace = true;
    if (G.level !== 'cinder') { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'cinder') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); }
    T.tp(Fg.from.x, Fg.from.y + 0.5, Fg.from.z); __sim(20); const hp = pl.hp; for (let i = 0; i < 400; i++) { T.face(Fg.C.x, Fg.C.z); __sim(1, { axes: { moveY: -1 } }); if (pl.hp < hp) break; } o.burns = pl.hp < hp; pl.hp = pl.maxHp;
    for (const c of Fg.cells) G.spells.waterAt(c.p.clone().setY(c.p.y + 0.5), 0.5); __sim(5); const hp2 = pl.hp;
    for (let i = 0; i < 400; i++) { T.face(Fg.forgeAt.x, Fg.forgeAt.z); __sim(1, { axes: { moveY: -1 } }); if (Math.hypot(pl.pos.x - Fg.forgeAt.x, pl.pos.z - Fg.forgeAt.z) < 3.5) break; } o.cooled = pl.hp === hp2 && Math.hypot(pl.pos.x - Fg.forgeAt.x, pl.pos.z - Fg.forgeAt.z) < 4;
    G.spells.fireAt(Fg.top.clone(), 1); const B = Fg.bellowsAt, away = B.clone().sub(Fg.forgeAt).setY(0).normalize().multiplyScalar(3); T.tp(B.x + away.x, Fg.y0 + 0.5, B.z + away.z); __sim(10); T.face(B.x, B.z); Fg.gust(pl, { x: Math.sin(pl.yaw), y: 0, z: Math.cos(pl.yaw) });
    T.tp(Fg.forgeAt.x, Fg.y0 + 2.2, Fg.forgeAt.z); for (let i = 0; i < 200; i++) __sim(1, { held: ['jump'] }); o.lifted = pl.pos.y > Fg.y0 + 12;
    for (const f of Fg.falls) G.spells.waterAt(f.p.clone().setY(f.p.y + 1.5), 1); __sim(5); o.falls = Fg.falls.every((f) => f.frozen > 0 && G.platforms.includes(f.plat));
    T.tp(Fg.C.x - 3, Fg.y0 + 24.5, Fg.C.z); __sim(30); o.guards = Fg.guards.length; for (const g of Fg.guards) g.die(G); __sim(20);
    const it = Fg.interact(Fg.chest.position.clone().add(new pl.pos.constructor(0, 0, 2))); it?.act(); __sim(300); o.done = !!G.state.forge.done && G.cdRate >= 1.25; return o; });
  check('the Ember Forge: lava burns, water cools a path, fire and bellows lift you, lavafalls set to stone, the garrison, the Forge Gauntlet', r.burns && r.cooled && r.lifted && r.falls && r.guards === 6 && r.done, JSON.stringify(r));
  // the Frost Vault north-west of Rimehollow: cold even when the isle is warm, a bowl and ice ledges up a frost pillar, fire melts the ice wall, the garrison, one more heart
  r = await ev(() => { const G = __G, Vt = G.vault, R = G.rime, pl = G.player, o = {}, V = G.voyage, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm']; G.peace = true;
    if (G.level !== 'rime') { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'rime') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); }
    T.tp(Vt.from.x, Vt.from.y + 0.5, Vt.from.z); __sim(20); for (let i = 0; i < 500; i++) { T.face(Vt.C.x, Vt.C.z); __sim(1, { axes: { moveY: -1 } }); if (Math.hypot(pl.pos.x - Vt.C.x, pl.pos.z - Vt.C.z) < 9) break; }
    o.walkedIn = Math.abs(pl.pos.y - Vt.y0) < 1 && Math.hypot(pl.pos.x - Vt.C.x, pl.pos.z - Vt.C.z) < 9.5; __sim(240); o.cold = R.warmth < 0.95;
    const P0 = Vt.pillars[0], w = P0.w; G.spells.fireAt(P0.bowl.top.clone(), 1); o.bowl = P0.bowl.lit;
    T.tp(w.x + (P0.bowl.pos.x - w.x) * 0.75, w.base + 0.3, w.z + (P0.bowl.pos.z - w.z) * 0.75); __sim(10);
    for (let k = 0; k < 10; k++) { if (pl.pos.y > Vt.y0 + 10) break; const d = Math.hypot(pl.pos.x - w.x, pl.pos.z - w.z), dx = (w.x - pl.pos.x) / d, dz = (w.z - pl.pos.z) / d; G.spells.waterAt(new pl.pos.constructor(w.x - dx * w.r, pl.pos.y + 2.2, w.z - dz * w.r), 0.6); __sim(5);
      const led = R.ice.filter((q) => Math.abs(q.top - (pl.pos.y + 2.2)) < 1.5).sort((a, b) => b.top - a.top)[0]; if (!led) break; T.face(led.x, led.z); __sim(1, { press: ['jump'], held: ['jump'] });
      for (let f = 0; f < 50; f++) { T.face(led.x, led.z); __sim(1, { axes: { moveY: Math.hypot(pl.pos.x - led.x, pl.pos.z - led.z) > 0.3 ? -1 : 0 }, held: ['jump'] }); if (pl.grounded && f > 4) break; } }
    o.climbed = pl.pos.y > Vt.y0 + 9;
    for (let k = 0; k < 3; k++) G.spells.fireAt(Vt.block.m.position.clone(), 1); o.melted = !Vt.block.m.visible;
    T.tp(Vt.C.x - 3, Vt.y0 + 24.5, Vt.C.z); __sim(30); o.guards = Vt.guards.length; for (const g of Vt.guards) g.die(G); __sim(20); const hp0 = G.state.maxHp;
    const it = Vt.interact(Vt.chest.position.clone().add(new pl.pos.constructor(0, 0, 2))); it?.act(); __sim(300); o.done = !!G.state.vault.done && G.state.maxHp === hp0 + 1; return o; });
  check('the Frost Vault: always cold, a bowl and ice ledges up a frost pillar, fire melts the ice wall, the garrison, the Hearth Amulet', r.walkedIn && r.cold && r.bowl && r.climbed && r.melted && r.guards === 6 && r.done, JSON.stringify(r));
  // the Sunken Grotto east of Tidewell: the conch calls the tide up the shaft, the raft rides it, three horns call the great tide, the garrison, the Lodestone Pearl
  r = await ev(() => { const G = __G, Gr = G.grotto, pl = G.player, o = {}, V = G.voyage, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm']; G.peace = true;
    if (G.level !== 'tide') { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'tide') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); }
    const gu = () => Gr.gust(pl, { x: Math.sin(pl.yaw), y: 0, z: Math.cos(pl.yaw) });
    T.tp(Gr.from.x, Gr.from.y + 0.5, Gr.from.z); __sim(20); for (let i = 0; i < 500; i++) { T.face(Gr.C.x, Gr.C.z); __sim(1, { axes: { moveY: -1 } }); if (Math.hypot(pl.pos.x - Gr.C.x, pl.pos.z - Gr.C.z) < 10) break; }
    o.walkedIn = Math.abs(pl.pos.y - Gr.y0) < 1 && !!G.state.grotto.seen;
    const c = Gr.conch.p, off = c.clone().sub(Gr.C).setY(0).normalize().multiplyScalar(3); T.tp(c.x + off.x, Gr.y0 + 0.5, c.z + off.z); __sim(10); T.face(c.x, c.z); gu();
    const sd = new pl.pos.constructor(-Gr.dir.z, 0, Gr.dir.x); T.tp(Gr.C.x + sd.x * 6, Gr.y0 + 0.5, Gr.C.z + sd.z * 6); __sim(5);
    for (let i = 0; i < 120; i++) { T.face(Gr.C.x, Gr.C.z); __sim(1, { axes: { moveY: Math.hypot(pl.pos.x - Gr.C.x, pl.pos.z - Gr.C.z) > 0.5 ? -1 : 0 } }); } for (let i = 0; i < 900; i++) { __sim(1); if (pl.pos.y > Gr.y0 + 11) break; } o.rode = pl.pos.y > Gr.y0 + 11;
    for (const h of Gr.horns) { const d = h.p.clone().sub(Gr.C).setY(0).normalize(); T.tp(Gr.C.x + d.x * 6.2, Gr.y0 + 12.3, Gr.C.z + d.z * 6.2); __sim(8); T.face(h.p.x, h.p.z); gu(); __sim(20); } o.surge = Gr.surge > 0;
    T.tp(Gr.C.x, Gr.wy + 1, Gr.C.z); __sim(320); o.high = pl.pos.y > Gr.y0 + 23.5; const Tp = Gr.topAt; for (let i = 0; i < 120; i++) { T.face(Tp.x, Tp.z); __sim(1, { axes: { moveY: -1 } }); if (Math.hypot(pl.pos.x - Tp.x, pl.pos.z - Tp.z) < 3) break; }
    __sim(20); o.guards = Gr.guards.length; for (const g of Gr.guards) g.die(G); __sim(20); const m0 = G.magnet; const it = Gr.interact(Gr.chest.position.clone()); it?.act(); __sim(300); o.done = !!G.state.grotto.done && G.magnet === m0 + 6; return o; });
  check('the Sunken Grotto: the conch calls the tide up the shaft, the raft rides it, three horns call the great tide, the garrison, the Lodestone Pearl', r.walkedIn && r.rode && r.surge && r.high && r.guards === 6 && r.done, JSON.stringify(r));
  // the Thornkeep south of Bloomreach: burn the thorns, water the bud, climb the vine, gust seeds into the pot, water it, climb, the garrison, the Heartwood Seed
  r = await ev(() => { const G = __G, K = G.thornkeep, pl = G.player, o = {}, V = G.voyage, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm']; G.peace = true; const P3 = (x, y, z) => new pl.pos.constructor(x, y, z);
    if (G.level !== 'bloom') { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'bloom') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); }
    const climb = (plats) => { for (const lp of plats) for (let f = 0; f < 60; f++) { T.face(lp.x, lp.z); const d = Math.hypot(pl.pos.x - lp.x, pl.pos.z - lp.z); if (f === 1) __sim(1, { press: ['jump'], held: ['jump'] }); else __sim(1, { axes: { moveY: d > 0.35 ? -1 : 0 }, held: ['jump'] }); if (f > 6 && pl.grounded) break; } };
    T.tp(K.from.x, K.from.y + 0.5, K.from.z); __sim(20); for (let i = 0; i < 500; i++) { T.face(K.C.x, K.C.z); __sim(1, { axes: { moveY: -1 } }); if (Math.hypot(pl.pos.x - K.C.x, pl.pos.z - K.C.z) < 11) break; } o.walkedIn = !!K.S.seen;
    const b0 = K.buds[0], b2 = K.buds[1]; G.spells.waterAt(b0.p.clone().setY(b0.p.y + 0.6), 1); o.thornsBlock = b0.state === 'bud';
    G.spells.fireAt(b0.p.clone().setY(b0.p.y + 1), 1); G.spells.fireAt(b0.p.clone().setY(b0.p.y + 1), 1); G.spells.waterAt(b0.p.clone().setY(b0.p.y + 0.6), 1); __sim(240);
    T.tp(b0.p.x - K.dir.x * 2, b0.p.y + 0.3, b0.p.z - K.dir.z * 2); __sim(10); climb(b0.plats); o.floor1 = pl.pos.y > K.y0 + 11.5;
    const pf = K.puff, back = pf.p.clone().sub(b2.p).setY(0).normalize(); T.tp(pf.p.x + back.x * 2, pf.p.y + 0.3, pf.p.z + back.z * 2); __sim(10); T.face(b2.p.x, b2.p.z); K.gust(pl, { x: Math.sin(pl.yaw), y: 0, z: Math.cos(pl.yaw) }); __sim(240); o.planted = !!K.S.planted;
    G.spells.waterAt(b2.p.clone().setY(b2.p.y + 0.6), 1); __sim(240); const f0 = b2.plats[0]; T.tp(f0.x, f0.top + 0.3, f0.z); __sim(10); climb(b2.plats.slice(1)); o.top = pl.pos.y > K.y0 + 23.5;
    __sim(30); o.guards = K.guards.length; for (const g of K.guards) g.die(G); __sim(20); const h0 = G.state.maxHp; K.interact(K.chest.position.clone())?.act(); __sim(300); o.done = !!K.S.done && G.state.maxHp === h0 + 1; return o; });
  check('the Thornkeep: thorns block the bud until burned, a vine up, seeds blown into the pot, a second vine, the garrison, the Heartwood Seed', r.walkedIn && r.thornsBlock && r.floor1 && r.planted && r.top && r.guards === 6 && r.done, JSON.stringify(r));
  // the Glass Pyramid west of Dunereach: quicksand swallows, water firms a path, gusts clear three drifts off the stair, water and fire bake sand shelves into glass, the garrison, the Sandstrider Sandals
  r = await ev(() => { const G = __G, K = G.pyramid, pl = G.player, o = {}, V = G.voyage, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm']; G.peace = true; T.plain(); // scripted climbs: no Slippers
    if (G.level !== 'dune') { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'dune') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); }
    const climb = (plats) => { for (const lp of plats) for (let f = 0; f < 70; f++) { T.face(lp.x, lp.z); const d = Math.hypot(pl.pos.x - lp.x, pl.pos.z - lp.z); if (f === 1) __sim(1, { press: ['jump'], held: ['jump'] }); else __sim(1, { axes: { moveY: d > 0.35 ? -1 : 0 }, held: f < 10 ? ['jump'] : [] }); if (f > 6 && pl.grounded) break; } };
    T.tp(K.from.x, K.from.y + 0.5, K.from.z); __sim(20); const hp = pl.hp; for (let i = 0; i < 300; i++) { T.face(K.C.x, K.C.z); __sim(1, { axes: { moveY: -1 } }); if (pl.hp < hp) break; } o.swallowed = pl.hp < hp; pl.hp = pl.maxHp;
    for (let k = 0; k <= 12; k++) { const q = K.C.clone().addScaledVector(K.dir, -11 + k); G.spells.waterAt(q.setY(K.y0 + 0.3), 0.5); } __sim(5);
    const st = K.C.clone().addScaledVector(K.dir, -11.5); T.tp(st.x, K.y0 + 0.5, st.z); __sim(10); const hp2 = pl.hp; for (let i = 0; i < 200; i++) { T.face(K.C.x, K.C.z); __sim(1, { axes: { moveY: -1 } }); if (Math.hypot(pl.pos.x - K.C.x, pl.pos.z - K.C.z) < 1.5) break; } o.crossed = pl.hp === hp2 && Math.hypot(pl.pos.x - K.C.x, pl.pos.z - K.C.z) < 2;
    o.dtr = []; for (const d of K.drifts) for (let a = 0; a < 3 && !K.S.drifts[d.i]; a++) { T.tp(d.at.x, d.col.top + 0.5, d.at.z); __sim(5); T.face(d.at.x, d.at.z); o.dtr.push(G.level + ':' + (pl.pos.y - K.y0).toFixed(1) + ':' + Math.hypot(d.at.x - pl.pos.x, d.at.z - pl.pos.z).toFixed(1)); K.gust(pl, { x: Math.sin(pl.yaw), y: 0, z: Math.cos(pl.yaw) }); } o.drifts = K.S.drifts.every(Boolean);
    const s0 = K.steps[0].p, out = new pl.pos.constructor(s0.x - K.F.x, 0, s0.z - K.F.z).normalize(); T.tp(s0.x + out.x * 2, K.y0 + 0.5, s0.z + out.z * 2); __sim(10); climb(K.steps.map((s) => s.p)); o.stair = pl.pos.y > K.y0 + 11;
    for (const s of K.shelves) { G.spells.waterAt(s.at.clone(), 0.6); G.spells.fireAt(s.at.clone(), 0.6); } o.glass = K.S.glass.length === K.shelves.length; const b = K.shelves[0].p; T.tp(b.x, b.top + 0.3, b.z); __sim(10);
    climb([...K.shelves.slice(1).map((q) => q.p), { x: K.F.x, z: K.F.z }]); o.top = pl.pos.y > K.y0 + 23.5;
    __sim(30); o.guards = K.guards.length; for (const g of K.guards) g.die(G); __sim(20); K.interact(K.chest.position.clone())?.act(); __sim(300); T.unplain(); o.done = !!K.S.done && G.longMul === 1.25; return o; });
  check('the Glass Pyramid: quicksand swallows, water firms a path, gusts clear the stair, shelves baked into glass, the garrison, the Sandstrider Sandals', r.swallowed && r.crossed && r.drifts && r.stair && r.glass && r.top && r.guards === 6 && r.done, JSON.stringify(r));
  // the Thunder Tower south of Stormcrest: a bowl's hot air lifts a cloud past the first floor, a thundercloud sailed over two rods breaks the seal, a second bowl lifts a cloud to the top, the garrison, the Thunder Crest
  r = await ev(() => { const G = __G, K = G.stormtower, St = G.storm, pl = G.player, o = {}, V = G.voyage, ids = ['clock', 'wisp', 'cinder', 'tide', 'rime', 'bloom', 'moon', 'dune', 'storm']; G.peace = true;
    if (G.level !== 'storm') { const h = V.helmPos(); T.tp(h.x, h.y + 0.5, h.z); __sim(20); __sim(1, { press: ['interact'] }); __sim(5); for (let i = 0; i < 30; i++) { if (V.map && V.map.sel >= 0 && ids[V.map.sel] === 'storm') break; __sim(2, { axes: { moveX: 1 } }); __sim(2); } __sim(1, { press: ['jump'] }); __sim(200); }
    const gu = () => St.gust(pl, { x: Math.sin(pl.yaw), y: 0, z: Math.cos(pl.yaw) }), [bA, bB] = K.bowls, [cA, cB] = K.clouds;
    const off = (cl, to) => { for (let f = 0; f < 90; f++) { T.face(to.x, to.z); __sim(1, { axes: { moveY: -1 } }); if (f > 10 && pl.grounded && pl.standingOn && pl.standingOn !== cl.plat) break; } };
    T.tp(K.from.x, K.from.y + 0.5, K.from.z); __sim(20); for (let i = 0; i < 400; i++) { T.face(K.C.x, K.C.z); __sim(1, { axes: { moveY: -1 } }); if (Math.hypot(pl.pos.x - K.C.x, pl.pos.z - K.C.z) < 11) break; } o.walkedIn = !!K.S.seen;
    G.spells.fireAt(bA.top.clone(), 1); T.tp(cA.pos.x, cA.plat.top + 0.3, cA.pos.z); __sim(10); T.face(bA.pos.x, bA.pos.z); gu(); for (let k = 0; k < 600; k++) { __sim(1); if (pl.pos.y > K.y0 + 12.8) break; } off(cA, K.F1c); o.floor1 = Math.abs(pl.pos.y - K.y0 - 12) < 0.5;
    for (let i = 0; i < 3; i++) St.waterAt(cB.pos.clone(), 1); T.tp(cB.pos.x, cB.plat.top + 0.3, cB.pos.z); __sim(10);
    for (const rd of K.rods) for (let t = 0; t < 12 && !K.S.rods[rd.i]; t++) { T.face(rd.p.x, rd.p.z); gu(); __sim(30); } o.seal = !K.seal.visible;
    G.spells.fireAt(bB.top.clone(), 1); for (let t = 0; t < 12; t++) { if (Math.hypot(cB.pos.x - bB.pos.x, cB.pos.z - bB.pos.z) < 3.5) break; T.face(bB.pos.x, bB.pos.z); gu(); __sim(30); }
    for (let k = 0; k < 900; k++) { __sim(1); if (pl.pos.y > K.y0 + 24.8) break; } off(cB, K.top); o.top = Math.abs(pl.pos.y - K.y0 - 24) < 0.5;
    __sim(30); o.guards = K.guards.length; for (const g of K.guards) g.die(G); __sim(20); K.interact(K.chest.position.clone())?.act(); __sim(300); o.done = !!K.S.done; return o; });
  check('the Thunder Tower: hot air lifts a cloud past the first floor, a thundercloud strikes two rods and breaks the seal, a second thermal to the top, the garrison, the Thunder Crest', r.walkedIn && r.floor1 && r.seal && r.top && r.guards === 6 && r.done, JSON.stringify(r));
  console.log(logs.join('\n') || 'no page errors');
  await b.close();
})();
