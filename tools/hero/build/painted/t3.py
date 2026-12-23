import sys; sys.path.insert(0,'.')
from body import *
h=MH();T=h.tm['targets']
for nm in ('armslegs/l-foot-scale-incr','macrodetails/caucasian-male-young'):
    o,n,k=T[nm]; i=h.t['idx'][o:o+n].astype(int); r=np.stack([h.raw[c][o:o+n] for c in 'xyz'],1); s=((r+32768)&65535)-32768
    print(nm,n,i[:20],i.max(),i.sum(),r[:8].tolist()); 
    for lab,q in (('plain',s),('cum',np.cumsum(s,0)),('zzcum',np.cumsum((r>>1)^-(r&1),0)),('wrapcum',((np.cumsum(r,0)+32768)&65535)-32768)): print(lab,abs(q).max(0),np.abs(np.diff(q,axis=0)).mean())
