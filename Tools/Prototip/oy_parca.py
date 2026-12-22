import bpy,math,bmesh,random
from mathutils import Vector,Matrix
sc=None
def hazirla():
    global sc
    bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene; random.seed(4)
hazirla()
def nodes(m): m.use_nodes=True; return m.node_tree,m.node_tree.nodes['Principled BSDF']
def celik(n,col,rust=.5,wet=.6,plate=0,corr=0,sc_=1):
    m=bpy.data.materials.new(n); t,b=nodes(m); N=lambda k:t.nodes.new(k); K=t.links.new
    tc=N('ShaderNodeTexCoord'); ge=N('ShaderNodeNewGeometry'); pos=ge.outputs['Position']
    def noise(s,d=8,ro=.6,src=None):
        x=N('ShaderNodeTexNoise'); x.inputs['Scale'].default_value=s; x.inputs['Detail'].default_value=d; x.inputs['Roughness'].default_value=ro; K(src or pos,x.inputs['Vector']); return x.outputs[0]
    def mr(v,a,b_,c=0,d=1):
        x=N('ShaderNodeMapRange'); x.inputs[1].default_value=a; x.inputs[2].default_value=b_; x.inputs[3].default_value=c; x.inputs[4].default_value=d; K(v,x.inputs[0]); return x.outputs[0]
    def mix(f,A,B):
        x=N('ShaderNodeMix'); x.data_type='RGBA'; K(f,x.inputs['Factor'])
        for k,v in(('A',A),('B',B)):
            if isinstance(v,tuple): x.inputs[k].default_value=(*v,1)
            else: K(v,x.inputs[k])
        return x.outputs['Result']
    def ma(op,a,b_):
        x=N('ShaderNodeMath'); x.operation=op
        for i,v in enumerate((a,b_)):
            if isinstance(v,(int,float)): x.inputs[i].default_value=v
            else: K(v,x.inputs[i])
        return x.outputs[0]
    # dikey akinti pasi
    mp=N('ShaderNodeMapping'); mp.inputs['Scale'].default_value=(6,6,.35); K(pos,mp.inputs['Vector']); drip=noise(1.2,6,.6,mp.outputs[0])
    big=noise(.9*sc_,10,.68); fine=noise(14,8,.7)
    r=mr(ma('ADD',ma('MULTIPLY',big,.75),ma('MULTIPLY',drip if not plate else fine,.35)),.66-rust*.22,.74-rust*.18)
    rc=mix(fine,(.05,.016,.007),(.2,.07,.022)); grime=mix(mr(noise(2.3,9,.7),.35,.7),col,tuple(c*.42 for c in col)); c=mix(r,grime,rc)
    pud=mr(noise(.55,5,.5),.52,.6) if plate else mr(noise(3,5,.6),.4,.7)
    c=mix(ma('MULTIPLY',pud,.55),c,(.006,.007,.008)); K(c,b.inputs['Base Color'])
    K(ma('MULTIPLY',ma('SUBTRACT',1,r),.75 if plate else .3),b.inputs['Metallic'])
    ro=ma('ADD',ma('MULTIPLY',r,.35),mr(fine,.3,.7,.34,.5)); K(ma('MAXIMUM',ma('MULTIPLY',ro,ma('SUBTRACT',1,ma('MULTIPLY',pud,.93 if plate else wet))),.03),b.inputs['Roughness'])
    hgt=ma('ADD',ma('MULTIPLY',fine,.25),ma('MULTIPLY',r,.4))
    if plate:   # baklava desen
        s=N('ShaderNodeSeparateXYZ'); K(pos,s.inputs[0]); P=.075
        u=ma('DIVIDE',ma('ADD',s.outputs[0],s.outputs[1]),P); v=ma('DIVIDE',ma('SUBTRACT',s.outputs[0],s.outputs[1]),P)
        fu=ma('SUBTRACT',ma('FRACT',u,0),.5); fv=ma('SUBTRACT',ma('FRACT',v,0),.5); ck=ma('MODULO',ma('ABSOLUTE',ma('ADD',ma('FLOOR',u,0),ma('FLOOR',v,0)),0),2); ck=ma('GREATER_THAN',ck,.5)
        def lz(a,b_): return mr(ma('ADD',ma('POWER',ma('MULTIPLY',a,2.3),2),ma('POWER',ma('MULTIPLY',b_,7.5),2)),.6,1.1,1,0)
        z=ma('ADD',ma('MULTIPLY',ck,lz(fu,fv)),ma('MULTIPLY',ma('SUBTRACT',1,ck),lz(fv,fu)))
        hgt=ma('ADD',hgt,ma('MULTIPLY',ma('MULTIPLY',z,ma('SUBTRACT',1,ma('MULTIPLY',pud,.85))),1.6))
    bu=N('ShaderNodeBump'); bu.inputs['Strength'].default_value=.55; bu.inputs['Distance'].default_value=.004; K(hgt,bu.inputs['Height']); K(bu.outputs[0],b.inputs['Normal'])
    return m
