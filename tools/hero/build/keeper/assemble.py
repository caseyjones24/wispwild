import sys,time,struct,json; sys.path.insert(0,'.')
from garments import *
import hair as HR
from scipy.spatial import cKDTree
P='/tmp/claude-0/s/248805964068/scratchpad/kp/'; t0=time.time()
h=posed(); bpy.ops.wm.open_mainfile(filepath=P+'s4.blend'); D=bpy.data.objects; body=D['body']; print('bodyverts',len(body.data.vertices))
if len(body.data.vertices)==13380:
    for i,v in enumerate(body.data.vertices): v.co=b3(h.v[i])
    body.data.update()
cap,ha=HR.grow(h,body)
def beard():
    rnd=random.Random(4); T=tree(body); ez=b3(h.J['eye.L'][0]).z; mz=ez-.071; V=[];F=[];U=[]; n=0
    P_=[]
    for _ in range(9000):
        x=rnd.uniform(-.066,.066); z=rnd.uniform(ez-.135,ez-.045); q=T.ray_cast(Vector((x,-.3,z)),Vector((0,1,0)),.4)
        if not q[0]: continue
        p,nn=q[0],q[1]; ax=abs(p.x)
        if ax<.030 and abs(p.z-mz)<.0105: continue
        if p.z>mz+.0105 and (ax>.030+ (0) or p.z>mz+.020): 
            if not(ax>.054 and p.z<mz+.035): continue
        if p.z>mz-.012 and .034<ax<.050: continue
        if p.y>-.02 or all((p-o[0]).length>.0042 for o in P_)==0: continue
        P_.append((p,nn))
    print('beard',len(P_))
    for p,nn in sorted(P_,key=lambda a:a[0].z):
        mu=p.z>mz; L=rnd.uniform(.016,.024) if mu else rnd.uniform(.030,.046)*(1.5 if abs(p.x)<.03 else 1); d=(nn*.55+Vector((p.x*(16 if mu else -3),0,-1))).normalized(); pos=p-nn*.001; w=rnd.uniform(.006,.010); o=len(V); k0=rnd.choice((0,1,2))/4; cu=rnd.uniform(-1,1)
        for i in range(6):
            t=i/5; tg=d; s=tg.cross(nn).normalized(); ww=w*(.8+.6*math.sin(t*2.6))*(1-.75*t*t)
            for k in(-1,0,1): V.append(pos+s*(k*ww/2)+nn*(.0015*(1-abs(k)))); U.append((k0+.012+(k+1)/2*.226,1-t*.98-.01))
            d=(d+Vector((-p.x*5+cu*.12,.05,-.35))*.35).normalized(); pos=pos+d*(L/5); b,bn,_,_=T.find_nearest(pos); sb=(pos-b).dot(bn)
            if sb<.003: pos=pos+bn*(.003-sb)
        for i in range(5):
            for k in(0,1): F.append((o+i*3+k,o+i*3+k+1,o+i*3+k+4,o+i*3+k+3))
    me=bpy.data.meshes.new('beard'); me.from_pydata(V,[],F); l=me.uv_layers.new(name='UVMap'); vi=np.empty(len(me.loops),int); me.loops.foreach_get('vertex_index',vi); l.data.foreach_set('uv',np.array(U,'f4')[vi].ravel()); me.polygons.foreach_set('use_smooth',[True]*len(me.polygons)); o=bpy.data.objects.new('beard',me); SC().collection.objects.link(o)
import random; beard()
def pr(f,nm):
    m,Q,p=h.proxy(f); o,_=mesh(nm,Q,p['faceSizes'],p['faceVerts'],p['faceUVs'],p['uvs']); return o
for n_,it in (('hood',2),('cowl',7),('cloak',2),('shirt',1),('tunic',2)):
    m_=D[n_].modifiers.new('s','SMOOTH'); m_.iterations=it; m_.factor=.5; apply_mod(D[n_],m_)
eyes=pr('eyes_high-poly','eyes'); brow=pr('eyebrows_eyebrow001','brow'); lash=pr('eyelashes_eyelashes01','lash')
J={n:(b3(p),b3(q)) for n,(p,q) in h.J.items()}
# ---- skeleton: the game's bone names and axes at this man's joints
g=open('/home/user/wispwild/assets/models/chars/Mage.glb','rb').read(); k=struct.unpack('<I',g[12:16])[0]; gj=json.loads(g[20:20+k]); N=gj['nodes']; par={}
for i,n in enumerate(N):
    for c in n.get('children') or []: par[c]=i
