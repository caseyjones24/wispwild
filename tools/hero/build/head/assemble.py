import sys,time,struct,json; sys.path.insert(0,'.')
from garments import *
import hair as HR
from scipy.spatial import cKDTree
P='/tmp/claude-0/s/248805964068/scratchpad/np/'; t0=time.time()
h=posed(); bpy.ops.wm.open_mainfile(filepath=P+'s4.blend'); D=bpy.data.objects; body=D['body']; print('bodyverts',len(body.data.vertices))
if len(body.data.vertices)==13380:
    for i,v in enumerate(body.data.vertices): v.co=b3(h.v[i])
    body.data.update()
def pr(f,nm):
    m,Q,p=h.proxy(f); o,_=mesh(nm,Q,p['faceSizes'],p['faceVerts'],p['faceUVs'],p['uvs']); return o
for n_,it in (('cowl',7),('cloak',2),('shirt',1),('tunic',2)):
    m_=D[n_].modifiers.new('s','SMOOTH'); m_.iterations=it; m_.factor=.5; apply_mod(D[n_],m_)
J={n:(b3(p),b3(q)) for n,(p,q) in h.J.items()}
from head import load; HD=load(J); hood=HD['hood']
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
    if n=='hood': W=rigid(m,{'head':1}); a=st(1.62,1.50,q[:,1])*.75; W[:,bi['head']]=1-a; W[:,bi['chest']]=a; return W
    if n in('hair','haircap','eyes','brow','lash'): return rigid(m,{'head':1})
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
o0=pos['handslot.r']; toz=lambda v:Vector((v.x,-v.z,v.y)); O=toz(o0); Y=toz(rot['handslot.r']@Vector((0,1,0))).normalized(); X=Y.orthogonal().normalized(); Zz=X.cross(Y)
def tube(nm,pts,rad,k=14,bump=0,uvs=1):
    R=[]; P_=[Vector(p) for p in pts]; u=(P_[1]-P_[0]).orthogonal().normalized()
    for i,p in enumerate(P_):
        t=(P_[min(i+1,len(P_)-1)]-P_[max(0,i-1)]).normalized(); u=(u-t*u.dot(t)).normalized(); w=t.cross(u); r=rad(i/(len(P_)-1)); R.append([p+(u*math.cos(a)+w*math.sin(a))*max(1e-4,r*(1+bump*(math.sin(a*3+i*.31)*.5+math.sin(a*2-i*.17)*.5))) for a in [6.28318*j/k for j in range(k)]])
    return grid(nm,R,True)
at=lambda y,x=0,z=0:O+Y*y+X*x+Zz*z
wob=lambda y:(.007*math.sin(y*5.1+1)+.004*math.sin(y*12.3),.006*math.sin(y*4.3)+.004*math.sin(y*10.1+2))
tube('T_shaft',[at(y,*[c*st(.0,.22,abs(y)) for c in wob(y)]) for y in np.linspace(-.96,.70,96)],lambda v:.0125+.0035*v+.0022*abs(math.sin(v*17))**6+.004*st(.92,1,v),16,.10)
top=.70; wx,wz=wob(top)
for k_ in range(3):
    a0=6.28318*k_/3; pts=[]
    for i in range(34):
        v=i/33; r=.010+.058*math.sin(min(1,v*1.18)*2.75)**.9 if v*1.18*2.75<3.14 else .010; a=a0+v*1.5; pts.append(at(top-.03+.235*v,wx+math.cos(a)*r,wz+math.sin(a)*r))
    tube(f'T_claw{k_}',pts,lambda v:.0125*(1-v)**.75+.0028,10,.12)
for y,r in ((.64,.021),(.675,.023),(.115,.0175),(-.115,.0168),(-.935,.0165),(-.96,.0150)):
    w_=wob(y); q=.0 if abs(y)<.2 else 1; tube(f'G_fer{y}',[at(y+d,w_[0]*q,w_[1]*q) for d in np.linspace(-.007,.007,7)],lambda v:r*(.80+.20*math.sin(v*3.14)),20)
tube('L1_wrap',[at(y) for y in np.linspace(-.105,.105,64)],lambda v:.0162+.0011*abs(math.sin(v*3.14159*13)),16)
c_=at(top+.105,wx,wz); V=[c_+Y*.062,c_-Y*.062]; F=[]
for yy,rr in ((.022,.030),(-.026,.027)): V+=[c_+Y*yy+(X*math.cos(6.28318*j/6)+Zz*math.sin(6.28318*j/6))*rr for j in range(6)]
for j in range(6): n_=(j+1)%6; F+=[(0,2+j,2+n_),(2+j,8+j,8+n_,2+n_),(1,8+n_,8+j)]
me=bpy.data.meshes.new('X_crystal'); me.from_pydata([tuple(v) for v in V],[],F); me.uv_layers.new(name='UVMap'); q=bpy.data.objects.new('X_crystal',me); SC().collection.objects.link(q)
bm=bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(me); bm.free()
# a brooch that holds the hood shut, with a stone that takes the wisp's colour
Tc=tree(D['cowl']); print('cowl',min(v.co.z for v in D['cowl'].data.vertices),max(v.co.z for v in D['cowl'].data.vertices)); bc=next(q[0] for z in (1.40,1.41,1.42,1.39,1.43,1.44,1.45) for q in [Tc.ray_cast(Vector((0,-.6,z)),Vector((0,1,0)),1)] if q[0] and q[0].y<0); bn=Vector((0,-1,.12)).normalized(); print('brooch',bc)
for r,t in ((.024,.0036),(.0165,.0022)): 
    s_=Vector((1,0,0)); u_=bn.cross(s_); ring=[bc+bn*.006+(s_*math.cos(a)+u_*math.sin(a))*r for a in [6.28318*j/40 for j in range(41)]]; tube(f'G_bro{r}',ring,lambda v:t,8)
