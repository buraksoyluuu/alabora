import bpy,sys,math,random,bmesh; sys.path.insert(0,'/tmp/as'); import gun,asker
from mathutils import Vector,Matrix
clip,out=sys.argv[-2],sys.argv[-1]; ADS=clip=='ScopeAim'
bpy.ops.wm.open_mainfile(filepath=f'/tmp/as/fp_{clip}.blend'); sc=bpy.context.scene; random.seed(4)
for o in list(bpy.data.objects):
    if o.type in('LIGHT','CAMERA'): bpy.data.objects.remove(o)
EYE=Vector((0,0,1.66))
fpv=[o for o in bpy.data.objects if o.parent is None]
root=bpy.data.objects.new('gozroot',None); sc.collection.objects.link(root)
g0=[o for o in bpy.data.objects if o.name=='Karabina'][0]
for o in fpv: 
    mw=o.matrix_world.copy(); o.parent=root; o.matrix_world=mw
LOOK=Matrix.Rotation(math.radians(3.7*-1),4,'Z')@Matrix.Rotation(math.radians(2.9),4,'X') if ADS else Matrix.Rotation(math.radians(1.2),4,'X')
root.matrix_world=Matrix.Translation(EYE+(Vector((0,0,.0))))@LOOK
bpy.context.view_layer.update()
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
    def oluk(p0,ax,ln,nr):
        n=int(ln/.28); pts=[]
        for i in range(n):
            s=ln/n*i; w=ln/n
            for a,d in((0,0),(.32,0),(.5,-.036),(.82,-.036)): pts.append(p0+ax*(s+a*w)+nr*d)
        pts.append(p0+ax*ln); lo=[bm.verts.new(p+Vector((0,0,.16))) for p in pts]; hi=[bm.verts.new(p+Vector((0,0,H-.12))) for p in pts]
        for i in range(len(pts)-1): bm.faces.new((lo[i],lo[i+1],hi[i+1],hi[i]))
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
    bm.transform(T); return mesh('konteyner',bm,mt,.012)
# guverte: x -13..13, y -30..4
box(-13,13,-30,5,-.4,0,deck,.03)
for i in range(7): box(-13,13,-29+i*5-.02,-29+i*5+.02,0,.012,gri,.004)
box(-13.05,13.05,-30.15,-29.95,-.5,.16,sari); box(-13.15,-12.95,-30,5,-.5,.16,sari); box(12.95,13.15,-30,5,-.5,.16,sari)
kont(-6.6,-9.2,math.radians(84),mavi); kont(-6.75,-9.0,math.radians(87),kir,2.6); kont(-10.6,-19.5,math.radians(86),yes); kont(7.6,-14.5,math.radians(96),kir); kont(10.9,-21.5,math.radians(91),beyaz); kont(10.7,-21.3,math.radians(88),mavi,2.6)
def korkuluk(p,q):
    p,q=Vector(p),Vector(q); n=max(1,int((q-p).length/1.7))
    for i in range(n+1): a=p.lerp(q,i/n); boru(a,a+Vector((0,0,1.1)),.024,sari,10)
    for h in(.4,.75,1.1): boru(p+Vector((0,0,h)),q+Vector((0,0,h)),.02,sari,10)
korkuluk((-12.8,-29.8,0),(-2.2,-29.8,0)); korkuluk((2.6,-29.8,0),(12.8,-29.8,0)); korkuluk((-12.8,-29.8,0),(-12.8,4,0)); korkuluk((12.8,-29.8,0),(12.8,-12,0)); korkuluk((12.8,-8.5,0),(12.8,4,0))
boru((12.8,-12,.75),(13.6,-10.6,-.1),.02,sari,10)
# varil, sandik, boru demeti
def varil(x,y,mt,yat=0):
    R=[(0,.29),(.02,.3),(.28,.29),(.3,.305),(.32,.29),(.58,.29),(.6,.305),(.62,.29),(.86,.3),(.88,.29),(.87,.27),(.85,.27)]; bm=bmesh.new(); rr=[[bm.verts.new((r*math.cos(k*math.pi/16),r*math.sin(k*math.pi/16),z)) for k in range(32)] for z,r in R]
    for a,b in zip(rr,rr[1:]):
        for k in range(32): bm.faces.new((a[k],a[(k+1)%32],b[(k+1)%32],b[k]))
    bm.faces.new(rr[0]); bm.faces.new(rr[-1]); T=Matrix.Translation((x,y,0))
    if yat: T=T@Matrix.Translation((0,0,.3))@Matrix.Rotation(yat,4,'Z')@Matrix.Rotation(math.pi/2,4,'X')
    bm.transform(T); o=mesh('varil',bm,mt,0)
    for f in o.data.polygons: f.use_smooth=len(f.vertices)==4
    o.data.set_sharp_from_angle(angle=.7)
