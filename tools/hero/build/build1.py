import sys,time; sys.path.insert(0,'.')
from garments import *
t0=time.time(); bpy.ops.wm.read_factory_settings(use_empty=True)
h=posed(); a=h.a; keep=np.arange(len(h.v))<13380
body,used=mesh('body',h.v,np.full(13378,4),a['faceVerts'],a['faceUVs'],a['uvs'],keep); body.data.materials.append(mat('skin','skin_young_caucasian_male2.jpg',rough=.5))
J={n:(b3(p),b3(q)) for n,(p,q) in h.J.items()}
def seg(p,a,b):
    d=b-a; return (p-a).dot(d)/d.length_squared
def arm(p):
    s='L' if p.x>0 else 'R'; A=J['upperarm01.'+s][0]; return abs(p.x)>.2 or (abs(p.x)>.165 and p.z<A.z-.12)
# trousers: hips to ankles, cloth with extra length so it creases at the knee
tr=cut(body,'trousers',lambda p:p.z<1.03 and p.z>.10 and not (abs(p.x)>.215 and p.z>.75),[((0,0,1.0),(0,0,1)),((0,0,.13),(0,0,-1))],off=.013,subs=1)
cloth(tr,[body],pin=lambda c:1 if c.z>.97 or c.z<.42 else 0,frames=26,shrink=-.07,mass=.25,stiff=12,bend=.25,gap=.005)
boxuv(tr); print('trousers',len(tr.data.vertices),time.time()-t0)
# linen shirt: chest and sleeves
wl=[J['wrist.'+s][0] for s in 'LR']; el=[J['lowerarm01.'+s][0] for s in 'LR']
def sh(p):
    if p.z>1.52 : return False
    if arm(p):
        i=0 if p.x>0 else 1; return seg(p,el[i],wl[i])<.93
    return p.z>.98
nk=J['neck01'][0]
sh_=cut(body,'shirt',sh,[((0,-.03,1.462),(0,-.42,1)),((0,0,1.0),(0,0,-1))],off=.012,subs=1)
def shpin(c):
    if arm(c):
        i=0 if c.x>0 else 1; return 1 if seg(c,el[i],wl[i])>.86 else 0
    return 1 if (abs(c.x)<.13) else 0
cloth(sh_,[body],pin=shpin,frames=26,shrink=-.13,mass=.15,stiff=8,bend=.1,gap=.005)
boxuv(sh_); print('shirt',len(sh_.data.vertices),time.time()-t0)
bpy.ops.wm.save_as_mainfile(filepath='/tmp/claude-0/s/248805964068/scratchpad/hero/s1.blend')
setmat(tr,mat('tr',col=(.12,.09,.07),rough=.9)); setmat(sh_,mat('sh',col=(.62,.56,.46),rough=.9))
P='/tmp/claude-0/s/248805964068/scratchpad/hero/'
render(P+'q1.png',(1.2,-4.6,1.3),(0,0,.9),w=520,h=800,lens=95,spp=16); render(P+'q2.png',(-1.2,4.6,1.3),(0,0,.9),w=520,h=800,lens=95,spp=16); print(time.time()-t0)
