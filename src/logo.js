// The game's name, drawn by hand (the owner chose it from their own sketches): ivory letters, and the curl of the first W lit blue, breaking into a few specks.
// Letters are 284 high with their feet at y 284. It is drawn on a canvas so the browser and the Unity version show the same thing.
// tools/logo.cjs makes the picture files and the Xbox tiles from the same shapes.
const stem = 'V244C66,266 74,276 88,279V284H0V279C14,276 22,266 22,244V40C22,18 14,8 0,5Z';
const I = 'M0,0H88V5C74,8 66,18 66,40' + stem;
const L = 'M0,0H88V5C74,8 66,18 66,40V252C66,267 71,272 86,272H112C150,272 170,254 183,214H188L180,284H0V279C14,276 22,266 22,244V40C22,18 14,8 0,5Z';
const D = 'M0,0H108C204,0 256,56 256,140C256,228 200,284 104,284H0V279C14,276 22,266 22,244V40C22,18 14,8 0,5ZM66,32V252C66,267 71,272 86,272H104C170,272 208,226 208,142C208,62 172,12 104,12H88C72,12 66,17 66,32Z';
const P = 'M0,0H112C170,0 204,34 204,82C204,134 166,170 116,170C101,170 88,166 77,157C87,160 97,161 106,160C141,157 158,126 158,83C158,38 138,12 102,12H88C72,12 66,17 66,32' + stem;
const S = 'M161,4L157,74H151C144,32 122,6 88,6C58,6 41,25 41,51C41,82 66,97 106,117C154,141 180,164 180,206C180,257 139,290 82,290C52,290 27,283 3,270L0,202H6C14,250 41,278 84,278C116,278 137,260 137,232C137,202 113,187 72,167C27,145 3,119 3,76C3,27 40,-6 91,-6C115,-6 131,-1 142,4C150,8 156,8 161,4Z';
export const CURL = 'M255,290L338,68C362,4 394,-72 452,-72C474,-72 490,-62 500,-46C484,-55 470,-58 456,-56C414,-50 389,4 364,70L281,268L272,290Z';
export const W = ['M0,0H84V5C72,8 65,12 69.5,24L153,238L148,290H134L29,34C21,14 14,8 0,5Z', 'M133,290L232,31C237,16 233,8 222,5V0H282V5C268,8 259,16 251,36L150,290Z', 'M122,0H207V5C195,8 189,12 193.5,24L275.7,234.8L270,290H256L151,34C143,14 136,8 122,5Z', CURL];
export const WORD = [...W.map((d) => [d, 0, 1.1]), [I, 434, 1], [S, 556, 1], [P, 768, 1], ...W.map((d) => [d, 975, 1]), [I, 1388, 1], [L, 1514, 1], [D, 1722, 1]]; // shape, how far along, size
export const SPECKS = [[516, -40, 3.4], [532, -30, 2], [540, -50, 2.6], [560, -36, 1.8], [577, -52, 2.4], [600, -42, 1.4], [622, -58, 1.8]]; // as seen from the first W
export const WIDE = 1978, IVORY = '#f1e8d6';

function trace(x, d) { // one shape, written as in an SVG file: M L H V C Z, all absolute
  let px = 0, py = 0; x.beginPath();
  for (const m of d.match(/[MLHVCZ][^MLHVCZ]*/g)) { const c = m[0], n = m.slice(1).split(/[ ,]+/).filter((s) => s !== '').map(Number);
    if (c === 'Z') { x.closePath(); continue; }
    if (c === 'H') { px = n[0]; x.lineTo(px, py); } else if (c === 'V') { py = n[0]; x.lineTo(px, py); }
    else if (c === 'C') { x.bezierCurveTo(n[0], n[1], n[2], n[3], n[4], n[5]); px = n[4]; py = n[5]; }
    else { px = n[0]; py = n[1]; if (c === 'M') x.moveTo(px, py); else x.lineTo(px, py); } }
}
export function drawLogo(canvas) {
  const x = canvas.getContext('2d'), w = canvas.width, k = w * 0.965 / WIDE, x0 = (w - WIDE * k) / 2, y0 = canvas.height - 300 * k;
  const put = (along, size) => x.setTransform(k * size, 0, 0, k * size, x0 + along * k, y0 + 284 * (1 - size) * k);
  x.fillStyle = IVORY; for (const [d, along, size] of WORD) { put(along, size); trace(x, d); x.fill(); }
  put(0, 1.1); const lit = (a) => { const g = x.createLinearGradient(300, 190, 500, -60); g.addColorStop(0, 'rgba(92,200,255,0)'); g.addColorStop(0.6, `rgba(111,208,255,${a * 0.9})`); g.addColorStop(1, `rgba(155,226,255,${a})`); return g; };
  x.lineJoin = 'round'; trace(x, CURL); for (const [wide, a] of [[44, 0.05], [30, 0.07], [18, 0.09], [9, 0.12]]) { x.strokeStyle = lit(a); x.lineWidth = wide; x.stroke(); }
  x.fillStyle = lit(1); x.fill();
  for (const [sx, sy, r] of SPECKS) { x.fillStyle = 'rgba(111,208,255,0.25)'; x.beginPath(); x.arc(sx, sy, r * 2.6, 0, 6.2832); x.fill(); x.fillStyle = '#c4ecff'; x.beginPath(); x.arc(sx, sy, r, 0, 6.2832); x.fill(); }
  x.setTransform(1, 0, 0, 1, 0, 0);
}
