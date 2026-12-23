from mhlib import *
M='macrodetails/'
def lr(h,n,w):
    for s in 'lr': h.add(n.replace('@',s+'-'),w)
def make(face=None):
    h=MH(); T=h.tm['targets']
    h.add(M+'caucasian-male-young',.8); h.add(M+'asian-male-young',.2)
    def tri(n,w):
        for c in (n,): 
            if c in T: h.add(c,w)
            else: print('MISSING',c)
    tri(M+'universal-male-young-maxmuscle-averageweight',.45); tri(M+'universal-male-young-averagemuscle-averageweight',.55)
    tri(M+'proportions/male-young-averagemuscle-averageweight-idealproportions',.75)
    for n,w in (face or {}).items():
        try: lr(h,n,w) if '@' in n else h.add(n,w)
        except KeyError: print('MISSING',n)
    return h
