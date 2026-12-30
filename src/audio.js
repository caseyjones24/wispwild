// All sound is synthesised with WebAudio: no audio files. Music is a slow generative piece that brightens when the isle wakes.
let ctx = null, master, musicGain, sfxGain, reverb, started = false, awake = 0, nextNote = 0, step = 0, noiseBuf;

export function initAudio() {
  if (ctx) { if (ctx.state === 'suspended') ctx.resume(); return; }
  try {
    ctx = new (window.AudioContext || window.webkitAudioContext)();
  } catch (e) { return; }
  master = ctx.createGain(); master.gain.value = 0.8; master.connect(ctx.destination);
  sfxGain = ctx.createGain(); sfxGain.gain.value = 0.55; sfxGain.connect(master);
  musicGain = ctx.createGain(); musicGain.gain.value = 0.34; musicGain.connect(master);
  // cheap reverb: a few feedback delays
  reverb = ctx.createGain(); reverb.gain.value = 0.5;
  for (const [t, fb] of [[0.23, 0.42], [0.37, 0.36], [0.53, 0.3]]) {
    const d = ctx.createDelay(1); d.delayTime.value = t; const f = ctx.createGain(); f.gain.value = fb; const lp = ctx.createBiquadFilter(); lp.frequency.value = 2400;
    reverb.connect(d); d.connect(lp); lp.connect(f); f.connect(d); lp.connect(master);
  }
  noiseBuf = ctx.createBuffer(1, ctx.sampleRate, ctx.sampleRate); const ch = noiseBuf.getChannelData(0); for (let i = 0; i < ch.length; i++) ch[i] = Math.random() * 2 - 1;
  if (ctx.state === 'suspended') ctx.resume();
  started = true; nextNote = ctx.currentTime + 0.3;
}
export function setAwake(v) { awake = v; }
export function audioReady() { return !!ctx && ctx.state === 'running'; }

function tone(freq, t0, dur, type = 'sine', vol = 0.3, dest = sfxGain, slideTo = null, wet = 0.3) {
  const o = ctx.createOscillator(), g = ctx.createGain(); o.type = type; o.frequency.setValueAtTime(freq, t0);
  if (slideTo) o.frequency.exponentialRampToValueAtTime(slideTo, t0 + dur);
  g.gain.setValueAtTime(0.0001, t0); g.gain.exponentialRampToValueAtTime(vol, t0 + Math.min(0.02, dur * 0.2)); g.gain.exponentialRampToValueAtTime(0.0001, t0 + dur);
  o.connect(g); g.connect(dest); if (wet) { const w = ctx.createGain(); w.gain.value = wet; g.connect(w); w.connect(reverb); }
  o.start(t0); o.stop(t0 + dur + 0.05);
}
function noise(t0, dur, f0, f1, vol = 0.3, q = 1, type = 'bandpass') {
  const s = ctx.createBufferSource(); s.buffer = noiseBuf; s.loop = true; const f = ctx.createBiquadFilter(); f.type = type; f.Q.value = q;
  f.frequency.setValueAtTime(f0, t0); f.frequency.exponentialRampToValueAtTime(Math.max(30, f1), t0 + dur);
  const g = ctx.createGain(); g.gain.setValueAtTime(0.0001, t0); g.gain.exponentialRampToValueAtTime(vol, t0 + dur * 0.15); g.gain.exponentialRampToValueAtTime(0.0001, t0 + dur);
  s.connect(f); f.connect(g); g.connect(sfxGain); s.start(t0); s.stop(t0 + dur + 0.05);
}
const PENT = [0, 2, 4, 7, 9, 12, 14, 16, 19, 21, 24];
const hz = (semi) => 261.63 * Math.pow(2, semi / 12);
let moteChain = 0, moteT = 0;

