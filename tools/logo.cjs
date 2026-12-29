// Makes the Xbox tiles (unity/tiles) and docs/logo.png from the lettering in src/logo.js. Needs the local server: PORT=8123 node tools/logo.cjs
const { chromium } = require('playwright'), fs = require('fs'), path = require('path'), root = path.join(__dirname, '..');
(async () => {
  const b = await chromium.launch(), p = await b.newPage(); await p.goto(`http://localhost:${process.env.PORT || 8123}/docs/`).catch(() => {});
  const size = (f) => { const d = fs.readFileSync(f); return [d.readUInt32BE(16), d.readUInt32BE(20)]; };
  const draw = (w, h, kind) => p.evaluate(async ([w, h, kind]) => { const L = await import('/src/logo.js'), c = document.createElement('canvas'); c.width = w; c.height = h; const x = c.getContext('2d');
    const ground = () => { x.globalCompositeOperation = 'destination-over'; const g = x.createLinearGradient(0, 0, 0, h); g.addColorStop(0, '#0b0f1a'); g.addColorStop(1, '#16355c'); x.fillStyle = g; x.fillRect(0, 0, w, h); x.globalCompositeOperation = 'source-over'; };
    if (kind === 'word' || kind === 'plain') { const t = document.createElement('canvas'); t.width = Math.round(w * (kind === 'plain' ? 1 : 0.84)); t.height = Math.round(t.width * 0.225); L.drawLogo(t); x.drawImage(t, (w - t.width) / 2, (h - t.height) / 2 - (kind === 'plain' ? 0 : h * 0.02)); if (kind === 'word') ground(); }
    else { const k = Math.min(w, h) * (w < 60 ? 0.9 : 0.72) / 500, x0 = (w - 500 * k) / 2, y0 = (h - 362 * k) / 2 + 72 * k; x.setTransform(k, 0, 0, k, x0, y0); x.fillStyle = L.IVORY; for (const d of L.W.slice(0, 3)) x.fill(new Path2D(d));
      const g = x.createLinearGradient(300, 190, 440, -40); g.addColorStop(0, '#f1e8d6'); g.addColorStop(0.55, '#6fd0ff'); g.addColorStop(1, '#9be2ff'); x.fillStyle = g; x.fill(new Path2D(L.CURL)); x.setTransform(1, 0, 0, 1, 0, 0); ground(); }
    return c.toDataURL('image/png').split(',')[1]; }, [w, h, kind]);
  const dir = path.join(root, 'unity/tiles');
  for (const f of fs.readdirSync(dir)) if (f.endsWith('.png')) { const [w, h] = size(path.join(dir, f)); fs.writeFileSync(path.join(dir, f), Buffer.from(await draw(w, h, w > h * 1.5 ? 'word' : 'mark'), 'base64')); console.log(f, w, h); }
  fs.writeFileSync(path.join(root, 'docs/logo.png'), Buffer.from(await draw(1600, 360, 'plain'), 'base64')); await b.close();
})();
