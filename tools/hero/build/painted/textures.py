from PIL import Image, ImageDraw, ImageFilter
import numpy as np
PH='../ph/'; A='../dl/ara3d-data/package/assets/textures/'
def L(n,s=1024): return np.asarray(Image.open(n).convert('RGB').resize((s,s),Image.LANCZOS)).astype(float)/255
def S(a,n,q=88): Image.fromarray((np.clip(a,0,1)*255).astype('u1')).save('out/'+n,quality=q)
def noise(s,f,seed):
    r=np.random.default_rng(seed); o=np.zeros((s,s))
    for k in range(4):
        g=r.random((f*2**k,)*2); g=np.pad(g,((0,1),(0,1)),mode='wrap'); o+=np.asarray(Image.fromarray((g*255).astype('u1')).resize((s,s),Image.BICUBIC)).astype(float)/255/2**k
    return (o-o.min())/(o.max()-o.min())
def tint(src,name,rgb,con=1.0,var=.12,seed=1,s=1024):
    a=L(PH+src+'_d.jpg',s); l=a.mean(2); l=(l/l.mean()-1)*con+1; l=l*(1-var/2+var*noise(s,3,seed)); S(l[...,None]*np.array(rgb),name+'_d.jpg'); 
    for k in 'nr': Image.open(PH+src+f'_{k}.jpg').convert('RGB').resize((s,s),Image.LANCZOS).save(f'out/{name}_{k}.jpg',quality=88)
tint('caban','wool',(.70,.70,.70),1.6,.25,1); tint('rough_linen','linen',(.80,.80,.80),1.8,.18,2); tint('fabric_leather_02','hide',(.72,.72,.72),1.3,.3,3) if 0 else tint('brown_leather','hide',(.72,.72,.72),1.5,.45,3)
tint('bark_brown_02','wood',(.78,.78,.78),1.0,.2,4)
# the border: brass-coloured thread, a running flame between two cords
W,H=1024,160; im=Image.new('L',(W,H),0); d=ImageDraw.Draw(im)
for y in (14,H-14): 
    for x in range(-20,W+20,16): d.line([(x,y+6),(x+12,y-6)],fill=235,width=6)
import math
for k in range(8):
    x0=k*128+64; s=1 if k%2 else -1
    for t in range(-1,2):
        pts=[(x0+t*24+ (10*math.sin(u*3.1)*s+u*t*10), H/2+40-u*(82 if t==0 else 58)) for u in np.linspace(0,1,24)]
        for i,(x,y) in enumerate(pts): r=9*math.sin(min(1,(i+3)/24)*3.14)**.7+1.5; d.ellipse([x-r,y-r,x+r,y+r],fill=215)
    d.arc([x0-60,H/2+18,x0+4,H/2+52],0,180,fill=200,width=6); d.arc([x0-4,H/2+18,x0+60,H/2+52],0,180,fill=200,width=6); d.ellipse([x0+58,H/2-9,x0+70,H/2+3],fill=230)
hh=np.asarray(im.filter(ImageFilter.GaussianBlur(1.6))).astype(float)/255; th=.5+.5*np.sin((np.arange(W)[None]+np.arange(H)[:,None]*1.0)*2*np.pi/8); wv=.5+.5*np.sin(np.arange(W)[None]*2*np.pi/4)*np.sin(np.arange(H)[:,None]*2*np.pi/4)
c=hh[...,None]*np.array([.80,.58,.27])*(.72+.4*th[...,None])+(1-hh[...,None])*np.array([.055,.075,.135])*(.8+.4*wv[...,None]); S(c,'trim_d.png'); z=hh*3+hh*th*.7+wv*.25; gy,gx=np.gradient(z); n=np.dstack([-gx,gy,np.full_like(gx,1.0)]); n/=np.linalg.norm(n,axis=2,keepdims=True); S(n*.5+.5,'trim_n.png'); S(np.dstack([hh*0,.85-.42*hh,hh*.55]),'trim_mr.png')
# skin: only the parts that show matter; warm it, darken the scalp, a day of stubble, and a normal map made from the skin's own detail
s=L(A+'skin_young_caucasian_male2.jpg',2048); g=s.mean(2); b=np.asarray(Image.fromarray((g*255).astype('u1')).filter(ImageFilter.GaussianBlur(5))).astype(float)/255; hp=np.asarray(Image.fromarray((np.clip((g-b)*4+.5,0,1)*255).astype('u1')).filter(ImageFilter.GaussianBlur(.8))).astype(float)/255; gy,gx=np.gradient(hp); r=np.random.default_rng(5).normal(0,1,g.shape); r=np.asarray(Image.fromarray((np.clip(r*.18+.5,0,1)*255).astype('u1')).filter(ImageFilter.GaussianBlur(1.3))).astype(float)/255; ry,rx=np.gradient(r)
n=np.dstack([-(gx*1.6+rx*2.2),(gy*1.6+ry*2.2),np.ones_like(gx)]); n/=np.linalg.norm(n,axis=2,keepdims=True); S(n*.5+.5,'skin_n.jpg'); m=s.mean((0,1)); s=(s-m)*1.12+m; s=s*np.array([1.0,.935,.875]); S(s,'skin_d.jpg',90)
for a,b in (('eyes_blue','eye'),('eyebrows_eyebrow001','brow'),('eyelashes_eyelashes01','lash')): Image.open(A+a+'.png').convert('RGBA').save('out/'+b+'.png')
