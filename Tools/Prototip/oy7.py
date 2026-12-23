# Balistik kalkan: kavisli govde, cam, percin, kenar fitili, yipranmis boya
import bpy,sys,math,bmesh,numpy as np; sys.path.insert(0,'/tmp/as'); src=open('/tmp/as/oy6.py').read()
from ihrac import *; from mathutils import Vector,Matrix; OUT='/tmp/as/oy/'; import gun
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene
i=src.index("def isle("); j=src.index("src=open('/tmp/as/gun.py')"); exec(src[i:j])
par=[]
def ekle(bm,mt,bev=0):
    me=bpy.data.meshes.new('p'); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(me); bm.free(); me.materials.append(mt); o=bpy.data.objects.new('p',me); sc.collection.objects.link(o)
    if bev: m=o.modifiers.new('b','BEVEL'); m.width=bev; m.segments=2; m.limit_method='ANGLE'; m.angle_limit=.6
    par.append(o)
W,H,R=.29,.60,.62    # yari en, yari boy, kavis yaricapi
def P(x,z,d): a=x/R; return Vector((math.sin(a)*(R+d),-(math.cos(a)*(R+d)-R),z))   # one dogru -Y
def koseli(x0,x1,z0,z1,r,n=5):
    q=[]
    for cx,cz,a0 in((x1-r,z1-r,0),(x0+r,z1-r,90),(x0+r,z0+r,180),(x1-r,z0+r,270)):
        for k in range(n+1): a=math.radians(a0+90*k/n); q.append((cx+r*math.cos(a),cz+r*math.sin(a)))
    return q
def levha(x0,x1,z0,z1,r,d0,d1,mt,bev):
    # ince izgara: kavis icin x boyunca bol
    bm=bmesh.new(); K=koseli(x0,x1,z0,z1,r); xs=sorted({round(x,4) for x,_ in K}|{round(x0+(x1-x0)*k/16,4) for k in range(17)}); 
    def sinir(x):
        zt,zb=z1,z0
        if x>x1-r: e=r-math.sqrt(max(0,r*r-(x-(x1-r))**2)); zt-=e; zb+=e
        if x<x0+r: e=r-math.sqrt(max(0,r*r-((x0+r)-x)**2)); zt-=e; zb+=e
        return zb,zt
    ar=[]
    for x in xs: zb,zt=sinir(x); ar.append([bm.verts.new(P(x,z,d)) for z in(zb,zt) for d in(d0,d1)])
    for a,b in zip(ar,ar[1:]):
        for f in((a[1],b[1],b[3],a[3]),(a[0],a[2],b[2],b[0]),(a[2],a[3],b[3],b[2]),(a[0],b[0],b[1],a[1])): 
            try: bm.faces.new(f)
            except ValueError: pass
    for e in(ar[0],ar[-1]):
        try: bm.faces.new((e[0],e[1],e[3],e[2]))
        except ValueError: pass
    bmesh.ops.remove_doubles(bm,verts=bm.verts,dist=1e-5); ekle(bm,mt,bev)
govde=gun.gunmat('kalkan',(.03,.034,.04),.35,.5,.9); lastik=gun.gunmat('fitil',(.008,.008,.009),0,.75,0); cam=gun.gunmat('cam',(.012,.02,.024),0,.08,0); civ=gun.gunmat('civata',(.12,.12,.125),.8,.35,.5); bant=gun.gunmat('bant',(.42,.40,.34),0,.55,.2)
levha(-W-.008,W+.008,-H-.008,H+.008,.075,-.006,.012,lastik,.003); levha(-W+.006,W-.006,-H+.006,H-.006,.066,.0,.020,govde,.004)
levha(-.135,.135,.27,.45,.025,.016,.032,govde,.004); levha(-.112,.112,.29,.43,.016,.030,.034,cam,.001)
levha(-W+.02,W-.02,-.13,-.075,.004,.0195,.0212,bant,0); levha(-.2,.2,-.46,-.20,.03,.016,.026,govde,.004)
for x in(-.245,-.082,.082,.245):
    for z in(-.53,-.03,.20,.53): 
        if abs(x)<.1 and z==.20: continue
        bm=bmesh.new(); bmesh.ops.create_cone(bm,cap_ends=True,segments=10,radius1=.0105,radius2=.008,depth=.008); p=P(x,z,.022); n=Vector((math.sin(x/R),-math.cos(x/R),0)); bmesh.ops.transform(bm,verts=bm.verts,matrix=Matrix.Translation(p)@n.to_track_quat('Z','Y').to_matrix().to_4x4()); ekle(bm,civ)
bpy.context.view_layer.update(); dg=bpy.context.evaluated_depsgraph_get()
for o in par: me=bpy.data.meshes.new_from_object(o.evaluated_get(dg)); o.modifiers.clear(); o.data=me
bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in par]; bpy.context.view_layer.objects.active=par[0]; bpy.ops.object.join(); g=par[0]; g.data.shade_smooth(); g.data.set_sharp_from_angle(angle=.5)
w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(1,1,1,1); isle(g,'kalkan',512,Matrix()); print('TAMAM')