export function sfx(name, a = 1) {
  if (!ctx || ctx.state !== 'running') return;
  const t = ctx.currentTime;
  switch (name) {
    case 'jump': tone(300, t, 0.16, 'triangle', 0.18, sfxGain, 560, 0.1); break;
    case 'land': noise(t, 0.12, 300, 90, 0.25, 0.7, 'lowpass'); break;
    case 'step': noise(t, 0.05, 900 + Math.random() * 500, 300, 0.05, 1.2); break;
    case 'dodge': noise(t, 0.22, 500, 2200, 0.16, 1.5); break;
    case 'glide': noise(t, 0.35, 700, 1300, 0.08, 2); break;
    case 'mote': { if (t - moteT > 1.2) moteChain = 0; moteT = t; const n = PENT[Math.min(moteChain++, PENT.length - 1)]; tone(hz(n + 12), t, 0.3, 'sine', 0.2, sfxGain, null, 0.5); tone(hz(n + 24), t + 0.03, 0.2, 'sine', 0.07); break; }
    case 'ember': noise(t, 0.3, 2200, 400, 0.22, 1.2); tone(520, t, 0.18, 'sawtooth', 0.07, sfxGain, 180); break;
    case 'gust': noise(t, 0.55, 400, 2600, 0.3, 0.8); break;
    case 'terra': noise(t, 0.6, 160, 50, 0.5, 0.6, 'lowpass'); tone(70, t, 0.5, 'sine', 0.4, sfxGain, 40, 0); break;
    case 'combo': noise(t, 0.9, 300, 3000, 0.3, 0.9); [0, 4, 7, 12].forEach((n, i) => tone(hz(n), t + i * 0.05, 0.7, 'triangle', 0.14, sfxGain, null, 0.6)); break;
    case 'hit': noise(t, 0.12, 1200, 300, 0.3, 1); tone(220, t, 0.1, 'square', 0.08, sfxGain, 110); break;
    case 'growl': tone(95, t, 0.5, 'sawtooth', 0.13 * a, sfxGain, 210, 0.15); noise(t, 0.45, 220, 700, 0.12 * a, 1.6); break; // a gloomling crouches to lunge
    case 'slip': tone(700, t, 0.3, 'sine', 0.16, sfxGain, 240, 0.4); [19, 24, 31].forEach((n, i) => tone(hz(n), t + 0.05 + i * 0.05, 0.5, 'triangle', 0.13, sfxGain, null, 0.7)); break; // you dodged it at the last instant
    case 'pop': tone(500, t, 0.18, 'sine', 0.22, sfxGain, 1100, 0.3); noise(t, 0.15, 1500, 4000, 0.12); break;
    case 'hurt': tone(240, t, 0.3, 'sawtooth', 0.18, sfxGain, 90, 0.1); noise(t, 0.2, 700, 200, 0.2); break;
    case 'talk': tone(420 + Math.random() * 160, t, 0.06, 'triangle', 0.06, sfxGain, null, 0); break;
    case 'ui': tone(700, t, 0.07, 'sine', 0.12, sfxGain, 900, 0); break;
    case 'burn': noise(t, 1.4, 1800, 500, 0.2, 0.7); break;
    case 'brazier': [0, 7, 12, 16].forEach((n, i) => tone(hz(n), t + i * 0.09, 1.4, 'sine', 0.2, sfxGain, null, 0.8)); noise(t, 0.5, 600, 2400, 0.2); break;
    case 'wisp': [12, 16, 19, 24, 28].forEach((n, i) => tone(hz(n), t + i * 0.11, 1.2, 'sine', 0.18, sfxGain, null, 0.9)); break;
    case 'windmill': [7, 9, 12].forEach((n, i) => tone(hz(n), t + i * 0.08, 0.6, 'triangle', 0.15, sfxGain, null, 0.5)); break;
    case 'morning': [0, 4, 7, 12, 16, 19, 24].slice(0, Math.max(1, Math.round(7 * a))).forEach((n, i) => { tone(hz(n), t + i * 0.09, 0.8 + 1.8 * a, 'sine', 0.05 + 0.12 * a, sfxGain, null, 1); if (a > 0.5) tone(hz(n - 12), t + i * 0.09, 2.4 * a, 'triangle', 0.08 * a, sfxGain, null, 1); }); break; // one of Lark's: full when she was happy, a single note at the end
    case 'heart': [0, 4, 7, 12, 16, 19, 24].forEach((n, i) => { tone(hz(n - 12), t + i * 0.16, 5, 'sine', 0.16, sfxGain, null, 1); tone(hz(n), t + i * 0.16 + 0.02, 4, 'triangle', 0.09, sfxGain, null, 1); }); noise(t, 3.5, 200, 5000, 0.2, 0.5); break;
    case 'tide': tone(280, t, 0.2, 'sine', 0.2, sfxGain, 720, 0.2); noise(t, 0.18, 500, 1400, 0.1, 2); break;
    case 'splash': noise(t, 0.35, 1600, 300, 0.28, 0.8); tone(420, t, 0.15, 'sine', 0.1, sfxGain, 180, 0.2); break;
    case 'ice': [24, 31, 36, 43].forEach((n, i) => tone(hz(n), t + i * 0.04, 0.5, 'sine', 0.09, sfxGain, null, 0.8)); noise(t, 0.4, 5000, 2500, 0.08, 3); break;
    case 'clang': tone(900, t, 0.18, 'square', 0.07, sfxGain, 600, 0.4); tone(1350, t, 0.12, 'triangle', 0.08, sfxGain, null, 0.4); break;
    case 'buy': [12, 19, 24].forEach((n, i) => tone(hz(n), t + i * 0.07, 0.5, 'triangle', 0.14, sfxGain, null, 0.5)); break;
    case 'fanfare': [[0, 0, .18], [4, .16, .18], [7, .32, .18], [12, .48, .5], [7, .98, .16], [12, 1.14, .16], [16, 1.3, .16], [19, 1.46, 1.4], [24, 1.46, 1.4]].forEach(([n, d, l]) => { tone(hz(n), t + d, l + 0.3, 'triangle', 0.17, sfxGain, null, 1); tone(hz(n - 12), t + d, l + 0.2, 'sine', 0.12, sfxGain, null, 1); }); noise(t + 1.46, 1.2, 4000, 1500, 0.05, 1); break;
    case 'chime': [24, 31, 28, 36].forEach((n, i) => tone(hz(n), t + i * 0.13, 2.2, 'sine', 0.16, sfxGain, null, 1)); break;
    case 'twinkle': { const v = Math.max(0.01, Math.min(1, a)) * 0.09; tone(hz(36 + Math.floor(Math.random() * 5) * 2), t, 0.35, 'sine', v, sfxGain, null, 0.8); tone(hz(43), t + 0.09, 0.3, 'sine', v * 0.7, sfxGain, null, 0.8); break; }
    case 'spark': [24, 28, 31, 36, 40].forEach((n, i) => tone(hz(n), t + i * 0.07, 0.9, 'triangle', 0.13, sfxGain, null, 0.9)); break;
    case 'thunder': noise(t + 0.25, 2.4, 260, 50, 0.32 * a, 0.5, 'lowpass'); noise(t + 0.2, 0.3, 900, 200, 0.12 * a, 0.8); break;
    case 'fall': tone(500, t, 0.7, 'sine', 0.14, sfxGain, 110, 0.4); break;
    case 'thud': tone(70, t, 0.35, 'sine', 0.3, sfxGain, 40, 0.2); noise(t, 0.25, 300, 120, 0.12, 1); break; // a boulder lands or strikes
    case 'gong': [[-24, 0.32], [-12, 0.16], [-5, 0.09], [2, 0.05]].forEach(([n, v]) => tone(hz(n), t, 3.2, 'sine', v, sfxGain, hz(n) * 0.985, 0.9)); noise(t, 0.3, 1800, 600, 0.06, 2); break;
    case 'horn': tone(hz(-12), t, 1.6, 'triangle', 0.2, sfxGain, hz(-5), 0.7); tone(hz(-5), t + 0.05, 1.5, 'sine', 0.12, sfxGain, hz(0), 0.7); noise(t, 1.2, 600, 300, 0.05, 2); break;
  }
}

