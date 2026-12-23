import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter
rng=np.random.default_rng(4); N=1024; al=np.zeros((N,N));co=np.zeros((N,N));he=np.zeros((N,N))
v=np.arange(N)/N
for c in range(4):
    dens=(330,260,190,90)[c]
    for s in range(dens):
        x0=rng.beta(1.6,1.6); end=1-abs(rng.normal(0,.17)) if c<3 else 1-abs(rng.normal(0,.3)); end=min(.995,end); x1=.5+(x0-.5)*rng.uniform(.25,.95)+rng.normal(0,.05); wob=rng.normal(0,.012); ph=rng.uniform(0,6.28)
        xs=(x0+(x1-x0)*v**1.4+wob*np.sin(v*7+ph))*.88+.06; px=(c+xs)*N/4; b=rng.uniform(.5,1.12)*(1+.12*np.sin(v*5+ph)); w=rng.uniform(.8,1.7)*np.clip((end-v)/.22,0,1)**.6; h=rng.uniform(.2,1)
        ok=(v<end)&(w>.05); 
        for d in range(-2,4):
            ix=np.floor(px).astype(int)+d; a=np.clip(w+.5-abs(ix+.5-px),0,1)*ok; g=(ix>=c*N//4)&(ix<(c+1)*N//4); r=np.where(g)[0]; i=ix[r]; q=a[r]
            up=h>=he[r,i]-.25; q=q*up; co[r,i]=co[r,i]*(1-q)+b[r]*q; he[r,i]=np.maximum(he[r,i],h*q); al[r,i]=np.maximum(al[r,i],q)
root=np.clip(v/.05,0,1)[:,None]; al*=root**.5; bl=gaussian_filter(co*al,3)/np.maximum(gaussian_filter(al,3),1e-3); co=np.where(al>.05,co,bl); co*=(.55+.5*np.clip(v*1.6,0,1))[:,None]
im=np.dstack([np.clip(co*170,0,255)]*3+[al*255]).astype('u1'); Image.fromarray(im).save('tex/hair.png')
hh=gaussian_filter(he*al,.7); gx=np.gradient(hh,axis=1)*2.2; n=np.dstack([-gx,np.zeros_like(gx),np.ones_like(gx)]); n/=np.linalg.norm(n,axis=2,keepdims=True); Image.fromarray(((n*.5+.5)*255).astype('u1')).save('tex/hair_n.png')