def loc(n):
    t=n.get('translation',[0,0,0]);r=n.get('rotation',[0,0,0,1]); return Matrix.Translation(t)@Quaternion((r[3],r[0],r[1],r[2])).to_matrix().to_4x4()
def glob(i): return (glob(par[i]) if i in par else Matrix.Identity(4))@loc(N[i])
KI={n['name']:i for i,n in enumerate(N)}; KG={n:glob(i) for n,i in KI.items()}
yu=lambda v:Vector((v.x,v.z,-v.y))   # blender z-up to y-up
bones=['hips','spine','chest','head']; parent={'hips':None,'spine':'hips','chest':'spine','head':'chest'}
pos={'hips':yu(J['spine05'][0]),'spine':yu(J['spine04'][0]),'chest':yu(J['spine02'][0]),'head':yu(J['neck02'][0])}; rot={b:Matrix.Identity(3) for b in bones}
for b in ('hips','spine','chest','head'): rot[b]=KG[b].to_3x3()
def grip(S):
    q=[J[f'finger{f}-{j}.{S}'][0] for f in (2,3,4,5) for j in (1,2,3)]; return sum(q,Vector())/len(q)
for S,s in (('L','l'),('R','r')):
    ch=[('upperarm','upperarm01','chest'),('lowerarm','lowerarm01','upperarm'),('wrist','wrist','lowerarm'),('hand',None,'wrist'),('upperleg','upperleg01','hips'),('lowerleg','lowerleg01','upperleg'),('foot','foot','lowerleg'),('toes','toe1-1','foot')]
    W=yu(J['wrist.'+S][0]); G=yu(grip(S)); 
    for b,m,p in ch: pos[f'{b}.{s}']=yu(J[f'{m}.{S}'][0]) if m else W.lerp(G,.35); parent[f'{b}.{s}']=p if p in('chest','hips') else f'{p}.{s}'; bones.append(f'{b}.{s}')
    nxt={'upperarm':'lowerarm','lowerarm':'wrist','wrist':'hand','hand':None,'upperleg':'lowerleg','lowerleg':'foot','foot':'toes','toes':None}
    for b,_,_ in ch:
        K=KG[f'{b}.{s}']; n=nxt[b]
        if n: kd=(KG[f'{n}.{s}'].translation-K.translation).normalized(); hd=(pos[f'{n}.{s}']-pos[f'{b}.{s}']).normalized(); A=kd.rotation_difference(hd).to_matrix()
        rot[f'{b}.{s}']=A@K.to_3x3()   # hand and toes keep the turn of the bone before them
    bones.append(f'handslot.{s}'); parent[f'handslot.{s}']=f'hand.{s}'; pos[f'handslot.{s}']=G; rot[f'handslot.{s}']=A@KG[f'handslot.{s}'].to_3x3() if 0 else rot[f'hand.{s}']@(KG[f'hand.{s}'].to_3x3().inverted()@KG[f'handslot.{s}'].to_3x3())
    kn=yu(J['finger2-1.'+S][0])-yu(J['finger5-1.'+S][0]); Qh=(rot[f'handslot.{s}']@Vector((0,1,0))).rotation_difference(kn).to_matrix()
    for b in('wrist','hand','handslot'): rot[f'{b}.{s}']=Qh@rot[f'{b}.{s}']
    print(s,'staff axis',[round(x,2) for x in rot[f'handslot.{s}']@Vector((0,1,0))],'knuckles',[round(x,2) for x in kn.normalized()])
# cloak bones: 5 columns of 6
ck=D['cloak']; nC,nR=84,72; CC=[4,22,41,61,79]; RR=[12,24,36,48,60,71]
cv=[yu(v.co) for v in ck.data.vertices]
for c in range(5):
    for r in range(6):
        b=f'cloak{c}{r}'; bones.append(b); parent[b]='chest' if r==0 else f'cloak{c}{r-1}'; pos[b]=cv[RR[r]*nC+CC[c]]; rot[b]=Matrix.Identity(3)