// Generative music: slow chord pad + sparse plucks, scheduled a little ahead of time.
const CHORDS_ASLEEP = [[-3, 0, 4, 7], [-5, -1, 2, 7], [-7, -3, 0, 5], [-5, -1, 2, 5]];   // A minor-ish
const CHORDS_AWAKE = [[0, 4, 7, 12], [-3, 0, 4, 9], [-7, -3, 0, 5], [-5, -1, 2, 7]];      // C major-ish
// Each level has its own key, tempo and voice; the change waits for the next bar so it never stumbles.
const STYLES = {
  home: { tr: 0, beat: 0.48, dens: 1, voice: 'sine' },
  main: { tr: 2, beat: 0.42, dens: 1.15, voice: 'triangle' },  // brisker, warmer
  down: { tr: 5, beat: 0.33, dens: 1.15, voice: 'triangle' },
  holl: { tr: -3, beat: 0.52, dens: 0.7, voice: 'sine' },
  fair: { tr: 4, beat: 0.27, dens: 1.35, voice: 'square' }, // a fairground organ
  reed: { tr: 2, beat: 0.44, dens: 0.95, voice: 'triangle' }, // a slow shanty
  wick: { tr: 7, beat: 0.37, dens: 1.1, voice: 'triangle' }, // a harvest reel
  mist: { tr: -2, beat: 0.56, dens: 0.7, voice: 'sine' },      // slow drops of sound
  gale: { tr: 5, beat: 0.36, dens: 1.25, voice: 'triangle' },  // quick and high
  dusk: { tr: -4, beat: 0.62, dens: 0.55, voice: 'sine' },     // sparse and low
  hush: { tr: -5, beat: 0.52, dens: 0.8, voice: 'triangle' },
  cinder: { tr: -3, beat: 0.5, dens: 0.9, voice: 'triangle' }, // a new world: lower, rolling
  cspout: { tr: -1, beat: 0.44, dens: 1.1, voice: 'triangle' }, // quick, like the fountains
  craft: { tr: -6, beat: 0.58, dens: 0.75, voice: 'sine' },   // slow drifting
  clock: { tr: 0, beat: 0.4, dens: 1.2, voice: 'triangle' },  // brisk, like a ticking escapement
  tide: { tr: 2, beat: 0.6, dens: 0.8, voice: 'sine' },
  bloom: { tr: 5, beat: 0.46, dens: 1.1, voice: 'sine' }, // lush and bouncing
  storm: { tr: -5, beat: 0.42, dens: 1.1, voice: 'sawtooth' }, // restless, low
  prism: { tr: 7, beat: 0.5, dens: 0.8, voice: 'triangle' }, // high and glassy
  echo: { tr: 2, beat: 0.6, dens: 0.6, voice: 'sine' }, // slow and hollow
  bub: { tr: 7, beat: 0.5, dens: 0.7, voice: 'sine' }, // floating
  tee: { tr: 4, beat: 0.38, dens: 1.0, voice: 'triangle' },
  year: { tr: 5, beat: 0.48, dens: 0.85, voice: 'triangle' },
  wool: { tr: 5, beat: 0.55, dens: 0.55, voice: 'sine' }, // a slow shepherd's air
  sway: { tr: 2, beat: 0.5, dens: 0.75, voice: 'triangle' }, // a lilt, like a swing
  gliss: { tr: 9, beat: 0.5, dens: 0.55, voice: 'sine' }, // a slow glassy waltz over the ice
  mum: { tr: 2, beat: 0.34, dens: 0.75, voice: 'triangle' }, // a reel on the green, played on a fiddle and a drum
  span: { tr: -3, beat: 0.42, dens: 0.6, voice: 'square' }, // a brisk upland air, wire humming
  slip: { tr: 3, beat: 0.46, dens: 0.8, voice: 'triangle' }, // warm and plucked, a potter's wheel
  lode: { tr: -2, beat: 0.52, dens: 0.7, voice: 'sine' }, // low and humming, like a struck stone
  trun: { tr: -3, beat: 0.36, dens: 1.1, voice: 'triangle' }, // a brisk rattle, like wheels over joints
  weir: { tr: -3, beat: 0.5, dens: 0.75, voice: 'triangle' }, // a running brook
  tind: { tr: 2, beat: 0.4, dens: 1.0, voice: 'sawtooth' }, // a crackling reel // a turning folk round
  ring: { tr: 2, beat: 0.52, dens: 0.7, voice: 'triangle' }, // a hushed round, like bells far off
  roll: { tr: -3, beat: 0.46, dens: 0.8, voice: 'sine' }, // a slow highland air // a jaunty market tune
  cap: { tr: 5, beat: 0.42, dens: 0.9, voice: 'triangle' }, // bouncy
  moon: { tr: -2, beat: 0.7, dens: 0.5, voice: 'sine' }, // slow and weightless
  dune: { tr: 2, beat: 0.52, dens: 0.8, voice: 'triangle' }, // dry and wandering
  sun: { tr: 4, beat: 0.5, dens: 0.9, voice: 'triangle' }, // bright and stately, the end of the road  // slow and swelling, like waves
  rime: { tr: 7, beat: 0.66, dens: 0.6, voice: 'sine' },     // high, sparse, like bells in the cold
  chollow: { tr: -8, beat: 0.46, dens: 0.95, voice: 'triangle' }, // low and restless
};
let style = STYLES.home, wantStyle = style;
// A struck bell or chime: n is a semitone from middle C.
export function bell(n, a = 1) { if (!ctx || ctx.state !== 'running') return; const t = ctx.currentTime; tone(hz(n), t, 2.6, 'sine', 0.16 * a, sfxGain, null, 0.6); tone(hz(n + 12), t, 1.2, 'sine', 0.05 * a, sfxGain, null, 0.6); tone(hz(n + 19), t, 0.5, 'triangle', 0.02 * a, sfxGain, null, 0.6); }
let quiet = false; export function setQuiet(q) { quiet = q; } // no music at all
export function setMusic(name) { wantStyle = STYLES[name] || STYLES.home; }
export function updateAudio() {
  if (!ctx || ctx.state !== 'running') return;
  const t = ctx.currentTime;
  if (quiet) { nextNote = t + 0.5; return; }
  while (nextNote < t + 0.4) {
    if (step % 8 === 0) style = wantStyle;
    const beat = style.beat, bar = Math.floor(step / 8), chords = awake > 0.5 ? CHORDS_AWAKE : CHORDS_ASLEEP, ch = chords[bar % 4].map((n) => n + style.tr);
    if (step % 8 === 0) for (const n of ch) { tone(hz(n - 12), nextNote, beat * 8.4, 'sine', 0.085, musicGain, null, 0.6); tone(hz(n), nextNote, beat * 8.2, 'triangle', 0.02, musicGain, null, 0.6); }
    const dens = (awake > 0.5 ? 0.62 : 0.3) * style.dens;
    if (Math.random() < dens) { const n = ch[Math.floor(Math.random() * ch.length)] + (Math.random() < 0.5 ? 12 : 24) + (Math.random() < 0.25 ? 2 : 0); tone(hz(n), nextNote, 1.6, style.voice, awake > 0.5 ? 0.075 : 0.05, musicGain, null, 1); }
    if (awake > 0.5 && step % 4 === 0) tone(hz(ch[0] - 24), nextNote, beat * 3.6, 'triangle', 0.07, musicGain, null, 0.2);
    nextNote += beat; step++;
  }
}
