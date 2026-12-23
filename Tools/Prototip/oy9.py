# Hafif makineli ve tabanca (kendi tasarimimiz) + menude gosterilecek silah resimleri
import bpy,sys,math,json,os,numpy as np,bmesh; sys.path.insert(0,'/tmp/as'); from ihrac import *; from mathutils import Vector,Matrix
OUT='/tmp/as/oy/'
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
SMG='''    B=.066
    prof([(-.06,.03),(.02,.024),(.082,.024),(.088,.004),(.142,.004),(.148,.03),(.2,.034),(.2,.05),(-.06,.05)],.026,poly,.002)
    prof([(-.075,.05),(.205,.05),(.205,.086),(-.06,.088),(-.075,.08)],.029,metal,.004)
    box(.035,.09,.054,.074,.0305,metal,0,.001)
    box(-.055,.2,.086,.094,.018,metal,0,.001)
    for k in range(12): box(-.05+k*.0208,-.04+k*.0208,.0935,.0985,.0205,metal,0,.0006)
    lathe([(.2,.021),(.215,.0235),(.33,.0235),(.34,.02)],B,poly,seg=20)
    for k in range(5):
        for sd in (-1,1): box(.226+k*.021,.238+k*.021,B-.006,B+.006,.0008,metal,sd*.0236,0)
    prof([(.235,.044),(.29,.044),(.284,.02),(.278,-.028),(.25,-.03),(.246,.01)],.024,poly,.005)
    lathe([(.33,.010),(.375,.010)],B,metal); lathe([(.372,.0165),(.378,.0175),(.51,.0175),(.516,.016),(.516,.006)],B,metal)
    prof([(-.022,.028),(.026,.026),(.018,.004),(.01,-.03),(-.002,-.076),(-.04,-.068),(-.026,-.03),(-.02,.006)],.028,poly,.006)
    prof([(.022,.024),(.028,-.004),(.068,-.004),(.078,.024),(.073,.024),(.064,0),(.032,0),(.027,.024)],.012,metal,.0008)
    prof([(.046,.024),(.053,.024),(.056,.01),(.06,.003),(.055,.004),(.05,.012)],.006,metal,.0006)
    prof([(.092,.01),(.137,.01),(.142,-.06),(.158,-.135),(.115,-.146),(.1,-.07)],.021,metal,.002)
    prof([(.111,-.14),(.16,-.128),(.162,-.136),(.113,-.151)],.026,poly,.002)
    for sd in(-1,1): lathe([(-.245,.0055),(-.06,.0055)],.074,metal,r0=sd*.0135,seg=12); lathe([(-.245,.0055),(-.06,.0055)],.05,metal,r0=sd*.0135,seg=12)
    prof([(-.262,.09),(-.244,.09),(-.244,.0),(-.256,-.03),(-.268,-.03)],.036,poly,.004)
    box(-.005,.035,.0985,.104,.022,metal,0,.001)
    lathe([(-.012,.0165),(-.012,.019),(-.008,.0215),(.045,.0215),(.05,.019),(.05,.0165),(-.012,.0165)],.124,metal,seg=28,cap=False)
'''
TAB='''    B=.066
    prof([(-.072,.05),(.142,.05),(.15,.056),(.15,.084),(.142,.088),(-.066,.088),(-.076,.08)],.027,metal,.003)
    for k in range(6):
        for sd in(-1,1): box(-.062+k*.0075,-.0585+k*.0075,.056,.083,.0012,poly,sd*.0136,0)
    box(.03,.078,.066,.0885,.0215,poly,0,.001)
    prof([(-.055,.052),(-.045,.03),(.02,.026),(.09,.026),(.128,.03),(.138,.036),(.138,.051),(-.055,.051)],.024,poly,.003)
    prof([(-.036,.034),(.02,.03),(.014,.004),(.004,-.034),(-.008,-.082),(-.052,-.074),(-.04,-.03),(-.042,.008),(-.05,.026)],.029,poly,.006)
    prof([(-.054,-.072),(-.006,-.082),(-.007,-.09),(-.056,-.08)],.031,metal,.002)
    prof([(.022,.03),(.026,.0),(.036,-.008),(.064,-.008),(.076,.004),(.08,.03),(.074,.03),(.07,.006),(.062,-.002),(.038,-.002),(.032,.004),(.028,.03)],.011,poly,.001)
    prof([(.044,.03),(.052,.03),(.055,.014),(.059,.006),(.054,.007),(.048,.016)],.006,metal,.0006)
    lathe([(.14,.0085),(.158,.0085),(.158,.0055),(.14,.0055)],.068,metal,seg=20)
    box(-.062,-.052,.087,.096,.02,metal,0,.001); box(.13,.137,.087,.096,.0045,metal,0,.0008)
    prof([(.082,.026),(.13,.028),(.13,.008),(.086,.008)],.02,metal,.002); lathe([(.128,.0075),(.134,.0075)],.018,poly,seg=16)
'''
def kur(g_):
    ns={}; exec(src[:i].replace("def build(name='Karabina')","def build(name='X')")+g_+src[j:],ns); return ns['build']
