// HUD, dialogue, banners, pause menu. Plain DOM over the canvas.
import { sfx } from './audio.js';
const $ = (id) => document.getElementById(id);
const HEART = (fill) => `<svg viewBox="0 0 24 24"><path d="M12 21s-7.5-4.9-9.6-9.4C.9 8.300 2.700 4.500 6.300 4.500c2.200 0 3.900 1.200 5.700 3.300 1.800-2.100 3.500-3.300 5.700-3.300 3.600 0 5.400 3.800 3.900 7.100C19.500 16.100 12 21 12 21z" fill="${fill ? '#ff5a6e' : 'rgba(20,24,40,.55)'}" stroke="#fff" stroke-width="1.6"/></svg>`;
// the controller's View button (two overlapping windows) and the d-pad with its up arm lit
export const VIEW_BTN = '<span class="btn ico"><svg viewBox="0 0 24 24"><rect x="3" y="8" width="12" height="10" rx="1.5" fill="none" stroke="#fff" stroke-width="2"/><rect x="9" y="4" width="12" height="10" rx="1.5" fill="#2a3145" stroke="#fff" stroke-width="2"/></svg></span>';
export const DPAD_UP = '<span class="btn ico"><svg viewBox="0 0 24 24"><path d="M9 2h6v7h7v6h-7v7H9v-7H2V9h7z" fill="rgba(255,255,255,.3)"/><path d="M9 2h6v7H9z" fill="#fff"/></svg></span>';
export const DPAD_DOWN = '<span class="btn ico"><svg viewBox="0 0 24 24"><path d="M9 2h6v7h7v6h-7v7H9v-7H2V9h7z" fill="rgba(255,255,255,.3)"/><path d="M9 15h6v7H9z" fill="#fff"/></svg></span>';
export const WISP_INFO = {
  ember: { name: 'Ember', color: '#ff8a3c', css: 'radial-gradient(#fff6c8, #ffa23c 50%, #e2541c)' },
  gale: { name: 'Gale', color: '#7fe6ff', css: 'radial-gradient(#ffffff, #8fe9ff 50%, #3aa6d8)' },
  terra: { name: 'Terra', color: '#b6e36a', css: 'radial-gradient(#f4ffd0, #b6e36a 50%, #6c9a3a)' },
  tide: { name: 'Tide', color: '#5a9cff', css: 'radial-gradient(#eaf4ff, #6aa8ff 50%, #2f5fd0)' },
};
export const COMBO_INFO = {
  'ember+gale': { name: 'Firewhirl', css: 'conic-gradient(#ffa23c, #8fe9ff, #ffa23c)' },
  'gale+terra': { name: 'Skystone', css: 'conic-gradient(#8fe9ff, #b6e36a, #8fe9ff)' },
  'ember+terra': { name: 'Meteor', css: 'conic-gradient(#ffa23c, #b6e36a, #ffa23c)' },
  'ember+tide': { name: 'Geyser', css: 'conic-gradient(#ffa23c, #6aa8ff, #ffa23c)' },
  'gale+tide': { name: 'Frostpath', css: 'conic-gradient(#8fe9ff, #6aa8ff, #ffffff, #8fe9ff)' },
  'terra+tide': { name: 'Bloom', css: 'conic-gradient(#b6e36a, #6aa8ff, #b6e36a)' },
};
let lastHearts = '', lastSlots = '', objTimer = 0, hintTimer = 0, bannerTimer = 0, callTimer = 0;
function shut() { dlg.active = false; $('dialogue').classList.add('hidden'); const f = dlg.onDone; dlg.onDone = null; f && f(); }
const dlg = { lines: [], i: 0, shown: 0, name: '', onDone: null, active: false, t: 0, hold: 0 };

