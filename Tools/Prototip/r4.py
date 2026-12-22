import bpy,math,sys
from mathutils import Vector,Matrix
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene
def imp(f):
    n0=set(bpy.data.objects); a0=set(bpy.data.actions)
    bpy.ops.wm.fbx_import(filepath='/tmp/as/tf/'+f)
    return [o for o in bpy.data.objects if o not in n0],[a for a in bpy.data.actions if a not in a0]
arms,_=imp('Arms.fbx'); wp,_=imp('Terraformer_Weapon_A_1P.fbx')
A=[o for o in arms if o.type=='ARMATURE'][0]; W=[o for o in wp if o.type=='ARMATURE'][0]
print('ARMS',[(o.name,o.type,[round(x,2) for x in o.dimensions]) for o in arms if o.type!='EMPTY']); print([b.name for b in A.data.bones])
def mat(n,p):
    m=bpy.data.materials.new(n); m.use_nodes=True; t=m.node_tree; b=t.nodes['Principled BSDF']
    def im(f,cs):
        x=t.nodes.new('ShaderNodeTexImage'); x.image=bpy.data.images.load(f'/tmp/as/tx/{f}.png'); x.image.colorspace_settings.name=cs; return x
    t.links.new(im(p+'_a','sRGB').outputs[0],b.inputs['Base Color'])
    nm=t.nodes.new('ShaderNodeNormalMap'); t.links.new(im(p+'_n','Non-Color').outputs[0],nm.inputs['Color']); t.links.new(nm.outputs[0],b.inputs['Normal'])
    k=im(p+'_m','Non-Color'); s=t.nodes.new('ShaderNodeSeparateColor'); t.links.new(k.outputs[0],s.inputs[0]); t.links.new(s.outputs[0],b.inputs['Metallic'])
    inv=t.nodes.new('ShaderNodeMath'); inv.operation='SUBTRACT'; inv.inputs[0].default_value=1; t.links.new(k.outputs[1],inv.inputs[1]); t.links.new(inv.outputs[0],b.inputs['Roughness'])
    return m
ma,mw=mat('arm','arm'),mat('wp','wp')
for o in arms:
    if o.type=='MESH': o.data.materials.clear(); o.data.materials.append(ma)
for o in wp:
    if o.type=='MESH': 
        for i in range(len(o.data.materials)): o.data.materials[i]=mw
def drive(arm,f):
    n,ac=imp(f); m={}
    for o in n:
        o.hide_render=True; k=o.name.split('.')[0]; m[k]=o
    for b in arm.pose.bones:
        if b.name in m:
            c=b.constraints.new('COPY_TRANSFORMS'); c.target=m[b.name]
    return m
clip=sys.argv[-2]; fr=int(sys.argv[-1])
ea=drive(A,f'Firstperson--{clip}.anim.fbx'); ew=drive(W,f'Firstperson--{clip}_Weapon.anim.fbx')
print('E roots',[(k,o.parent.name if o.parent else None,[round(x,4) for x in o.matrix_world.to_scale()]) for k,o in list(ea.items())[:3]+list(ew.items())[:3]])
sc.frame_set(fr); bpy.context.view_layer.update()
for b in A.pose.bones:
    if any(k in b.name for k in('Camera','Head','Weapon','Attach','Hand')) : print(b.name,[round(x,3) for x in (A.matrix_world@b.matrix).translation])
print('W main',[round(x,3) for x in (W.matrix_world@W.pose.bones['Main'].matrix).translation], W.matrix_world)

att=ea.get('Right_Hand_Attach'); wroot=[o for o in ew.values() if o.parent is None]
print('attach',att.matrix_world.to_translation(),'wroot',[ (o.name,o.matrix_world.to_translation()[:]) for o in wroot])

import sys; sys.path.insert(0,'/tmp/as'); import gun
g=gun.build(); mb=W.pose.bones['Main']; mw_=(W.matrix_world@mb.matrix); lo_,ro_,_=mw_.decompose(); g.matrix_world=Matrix.LocRotScale(lo_,ro_,Vector((1,1,1)))
for o in wp:
    if o.type=='MESH': o.hide_render=True; bpy.data.objects.remove(o)
for n in ma.node_tree.nodes:
    if n.type=='TEX_IMAGE' and n.image.filepath.endswith('arm_a.png'): n.image=bpy.data.images.load('/tmp/as/tx/arm_a2.png')
sc.render.engine='CYCLES'; sc.cycles.samples=24; sc.cycles.use_denoising=False; sc.render.resolution_x=900; sc.render.resolution_y=500
w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.6,.7,.8,1)
l=bpy.data.lights.new('s','SUN'); l.energy=3; lo=bpy.data.objects.new('s',l); lo.rotation_euler=(.7,.3,.5); sc.collection.objects.link(lo)
c=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',c); sc.collection.objects.link(co); sc.camera=co; c.clip_start=.01
import mathutils
co.location=(0,0,0); co.rotation_euler=(math.pi/2,0,math.pi); c.angle=math.radians(75)
sc.render.filepath=f'/tmp/as/v_{clip}_{fr}.png'; bpy.ops.render.render(write_still=True)
bpy.ops.wm.save_as_mainfile(filepath='/tmp/as/fp_'+clip+'.blend')
