import sys,time; sys.path.insert(0,'.')
from garments import *
P='/tmp/claude-0/s/248805964068/scratchpad/hero/'
t0=time.time(); h=posed(); bpy.ops.wm.open_mainfile(filepath=P+'s2.blend'); D=bpy.data.objects; body,tr,sh,tu,sk=[D[n] for n in ('body','trousers','shirt','tunic','skirt')]
J={n:(b3(p),b3(q)) for n,(p,q) in h.J.items()}
def seg(p,a,b):
    d=b-a; return (p-a).dot(d)/d.length_squared
def ringpath(c,no,T,off=0,n=96,back=.8):
    c=Vector(c);no=Vector(no).normalized();u=no.cross(Vector((0,1,0)) if abs(no.y)<.9 else Vector((1,0,0))).normalized();w=no.cross(u); r=[]
    for i in range(n):
        d=u*math.cos(6.28318*i/n)+w*math.sin(6.28318*i/n); q=T.ray_cast(c+d*back,-d,back); r.append(back-q[3] if q[0] else None)
    g=[x for x in r if x is not None]; r=[x if x is not None else sum(g)/len(g) for x in r]
    for _ in range(3): r=[max(r[i],(r[i-1]+r[i]+r[(i+1)%n])/3) for i in range(n)]
    for _ in range(3): r=[(r[i-1]+r[i]*2+r[(i+1)%n])/4 for i in range(n)]
    return [c+(u*math.cos(6.28318*i/n)+w*math.sin(6.28318*i/n))*(r[i]+off) for i in range(n)]
parts=[]
def strap(name,c,no,T,w,t,off=.001,back=.8,n=96):
    p=ringpath(c,no,T,off,n,back); c=Vector(c); no=Vector(no).normalized(); o=band(name,p,w,t,nrm=lambda q:(q-c)-no*(q-c).dot(no),n=n); parts.append(o); return o,p
def torusrect(name,c,fw,up,w,hh,r,pin_=True):
    """a buckle: a rounded frame with a tongue"""
    c=Vector(c);fw=Vector(fw).normalized();up=Vector(up).normalized();s=up.cross(fw).normalized(); V=[]
    N=40;pts=[]
    for i in range(N):
        a=6.28318*i/N; x=math.copysign(abs(math.cos(a))**.45,math.cos(a))*w/2; y=math.copysign(abs(math.sin(a))**.45,math.sin(a))*hh/2; pts.append(c+s*x+up*y)
    R=[]
    for k in range(10):
        b=6.28318*k/10; R.append([p+((p-c).normalized()*math.cos(b)*1.15+fw*math.sin(b))*r for p in pts])
    R.append(R[0]); o=grid(name,R,True); parts.append(o)
    if pin_:
        q=[[c-s*(w/2)*(1-2*i/8)+fw*(r*1.1+.002*math.sin(i/8*3.14))+(up*math.cos(b)+fw*math.sin(b))*r*.62 for b in [6.28318*k/8 for k in range(8)]] for i in range(9)]; parts.append(grid(name+'_t',q,True))
    return o
def dome(name,c,fw,r,hgt):
    c=Vector(c);fw=Vector(fw).normalized();u=fw.orthogonal().normalized();w=fw.cross(u); R=[[c+(u*math.cos(a)+w*math.sin(a))*r*math.cos(b)+fw*hgt*math.sin(b) for a in [6.28318*k/12 for k in range(12)]] for b in (0,.35,.8,1.2,1.5)]; o=grid(name,R,True); parts.append(o); return o
