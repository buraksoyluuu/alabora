import bpy,bmesh,math
from mathutils import Vector,Matrix
# (r,f,u) = sag, ileri, yukari ; metre
def L(p): return Vector((-p[0],p[2],p[1]))
def gunmat(n,col,met,ro,wear=.5):
    m=bpy.data.materials.new(n); m.use_nodes=True; t=m.node_tree; b=t.nodes['Principled BSDF']
    N=lambda k:t.nodes.new(k)
    no=N('ShaderNodeTexNoise'); no.inputs['Scale'].default_value=90; no.inputs['Detail'].default_value=6
    tc=N('ShaderNodeTexCoord'); t.links.new(tc.outputs['Object'],no.inputs['Vector'])
    bv=N('ShaderNodeBevel'); bv.inputs['Radius'].default_value=.0016; bv.samples=4
    ge=N('ShaderNodeNewGeometry'); d=N('ShaderNodeVectorMath'); d.operation='DOT_PRODUCT'; t.links.new(bv.outputs[0],d.inputs[0]); t.links.new(ge.outputs['Normal'],d.inputs[1])
    e=N('ShaderNodeMapRange'); e.inputs[1].default_value=.995; e.inputs[2].default_value=.93; e.inputs[3].default_value=0; e.inputs[4].default_value=wear; t.links.new(d.outputs['Value'],e.inputs[0])
    mu=N('ShaderNodeMath'); mu.operation='MULTIPLY'; t.links.new(e.outputs[0],mu.inputs[0]); t.links.new(no.outputs[0],mu.inputs[1])
    mx=N('ShaderNodeMix'); mx.data_type='RGBA'; mx.inputs['A'].default_value=(*col,1); mx.inputs['B'].default_value=(.32,.32,.33,1); t.links.new(mu.outputs[0],mx.inputs['Factor']); t.links.new(mx.outputs['Result'],b.inputs['Base Color'])
    b.inputs['Metallic'].default_value=met
    r=N('ShaderNodeMapRange'); r.inputs[3].default_value=ro-.1; r.inputs[4].default_value=ro+.14; t.links.new(no.outputs[0],r.inputs[0]); t.links.new(r.outputs[0],b.inputs['Roughness'])
    bu=N('ShaderNodeBump'); bu.inputs['Strength'].default_value=.08; bu.inputs['Distance'].default_value=.0006; t.links.new(no.outputs[0],bu.inputs['Height']); t.links.new(bv.outputs[0],bu.inputs['Normal']); t.links.new(bu.outputs[0],b.inputs['Normal'])
    return m
