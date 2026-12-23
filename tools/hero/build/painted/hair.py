import sys,time; sys.path.insert(0,'.')
from garments import *
import random
P='/tmp/claude-0/s/248805964068/scratchpad/hp/'
def grow(h,body):
    rnd=random.Random(11); m,Q,p=h.proxy('hair_short02'); cap,_=mesh('haircap',Q,p['faceSizes'],p['faceVerts'],p['faceUVs'],p['uvs'])
    B=tree(body); 
    ez=b3(h.J['eye.L'][0]).z; print('eye z',ez)
    def line(p): return p.z-(ez+(.064-.30*max(0,abs(p.x)-.022) if p.y<-.035 else -.03)) - max(0,(-.035-p.y))*0
    bm=bmesh.new(); bm.from_mesh(cap.data); bmesh.ops.subdivide_edges(bm,edges=bm.edges[:],cuts=1,use_grid_fill=True); bmesh.ops.delete(bm,geom=[f for f in bm.faces if line(B.find_nearest(f.calc_center_median())[0])<0],context='FACES'); bm.to_mesh(cap.data); bm.free()
    # the cap hugs the skull; its outline is the hairline
    for v in cap.data.vertices:
        q,n,i,d=B.find_nearest(v.co); s=(v.co-q).dot(n); v.co=q+n*min(.006,max(.0035,s))
    C=tree(cap); me=cap.data; tris=[]; 
    for f in me.polygons:
        vs=[me.vertices[i].co for i in f.vertices]
        for k in range(1,len(vs)-1): tris.append((vs[0],vs[k],vs[k+1],f.normal))
    ar=np.array([((b-a).cross(c-a)).length for a,b,c,_ in tris]); cum=np.cumsum(ar)/ar.sum()
    top=max(v.co.z for v in me.vertices); W=Vector((-.022,.052,top-.012)); fy=min(v.co.y for v in me.vertices); by=max(v.co.y for v in me.vertices)
    pts=[]; tries=0
    while len(pts)<620 and tries<40000:
        tries+=1; t=tris[int(np.searchsorted(cum,rnd.random()))]; a,b=rnd.random(),rnd.random(); 
        if a+b>1: a,b=1-a,1-b
        q=t[0]+(t[1]-t[0])*a+(t[2]-t[0])*b
        if all((q-o[0]).length> .0068 for o in pts): pts.append((q,t[3]))
    # low and back first, so the top layers lie over them
    V=[];F=[];U=[];NN=[]
    def flow(q):
        n=C.find_nearest(q)[1]; d=q-W; d=d-n*d.dot(n)
        if d.length<1e-4: d=Vector((1,0,0))
        d.normalize(); k=min(1,(q-W).length/.03)
        sw=Vector((1.0,.30,0)); fr=max(0,min(1,(-(q.y)-.01)/.07))*max(0,min(1,(q.z-(top-.07))/.035)); side=max(0,min(1,(abs(q.x)-.05)/.025))
        d=d*(1-.9*fr)+sw*.95*fr+Vector((0,.45,-.75))*side*(1-fr); d=d.lerp(Vector((.25,1,0)),max(0,1-(q-W).length/.034))
        d=d-n*d.dot(n); return d.normalized(),n,fr,side
    cen=Vector((0,-.01,top-.10))
    def lock(q,n,L,wid,lift,kind,rs):
        kk=kind; d,n0,fr,side=flow(q); seg=8; path=[q-n0*.001]; cur=(d+n0*lift*1.6).normalized(); pos=path[0]; curl=rs.uniform(-1,1)
        for i in range(seg):
            t=(i+1)/seg; fd,nn,_,_=flow(pos); want=(fd*(1.0)+nn*(lift*(1-t*1.9))+Vector((0,0,-.42*t*(1+.5*side)))).normalized()
            free=fr*max(0,t-.35)*(1.5 if kind==9 else .12); want=(want*(1-free)+(Vector((.50+.3*curl,-.12,-.35-1.0*t)) if kk==9 else Vector((.85+.25*curl,-.10,-.50*t)))*free).normalized()
            cur=(cur*.55+want*.45).normalized(); sd=cur.cross(nn); cur=(cur+sd*curl*.10*math.sin(t*3)).normalized(); pos=pos+cur*(L/seg)
            c,cn,_,_=C.find_nearest(pos); s=(pos-c).dot(cn); mn=.004+.012*lift*math.sin(min(1,t*1.3)*2.6)
            b,bn,_,bd=B.find_nearest(pos); sb=(pos-b).dot(bn)
            if s<mn and (pos-c).length<.03: pos=pos+cn*(mn-s)
            elif sb<.004+.004*t: pos=pos+bn*(.004+.004*t-sb)
            path.append(pos.copy())
        o=len(V); kind=kind%4; tl=rs.uniform(-.35,.35); u0=kind/4
        for i,pp in enumerate(path):
            t=i/seg; a=path[max(0,i-1)];b=path[min(seg,i+1)]; tg=(b-a).normalized(); nn=(pp-cen).normalized(); nn=(nn-tg*nn.dot(tg)).normalized(); s=tg.cross(nn); s,nn=(s*math.cos(tl)+nn*math.sin(tl)),(nn*math.cos(tl)-s*math.sin(tl))
            w=wid*(.55+.75*math.sin(min(1,t*1.25+.12)*2.3))*(1-.72*t**2.2); 
            for k in (-1,-.4,.4,1): V.append(pp+s*(k*w/2)-nn*(abs(k)**2*w*.24)); NN.append((nn*.62+(pp-cen).normalized()*.4+s*k*.42).normalized()); U.append((u0+.012+(k+1)/2*(.25-.024),1-t*.985-.007))
        for i in range(seg):
            for k in range(3): F.append((o+i*4+k,o+i*4+k+1,o+i*4+k+5,o+i*4+k+4))
    for q,n in sorted(pts,key=lambda x:x[0].z):
        d,nn,fr,side=flow(q); up=max(0,min(1,(q.z-(top-.085))/.06)); back=max(0,min(1,(q.y-.02)/.05)); L=.042+.055*up+.018*back*(1-up)+.006*fr; L*=rnd.uniform(.8,1.2)
        lock(q,n,L,rnd.uniform(.010,.017)*(1+.25*up),(.10+.34*up+.42*fr)*rnd.uniform(.6,1.35),rnd.choice((0,0,1,1,2)),rnd)
    for q,n in rnd.sample(pts,110):   # stray hairs
        d,nn,fr,side=flow(q); up=max(0,min(1,(q.z-(top-.085))/.06)); lock(q,n,(.05+.07*up)*rnd.uniform(.8,1.25),rnd.uniform(.012,.02),(.3+.4*up)*rnd.uniform(.7,1.5),3,rnd)
    fronts=[x for x in pts if flow(x[0])[2]>.55 and x[0].y<fy+.035]
    for q,n in rnd.sample(fronts,min(34,len(fronts))): lock(q,n,rnd.uniform(.055,.085),rnd.uniform(.010,.017),.42,9,rnd)
    hm=bpy.data.meshes.new('hair'); hm.from_pydata(V,[],F); l=hm.uv_layers.new(name='UVMap'); vi=np.empty(len(hm.loops),int); hm.loops.foreach_get('vertex_index',vi); l.data.foreach_set('uv',np.array(U,'f4')[vi].ravel()); hm.polygons.foreach_set('use_smooth',[True]*len(hm.polygons)); hm.normals_split_custom_set_from_vertices([tuple(x) for x in NN])
    o=bpy.data.objects.new('hair',hm); SC().collection.objects.link(o); print('locks',len(pts),'verts',len(V)); return cap,o
