// The three saves: an old save becomes Save 1, a new journey takes an empty slot, switching, replacing and erasing touch only their own.
//   node tools/savetest.js     (server on PORT, default 8123; SHOTS=<dir> for pictures)
const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), p = await b.newPage({ viewport: { width: 1280, height: 720 } }), logs = [];
  p.on('pageerror', (e) => logs.push(e.message));
  const K = (n) => 'wispwild-save-v1' + (n > 1 ? '-' + n : ''), ready = () => p.waitForFunction('window.__G && __G.ready && window.__sim', null, { timeout: 60000 });
  const sv = (n) => p.evaluate((k) => JSON.parse(localStorage.getItem(k)), K(n)), check = (name, ok, x) => console.log(ok ? 'PASS' : 'FAIL', name, JSON.stringify(x ?? ''));
  const st = () => p.evaluate(() => ({ mode: __G.mode, over: document.querySelector('.title-over').textContent, items: [...document.querySelectorAll('.tm-item')].map((e) => [...e.childNodes].map((n) => n.textContent).join(' ').replace(/\s+/g, ' ')), sel: document.querySelector('.tm-item.sel')?.firstChild.textContent, motes: __G.state.motes, wisps: __G.state.wisps.length }));
  const press = (k) => p.evaluate((a) => __sim(1, { press: [a] }), k), pick = async (name) => { for (let i = 0; i < 9 && !(await st()).sel.startsWith(name); i++) await press('down'); };
  const load = async (f) => { await p.evaluate(() => { window.__old = 1; }); await f(); await p.waitForFunction('!window.__old', null, { timeout: 30000 }); await ready(); };
  const shot = async (n) => { if (process.env.SHOTS) { await p.waitForTimeout(500); await p.screenshot({ path: `${process.env.SHOTS}/${n}.png` }); } };
  const U = `http://localhost:${process.env.PORT || 8123}/?sim=1&nodyn=1&q=0`, mk = (m) => JSON.stringify({ wisps: ['ember'], slot1: 'ember', slot2: null, braziers: [0, 0, 0], springs: [0, 0, 0], chimes: [0, 0, 0], pyres: [0, 0, 0], heart: false, sparks: {}, blossoms: {}, solved: {}, runBest: {}, wonders: {}, caches: {}, motes: m, motesTaken: {}, maxHp: 3, seen: {}, up: {}, checkpoint: 'home', playSecs: m * 60 });
  await p.goto(U); await ready(); let r = await st(); check('no saves: Begin, and no Saves list', r.items[0] === 'Begin' && !r.items.some((i) => /^Saves/.test(i)), r.items);
  await p.evaluate(([k, s]) => localStorage.setItem(k, s), [K(1), mk(71)]); await load(() => p.reload()); r = await st(); check('a save from before the slots is Save 1', /^Continue Save 1/.test(r.items[0]) && r.motes === 71, r.items); await shot('save-title');
  await pick('New journey'); await load(() => press('confirm')); r = await st(); let one = await sv(1); check('a new journey starts at once in an empty slot; Save 1 is untouched', r.mode === 'play' && r.wisps === 0 && one.motes === 71, { mode: r.mode, one: one.motes });
  await p.evaluate((s) => { Object.assign(__G.state, JSON.parse(s)); __G.save(); }, mk(72)); one = await sv(1); const two = await sv(2); check('it saves into Save 2', one.motes === 71 && two.motes === 72, [one.motes, two.motes]);
  await load(() => p.reload()); r = await st(); check('the last one played is offered', /^Continue Save 2/.test(r.items[0]) && r.motes === 72, r.items[0]);
  await pick('Saves'); await press('confirm'); r = await st(); check('the list of saves', r.over === 'your saves' && /^Save 1 /.test(r.items[0]) && /Empty/.test(r.items[2]), r.items); await shot('save-list');
  await press('back'); r = await st(); check('B goes back', r.sel === 'Saves', r.sel); await press('confirm');
  await pick('Save 1'); await load(() => press('confirm')); r = await st(); check('switch to Save 1', r.mode === 'play' && r.motes === 71, r.motes);
  await p.evaluate(([k, s]) => localStorage.setItem(k, s), [K(3), mk(73)]); await load(() => p.reload());
  await pick('New journey'); await press('confirm'); r = await st(); check('all used: it asks which to replace', /which should/.test(r.over) && r.mode === 'title', r.over); await shot('save-replace');
  await pick('Save 3'); await press('confirm'); r = await st(); const still = await sv(3); check('one press only asks', /^Replace Save 3\?/.test(r.sel) && still.motes === 73, r.sel); await press('up'); await press('down'); r = await st(); check('moving off cancels', r.sel === 'Save 3', r.sel);
  await press('confirm'); await load(() => press('confirm')); r = await st(); check('replaced Save 3 only', r.mode === 'play' && r.wisps === 0 && (await sv(1)).motes === 71 && (await sv(2)).motes === 72 && !(await sv(3))?.wisps?.length, r.mode);
  await load(() => p.reload()); r = await st(); await pick('Saves'); await press('confirm'); await pick('Erase a save'); await press('confirm'); await pick('Save 2'); await press('confirm'); await press('confirm'); await p.waitForTimeout(300); await ready();
  check('erased Save 2 only', !(await sv(2)) && (await sv(1)).motes === 71, (await st()).items); console.log(logs.join('\n') || 'no page errors'); await b.close();
})();
