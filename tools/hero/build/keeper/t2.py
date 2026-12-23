import sys; sys.path.insert(0,'/tmp/claude-0/s/248805964068/scratchpad/hero')
from body import *
k=int(sys.argv[-1])
V=[{},
 {'eyes/@eye-scale-incr':.45,'eyes/@eye-height2-incr':.25,'head/head-oval':.4,'chin/chin-width-decr':.3,'nose/nose-scale-horiz-decr':.35,'nose/nose-scale-depth-decr':.25,'nose/nose-hump-decr':.3,'mouth/mouth-scale-horiz-decr':.15,'cheek/@cheek-bones-incr':.35,'chin/chin-prominent-incr':.15,'head/head-fat-decr':.35,'eyebrows/eyebrows-trans-down':.25},
 {'eyes/@eye-scale-incr':.8,'head/head-invertedtriangular':.45,'chin/chin-width-decr':.45,'chin/chin-bones-decr':.3,'nose/nose-scale-horiz-decr':.55,'nose/nose-scale-depth-decr':.4,'nose/nose-hump-decr':.4,'nose/nose-point-up':.25,'mouth/mouth-scale-horiz-decr':.3,'cheek/@cheek-bones-incr':.4,'head/head-fat-decr':.45,'head/head-age-decr':.3,'ears/@ear-shape-pointed':.5},
 {'eyes/@eye-scale-incr':.35,'chin/chin-jaw-drop-incr':.2,'head/head-rectangular':.35,'chin/chin-bones-incr':.35,'chin/chin-prominent-incr':.3,'nose/nose-scale-horiz-decr':.25,'nose/nose-hump-incr':.1,'cheek/@cheek-bones-incr':.5,'head/head-fat-decr':.6,'eyebrows/eyebrows-trans-down':.4,'eyebrows/eyebrows-angle-down':.3}]
bpy.ops.wm.read_factory_settings(use_empty=True)
h=make(V[k]); a=h.a; print(h.v.min(0),h.v.max(0),{j:h.joint(j).round(2).tolist() for j in ('eye.L____head','upperarm01.L____head','wrist.L____head','upperleg01.L____head','foot.L____head') if j in h.meta['joints']})
n=len(h.v); keep=np.arange(n)<13380
print([ (r,int((a['regions']==r).sum())) for r in np.unique(a['regions'])])
ob,_=mesh('body',h.v,np.full(13378,4),a['faceVerts'],a['faceUVs'],a['uvs'],keep); ob.data.materials.append(mat('skin','skin_young_caucasian_male.jpg',rough=.5))
for f,t,al in (('eyes_high-poly','eyes_blue.png',True),('eyebrows_eyebrow001','eyebrows_eyebrow001.png',True),('eyelashes_eyelashes01','eyelashes_eyelashes01.png',True),('hair_short0%d'%(k+1),'hair_short0%d.png'%(k+1),True)):
    m,P,p=h.proxy(f); o,_=mesh(f,P,p['faceSizes'],p['faceVerts'],p['faceUVs'],p['uvs']); o.data.materials.append(mat(f,t,alpha=al,rough=.25 if 'eyes_' in f else .6))
z=h.joint('eye.L____head')[1]*.1; print('eye',z)
render('/tmp/claude-0/s/248805964068/scratchpad/kp/f%d.png'%k,(.28,-1.15,z+.02),(0,-.03,z-.01),w=480,h=600,lens=85)
if k==1: render('/tmp/claude-0/s/248805964068/scratchpad/kp/fb.png',(1.2,-4.6,.4),(0,0,0),w=480,h=600,lens=70)
