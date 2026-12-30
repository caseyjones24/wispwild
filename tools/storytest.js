// Plays only the story: every chapter turn at Sable's side, a page, calling out a guardian, the sun, giving the light back,
// the ending, and what an older save makes of it. PORT=..., SHOTS=<dir> for pictures. See STORY.md.
const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const url = 'http://localhost:' + (process.env.PORT || 8123) + '/index.html?sim=1&nodyn=1&autostart=1&q=' + (process.env.SHOTS ? 2 : 0), logs = [];
  const open = async (extra, save) => { const c = await b.newContext({ viewport: { width: 1280, height: 720 } }), p = await c.newPage(); p.on('pageerror', (e) => logs.push('PAGEERROR: ' + e.message + '\n' + e.stack)); p.on('console', (m) => { if (m.type() === 'error') logs.push(m.text()); });
    if (save) await p.addInitScript((s) => { if (!localStorage.getItem('wispwild-save-v1')) localStorage.setItem('wispwild-save-v1', s); }, JSON.stringify(save));
    await p.goto(url + extra); await p.waitForFunction(() => window.__G && window.__G.ready, null, { timeout: 90000 });
    await p.evaluate(() => { __G.peace = true; if (!__G.loss.S.done) Object.assign(__G.loss.S, { supper: 1, done: 1, old: 1 }); /* these checks are about Sable at home; that night has losstest.js */ const V = __G.player.pos.constructor; window.T = {
      tp: (x, y, z) => { __G.player.teleport(new V(x, y, z)); __sim(30); }, name: () => document.getElementById('dlg-name').textContent, text: () => document.getElementById('dlg-text').textContent, prompt: () => document.getElementById('prompt').textContent,
      see: () => { const out = []; for (let i = 0; i < 80 && __G.ui.dialogueActive(); i++) { __sim(1, { press: ['confirm'] }); __sim(12); if (__G.ui.dialogueActive()) out.push(T.name() + ': ' + T.text()); } return [...new Set(out)]; },
      sable: () => { const k = __G.keeper.pos; T.tp(k.x + 1.6, k.y + 0.5, k.z + 1.6); __sim(5); __sim(1, { press: ['interact'] }); __sim(3); },
      show: (id) => { const h = __G.heartOf[id].pos; T.tp(h.x + 4, h.y + 0.5, h.z + 4); __sim(60); },
    }; }); return p; };
  const check = (n, ok, x) => console.log((ok ? 'PASS ' : 'FAIL ') + n + ' ' + JSON.stringify(x));
  const shot = async (p, n) => { if (process.env.SHOTS) { await p.waitForTimeout(500); await p.screenshot({ path: process.env.SHOTS + '/' + n + '.png' }); } };
  const only = process.env.ONLY || 'abcd';
  if (only.includes('a')) { // the turns, one after another, with the hearts handed out
    const p = await open('&fresh=1&give=2&awake=5&ship=1&told=1'); let r;
    const C = [['clock', 'rime', 'tide'], ['prism', 'bloom', 'bub'], ['wool', 'tee', 'ring'], ['gliss', 'trun', 'mum']], flags = { rime: 'heart10', clock: 'heart11', tide: 'heart12', bloom: 'heart13', prism: 'heart17', bub: 'heart20', tee: 'heart21', ring: 'heart23', wool: 'heart27', trun: 'heart28', mum: 'heart33', gliss: 'heart34' };
    for (let k = 1; k < 3; k++) {
      r = await p.evaluate(({ k, w, flags }) => { const G = __G, s = G.state, o = {}; if (k === 1) for (const f of ['heart6', 'heart7', 'heart8', 'heart9']) s[f] = true; if (k === 1) for (const f of ['heart10', 'heart11', 'heart12']) s[f] = true; if (k === 2) { o.early = G.story.ready(); s.wick.gift = 1; s.reed.eel = s.down.mole = s.holl.land = 1; o.carrying = G.story.ready(); s.fair.big = 1; for (let i = 0; i < 6000 && G.road.got() < 14; i++) __sim(1); __sim(400); o.carrying = G.story.ready(); T.sable(); T.see(); for (let i = 0; i < 700 && (G.road.placing || G.ui.dialogueActive()); i++) __sim(1, { press: i % 20 ? [] : ['confirm'] }); o.home = G.road.S.placed; } o.ready = G.story.ready(); o.next = G.atlas.next()?.t; T.sable(); o.who = T.name(); return o; }, { k, w: C[k - 1] || [], flags });
      await shot(p, `turn${k}-sable`);
      for (let i = 0; i < 40; i++) { const at = await p.evaluate(() => { __sim(1, { press: ['confirm'] }); __sim(40); return __G.ui.dialogueActive() ? T.name() + '|' + (__G.camView ? 1 : 0) + '|' + T.text().slice(0, 20) : ''; }); if (!at) break; if (/^Something/.test(at) && !r.dark) { r.dark = true; await shot(p, `turn${k}-dark`); } if (/yours all along/.test(at)) { r.ember = true; await shot(p, `turn${k}-ember`); } }
      Object.assign(r, await p.evaluate(() => ({ told: __G.state.story.told, cam: !!__G.camView, obj: document.getElementById('objective').textContent, next2: __G.atlas.next()?.t, again: __G.story.ready(), known: Object.keys(__G.state.wonders).length }))); await p.evaluate(() => __sim(60)); await shot(p, `turn${k}-card`);
      check(`turn ${k + 1}: Sable tells it, the chapter opens`, r.ready && !r.early && r.told === k + 1 && !r.cam && !r.again && (k !== 1 || r.dark) && (k < 2 || !r.carrying && r.home === 14), r);
    }
    r = await p.evaluate(() => { const G = __G, o = { gate: G.story.gateOpen() }; T.sable(); o.idle = T.see(); return o; }); check('after the last turn the way to the sun is open', r.gate && r.idle.length > 0, r);
    await p.context().close();
  }
  if (only.includes('d')) { // a page, and the pause menu's Story page
    const p = await open('&fresh=1&give=2&awake=5&worlds=1&told=3&cp=bloom'); await p.evaluate(() => { __G.state.heart13 = true; __G.heartOf.bloom.awake = true; __G.heartOf.bloom.wave = 60; }); let r;
    r = await p.evaluate(() => { const G = __G, o = {}, pg = G.story.pages.find((q) => q.id === 'bloom'); T.tp(pg.at.x + 1, pg.at.y + 0.5, pg.at.z + 1); __sim(30); o.level = G.level; o.vis = pg.g.visible; o.prompt = T.prompt(); return o; }); await shot(p, 'page');
    Object.assign(r, await p.evaluate(() => { const o = {}; __sim(1, { press: ['interact'] }); __sim(3); o.who = T.name(); T.see(); o.read = !!__G.state.story.pages.bloom; o.hist = __G.story.page().includes('how many flowers open'); return o; })); check('a page by the heartstone', r.vis && /Read the letter/.test(r.prompt) && r.read && r.hist, r);
    // the pause menu's Story page
    await p.evaluate(() => { __sim(1, { press: ['pause'] }); for (let i = 0; i < 3; i++) { __sim(1, { press: ['down'] }); __sim(3); } }); await shot(p, 'storypage'); await p.evaluate(() => { __sim(1, { press: ['pause'] }); __sim(5); });
    await p.context().close();
  }
  if (only.includes('b')) { // call out a guardian while the heart still sleeps
    const p = await open('&fresh=1&give=2&awake=5&worlds=1&cp=roll');
    let r = await p.evaluate(() => { const G = __G, o = {}, bad = []; for (const g of G.guardians.all) { T.tp(g.home.x, g.home.y + 1, g.home.z + 4); G.region = g.isle; __sim(30); if (!g.near()) { bad.push(g.id + ' near ' + G.level); continue; } G.peace = false; const it = G.guardians.callOut(); G.peace = true; if (!it) { bad.push(g.id + ' prompt'); continue; } it.act(); G.player.hp = G.player.maxHp; for (let i = 0; i < 90; i++) { G.player.hp = G.player.maxHp; __sim(1); } if (!g.awake) { bad.push(g.id + ' asleep'); continue; } g.defeat(); __sim(5); const h = G.heartOf[g.isle]; if (!h.ready) bad.push(g.id + ' heart'); }
      o.bad = bad; o.n = G.guardians.all.length; return o; }); check('every guardian can be called out while its heart sleeps, and beating it readies the heart', !r.bad.length, r);
    r = await p.evaluate(() => { const G = __G, o = {}, h = G.heartOf.bloom.pos; __sim(300); T.tp(h.x + 3, h.y + 0.5, h.z); o.prompt = T.prompt(); __sim(1, { press: ['interact'] }); __sim(700); o.heart = !!G.state.heart13; o.obj = document.getElementById('objective').textContent; return o; }); check('and the heart wakes', r.heart, r);
    await p.context().close();
  }
  if (only.includes('c')) { // the sun
    const p = await open('&fresh=1&give=2&awake=5&ship=1&shards=41&told=5'); let r = await p.evaluate(() => { const G = __G, s = G.state, o = {}, S = G.sun; for (const f of ['heart6', 'heart7', 'heart8', 'heart9', 'heart10', 'heart11', 'heart12', 'heart13']) s[f] = true; o.next = G.atlas.next()?.t; G.voyage.sail({ id: 'sun', name: 'The Sun', home: 'sun' }); __sim(200); o.level = G.level; s.sun.lamps = [1, 1, 1]; S.restore(); const c = S.core; T.tp(c.x + 3, c.y + 1, c.z + 7); G.peace = false; __sim(10); o.woke = S.gloam.awake; o.hp0 = s.maxHp; S.gloam.defeat(); G.peace = true; __sim(60); o.lit = !!s.sun.given; o.rank = s.stage; return o; }); await shot(p, 'sun0');
    await p.evaluate(() => { for (let i = 0; i < 400 && !__G.ui.dialogueActive(); i++) __sim(1); __sim(60); }); await shot(p, 'sun1-keeper');
    r.first = await p.evaluate(() => { const o = []; for (let i = 0; i < 20 && !/Orrin/.test(T.name()); i++) { __sim(1, { press: ['confirm'] }); __sim(30); } __sim(60); return T.name(); }); await shot(p, 'sun2-orrin');
    Object.assign(r, await p.evaluate(() => { const G = __G, o = {}; T.see(); o.obj = document.getElementById('objective').textContent; o.stays = !G.state.sun.given; const k = G.sun.keeper.pos; T.tp(k.x + 1.5, k.y + 0.5, k.z + 1); o.kp = T.prompt(); const h = G.sun.heart.pos; T.tp(h.x + 0.5, h.y + 0.5, h.z + 4); o.prompt = T.prompt(); __cam.yaw = 0.5; __cam.pitch = 0.2; __sim(1, { press: ['interact'] }); __sim(110); return o; })); await shot(p, 'sun3-give');
    Object.assign(r, await p.evaluate(() => { const G = __G, o = {}; __sim(260); o.given = !!G.state.sun.given; o.hp = G.state.maxHp; return o; })); await shot(p, 'sun4-morning');
    Object.assign(r, await p.evaluate(() => { const G = __G, o = {}; for (let i = 0; i < 700 && !G.ui.dialogueActive(); i++) __sim(1); o.after = T.see(); __sim(30); o.end = G.ui.pause.open && document.getElementById('pause-title').textContent; return o; })); await shot(p, 'sun5-end');
    Object.assign(r, await p.evaluate(() => { const G = __G, o = {}; __sim(1, { press: ['confirm'] }); __sim(20); G.voyage.sail({ id: 'wisp', name: 'Wispwild', home: 'home' }); __sim(300); o.home = !!G.orrin; const a = G.orrin.pos, k = G.keeper.pos; T.tp((a.x + k.x) / 2 + 1, a.y + 0.5, a.z + 4); __cam.yaw = 0; __cam.pitch = 0.15; __sim(60); return o; })); await shot(p, 'home-orrin');
    Object.assign(r, await p.evaluate(() => { const G = __G, a = G.orrin.pos; T.tp(a.x, a.y + 0.5, a.z + 2); const o = { op: T.prompt() }; __sim(1, { press: ['interact'] }); __sim(5); o.hat = T.see().length; T.sable(); o.sable = T.see().length; o.rank = G.state.stage; return o; }));
    check('the sun: the Gloam lets go, Orrin, the choice, the light given back, morning, home', r.woke && !r.lit && r.stays && /Give the sun/.test(r.prompt) && r.given && r.hp === r.hp0 + 1 && r.end === 'Morning' && r.home && /Orrin/.test(r.op) && r.sable > 0, r);
    // an older save: worlds unlocked the old way, nothing told yet
    const save = await p.evaluate(() => JSON.parse(localStorage.getItem('wispwild-save-v1'))); await p.context().close(); delete save.story; delete save.road; save.sunEnd = 0; save.sunOpen = 0; save.sun = undefined; save.checkpoint = 'home'; Object.assign(save, { heart14: true, heart15: true, heart16: true }); for (const w of ['rime', 'clock', 'tide', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll']) save.wonders[w] = 1;
    const q = await open('', save); r = await q.evaluate(() => { const G = __G, o = { told0: G.state.story.told }; for (let i = 0; i < 6 && G.story.ready(); i++) { T.sable(); T.see(); __sim(60); } o.told = G.state.story.told; o.roll = !!G.state.wonders.roll; o.wool = !!G.state.wonders.wool; o.next = G.atlas.next()?.t; return o; }); check('an older save hears the turns it missed and keeps its worlds', r.told0 === 1 && r.told === 2 && /piece of the sun/.test(r.next) && r.roll && r.wool, r);
    save.sunEnd = 1; save.sun = { lamps: [1, 1, 1], done: 1 }; const q2 = await open('', save); r = await q2.evaluate(() => ({ told: __G.state.story.told, stage: __G.state.stage, orrin: !!__G.orrin, next: __G.atlas.next()?.t, title: __G.story.page().length })); check('a finished older save stays finished', r.told >= 3 && r.orrin && !/piece/.test(r.next), r);
  }
  console.log(logs.join('\n') || 'no page errors'); await b.close();
})();
