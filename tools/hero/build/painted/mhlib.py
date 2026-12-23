import gzip,json,struct,numpy as np,bpy,os,math
A='/tmp/claude-0/s/248805964068/scratchpad/dl/ara3d-data/package/assets/'
DT={'Uint8Array':'u1','Uint16Array':'<u2','Uint32Array':'<u4','Float32Array':'<f4','Int16Array':'<i2'}
def pack(f):
    b=open(A+f,'rb').read()
    if b[:2]==b'\x1f\x8b': b=gzip.decompress(b)
    n=struct.unpack('<I',b[4:8])[0]; h=json.loads(b[8:8+n]); d=b[8+n:]
    return h['meta'],{a['name']:np.frombuffer(d,DT[a['type']],a['length'],a['offset']) for a in h['arrays']}
class MH:
    def __init__(s):
        s.meta,s.a=pack('base.pack'); s.tm,s.t=pack('targets.pack'); s.base=s.a['positions'].reshape(-1,3).astype(float); s.v=s.base.copy()
        t=s.t; f=lambda c:(t[c+'lo'].astype(np.uint16)|(t[c+'hi'].astype(np.uint16)<<8)).astype(np.int32)
        def dec(c):
            v=f(c); return v
        s.raw={c:dec(c) for c in 'xyz' if c+'hi' in t}
    def add(s,name,w):
        o,n,k=s.tm['targets'][name]; i=np.cumsum(s.t['idx'][o:o+n].astype(int)); s.v[i]+=w*s.delta(o,n,k)
    def delta(s,o,n,k):
        d=np.stack([s.raw[c][o:o+n] for c in 'xyz'],1); d=((np.cumsum(d,0)+32768)&65535)-32768; return d*k
    zz=False
    def joint(s,j): return s.v[s.meta['joints'][j]].mean(0)
    def proxy(s,f):
        m,a=pack('proxies/'+f+'.pack'); r=a['refs'].reshape(-1,3); w=a['weights'].reshape(-1,3); o=a['offsets'].reshape(-1,3)
        sc=np.array([abs(s.v[x[0]][i]-s.v[x[1]][i])/x[2] for i,x in enumerate(m['scale'])]) if m.get('scale') else np.ones(3)
        P=(s.v[r]*w[...,None]).sum(1)+o*sc
        return m,P,a
def mesh(name,P,sizes,fv,fuv,uvs,keep=None):
    me=bpy.data.meshes.new(name); st=np.concatenate([[0],np.cumsum(sizes)]).astype(int); F=[];U=[]
    for i in range(len(sizes)):
        q=fv[st[i]:st[i+1]]; u=fuv[st[i]:st[i+1]]; 
        q2=[];u2=[]
        for a,b in zip(q,u):
            if a not in q2: q2.append(int(a));u2.append(int(b))
        if len(q2)<3 or (keep is not None and not all(keep[q2])): continue
        F.append(q2);U+=u2
    used=np.unique(np.concatenate([np.array(f) for f in F])); mp=-np.ones(len(P),int); mp[used]=np.arange(len(used))
    Q=P[used]*0.1; me.from_pydata([(x,-z,y) for x,y,z in Q],[],[[int(mp[i]) for i in f] for f in F])
    l=me.uv_layers.new(name='UVMap'); l.data.foreach_set('uv',uvs.reshape(-1,2)[U].astype('f4').ravel())
    me.polygons.foreach_set('use_smooth',[True]*len(me.polygons)); ob=bpy.data.objects.new(name,me); bpy.context.scene.collection.objects.link(ob); ob['src']=0
    return ob,used
def mat(name,tex=None,col=(.8,.8,.8),rough=.6,alpha=False,normal=None):
    m=bpy.data.materials.new(name); m.use_nodes=True; n=m.node_tree.nodes; b=n['Principled BSDF']; b.inputs['Roughness'].default_value=rough; b.inputs['Base Color'].default_value=(*col,1)
    if tex:
        t=n.new('ShaderNodeTexImage'); t.image=bpy.data.images.load(tex if tex[0]=='/' else A+'textures/'+tex); m.node_tree.links.new(t.outputs[0],b.inputs['Base Color'])
        if alpha: m.node_tree.links.new(t.outputs[1],b.inputs['Alpha'])
    return m
def render(path,cam,look,w=500,h=650,lens=70,spp=24):
    if os.environ.get('NOR'): return
    s=bpy.context.scene; s.render.engine='CYCLES'; s.cycles.samples=spp; s.cycles.use_denoising=True; s.render.resolution_x=w; s.render.resolution_y=h; s.view_settings.view_transform='AgX'
    if 'cam' not in bpy.data.objects:
        c=bpy.data.objects.new('cam',bpy.data.cameras.new('cam')); s.collection.objects.link(c); s.camera=c
        def L(n,e,p,sz,col):
            l=bpy.data.lights.new(n,'AREA'); l.energy=e; l.size=sz; l.color=col; o=bpy.data.objects.new(n,l); o.location=p; s.collection.objects.link(o); o.rotation_euler=(-__import__('mathutils').Vector(p)+__import__('mathutils').Vector((0,0,1.2))).to_track_quat('-Z','Y').to_euler()
        L('k',160,(2,-2.5,3),1,(1,.93,.82)); L('f',50,(-3,-2,1.5),2.5,(.75,.85,1)); L('r',140,(-1.5,3,2.6),1,(.8,.9,1))
        wd=bpy.data.worlds.new('w'); s.world=wd; wd.use_nodes=True; wd.node_tree.nodes['Background'].inputs[0].default_value=(.25,.3,.36,1); wd.node_tree.nodes['Background'].inputs[1].default_value=.6
    from mathutils import Vector
    c=bpy.data.objects['cam']; c.data.lens=lens; c.location=cam; c.rotation_euler=(Vector(look)-Vector(cam)).to_track_quat('-Z','Y').to_euler(); s.render.filepath=path; bpy.ops.render.render(write_still=True)
