from PIL import Image,ImageDraw,ImageFilter
import numpy as np,sys
A='dl/ara3d-data/package/assets/textures/'; O=sys.argv[1]; import os; os.makedirs(O,exist_ok=True); N=1024
def eye(name,rim,lo,hi):
    a=Image.open(A+'eyes_blue.png').convert('RGBA').resize((N,N)); al=a.split()[3]; yy,xx=np.mgrid[0:N,0:N].astype(float); out=np.zeros((N,N,3)); out[:]=(.90,.87,.83)
    for cx,cy in ((146/500,350.5/500),(353/500,148.5/500)):
        x=(xx/N-cx)*500;y=(yy/N-cy)*500; d=np.hypot(x,y); sh=np.clip((-y-10)/80,0,1)*(d<140); out*= (1-.38*sh)[...,None]
        ri=98; t=np.clip((y/ri+1)/2,0,1)[...,None]; ir=np.array(lo)*(1-t)+np.array(hi)*t; ir=ir*(1+.10*np.sin(np.arctan2(y,x)*22))[...,None]; ring=np.clip((d-ri*.80)/(ri*.12),0,1)[...,None]; ir=ir*(1-ring)+np.array(rim)*ring
        pu=np.clip((42-d)/3,0,1)[...,None]; ir=ir*(1-pu)+np.array((.03,.03,.05))*pu; m=np.clip((ri-d)/2.5,0,1)[...,None]; out=out*(1-m)+ir*m
        for hx,hy,hr,k in ((-30,-22,17,1),(30,38,8,.6)): w=np.clip((hr-np.hypot(x-hx,y-hy))/2.5,0,1)[...,None]*k; out=out*(1-w)+w
    im=Image.fromarray((np.clip(out,0,1)*255).astype('u1')); im.putalpha(al.point(lambda v:255 if v>20 else 0)); im.save(f'{O}/{name}.png')
eye('eye',(.04,.10,.20),(.07,.22,.42),(.30,.62,.80)); eye('eye_k',(.12,.07,.03),(.22,.15,.07),(.62,.46,.20))
def solid(src,dst,bl,th,grow=0):
    a=np.asarray(Image.open(A+src).convert('RGBA').split()[3].filter(ImageFilter.GaussianBlur(bl))).astype(float)/255; m=np.clip((a-th)/.06+.5,0,1); im=np.zeros((*m.shape,4),'u1'); im[...,:3]=255; im[...,3]=(m*255); Image.fromarray(im).save(f'{O}/{dst}')
solid('eyebrows_eyebrow001.png','brow.png',8,.10)
from scipy.ndimage import binary_closing as bc,binary_opening as bo,gaussian_filter as gf
a=np.asarray(Image.open(A+'eyelashes_eyelashes01.png').convert('RGBA').split()[3])>60
yy,xx=np.mgrid[-15:16,-15:16]; D=xx**2+yy**2<=225; a=np.pad(a,40); m=bc(a,D); yy,xx=np.mgrid[-7:8,-7:8]; m=bo(m,xx**2+yy**2<=49); m=m[40:-40,40:-40].astype(float); m[300:]=0; m=gf(m,3)>.72;m=m.astype(float); g_=np.mgrid[0:512,0:512]; m[(g_[0]>262)&(g_[1]>150)]=0   # a drawn line along the upper lid, no lower lashes
m=np.clip((gf(m,2)-.5)*4+.5,0,1); im=np.zeros((512,512,4),'u1'); im[...,:3]=255; im[...,3]=m*255; Image.fromarray(im).save(f'{O}/lash.png')
