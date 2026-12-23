# The cast, sculpted as smooth signed-distance shapes on the stock rig's bind pose (x: his left, y up, z forward).
# python sculpt.py out_dir : writes hero.glb, sable.glb (geometry with joints and weights for the rig in Mage.glb) and eyes.png
import numpy as np, json, struct, sys, os
from skimage.measure import marching_cubes
from PIL import Image, ImageDraw
A=np.array; OUT=sys.argv[1]; RIG=sys.argv[2]
L=np.linalg.norm
def st(a,b,x): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
def smin(a,b,k): h=np.clip(.5+.5*(b-a)/k,0,1); return b*(1-h)+a*h-k*h*(1-h)
def smax(a,b,k): return -smin(-a,-b,k)
def ell(P,c,r): q=P-A(c); r=A(r); k0=L(q/r,axis=1); k1=L(q/(r*r),axis=1); return k0*(k0-1)/np.maximum(k1,1e-9)
def cap(P,a,b,ra,rb): a,b=A(a,float),A(b,float); d=b-a; t=np.clip((P-a)@d/max(d@d,1e-9),0,1); return L(P-a-t[:,None]*d,axis=1)-(ra+(rb-ra)*t)
def chain(P,pts,rad,k=.03,sub=5):
    pts=A(pts,float); n=len(pts); t=np.linspace(0,n-1,(n-1)*sub+1); Q=[]; 
    for u in t:
        i=min(int(u),n-2); f=u-i; p0,p1,p2,p3=pts[max(i-1,0)],pts[i],pts[i+1],pts[min(i+2,n-1)]; Q.append(.5*(2*p1+(p2-p0)*f+(2*p0-5*p1+4*p2-p3)*f*f+(3*p1-p0-3*p2+p3)*f**3))
    R=np.interp(t,range(n),rad); d=None
    for i in range(len(Q)-1): e=cap(P,Q[i],Q[i+1],R[i],R[i+1]); d=e if d is None else np.minimum(d,e)
    return d
def box(P,c,h,r): q=np.abs(P-A(c))-A(h)+r; return L(np.maximum(q,0),axis=1)+np.minimum(q.max(1),0)-r
def rot(P,c,ax,a): # turn space about c
    Q=P-A(c); i,j=[(1,2),(2,0),(0,1)][ax]; R=Q.copy(); R[:,i]=Q[:,i]*np.cos(a)+Q[:,j]*np.sin(a); R[:,j]=-Q[:,i]*np.sin(a)+Q[:,j]*np.cos(a); return R+A(c)
def mir(P): Q=P.copy(); Q[:,0]=np.abs(Q[:,0]); return Q
# ---- rig
g=open(RIG,'rb').read(); n=struct.unpack('<I',g[12:16])[0]; J=json.loads(g[20:20+n]); JN=[J['nodes'][i]['name'] for i in J['skins'][0]['joints']]; bi={n:i for i,n in enumerate(JN)}
def W(n,**k): return n
def rigid(b): return lambda P:{b:np.ones(len(P))}
def armw(P):
    s=np.where(P[:,0]>0,1,0); x=np.abs(P[:,0]); a=st(.16,.27,x); e=st(.39,.52,x); w=st(.70,.75,x); o={'chest':1-a}
    for S,m in(('l',s),('r',1-s)): o['upperarm.'+S]=a*(1-e)*m; o['lowerarm.'+S]=a*e*(1-w)*m; o['hand.'+S]=a*e*w*m
    return o
def legw(P):
    s=np.where(P[:,0]>0,1,0); k=st(.36,.24,P[:,1]); f=st(.17,.09,P[:,1]); o={}
    for S,m in(('l',s),('r',1-s)): o['upperleg.'+S]=(1-k)*m; o['lowerleg.'+S]=k*(1-f)*m; o['foot.'+S]=f*m
    return o
def bodyw(P):
    c=st(.62,.92,P[:,1]); lo=st(.68,.34,P[:,1])*.80; l=st(-.22,.22,P[:,0]); return {'chest':c,'hips':(1-c)*(1-lo),'upperleg.l':(1-c)*lo*l,'upperleg.r':(1-c)*lo*(1-l)}
def mantw(P):
    a=st(.16,.40,np.abs(P[:,0]))*.45*st(1.2,1.0,P[:,1]); l=P[:,0]>0; return {'chest':1-a,'upperarm.l':a*l,'upperarm.r':a*~l}
