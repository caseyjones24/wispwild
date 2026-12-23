# one sheet for the face: skin, mouth and eye whites (solid), iris, glint, lashes and brows (cut out). Read with -I.
from PIL import Image; import numpy as np,sys
S,O=sys.argv[1],sys.argv[2]; T=lambda i:Image.open(f'{S}/t{i}.png').convert('RGBA'); A=Image.new('RGBA',(2048,2048),(0,0,0,0))
def ramp(im,stops,lo=0,hi=1):
    a=np.asarray(im).astype(float)/255; l=np.clip((a[...,:3].max(-1)-lo)/(hi-lo),0,1); x=[s[0] for s in stops]; o=np.stack([np.interp(l,x,[s[1][k]/255 for s in stops]) for k in range(3)]+[a[...,3]],-1); return Image.fromarray((o*255).astype('u1'))
def solid(im,c): a=np.asarray(im).copy(); a[...,:3]=c; return Image.fromarray(a)
f=T(8).copy(); a=np.asarray(f).astype(float).copy()   # no white dot on the lip, less red round the eyes
y,x=np.mgrid[0:1024,0:1024]; dot=(np.abs(x-512)<40)&(np.abs(y-794)<14); a[dot,:3]=a[812,470,:3]; m=a[...,0:1]; pale=np.array([243,214,186.]); red=np.clip((a[...,0:1]-a[...,1:2]-34)/60,0,1)*(np.abs(y-545)<90)[...,None]*(np.abs(x-512)>70)[...,None]; a[...,:3]+=(pale*.96-a[...,:3])*red*.55
A.paste(Image.fromarray(np.clip(a,0,255).astype('u1')),(0,0))
A.paste(ramp(T(5),[(0,(26,14,8)),(.3,(70,42,20)),(.55,(118,84,36)),(1,(204,170,88))]),(1024,0)); g=np.asarray(T(6)).copy(); g[...,:3]=(255,250,236); A.paste(Image.fromarray(g),(1024,512))
A.paste(T(7),(1024,1024)); b=np.asarray(solid(T(0),(62,34,20))).copy(); b[...,3]=(255*(1-(1-b[...,3]/255.)**3)).astype('u1'); A.paste(Image.fromarray(b),(0,1024)); A.paste(solid(T(13),(38,20,14)),(0,1280)); A.paste(T(4),(0,1536)); A.save(O+'/face.png')
h=ramp(T(20),[(0,(58,39,26)),(.35,(112,75,48)),(.75,(162,111,70)),(1,(202,149,99))],.07,.42); h.save(O+'/hairv.png')
