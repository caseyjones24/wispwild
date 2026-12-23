import sys,time; sys.path.insert(0,'.')
from garments import *
P='/tmp/claude-0/s/248805964068/scratchpad/hero/'
t0=time.time(); h=posed(); bpy.ops.wm.open_mainfile(filepath=P+'s1.blend'); D=bpy.data.objects; body,tr,sh=D['body'],D['trousers'],D['shirt']
J={n:(b3(p),b3(q)) for n,(p,q) in h.J.items()}
# tunic body: over the shirt, no sleeves
AW=h.W[:,[h.ix[n] for n in h.ix if any(k in n for k in ('arm','wrist','finger','meta','shoulder'))]].sum(1); ix=[i for i in range(13380)]
def tor(p,f):
    if p.z<.98 or p.z>1.5: return False
    return sum(AW[v.index] for v in f.verts)/len(f.verts)<.42 and abs(p.x)<.215
tu=cut(body,'tunic',tor,[((0,-.03,1.452),(0,-.26,1)),((0,0,1.0),(0,0,-1))],off=.024,subs=1,smooth=30,edge=14,quad=1500)
clear(tu,tree(sh),.005,3)
cloth(tu,[sh],pin=lambda c:1 if c.z<1.02 or c.z>1.43 else (.6 if abs(c.x)>.15 and c.z>1.2 else 0),frames=22,shrink=-.035,mass=.35,stiff=20,bend=2,gap=.004)
boxuv(tu); print('tunic',len(tu.data.vertices),time.time()-t0)
# skirt of the tunic, open at the front
T=tree(tu,tr); R=[]; n=110; m=34
def out(th,z,c=Vector((0,-.0,0))):
    d=Vector((math.sin(th),math.cos(th),0)); o=Vector((0,0,z))+c; hit=T.ray_cast(o+d*.8,-d,.8); return (.8-hit[3]) if hit[0] else .15
base=[out(math.radians(-172+344*j/(n-1)),1.015) for j in range(n)]
for i in range(m):
    v=i/(m-1); z=1.02-.41*v; r=[]
    for j in range(n):
        th=math.radians(-172-9*v*0+344*j/(n-1)); q=max(base[j]+.012, out(th,z)+.018 if z>.80 else 0)
        rr=max(base[j]+.012+.10*v**.8+.012*math.sin(j*.55)*v, q); r.append(Vector((math.sin(th)*rr,math.cos(th)*rr-.0,z)))
    R.append(r)
sk=grid('skirt',R); col=tree(tr)
cloth(sk,[tr],pin=lambda c:1 if c.z>1.0 else 0,frames=45,mass=.4,stiff=25,bend=1.5,gap=.006); print('skirt',time.time()-t0)
bpy.ops.wm.save_as_mainfile(filepath=P+'s2.blend')
for o,c in ((tr,(.10,.075,.055)),(sh,(.62,.56,.46)),(tu,(.035,.06,.14)),(sk,(.035,.06,.14))): setmat(o,mat(o.name,col=c,rough=.9))
0 and render(P+'q1.png',(1.2,-4.6,1.3),(0,0,.9),w=520,h=800,lens=95,spp=16); 0 and render(P+'q2.png',(-1.2,4.6,1.3),(0,0,.9),w=520,h=800,lens=95,spp=16); print(time.time()-t0)
