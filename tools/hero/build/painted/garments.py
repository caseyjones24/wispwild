from pose import *
import bmesh
from mathutils.bvhtree import BVHTree
SC=lambda:bpy.context.scene
def act(o):
    for x in bpy.context.selected_objects: x.select_set(False)
    o.select_set(True); bpy.context.view_layer.objects.active=o
def apply_mod(o,m): act(o); bpy.ops.object.modifier_apply(modifier=m.name)
def freeze(o):
    dg=bpy.context.evaluated_depsgraph_get(); me=bpy.data.meshes.new_from_object(o.evaluated_get(dg)); o.modifiers.clear(); o.data=me
def tree(*obs):
    V=[];F=[]
    for o in obs:
        n=len(V); V+=[o.matrix_world@v.co for v in o.data.vertices]; F+=[[n+i for i in p.vertices] for p in o.data.polygons]
    return BVHTree.FromPolygons(V,F)
def sub(o,n=1,simple=False):
    m=o.modifiers.new('s','SUBSURF'); m.levels=n; m.subdivision_type='SIMPLE' if simple else 'CATMULL_CLARK'; apply_mod(o,m)
def cut(body,name,test,planes=(),off=.008,subs=1,smooth=6,fn=None,edge=0,quad=0):
    """a garment cut from the body's own surface: the faces that pass test, trimmed by planes, smoothed and pushed out"""
    me=body.data.copy(); o=bpy.data.objects.new(name,me); SC().collection.objects.link(o); me.materials.clear()
    bm=bmesh.new(); bm.from_mesh(me)
    bmesh.ops.delete(bm,geom=[f for f in bm.faces if not (test(f.calc_center_median(),f) if test.__code__.co_argcount==2 else test(f.calc_center_median()))],context='FACES')
    for co,no in planes: bmesh.ops.bisect_plane(bm,geom=bm.verts[:]+bm.edges[:]+bm.faces[:],plane_co=co,plane_no=no,clear_outer=True)
    # keep the biggest piece
    seen=set();best=[]
    for f in bm.faces:
        if f in seen: continue
        st=[f];seen.add(f);isl=[]
        while st:
            g=st.pop();isl.append(g)
            for e in g.edges:
                for q in e.link_faces:
                    if q not in seen: seen.add(q);st.append(q)
        if len(isl)>len(best): best=isl
    b=set(best); bmesh.ops.delete(bm,geom=[f for f in bm.faces if f not in b],context='FACES')
    for _ in range(smooth): bmesh.ops.smooth_vert(bm,verts=[v for v in bm.verts if not v.is_boundary],factor=.5,use_axis_x=True,use_axis_y=True,use_axis_z=True)
    B=[v for v in bm.verts if v.is_boundary]
    for _ in range(edge):
        Q={v:sum((e.other_vert(v).co for e in v.link_edges if e.is_boundary),Vector())/2 for v in B}
        for v,q in Q.items(): v.co=v.co.lerp(q,.5)
    bm.normal_update()
    N={v:v.normal.copy() for v in bm.verts}
    for v,n in N.items(): v.co+=n*(off if fn is None else fn(v.co,n))
    bm.to_mesh(me); bm.free()
    if quad: act(o); bpy.ops.object.quadriflow_remesh(target_faces=quad,use_preserve_boundary=True,use_mesh_symmetry=False,seed=1)
    if subs: sub(o,subs)
    clear(o,tree(body),.004); shade(o); return o
def clear(o,T,gap,it=2):
    """push anything that dips under a surface back out of it"""
    for _ in range(it):
        for v in o.data.vertices:
            p,n,i,d=T.find_nearest(v.co)
            if p is None: continue
            s=(v.co-p).dot(n)
            if s<gap and d<.06: v.co+=n*(gap-s)
def cloth(o,col,pin=None,frames=40,mass=.3,stiff=15,bend=.5,shrink=0,press=0,gap=.004,self_=True,quality=6,grav=1,stitch=False):
    S=SC(); hid=[]
    if pin is not None:
        g=o.vertex_groups.new(name='pin')
        for v in o.data.vertices:
            w=pin(v.co)
            if w>0: g.add([v.index],w,'REPLACE')
    for c in col:
        m=c.modifiers.new('col','COLLISION'); c.collision.thickness_outer=gap; c.collision.cloth_friction=8
    m=o.modifiers.new('cl','CLOTH'); s=m.settings; s.quality=quality; s.mass=mass; s.tension_stiffness=s.compression_stiffness=stiff; s.shear_stiffness=stiff*.5; s.bending_stiffness=bend; s.shrink_min=shrink; s.effector_weights.gravity=grav; s.air_damping=2
    if press: s.use_pressure=True; s.uniform_pressure_force=press
    if pin is not None: s.vertex_group_mass='pin'
    c=m.collision_settings; c.distance_min=gap; c.use_self_collision=self_; c.self_distance_min=gap*.8; c.collision_quality=3
    m.point_cache.frame_start=1; m.point_cache.frame_end=frames+1; S.frame_start=1; S.frame_end=frames+1
    for f in range(1,frames+1): S.frame_set(f)
    freeze(o)
    for c in col: c.modifiers.clear()
    S.frame_set(1); o.vertex_groups.clear()
