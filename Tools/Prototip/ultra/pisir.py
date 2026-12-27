import sys; sys.path.insert(0,'Tools/Prototip/ultra')
import ultra; from ultra import *
ad=sys.argv[1]; hizli=len(sys.argv)>2; OUT='Tools/Prototip/ultra/out/'; os.makedirs(OUT,exist_ok=True); temizle(); sc=bpy.context.scene; getattr(ultra,ad)()
for o in list(GRUP):   # degistiricileri isle, ucgenle
    bpy.context.view_layer.objects.active=o; o.select_set(True)
    for m in list(o.modifiers): bpy.ops.object.modifier_apply(modifier=m.name)
    o.select_set(False)
gr={}
for o in GRUP: gr.setdefault(o['grup'],[]).append(o)
an=[]
for k,l in gr.items():
    bpy.ops.object.select_all(action='DESELECT')
    for o in l: o.select_set(True)
    bpy.context.view_layer.objects.active=l[0]; bpy.ops.object.join(); l[0].name=k; an.append(l[0])
bpy.ops.object.select_all(action='DESELECT')
for o in an: o.select_set(True)
bpy.context.view_layer.objects.active=an[0]; bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.quads_convert_to_tris(); bpy.ops.uv.smart_project(angle_limit=math.radians(62),island_margin=.0035,area_weight=.3); bpy.ops.uv.pack_islands(margin=.0035,rotate=True); bpy.ops.object.mode_set(mode='OBJECT')
print(ad,{o.name:len(o.data.polygons) for o in an})
sc.render.engine='CYCLES'; sc.cycles.samples=6 if hizli else 20; sc.cycles.device='CPU'; sc.render.bake.margin=6
for tur,boy in (('renk',1024),('puruz',512)):
    im=bpy.data.images.new(tur,boy,boy); im.colorspace_settings.name='sRGB' if tur=='renk' else 'Non-Color'
    for m in set(x for o in an for x in o.data.materials):
        t=m.node_tree; t.nodes['HEDEF'].image=im; t.nodes.active=t.nodes['HEDEF']; t.links.new(t.nodes['R1' if tur=='renk' else 'R2'].outputs[0],t.nodes['EM'].inputs[0])
    for o in an: o.select_set(True)
    sc.render.bake.use_clear=True; bpy.ops.object.bake(type='EMIT'); im.filepath_raw=OUT+f'{ad}_{tur}.png'; im.file_format='PNG'; im.save()
    from PIL import Image; Image.open(OUT+f'{ad}_{tur}.png').convert('RGB').save(OUT+f'{ad}_{tur}.jpg',quality=90,subsampling=0)
for o in an:
    me=o.data; n=len(me.loops); co=np.empty(len(me.vertices)*3,np.float32); me.vertices.foreach_get('co',co); co=co.reshape(-1,3); vi=np.empty(n,np.int32); me.loops.foreach_get('vertex_index',vi); no=np.empty(n*3,np.float32); me.corner_normals.foreach_get('vector',no); no=no.reshape(-1,3); uv=np.empty(n*2,np.float32); me.uv_layers.active.data.foreach_get('uv',uv); uv=uv.reshape(-1,2)
    q=np.hstack([co[vi][:,[0,2,1]],no[:,[0,2,1]],uv]); key=np.round(q,4); _,ix,inv=np.unique(key,axis=0,return_index=True,return_inverse=True); t=inv.reshape(-1,3)[:,[0,2,1]]; v=q[ix]
    yaz(OUT+(ad if o.name=='govde' else f'{ad}_{o.name}')+'.bytes',v[:,:3],v[:,3:6],v[:,6:8],t.astype(np.int32)); print('  ',o.name,len(v),'kose',len(t),'ucgen',v[:,:3].min(0).round(3),v[:,:3].max(0).round(3))
