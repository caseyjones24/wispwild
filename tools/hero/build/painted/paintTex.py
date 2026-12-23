import sys,numpy as np
from PIL import Image
from scipy.ndimage import uniform_filter as u, gaussian_filter as g
W='/home/user/wispwild/assets/hero/'; O=sys.argv[1]
def kuw(a,r):   # each pixel takes the calmest of the eight patches round it: flat strokes with clean edges
    L=a.mean(2); best=None; out=None
    for dy,dx in ((1,1),(1,-1),(-1,1),(-1,-1),(1.4,0),(-1.4,0),(0,1.4),(0,-1.4)):
        sh=(int(dy*r),int(dx*r)); m=u(L,2*r+1,mode='wrap'); v=u(L*L,2*r+1,mode='wrap')-m*m; v=np.roll(v,sh,(0,1)); c=np.stack([np.roll(u(a[...,k],2*r+1,mode='wrap'),sh,(0,1)) for k in range(3)],2)
        if best is None: best=v;out=c
        else: w=v<best; best=np.where(w,v,best); out=np.where(w[...,None],c,out)
    return out
def L(n,s): return np.asarray(Image.open(W+n).convert('RGB').resize((s,s),Image.LANCZOS)).astype(float)/255
def S(a,n): Image.fromarray((np.clip(a,0,1)*255).astype('u1')).save(f'{O}/{n}',quality=90)
for n,r,con in (('wool',9,.45),('linen',8,.6),('hide',7,1.2),('wood',7,1.15)):
    a=L(n+'_d.jpg',512); m=a.mean((0,1)); a=np.stack([g(a[...,k],2,mode='wrap') for k in range(3)],2); a=kuw(a,r); a=(a-a.mean((0,1)))*con+m; S(a,n+'_d.jpg')
    z=a.mean(2); gy,gx=np.gradient(g(z,1.2,mode='wrap')); q=np.dstack([-gx*14,gy*14,np.ones_like(gx)]); q/=np.linalg.norm(q,axis=2,keepdims=True); S(q*.5+.5,n+'_n.jpg'); S(np.full((64,64,3),.8),n+'_r.jpg')
s=L('skin_d.jpg',2048); k=kuw(np.stack([g(s[...,c],3) for c in range(3)],2),11); m=np.median(k.reshape(-1,3),0); k=(k-m)*.85+m; S(k*np.array([1.06,1.0,.95]),'skin_d.jpg'); S(np.full((64,64,3),(.5,.5,1.)),'skin_n.jpg')