# boots: the shoe, then a soft shaft that slumps at the ankle, a cuff and straps
m,Pp,p=h.proxy('shoes_shoes05'); shoe,_=mesh('L2_shoe',Pp,p['faceSizes'],p['faceVerts'],p['faceUVs'],p['uvs']); 
bm=bmesh.new(); bm.from_mesh(shoe.data); bmesh.ops.bisect_plane(bm,geom=bm.verts[:]+bm.edges[:]+bm.faces[:],plane_co=(0,0,.105),plane_no=(0,0,1),clear_outer=True); bm.to_mesh(shoe.data); bm.free()
for v in shoe.data.vertices: v.co.z=max(v.co.z,-.012)
boxuv(shoe); parts.append(shoe)
lg=cut(body,'L2_shaft',lambda p:.06<p.z<.47,[((0,0,.44),(0,0,1)),((0,0,.075),(0,0,-1))],off=.02,subs=0,smooth=10) if 0 else None
for s in 'LR':
    k=J['lowerleg01.'+s][0]; f=J['foot.'+s][0]; T=tree(tr,body,shoe); R=[]
    for i in range(26):
        v=i/25; z=.066+(.455-.066)*v; c=f.lerp(k,seg(Vector((0,0,z)),Vector((0,0,f.z)),Vector((0,0,k.z)))); c.z=z; pth=ringpath(c,(0,0,1),T,.009+.004*math.sin(v*3.1),48,.13 if z>.12 else .155); R.append(pth)
    o=grid('L2_shaft'+s,R,True); cloth(o,[tr,body],pin=lambda c:1 if c.z<.082 or c.z>.445 else 0,frames=22,shrink=-.12,mass=.3,stiff=14,bend=.8,gap=.004); parts.append(o)
    Tb=tree(o,tr); c=f.lerp(k,.86); R=[]
    for i,(z,of) in enumerate(((.452,.002),(.462,.007),(.460,.013),(.44,.015),(.41,.015),(.385,.013),(.381,.009),(.386,.004))):
        c2=c.copy();c2.z=min(z,.44); R.append([Vector((q.x,q.y,z-.018*math.cos(math.atan2(q.x-c.x,-(q.y-c.y)))*(i>2))) for q in ringpath(c2,(0,0,1),Tb,of,48,.16)])
    parts.append(grid('L1_cuff'+s,R,True))
    for z in (.30,.155):
        c=f.lerp(k,seg(Vector((0,0,z)),Vector((0,0,f.z)),Vector((0,0,k.z)))); c.z=z; sg=1 if s=='L' else -1; _,pp=strap(f'L1_bst{s}{z}',c,(0,.12,1),Tb,.022,.004,.002,.16,56); q=max(pp,key=lambda q:q.x*sg*.8-q.y); torusrect(f'G_bb{s}{z}',q+(q-c).normalized()*.006,(q.x-c.x,q.y-c.y,0),(0,0,1),.024,.031,.0026)
    # bracers
    A,B=J['lowerarm01.'+s][0],J['wrist.'+s][0]; ax=(B-A).normalized(); Ta=tree(sh,body); R=[]
    for i in range(16):
        v=i/15; q=A.lerp(B,.42+.53*v); R.append(ringpath(q,ax,Ta,.004+.006*(1-v)+(.004 if i in(0,15) else 0),40,.10))
    # a clean cone rather than the creases below it
    rr=[[ (R[i][j]-A.lerp(B,.42+.53*i/15)).length for j in range(40)] for i in range(16)]; e0=np.array(rr[0]);e1=np.array(rr[15]);R2=[]
    for i in range(16):
        v=i/15; q=A.lerp(B,.42+.53*v); L=np.maximum(e0*(1-v)+e1*v,np.array(rr[i])*.97); L=np.convolve(np.r_[L[-3:],L,L[:3]],np.ones(5)/5,'same')[3:-3]; R2.append([q+(R[i][j]-q).normalized()*L[j] for j in range(40)])
    br=grid('L2_brac'+s,R2,True); parts.append(br); solid(br,.003,1); Tc=tree(br)
    for v,nm in ((.06,'G_brim'),(.94,'G_brim2')): strap(nm+s,A.lerp(B,.42+.53*v),ax,Tc,.010,.003,.0,.12,56)
    for v in (.33,.66):
        c=A.lerp(B,.42+.53*v); _,pp=strap(f'L1_brs{s}{v}',c,ax,Tc,.016,.003,.0,.12,48); q=max(pp,key=lambda q:q.x*(1 if s=='L' else -1)); torusrect(f'G_br{s}{v}',q+(q-c).normalized()*.005,q-c,ax,.017,.023,.0022)
print('boots',time.time()-t0)
# belts
Tw=tree(tu,sk); c=(0,0,1.012); _,pp=strap('L1_belt',c,(0,-.02,1),Tw,.05,.006,.002,.5,140); q=min(pp,key=lambda q:q.y+abs(q.x)*2); torusrect('G_buckle',q+Vector((0,-.012,0)),(0,-1,0),(0,0,1),.05,.062,.0042)
for i in range(0,140,7):
    d=(pp[i]-Vector(c)); d.z=0
    if abs(pp[i].x)>.05 or pp[i].y>0: dome(f'G_st{i}',pp[i]+d.normalized()*.0075,d,.0042,.003)