bi={b:i for i,b in enumerate(bones)}
# ---- weights
def mp(n):
    s='.l' if n.endswith('.L') else '.r'; a=n.split('.')[0]
    if a.startswith(('clavicle','breast')): return 'chest'
    if a.startswith('shoulder01'): return 'chest'
    if a.startswith('upperarm'): return 'upperarm'+s
    if a.startswith('lowerarm'): return 'lowerarm'+s
    if a.startswith('wrist'): return 'wrist'+s
    if a.startswith(('finger','metacarpal')): return 'hand'+s
    if a.startswith('upperleg'): return 'upperleg'+s
    if a.startswith('lowerleg'): return 'lowerleg'+s
    if a.startswith('foot'): return 'foot'+s
    if a.startswith('toe'): return 'toes'+s
    if a.startswith('pelvis') or a in('root','spine05'): return 'hips'
    if a in('spine04','spine03'): return 'spine'
    if a in('spine02','spine01'): return 'chest'
    return 'head'
BW=np.zeros((13380,len(bones)))
for i,b in enumerate(h.B): 
    if b['name']=='neck01': BW[:,bi['chest']]+=h.W[:13380,i]*.6; BW[:,bi['head']]+=h.W[:13380,i]*.4
    else: BW[:,bi[mp(b['name'])]]+=h.W[:13380,i]
bp=np.array([yu(b3(p)) for p in h.v[:13380]]); KT=cKDTree(bp)
def near(q,k=6,bad=()):
    d,i=KT.query(q,k); w=1/(d+.004)**2; w/=w.sum(1,keepdims=True); W=(BW[i]*w[...,None]).sum(1)
    for b in bad: W[:,bi[b]]=0
    return W/np.maximum(W.sum(1,keepdims=True),1e-9)
st=lambda a,b,x:np.clip((x-a)/(b-a),0,1)**2*(3-2*np.clip((x-a)/(b-a),0,1))
ARMS=[b for b in bones if b.split('.')[0] in('upperarm','lowerarm','wrist','hand')]
def rigid(n,d):
    W=np.zeros((n,len(bones))); 
    for b,w in d.items(): W[:,bi[b]]=w
    return W
def weights(o,q):
    n=o.name; m=len(q)
    if n in('beard','hair','haircap','eyes','brow','lash'): return rigid(m,{'head':1})
    if n=='skirt' or 'pouch' in n:
        W=rigid(m,{'hips':1}); lo=st(.98,.66,q[:,1])*.86; lr=st(-.09,.09,q[:,0]); 
        if 'pouch' in n: lo=lo*0+.18
        W*=(1-lo)[:,None]; W[:,bi['upperleg.l']]=lo*lr; W[:,bi['upperleg.r']]=lo*(1-lr); return W
    if n.startswith(('L1_belt','G_buckle','G_st')): return rigid(m,{'hips':.75,'spine':.25})
    if n.startswith(('T_','G_fer','L1_wrap','X_cry')): return rigid(m,{'handslot.r':1})
    if n.startswith(('G_bro','X_gem')): return rigid(m,{'chest':1})
    if 'paul' in n: k=int(n[-1]); a=(.38,.62,.8,.92)[k]; return rigid(m,{'chest':1-a,'upperarm.l':a})
    if 'brac' in n or 'brim' in n or 'brs' in n or n.startswith('G_br'): 
        s='.l' if q[:,0].mean()>0 else '.r'; return rigid(m,{'lowerarm'+s:1})
    if n.startswith(('L2_shaft','L1_cuff','L1_bst','G_bb')):
        s='.l' if q[:,0].mean()>0 else '.r'; W=rigid(m,{}); a=st(.13,.05,q[:,1]); W[:,bi['lowerleg'+s]]=1-a; W[:,bi['foot'+s]]=a; return W
    if n=='L2_shoe': 
        W=near(q,4); return W
    if n=='hood': W=rigid(m,{'head':1}); a=st(1.60,1.50,q[:,1])*.75; W[:,bi['head']]=1-a; W[:,bi['chest']]=a; return W
    if n=='cowl': W=rigid(m,{'chest':1}); a=st(1.47,1.54,q[:,1])*.30; W[:,bi['chest']]=1-a; W[:,bi['head']]=a; return W
    if n in('L2_bald','G_bald','G_bald_t'): return near(q,24,ARMS)
    if n=='tunic': return near(q,24,ARMS)
    return near(q,10)