def cloakw(P): c=st(.45,1.0,P[:,1]); return {'chest':c,'hips':1-c}
def beardw(P): a=st(1.22,1.02,P[:,1])*.45; return {'head':1-a,'chest':a}
def hoodw(P): a=st(1.34,1.18,P[:,1]); return {'head':1-a,'chest':a}
srgb=lambda h:(lambda c:np.where(c<=.04045,c/12.92,((c+.055)/1.055)**2.4))(A([int(h[i:i+2],16)/255 for i in(0,2,4)]))
class Man:
    def __init__(s): s.parts=[]
    def add(s,name,f,box_,mat,col,w,h=.012,g=None): s.parts.append(dict(name=name,f=f,b=box_,mat=mat,col=srgb(col) if isinstance(col,str) else col,w=w,h=h,g=g))
    def all(s,P,skip=()):
        d=np.full(len(P),9.)
        for p in s.parts:
            lo,hi=A(p['b'][0])-.02,A(p['b'][1])+.02; m=((P>lo-.3)&(P<hi+.3)).all(1)
            if m.any(): d[m]=np.minimum(d[m],p['f'](P[m]))
        return d
    def mesh(s):
        out={}; tot=0
        for p in s.parts:
            lo,hi=A(p['b'][0],float),A(p['b'][1],float); h=p['h']*1.55; n=np.ceil((hi-lo)/h).astype(int)+1; ax=[lo[i]+h*np.arange(n[i]) for i in range(3)]; X=np.stack(np.meshgrid(*ax,indexing='ij'),-1).reshape(-1,3)
            D=np.concatenate([p['f'](x) for x in np.array_split(X,max(1,len(X)//400000))]).reshape(n)
            if D.min()>0: print('EMPTY',p['name']); continue
            V,T,_,_=marching_cubes(D,0,spacing=(h,)*3); V+=lo; T=T[:,::-1] if False else T
            E=np.eye(3)*h*.5; G=lambda V,e:np.stack([p['f'](V+E[i]*e)-p['f'](V-E[i]*e) for i in range(3)],1)/(h*e)
            for _ in range(2): g=G(V,1); V=V-p['f'](V)[:,None]*g/np.maximum((g*g).sum(1),.2)[:,None]
            N=G(V,1.6); N/=np.maximum(L(N,axis=1),1e-6)[:,None]
            fn=np.cross(V[T[:,1]]-V[T[:,0]],V[T[:,2]]-V[T[:,0]])
            if (fn*N[T[:,0]]).sum()<0: T=T[:,::-1]
            ao=np.ones(len(V))
            for d,w in((.025,.9),(.06,.75),(.13,.55),(.24,.35)): ao-=w*np.clip(1-s.all(V+N*d)/d,0,1.2)*.30
            ao=np.clip(ao,.18,1); C=p['col'] if not callable(p['col']) else p['col'](V,N); C=np.broadcast_to(C,V.shape)
            sh=ao[:,None]**A([.85,1.0,1.12]) if p['mat']!='skin' else ao[:,None]**A([.45,1.0,1.1]); C=C*sh*(.94+.06*N[:,1:2])
            w=p['w'](V); ks=list(w); M=np.stack([np.broadcast_to(w[k],len(V)) for k in ks],1); o=np.argsort(-M,1)[:,:4]; ww=np.take_along_axis(M,o,1); ww/=ww.sum(1,keepdims=True); jj=A([bi[k] for k in ks])[o]
            if o.shape[1]<4: z=4-o.shape[1]; ww=np.pad(ww,((0,0),(0,z))); jj=np.pad(jj,((0,0),(0,z)))
            out.setdefault(p['mat'],[]).append((V,N,C,ww,jj,T,np.zeros((len(V),2)))); tot+=len(T)
        s.out=out; print('tris',tot)
    def decal(s,f,c,hw,hh,uv,w='head',n=22,off=.004,tilt=0):
        # a patch laid over the face from the front
        u,v=np.meshgrid(np.linspace(-1,1,n),np.linspace(-1,1,n)); u,v=u.ravel(),v.ravel(); x=c[0]+hw*u*np.cos(tilt)-hh*v*np.sin(tilt); y=c[1]+hh*v*np.cos(tilt)+hw*u*np.sin(tilt); z=np.full(len(x),.75); P=np.stack([x,y,z],1)
        for _ in range(60): P[:,2]-=np.clip(f(P),-.05,.05)*.8
        e=1e-3; N=np.stack([f(P+A(d)*e)-f(P-A(d)*e) for d in((1,0,0),(0,1,0),(0,0,1))],1); N/=L(N,axis=1)[:,None]; P=P+N*off
        i=np.arange(n*n).reshape(n,n); a,b,cc,d=i[:-1,:-1].ravel(),i[:-1,1:].ravel(),i[1:,1:].ravel(),i[1:,:-1].ravel(); T=np.r_[np.c_[a,b,cc],np.c_[a,cc,d]]
        U=np.c_[uv[0]+(u*.5+.5)*(uv[2]-uv[0]),uv[3]+(v*.5+.5)*(uv[1]-uv[3])]
        s.out.setdefault('eye',[]).append((P,N,np.ones((len(P),3)),np.tile([1.,0,0,0],(len(P),1)),np.tile([bi[w],0,0,0],(len(P),1)),T,U))
    def save(s,f):
        B=bytearray(); acc=[];bv=[];pr=[];mt=[]
        def put(a,ty,ct,norm=False,mm=False):
            while len(B)%4: B.append(0)
            bv.append(dict(buffer=0,byteOffset=len(B),byteLength=a.nbytes)); B.extend(a.tobytes()); e=dict(bufferView=len(bv)-1,componentType=ct,count=len(a),type=ty)
            if norm: e['normalized']=True
            if mm: e['min']=a.min(0).tolist(); e['max']=a.max(0).tolist()
            acc.append(e); return len(acc)-1
        for k,Ls in s.out.items():
            o=0; T=[]
            for x in Ls: T.append(x[5]+o); o+=len(x[0])
            V,N,C,w,j,_,U=[np.concatenate([x[i] for x in Ls]) for i in range(7)]; T=np.concatenate(T); w8=np.round(w*255).astype(int); w8[:,0]+=255-w8.sum(1)
            pr.append(dict(attributes=dict(POSITION=put(V.astype('<f4'),'VEC3',5126,mm=True),NORMAL=put(N.astype('<f4'),'VEC3',5126),TEXCOORD_0=put(U.astype('<f4'),'VEC2',5126),COLOR_0=put((np.clip(np.c_[C,np.ones(len(C))],0,1)*65535).round().astype('<u2'),'VEC4',5123,True),JOINTS_0=put(j.astype('u1'),'VEC4',5121),WEIGHTS_0=put(w8.astype('u1'),'VEC4',5121,True)),indices=put(T.astype('<u4').ravel(),'SCALAR',5125),material=len(mt))); mt.append(dict(name=k))
        G=dict(asset=dict(version='2.0',copyright='Made for Wispwild'),scene=0,scenes=[dict(nodes=list(range(len(pr))))],nodes=[dict(name=m['name'],mesh=i) for i,m in enumerate(mt)],meshes=[dict(primitives=[p]) for p in pr],materials=mt,accessors=acc,bufferViews=bv,buffers=[dict(byteLength=len(B))])
        B+=b'\0'*(-len(B)%4); G['buffers'][0]['byteLength']=len(B); js=json.dumps(G,separators=(',',':')).encode(); js+=b' '*(-len(js)%4); open(f,'wb').write(struct.pack('<4sII',b'glTF',2,28+len(js)+len(B))+struct.pack('<I4s',len(js),b'JSON')+js+struct.pack('<I4s',len(B),b'BIN\0')+B); print(f,round(len(B)/1e6,1),'MB')

def build(c):
    m=Man(); old=c['old']; gold='d9a441'; HEM=c['hem']; cl,cl2=c['cloth'],c['robe']
    # ---- body
    ys=[HEM-.1,HEM,.5,.68,.84,1.0,1.12,1.22]; R=[c['skirt']+.03,c['skirt'],.375*c['fat'],.335*c['fat'],.345*c['fat'],.30,.22,.13]
    def robe(P):
        th=np.arctan2(P[:,0],P[:,2]); r=np.hypot(P[:,0],P[:,2]*1.10); fo=st(.62,HEM,P[:,1]); q=np.interp(P[:,1],ys,R)+fo*(.018*np.cos(th*9+.6)+.010*np.cos(th*5+1.3))+.03*c['fat']*np.exp(-((P[:,1]-.80)/.12)**2)*np.clip(np.cos(th),0,1)
        return smax((r-q)*.86,HEM+.012*np.cos(th*4)-P[:,1],.03)
    B=((-.6,HEM-.1,-.56),(.6,1.3,.56))
    m.add('robe',robe,B,'cloth',cl2,bodyw)
    m.add('hem',lambda P:smax(robe(P)-.010,np.abs(P[:,1]-HEM-.055)-.024,.012),((-.6,HEM-.1,-.56),(.6,HEM+.15,.56)),'metal',gold,bodyw)
    m.add('placket',lambda P:smax(smax(robe(P)-.012,np.abs(P[:,0])-.020,.012),-P[:,2],.01),((-.08,HEM-.05,0),(.08,1.2,.6)),'metal',gold,bodyw)
    m.add('belt',lambda P:smax(robe(P)-.030,np.abs(P[:,1]-.665)-.052,.022),((-.5,.58,-.5),(.5,.75,.5)),'leather','6b3f22',bodyw)
    zf=.335*c['fat']/1.10+.055
    def buckle(P): q=P.copy(); d=box(q,(0,.665,zf),(.088,.078,.022),.02); return smax(d,-box(q,(0,.665,zf),(.050,.040,.08),.012),.012)
    m.add('buckle',buckle,((-.14,.55,zf-.1),(.14,.78,zf+.1)),'metal',gold,bodyw,.008)
    # pouch and book
    pc=(.315,.585,.17)
    pq=lambda P:rot(P,pc,1,-.95)
    m.add('pouch',lambda P:smin(box(pq(P),pc,(.085,.075,.055),.045),ell(pq(P),(pc[0],pc[1]-.03,pc[2]+.02),(.08,.05,.06)),.03),((.12,.42,-.02),(.52,.75,.38)),'leather','9c6233',bodyw,.010)
    m.add('flap',lambda P:smax(box(pq(P),(pc[0],pc[1]+.045,pc[2]+.008),(.095,.05,.066),.04),0*P[:,0]-9,.01),((.12,.42,-.02),(.52,.75,.38)),'leather','7b4826',bodyw,.010)
    m.add('stud',lambda P:ell(pq(P),(pc[0],pc[1]+.02,pc[2]+.075),(.02,.02,.014)),((.12,.42,-.02),(.52,.75,.42)),'metal',gold,bodyw,.007)
    if not old:
        bc=(-.33,.56,.12); bq=lambda P:rot(rot(P,bc,1,1.15),bc,2,.12)
        m.add('book',lambda P:box(bq(P),bc,(.085,.115,.042),.014),((-.55,.36,-.1),(-.12,.76,.36)),'leather','8c2f2a',bodyw,.009)
        m.add('pages',lambda P:box(bq(P),(bc[0]+.008,bc[1],bc[2]),(.084,.105,.030),.006),((-.55,.36,-.1),(-.12,.76,.36)),'cloth','f0e2bf',bodyw,.009)
        m.add('bookg',lambda P:np.minimum(ell(bq(P),(bc[0],bc[1],bc[2]+.040),(.034,.034,.012)),smax(box(bq(P),bc,(.089,.119,.046),.014),.05-np.abs(bq(P)[:,0]-bc[0])-np.abs(bq(P)[:,1]-bc[1])*.0+.028,.004)*0+9),((-.55,.36,-.1),(-.12,.76,.36)),'metal',gold,bodyw,.007)
    # ---- legs and boots
    if HEM>.2:
        m.add('legs',lambda P:cap(mir(P),(.165,.55,0),(.168,.26,0),.125,.108),((-.34,.2,-.2),(.34,.6,.2)),'cloth','6a4a33',legw)
    def boot(P):
        Q=mir(P); s=cap(Q,(.170,.30,-.005),(.170,.13,.0),.112,.100); f=smin(ell(Q,(.176,.085,.155),(.118,.105,.150)),ell(Q,(.172,.08,-.01),(.100,.095,.115)),.08); return smax(smin(s,f,.06),.004-P[:,1],.02)
    m.add('boot',boot,((-.36,-.02,-.2),(.36,.46,.38)),'leather','8a5530',legw,.011)
    m.add('sole',lambda P:smax(boot(P)-.014,np.abs(P[:,1]-.012)-.016,.008),((-.36,-.03,-.2),(.36,.08,.38)),'leather','3f2616',legw,.010)
    m.add('cuff',lambda P:smax(np.abs(np.hypot(mir(P)[:,0]-.170,P[:,2]+.005)-.128+.10*(P[:,1]-.32)*-1)-.024,np.abs(P[:,1]-.325)-.050,.035),((-.36,.22,-.2),(.36,.42,.2)),'leather','b07a46',legw,.010)
    # ---- arms: wide sleeves over a cream shirt, soft gloves
    def slv(P): Q=mir(P); x=Q[:,0]; r=np.hypot(P[:,1]-1.107+.012,P[:,2]); th=np.arctan2(P[:,2],P[:,1]-1.1); q=np.interp(x,[.12,.24,.40,.55,.665],[.125,.128,.122,.140,.172])+.006*np.sin(x*52+th)*st(.3,.45,x)*st(.6,.5,x); return smax((r-q)*.93,np.abs(x-.39)-.275,.03)
    m.add('sleeve',lambda P:smax(slv(P),-smax(slv(P)+.028,.56-np.abs(P[:,0]),.01),.012),((-.72,.9,-.22),(.72,1.32,.22)),'cloth',cl2,armw,.011)
    m.add('sleeveband',lambda P:smax(np.abs(slv(P)+.010)-.022,np.abs(np.abs(P[:,0])-.638)-.022,.012),((-.72,.9,-.22),(.72,1.32,.22)),'metal',gold,armw,.010)
    m.add('shirt',lambda P:cap(mir(P),(.5,1.107,0),(.715,1.107,0),.088,.078),((-.84,.98,-.12),(.84,1.24,.12)),'cloth','ecdcb8',armw,.011)
    def hand(P):
        Q=mir(P); d=smin(ell(Q,(.805,1.105,.002),(.092,.062,.084)),cap(Q,(.72,1.107,0),(.76,1.107,0),.070,.074),.04)
        for i in range(4): z=.060-.040*i; d=smin(d,chain(Q,[(.86,1.125,z),(.925,1.115,z),(.935,1.062,z),(.895,1.040,z)],[.030,.031,.030,.026],sub=3),.016)
        return smin(d,chain(Q,[(.79,1.10,.06),(.835,1.075,.105),(.88,1.05,.085)],[.034,.033,.029],sub=3),.02)
    m.add('glove',hand,((-1.0,.96,-.16),(1.0,1.22,.18)),'leather',c['glove'],armw,.009)
    m.add('glovecuff',lambda P:smax(np.abs(np.hypot(P[:,1]-1.107,P[:,2])-.092)-.018,np.abs(np.abs(P[:,0])-.735)-.026,.02),((-.8,.96,-.14),(.8,1.24,.14)),'leather','b07a46',armw,.009)
    # ---- mantle and cloak
    def man(P): th=np.arctan2(P[:,0],P[:,2]); r=np.hypot(P[:,0]*.86,P[:,2]*1.05); y=P[:,1]; q=np.interp(y,[.86,.95,1.06,1.15,1.22,1.3],[.415,.392,.345,.275,.215,.19])+.014*np.cos(th*7)*st(1.15,.9,y); return smax((r-q)*.80,.905+.018*np.cos(th*3)-y,.03)
    mb=((-.62,.82,-.52),(.62,1.36,.52)); mans=lambda P:smax(smax(man(P),-(man(P)+.035),.015),P[:,1]-1.29,.02)
    m.add('mantle',mans,mb,'cloth',cl,mantw)
    m.add('mantleband',lambda P:smax(man(P)-.009,np.abs(P[:,1]-.952-.018*np.cos(np.arctan2(P[:,0],P[:,2])*3))-.020,.012),mb,'metal',gold,mantw)
    CB=c['cloakhem']
    def cloak(P): th=np.arctan2(P[:,0],-P[:,2]); r=np.hypot(P[:,0],P[:,2]*1.0); y=P[:,1]; q=np.interp(y,[.1,.4,.8,1.1,1.2],[.60,.51,.385,.25,.16])+.030*np.cos(th*8+.5)*st(1.05,.4,y)+.02*np.cos(th*3)*st(.85,.4,y); return smax(smax(np.abs(r-q)*.8-.013,(np.abs(th)-1.25)*.4,.02),CB+.02*np.cos(th*2)-y,.02)
    cb=((-.7,CB-.06,-.74),(.7,1.24,.22)); m.add('cloak',lambda P:smax(cloak(P),P[:,1]-1.16,.02),cb,'cloth',cl,cloakw,.013)
    m.add('cloakband',lambda P:smax(cloak(P)-.007,np.abs(P[:,1]-CB-.065)-.022,.010),((-.7,CB-.06,-.74),(.7,CB+.16,.22)),'metal',gold,cloakw,.012)
    # ---- head
    def face(P):
        Q=mir(P); d=ell(P,(0,1.60,.02),(.375,.365,.345)); d=smin(d,ell(Q,(.170,1.505,.215),(.135,.105,.125)),.08); d=smin(d,ell(P,(0,1.42,.12),(.22,.15,.20)),.08); d=smin(d,ell(P,(0,1.745,.21),(.25,.075,.13)),.07) # cheeks, chin, brow
        for x in(.137,): d=smax(d,-ell(Q,(x,1.640,.445),(.085,.095,.085)),.06)
        return d
    def nose(P): d=smin(ell(P,(0,1.550,.425),c['nose']),cap(P,(0,1.68,.33),(0,1.58,.385),.032,.050),.05); return smin(d,ell(mir(P),(c['nose'][0]*.74,1.535,.385),(.040,.036,.040)),.03)
    fn=lambda P:smin(face(P),nose(P),.035)
    base,bl=srgb(c['skin']),srgb(c['blush'])
    def skc(V,N): k=np.exp(-(((np.abs(V[:,0])-.225)/.085)**2+((V[:,1]-1.525)/.065)**2))*.75+np.exp(-(L((V-A([0,1.545,.47]))/A([.09,.07,.09]),axis=1))**2)*.65; k=np.clip(k,0,.9)[:,None]*(V[:,2:3]>0); return base*(1-k)+bl*k
    m.add('face',fn,((-.44,1.2,-.36),(.44,2.0,.56)),'skin',skc,rigid('head'),.010)
    # ---- hair, brows, moustache, beard: soft chunky locks
    hc=srgb(c['hair']); hi=srgb(c['hair2'])
    def hcol(V,N): k=np.clip(.35+.55*N[:,1]+.30*np.sin(V[:,0]*38+V[:,1]*9)*.5,0,1)[:,None]; return hc*(1-k)+hi*k
    def brow(P):
        d=9+0*P[:,0]
        for s,up in((1,c['browup']),(-1,0)):
            d=np.minimum(d,chain(P,[(s*.062,1.800+up,.352),(s*.130,1.826+up,.335),(s*.205,1.808+up*.8,.290),(s*.262,1.752+up*.5,.232)],[.024,.031,.026,.009],sub=8))
        return d
    m.add('brow',brow,((-.34,1.66,.12),(.34,1.92,.46)),'hair',hcol,rigid('head'),.008)
    def mous(P):
        Q=mir(P); e=c['curl']; d=chain(Q,[(.016,1.480,.420),(.075,1.462,.420),(.145,1.452+e*.1,.380),(.205,1.474+e*.6,.328),(.236,1.510+e,.300)],[.034,.045,.037,.021,.007],sub=9); return smin(d,chain(Q,[(.045,1.455,.412),(.115,1.432,.392),(.175,1.425,.352)],[.028,.028,.007],sub=8),.018)
    m.add('moustache',mous,((-.36,1.30,.2),(.36,1.62,.52)),'hair',hcol,rigid('head'),.008)
    by=c['beard'] # how far down it reaches
    def lockset():
        o=[]
        for i,(x,l,z,r) in enumerate([(0,1.,.36,.085),(.085,.92,.35,.080),(-.085,.95,.35,.080),(.165,.76,.30,.078),(-.165,.78,.30,.078),(.24,.52,.215,.070),(-.24,.55,.215,.070),(.045,.80,.40,.060),(-.05,.72,.40,.058),(.12,.62,.375,.056),(-.125,.60,.375,.056)]):
            y1=1.36-(1.36-by)*l; sw=.030*np.sin(i*2.1); o.append(([(x*.95,1.40,z*.80),(x*1.05,1.30,z*1.0),(x*1.0+sw*.6,(1.30+y1)/2,z*1.02),(x*.72+sw,y1,z*.93)],[r*.9,r*1.05,r*.86,.008]))
        for s in(1,-1): o+=[([(s*.300,1.66,.17),(s*.300,1.52,.200),(s*.275,1.36,.215),(s*.215,1.22,.22)],[.030,.046,.062,.010]),([(s*.25,1.44,.26),(s*.235,1.36,.28),(s*.185,1.21,.29)],[.045,.058,.008])]
        return o
    LK=lockset()
    def beard(P):
        d=ell(P,(0,1.335,.175),(.275,.130,.185))
        for p,r in LK: d=smin(d,chain(P,p,r,sub=9),.022)
        return smax(d,-ell(P,(0,1.418,.455),(.100,.044,.075)),.02)
    m.add('beard',beard,((-.46,by-.06,-.05),(.46,1.72,.54)),'hair',hcol,beardw,.010)
    m.add('lip',lambda P:chain(mir(P),[(0,1.378,.398),(.045,1.386,.392),(.082,1.408,.374)],[.021,.018,.008],sub=8),((-.12,1.33,.3),(.12,1.45,.46)),'skin','b8604e',rigid('head'),.006)
    m.add('mouth',lambda P:ell(P,(0,1.415,.345),(.10,.05,.06)),((-.13,1.34,.25),(.13,1.49,.44)),'skin','4a1a18',rigid('head'),.008)
    HL=[([(-.12,1.955,.14),(-.03,1.950,.262),(.075,1.915,.325),(.150,1.850,.330),(.175,1.800,.318)],[.05,.060,.052,.030,.006]),([(-.05,1.955,.14),(-.125,1.925,.262),(-.190,1.865,.285),(-.232,1.800,.262)],[.05,.056,.044,.006]),([(.12,1.945,.14),(.205,1.895,.232),(.262,1.825,.238),(.285,1.750,.215)],[.05,.054,.042,.006]),([(-.06,1.955,.18),(-.045,1.930,.300),(-.010,1.880,.350),(-.030,1.835,.352)],[.04,.046,.034,.005]),([(.30,1.86,.05),(.325,1.74,.13),(.315,1.62,.17)],[.05,.045,.03]),([(-.30,1.86,.05),(-.325,1.74,.13),(-.315,1.62,.17)],[.05,.045,.03])]
    if c['fringe']:
        def hair(P):
            d=ell(P,(0,1.68,-.02),(.385,.33,.33))
            for p,r in HL: d=smin(d,chain(P,p,r,sub=9),.018)
            return d
        m.add('hair',hair,((-.46,1.3,-.4),(.46,2.08,.48)),'hair',hcol,rigid('head'),.011)
    # ---- the hood, with a tip that flops
    T=c['tip']; TR=c['tipr']
    def h0(P): Q=P.copy(); d=ell(Q,(0,1.655,-.055),(.490,.500,.480)); d=smin(d,chain(P,T,TR,sub=6),.16); d=smin(d,ell(P,(0,1.30,-.05),(.33,.17,.29)),.10); th=np.arctan2(P[:,0],P[:,1]-1.6); return d-.007*np.sin(P[:,2]*26+th*2)*st(.05,-.25,P[:,2])
    cut=lambda P:smin(ell(P,(0,1.61,.60),(.375,.450,.62)),ell(P,(0,1.36,.60),(.30,.30,.60)),.1)
    hb=((-.62,1.08,-.98),(.62,2.52,.54))
    m.add('hood',lambda P:smax(smax(h0(P),-(h0(P)+.045),.015),-cut(P),.02),hb,'cloth',cl,hoodw,.014)
    m.add('hoodrim',lambda P:np.hypot(h0(P)+.020,cut(P)*.95)-.033,((-.62,1.05,-.1),(.62,2.2,.56)),'metal',gold,hoodw,.011)
    m.mesh(); m.face=fn
    e=c['eye']; y=1.642
    m.decal(fn,(.140,y),e[0],e[1],(.25,0,.5,.5) if not old else (.25,.5,.5,1)); m.decal(fn,(-.140,y),e[0],e[1],(.25,0,0,.5) if not old else (.25,.5,0,1))
    return m
def eyes():
    S=2048; im=Image.new('RGBA',(S,S),(60,30,20,0)); 
    def one(old):
        K=1024; rx,ry=(330,372) if not old else (330,290); cy=540; w=Image.new('RGBA',(K,K),(0,0,0,0)); d=ImageDraw.Draw(w); E=lambda d,x,y,a,b,c:d.ellipse((x-a,y-b,x+a,y+b),fill=c)
        E(d,512,cy,rx,ry,(255,252,246,255)); iy=cy-(52 if not old else 20); E(d,522,iy,252,312,(58,34,18,255)); E(d,522,iy+4,226,284,(118,78,30,255))
        for i in range(60): t=i/59; E(d,532,iy+46+t*70,190*(1-t*.6),205*(1-t*.62),(int(118+t*96),int(78+t*92),int(30+t*42),255))
        E(d,532,iy-10,116,160,(28,15,10,255)); E(d,604,iy-130,80,96,(255,255,255,255)); E(d,456,iy+135,38,46,(255,246,222,235))
        sh=Image.new('RGBA',(K,K),(90,60,74,0)); a=np.zeros((K,K),'u1'); yy=np.arange(K)[:,None]; a[:]=np.clip(120*(1-(yy-(cy-ry))/(ry*.55)),0,120).astype('u1'); sh.putalpha(Image.fromarray(a)); w=Image.alpha_composite(w,sh)
        lid=Image.new('L',(K,K),0); ImageDraw.Draw(lid).ellipse((512-rx,cy-ry,512+rx,cy+ry),fill=255); ImageDraw.Draw(lid).ellipse((512-640,cy-ry-760,512+640,cy-ry+(74 if not old else 50)),fill=0); ImageDraw.Draw(lid).ellipse((512-560,cy+ry-(44 if not old else 80),512+560,cy+ry+700),fill=0); o=Image.new('RGBA',(K,K),(48,24,16,0)); o.paste(w,(0,0),lid); d=ImageDraw.Draw(o)
        m=np.asarray(lid)>127; xs=np.where(m.any(0))[0]; X0,X1=xs[0],xs[-1]
        for x in np.linspace(X0,X1,300):
            c=np.where(m[:,int(x)])[0]
            if not len(c): continue
            k=(x-X0)/(X1-X0); b=12+24*np.sin(k*3.14159)**.7; E(d,x,c[0],b,b,(50,25,17,255)); E(d,x,c[-1],6,6,(150,92,70,200))
        if old:
            for k in(0,1):
                for t in np.linspace(0,1,40): E(d,512+rx+26+t*92,cy+30+k*62+t*(k*62-24),7*(1-t)+2,7*(1-t)+2,(150,86,64,210))
        return o.resize((512,1024),Image.LANCZOS)
    # his left eye (u 0.25-0.5, mirrored by the uv), his right (0-0.25)
    for r,o in((0,False),(1,True)):
        e=one(o); im.paste(e,(0,r*1024)); f=one(o)
        im.paste(f,(512,r*1024))
    im.save(OUT+'/eyes.png')
HERO=dict(old=False,hem=.335,skirt=.455,fat=1.06,cloth='14386a',robe='2c62a6',glove='8f5a30',cloakhem=.22,nose=(.076,.068,.072),skin='f2bd94',blush='e8806a',hair='54260f',hair2='94501f',browup=.020,curl=.045,beard=1.13,fringe=True,eye=(.098,.128),tip=[(0,1.90,-.18),(.05,2.05,-.40),(.17,2.06,-.60),(.30,1.93,-.70),(.36,1.78,-.71)],tipr=[.27,.185,.115,.070,.050])
SABLE=dict(HERO,old=True,hem=.09,skirt=.50,fat=.94,cloth='2f6b46',robe='b48a4c',glove='6f4a30',cloakhem=.12,nose=(.098,.092,.105),skin='eab18a',hair='c9c3b8',hair2='fbf7ec',browup=0,curl=-.03,beard=.70,fringe=False,eye=(.088,.112),tip=[(0,1.95,-.18),(0,2.03,-.32),(0,1.98,-.46)],tipr=[.26,.17,.08])
if __name__=='__main__':
    os.makedirs(OUT,exist_ok=True); w=sys.argv[3]
    if w=='eyes': eyes()
    else: m=build(HERO if w=='hero' else SABLE); m.save(OUT+f'/{w}.glb')
