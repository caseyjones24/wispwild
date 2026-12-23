# faces drawn, not photographed: shape from targets, colour painted by where a point sits on the face
from body import *
from scipy.spatial import cKDTree
def mag(h,names):
    m=np.zeros(len(h.v))
    for n in names:
        o,c,k=h.tm['targets'][n]; i=np.cumsum(h.t['idx'][o:o+c].astype(int)); d=np.linalg.norm(h.delta(o,c,k),axis=1); m[i]=np.maximum(m[i],d/d.max())
    return m
def headonly(h,name,w,neck=7.35,soft=.5):   # a head target that leaves the body alone; follows the neck so nothing tears
    o,c,k=h.tm['targets'][name]; i=np.cumsum(h.t['idx'][o:o+c].astype(int)); d=np.zeros_like(h.v); d[i]=h.delta(o,c,k); y=h.v[:,1]; hd=h.v[:13380]
    m=np.clip((y-neck)/soft,0,1); m=m*m*(3-2*m); sel=(np.abs(y[:13380]-neck)<.35)&(np.abs(hd[:,0])<1); base=d[:13380][sel].mean(0); h.v+=w*(d-base)*m[:,None]
def biggerhead(h,s,drop=0,neck=7.35,soft=.6):
    y=h.v[:,1]; m=np.clip((y-neck)/soft,0,1); m=m*m*(3-2*m); c=h.v[(np.abs(y-neck)<.3)&(np.abs(h.v[:,0])<1)].mean(0); h.v+=(h.v-c)*(s-1)*m[:,None]; h.v[:,1]-=drop*m
def skincol(h,pal):
    lips=np.clip(mag(h,['mouth/mouth-upperlip-volume-incr','mouth/mouth-lowerlip-volume-incr'])*1.6-.35,0,1)[:13380]; nose=np.clip(mag(h,['nose/nose-point-width-incr'])*1.2-.2,0,1)[:13380]
    v=h.v[:13380]; col=np.tile(np.array(pal['skin'],float),(13380,1)); L=np.array(pal['lip']);B=np.array(pal['blush'])
    for s in 'LR':
        e=h.joint([b for b in h.meta['bones'] if b['name']=='eye.'+s][0]['head']) if not hasattr(h,'J') else h.J['eye.'+s][0]
        for (dx,dy,r,w,C) in ((.10,-.36,.20,.42,B),(0,.0,.30,.22,np.array(pal['lid']))):
            p=e+np.array([dx*(1 if s=='L' else -1),dy,0]); d=np.hypot(v[:,0]-p[0],(v[:,1]-p[1])*1.25); g=np.exp(-(d/r)**2)*w*(v[:,2]>e[2]-.35); col+=(C-col)*g[:,None]
    ears=(np.abs(v[:,0])>.74)&(v[:,1]>h.J['head'][0][1] if hasattr(h,'J') else np.abs(v[:,0])>.74); col[ears]+=(B-col[ears])*.35
    col+=(B-col)*(nose*.30)[:,None]; col+=(L-col)*(lips*pal.get('lipk',.6))[:,None]; return col
PAL={'hero':dict(skin=(.86,.52,.35),blush=(.82,.33,.24),lip=(.66,.27,.22),lid=(.62,.34,.27),lipk=.55),'keeper':dict(skin=(.66,.42,.29),blush=(.70,.27,.19),lip=(.52,.24,.19),lid=(.50,.28,.20),lipk=.4)}
HERO=dict(drop=.17,child=.55,big=1.09,t={'eyes/@eye-scale-incr':1.75,'eyes/@eye-height2-incr':.75,'head/head-scale-vert-decr':.45,'eyes/@eye-corner2-up':.45,'eyes/@eye-trans-out':.35,'eyes/@eye-bag-decr':1,'head/head-age-decr':.6,'head/head-invertedtriangular':.15,'chin/chin-width-decr':.1,'chin/chin-prominent-incr':.2,'chin/chin-height-decr':.2,'chin/chin-cleft-decr':.6,'nose/nose-scale-horiz-decr':.35,'nose/nose-scale-vert-decr':.2,'nose/nose-volume-decr':.2,'mouth/mouth-scale-horiz-decr':.45,'mouth/mouth-laugh-lines-in':-.0,'mouth/mouth-angles-up':.8,'expression/units/caucasian/mouth-corner-puller':.2,'head/head-scale-horiz-decr':.35,'eyebrows/eyebrows-angle-up':.35,'expression/units/caucasian/eye-left-slit':.08,'expression/units/caucasian/eye-right-slit':.08,'neck/neck-scale-horiz-decr':.25})
KEEP=dict(child=.25,big=1.09,t={'macrodetails/caucasian-male-old':.45,'macrodetails/caucasian-male-young':-.45,'eyes/@eye-scale-incr':1.35,'eyes/@eye-corner2-down':.5,'eyes/@eye-height3-decr':.3,'nose/nose-scale-horiz-incr':.45,'nose/nose-volume-incr':.5,'nose/nose-point-down':.2,'cheek/@cheek-volume-incr':.6,'head/head-fat-incr':.35,'mouth/mouth-angles-up':.7,'expression/units/caucasian/mouth-corner-puller':.4,'expression/units/caucasian/eye-left-slit':.3,'expression/units/caucasian/eye-right-slit':.3,'eyebrows/eyebrows-angle-up':.35})
def shape(which):
    F=HERO if which=='hero' else KEEP; h=make(F['t']); headonly(h,'macrodetails/caucasian-male-child',F['child']); headonly(h,'macrodetails/caucasian-male-young',-F['child']); biggerhead(h,F['big'],F.get('drop',0)); return h