def cloakw():
    W=np.zeros((nC*nR,len(bones)))
    for r in range(nR):
        for c in range(nC):
            i=r*nC+c; u=np.interp(c,CC,range(5)); a=int(min(3,u)); fu=u-a
            # each joint moves the cloth from itself to the next one down
            if r<=RR[0]: 
                W[i,bi['chest']]=1; continue
            v=np.interp(r,RR,range(6)); b=int(min(4,v)); fv=v-b; 
            up={}; 
            for cc,wc in ((a,1-fu),(a+1,fu)):
                j=f'cloak{cc}{b}'; prev=f'cloak{cc}{b-1}' if b else 'chest'; e=.5*max(0,1-fv*2)
                W[i,bi[j]]+=wc*(1-e); W[i,bi[prev]]+=wc*e
    return W
# ---- the staff, in his right hand
o0=pos['handslot.r']; toz=lambda v:Vector((v.x,-v.z,v.y)); O=toz(o0); FW=Vector((-.35,-.94,0)); Y=toz(rot['handslot.r']@Vector((0,1,0))).normalized(); X=Y.orthogonal().normalized(); Zz=X.cross(Y)
def tube(nm,pts,rad,k=14,bump=0,uvs=1):
    R=[]; P_=[Vector(p) for p in pts]; u=(P_[1]-P_[0]).orthogonal().normalized()
    for i,p in enumerate(P_):
        t=(P_[min(i+1,len(P_)-1)]-P_[max(0,i-1)]).normalized(); u=(u-t*u.dot(t)).normalized(); w=t.cross(u); r=rad(i/(len(P_)-1)); R.append([p+(u*math.cos(a)+w*math.sin(a))*max(1e-4,r*(1+bump*(math.sin(a*3+i*.31)*.5+math.sin(a*2-i*.17)*.5))) for a in [6.28318*j/k for j in range(k)]])
    return grid(nm,R,True)
at=lambda y,x=0,z=0:O+Y*y+X*x+Zz*z
wob=lambda y:(.007*math.sin(y*5.1+1)+.004*math.sin(y*12.3),.006*math.sin(y*4.3)+.004*math.sin(y*10.1+2))
tube('T_shaft',[at(y,*[c*st(.0,.22,abs(y)) for c in wob(y)]) for y in np.linspace(-.96,.70,96)],lambda v:.0125+.0035*v+.0022*abs(math.sin(v*17))**6+.004*st(.92,1,v),16,.10)
top=.70; wx,wz=wob(top)
hk=[at(top-.02+.02*i,wx,wz) for i in range(2)]+[at(top+.14-.09*math.cos(u)*1.0+(.0),wx,wz)+toz(Vector((0,0,1)))*(.095-.095*math.cos(u*1.0))*.0+(X*.0)+FW*(.085*(1-math.cos(u))) +Y*(.09*math.sin(u)) for u in np.linspace(0.35,3.3,26)]
tube('T_hook',hk,lambda v:.0135*(1-v)**.4+.004,12,.08); hp_=hk[-1]; dn=Vector((0,0,-1))
# the lantern hangs plumb from the hook
lz=lambda d,x=0,y=0:hp_+dn*d+Vector((x,y,0))
def ringz(nm,d,r,t): tube(nm,[lz(d,math.cos(a)*r,math.sin(a)*r) for a in [6.28318*j/28 for j in range(29)]],lambda v:t,8)
ringz('G_ferl0',.012,.012,.0025)
for i_,(d,r,t) in enumerate(((.045,.018,.004),(.062,.040,.005),(.180,.043,.006),(.192,.034,.004))): ringz(f'G_ferlr{i_}',d,r,t)
for j in range(6): a=6.28318*j/6; tube(f'G_ferlb{j}',[lz(.045+.147*t,math.cos(a)*(.018+.030*math.sin(min(1,t*1.35)*2.2)),math.sin(a)*(.018+.030*math.sin(min(1,t*1.35)*2.2))) for t in np.linspace(0,1,14)],lambda v:.0028,6)
grid('G_ferlcap',[[lz(d,math.cos(a)*r,math.sin(a)*r) for a in [6.28318*j/24 for j in range(24)]] for d,r in ((.030,.004),(.042,.014),(.054,.034),(.062,.043))],True)
grid('X_crystal',[[lz(d,math.cos(a)*r,math.sin(a)*r) for a in [6.28318*j/20 for j in range(20)]] for d,r in ((.070,.006),(.080,.022),(.105,.032),(.140,.031),(.170,.022),(.178,.004))],True)
print('LAMP',[round(x,3) for x in (rot['handslot.r'].inverted()@(yu(lz(.125))-pos['handslot.r']))])
for y,r in ((.64,.021),(.675,.023),(.115,.0175),(-.115,.0168),(-.935,.0165),(-.96,.0150)):
    w_=wob(y); q=.0 if abs(y)<.2 else 1; tube(f'G_fer{y}',[at(y+d,w_[0]*q,w_[1]*q) for d in np.linspace(-.007,.007,7)],lambda v:r*(.80+.20*math.sin(v*3.14)),20)
