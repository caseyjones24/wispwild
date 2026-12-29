# Cuts the owner's painting (painting.jpg) into the start screen's pieces and packs them as assets/title/title.glb, because pictures inside a model
# load the same way in the browser and in Unity. Needs numpy, pillow, opencv-python-headless.   python tools/title/build.py
# Pieces: `back` (the painting without the boat), `boat`, `sun` (a whole bright sun, see-through where something stands in front of it).
# The game's film curve would darken a painting, so the curve is undone here: colours are stored so that they come out as painted (SCALE in vista.js).
import cv2, io, json, os, struct, numpy as np
from PIL import Image
here = os.path.dirname(os.path.abspath(__file__)); SCALE = 4.0; EXPO = 0.98 / 0.6
src = np.asarray(Image.open(os.path.join(here, 'painting.jpg')).convert('RGB')); K = src.shape[1] / 2000 # places below are in a 2000 x 1125 picture
IN = np.array([[.59719, .35458, .04823], [.076, .90834, .01566], [.0284, .13383, .83777]]); OUT = np.array([[1.60475, -.53108, -.07367], [-.10208, 1.10813, -.00605], [-.00327, -.07276, 1.07602]])
def lin(c): return np.where(c <= .04045, c / 12.92, ((c + .055) / 1.055) ** 2.4)
def enc(c): return np.where(c <= .0031308, c * 12.92, 1.055 * np.maximum(c, 1e-9) ** (1 / 2.4) - .055)
def undo(rgb): # sRGB 0..1 as painted -> sRGB 0..1 to store
    y = np.clip(lin(np.clip(rgb, 0, .955)) @ np.linalg.inv(OUT).T, 0, .985) # y = (v(v+a)-b)/(v(cv+d)+e)
    a, b, c, d, e = .0245786, .000090537, .983729, .432951, .238081; A = 1 - y * c; B = a - y * d; C = -b - y * e
    v = (-B + np.sqrt(np.maximum(B * B - 4 * A * C, 0))) / (2 * A); return enc(np.clip(np.maximum(v @ np.linalg.inv(IN).T, 0) / EXPO / SCALE, 0, 1))
