import sys,time; sys.path.insert(0,'.')
from garments import *
P='/tmp/claude-0/s/248805964068/scratchpad/kp/'
t0=time.time(); bpy.ops.wm.open_mainfile(filepath=P+'s3.blend'); D=bpy.data.objects
for o in list(D):
    if any(k in o.name for k in('paul','bald','L1_cuff','L1_bst','G_bb')): bpy.data.objects.remove(o)
sol=[D[n] for n in ('body','trousers','shirt','tunic','skirt')]+[o for o in D if o.name[:2] in('L1','L2') and 'bst' not in o.name and 'brac' not in o.name and 'brs' not in o.name]
# one simple shell to drape on
def join(obs,name):
    V=[];F=[]
    for o in obs:
        n=len(V); V+=[v.co.copy() for v in o.data.vertices]; F+=[[n+i for i in p.vertices] for p in o.data.polygons]
    me=bpy.data.meshes.new(name); me.from_pydata(V,[],F); q=bpy.data.objects.new(name,me); SC().collection.objects.link(q); return q
def nohand(o):
    return o
col=join([D[n] for n in ('body','shirt','tunic','skirt','trousers')]+[o for o in D if 'L2_paul' in o.name or 'cuff' in o.name or 'L1_belt' in o.name],'col')
m=col.modifiers.new('r','REMESH'); m.mode='VOXEL'; m.voxel_size=.013; apply_mod(col,m); m=col.modifiers.new('s','SMOOTH'); m.iterations=5; m.factor=.5; apply_mod(col,m)
bm=bmesh.new(); bm.from_mesh(col.data); bm.normal_update(); N=[(v,v.normal.copy()) for v in bm.verts]
for v,n_ in N: v.co+=n_*(.009 if v.co.z<1.2 else .003)
bm.to_mesh(col.data); bm.free(); print('shell',len(col.data.vertices),time.time()-t0)
T=tree(col)
# cloak: over the shoulders and down the back
n=84;m=72;R=[]
ths=[math.radians(-100+200*j/(n-1)) for j in range(n)]   # 0 is straight back
def ell(th,a,b): return 1/math.sqrt((math.sin(th)/a)**2+(math.cos(th)/b)**2)
rows=[]
for j,th in enumerate(ths):
    d=Vector((math.sin(th),math.cos(th),0)); pts=[]; c0=Vector((0,-.005,0)); rs=ell(th,.225 if th<0 else .235,.165)
    for k in range(14):
        r=ell(th,.088,.085)+(rs-ell(th,.088,.085))*k/13; p=c0+d*r; q=T.ray_cast(Vector((p.x,p.y,1.9 if r>.13 else 1.56)),Vector((0,0,-1)),.7); z=(q[0].z+.016) if q[0] else 1.40; z=min(z,1.50-.16*(k/13)**1.4+.03); z=max(z,1.50-.19*(k/13)**1.2) ; pts.append(Vector((p.x,p.y,z)))
    zt=pts[-1].z; bot=.235+.02*math.cos(th*2)
    for k in range(1,56):
        v=k/55; z=zt+(bot-zt)*v; r=rs+.012+.13*v**1.1+.022*math.sin(j*.42)*min(1,v*2.2); pts.append(c0+d*r+Vector((0,0,z)))
    q,_=resamp(pts,m); rows.append(q)
R=[[rows[j][i] for j in range(n)] for i in range(m)]
ck=grid('cloak',R)
cloth(ck,[col],pin=lambda c:1 if c.z>1.455 and abs(c.x)<.15 else 0,frames=40,mass=.4,stiff=30,bend=2.2,gap=.007,quality=5); print('cloak',time.time()-t0)
# cowl: the hood let down, a thick roll of wool round the neck falling to a short cape
n=90; prof=[(.082,1.480),(.088,1.507),(.099,1.524),(.116,1.530),(.134,1.522),(.150,1.506),(.165,1.486),(.178,1.464),(.188,1.440),(.196,1.415)]
pp,_=resamp([(a,0,b) for a,b in prof],26); R=[]
for i,p in enumerate(pp):
    v=i/25; row=[]
    for j in range(n):
        a=6.28318*j/n; s,c=math.sin(a),math.cos(a)  # a=0 is the front
        back=max(0,-c); fr=max(0,c); e=(1+.17*min(1,v*1.8)*abs(s)); r=p.x*e*(1-.17*(abs(c)**2)*min(1,v*1.7))
        bag=back**1.5*math.exp(-((v-.36)/.17)**2); r+=.085*bag; z=p.z-.045*bag*(v-.2)*3+.022*back*math.exp(-((v-.2)/.12)**2)-.028*fr*math.exp(-((v-.12)/.2)**2)*1.3-.10*fr**3*max(0,v-.5)
        r+=.007*math.sin(j*.79+v*5)*min(1,v*2)
        row.append(Vector((s*r,-c*r+.004,z)))
    R.append(row)
cw=grid('cowl',R,True); col2=join([col,ck],'col2'); 
cloth(cw,[col2],pin=lambda c:.9 if math.hypot(c.x,c.y)<.090 else 0,frames=26,mass=.4,stiff=30,bend=5,gap=.006,quality=5,shrink=-.005); print('cowl',time.time()-t0)
# the hood, worn up
R=[]; na=72; nv=30
for i in range(nv):
    v=i/(nv-1); row=[]
    for j in range(na):
        g_=62+28*min(1,v*1.6); a=math.radians(-g_+(180+2*g_)*j/(na-1)); s_,c_=math.sin(a),math.cos(a)
        k=math.sqrt(max(0,1-max(0,(v-.22)/.78)**2.3)); rx=.110*k; rz=.122*k; y=-.105+.275*v; zc=1.632-.035*v-.05*v*v
        if s_<0: rz*=1.55; rx*=1+.25*(-s_)
        fold=1+.035*math.sin(a*7+v*9)*min(1,v*3)*(1-v)+.02*math.sin(a*3-v*14)
        lip=.010*math.exp(-(v/.05)**2); row.append(Vector((c_*(rx*fold+lip),y+.035*max(0,-s_)-.018*max(0,s_)*(1-v),zc+s_*(rz*fold+lip)+.02*max(0,s_)*math.sin(min(1,v*1.4)*3.14))))
    R.append(row)
hd=grid('hood',R)
bpy.data.objects.remove(col); bpy.data.objects.remove(col2)
bpy.ops.wm.save_as_mainfile(filepath=P+'s4.blend')
for o,c in ((D['cloak'],(.05,.065,.085)),(D['cowl'],(.05,.065,.085)),(D['hood'],(.05,.065,.085)),(D['trousers'],(.10,.075,.055)),(D['shirt'],(.62,.56,.46)),(D['tunic'],(.035,.06,.14)),(D['skirt'],(.035,.06,.14))): setmat(o,mat(o.name,col=c,rough=.9))
for o in D:
    if o.type=='MESH' and o.name[:2] in ('L1','L2','G_'): setmat(o,mat(o.name,col={'L1':(.09,.045,.022),'L2':(.2,.1,.05),'G_':(.75,.52,.22)}[o.name[:2]],rough=.5))
render(P+'q1.png',(1.2,-4.6,1.3),(0,0,.9),w=520,h=800,lens=95,spp=12); render(P+'q2.png',(-1.2,4.6,1.3),(0,0,.9),w=520,h=800,lens=95,spp=12); render(P+'q3.png',(.8,-2.4,1.4),(0,0,1.25),w=640,h=800,lens=90,spp=12); print(time.time()-t0)