tube('L1_wrap',[at(y) for y in np.linspace(-.105,.105,64)],lambda v:.0162+.0011*abs(math.sin(v*3.14159*13)),16)
# a brooch that holds the hood shut, with a stone that takes the wisp's colour
Tc=tree(D['cowl']); q=Tc.ray_cast(Vector((0,-.6,1.40)),Vector((0,1,0)),1); bc=q[0]; bn=Vector((0,-1,.12)).normalized(); print('brooch',bc)
for r,t in ((.024,.0036),(.0165,.0022)): 
    s_=Vector((1,0,0)); u_=bn.cross(s_); ring=[bc+bn*.006+(s_*math.cos(a)+u_*math.sin(a))*r for a in [6.28318*j/40 for j in range(41)]]; tube(f'G_bro{r}',ring,lambda v:t,8)
R=[[bc+bn*(.004+.012*math.sin(b))+(s_*math.cos(a)+u_*math.sin(a))*.0145*math.cos(b) for a in [6.28318*j/20 for j in range(20)]] for b in (0,.3,.6,.95,1.3,1.55)]; grid('X_gem',R,True)
# ---- which body is still seen
bw=near(np.array([yu(v.co) for v in body.data.vertices]),2); hd=bw[:,bi['wrist.l']]+bw[:,bi['wrist.r']]+bw[:,bi['hand.l']]+bw[:,bi['hand.r']]
bm=bmesh.new(); bm.from_mesh(body.data); bm.verts.ensure_lookup_table()
z=[v.co.z for v in bm.verts]; keep=[(v.co.z>1.40 and abs(v.co.x)<.16) or hd[v.index]>.25 for v in bm.verts]; bmesh.ops.delete(bm,geom=[f for f in bm.faces if not all(keep[v.index] for v in f.verts)],context='FACES'); full=tree(body); bm.to_mesh(body.data); bm.free()
# ---- cloth turned under at its edges, so nothing is paper thin
def hem(o,rows,cols,closed): pass
for n in('cloak','cowl','skirt','tunic'):
    o=D[n]; 
# finish
import facelib; SK=facelib.skincol(h,facelib.PAL['keeper']); SKT=cKDTree(bp)
MAT={'body':'skin','eyes':'eye','brow':'brow','lash':'lash','hair':'hair','beard':'hair','haircap':'scalp','trousers':'trousers','shirt':'linen','tunic':'tunic','skirt':'tunic','cloak':'cloak','cowl':'cowl','hood':'cowl'}
obs=[o for o in D if o.type=='MESH']; occ=tree(*[o for o in obs if o.name not in('beard','hair','lash','brow','body')]); 
import random; rnd=random.Random(3); DIR=[]
for i in range(40):
    zc=1-(i+.5)/40; a=i*2.39996; r=math.sqrt(1-zc*zc); DIR.append(Vector((math.cos(a)*r,math.sin(a)*r,zc)))