deck=celik('guverte',(.09,.1,.105),.45,.6,1); gri=celik('gri',(.13,.145,.15),.45); mavi=celik('mavi',(.02,.075,.12),.42); kir=celik('kirmizi',(.2,.03,.018),.42); sari=celik('sari',(.42,.23,.02),.38); yes=celik('yesil',(.03,.085,.055),.45); beyaz=celik('beyaz',(.42,.43,.42),.4)
def mesh(n,bm,mt,bev=.01):
    me=bpy.data.meshes.new(n); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(me); bm.free(); me.materials.append(mt); o=bpy.data.objects.new(n,me); sc.collection.objects.link(o)
    if bev: m=o.modifiers.new('b','BEVEL'); m.width=bev; m.segments=2; m.limit_method='ANGLE'
    return o
def box(x0,x1,y0,y1,z0,z1,mt,bev=.01):
    bm=bmesh.new(); bmesh.ops.create_cube(bm,size=1); 
    for v in bm.verts: v.co=Vector(((x0+x1)/2+v.co.x*(x1-x0),(y0+y1)/2+v.co.y*(y1-y0),(z0+z1)/2+v.co.z*(z1-z0)))
    return mesh('k',bm,mt,bev)
def boru(p,q,r,mt,seg=16):
    p,q=Vector(p),Vector(q); bm=bmesh.new(); bmesh.ops.create_cone(bm,cap_ends=True,segments=seg,radius1=r,radius2=r,depth=(q-p).length); bmesh.ops.transform(bm,matrix=Matrix.Translation((p+q)/2)@(q-p).to_track_quat('Z','Y').to_matrix().to_4x4(),verts=bm.verts)
    o=mesh('b',bm,mt,0)
    for f in o.data.polygons: f.use_smooth=len(f.vertices)==4
    return o
def kont(x,y,yaw,mt,z=0,L_=6.06,W=2.44,H=2.6):
    bm=bmesh.new(); T=Matrix.Translation((x,y,z))@Matrix.Rotation(yaw,4,'Z')
    yuz=[]
    def oluk(p0,ax,ln,nr):
        n=int(ln/.28); pts=[]
        for i in range(n):
            s=ln/n*i; w=ln/n
            for a,d in((0,0),(.32,0),(.5,-.036),(.82,-.036)): pts.append(p0+ax*(s+a*w)+nr*d)
        pts.append(p0+ax*ln); lo=[bm.verts.new(p+Vector((0,0,.16))) for p in pts]; hi=[bm.verts.new(p+Vector((0,0,H-.12))) for p in pts]
        for i in range(len(pts)-1): yuz.append((bm.faces.new((lo[i],lo[i+1],hi[i+1],hi[i])),nr.copy()))
    X,Y=Vector((1,0,0)),Vector((0,1,0)); l,w=L_/2,W/2
    oluk(Vector((-l,-w+.02,0)),X,L_,-Y); oluk(Vector((-l,w-.02,0)),X,L_,Y); oluk(Vector((-l+.02,-w,0)),Y,W,-X); oluk(Vector((l-.02,-w,0)),Y,W,X)
    def b(x0,x1,y0,y1,z0,z1):
        vs=bmesh.ops.create_cube(bm,size=1)['verts']
        for v in vs: v.co=Vector(((x0+x1)/2+v.co.x*(x1-x0),(y0+y1)/2+v.co.y*(y1-y0),(z0+z1)/2+v.co.z*(z1-z0)))
    for sx in(-1,1):
        for sy in(-1,1): b(sx*l-.08,sx*l+.08,sy*w-.08,sy*w+.08,0,H)
        b(sx*l-.05,sx*l+.05,-w,w,0,.17); b(sx*l-.05,sx*l+.05,-w,w,H-.13,H)
    for sy in(-1,1): b(-l,l,sy*w-.05,sy*w+.05,0,.17); b(-l,l,sy*w-.05,sy*w+.05,H-.13,H)
    b(-l,l,-w,w,H-.06,H-.02)
    for yy in(-.75,-.3,.3,.75): b(l+.02,l+.06,yy-.018,yy+.018,.2,H-.2); b(l+.02,l+.1,yy-.03,yy+.17,.95,1.0)
    bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.normal_update()
    for f,nr in yuz:
        if f.normal.dot(nr)<0: f.normal_flip()
    bm.transform(T); me=bpy.data.meshes.new('konteyner'); bm.to_mesh(me); bm.free(); me.materials.append(mt); o=bpy.data.objects.new('konteyner',me); sc.collection.objects.link(o); m=o.modifiers.new('b','BEVEL'); m.width=.012; m.segments=2; m.limit_method='ANGLE'; return o
