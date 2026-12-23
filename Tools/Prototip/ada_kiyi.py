# yakin kiyi: arazi + kayalar (isigi islenmis tek doku) ve agac kartlari
import sys,json; sys.path.insert(0,'/tmp/as'); from ada_ortak import *; from ihrac import *
OUT='/tmp/as/oy/ada/'
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene; M=malz(); gok(sc,1.0); r=random.Random(11)
X0,X1,Z0,Z1=-100,100,-62,112; D=1.7; nx=int((X1-X0)/D)+1; nz=int((Z1-Z0)/D)+1
H={}; V=[];ix={}
for i in range(nx):
    for j in range(nz):
        X,Z=X0+i*D,Z0+j*D; h,d=kiyi(X,Z)
        if d>-9: ix[i,j]=len(V); V.append((-X,-Z,h-8.0)); H[i,j]=(h,d)
F=[(ix[i,j],ix[i+1,j],ix[i+1,j+1],ix[i,j+1]) for i in range(nx-1) for j in range(nz-1) if all(k in ix for k in((i,j),(i+1,j),(i+1,j+1),(i,j+1)))]
# malzeme: islak kum, kuru kum, orman tabani, kaya (yukseklik + egim)
m=bpy.data.materials.new('kiyi'); m.use_nodes=True; t=m.node_tree; b=t.nodes['Principled BSDF']; K=t.links.new; N=t.nodes.new; g=N('ShaderNodeNewGeometry'); s=N('ShaderNodeSeparateXYZ'); K(g.outputs['Position'],s.inputs[0]); n=N('ShaderNodeTexNoise'); n.inputs['Scale'].default_value=.35; n.inputs['Detail'].default_value=12; K(g.outputs['Position'],n.inputs[0]); ns=N('ShaderNodeTexNoise'); ns.inputs['Scale'].default_value=3; ns.inputs['Detail'].default_value=10; K(g.outputs['Position'],ns.inputs[0])
def ma(op,a,c):
    x=N('ShaderNodeMath'); x.operation=op
    for i,v in enumerate((a,c)):
        if isinstance(v,(int,float)): x.inputs[i].default_value=v
        else: K(v,x.inputs[i])
    return x.outputs[0]
z=ma('ADD',ma('ADD',s.outputs[2],8.0),ma('MULTIPLY',ma('SUBTRACT',n.outputs[0],.5),1.2)); cr=N('ShaderNodeValToRGB'); e=cr.color_ramp.elements; mr=N('ShaderNodeMapRange'); mr.inputs[1].default_value=-1; mr.inputs[2].default_value=7; K(z,mr.inputs[0]); K(mr.outputs[0],cr.inputs[0])
def P_(h): return (h+1)/8
e[0].position=P_(-.3); e[0].color=(.06,.17,.15,1); e[1].position=1; e[1].color=(.04,.06,.018,1)
for h,c in((0,(.16,.19,.14)),(.12,(.62,.64,.60)),(.3,(.60,.60,.55)),(.42,(.25,.19,.12)),(.8,(.50,.40,.26)),(1.7,(.58,.47,.31)),(2.5,(.16,.13,.06)),(3.3,(.05,.075,.02))): x=e.new(P_(h)); x.color=(*c,1)
kr=N('ShaderNodeValToRGB'); kr.color_ramp.elements[0].color=(.07,.06,.05,1); kr.color_ramp.elements[0].position=.3; kr.color_ramp.elements[1].color=(.27,.24,.19,1); kr.color_ramp.elements[1].position=.7; K(ns.outputs[0],kr.inputs[0]); sn=N('ShaderNodeSeparateXYZ'); K(g.outputs['Normal'],sn.inputs[0]); mk=N('ShaderNodeMapRange'); mk.inputs[1].default_value=.80; mk.inputs[2].default_value=.66; K(ma('ADD',sn.outputs[2],ma('MULTIPLY',ma('SUBTRACT',ns.outputs[0],.5),.25)),mk.inputs[0]); mx=N('ShaderNodeMix'); mx.data_type='RGBA'; K(mk.outputs[0],mx.inputs['Factor']); K(cr.outputs[0],mx.inputs['A']); K(kr.outputs[0],mx.inputs['B']); K(mx.outputs['Result'],b.inputs['Base Color']); b.inputs['Roughness'].default_value=.95; b.inputs['Specular IOR Level'].default_value=0
bu=N('ShaderNodeBump'); bu.inputs['Distance'].default_value=.35; K(ns.outputs[0],bu.inputs['Height']); K(bu.outputs[0],b.inputs['Normal'])
o=agla('arazi',V,F,[0]*len(F),[m]); sc.collection.objects.link(o)
if o.data.polygons[0].normal.z<0: o.data.flip_normals()
o.data.shade_smooth()
# kayalar
def kaya(X,Z,R):
    h,d=kiyi(X,Z); bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=3,radius=1); k=bpy.context.object; q=r.uniform(0,99); sx,sy,sz=r.uniform(.8,1.4),r.uniform(.8,1.3),r.uniform(.6,1.1)
    for v in k.data.vertices: c=v.co.copy(); f=1+.55*noise.noise(c*1.1+Vector((q,0,0)))+.2*noise.noise(c*3+Vector((q,5,0))); v.co=Vector((c.x*sx,c.y*sy,c.z*sz))*R*f
    k.location=(-X,-Z,h-8+R*.1); k.rotation_euler=(0,0,r.uniform(0,6)); k.data.materials.append(m); k.data.shade_smooth(); return k