def shade(o):
    o.data.polygons.foreach_set('use_smooth',[True]*len(o.data.polygons))
def solid(o,t=.003,off=-1):
    m=o.modifiers.new('so','SOLIDIFY'); m.thickness=t; m.offset=off; m.use_rim=True; apply_mod(o,m)
def loops(o,m=0):
    """boundary loops as ordered vertex index lists"""
    bm=bmesh.new(); bm.from_mesh(o.data); E={}
    for e in bm.edges:
        if e.is_boundary: a,b=e.verts[0].index,e.verts[1].index; E.setdefault(a,[]).append(b); E.setdefault(b,[]).append(a)
    bm.free(); out=[]; seen=set()
    for s in E:
        if s in seen: continue
        L=[s];seen.add(s);c=s
        while True:
            n=[x for x in E[c] if x not in seen]
            if not n: break
            c=n[0];seen.add(c);L.append(c)
        out.append(L)
    return out
def resamp(P,n,closed=False):
    P=[Vector(p) for p in P]; 
    if closed: P=P+[P[0]]
    d=[0]
    for a,b in zip(P,P[1:]): d.append(d[-1]+(b-a).length)
    T=np.linspace(0,d[-1],n+1)[:-1] if closed else np.linspace(0,d[-1],n)
    A=np.array(P); return [Vector([np.interp(t,d,A[:,k]) for k in range(3)]) for t in T],d[-1]
def grid(name,R,closed=False,uv=None):
    """rows of points to a quad sheet; uv in metres"""
    n=len(R);m=len(R[0]); V=[p for r in R for p in r]; F=[];U=[]
    du=[0]; mid=R[n//2]
    for j in range(m if closed else m-1): du.append(du[-1]+(mid[(j+1)%m]-mid[j]).length)
    dv=[0]
    for i in range(n-1): dv.append(dv[-1]+sum((R[i+1][j]-R[i][j]).length for j in range(0,m,max(1,m//6)))/len(range(0,m,max(1,m//6))))
    for i in range(n-1):
        for j in range(m if closed else m-1):
            k=(j+1)%m; F.append((i*m+j,i*m+k,(i+1)*m+k,(i+1)*m+j)); q=((j,i),(j+1,i),(j+1,i+1),(j,i+1)); U+=[(du[a],dv[b]) if uv is None else uv(a/(m if closed else m-1),b/(n-1),du[a],dv[b]) for a,b in q]
    me=bpy.data.meshes.new(name); me.from_pydata(V,[],F); l=me.uv_layers.new(name='UVMap'); l.data.foreach_set('uv',np.array(U,'f4').ravel()); o=bpy.data.objects.new(name,me); SC().collection.objects.link(o); shade(o); return o
def boxuv(o,frame=None):
    """fabric mapped in metres, from the side each face looks to; frame turns it to a limb's own axes"""
    me=o.data; l=me.uv_layers.active or me.uv_layers.new(name='UVMap'); M=frame or Matrix.Identity(3); Mi=M.transposed()
    for p in me.polygons:
        n=Mi@p.normal
        for li in p.loop_indices:
            c=Mi@me.vertices[me.loops[li].vertex_index].co; l.data[li].uv=(c.x*(-1 if n.y>0 else 1)+.37,c.z) if abs(n.y)>=abs(n.x)*.9 else (c.y*(1 if n.x>0 else -1),c.z)
def setmat(o,m): o.data.materials.clear(); o.data.materials.append(m)
def band(name,P,w,t,closed=True,nrm=None,n=96,rows=(-.5,-.42,.42,.5),bulge=.35,uvs=1.0):
    """a strap: a strip that follows points P, width w, thickness t, facing nrm(p)"""
    P,L=resamp(P,n,closed); R=[]
    for i,p in enumerate(P):
        a=P[(i-1)%n] if closed or i>0 else p; b=P[(i+1)%n] if closed or i<n-1 else p; tg=(b-a).normalized(); nn=nrm(p).normalized(); s=tg.cross(nn).normalized(); nn=s.cross(tg)
        prof=[(-.5,0),(-.5,.75),(-.4,1),(0,1+bulge*.4),(.4,1),(.5,.75),(.5,0)]; R.append([p+s*(a_*w)+nn*(b_*t) for a_,b_ in prof])
    R=[list(r) for r in zip(*R)]
    return grid(name,R,closed,uv=lambda a,b,u,v:(a*L*uvs,b))
