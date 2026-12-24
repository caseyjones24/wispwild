# The cast: every friendly character, sculpted as smooth signed-distance shapes on the stock rig's bind pose (x: his left, y up, z forward).
# python sculpt.py Mage.glb cast.bin : writes the wardrobe src/cast.js dresses people from (a JSON header, then packed arrays).
# Needs numpy, scikit-image and fast-simplification. Takes about a minute on four cores.
import numpy as np, json, struct, sys, os
from multiprocessing import Pool
import fast_simplification
from skimage.measure import marching_cubes
A=np.array; RIG=sys.argv[1]; OUT=sys.argv[2]; THIN=float(sys.argv[3]) if len(sys.argv)>3 else 1 # 0.3 for cast-lite.bin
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
g=open(RIG,'rb').read(); n=struct.unpack('<I',g[12:16])[0]; J=json.loads(g[20:20+n]); JN=[J['nodes'][i]['name'] for i in J['skins'][0]['joints']]; bi={n:i for i,n in enumerate(JN+['cape','cape2','tip'])} # three bones of our own: two down the cloak, one in the tip of the hood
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
def cloakw(P): a=st(1.02,.78,P[:,1]); b=st(.72,.30,P[:,1]); return {'chest':1-a,'cape':a*(1-b),'cape2':a*b}
def beardw(P): a=st(1.22,1.02,P[:,1])*.45; return {'head':1-a,'chest':a}
def hoodw(P): a=st(1.34,1.18,P[:,1]); t=st(.36,.66,-P[:,2]+np.abs(P[:,0])*.25)*st(1.5,1.7,P[:,1])*(1-a); return {'head':(1-a)*(1-t),'chest':a*(1-t),'tip':t}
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
    def bake(s,p,k,all=None):
        lo,hi=A(p['b'][0],float),A(p['b'][1],float); h=p['h']*1.55; n=np.ceil((hi-lo)/h).astype(int)+1; ax=[lo[i]+h*np.arange(n[i]) for i in range(3)]; X=np.stack(np.meshgrid(*ax,indexing='ij'),-1).reshape(-1,3)
        D=np.concatenate([p['f'](x) for x in np.array_split(X,max(1,len(X)//200000))]).reshape(n)
        if D.min()>0: print('EMPTY',p['name']); return None
        V,T,_,_=marching_cubes(D,0,spacing=(h,)*3); V=V+lo; want=int(min(len(T),max(60 if THIN==1 else 24,THIN*k*p.get('k',1)*len(T)**.62)))
        if want<len(T): V,T=fast_simplification.simplify(V.astype('f4'),T.astype('i4'),target_count=want,agg=3); V=V.astype(float)
        E=np.eye(3)*h*.5; G=lambda V,e:np.stack([p['f'](V+E[i]*e)-p['f'](V-E[i]*e) for i in range(3)],1)/(h*e)
        for _ in range(2): g=G(V,1); V=V-np.clip(p['f'](V),-h,h)[:,None]*g/np.maximum((g*g).sum(1),.2)[:,None]
        N=G(V,1.6); N/=np.maximum(L(N,axis=1),1e-6)[:,None]; fn=np.cross(V[T[:,1]]-V[T[:,0]],V[T[:,2]]-V[T[:,0]])
        if (fn*N[T[:,0]]).sum()<0: T=T[:,::-1]
        ao=np.ones(len(V))
        for d,w in((.025,.9),(.06,.75),(.13,.55),(.24,.35)): ao-=w*np.clip(1-(all or s.all)(V+N*d)/d,0,1.2)*.30
        ao=np.clip(ao,.18,1); C=np.ones_like(V) if not callable(p['col']) else np.broadcast_to(p['col'](V,N),V.shape)
        C=C*(ao[:,None]**A([.85,1.0,1.12]) if p['mat']!='skin' else ao[:,None]**A([.45,1.0,1.1]))*(.94+.06*N[:,1:2])
        w=p['w'](V); ks=list(w); M=np.stack([np.broadcast_to(w[k],len(V)) for k in ks],1); o=np.argsort(-M,1)[:,:4]; ww=np.take_along_axis(M,o,1); ww=ww/ww.sum(1,keepdims=True); jj=A([bi[k] for k in ks])[o]
        if o.shape[1]<4: z=4-o.shape[1]; ww=np.pad(ww,((0,0),(0,z))); jj=np.pad(jj,((0,0),(0,z)))
        return V,N,C,ww,jj,T
def eyepatch(f,x,y,hw,hh,n=13,off=.004): # a patch laid over the face from the front; its colour channels carry the eye's own coordinates
    u,v=np.meshgrid(np.linspace(-1,1,n),np.linspace(-1,1,n)); u,v=u.ravel(),v.ravel(); P=np.stack([x+hw*u,y+hh*v,np.full(len(u),.75)],1)
    for _ in range(60): P[:,2]-=np.clip(f(P),-.05,.05)*.8
    e=1e-3; N=np.stack([f(P+A(d)*e)-f(P-A(d)*e) for d in((1,0,0),(0,1,0),(0,0,1))],1); N/=L(N,axis=1)[:,None]; P=P+N*off
    i=np.arange(n*n).reshape(n,n); a,b,c,d=i[:-1,:-1].ravel(),i[:-1,1:].ravel(),i[1:,1:].ravel(),i[1:,:-1].ravel(); m=len(P)
    return P,N,np.c_[u+1,v+1,np.full(m,2. if x>0 else 0.)],np.tile([1.,0,0,0],(m,1)),np.tile([bi['head'],0,0,0],(m,1)),np.r_[np.c_[a,b,c],np.c_[a,c,d]]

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
    def skc(V,N): k=np.exp(-(((np.abs(V[:,0])-.225)/.085)**2+((V[:,1]-1.525)/.065)**2))*.75+np.exp(-(L((V-A([0,1.545,.47]))/A([.09,.07,.09]),axis=1))**2)*.65; k=np.clip(k,0,.9)[:,None]*(V[:,2:3]>0); return 1-k*A([.04,.50,.56])
    m.add('face',fn,((-.44,1.2,-.36),(.44,2.0,.56)),'skin',skc,rigid('head'),.010)
    # ---- hair, brows, moustache, beard: soft chunky locks
    def hcol(V,N): k=np.clip(.35+.55*N[:,1]+.30*np.sin(V[:,0]*38+V[:,1]*9)*.5,0,1)[:,None]; return .62+k*.78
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
    m.face=fn; m.robe=robe; m.mant=man; m.h0=h0; m.cloak=cloak; m.hcol=hcol; m.zf=zf; return m
HERO=dict(old=False,hem=.335,skirt=.455,fat=1.06,cloth='14386a',robe='2c62a6',glove='8f5a30',cloakhem=.22,nose=(.076,.068,.072),browup=.020,curl=.045,beard=1.13,fringe=True,tip=[(0,1.90,-.18),(.05,2.05,-.40),(.17,2.06,-.60),(.30,1.93,-.70),(.36,1.78,-.71)],tipr=[.27,.185,.115,.070,.050])
SABLE=dict(HERO,old=True,hem=.09,skirt=.50,fat=.94,cloth='2f6b46',robe='b48a4c',glove='6f4a30',cloakhem=.12,nose=(.098,.092,.105),browup=0,curl=-.03,beard=.70,fringe=False,tip=[(0,1.95,-.18),(0,2.03,-.32),(0,1.98,-.46)],tipr=[.26,.17,.08])
# ---- which colour of a person's palette each part takes
SLOT=dict(robe='a',sleeve='a',hem='t',placket='t',sleeveband='t',mantleband='t',cloakband='t',hoodrim='t',buckle='t',stud='t',bookg='t',belt='l',pouch='l2',flap='l',book='book',pages='pages',legs='p',boot='b',sole='sole',cuff='b2',shirt='s',glove='g',glovecuff='b2',mantle='c',cloak='c',hood='c',face='skin',brow='hair',moustache='hair',beard='hair',hair='hair',lip='lip',mouth='mouth')
METAL={'t'}
head=rigid('head'); HB=((-.62,1.2,-.85),(.62,2.5,.62))
def hero_extra(m): # what he earns on the way
    R,M=m.robe,m.mant
    # patches and a rope belt for the road
    def patch(c,ax,w): return lambda P:smax(smax(R(P)-.010,box(rot(P,c,2,ax),c,(w,w*.85,.3),.012),.008),-P[:,2],.01)
    m.add('patch1',patch((.20,.50,.3),.25,.062),((.05,.36,.1),(.36,.64,.6)),'cloth','8a7250',bodyw,.009); m.add('patch2',patch((-.17,.86,.3),-.2,.050),((-.32,.74,.1),(-.02,1.0,.6)),'cloth','7a5a48',bodyw,.009)
    def rope(P): th=np.arctan2(P[:,0],P[:,2]); return smin(np.hypot(R(P)*1.1-.018,P[:,1]-.665)-.026-.007*np.sin(th*34+P[:,1]*90),chain(P,[(.05,.66,m.zf-.01),(.09,.56,m.zf+.03),(.10,.45,m.zf+.05),(.11,.40,m.zf+.05)],[.022,.022,.020,.028],sub=6),.012)
    m.add('rope',rope,((-.5,.36,-.5),(.5,.76,.56)),'leather','c0a070',bodyw,.010)
    # a stand-up collar, a gem, stars on the cloak, and shoulder plates
    def collar(P): r=np.hypot(P[:,0],(P[:,2]+.02)*1.05); y=P[:,1]; q=np.interp(y,[1.12,1.2,1.3,1.42],[.255,.265,.30,.36]); th=np.arctan2(P[:,0],-P[:,2]); return smax(smax(np.abs(r-q)*.85-.014,np.abs(y-1.24)-.10-.05*np.cos(th),.02),(np.abs(th)-2.45)*.25,.02)
    m.add('collar',collar,((-.5,1.0,-.55),(.5,1.5,.5)),'cloth','14386a',mantw,.012)
    m.add('collarband',lambda P:smax(collar(P)-.008,np.abs(P[:,1]-1.325-.05*np.cos(np.arctan2(P[:,0],-P[:,2])))-.022,.01),((-.5,1.0,-.55),(.5,1.5,.5)),'metal','d9a441',mantw,.011)
    gz=.375
    m.add('gemset',lambda P:ell(P,(0,1.075,gz),(.062,.062,.030)),((-.12,.94,.2),(.12,1.2,.5)),'metal','d9a441',mantw,.008); m.add('gem',lambda P:ell(P,(0,1.075,gz+.018),(.040,.040,.030)),((-.12,.94,.2),(.12,1.2,.5)),'glow','8fe0ff',mantw,.007)
    SP=[(.0,.70),(.62,.56),(-.62,.60),(.30,.42),(-.33,.40),(.95,.40),(-.95,.42),(.0,.98),(.45,.82),(-.45,.86)]
    def starsOn(P,ck):
        th=np.arctan2(P[:,0],-P[:,2]); d=9+0*P[:,0]
        for i,(t,y) in enumerate(SP): a=(th-t)*.46; b=P[:,1]-y; r=np.hypot(a,b); g=np.arctan2(a,b); d=np.minimum(d,r-(.034+(i%3)*.006)*(.62+.38*np.cos(g*5)))
        return smax(ck(P)-.010,d*.7,.004)
    pc=lambda P:ell(mir(P),(.335,1.085,0),(.205,.185,.225)); pl=lambda P:(lambda Q:-(P[:,1]-1.055)-.42*(Q[:,0]-.33))(mir(P))
    m.add('pauldron',lambda P:smax(np.abs(pc(P))-.014,pl(P),.012),((-.62,.9,-.28),(.62,1.36,.28)),'metal','d9a441',armw,.011); m.add('pauldrim',lambda P:np.hypot(pc(P),pl(P)*.92)-.024,((-.64,.86,-.3),(.64,1.36,.3)),'metal','d9a441',armw,.010)
    m.add('bracer',lambda P:smax(np.abs(np.hypot(P[:,1]-1.107,P[:,2])-.102)-.014,np.abs(np.abs(P[:,0])-.700)-.055,.02),((-.8,.96,-.16),(.8,1.26,.16)),'metal','d9a441',armw,.010)
    # ---- a cloak for each rank, so he looks different from behind: wave-edged (Isle), swallow-tailed (Star), a long train (Sun)
    def cloakof(hem,rad): 
        def f(P):
            th=np.arctan2(P[:,0],-P[:,2]); r=np.hypot(P[:,0],P[:,2]); y=P[:,1]; q=np.interp(y,[.06,.4,.8,1.1,1.2],[rad,.535,.395,.25,.16])+.032*np.cos(th*8+.5)*st(1.05,.4,y)+.02*np.cos(th*3)*st(.85,.4,y); return smax(smax(np.abs(r-q)*.8-.013,(np.abs(th)-1.36)*.4,.02),(hem(th)-y)*.72,.02)
        return f
    hems=dict(W=lambda th:.215+.050*np.cos(th*9), T=lambda th:.10+.40*np.exp(-(th/.20)**2)+.20*st(.45,1.3,np.abs(th)), U=lambda th:.115+.10*st(.5,1.36,np.abs(th)))
    for k,rad in dict(W=.63,T=.66,U=.70).items():
        hm=hems[k]; ck=cloakof(hm,rad); b=((-.82,.05,-.86),(.82,1.24,.30))
        m.add('cloak'+k,lambda P,ck=ck:smax(ck(P),P[:,1]-1.16,.02),b,'cloth','14386a',cloakw,.013)
        m.add('band'+k,lambda P,ck=ck,hm=hm:smax(ck(P)-.007,np.abs((P[:,1]-hm(np.arctan2(P[:,0],-P[:,2])))*.72-.050)-.021,.010),((-.82,.05,-.86),(.82,.78,.30)),'metal','d9a441',cloakw,.012)
        setattr(m,'ck'+k,ck)
    m.add('stars',lambda P,f=m.ckT:starsOn(P,f),((-.8,.2,-.84),(.8,1.1,.1)),'metal','d9a441',cloakw,.0085); m.parts[-1]['k']=2.2
    # ---- a sign on the back of each: a flame, a wave, a crescent, the sun
    def back(P): return P[:,0],P[:,1]-.76
    def sign(name,fn2,f,b=((-.30,.44,-.74),(.30,1.08,-.18))): m.add(name,lambda P:smax(f(P)-.011,fn2(*back(P)),.005),b,'metal','d9a441',cloakw,.008); m.parts[-1]['k']=2.2
    def flame2(x,y): t=np.clip((y+.13)/.30,0,1); w=.105*np.sin(np.pi*np.clip(t,.0,1)**.62)**.9; o=np.abs(x-.045*np.sin(t*4.4)*t)-w; o=np.maximum(o*.7,np.maximum(-.13-y,y-.17)); ti=np.clip((y+.09)/.17,0,1); i=np.abs(x+.012-.03*np.sin(ti*4)*ti)-.052*np.sin(np.pi*ti**.62)**.9; return np.maximum(o,-np.maximum(i*.7,np.maximum(-.09-y,y-.08)))
    def wave2(x,y):
        d=9+0*x
        for dy,w in((.075,.15),(0,.20),(-.075,.15)): d=np.minimum(d,np.maximum(np.abs(y-dy-.028*np.sin(x*31))*.75-.017,np.abs(x)-w))
        return d
    def moon2(x,y): r=np.hypot(x,y); g=np.arctan2(x-.045,y-.03); q=np.hypot(x-.045,y-.03); return np.minimum(np.maximum(r-.15,.122-np.hypot(x-.065,y-.045)),(q-.058*(.62+.38*np.cos(g*5)))*.8)
    def sun2(x,y): r=np.hypot(x,y); g=np.arctan2(x,y); return np.minimum(np.minimum(r-.082,np.abs(r-.112)-.009),np.maximum(np.maximum((np.abs(((g*12/(2*np.pi)+.5)%1)-.5)*2*np.pi/12)*r-.030*np.clip((.225-r)/.09,0,1),.130-r),r-.225))
    sign('signF',flame2,m.cloak); sign('signW',wave2,m.ckW); sign('signM',moon2,m.ckT); sign('signS',sun2,m.ckU)
    # ---- hoods that grow: a longer point, then one that curls over; a charm swings from it
    def hoodof(name,T,TR,charm):
        def h1(P): d=ell(P,(0,1.655,-.055),(.490,.500,.480)); d=smin(d,chain(P,T,TR,sub=7),.16); d=smin(d,ell(P,(0,1.30,-.05),(.33,.17,.29)),.10); th=np.arctan2(P[:,0],P[:,1]-1.6); return d-.007*np.sin(P[:,2]*26+th*2)*st(.05,-.25,P[:,2])
        cut=lambda P:smin(ell(P,(0,1.61,.60),(.375,.450,.62)),ell(P,(0,1.36,.60),(.30,.30,.60)),.1)
        hb=((-.62,1.08,-1.12),(.74,2.62,.54)); m.add(name,lambda P:smax(smax(h1(P),-(h1(P)+.045),.015),-cut(P),.02),hb,'cloth','14386a',hoodw,.014)
        e=A(T[-1],float); m.add(name+'t',charm(e),(tuple(e-A([.16,.24,.16])),tuple(e+A([.16,.12,.16]))),'metal','d9a441',hoodw,.008)
    star3=lambda e:lambda P:(lambda x,y,z:np.maximum((np.hypot(x,y)-.085*(.64+.36*np.cos(np.arctan2(x,y)*5)))*.7,np.abs(z)-.020-.02*np.clip(1-np.hypot(x,y)/.08,0,1)))(P[:,0]-e[0],P[:,1]-e[1]+.10,P[:,2]-e[2])
    bell=lambda e:lambda P:smin(ell(P,(e[0],e[1]-.085,e[2]),(.062,.062,.062)),cap(P,(e[0],e[1],e[2]),(e[0],e[1]-.05,e[2]),.018,.018),.01)
    hoodof('hoodB',[(0,1.92,-.18),(.03,2.12,-.40),(.12,2.20,-.62),(.28,2.10,-.80),(.40,1.95,-.87),(.44,1.80,-.86)],[.27,.190,.125,.080,.052,.040],bell)
    hoodof('hoodC',[(0,1.95,-.16),(-.02,2.20,-.32),(.02,2.38,-.54),(.16,2.40,-.76),(.34,2.24,-.88),(.45,2.02,-.86),(.44,1.84,-.78)],[.27,.200,.140,.095,.064,.046,.036],star3)
    SLOT.update(patch1='d',patch2='d2',cloakW='c2',cloakT='c2',cloakU='c2',bandW='t',bandT='t',bandU='t',signF='t',signW='t',signM='t',signS='t',hoodB='c2',hoodBt='t',hoodC='c2',hoodCt='t',rope='l3',collar='c',collarband='t',gemset='t',gem='glow',stars='t',pauldron='c',pauldrim='t',bracer='t')
def wardrobe(): # the shared parts every villager is dressed from
    base=build(dict(HERO,nose=(.076,.068,.072))); W={}; ctx=[p for p in base.parts if p['name'] in('robe','face','sleeve','boot','glove')]
    def add(name,f,b,mat,slot,w,h=.013,k=1,col=None,c=None): SLOT[name]=slot; W[name]=dict(name=name,f=f,b=b,mat=mat,col=col if col else 1,w=w,h=h,k=k,ctx=c or ctx)
    for n in('sleeve','sleeveband','shirt','glove','glovecuff','legs','boot','sole','cuff','mantle','mantleband','cloak','cloakband','hood','hoodrim','pouch','flap','stud','moustache','beard','lip','mouth','brow'): p=[q for q in base.parts if q['name']==n][0]; W[n]=dict(p,ctx=base.parts); 
    W['fringe']=dict([q for q in base.parts if q['name']=='hair'][0],ctx=base.parts,name='fringe'); SLOT['fringe']='hair'
    W['book']=None; del W['book']
    # bodies
    for nm,cf in dict(mid=dict(hem=.335,skirt=.445,fat=1.0),slim=dict(hem=.36,skirt=.40,fat=.84),gown=dict(hem=.10,skirt=.49,fat=.84),big=dict(hem=.30,skirt=.54,fat=1.27)).items():
        b=build(dict(HERO,**cf)); cx=[p for p in b.parts if p['name'] in('robe','face','sleeve','boot','glove','belt')]
        for n in('robe','hem','placket','belt','buckle'): p=[q for q in b.parts if q['name']==n][0]; W[n+'_'+nm]=dict(p,name=n+'_'+nm,ctx=cx); SLOT[n+'_'+nm]=SLOT[n]
        R=b.robe; H=cf['hem']; bx=((-.62,.2,-.6),(.62,1.32,.62))
        def apron(P,R=R,H=H): w=np.interp(P[:,1],[H,.6,.72,.80,1.02],[.30,.27,.24,.17,.13]); return smax(smax(smax(R(P)-.022,np.abs(P[:,0])-w,.02),np.abs(P[:,1]-(H+.09+1.02)/2)-(1.02-H-.09)/2,.02),-P[:,2],.01)
        add('apron_'+nm,apron,((-.4,H,0),(.4,1.1,.66)),'cloth','d',bodyw,c=cx)
        add('pocket_'+nm,lambda P,a=apron,R=R:smax(smax(R(P)-.034,box(P,(0,.52,.4),(.115,.075,.4),.02),.012),-P[:,2],.01),((-.2,.4,0),(.2,.64,.66)),'cloth','d2',bodyw,.011,c=cx)
        def vest(P,R=R): return smax(smax(smax(R(P)-.020,-R(P)-.02,.01),smax(np.abs(P[:,1]-.90)-.30,-(np.abs(P[:,0])-.075-.22*st(.95,1.25,P[:,1])+9*(P[:,2]<0)),.02),.015),-(P[:,1]-.60),.01)
        add('vest_'+nm,vest,bx,'cloth','c',bodyw,c=cx)
        def strap(P,R=R): q=smin(R(P),ell(mir(P),(.17,1.13,0),(.17,.13,.15)),.08); return smax(smax(q-.030,np.abs(P[:,0]*.62+P[:,1]*.785-.80)-.030,.015),-(q+.01),.01)
        add('strap_'+nm,strap,bx,'leather','l',bodyw,c=cx)
    bc=(.40,.50,.02); bq=lambda P:rot(P,bc,1,-1.45)
    add('bag',lambda P:box(bq(P),bc,(.155,.125,.065),.05),((.2,.3,-.26),(.62,.70,.3)),'leather','l2',bodyw); add('bagflap',lambda P:smax(box(bq(P),(bc[0],bc[1]+.035,bc[2]+.012),(.165,.10,.072),.05),-9+0*P[:,0],.01),((.2,.3,-.26),(.64,.72,.3)),'leather','l',bodyw)
    # faces
    def face(P,nose,ch,jaw):
        Q=mir(P); d=ell(P,(0,1.60,.02),(.375,.365,.345)); d=smin(d,ell(Q,(.170,1.505,.215),(.135,.105,.125*ch)),.08); d=smin(d,ell(P,(0,1.42,.12),(.20*jaw,.15,.20)),.08); d=smin(d,ell(P,(0,1.745,.21),(.25,.075,.13)),.07)
        d=smax(d,-ell(Q,(.137,1.640,.445),(.085,.095,.085)),.06); n=nose; e=smin(ell(P,(0,1.552,.412+n[2]*.18),n),cap(P,(0,1.67,.33),(0,1.58,.385),.022,.036),.05); e=smin(e,ell(Q,(n[0]*.74,1.538,.385),(n[0]*.5,n[0]*.45,n[0]*.5)),.03); return smin(d,e,.035)
    def skc(V,N): k=np.exp(-(((np.abs(V[:,0])-.225)/.085)**2+((V[:,1]-1.525)/.065)**2))*.75+np.exp(-(L((V-A([0,1.545,.47]))/A([.09,.07,.09]),axis=1))**2)*.5; k=np.clip(k,0,.9)[:,None]*(V[:,2:3]>0); return 1-k*A([.04,.50,.56])
    eyes={}
    for nm,(n,ch,jw,e) in dict(m=((.074,.066,.070),1,1.1,(.098,.128)),f=((.045,.040,.046),.92,.88,(.108,.136)),o=((.096,.090,.102),1.05,1,(.088,.112)),l=((.056,.074,.090),.9,1,(.094,.120))).items():
        f=lambda P,n=n,ch=ch,jw=jw:face(P,n,ch,jw); add('face_'+nm,f,((-.44,1.2,-.36),(.44,2.0,.62)),'skin','skin',head,.012,1.5,skc); eyes[nm]=(f,e)
        def onface(x,y,f=f):
            P=A([[x,y,.75]]); 
            for _ in range(80): P[:,2]-=np.clip(f(P),-.05,.05)*.8
            return (x,y,P[0,2])
        sm=[onface(x,1.408+1.0*x*x*3.2) for x in(-.115,-.08,-.04,0,.04,.08,.115)]
        add('smile_'+nm,lambda P,sm=sm:np.minimum(chain(P,sm,[.009,.012,.014,.015,.014,.012,.009],sub=5),ell(mir(P),(.120,sm[6][1]+.004,sm[6][2]-.002),(.016,.014,.012))),((-.2,1.34,.15),(.2,1.54,.5)),'skin','mouth',head,.008)
        W['eyes_'+nm]=dict(name='eyes_'+nm,eye=(f,e)); SLOT['eyes_'+nm]='eye'
    add('ears',lambda P:smax(ell(mir(P),(.392,1.592,-.005),(.055,.092,.066)),-ell(mir(P),(.440,1.60,.022),(.030,.052,.040)),.02),((-.5,1.45,-.12),(.5,1.72,.12)),'skin','skin',head,.010)
    def hcol(V,N): k=np.clip(.35+.55*N[:,1]+.15*np.sin(V[:,0]*38+V[:,1]*9),0,1)[:,None]; return .62+k*.78
    H=lambda n,f,b=HB,h=.014,k=1.35,w=head:add(n,f,b,'hair','hair',w,h,k,hcol)
    H('browthin',lambda P:chain(mir(P),[(.075,1.812,.345),(.135,1.834,.330),(.205,1.818,.290),(.250,1.780,.245)],[.012,.018,.015,.006],sub=8),((-.34,1.66,.12),(.34,1.92,.46)),.007,.8)
    H('walrus',lambda P:smin(chain(mir(P),[(.012,1.490,.420),(.075,1.468,.420),(.145,1.425,.385),(.195,1.360,.335),(.205,1.300,.30)],[.040,.056,.052,.036,.008],sub=9),chain(mir(P),[(.03,1.462,.43),(.085,1.425,.42),(.13,1.365,.385)],[.035,.038,.008],sub=8),.018),((-.36,1.24,.15),(.36,1.62,.52)),.009)
    H('goatee',lambda P:smin(chain(P,[(0,1.36,.33),(.01,1.29,.36),(-.012,1.20,.365),(.02,1.13,.35)],[.055,.060,.042,.007],sub=9),chain(mir(P),[(.05,1.36,.32),(.045,1.28,.345),(.025,1.21,.35)],[.04,.036,.007],sub=8),.02),((-.2,1.08,.15),(.2,1.46,.5)),.009)
    cutf=lambda P:smin(ell(P,(0,1.60,.50),(.315,.255,.42)),ell(P,(0,1.36,.42),(.36,.30,.42)),.08)
    def capb(P,r=(.405,.355,.375),low=1.42): return smax(smax(ell(P,(0,1.69,-.03),r),-cutf(P),.04),low+.35*np.clip(P[:,2]+.15,0,1)-P[:,1],.06)
    def locks(P,d,LL,k=.02):
        for p,r in LL: d=smin(d,chain(P,p,r,sub=8),k)
        return d
    TOP=[([(-.05,2.00,.02),(.06,2.04,.16),(.16,1.98,.29),(.20,1.88,.345)],[.07,.085,.06,.008]),([(-.05,2.00,.02),(-.10,2.03,.17),(-.18,1.96,.28),(-.255,1.86,.29)],[.07,.08,.055,.008]),([(0,2.01,.0),(-.01,2.06,.17),(.0,1.99,.32),(.05,1.89,.375)],[.06,.075,.055,.008]),([(.1,2.0,-.02),(.24,1.98,.08),(.36,1.86,.13),(.41,1.72,.13)],[.07,.075,.055,.010]),([(-.1,2.0,-.02),(-.24,1.98,.08),(-.36,1.86,.13),(-.41,1.72,.13)],[.07,.075,.055,.010]),([(.03,2.02,-.05),(.09,2.10,-.10),(.17,2.13,-.05)],[.06,.045,.007])]
    BK=[([(x*.6,1.9,-.28),(x,1.72,-.38),(x*1.02,1.52,-.36),(x*.95,1.38+.03*np.cos(i*2),-.32-.03*np.sin(i))],[.08,.09,.075,.010]) for i,x in enumerate([-.30,-.18,-.06,.06,.18,.30])]
    H('hair_short',lambda P:locks(P,capb(P),TOP+BK))
    def sweep(P): x=P[:,0]; return .008*np.sin(np.arctan2(x-.07,np.maximum(P[:,1]-1.62,.02))*26)
    def bob(P): d=capb(P,(.425,.37,.395),1.30); Q=mir(P); d=smin(d,chain(Q,[(.30,1.86,.20),(.385,1.68,.18),(.385,1.48,.17),(.315,1.35,.20)],[.05,.085,.085,.030],sub=9),.05); return smin(d+sweep(P),smin(chain(P,[(.09,2.02,.12),(-.05,1.99,.30),(-.20,1.90,.33),(-.31,1.77,.27)],[.05,.075,.06,.02],sub=9),chain(P,[(.09,2.02,.12),(.19,1.96,.27),(.29,1.85,.27),(.35,1.74,.22)],[.05,.06,.05,.02],sub=9),.02),.02)
    H('hair_bob',bob)
    def up(P): d=capb(P,(.398,.352,.372),1.46); return smin(d+sweep(P),smin(chain(P,[(-.08,2.00,.12),(.06,1.97,.30),(.20,1.88,.32),(.32,1.74,.235),(.365,1.62,.17)],[.05,.065,.055,.04,.008],sub=9),chain(P,[(-.08,2.00,.12),(-.18,1.94,.26),(-.28,1.84,.255),(-.355,1.70,.19)],[.05,.055,.045,.008],sub=9),.02),.02)
    def bun(P): d=ell(P,(0,2.07,-.20),(.170,.150,.170)); r=L(P-A([0,2.07,-.20]),axis=1); return smin(up(P),d+.010*np.sin(np.arctan2(P[:,0],P[:,2]+.20)*5+r*30+P[:,1]*28),.025)
    H('hair_bun',bun); H('hair_up',up)
    def braids(P): 
        Q=mir(P); t=np.clip((1.52-P[:,1])/.55,0,1); d=chain(Q,[(.355,1.56,.10),(.375,1.42,.17),(.345,1.25,.27),(.31,1.08,.33),(.305,.96,.33)],[.06,.066,.062,.052,.016],sub=8); return smin(up(P),d+.012*np.sin(P[:,1]*62+np.sign(P[:,0])),.03)
    def brw(P): a=st(1.36,1.10,P[:,1])*.75; return {'head':1-a,'chest':a}
    H('hair_braids',braids,((-.62,.9,-.6),(.62,2.2,.6)),w=brw)
    add('braidties',lambda P:np.hypot(L((P-A([0,1.02,.33]))*A([0,0,1])+0,axis=1)*0+np.hypot(mir(P)[:,0]-.308,P[:,2]-.33)-.045,P[:,1]-1.02)-.018,((-.42,.94,.2),(.42,1.1,.46)),'cloth','t2',brw,.010)
    def pony(P): return smin(up(P),chain(P,[(0,1.93,-.34),(.02,1.94,-.50),(.06,1.80,-.63),(.10,1.58,-.64),(.07,1.40,-.58)],[.07,.085,.105,.085,.010],sub=8)+.006*np.sin(P[:,0]*70),.03)
    H('hair_pony',pony,((-.62,1.2,-.85),(.62,2.2,.62)))
    FB=[]; 
    for i in range(70):
        y=1-2*(i+.5)/70; q=np.sqrt(1-y*y); a=i*2.39996; v=A([np.cos(a)*q,y,np.sin(a)*q]); c=A([0,1.74,-.06])+v*A([.43,.38,.40])
        if v[1]>-.62 and not(c[2]>.12 and c[1]<1.90 and abs(c[0])<.36): FB.append((c,.105+.02*np.sin(i*1.7)))
    def curly(P):
        d=capb(P,(.42,.37,.39),1.42)
        for c,q in FB: d=smin(d,L(P-c,axis=1)-q,.03)
        return d
    H('hair_curly',curly,((-.72,1.25,-.7),(.72,2.35,.5)),.016,1.5)
    def ring(P): d=smax(smax(ell(P,(0,1.60,-.03),(.425,.36,.40)),-smin(cutf(P),ell(P,(0,1.99,.12),(.46,.30,.50)),.05),.04),1.40+.3*np.clip(P[:,2]+.15,0,1)-P[:,1],.05); return d+.010*np.sin(np.arctan2(P[:,0],P[:,2])*16+P[:,1]*14)
    H('hair_ring',ring)
    # the same hair flattened for wearing under a hat, and with goggles' strap over it
    def under(n,f,b=HB,w=head): H(n+'_u',lambda P:smax(f(P),smax(P[:,1]-1.845-.10*np.clip(P[:,2],-.4,.4),ell(P,(0,1.69,-.03),(.418,.40,.388))-.02*0+9*(P[:,1]<1.70)*-1,.01),.03),b,w=w)
    under('hair_short',lambda P:locks(P,capb(P),TOP+BK)); under('hair_braids',braids,((-.62,.9,-.6),(.62,2.2,.6)),brw); under('hair_pony',pony,((-.62,1.2,-.85),(.62,2.2,.62))); under('hair_up',up)
    # hats
    wv=lambda V,N:(.92+.10*np.sin(np.hypot(V[:,0],V[:,2])*95)*(1+.0*V[:,1])+.05*np.sin(np.arctan2(V[:,0],V[:,2])*40))[:,None]*A([1,1,1])
    tl=lambda P,a=.10:rot(P,(0,1.9,0),0,a)
    def straw(P): Q=tl(P,-.10); r=np.hypot(Q[:,0],Q[:,2]+.02); th=np.arctan2(Q[:,0],Q[:,2]); y=Q[:,1]-1.905+.11*np.clip(r-.36,0,1)**1.2*(1+.6*np.cos(th*2)); b=smax(np.abs(y)*.9-.018,r-.70-.010*np.sin(th*9),.02); return smin(b,smax(ell(Q,(0,1.93,-.02),(.392,.29,.385)),1.895-Q[:,1],.02),.03)
    BIG=((-.85,1.6,-.9),(.85,2.55,.85)); add('hat_straw',straw,BIG,'cloth','h',head,.017,1.6,wv)
    add('hatband',lambda P:(lambda Q:smax(np.abs(ell(Q,(0,1.93,-.02),(.392,.29,.385))-.004)-.014,np.abs(Q[:,1]-1.955)-.034,.012))(tl(P,-.10)),BIG,'cloth','h2',head,.013)
    add('veil',lambda P:smax(smax(np.abs(ell(P,(0,1.62,-.02),(.53,.52,.50))+.006*np.sin(np.arctan2(P[:,0],P[:,2])*22))-.010,P[:,1]-1.90,.02),smax(1.20-P[:,1],-ell(P,(0,1.60,.55),(.40,.62,.46)),.03),.03),((-.6,1.1,-.6),(.6,1.95,.5)),'cloth','d',head,.016)
    add('hat_cap',lambda P:(lambda Q:smin(smax(ell(Q,(0,1.895,-.05),(.462,.215,.455)),1.80-Q[:,1],.05),smax(np.abs(ell(Q,(0,1.72,.20),(.37,.155,.40)))-.016,smax(1.80-Q[:,1],.22-Q[:,2],.02),.02),.02))(tl(P,.03)),((-.6,1.7,-.6),(.6,2.2,.7)),'cloth','h',head,.013)
    add('capband',lambda P:(lambda Q:smax(np.abs(ell(Q,(0,1.70,-.04),(.425,.36,.405)))-.020,np.abs(Q[:,1]-1.825)-.036,.012))(tl(P,.03)),((-.6,1.7,-.6),(.6,2.0,.6)),'cloth','h2',head,.012); add('badge',lambda P:ell(P,(0,1.86,.385),(.045,.050,.022)),((-.1,1.75,.3),(.1,1.97,.5)),'metal','t',head,.008)
    def kerch(P): d=ell(P,(0,1.69,-.03),(.432,.378,.402)); d=smax(d,1.835-.62*(P[:,2]*-1+.30)*.9-P[:,1],.03); k=smin(ell(P,(0,1.52,-.45),(.075,.06,.06)),chain(mir(P),[(.03,1.51,-.46),(.10,1.42,-.52),(.13,1.30,-.52)],[.035,.055,.012],sub=6),.03); return smin(d+.005*np.sin(P[:,2]*30+P[:,1]*20),k,.03)
    dots=lambda V,N:np.where((np.sin(V[:,0]*42)*np.sin(V[:,2]*42+V[:,1]*30)>.80)[:,None],1.55,1.)*A([1,1,1])
    add('kerchief',kerch,HB,'cloth','h',head,.013,1.4)
    def turb(P): r=np.hypot(P[:,0],P[:,2]+.03); d=ell(P,(0,1.925,-.03),(.465,.245,.450)); th=np.arctan2(P[:,0],P[:,2]+.03); d=d-.017*np.sin(P[:,1]*30+P[:,0]*34*np.sign(P[:,2]+.03+1e-6)*st(0,.12,np.abs(P[:,2]+.03))-1); d=smax(d,1.80+.03*np.abs(np.cos(th))-P[:,1],.04); return smin(d,chain(P,[(-.30,1.84,-.28),(-.38,1.62,-.32),(-.37,1.38,-.30),(-.33,1.14,-.34)],[.06,.075,.085,.055],sub=8),.03)
    add('turban',turb,((-.62,1.0,-.62),(.62,2.3,.6)),'cloth','h',head,.013,1.5)
    def topper(P): Q=rot(P,(0,1.9,0),2,.10); r=np.hypot(Q[:,0],Q[:,2]+.02); y=Q[:,1]; c=smax((r-np.interp(y,[1.9,2.2,2.5],[.335,.315,.365]))*.95,np.abs(y-2.18)-.27,.03); return smin(c,smax(np.abs(y-1.925-.06*np.clip(r-.4,0,1)*0-.10*(np.abs(Q[:,0])>9))-.018-0*r,r-.54,.02),.02)
    add('hat_top',topper,((-.7,1.8,-.7),(.8,2.62,.7)),'cloth','h',head,.015,1.2); add('topband',lambda P:(lambda Q:smax(np.abs(np.hypot(Q[:,0],Q[:,2]+.02)-.338)-.014,np.abs(Q[:,1]-1.995)-.045,.01))(rot(P,(0,1.9,0),2,.10)),((-.5,1.85,-.5),(.5,2.15,.5)),'cloth','h2',head,.012)
    add('feather',lambda P:smax(chain(P,[(.33,1.98,.10),(.42,2.20,.02),(.44,2.42,-.12),(.36,2.56,-.27)],[.015,.055,.060,.008],sub=8),np.abs(P[:,0]-.33-.24*np.clip(P[:,1]-1.98,0,.45))-.022,.02),((.2,1.9,-.4),(.6,2.65,.25)),'cloth','t2',head,.011)
    fz=lambda P,a=.018:a*np.sin(P[:,0]*52+P[:,1]*17)*np.sin(P[:,1]*47+P[:,2]*13)*np.sin(P[:,2]*50+P[:,0]*11)
    add('hat_fur',lambda P:smax(ell(P,(0,1.90,-.03),(.432,.275,.420)),1.80-P[:,1],.03),((-.6,1.7,-.6),(.6,2.3,.6)),'cloth','h',head,.014); add('furband',lambda P:smin(np.hypot(np.hypot(P[:,0]/.425,(P[:,2]+.02)/.405)*.41-.41,(P[:,1]-1.835-.08*np.clip(P[:,2],0,1))*.8)-.072,ell(mir(P),(.405,1.60,-.02),(.075,.215,.135)),.05)+fz(P),((-.66,1.3,-.64),(.66,2.06,.64)),'hair','h2',head,.014,1.4)
    mc=lambda P:smax(ell(P,(0,1.845,-.02),(.68,.48,.66)),-smin(ell(P,(0,1.60,0),(.62,.30,.60)),1.0+0*P[:,0],.01),.05)
    add('hat_cap2',lambda P:smax(mc(P),1.85-P[:,1],.05),((-.8,1.7,-.8),(.8,2.45,.75)),'cloth','h',head,.017,1.2)
    SPOT=[(.0,2.27,.18),(.30,2.16,.24),(-.32,2.12,.28),(.50,1.98,.05),(-.52,1.99,-.02),(.10,2.03,.52),(-.17,2.25,-.22),(.33,2.12,-.28),(-.1,1.99,-.56),(.36,1.95,.42)]
    add('spots',lambda P:smax(mc(P)-.014,np.min([L(P-A(c),axis=1)-(.085+.02*np.sin(i*2.3)) for i,c in enumerate(SPOT)],0),.02),((-.8,1.8,-.8),(.8,2.5,.75)),'cloth','h2',head,.014)
    gg=lambda P:rot(P,(0,1.87,.33),0,.42)
    add('goggles',lambda P:(lambda Q:np.hypot(np.hypot(np.abs(Q[:,0])-.118,Q[:,1]-1.885)-.092,(Q[:,2]-.400))-.026)(gg(P)),((-.32,1.70,.1),(.32,2.12,.6)),'metal','t',head,.010); add('lens',lambda P:(lambda Q:ell(np.c_[np.abs(Q[:,0]),Q[:,1:]],(.118,1.885,.398),(.085,.085,.022)))(gg(P)),((-.32,1.70,.1),(.32,2.12,.6)),'metal','lens',head,.010)
    add('strapg',lambda P:smax(np.abs(ell(P,(0,1.69,-.03),(.462,.405,.425)))-.014,np.abs(P[:,1]-1.875+.12*(.3-P[:,2]))-.030,.01),((-.6,1.6,-.6),(.6,2.1,.36)),'leather','l',head,.013)
    add('specs',lambda P:np.minimum(np.minimum(np.hypot(np.hypot(np.abs(P[:,0])-.140,P[:,1]-1.622)-.112,P[:,2]-.425+.35*np.clip(np.abs(P[:,0])-.14,0,1))-.011,cap(P,(-.03,1.65,.435),(.03,1.65,.435),.010,.010)),cap(mir(P),(.25,1.65,.385),(.40,1.64,.04),.010,.010)),((-.45,1.48,0),(.45,1.77,.5)),'metal','t',head,.007,1.2)
    # round the neck and on the back
    def scarf(P): r=np.hypot(P[:,0],P[:,2]*1.02); th=np.arctan2(P[:,0],P[:,2]); return np.hypot(r-.262-.01*np.cos(th*3),(P[:,1]-1.225-.02*np.sin(th))*.82)-.078-.007*np.sin(th*14+P[:,1]*40)
    nk=lambda P:{'chest':np.ones(len(P))}
    add('scarf',scarf,((-.5,1.05,-.5),(.5,1.4,.5)),'cloth','d',nk); add('scarftail',lambda P:smax(chain(P,[(.10,1.20,.33),(.13,1.08,.42),(.14,.92,.44),(.15,.80,.43)],[.05,.062,.066,.060],sub=8),np.abs(P[:,2]-np.interp(P[:,1],[.75,.92,1.08,1.2],[.425,.435,.415,.33]))-.026,.02),((-.05,.7,.2),(.35,1.3,.55)),'cloth','d',nk,.012)
    add('ruff',lambda P:(lambda r,th:smax(np.abs(P[:,1]-1.225-.035*np.sin(th*13)+.12*(r-.25))*.75-.030,r-.45,.03))(np.hypot(P[:,0],P[:,2]),np.arctan2(P[:,0],P[:,2])),((-.55,1.05,-.55),(.55,1.4,.55)),'cloth','d',nk,.014,1.6)
    pc=(0,.88,-.43); add('pack',lambda P:smin(box(P,pc,(.215,.235,.125),.09),box(P,(0,.80,-.545),(.13,.10,.06),.04),.02),((-.36,.55,-.75),(.36,1.24,-.2)),'leather','l2',nk); add('packflap',lambda P:smax(box(P,(0,.965,-.44),(.225,.165,.140),.09),-(P[:,1]-.90),.02),((-.36,.8,-.75),(.36,1.24,-.2)),'leather','l',nk); add('roll',lambda P:smax(np.hypot(P[:,1]-1.185,P[:,2]+.44)-.088+.004*np.sin(np.arctan2(P[:,1]-1.185,P[:,2]+.44)*3+np.hypot(P[:,1]-1.185,P[:,2]+.44)*90),np.abs(P[:,0])-.29,.03),((-.36,1.05,-.6),(.36,1.32,-.3)),'cloth','d',nk)
    return base,W
SETS=dict(h=.0,s=.0)
def jobs():
    h=build(HERO); hero_extra(h); s=build(SABLE); b,W=wardrobe(); o=[]
    for p in h.parts: o.append((h,p,5.6,'h.'+p['name'],None))
    o.append((h,dict(eye=(h.face,(.098,.128)),name='eyes'),0,'h.eyes',None)); SLOT['eyes']='eye'
    for p in s.parts: o.append((s,p,3.4,'s.'+p['name'],None))
    o.append((s,dict(eye=(s.face,(.088,.112)),name='eyes'),0,'s.eyes',None))
    for n,p in W.items(): o.append((b,p,3.0,n,p.get('ctx')))
    return o
def run(i):
    m,p,k,n,ctx=JOBS[i]
    if 'eye' in p: f,e=p['eye']; a,b=(eyepatch(f,x,1.642,*e) for x in(.140,-.140)); return n,[np.concatenate([u,v]) if j<5 else np.r_[u,v+len(a[0])] for j,(u,v) in enumerate(zip(a,b))]
    all=None
    if ctx: q=Man(); q.parts=[c for c in ctx if c['name']!=p['name']]+[p]; all=q.all
    return n,m.bake(p,k,all)
if __name__=='__main__':
    JOBS=jobs(); order=sorted(range(len(JOBS)),key=lambda i:-(9e9 if False else (0 if 'eye' in JOBS[i][1] else np.prod((A(JOBS[i][1]['b'][1],float)-A(JOBS[i][1]['b'][0],float))/JOBS[i][1]['h']))))
    with Pool(os.cpu_count()) as pool: got=dict(pool.imap_unordered(run,order,chunksize=1))
    B=bytearray(); H=dict(parts={}); tot=0
    def put(a):
        while len(B)%4: B.append(0)
        o=len(B); B.extend(a.tobytes()); return o
    for m,p,k,n,ctx in JOBS:
        if got[n] is None: continue
        V,N,C,w,j,T=got[n]; used=np.unique(T); re=np.full(len(V),-1); re[used]=np.arange(len(used)); V,N,C,w,j,T=V[used],N[used],C[used],w[used],j[used],re[T]; assert len(V)<65536; w8=np.round(w*255).astype(int); w8[:,0]+=255-w8.sum(1); q=lambda a,t:np.ascontiguousarray(a.astype(t)); eye='eye' in p
        slot=SLOT[p['name']]; mat='eye' if eye else {'t':'metal','glow':'glow','lens':'metal'}.get(slot,p['mat'])
        c=C/2 if eye else np.sqrt(np.clip(C,0,2)/2)
        H['parts'][n]=[len(V),len(T),put(q(np.round(V/1.3*32767),'<i2')) if np.abs(V[:,[0,2]]).max()<1.3 and False else put(q(V*10000,'<i2')),put(q(np.round(N*127),'i1')),put(q(np.round(np.clip(c,0,1)*255),'u1')),put(q(j,'u1')),put(q(w8,'u1')),put(q(T,'<u2')),slot,mat]; tot+=len(T)
    js=json.dumps(H,separators=(',',':')).encode(); js+=b' '*(-len(js)%4); open(OUT,'wb').write(struct.pack('<I',len(js))+js+bytes(B)); print(len(H['parts']),'parts',tot,'tris',round((len(js)+len(B))/1e6,2),'MB'); print('hero',sum(v[1] for k,v in H['parts'].items() if k[:2]=='h.'),'sable',sum(v[1] for k,v in H['parts'].items() if k[:2]=='s.')); print(' '.join(f'{k}:{v[1]}' for k,v in H['parts'].items()))
