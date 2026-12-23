import sys; sys.path.insert(0,'/tmp/claude-0/s/248805964068/scratchpad/hero')
from mhlib import *
bpy.ops.wm.read_factory_settings(use_empty=True)
h=MH(); T=h.tm['targets']; print(list(h.raw)); 
print([k for k in T if k.startswith('macro')][:12],len(T)); print(sorted({k.split('/')[0] for k in T}))
for z in (False,True):
    h.zz=z; o,n,k=T['armslegs/l-foot-scale-incr']; d=h.delta(o,n,k); print(z,d[:3],abs(d).max())
print(h.base.min(0),h.base.max(0))