def korkuluk(p,q):
    p,q=Vector(p),Vector(q); n=max(1,int((q-p).length/1.7))
    for i in range(n+1): a=p.lerp(q,i/n); boru(a,a+Vector((0,0,1.1)),.024,sari,10)
    for h in(.4,.75,1.1): boru(p+Vector((0,0,h)),q+Vector((0,0,h)),.02,sari,10)
def varil(x,y,mt,yat=0):
    R=[(0,.29),(.02,.3),(.28,.29),(.3,.305),(.32,.29),(.58,.29),(.6,.305),(.62,.29),(.86,.3),(.88,.29),(.87,.27),(.85,.27)]; bm=bmesh.new(); rr=[[bm.verts.new((r*math.cos(k*math.pi/16),r*math.sin(k*math.pi/16),z)) for k in range(32)] for z,r in R]
    for a,b in zip(rr,rr[1:]):
        for k in range(32): bm.faces.new((a[k],a[(k+1)%32],b[(k+1)%32],b[k]))
    bm.faces.new(rr[0]); bm.faces.new(rr[-1]); T=Matrix.Translation((x,y,0))
    if yat: T=T@Matrix.Translation((0,0,.3))@Matrix.Rotation(yat,4,'Z')@Matrix.Rotation(math.pi/2,4,'X')
    bm.transform(T); o=mesh('varil',bm,mt,0)
    for f in o.data.polygons: f.use_smooth=len(f.vertices)==4
    o.data.set_sharp_from_angle(angle=.7)
ah=bpy.data.materials.new('ahsap'); t,b=nodes(ah); n=t.nodes.new('ShaderNodeTexNoise'); mp=t.nodes.new('ShaderNodeMapping'); mp.inputs['Scale'].default_value=(2,2,28); ge=t.nodes.new('ShaderNodeNewGeometry'); t.links.new(ge.outputs['Position'],mp.inputs[0]); t.links.new(mp.outputs[0],n.inputs[0]); n.inputs['Detail'].default_value=8; r=t.nodes.new('ShaderNodeValToRGB'); r.color_ramp.elements[0].color=(.035,.022,.012,1); r.color_ramp.elements[1].color=(.17,.11,.06,1); t.links.new(n.outputs[0],r.inputs[0]); t.links.new(r.outputs[0],b.inputs['Base Color']); b.inputs['Roughness'].default_value=.38
def sandik(x,y,s,yaw,z=0):
    k=[]
    for i in range(5): k.append((-s/2,s/2,-s/2,s/2,i*s/5+.006,(i+1)*s/5-.006))
    for sx in(-1,1):
        for sy in(-1,1): k.append((sx*s/2-.05,sx*s/2+.05,sy*s/2-.05,sy*s/2+.05,0,s))
    bm=bmesh.new()
    for q in k:
        for v in bmesh.ops.create_cube(bm,size=1)['verts']: v.co=Vector(((q[0]+q[1])/2+v.co.x*(q[1]-q[0]),(q[2]+q[3])/2+v.co.y*(q[3]-q[2]),(q[4]+q[5])/2+v.co.z*(q[5]-q[4])))
    bm.transform(Matrix.Translation((x,y,z))@Matrix.Rotation(yaw,4,'Z')); mesh('sandik',bm,ah,.006)
def kafes(x,y,a,b_,H,mt,n=9):
    P=lambda i,k:Vector((x+(a+(b_-a)*i/n)*(1 if k in(0,1) else -1),y+(a+(b_-a)*i/n)*(1 if k in(1,2) else -1),H*i/n))
    for i in range(n):
        for k in range(4):
            boru(P(i,k),P(i+1,k),.09,mt,10); boru(P(i,k),P(i+1,(k+1)%4),.045,mt,8); boru(P(i+1,k),P(i,(k+1)%4),.045,mt,8); boru(P(i+1,k),P(i+1,(k+1)%4),.05,mt,8)
def isik(p,tgt,e,col,ang=70,sz=.15):
    l=bpy.data.lights.new('s','SPOT'); l.energy=e; l.color=col; l.spot_size=math.radians(ang); l.spot_blend=.6; l.shadow_soft_size=sz; o=bpy.data.objects.new('s',l); sc.collection.objects.link(o); o.location=p; o.rotation_euler=(Vector(tgt)-Vector(p)).to_track_quat('-Z','Y').to_euler()
    m=bpy.data.materials.get('amp%s'%str(col)) or bpy.data.materials.new('amp%s'%str(col)); t,b=nodes(m); b.inputs['Emission Color'].default_value=(*col,1); b.inputs['Emission Strength'].default_value=22
    d=(Vector(tgt)-Vector(p)).normalized(); boru(Vector(p)-d*.1,Vector(p)-d*.05,.15,m,20); boru(Vector(p)-d*.3,Vector(p)-d*.101,.17,gri,20)