def cut(x0, y0, x1, y1): return [int(round(v * K)) for v in (x0, y0, x1, y1)]
# the boat: found by GrabCut inside its box, then painted out of the background
bx = cut(945, 970, 1035, 1072); m = np.full(src.shape[:2], cv2.GC_BGD, np.uint8); r = cut(953, 978, 1030, 1064); m[r[1]:r[3], r[0]:r[2]] = cv2.GC_PR_FGD
for x0, y0, x1, y1 in [(958, 1046, 1018, 1058), (980, 1000, 992, 1042), (993, 988, 1010, 1016), (965, 1040, 1020, 1050), (964, 1026, 970, 1042)]: q = cut(x0, y0, x1, y1); m[q[1]:q[3], q[0]:q[2]] = cv2.GC_FGD
wx = cut(850, 900, 1130, 1120); crop = src[wx[1]:wx[3], wx[0]:wx[2]].copy(); mc = m[wx[1]:wx[3], wx[0]:wx[2]].copy()
cv2.grabCut(cv2.cvtColor(crop, cv2.COLOR_RGB2BGR), mc, None, np.zeros((1, 65)), np.zeros((1, 65)), 6, cv2.GC_INIT_WITH_MASK)
fg = ((mc == 1) | (mc == 3)).astype(np.uint8); n, lab, st, _ = cv2.connectedComponentsWithStats(fg); fg = (lab == 1 + np.argmax(st[1:, 4])).astype(np.uint8) if n > 1 else fg
full = np.zeros(src.shape[:2], np.uint8); full[wx[1]:wx[3], wx[0]:wx[2]] = fg
hole = cv2.dilate(full, np.ones((9, 9), np.uint8)); back = cv2.inpaint(src, hole, 7, cv2.INPAINT_TELEA)
soft = cv2.GaussianBlur(full.astype(np.float32), (0, 0), 0.9)
def rgba(rgb, alpha): return Image.fromarray(np.dstack([np.round(undo(rgb) * 255), np.round(alpha * 255)]).astype(np.uint8), 'RGBA')
boat = rgba(src[bx[1]:bx[3], bx[0]:bx[2]] / 255., soft[bx[1]:bx[3], bx[0]:bx[2]])
# the sun behind the dark disc: brighter than the ring it leaves, hidden by the isle, the far rocks and thinly by the clouds
CX, CY, R = 1164., 926., 61.5; sx = cut(1096, 858, 1232, 994); w, h = sx[2] - sx[0], sx[3] - sx[1]; yy, xx = np.mgrid[0:h, 0:w]; X = (xx + .5 + sx[0]) / K; Y = (yy + .5 + sx[1]) / K; dist = np.hypot(X - CX, Y - CY)
p = src[sx[1]:sx[3], sx[0]:sx[2]] / 255.; g = np.full((h, w), cv2.GC_PR_BGD, np.uint8); g[Y < 903] = cv2.GC_BGD; g[(X < 1192) & (Y < 955)] = cv2.GC_BGD
def poly(pts, v): cv2.fillPoly(g, [np.array([[(a - 1096) * K, (b - 858) * K] for a, b in pts], np.int32)], v)
poly([(1218, 921), (1232, 912), (1232, 985), (1185, 970), (1195, 962), (1210, 940)], cv2.GC_FGD); poly([(1112, 966), (1148, 957), (1170, 965), (1140, 976)], cv2.GC_FGD)
cv2.grabCut(np.round(p[..., ::-1] * 255).astype(np.uint8).copy(), g, None, np.zeros((1, 65)), np.zeros((1, 65)), 5, cv2.GC_INIT_WITH_MASK)
solid = cv2.GaussianBlur(((g == 1) | (g == 3)).astype(np.float32), (0, 0), 1.0); lum = p.mean(2); cloud = np.clip((lum - .47) / .25, 0, 1) * (dist < R - 4) # veils over the dark disc
face = np.ones((h, w, 3)) * np.array([1., .93, .74]); face = face * (1 - .10 * (dist / R)[..., None] ** 3); face = face * (1 - .3 * cloud[..., None]) + p * .3 * cloud[..., None]
low = np.clip((Y - 950) / 34, 0, 1); alpha = np.clip((R + .6 - dist) / 1.2, 0, 1) * (1 - solid) * (1 - .75 * low); sun = rgba(face, np.clip(alpha, 0, 1))
size = (2304, 1296); b = np.asarray(Image.fromarray(back).resize(size, Image.LANCZOS)) / 255.; rng = np.random.default_rng(1); store = np.clip(np.round(undo(b) * 255 + rng.random(b.shape) - .5), 0, 255).astype(np.uint8)
def blob(im, kind, **o): f = io.BytesIO(); im.save(f, kind, **o); return f.getvalue()
pics = [('back', blob(Image.fromarray(store), 'JPEG', quality=93, subsampling=0), 'image/jpeg'), ('boat', blob(boat, 'PNG', optimize=True), 'image/png'), ('sun', blob(sun, 'PNG', optimize=True), 'image/png')]
data = np.array([0, 0, 0, 1, 0, 0, 0, 1, 0], '<f4').tobytes() + np.zeros(6, '<f4').tobytes(); views = [dict(buffer=0, byteOffset=0, byteLength=36), dict(buffer=0, byteOffset=36, byteLength=24)]
for _, x, _k in pics: views.append(dict(buffer=0, byteOffset=len(data), byteLength=len(x))); data += x + b'\0' * (-len(x) % 4)
G = dict(asset=dict(version='2.0'), scene=0, scenes=[dict(nodes=list(range(len(pics))))], nodes=[dict(mesh=i, name=n) for i, (n, _, _) in enumerate(pics)], buffers=[dict(byteLength=len(data))], bufferViews=views,
  accessors=[dict(bufferView=0, componentType=5126, count=3, type='VEC3', min=[0, 0, 0], max=[1, 1, 0]), dict(bufferView=1, componentType=5126, count=3, type='VEC2')],
  meshes=[dict(primitives=[dict(attributes=dict(POSITION=0, TEXCOORD_0=1), material=i)]) for i in range(len(pics))], materials=[dict(name=n, pbrMetallicRoughness=dict(baseColorTexture=dict(index=i))) for i, (n, _, _) in enumerate(pics)],
  samplers=[dict(magFilter=9729, minFilter=9729, wrapS=33071, wrapT=33071)], textures=[dict(source=i, sampler=0) for i in range(len(pics))], images=[dict(bufferView=i + 2, mimeType=k) for i, (_, _, k) in enumerate(pics)])
j = json.dumps(G, separators=(',', ':')).encode(); j += b' ' * (-len(j) % 4); os.makedirs(os.path.join(here, '../../assets/title'), exist_ok=True)
open(os.path.join(here, '../../assets/title/title.glb'), 'wb').write(struct.pack('<III', 0x46546C67, 2, 28 + len(j) + len(data)) + struct.pack('<II', len(j), 0x4E4F534A) + j + struct.pack('<II', len(data), 0x004E4942) + data)
print([(n, len(x)) for n, x, _ in pics])
if os.environ.get('LOOK'): # pieces for checking by eye
    o = Image.new('RGB', (1500, 700), (200, 0, 200)); o.paste(Image.fromarray(back[wx[1]:wx[3], wx[0]:wx[2]]).resize((560, 440)), (0, 0)); a = Image.fromarray(np.dstack([src[bx[1]:bx[3], bx[0]:bx[2]], (soft[bx[1]:bx[3], bx[0]:bx[2]] * 255).astype(np.uint8)]), 'RGBA').resize((460, 520)); o.paste(a, (570, 0), a)
    z = Image.fromarray((np.dstack([face, alpha]).clip(0, 1) * 255).astype(np.uint8), 'RGBA').resize((440, 440)); o.paste(z, (1040, 0), z); o.save(os.environ['LOOK'])