c2=Vector((0,0,.975)); _,p2=strap('L1_belt2',c2,(-.22,-.03,1),Tw,.034,.005,.008,.5,140); q=min(p2,key=lambda q:q.y+abs(q.x+.07)*2); torusrect('G_buckle2',q+Vector((0,-.010,0)),(q.x,q.y*1.5,0),(-.22,0,1),.036,.044,.0034)
# baldric from the right shoulder to the left hip
Tt=tree(tu); cb=Vector((.0,-.005,1.235)); _,p3=strap('L2_bald',cb,(.62,0,.60),Tt,.044,.005,.002,.6,150); q=min(p3,key=lambda q:q.y+abs(q.z-1.30)*2+abs(q.x+.06)); torusrect('G_bald',q+Vector((0,-.010,0)),(0,-1,.05),(.7,0,.7),.046,.054,.0036)
# pouches on the belt
def pouch(nm,c,d,w,hh,dp):
    c=Vector(c); d=Vector(d).normalized(); s=Vector((0,0,1)).cross(d).normalized(); R=[]
    for i,(y,k,g) in enumerate(((-.5,.55,.5),(-.47,.9,.86),(-.3,1.04,1.08),(0,1.05,1.12),(.3,1,.98),(.46,.94,.78),(.5,.86,.6))):
        R.append([c+Vector((0,0,y*hh))+s*(math.copysign(abs(math.cos(a))**.6,math.cos(a))*w/2*k)+d*(math.copysign(abs(math.sin(a))**.6,math.sin(a))*dp/2*g+dp/2) for a in [6.28318*j/36 for j in range(36)]])
    R=[[c+Vector((0,0,-.5*hh))+d*dp*.5]*36]+R+[[c+Vector((0,0,.5*hh))+d*dp*.5]*36]; parts.append(grid(nm,R,True))
    fl=[]
    for i in range(12):
        v=i/11; y=.5-.0*v; row=[]
        for j in range(15):
            u=j/14*2-1; ww=w*.54*(1-.12*max(0,v-.6)*u*u); z=.53*hh if v<.3 else .53*hh-(v-.3)/.7*hh*(.72-.2*u*u); o_=dp*(v/.3)*1.12 if v<.3 else dp*(1.13+.05*math.sin((v-.3)*4)); row.append(c+Vector((0,0,z))+s*u*ww+d*(o_-abs(u)**4*dp*.12))
        fl.append(row)
    o=grid(nm.replace('L2','L1')+'_flap',fl); solid(o,.003,1); parts.append(o); dome('G_'+nm,c+d*dp*1.2+Vector((0,0,-.10*hh)),d,.008,.005)
i=min(range(140),key=lambda i:(p2[i]-Vector((.19,-.03,.95))).length); d=p2[i]-c2;d.z=0; pouch('L2_pouch',p2[i]+Vector((0,0,-.045)),d,.10,.105,.045)
# layered leather guard on the left shoulder
A,B=J['upperarm01.L'][0],J['lowerarm01.L'][0]; ax=(B-A).normalized(); Ts=tree(sh,tu)
for k in range(4):
    R=[]
    for i in range(9):
        v=i/8; row=[]
        for j in range(29):
            a=math.radians(-104+208*j/28); q=A+ax*(-.052+k*.040+v*.062+.012*math.cos(a)*v); u=(Vector((0,0,1))-ax*ax.z).normalized() if 0 else Vector((1,0,0)); u=(u-ax*u.dot(ax)).normalized(); w=ax.cross(u); d=u*math.cos(a)+w*math.sin(a)
            r=.082-.0045*k+.007*v+.010*math.sin(v*2.4) if k else .050+.040*math.sin(v*1.57)+.004; row.append(q+d*r)
        R.append(row)
    o=grid(f'L2_paul{k}',R); clear(o,Ts,.007,2); parts.append(o); e=R[-1]; g=grid(f'G_paul{k}',[[ (o.data.vertices[8*29+j].co if t==0 else o.data.vertices[8*29+j].co)+((o.data.vertices[8*29+j].co-(A+ax*(o.data.vertices[8*29+j].co-A).dot(ax))).normalized()*math.cos(b)+ax*math.sin(b))*.0032 for j in range(29)] for t,b in [(z,6.28318*z/7) for z in range(8)]]); parts.append(g); solid(o,.004,-1)
bpy.ops.wm.save_as_mainfile(filepath=P+'s3.blend'); print('belts',time.time()-t0)
cols={'L1':((.09,.045,.022),.5,0),'L2':((.20,.10,.05),.55,0),'G_':((.75,.52,.22),.3,1)}
M={k:mat(k,col=c,rough=r) for k,(c,r,_) in cols.items()}; M['G_'].node_tree.nodes['Principled BSDF'].inputs['Metallic'].default_value=1
for o in parts: setmat(o,M[o.name[:2]])
for o,c in ((tr,(.10,.075,.055)),(sh,(.62,.56,.46)),(tu,(.035,.06,.14)),(sk,(.035,.06,.14))): setmat(o,mat(o.name,col=c,rough=.9))
if len(sys.argv)>1: sys.exit()
render(P+'q1.png',(1.2,-4.6,1.3),(0,0,.9),w=520,h=800,lens=95,spp=16); render(P+'q2.png',(-1.2,4.6,1.3),(0,0,.9),w=520,h=800,lens=95,spp=16); render(P+'q3.png',(.8,-2.4,1.3),(0,0,1.15),w=640,h=800,lens=85,spp=16); print(time.time()-t0)