prim={}; tot=0
TRIM={'cloak':(nR,nC,False),'skirt':(34,110,False),'cowl':(26,90,True)}
for o in obs:
    me=o.data; n=o.name; q=np.array([yu(v.co) for v in me.vertices]); W=cloakw() if n=='cloak' else weights(o,q)
    me.calc_loop_triangles(); L=len(me.loops); vi=np.empty(L,int); me.loops.foreach_get('vertex_index',vi); uv=np.empty(L*2,'f4'); me.uv_layers.active.data.foreach_get('uv',uv); uv=uv.reshape(-1,2)
    nr=np.array([me.corner_normals[i].vector for i in range(L)]); 
    # how closed in each point is: darkens folds, under straps, inside the hood
    vn=[v.normal for v in me.vertices]; ao=np.ones(len(q))
    if n not in('eyes','lash','brow','hair','beard'):
        two=n in('hood','cloak','cowl','skirt')
        for i,v in enumerate(me.vertices):
            nn=vn[i]; hit=0; tot_=0
            for d in DIR:
                dz=nn.orthogonal().normalized(); e=dz.cross(nn); w=dz*d.x+e*d.y+nn*d.z; r=occ.ray_cast(v.co+nn*.0025,w,.16); tot_+=d.z
                if r[0]: hit+=d.z*(1-r[3]/.16)**.7
            ao[i]=1-hit/tot_
        A=[[] for _ in q]
        for e in me.edges: a,b=e.vertices; A[a].append(b);A[b].append(a)
        for _ in range(1): ao=np.array([(ao[i]*2+sum(ao[j] for j in A[i]))/(2+len(A[i])) for i in range(len(q))])
        ao=.22+.78*np.clip(ao,0,1)
    elif n in('hair','beard'):
        c=Vector((0,-.01,1.63)); dd=np.linalg.norm((q-np.array(yu(c)))*[1,1,.9],axis=1); lo=np.percentile(dd,5);hi=np.percentile(dd,95); ao=np.clip((dd-lo)/(hi-lo),0,1)*.62+.38
    mats=np.full(len(me.polygons),0); key=[MAT.get(n) or {'L1':'leather_dark','L2':'leather','G_':'metal','T_':'wood','X_':'crystal'}[n[:2]]]
    if n in TRIM:   # a woven border along the hem
        rN,cN,cl=TRIM[n]; per=cN if cl else cN-1; key.append('trim'); w=3 if n=='cloak' else 3 if n=='skirt' else 2; 
        for p in me.polygons:
            r,c=divmod(p.index,per); up=False
            if r>=rN-1-w: 
                mats[p.index]=1
                for li,(dc,dr) in zip(p.loop_indices,((0,0),(1,0),(1,1),(0,1))): uv[li]=((uv[li][0])*{'cloak':1.15,'skirt':1,'cowl':1}[n],1-(r+dr-(rN-1-w))/w)
    tri=np.array([t.loops for t in me.loop_triangles]); tm=np.array([mats[t.polygon_index] for t in me.loop_triangles])
    if n=='body':
        SMN=np.array([v.normal for v in me.vertices]); O_=SMN.copy(); e_=np.array([e.vertices[:] for e in me.edges])
        for _ in range(26): Z=SMN.copy(); np.add.at(Z,e_[:,0],SMN[e_[:,1]]); np.add.at(Z,e_[:,1],SMN[e_[:,0]]); SMN=Z/np.linalg.norm(Z,axis=1,keepdims=True)
        k_=(st(1.46,1.52,q[:,1])*.78)[:,None]; SMN=O_*(1-k_)+SMN*k_; SMN/=np.linalg.norm(SMN,axis=1,keepdims=True); nr=SMN[vi]; ao=1-(1-ao)*(1-k_[:,0]*.6)
    nr3=np.c_[nr[:,0],nr[:,2],-nr[:,1]]
    for mi,kn in enumerate(key):
        T=tri[tm==mi]
        if not len(T): continue
        cc=np.repeat(ao[:,None],3,1); cc=cc*SK[SKT.query(q)[1]] if n=='body' else cc; prim.setdefault(kn,[]).append((q[vi],nr3,uv.copy(),cc[vi],W[vi],T))
print('ao',time.time()-t0)
# ---- write
BIN=bytearray(); acc=[]; bv=[]
def put(a,typ,ct,tgt=None,mm=False,norm=False):
    while len(BIN)%4: BIN.append(0)
    bv.append({'buffer':0,'byteOffset':len(BIN),'byteLength':a.nbytes,**({'target':tgt} if tgt else {})}); BIN.extend(a.tobytes()); e={'bufferView':len(bv)-1,'componentType':ct,'count':len(a),'type':typ}
    if norm: e['normalized']=True
    if mm: e['min']=[float(x) for x in a.min(0)];e['max']=[float(x) for x in a.max(0)]
    acc.append(e); return len(acc)-1
