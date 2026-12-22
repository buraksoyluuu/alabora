import bpy,sys,math,numpy as np; sys.path.insert(0,'/tmp/as'); import gun; from ihrac import *; from mathutils import Vector,Matrix
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene; OUT='/tmp/as/oy/'
def imp(f):
    n0=set(bpy.data.objects); bpy.ops.wm.fbx_import(filepath='/tmp/as/tf/'+f); return [o for o in bpy.data.objects if o not in n0]
arms=imp('Arms.fbx'); wp=imp('Terraformer_Weapon_A_1P.fbx'); A=[o for o in arms if o.type=='ARMATURE'][0]; W=[o for o in wp if o.type=='ARMATURE'][0]; M=[o for o in arms if o.type=='MESH'][0]
print('ARM MESH',[(o.name,len(o.data.vertices)) for o in arms if o.type=='MESH'])
used={M.vertex_groups[g.group].name for v in M.data.vertices for g in v.groups if g.weight>.001}; names=[b.name for b in A.data.bones if b.name in used]; print('kemik',len(names))
Aw=np.array(A.matrix_world); rest=[Aw@np.array(A.data.bones[n].matrix_local) for n in names]; sira={n:i for i,n in enumerate(names)}
P,N,U,T,vi,mi=kose(M.data,M.matrix_world); B,Wt=agirlik(M,vi,sira); print('UV',U.min(0),U.max(0)); mesh_yaz(OUT+'kol.bytes',P,N,U,T,B,Wt)
WM=np.array(W.matrix_world); BI=np.linalg.inv(np.array([[1,0,0,0],[0,0,-1,0],[0,1,0,0],[0,0,0,1.]]))
def klip(ad,adim,mx=None):
    res=[]; objs=[]
    for arm,f in((A,f'Firstperson--{ad}.anim.fbx'),(W,f'Firstperson--{ad}_Weapon.anim.fbx')):
        n=imp(f); objs+=n; mp={o.name.split('.')[0]:o for o in n}
        for b in arm.pose.bones:
            for c in list(b.constraints): b.constraints.remove(c)
            if b.name in mp: c=b.constraints.new('COPY_TRANSFORMS'); c.target=mp[b.name]
    ac=[o.animation_data.action for o in objs if o.animation_data and o.animation_data.action]; e=int(max(a.frame_range[1] for a in ac)); s=int(min(a.frame_range[0] for a in ac)); print(ad,'kare',s,e)
    fr=list(range(s,(min(e,mx) if mx else e)+1,adim))
    for f in fr:
        sc.frame_set(f); bpy.context.view_layer.update(); k=[cev(Aw@np.array(A.pose.bones[n].matrix)) for n in names]; k.append(cev(WM@np.array(W.pose.bones['Main'].matrix)@BI)); k.append(cev(WM@np.array(W.pose.bones['Magazine'].matrix)@BI)); res.append(k)
    for o in objs: bpy.data.objects.remove(o)
    return res
KL={}
KL['bos']=(10,1,klip('Idle',3,181)); KL['ates']=(30,0,klip('Shoot',1)); KL['doldur']=(15,0,klip('Reload',2)); KL['nisan']=(10,1,klip('ScopeAim',3,91)); KL['kosu']=(15,1,klip('Run',2))
anim_yaz(OUT+'kol_anim.bytes',[bindinv(x) for x in rest]+[np.eye(4)]*2,KL)
# tufek: govde ve sarjor ayri; renk/puruz isleme
g=gun.build('tufek'); me=g.data; g.select_set(True); bpy.context.view_layer.objects.active=g
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=math.radians(60),island_margin=0); bpy.ops.uv.average_islands_scale(); bpy.ops.uv.pack_islands(rotate=True,margin_method='FRACTION',margin=.003,shape_method='AABB'); bpy.ops.object.mode_set(mode='OBJECT')
P,N,U,T,vi,mi=kose(me,Matrix(((1,0,0,0),(0,0,-1,0),(0,1,0,0),(0,0,0,1)))); mats=[m.name.split('.')[0] for m in me.materials]; print(mats)
# yerel eksen: P blender (x=-sag, y=-ileri, z=yukari)
ce=P[T].mean(1); fw,up=-ce[:,1],ce[:,2]; cam=np.isin(mi,[i for i,m in enumerate(mats) if m in('mercek',)]); nok=np.isin(mi,[i for i,m in enumerate(mats) if m=='nokta']); sj=(up<.0135)&(fw>.085)&(fw<.19)&~cam&~nok
for ad,k in(('tufek',~(cam|nok|sj)),('sarjor',sj)): L=np.unique(T[k]); q=-np.ones(len(P),int); q[L]=np.arange(len(L)); mesh_yaz(OUT+ad+'.bytes',P[L],N[L],U[L],q[T[k]])
print('NOKTA',P[T[nok]].reshape(-1,3).mean(0) if nok.any() else None)
sc.render.engine='CYCLES'; sc.cycles.samples=24; sc.render.bake.margin=4; w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True
im=bpy.data.images.new('t',1024,1024,alpha=False,float_buffer=True); im.colorspace_settings.name='Non-Color'
for m in me.materials: n=m.node_tree.nodes.new('ShaderNodeTexImage'); n.image=im; m.node_tree.nodes.active=n
def al(): a=np.zeros(1024*1024*4,np.float32); im.pixels.foreach_get(a); return a.reshape(1024,1024,4)[::-1,:,:3].copy()
for x in list(bpy.data.objects):
    if x is not g: bpy.data.objects.remove(x)
w.node_tree.nodes['Background'].inputs[0].default_value=(1,1,1,1)
bpy.ops.object.bake(type='AO'); ao=al()
for kn in('Base Color','Roughness'):
    for m in me.materials:
        t=m.node_tree; b=t.nodes['Principled BSDF']; e=t.nodes.new('ShaderNodeEmission'); s=b.inputs[kn]
        if s.links: t.links.new(s.links[0].from_socket,e.inputs[0])
        else: v=s.default_value; e.inputs[0].default_value=(*v[:3],1) if hasattr(v,'__len__') else (v,v,v,1)
        t.links.new(e.outputs[0],t.nodes['Material Output'].inputs[0])
    bpy.ops.object.bake(type='EMIT'); np.save(OUT+('tufek_renk.npy' if kn=='Base Color' else 'tufek_puruz.npy'),al())
np.save(OUT+'tufek_ao.npy',ao); print('TAMAM')