varil(3.5,-6.2,mavi); varil(4.15,-6.5,kir); varil(3.75,-6.95,sari); varil(-3.4,-15.4,kir); varil(1.9,-10.3,mavi,1.15); varil(9.8,-8.4,sari); varil(-4.1,-15.9,mavi)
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
sandik(-2.9,-8.2,1.05,.3); sandik(-3.0,-9.4,.95,-.1); sandik(-2.95,-8.3,.7,.7,1.05); sandik(2.6,-17.5,1.1,.2); sandik(3.8,-17.7,1.0,-.3)
for i in range(6): boru((9.4+.24*(i%3)+(.12 if i>2 else 0),-3,.14+.22*(i//3)),(9.7+.24*(i%3)+(.12 if i>2 else 0),-9,.14+.22*(i//3)),.11,gri,20)
for z,r in((2.9,.12),(3.3,.08)): boru((-12.4,-28,z),(-12.4,3,z),r,gri)
# kule
def kafes(x,y,a,b_,H,mt,n=9):
    P=lambda i,k:Vector((x+(a+(b_-a)*i/n)*(1 if k in(0,1) else -1),y+(a+(b_-a)*i/n)*(1 if k in(1,2) else -1),H*i/n))
    for i in range(n):
        for k in range(4):
            boru(P(i,k),P(i+1,k),.09,mt,10); boru(P(i,k),P(i+1,(k+1)%4),.045,mt,8); boru(P(i+1,k),P(i,(k+1)%4),.045,mt,8); boru(P(i+1,k),P(i+1,(k+1)%4),.05,mt,8)
kafes(-1.2,-37,3.4,1.0,27,sari); box(-8,6,-45,-30.1,-.4,0,deck,.03); box(-7.5,-3.8,-42,-34,0,3.4,beyaz); 
kafes(10.8,-27.5,.5,.35,9.5,gri,8)
def isik(p,tgt,e,col,ang=70,sz=.15):
    l=bpy.data.lights.new('s','SPOT'); l.energy=e; l.color=col; l.spot_size=math.radians(ang); l.spot_blend=.6; l.shadow_soft_size=sz; o=bpy.data.objects.new('s',l); sc.collection.objects.link(o); o.location=p; o.rotation_euler=(Vector(tgt)-Vector(p)).to_track_quat('-Z','Y').to_euler()
    m=bpy.data.materials.get('amp%s'%str(col)) or bpy.data.materials.new('amp%s'%str(col)); t,b=nodes(m); b.inputs['Emission Color'].default_value=(*col,1); b.inputs['Emission Strength'].default_value=22
    d=(Vector(tgt)-Vector(p)).normalized(); boru(Vector(p)-d*.1,Vector(p)-d*.05,.15,m,20); boru(Vector(p)-d*.3,Vector(p)-d*.101,.17,gri,20)
W_=(1,.66,.34)
isik((10.8,-27,9.3),(1,-13,0),5200,W_,80); isik((-5.4,-12.4,5.0),(0,-9,0),1100,W_,95); isik((6.2,-11.4,2.9),(2,-8,0),520,W_,100); isik((-3,-33.9,3.6),(-1,-24,0),1500,(.75,.87,1),100)
for p in((-5.4,-12.5,5.05),(6.2,-11.5,2.95)): 
    boru((p[0],p[1]-.25,0),(p[0],p[1]-.25,p[2]+.1),.05,gri); boru((p[0],p[1]-.25,p[2]),(p[0],p[1],p[2]),.03,gri)
rl=bpy.data.lights.new('k','POINT'); rl.energy=90; rl.color=(1,.05,.02); o=bpy.data.objects.new('k',rl); sc.collection.objects.link(o); o.location=(-1.2,-36,12)
fl=bpy.data.lights.new('fener','SPOT'); fl.energy=420; fl.color=(.9,.95,1); fl.spot_size=math.radians(24); fl.spot_blend=.7; fl.shadow_soft_size=.03; o=bpy.data.objects.new('fener',fl); sc.collection.objects.link(o); o.location=EYE+Vector((-.1,-1.05,-.1)); o.rotation_euler=(Vector((-.45,-9,1.15))-o.location).to_track_quat('-Z','Y').to_euler()
# askerler
sk=asker.skin(); print('ASKER')
A=asker.asker
A(Vector((-.55,-8.6,0)),math.pi-.06,'run',4,g0,sk,(0,-.05)); A(Vector((1.35,-13.2,0)),math.pi+.1,'run',11,g0,sk,(0,0)); A(Vector((-2.0,-19.5,0)),math.pi-.1,'run',16,g0,sk)
if not ADS: A(Vector((5.0,-10.6,0)),math.pi+.42,'dur',30,g0,sk,(0,.02),(-.09,-.25,1.4))
# deniz (guverte duz, ufuk egik)
sea=bpy.data.materials.new('deniz'); t,b=nodes(sea); b.inputs['Base Color'].default_value=(.006,.02,.026,1); b.inputs['Roughness'].default_value=.09; b.inputs['IOR'].default_value=1.33
at=t.nodes.new('ShaderNodeAttribute'); at.attribute_name='kopuk'; no=t.nodes.new('ShaderNodeTexNoise'); ge=t.nodes.new('ShaderNodeNewGeometry'); no.inputs['Scale'].default_value=1.3; no.inputs['Detail'].default_value=10; no.inputs['Roughness'].default_value=.7; t.links.new(ge.outputs['Position'],no.inputs[0])
mu=t.nodes.new('ShaderNodeMath'); mu.operation='MULTIPLY'; t.links.new(at.outputs['Fac'],mu.inputs[0]); mr=t.nodes.new('ShaderNodeMapRange'); mr.inputs[1].default_value=.42; mr.inputs[2].default_value=.62; t.links.new(no.outputs[0],mr.inputs[0]); t.links.new(mr.outputs[0],mu.inputs[1])
mx=t.nodes.new('ShaderNodeMix'); mx.data_type='RGBA'; mx.inputs['A'].default_value=(.008,.026,.032,1); mx.inputs['B'].default_value=(.55,.6,.62,1); t.links.new(mu.outputs[0],mx.inputs['Factor']); t.links.new(mx.outputs['Result'],b.inputs['Base Color'])
ad=t.nodes.new('ShaderNodeMath'); ad.inputs[1].default_value=.09; t.links.new(mu.outputs[0],ad.inputs[0]); t.links.new(ad.outputs[0],b.inputs['Roughness'])
bu=t.nodes.new('ShaderNodeBump'); bu.inputs['Strength'].default_value=.5; bu.inputs['Distance'].default_value=.12; t.links.new(no.outputs[0],bu.inputs['Height']); t.links.new(bu.outputs[0],b.inputs['Normal'])
import numpy as np
n=700; ext=5000; xs=np.sign(np.linspace(-1,1,n))*np.abs(np.linspace(-1,1,n))**3.2*ext; X,Y=np.meshgrid(xs,xs-20,indexing='ij'); Z=np.zeros_like(X); DX=np.zeros_like(X); DY=np.zeros_like(X); J=np.zeros_like(X); rg=np.random.default_rng(7)
for i in range(46):
    lam=70*(.88**i)+1.1; k=2*np.pi/lam; th=.7+rg.normal(0,.55); am=(.0085 if i<8 else .013)*lam; ph=rg.uniform(0,6.28); a=k*(X*np.cos(th)+Y*np.sin(th))+ph; am=am*np.clip(1.25-np.hypot(X,Y)/(lam*38+60),0,1); Z+=am*np.sin(a); DX+=am*.85*np.cos(th)*np.cos(a); DY+=am*.85*np.sin(th)*np.cos(a); J+=am*k*np.sin(a)
co=np.stack([X+DX,Y+DY,Z],-1).reshape(-1,3).astype(np.float32); f=np.clip((J.ravel()-.3)*2.2,0,1).astype(np.float32)
idx=np.arange(n*n).reshape(n,n); q=np.stack([idx[:-1,:-1],idx[1:,:-1],idx[1:,1:],idx[:-1,1:]],-1).reshape(-1,4)
me=bpy.data.meshes.new('deniz'); me.from_pydata([],[],[]); me.vertices.add(n*n); me.vertices.foreach_set('co',co.ravel()); me.loops.add(q.size); me.loops.foreach_set('vertex_index',q.ravel().astype(np.int32)); me.polygons.add(len(q)); me.polygons.foreach_set('loop_start',(np.arange(len(q))*4).astype(np.int32)); me.update(); me.validate(); me.polygons.foreach_set('use_smooth',np.ones(len(me.polygons),bool))
a_=me.attributes.new('kopuk','FLOAT','POINT'); a_.data.foreach_set('value',f); me.materials.append(sea); so=bpy.data.objects.new('deniz',me); sc.collection.objects.link(so); so.location=(0,0,-5.2); so.rotation_euler=(math.radians(2.0),math.radians(-12),0)
# gok
w=bpy.data.worlds.new('g'); sc.world=w; w.use_nodes=True; t=w.node_tree; bg=t.nodes['Background']; tc=t.nodes.new('ShaderNodeTexCoord'); mp=t.nodes.new('ShaderNodeMapping'); mp.inputs['Scale'].default_value=(1,1,1.9); t.links.new(tc.outputs['Generated'],mp.inputs[0]); no=t.nodes.new('ShaderNodeTexNoise'); no.inputs['Scale'].default_value=2.1; no.inputs['Detail'].default_value=12; no.inputs['Roughness'].default_value=.58; no.inputs['Distortion'].default_value=.5; t.links.new(mp.outputs[0],no.inputs[0])
cr=t.nodes.new('ShaderNodeValToRGB'); cr.color_ramp.elements[0].position=.33; cr.color_ramp.elements[0].color=(.022,.03,.04,1); cr.color_ramp.elements[1].position=.7; cr.color_ramp.elements[1].color=(.26,.31,.35,1); t.links.new(no.outputs[0],cr.inputs[0])
s=t.nodes.new('ShaderNodeSeparateXYZ'); t.links.new(tc.outputs['Generated'],s.inputs[0]); mr=t.nodes.new('ShaderNodeMapRange'); mr.inputs[1].default_value=-.05; mr.inputs[2].default_value=.3; mr.inputs[3].default_value=.8; mr.inputs[4].default_value=0; t.links.new(s.outputs[2],mr.inputs[0])
mx=t.nodes.new('ShaderNodeMix'); mx.data_type='RGBA'; mx.inputs['B'].default_value=(.24,.3,.335,1); t.links.new(mr.outputs[0],mx.inputs['Factor']); t.links.new(cr.outputs[0],mx.inputs['A']); t.links.new(mx.outputs['Result'],bg.inputs[0]); bg.inputs[1].default_value=1.0
l=bpy.data.lights.new('gun','SUN'); l.energy=.9; l.angle=.35; l.color=(.75,.86,1); o=bpy.data.objects.new('gun',l); sc.collection.objects.link(o); o.rotation_euler=(-.75,.5,0)
# kamera
c=bpy.data.cameras.new('c'); co_=bpy.data.objects.new('c',c); sc.collection.objects.link(co_); sc.camera=co_; c.clip_start=.01; c.clip_end=12000; co_.matrix_world=Matrix.Translation(EYE)@LOOK@Matrix.Rotation(math.pi,4,'Z')@Matrix.Rotation(math.pi/2,4,'X'); c.angle=math.radians(50 if ADS else 74)
if ADS: root.matrix_world=Matrix.Translation(EYE+Vector((-.0,.02,.039)))@LOOK
c.dof.use_dof=True; c.dof.focus_distance=9; c.dof.aperture_fstop=16 if not ADS else 11; c.lens_unit='FOV'
vl=sc.view_layers[0]; vl.use_pass_mist=True; ws=sc.world.mist_settings; ws.start=6; ws.depth=190; ws.falloff='LINEAR'; g0.hide_render=False
sc.view_settings.view_transform='AgX'; sc.view_settings.look='AgX - Medium High Contrast'; sc.view_settings.exposure=.35
sc.render.engine='CYCLES'; sc.cycles.samples=int(__import__('os').environ.get('S','40')); sc.cycles.use_denoising=True; sc.cycles.max_bounces=5; sc.cycles.sample_clamp_indirect=4
k=float(__import__('os').environ.get('K','.5')); sc.render.resolution_x=1920; sc.render.resolution_y=888; sc.render.resolution_percentage=int(k*100)

bpy.ops.wm.save_as_mainfile(filepath=f'/tmp/as/{out}.blend'); im=sc.render.image_settings
try: im.media_type='MULTI_LAYER_IMAGE'
except Exception as e: pass
im.file_format='OPEN_EXR_MULTILAYER'; im.color_depth='16'; sc.render.filepath=f'/tmp/as/{out}.exr'; bpy.ops.render.render(write_still=True)
