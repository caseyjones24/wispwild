# the head an artist made (VRoid Project's HairSample_Male, CC0), set on this body, with a hood shaped round its hair
import numpy as np,math; from vrm import V; from garments import *
FUN={'Fcl_MTH_Fun':.38,'Fcl_BRW_Fun':.25,'Fcl_EYE_Fun':.12}
RX,RZ,CZ=.158,.160,1.668
def shape(a,v):   # a point of the hood: blender axes, front is -y
    s_,c_=math.sin(a),math.cos(a); c_=math.copysign(abs(c_)**(.86 if s_>0 else .62),c_); k=math.sqrt(max(0,1-max(0,(v-.30)/.70)**2.4)); rx=RX*k; rz=RZ*k; y=-.098+.262*v; zc=CZ-.02*v-.05*v*v
    if s_<0: rz*=1.30-.30*v; rx*=1+.10*(-s_)
    fold=1+.026*math.sin(a*7+v*9)*min(1,.35+v*3)*(1-v)+.018*math.sin(a*3-v*14)-.050*math.exp(-((v-.55-.10*c_)/.055)**2)*max(0,.35+s_)-.040*math.exp(-((v-.80+.12*c_)/.05)**2)*(s_>-.6)+.030*math.sin(a*5+v*6)*v*(1-v)*4*max(0,-s_+.3)+.075*math.exp(-(c_/.30)**2)*(1-.5*v)*(s_>0); lip=.009*math.exp(-(v/.05)**2)
    return Vector((c_*(rx*fold+lip),y+.03*max(0,-s_)-.016*max(0,s_)*(1-v),zc+s_*(rz*fold+lip)+.012*max(0,s_)*math.sin(min(1,v*1.4)*3.14)))
def load(J):
    v=V('../vr/hair.glb'); j=v.j; hj=J['neck02'][0]; top=J['head'][0]; print('neck02',hj,'head',top); off=np.array([0,top.z-1.545,-top.y-.006+.004]); parts=[]
    box={'Face_00_SKIN':(0,0,.5,.5),'EyeIris':(.5,0,.5,.25),'EyeHighlight':(.5,.25,.5,.25),'EyeWhite':(.5,.5,.5,.25),'FaceBrow':(0,.5,.5,.125),'FaceEyeline':(0,.625,.5,.125),'FaceMouth':(0,.75,.25,.25)}
    order={'EyeIris':0,'EyeHighlight':1,'FaceEyeline':2,'FaceBrow':3}; alpha=[]; hairpts=[]
    tn=None
    for m in j['meshes']:
        for p in m['primitives']:
            mt=j['materials'][p['material']]['name']; at=p['attributes']; q=v.acc(at['POSITION']).astype(float); n=v.acc(at['NORMAL']).astype(float); uv=v.acc(at['TEXCOORD_0']).astype(float); T=v.acc(p['indices'])[:,0].reshape(-1,3).astype(int)
            if m['name'][0]=='F':
                tn=tn or [x.split('Face.M_F00_000_00_')[-1] for x in (m.get('extras') or p['extras'])['targetNames']]
                for k,w in FUN.items(): q+=w*v.acc(p['targets'][tn.index(k)]['POSITION'])
            u=np.unique(T); re=-np.ones(len(q),int)
            if m['name'][0]=='B':
                if 'Body_00_SKIN' not in mt: continue
                c=q[T].mean(1); lo=q[T].min(1)[:,1]; isneck=(c[:,1]>1.455)&(np.abs(q[T][:,:,0]).max(1)<.078)&(lo<1.60)&(c[:,1]<1.60); back=q[u][:,1].min()>1.5
                if back: kn='hairv'; uv[:]=(.75,.9)
                else:
                    T=T[isneck]; kn='face'; uv[:]=(.5*.5,.40)
                    if not len(T): continue
                col=np.full((len(q),3),.55 if back else .80)
            elif m['name'][0]=='H':
                if q[T][:,:,1].max()>1.785: print('dropped strand',q[np.unique(T)].max(0)); continue
                kn='hairv'; col=np.repeat((.62+.38*np.clip((q[:,1]-1.53)/.2,0,1))[:,None],3,1)
            else:
                key=next((k for k in box if k in mt),None)
                if not key: continue
                b=box[key]; uv=np.c_[b[0]+np.clip(uv[:,0],0,1)*b[2],b[1]+np.clip(uv[:,1],0,1)*b[3]]; kn='faceA' if key in order else 'face'; col=np.ones((len(q),3))
            if m['name'][0]!='H':   # a man's jaw and neck, a touch broader and squarer than the pretty original
                g=np.clip((1.590-q[:,1])/.055,0,1); g=g*g*(3-2*g); q[:,0]*=1+.085*g
                if m['name'][0]=='B': q[:,0]*=1.10
            if 'FaceBrow' in mt: yc=q[:,1].mean(); q[:,1]=yc-.002+(q[:,1]-yc)*1.0; n0=len(q); q=np.r_[q,q+[0,.0022,-.0003],q+[0,.0042,-.0006]]; n=np.r_[n,n,n]; uv=np.r_[uv,uv,uv]; col=np.r_[col,col,col]; T=np.r_[T,T+n0,T+2*n0]
            u=np.unique(T); re=-np.ones(len(q),int); re[u]=np.arange(len(u)); T=re[T]; q=q[u]*[-1,1,-1]+off; n=n[u]*[-1,1,-1]; uv=np.c_[uv[u][:,0],1-uv[u][:,1]]; col=col[u]
            if kn=='hairv':   # whatever is behind the hood's rim is tucked inside it
                for i,(x,y,z) in enumerate(q):
                    by=-z; vv=(by+.098)/.262
                    if vv<=-.02: continue
                    vv=min(max(vv,0),.985); a=math.atan2((y-CZ)/RZ,x/RX); e=shape(a if a>-math.pi/2 else a+2*math.pi,vv); r=math.hypot(x,y-CZ); R=math.hypot(e.x,e.z-CZ)-.012
                    if r>R: q[i,0]=x*R/r; q[i,1]=CZ+(y-CZ)*R/r
                    if by>.140: q[i,2]=-.140
            it=(kn,q,n,uv,col,T)
            if kn=='faceA': alpha.append((order[key],it))
            else: parts.append(it)
    parts+=[x for _,x in sorted(alpha,key=lambda t:t[0])]
    R=[]; na=72; nv=30
    for i in range(nv):
        w=i/(nv-1); g=62+28*min(1,w*1.6); R.append([shape(math.radians(-g+(180+2*g)*k/(na-1)),w) for k in range(na)])
    return {'parts':parts,'hood':grid('hood',R)}