KY=[]; 
while len(KY)<34:
    X,Z=r.uniform(-60,60),r.uniform(-40,48); h,d=kiyi(X,Z)
    if not(-4<d<5) or abs(X)<15: continue
    KY.append(kaya(X,Z,r.uniform(.8,3.4)))
KY.append(kaya(-9,30.5,3.0)); KY.append(kaya(10,29.5,2.4))
bpy.ops.object.select_all(action='DESELECT'); [k.select_set(True) for k in KY+[o]]; bpy.context.view_layer.objects.active=o; bpy.ops.object.transform_apply(location=True,rotation=True,scale=True); bpy.ops.object.join(); me=o.data
u=me.uv_layers[0] if me.uv_layers else me.uv_layers.new(name='UVMap')
for u_ in list(me.uv_layers)[1:]: me.uv_layers.remove(u_)
u=me.uv_layers[0]; co=np.zeros(len(me.vertices)*3,np.float32); me.vertices.foreach_get('co',co); co=co.reshape(-1,3); vi=np.zeros(len(me.loops),np.int32); me.loops.foreach_get('vertex_index',vi); uv=np.stack([(-co[vi,0]-X0)/(X1-X0),(-co[vi,1]-Z0)/(Z1-Z0+3)],1); u.uv.foreach_set('vector',uv.astype(np.float32).ravel())
# kartlar
ATLAS=json.load(open('/tmp/as/oy/ada/atlas.json')); KT=[]; noktalar={}
def bos(X,Z,a,tur):
    for x,y in noktalar.get(tur,[]):
        if (x-X)**2+(y-Z)**2<a*a: return False
    noktalar.setdefault(tur,[]).append((X,Z)); return True
def dene(tur,adlar,n,dmin,dmax,ara,s0,s1,merkez=0):
    say=0
    for _ in range(n*400):
        X,Z=r.uniform(-92,92),r.uniform(-52,104); h,d=kiyi(X,Z)
        if not(dmin<d<dmax) or (abs(X)<7.5 and Z<44): continue
        if not bos(X,Z,ara,tur): continue
        KT.append((adlar[r.randrange(len(adlar))],X,h-8,Z,r.uniform(s0,s1),r.random()<.5)); say+=1
        if say>=n: break
    print(tur,say,flush=True)
dene('palm',['p0','p1','p2'],64,3.5,13,4.2,.55,1.05); dene('duvar',['w0','w1'],74,11,60,9.0,.8,1.25); dene('agac',['a0','a1','a2'],46,12,45,8,.9,1.35); dene('cali',['c0','c1'],90,8,22,3.0,.7,1.4)
# golge icin gercek bitkiler
B={'p0':palmiye('p0',3,M),'p1':palmiye('p1',8,M),'p2':palmiye('p2',21,M),'a0':yaprakli('a0',1,M),'a1':yaprakli('a1',5,M),'a2':yaprakli('a2',9,M),'c0':cali('c0',1,M),'c1':cali('c1',4,M)}
for ad,X,Y,Z,s,ay in KT:
    for ek in ([(0,0)] if ad[0]!='w' else [(-5,1),(0,2),(5,1)]):
        q=bpy.data.objects.new('g',B[ad if ad[0]!='w' else 'a%d'%r.randrange(3)].data); q.location=(-X+ek[0]*s,-Z+ek[1]*s,Y); q.scale=(s*(.8 if ad[0]=='w' else 1),)*3; q.rotation_euler=(0,0,r.uniform(0,6)); sc.collection.objects.link(q)
me.uv_layers.active_index=0; me.uv_layers[0].active_render=True; o.data.uv_layers.active=o.data.uv_layers[0]; sc.render.engine='CYCLES'; sc.cycles.samples=40; sc.cycles.use_denoising=False; im=bpy.data.images.new('k',2048,2048,alpha=False,float_buffer=True); im.colorspace_settings.name='Non-Color'; nd=N('ShaderNodeTexImage'); nd.image=im; t.nodes.active=nd
bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active=o; sc.render.bake.margin=4
P,NO,U,T,_,_=kose(me,o.matrix_world); mesh_yaz(OUT+'kiyi.bytes',P,NO,U,T)
bpy.ops.object.bake(type='COMBINED'); a=np.zeros(2048*2048*4,np.float32); im.pixels.foreach_get(a); np.save(OUT+'kiyi_renk.npy',a.reshape(2048,2048,4)[::-1,:,:3]); print('kiyi pisti',flush=True)
# kart agi (unity koordinat): normal = (faz, salinim, 0)
P=[];NN=[];UU=[];TT=[]
for ad,X,Y,Z,s,ay in sorted(KT,key=lambda k:-(k[1]**2+k[3]**2)):
    A=ATLAS[ad]; w,h=A['w']*s,A['h']*s; y0=Y-A['alt']*s; u0,v0,u1,v1=A['uv']; 
    if ay: u0,u1=u1,u0
    yon=Vector((X,0,Z-2)).normalized(); sag=Vector((yon.z,0,-yon.x)); f=r.random(); i=len(P); k=.25 if ad[0]=='w' else 1
    for a_,b_ in((-1,0),(1,0),(1,1),(-1,1)):
        q=Vector((X,y0,Z))+sag*(a_*w/2)+Vector((0,b_*h,0)); P.append((-q.x,-q.z,q.y)); NN.append((-f,0,0) if not b_ else (-f,0,k)); UU.append((u1 if a_>0 else u0,v1 if b_ else v0))
    TT+=[(i,i+1,i+2),(i,i+2,i+3)]
mesh_yaz(OUT+'kart.bytes',P,NN,UU,TT); print('KART',len(KT))