def build(name='Karabina'):
    metal=gunmat('metal',(.022,.023,.025),.85,.36,.8); poly=gunmat('polimer',(.018,.018,.019),0,.58,.25); tan=gunmat('kaplama',(.055,.05,.042),.25,.5,.5)
    gl=bpy.data.materials.new('mercek'); gl.use_nodes=True; p=gl.node_tree.nodes['Principled BSDF']; p.inputs['Base Color'].default_value=(.75,.85,.9,1); p.inputs['Transmission Weight'].default_value=1; p.inputs['Roughness'].default_value=.02; p.inputs['IOR'].default_value=1.02
    dot=bpy.data.materials.new('nokta'); dot.use_nodes=True; p=dot.node_tree.nodes['Principled BSDF']; p.inputs['Emission Color'].default_value=(1,.05,.02,1); p.inputs['Emission Strength'].default_value=12
    parts=[]
    def fin(bm,mt,bev=.0015):
        me=bpy.data.meshes.new('p'); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(me); bm.free(); o=bpy.data.objects.new('p',me); bpy.context.scene.collection.objects.link(o); me.materials.append(mt)
        if bev:
            m=o.modifiers.new('b','BEVEL'); m.width=bev; m.segments=2; m.limit_method='ANGLE'; m.angle_limit=.6
        parts.append(o); return o
    def prof(pts,w,mt,bev=.0015,c=0):      # yan profil (f,u) -> genislik w
        bm=bmesh.new(); a=[bm.verts.new(L((c-w/2,f,u))) for f,u in pts]; b=[bm.verts.new(L((c+w/2,f,u))) for f,u in pts]; n=len(pts)
        bm.faces.new(a); bm.faces.new(b[::-1])
        for i in range(n): bm.faces.new((a[i],b[i],b[(i+1)%n],a[(i+1)%n]))
        return fin(bm,mt,bev)
    def box(f0,f1,u0,u1,w,mt,c=0,bev=.0015): return prof([(f0,u0),(f1,u0),(f1,u1),(f0,u1)],w,mt,bev,c)
    def lathe(pts,u,mt,r0=0,seg=28,bev=0,cap=True):  # (f,yaricap) eksen ileri
        bm=bmesh.new(); R=[]
        for f,r in pts: R.append([bm.verts.new(L((r0+r*math.cos(k*2*math.pi/seg),f,u+r*math.sin(k*2*math.pi/seg)))) for k in range(seg)])
        for a,b in zip(R,R[1:]):
            for k in range(seg): bm.faces.new((a[k],a[(k+1)%seg],b[(k+1)%seg],b[k]))
        if cap and pts[0][1]>0: bm.faces.new(R[0][::-1])
        if cap and pts[-1][1]>0: bm.faces.new(R[-1])
        o=fin(bm,mt,bev)
        for q in o.data.polygons: q.use_smooth=len(q.vertices)==4
        o.data.set_sharp_from_angle(angle=.6); return o
    B=.066
    # govde
    prof([(-.045,.028),(.012,.022),(.082,.022),(.088,.008),(.152,.008),(.156,.05),(-.045,.05)],.024,metal)
    prof([(-.05,.05),(.168,.05),(.168,.088),(-.035,.088),(-.05,.078)],.027,metal)
    box(.03,.085,.054,.072,.0285,metal,0,.001)                     # kovan atma kapagi
    prof([(-.01,.078),(.006,.078),(.012,.086),(-.01,.086)],.036,metal)
    lathe([(0,.0062),(.022,.0062),(.024,.004)],.058,metal,r0=-.0165) # destek
    # tetik korkulugu, tetik
    prof([(.022,.022),(.028,-.006),(.068,-.006),(.078,.022),(.073,.022),(.064,-.002),(.032,-.002),(.027,.022)],.012,metal,.0008)
    prof([(.046,.022),(.053,.022),(.056,.008),(.06,.001),(.055,.002),(.05,.01)],.006,metal,.0006)
    # kabza
    prof([(-.022,.024),(.026,.024),(.018,.004),(.01,-.03),(-.004,-.078),(-.042,-.07),(-.026,-.03),(-.02,.004)],.027,poly,.006)
    # sarjor
    prof([(.09,.012),(.15,.012),(.153,-.04),(.166,-.1),(.176,-.128),(.117,-.146),(.103,-.1),(.092,-.04)],.022,poly,.002)
    prof([(.114,-.14),(.178,-.122),(.18,-.13),(.116,-.15)],.027,poly,.002)
    for i in range(5): prof([(.099+i*.004,-.035-i*.019),(.156+i*.004,-.028-i*.019),(.157+i*.004,-.033-i*.019),(.1+i*.004,-.04-i*.019)],.0245,poly,.0008)
    # dipcik
    lathe([(-.2,.0145),(-.05,.0145)],B,metal)
    prof([(-.255,.088),(-.11,.088),(-.1,.078),(-.1,.05),(-.13,.046),(-.19,.02),(-.232,-.042),(-.255,-.042)],.032,poly,.005)
    prof([(-.262,.09),(-.253,.09),(-.253,-.046),(-.262,-.046)],.034,poly,.003)
    # el kundagi (sekizgen, yuvali)
    bm=bmesh.new(); s=[]; 
    for f in (.168,.455): s.append([bm.verts.new(L((.0255*math.cos(k*math.pi/4+math.pi/8),f,B+.0255*math.sin(k*math.pi/4+math.pi/8)))) for k in range(8)])
    for k in range(8): bm.faces.new((s[0][k],s[0][(k+1)%8],s[1][(k+1)%8],s[1][k]))
    bm.faces.new(s[0]); bm.faces.new(s[1][::-1]); fin(bm,tan,.0018)
    dk=gunmat('yuva',(.004,.004,.004),0,.8,0)
    for i in range(6):
        f=.188+i*.044
        for sd in (-1,1): box(f,f+.03,B-.0045,B+.0045,.0006,dk,sd*.0238,0)
        for sd in (-1,1): 
            o=box(f,f+.03,-.0045,.0045,.0006,dk,0,0); o.data.transform(Matrix.Translation(L((sd*.0168,0,B+.0168)))@Matrix.Rotation(sd*math.pi/4,4,Vector((0,0,1))))
    # ust ray
    box(-.045,.455,.088,.0915,.0155,metal,0,.0005)
    for i in range(49): box(-.043+i*.0101,-.0375+i*.0101,.0915,.0955,.021,metal,0,.0006)
    # namlu, gaz, alev gizleyen
    lathe([(.455,.0088),(.54,.0088),(.54,.0075),(.55,.0075)],B,metal)
    lathe([(.55,.0112),(.556,.0112),(.558,.0098),(.562,.0112),(.602,.0112),(.606,.0095),(.606,.0045),(.59,.0045)],B,metal)
    for k in range(5):
        o=box(.568,.596,-.0014,.0014,.0008,dk,0,0); o.data.transform(Matrix.Translation(L((0,0,B)))@Matrix.Rotation(k*2*math.pi/5+.3,4,Vector((0,0,1)))@Matrix.Translation(Vector((.0111,0,0))))
    # aci kabza
    prof([(.262,B-.024),(.345,B-.024),(.335,B-.036),(.3,B-.046),(.28,B-.044)],.022,poly,.003)
    # nisangah
    box(.035,.085,.0945,.112,.026,metal,0,.002); U=.139
    prof([(.04,.111),(.078,.111),(.074,.122),(.045,.122)],.02,metal,.002)
    lathe([(.022,.0205),(.03,.0205),(.03,.019),(.085,.019),(.086,.0215),(.1,.0215),(.1,.0178),(.022,.0168),(.022,.0205)],U,metal,seg=40,cap=False)
    lathe([(.095,.0175),(.0955,.0175)],U,gl,seg=40); lathe([(.028,.0168),(.0285,.0168)],U,gl,seg=40)
    lathe([(.0,.0085),(.012,.0085),(.0125,.0075)],0,metal); o=parts[-1]; o.data.transform(Matrix.Translation(L((.018,.058,U)))@Matrix.Rotation(-math.pi/2,4,'Y'))
    bm=bmesh.new(); bmesh.ops.create_circle(bm,cap_ends=True,radius=.00045,segments=16); bmesh.ops.translate(bm,verts=bm.verts,vec=L((0,.09,U))); fin(bm,dot,0)
    # fener
    lathe([(.36,.0105),(.42,.0105),(.425,.0125),(.446,.0125),(.446,.0108),(.444,.0105)],B-.004,metal,r0=.037,seg=24)
    bpy.ops.object.select_all(action='DESELECT')
    dg=bpy.context.evaluated_depsgraph_get(); bm=bmesh.new(); mats=[]
    for o in parts:
        me=bpy.data.meshes.new_from_object(o.evaluated_get(dg)); mt=o.data.materials[0]
        if mt not in mats: mats.append(mt)
        for q in me.polygons: q.material_index=mats.index(mt)
        bm.from_mesh(me); bpy.data.objects.remove(o)
    me=bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    for m in mats: me.materials.append(m)
    g=bpy.data.objects.new(name,me); bpy.context.scene.collection.objects.link(g); print('SILAH',len(me.vertices),sum(len(p.vertices)-2 for p in me.polygons)); return g