export const ui = {
  dialogueActive: () => dlg.active,
  skipping: false, // B is held: every line of this conversation is passed over, and whatever comes after it happens
  calling: () => callTimer > 0,
  skipHint(v) { $('skip').classList.toggle('hidden', !v); },
  endHint() { hintTimer = 0; $('hint').classList.add('hidden'); objTimer = 0; $('objective').classList.remove('show'); },
  endCall() { callTimer = 0; $('call').classList.remove('show'); },
  skip() { ui.skipping = true; for (let i = 0; i < 60 && dlg.active; i++) shut(); ui.skipping = false; dlg.hold = -1; },
  showHud(v) { $('hud').classList.toggle('hidden', !v); },
  hearts(hp, max) {
    const key = hp + '/' + max; if (key === lastHearts) return; const dropped = lastHearts && hp < +lastHearts.split('/')[0]; lastHearts = key;
    $('hearts').innerHTML = Array.from({ length: max }, (_, i) => `<div class="heart ${dropped && i === hp ? 'pop' : ''}">${HEART(i < hp)}</div>`).join('');
  },
  motes(n) { const e = $('mote-count'); if (e.textContent !== String(n)) { e.textContent = n; const m = $('motes'); m.classList.remove('pop'); void m.offsetWidth; m.classList.add('pop'); } },
  refreshSlots() { lastSlots = ''; },
  slots(s1, s2, combo, cd1, cd2, cdc) {
    const key = [s1, s2, combo].join();
    if (key !== lastSlots) {
      lastSlots = key; const mk = (w, btn, cls) => w ? `<div class="slot" id="slot-${btn}"><span class="btn ${cls}">${btn}</span><div class="orb" style="background:${WISP_INFO[w].css}"></div><div class="cd"></div><div class="nm">${WISP_INFO[w].name}</div></div>` : '';
      $('slots').innerHTML = (combo ? `<div class="slot combo" id="slot-RT"><span class="btn">RT</span><div class="orb" style="background:${COMBO_INFO[combo].css}"></div><div class="cd"></div><div class="nm">${COMBO_INFO[combo].name}</div></div>` : '') + mk(s1, 'X', 'x') + mk(s2, 'Y', 'y');
    }
    const set = (id, v) => { const e = document.querySelector(`#slot-${id} .cd`); if (e) e.style.transform = `scaleY(${Math.max(0, Math.min(1, v))})`; };
    set('X', cd1); set('Y', cd2); set('RT', cdc);
  },
  sparks(n, total) { const e = $('sparks'); e.classList.toggle('hidden', n === 0); $('spark-count').textContent = `${n} / ${total}`; },
  dark(v) { $('dark').style.opacity = Math.max(0, Math.min(1, v)) * 0.85; },
  boss(frac, name = 'The Hush') { const e = $('boss'); e.classList.toggle('hidden', frac === null); if (frac !== null && objTimer > 0) { objTimer = 0; $('objective').classList.remove('show'); } if (frac !== null) { $('boss-fill').style.width = Math.max(0, frac * 100) + '%'; if (this.bossName !== name) { this.bossName = name; $('boss-name').textContent = name; } } },
  objective(text, secs = 7) { const e = $('objective'); e.innerHTML = text; e.classList.add('show'); objTimer = secs; },
  call(name, text, secs = 4) { const e = $('call'), b = document.createElement('b'); b.textContent = name; e.replaceChildren(b, text); e.classList.add('show'); callTimer = Math.max(secs, 1.6 + text.length * 0.055); }, // long enough to read. Somebody shouts in passing; play goes on
  hint(html, secs = 8) { const e = $('hint'); e.innerHTML = html; e.classList.remove('hidden'); hintTimer = secs; },
  prompt(html) { const e = $('prompt'); if (!html) { e.classList.add('hidden'); return; } if (e.innerHTML !== html) e.innerHTML = html; e.classList.remove('hidden'); },
  banner(small, big, sub = '', low = false) { $('banner-small').innerHTML = small; $('banner-big').textContent = big; $('banner-sub').innerHTML = sub; const b = $('banner'); b.classList.add('hidden'); b.classList.toggle('low', low); void b.offsetWidth; b.classList.remove('hidden'); bannerTimer = 4.6; },
  fadeTo(amount, secs = 0.6, color = '#0b0f1a') { const f = $('fade'); f.style.background = color; f.style.transition = `opacity ${secs}s`; f.style.opacity = amount; },
  sail(name, over = 'sailing to') { $('sail').classList.toggle('hidden', !name); if (name) { $('sail-over').textContent = over; $('sail-name').textContent = name; $('sail-letter').textContent = ''; $('sail-go').innerHTML = ''; $('sail').classList.toggle('has-letter', false); $('sail-fill').style.width = '0'; } }, // the loading screen between worlds
  letter(name, over, text) { this.sail(name, over); $('sail-letter').textContent = text; $('sail').classList.toggle('has-letter', true); }, // something to read on the way
  letterDone() { $('sail-go').innerHTML = '<span class="btn a">A</span> Go ashore'; $('sail-fill').style.width = '0'; },
  sailProgress(f) { $('sail-fill').style.width = Math.round(f * 100) + '%'; },
  flash(amount = 0.8, color = '#fff') { const f = $('fade'); f.style.transition = 'none'; f.style.background = color; f.style.opacity = amount; void f.offsetWidth; f.style.transition = 'opacity 1.6s'; f.style.opacity = 0; },
  say(name, lines, onDone) { dlg.name = name; dlg.lines = lines; dlg.i = 0; dlg.shown = 0; dlg.onDone = onDone; dlg.active = true; dlg.t = 0; $('dialogue').classList.remove('hidden'); $('dlg-name').textContent = name; $('dlg-text').textContent = ''; },
  update(dt, input) {
    if (objTimer > 0 && (objTimer -= dt) <= 0) $('objective').classList.remove('show');
    if (callTimer > 0 && (callTimer -= dt) <= 0) $('call').classList.remove('show');
    if (hintTimer > 0 && (hintTimer -= dt) <= 0) $('hint').classList.add('hidden');
    if (bannerTimer > 0 && (bannerTimer -= dt) <= 0) $('banner').classList.add('hidden');
    if (dlg.active) {
      const line = dlg.lines[dlg.i]; dlg.t += dt; if (!input.held.back) dlg.hold = 0; else if (dlg.hold >= 0 && (dlg.hold += dt) > 0.45) { ui.skip(); return; }
      if (dlg.shown < line.length) { const before = Math.floor(dlg.shown); dlg.shown = Math.min(line.length, dlg.shown + dt * 55); if (Math.floor(dlg.shown) !== before && before % 3 === 0) sfx('talk'); $('dlg-text').textContent = line.slice(0, Math.floor(dlg.shown)); }
      if (dlg.t > 0.15 && (input.pressed.confirm || input.pressed.interact)) {
        if (dlg.shown < line.length) { dlg.shown = line.length; $('dlg-text').textContent = line; }
        else if (++dlg.i >= dlg.lines.length) { shut(); }
        else { dlg.shown = 0; dlg.t = 0; }
      }
    }
  },
  // ----- title -----
  loadProgress(f, note) { $('load-fill').style.width = Math.round(f * 100) + '%'; if (note) $('load-note').textContent = note; },
  titleReady() { $('load-bar').classList.add('hidden'); $('load-note').classList.add('hidden'); $('title-menu').classList.remove('hidden'); },
  titleMenu(items, sel, onPick) { // the start screen's list: a soft wisp marks the chosen line
    const m = $('title-menu'); m.innerHTML = items.map((it, i) => `<div class="tm-item${i === sel ? ' sel' : ''}${it.dim ? ' dim' : ''}" data-i="${i}">${it.label}${it.sub ? `<span class="tm-sub">${it.sub}</span>` : ''}</div>`).join('');
    m.querySelectorAll('.tm-item').forEach((e) => { e.onmouseenter = () => onPick(+e.dataset.i, false); e.onclick = () => onPick(+e.dataset.i, true); });
  },
  titleControls(on) { const c = $('title-controls'); if (on) c.innerHTML = '<h3>Controls</h3>' + $('pause-controls').innerHTML; c.classList.toggle('hidden', !on); $('title-menu').classList.toggle('hidden', on); $('title').classList.toggle('quiet', on); },
  hideTitle() { $('title').classList.add('out'); },
  // ----- pause -----
  pause: { open: false, sel: 0, items: [] },
  openPause(items, title = 'Paused', _controls, meta = '') { // a list on the left; an item with a page() shows it on the right while chosen
    const p = this.pause; p.open = true; p.sel = 0; p.items = items; p.onBack = null; $('pause-title').textContent = title; $('pause-meta').innerHTML = meta; $('pause').classList.remove('hidden'); this.drawPause(); },
  closePause() { this.pause.open = false; $('pause').classList.add('hidden'); },
  drawPause() {
    const p = this.pause, paged = p.items.some((it) => it.page), cur = p.items[p.sel];
    const tall = p.items.map((it) => it.label().replace(/<[^>]*>|&nbsp;/g, '').length > 23 ? 1.67 : 1); let a = 0, N = p.items.length; // a list too long for the screen shows the part round the chosen one
    if (tall.reduce((x, y) => x + y, 0) > 10.1) { let sum = tall[p.sel], e = p.sel; a = p.sel; for (;;) { const up = a > 0 && sum + tall[a - 1] <= 9.2, dn = e < N - 1 && sum + tall[e + 1] <= 9.2; if (!up && !dn) break; if (up && (!dn || p.sel - a <= e - p.sel)) sum += tall[--a]; else sum += tall[++e]; } N = e - a + 1; }
    $('pause-items').innerHTML = (a > 0 ? '<div class="pmore">&hellip;</div>' : '') + p.items.slice(a, a + N).map((it, j) => [it, a + j]).map(([it, i]) => `<div class="pitem ${i === p.sel ? 'sel' : ''}">${it.label()}</div>`).join('') + (a + N < p.items.length ? '<div class="pmore">&hellip;</div>' : '');
    const pg = $('pause-page'); pg.classList.toggle('hidden', !paged); $('pause-items').parentElement.classList.toggle('two', paged);
    if (paged) { const src = cur.page ? cur : p.items.find((it) => it.page); const key = src.label(); if (pg.dataset.k !== key || cur.live) { pg.dataset.k = key; pg.innerHTML = src.page(); pg.scrollTop = 0; } }
  },
  updatePause(input) {
    const p = this.pause, pg = $('pause-page');
    if (Math.abs(input.lookY || 0) > 0.05) pg.scrollTop += input.lookY * 22; // the right stick scrolls a long page
    if (input.pressed.down) { p.sel = (p.sel + 1) % p.items.length; sfx('ui'); this.drawPause(); }
    if (input.pressed.up) { p.sel = (p.sel + p.items.length - 1) % p.items.length; sfx('ui'); this.drawPause(); }
    if (input.pressed.confirm) { sfx('ui'); p.items[p.sel].act?.(); if (p.open) this.drawPause(); }
  },
  error(msg) { const e = $('err'); e.textContent = msg; e.classList.remove('hidden'); },
};