R=[[bc+bn*(.004+.012*math.sin(b))+(s_*math.cos(a)+u_*math.sin(a))*.0145*math.cos(b) for a in [6.28318*j/20 for j in range(20)]] for b in (0,.3,.6,.95,1.3,1.55)]; grid('X_gem',R,True)
# ---- which body is still seen
bw=near(np.array([yu(v.co) for v in body.data.vertices]),2); hd=bw[:,bi['wrist.l']]+bw[:,bi['wrist.r']]+bw[:,bi['hand.l']]+bw[:,bi['hand.r']]
bm=bmesh.new(); bm.from_mesh(body.data); bm.verts.ensure_lookup_table()
z=[v.co.z for v in bm.verts]; keep=[hd[v.index]>.25 for v in bm.verts]; bmesh.ops.delete(bm,geom=[f for f in bm.faces if not all(keep[v.index] for v in f.verts)],context='FACES'); full=tree(body); bm.to_mesh(body.data); bm.free()
# ---- cloth turned under at its edges, so nothing is paper thin
def hem(o,rows,cols,closed): pass
for n in('cloak','cowl','skirt','tunic'):
    o=D[n]; 
# finish
import facelib; SK=facelib.skincol(h,facelib.PAL['hero']); SKT=cKDTree(bp)
MAT={'body':'skin','eyes':'eye','brow':'brow','lash':'lash','hair':'hair','haircap':'scalp','trousers':'trousers','shirt':'linen','tunic':'tunic','skirt':'tunic','cloak':'cloak','cowl':'cowl','hood':'cowl'}
obs=[o for o in D if o.type=='MESH' and o.name!='X_crystal']; occ=tree(*[o for o in obs if o.name not in('hair','lash','brow','body')]); 
import random; rnd=random.Random(3); DIR=[]
for i in range(40):
    zc=1-(i+.5)/40; a=i*2.39996; r=math.sqrt(1-zc*zc); DIR.append(Vector((math.cos(a)*r,math.sin(a)*r,zc)))
prim={}; tot=0
TRIM={'cloak':(nR,nC,False),'skirt':(34,110,False),'cowl':(26,90,True),'hood':(30,72,False)}
for o in obs:
    me=o.data; n=o.name; q=np.array([yu(v.co) for v in me.vertices]); W=cloakw() if n=='cloak' else weights(o,q)
    me.calc_loop_triangles(); L=len(me.loops); vi=np.empty(L,int); me.loops.foreach_get('vertex_index',vi); uv=np.empty(L*2,'f4'); me.uv_layers.active.data.foreach_get('uv',uv); uv=uv.reshape(-1,2)
    nr=np.array([me.corner_normals[i].vector for i in range(L)]); 
    # how closed in each point is: darkens folds, under straps, inside the hood
    vn=[v.normal for v in me.vertices]; ao=np.ones(len(q))
    if n not in('eyes','lash','brow','hair'):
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
    elif n=='hair':
        c=Vector((0,-.01,1.63)); dd=np.linalg.norm((q-np.array(yu(c)))*[1,1,.9],axis=1); lo=np.percentile(dd,5);hi=np.percentile(dd,95); ao=np.clip((dd-lo)/(hi-lo),0,1)*.62+.38
    mats=np.full(len(me.polygons),0); key=[MAT.get(n) or {'L1':'leather_dark','L2':'leather','G_':'metal','T_':'wood','X_':'crystal'}[n[:2]]]
    if n in TRIM:   # a woven border along the hem
        rN,cN,cl=TRIM[n]; per=cN if cl else cN-1; key.append('trim'); w=3 if n=='cloak' else 3 if n=='skirt' else 2; 
        for p in me.polygons:
            r,c=divmod(p.index,per); up=False
            if n=='hood':
                if r<2:
                    mats[p.index]=1
                    for li,(dc,dr) in zip(p.loop_indices,((0,0),(1,0),(1,1),(0,1))): uv[li]=(uv[li][0],(r+dr)/2)
            elif r>=rN-1-w: 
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
for kn,q,nr3,uv,c,T in HD['parts']: prim.setdefault(kn,[]).append((q,nr3,uv,c,rigid(len(q),{'head':1} if kn!='neck' else {'head':1}),T))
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
gl={'asset':{'version':'2.0','copyright':'Body from MakeHuman data (CC0). Head and hair from VRoid Project HairSample_Male (CC0). Clothes and assembly made for Wispwild.'},'scene':0,'scenes':[{'nodes':[len(nodes)-1]}],'nodes':nodes,'meshes':[{'name':m['name'],'primitives':[p]} for p,m in zip(prims,mats)],'materials':mats,'skins':[{'joints':list(range(len(bones))),'inverseBindMatrices':ib,'skeleton':0}],'accessors':acc,'bufferViews':bv,'buffers':[{'byteLength':len(BIN)}]}
js=json.dumps(gl,separators=(',',':')).encode(); js+=b' '*(-len(js)%4); BIN+=b'\0'*(-len(BIN)%4)
open(P+'out/hero.glb','wb').write(struct.pack('<4sII',b'glTF',2,28+len(js)+len(BIN))+struct.pack('<I4s',len(js),b'JSON')+js+struct.pack('<I4s',len(BIN),b'BIN\0')+BIN); print('glb',(28+len(js)+len(BIN))/1e6,'MB',time.time()-t0)