prims=[];mats=[]
for kn,L in prim.items():
    PO=[];n0=0;T=[];acu=[[],[],[],[],[]]
    for a in L:
        for i in range(5): acu[i].append(a[i])
        T.append(a[5]+n0); n0+=len(a[0])
    A=[np.concatenate(x) for x in acu]; T=np.concatenate(T); W=A[4]; top=np.argsort(-W,1)[:,:4]; w=np.take_along_axis(W,top,1); w/=w.sum(1,keepdims=True); w8=np.round(w*255).astype(int); w8[:,0]+=255-w8.sum(1); top=np.where(w8>0,top,0)
    rec=np.concatenate([np.round(A[0]*2e4),np.round(A[1]*120),np.round(A[2]*4e3),top,w8],1).astype('i4'); _,ix,inv=np.unique(rec,axis=0,return_index=True,return_inverse=True); inv=inv.ravel(); used=np.unique(inv[T.ravel()]); re=-np.ones(len(ix),int); re[used]=np.arange(len(used)); T=re[inv[T]]; ix=ix[used]
    nm=A[1][ix]; nm=nm/np.maximum(np.linalg.norm(nm,axis=1,keepdims=True),1e-6); n8=np.c_[np.round(nm*127),np.zeros(len(nm))].astype('i1'); uv=A[2][ix].copy(); uv[:,1]=1-uv[:,1]; c=np.round(np.c_[A[3][ix],np.ones(len(ix))]*255).astype('u1')
    prims.append({'attributes':{'POSITION':put(A[0][ix].astype('<f4'),'VEC3',5126,34962,True),'NORMAL':put(n8,'VEC4' if 0 else 'VEC4',5120,34962) if 0 else put(nm.astype('<f4'),'VEC3',5126,34962),'TEXCOORD_0':put(uv.astype('<f4'),'VEC2',5126,34962),'COLOR_0':put(c,'VEC4',5121,34962,norm=True),'JOINTS_0':put(top[ix].astype('u1'),'VEC4',5121,34962),'WEIGHTS_0':put(w8[ix].astype('u1'),'VEC4',5121,34962,norm=True)},'indices':put(T.astype('<u4').ravel(),'SCALAR',5125,34963),'material':len(mats)}); mats.append({'name':kn}); print(kn,len(ix),'verts',len(T),'tris')
nodes=[];ibm=[]
Gm={b:Matrix.Translation(pos[b])@rot[b].to_4x4() for b in bones}
for b in bones:
    l=(Gm[parent[b]].inverted() if parent[b] else Matrix.Identity(4))@Gm[b]; t,r,_=l.decompose(); nodes.append({'name':b,'translation':list(t),'rotation':[r.x,r.y,r.z,r.w]}); ibm.append(np.array(Gm[b].inverted()).T.ravel())
for b in bones:
    c=[bi[x] for x in bones if parent[x]==b]
    if c: nodes[bi[b]]['children']=c
ib=put(np.array(ibm,'<f4'),'MAT4',5126); r0=len(nodes)
for i,(p,m) in enumerate(zip(prims,mats)): nodes.append({'name':'hero_'+m['name'],'mesh':i,'skin':0})
nodes.append({'name':'hero','children':[0]+list(range(r0,r0+len(prims)))})
gl={'asset':{'version':'2.0','copyright':'Body from MakeHuman data (CC0). Clothes, hair and assembly made for Wispwild.'},'scene':0,'scenes':[{'nodes':[len(nodes)-1]}],'nodes':nodes,'meshes':[{'name':m['name'],'primitives':[p]} for p,m in zip(prims,mats)],'materials':mats,'skins':[{'joints':list(range(len(bones))),'inverseBindMatrices':ib,'skeleton':0}],'accessors':acc,'bufferViews':bv,'buffers':[{'byteLength':len(BIN)}]}
js=json.dumps(gl,separators=(',',':')).encode(); js+=b' '*(-len(js)%4); BIN+=b'\0'*(-len(BIN)%4)
open(P+'out/hero.glb','wb').write(struct.pack('<4sII',b'glTF',2,28+len(js)+len(BIN))+struct.pack('<I4s',len(js),b'JSON')+js+struct.pack('<I4s',len(BIN),b'BIN\0')+BIN); print('glb',(28+len(js)+len(BIN))/1e6,'MB',time.time()-t0)
