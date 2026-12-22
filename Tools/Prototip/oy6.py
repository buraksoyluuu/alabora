import bpy,sys,math,json,numpy as np,bmesh; sys.path.insert(0,'/tmp/as'); from ihrac import *; from mathutils import Vector,Matrix
OUT='/tmp/as/oy/'
bpy.ops.wm.open_mainfile(filepath='/tmp/as/oy1.blend')
for n in('sabit','guverte'):
    o=bpy.data.objects[n]; me=o.data
    if n=='sabit': me.shade_smooth(); me.set_sharp_from_angle(angle=.55)
    P,N,U,T,vi,mi=kose(me,o.matrix_world); mesh_yaz(OUT+n+'.bytes',P,N,U,T)
s=json.load(open(OUT+'sahne.json')); L=[]
for x0,x1,y0,y1,z0,z1 in s['carp']: L.append('kutu %.3f %.3f %.3f %.3f %.3f %.3f'%(-(x0+x1)/2,(z0+z1)/2,-(y0+y1)/2,x1-x0,z1-z0,y1-y0))
for p,t,e,c,a in s['lamba']:
    d=(Vector(t)-Vector(p)).normalized(); k=e/(4*math.pi**2); L.append('lamba %.3f %.3f %.3f %.4f %.4f %.4f %.4f %.3f %.3f %.3f'%(-p[0],p[2],-p[1],-d.x,d.z,-d.y,math.cos(math.radians(a/2)),c[0]*k,c[1]*k,c[2]*k))
open(OUT+'sahne.txt','w').write('\n'.join(L)+'\n'); print(open(OUT+'sahne.txt').read())
# pompali ve varil
import gun
def isle(g,ad,b=1024,F=Matrix(((1,0,0,0),(0,0,-1,0),(0,1,0,0),(0,0,0,1)))):
    sc=bpy.context.scene; bpy.ops.object.select_all(action='DESELECT'); g.select_set(True); bpy.context.view_layer.objects.active=g; me=g.data
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=math.radians(60),island_margin=0); bpy.ops.uv.average_islands_scale(); bpy.ops.uv.pack_islands(rotate=True,margin_method='FRACTION',margin=.004,shape_method='AABB'); bpy.ops.object.mode_set(mode='OBJECT')
    P,N,U,T,vi,mi=kose(me,F); mesh_yaz(OUT+ad+'.bytes',P,N,U,T); sc.render.engine='CYCLES'; sc.cycles.samples=16; sc.render.bake.margin=4
    im=bpy.data.images.new('t',b,b,alpha=False,float_buffer=True); im.colorspace_settings.name='Non-Color'
    for m in me.materials: n=m.node_tree.nodes.new('ShaderNodeTexImage'); n.image=im; m.node_tree.nodes.active=n
    al=lambda:(lambda a:(im.pixels.foreach_get(a),a.reshape(b,b,4)[::-1,:,:3].copy())[1])(np.zeros(b*b*4,np.float32))
    for x in list(bpy.data.objects):
        if x is not g: bpy.data.objects.remove(x)
    bpy.ops.object.bake(type='AO'); np.save(OUT+ad+'_ao.npy',al())
    for kn,ek in(('Base Color','renk'),('Roughness','puruz')):
        for m in me.materials:
            t=m.node_tree; q=t.nodes['Principled BSDF']; e=t.nodes.new('ShaderNodeEmission'); s_=q.inputs[kn]
            if s_.links: t.links.new(s_.links[0].from_socket,e.inputs[0])
            else: v=s_.default_value; e.inputs[0].default_value=(*v[:3],1) if hasattr(v,'__len__') else (v,v,v,1)
            t.links.new(e.outputs[0],t.nodes['Material Output'].inputs[0])
        bpy.ops.object.bake(type='EMIT'); np.save(OUT+f'{ad}_{ek}.npy',al())
src=open('/tmp/as/gun.py').read(); i=src.index("    B=.066\n"); j=src.index("    bpy.ops.object.select_all(action='DESELECT')")
ns={}
exec(src[:i].replace("def build(name='Karabina')","def build(name='Pompali')")+'''    B=.066
    wood=gunmat('ahsap',(.085,.034,.013),0,.42,.2)
    prof([(-.055,.03),(.02,.022),(.125,.026),(.16,.036),(.165,.088),(-.03,.09),(-.055,.075)],.032,metal,.004)
    box(.045,.115,.052,.074,.0335,metal,0,.001)
    prof([(.022,.024),(.028,-.006),(.07,-.006),(.08,.024),(.074,.024),(.066,-.001),(.032,-.001),(.027,.024)],.012,metal,.0008)
    prof([(.046,.022),(.053,.022),(.056,.008),(.06,.001),(.055,.002),(.05,.01)],.006,metal,.0006)
    prof([(-.022,.028),(.024,.026),(.018,.004),(.01,-.03),(-.004,-.078),(-.042,-.07),(-.026,-.03),(-.03,.01)],.028,wood,.007)
    prof([(-.27,.078),(-.09,.074),(-.05,.07),(-.05,.034),(-.12,.028),(-.2,.004),(-.262,-.042),(-.275,-.038)],.036,wood,.007)
    prof([(-.284,.08),(-.272,.08),(-.272,-.044),(-.284,-.044)],.038,poly,.003)
    lathe([(.16,.0135),(.6,.0125),(.62,.0125),(.62,.0092),(.6,.0092)],.076,metal)
    lathe([(.16,.0145),(.52,.0145),(.535,.012),(.54,.012)],.046,metal)
    lathe([(.225,.02),(.235,.0235),(.4,.0235),(.41,.02)],.046,wood,seg=20)
    for k in range(9): lathe([(.245+k*.017,.0238),(.249+k*.017,.0246),(.253+k*.017,.0246),(.257+k*.017,.0238)],.046,wood,seg=20,cap=False)
    box(.5,.512,.034,.09,.012,metal,0,.002)
    prof([(.585,.088),(.605,.088),(.602,.1),(.595,.1)],.004,metal,.0006)
    prof([(-.04,.09),(.15,.088),(.15,.093),(-.04,.095)],.012,metal,.001)
'''+src[j:],ns)
bpy.ops.wm.read_factory_settings(use_empty=True); w=bpy.data.worlds.new('w'); bpy.context.scene.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(1,1,1,1)
g=ns['build'](); isle(g,'pompali')
import oy_parca as P_; P_.varil(0,0,P_.mavi); v=[o for o in bpy.data.objects if o.name.startswith('varil')][0]; v.data.transform(Matrix.Translation((0,0,-.44)))
w=bpy.data.worlds.new('w'); bpy.context.scene.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(1,1,1,1); isle(v,'varil',512,Matrix())
print('TAMAM')
