import sys; sys.path.insert(0,'.')
from pose import *
bpy.ops.wm.read_factory_settings(use_empty=True)
h=posed(); a=h.a; keep=np.arange(len(h.v))<13380
ob,_=mesh('body',h.v,np.full(13378,4),a['faceVerts'],a['faceUVs'],a['uvs'],keep); ob.data.materials.append(mat('skin','skin_young_caucasian_male2.jpg',rough=.5))
for n in ('spine05','spine03','spine01','neck01','head','clavicle.L','upperarm01.L','lowerarm01.L','wrist.L','finger3-1.L','upperleg01.L','lowerleg01.L','foot.L'): print(n,[round(x,3) for x in b3(h.J[n][0])])
print(h.v[:13380].max(0)*.1)
def pr(f,t,al,r=.6):
    m,P,p=h.proxy(f); o,_=mesh(f,P,p['faceSizes'],p['faceVerts'],p['faceUVs'],p['uvs']); o.data.materials.append(mat(f,t,alpha=al,rough=r))
pr('eyes_high-poly','eyes_blue.png',True,.2); pr('eyebrows_eyebrow001','eyebrows_eyebrow001.png',True); pr('eyelashes_eyelashes01','eyelashes_eyelashes01.png',True)
render('/tmp/claude-0/s/248805964068/scratchpad/hp/p1.png',(1.2,-4.6,1.3),(0,0,.95),w=520,h=700,lens=85,spp=16)
w=b3(h.J['wrist.R'][0]); render('/tmp/claude-0/s/248805964068/scratchpad/hp/p2.png',(w.x-.35,w.y-.7,w.z),(w.x,w.y,w.z-.08),w=520,h=700,lens=85,spp=16)
w=b3(h.J['wrist.L'][0]); render('/tmp/claude-0/s/248805964068/scratchpad/hp/p3.png',(w.x+.35,w.y-.7,w.z),(w.x,w.y,w.z-.08),w=520,h=700,lens=85,spp=16)
