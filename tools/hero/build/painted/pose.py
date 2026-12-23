from body import *
from mathutils import Matrix,Vector,Quaternion
FACE={'eyes/@eye-scale-incr':1.15,'eyes/@eye-height2-incr':.45,'eyes/@eye-trans-out':.12,'head/head-oval':.25,'head/head-rectangular':.15,'chin/chin-width-decr':.2,'chin/chin-bones-incr':.15,'chin/chin-prominent-incr':.2,'nose/nose-scale-horiz-decr':.6,'nose/nose-scale-vert-decr':.25,'nose/nose-volume-decr':.4,'nose/nose-scale-depth-decr':.2,'nose/nose-hump-decr':.2,'cheek/@cheek-bones-incr':.45,'head/head-fat-decr':.35,'mouth/mouth-scale-horiz-decr':.2,'eyebrows/eyebrows-trans-down':.3,'neck/neck-scale-horiz-incr':.15}
def posed():
    from facelib import shape; h=shape('hero'); nb=len(h.meta['bones']); B=h.meta['bones']; ix={b['name']:i for i,b in enumerate(B)}; h.B=B; h.ix=ix
    J={b['name']:(h.joint(b['head']),h.joint(b['tail'])) for b in B}; X={b['name']:np.eye(4) for b in B}
    kids={}
    for b in B: kids.setdefault(b['parent'],[]).append(b['name'])
    def desc(n): 
        r=[n]
        for c in kids.get(n,[]): r+=desc(c)
        return r
    def rot(n,ax,deg,pt=None):
        p=(X[n]@np.append(J[n][0],1))[:3] if pt is None else pt; R=np.array(Matrix.Rotation(math.radians(deg),4,Vector(ax))); T=np.eye(4);T[:3,3]=p;U=np.eye(4);U[:3,3]=-p; M=T@R@U
        for d in desc(n): X[d]=M@X[d]
    for s,k in (('L',1),('R',-1)):
        rot('upperarm01.'+s,(0,0,1),-24*k); rot('lowerarm01.'+s,(0,0,1),-4*k)
        w=J['wrist.'+s][0]
        # curl fingers: axis from the knuckle row
        a=(X['finger2-1.'+s]@np.append(J['finger2-1.'+s][0],1))[:3]; b=(X['finger5-1.'+s]@np.append(J['finger5-1.'+s][0],1))[:3]; ax=(b-a)/np.linalg.norm(b-a)
        hold=s=='R'
        for f in range(2,6):
            for j,(rel,grip) in enumerate(((14+4*(f-2),62),(24+3*(f-2),78),(16,52))): rot(f'finger{f}-{j+1}.{s}',ax,(grip if hold else rel)*k)
        t=(X['finger1-1.'+s]@np.append(J['finger1-1.'+s][0],1))[:3]; d=(X['finger1-3.'+s]@np.append(J['finger1-3.'+s][1],1))[:3]-t; pn=np.cross(d,ax); pn/=np.linalg.norm(pn)
        for j,g in enumerate((18,26,30)): rot(f'finger1-{j+1}.{s}',pn,(g if hold else g*.35)*(-k))
    W=np.zeros((len(h.v),nb)); 
    o=h.a['wOff']; 
    for i in range(len(h.v)): W[i,h.a['wBone'][o[i]:o[i+1]]]=h.a['wVal'][o[i]:o[i+1]]
    s=W.sum(1,keepdims=True); W/=np.where(s>0,s,1)
    # helper vertices without weights follow their nearest weighted body vertex
    from scipy.spatial import cKDTree
    no=np.where(s[:,0]==0)[0]; ya=np.where(s[:,0]>0)[0]
    if len(no): W[no]=W[ya[cKDTree(h.v[ya]).query(h.v[no])[1]]]
    XM=np.stack([X[b['name']] for b in B]); V=np.c_[h.v,np.ones(len(h.v))]; h.v=np.einsum('vb,bij,vj->vi',W,XM,V)[:,:3]
    h.W=W; h.J={n:((X[n]@np.append(a,1))[:3],(X[n]@np.append(b,1))[:3]) for n,(a,b) in J.items()}
    lo=h.v[:13380,1].min(); h.v[:,1]-=lo
    for n in h.J: h.J[n]=tuple(p-np.array([0,lo,0]) for p in h.J[n])
    return h
def b3(p): return Vector((p[0]*.1,-p[2]*.1,p[1]*.1))
