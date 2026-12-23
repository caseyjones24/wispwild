import sys; sys.path.insert(0,'.')
from garments import *
bpy.ops.wm.read_factory_settings(use_empty=True); h=posed()
for i in range(1,7):
    f='shoes_shoes0%d'%i; m,P,p=h.proxy(f); o,_=mesh(f,P,p['faceSizes'],p['faceVerts'],p['faceUVs'],p['uvs']); print(f,len(o.data.vertices),m['material'].get('diffuse'),max(v.co.z for v in o.data.vertices)); o.data.materials.append(mat(f,m['material']['diffuse'],rough=.5)); o.location=((i%3)*.55,0,-(i//3.01)*.4)
render('/tmp/claude-0/s/248805964068/scratchpad/hp/sh.png',(1.9,-2.6,.9),(.55,0,-.1),w=900,h=600,lens=75,spp=16)