for ad,g_ in(('hafif',SMG),('tabanca',TAB)):
    bpy.ops.wm.read_factory_settings(use_empty=True); w=bpy.data.worlds.new('w'); bpy.context.scene.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(1,1,1,1)
    g=kur(g_)(); print(ad,len(g.data.polygons),flush=True); isle(g,ad,1024)
t=open('/tmp/as/oy6.py').read(); a=t.index("+'''    B=.066")+4; POM=t[a:t.index("'''+src[j:]")]; import gun
for ad,b in(('tufek',gun.build),('hafif',kur(SMG)),('tabanca',kur(TAB)),('pompali',kur(POM))):
    bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene; g=b()
    me=g.data; me.transform(Matrix(((1,0,0,0),(0,0,-1,0),(0,1,0,0),(0,0,0,1)))); C=[v.co for v in me.vertices]; lo=Vector([min(c[k] for c in C) for k in range(3)]); hi=Vector([max(c[k] for c in C) for k in range(3)]); m=(lo+hi)/2
    for q in me.materials:
        p=q.node_tree.nodes['Principled BSDF']; p.inputs['Metallic'].default_value=min(.5,p.inputs['Metallic'].default_value)
    w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.55,.6,.68,1); w.node_tree.nodes['Background'].inputs[1].default_value=2.2
    for e,loc,co in((60,(-1.2,-.4,1.3),(1,.85,.65)),(40,(-1.0,.9,.1),(.6,.8,1))): l=bpy.data.lights.new('l','AREA'); l.energy=e; l.color=co; l.size=.8; o=bpy.data.objects.new('l',l); sc.collection.objects.link(o); o.location=Vector(loc)+m; o.rotation_euler=(m-o.location).to_track_quat('-Z','Y').to_euler()
    c=bpy.data.cameras.new('c'); c.type='ORTHO'; c.ortho_scale=max(hi.y-lo.y,(hi.z-lo.z)*2.2)*1.06; co=bpy.data.objects.new('c',c); sc.collection.objects.link(co); sc.camera=co; co.location=m+Vector((-2,.0,.2)); co.rotation_euler=(m-co.location).to_track_quat('-Z','Y').to_euler()
    sc.render.engine='CYCLES'; sc.cycles.samples=48; sc.cycles.use_denoising=True; sc.render.film_transparent=True; sc.render.resolution_x=512; sc.render.resolution_y=232; sc.view_settings.view_transform='Standard'; sc.view_settings.exposure=1.2; sc.render.filepath=f'/tmp/as/oy/resim_{ad}.png'; sc.render.image_settings.color_mode='RGBA'; bpy.ops.render.render(write_still=True); print('resim',ad,flush=True)