if __name__=='__main__':
    h=posed(); bpy.ops.wm.open_mainfile(filepath=P+'s1.blend'); body=bpy.data.objects['body']; cap,ha=grow(h,body)
    def pr(f,t,al,r=.6):
        m,Q,p=h.proxy(f); o,_=mesh(f,Q,p['faceSizes'],p['faceVerts'],p['faceUVs'],p['uvs']); o.data.materials.append(mat(f,t,alpha=al,rough=r))
    pr('eyes_high-poly','eyes_blue.png',True,.2); pr('eyebrows_eyebrow001','eyebrows_eyebrow001.png',True); pr('eyelashes_eyelashes01','eyelashes_eyelashes01.png',True)
    setmat(cap,mat('cap',col=(.03,.018,.010),rough=.9)); mm=mat('hr',P+'tex/hair.png',alpha=True,rough=.42); nt=mm.node_tree; b=nt.nodes['Principled BSDF']; mx=nt.nodes.new('ShaderNodeMix'); mx.data_type='RGBA'; mx.blend_type='MULTIPLY'; mx.inputs[0].default_value=1; mx.inputs[7].default_value=(.36,.20,.105,1); nt.links.new([x for x in nt.nodes if x.type=='TEX_IMAGE'][0].outputs[0],mx.inputs[6]); nt.links.new(mx.outputs[2],b.inputs['Base Color']); setmat(ha,mm)
    z=1.62; a=(.34,-1.1,z+.03)
    for i,c in enumerate(((.34,-1.15,z+.05),(1.15,-.2,z+.08),(-.5,1.1,z+.12))): render(P+f'h{i}.png',c,(0,.0,z-.0),w=460,h=560,lens=90,spp=14)
