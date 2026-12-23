import bpy,math,sys,numpy as np,time
from mathutils import Vector
bpy.ops.wm.open_mainfile(filepath='/tmp/as/ada_gemi.blend'); sc=bpy.context.scene; O=bpy.data.objects
sc.render.engine='CYCLES'; sc.cycles.use_denoising=False; sc.render.bake.margin=6; sc.render.bake.use_clear=True
sab,gu=O['sabit'],O['guverte']
for ob in (sab,gu):
    for i,m in enumerate(ob.data.materials):
        if m is None: continue
mats={m for ob in (sab,gu) for m in ob.data.materials if m}
def bsdf(m): return m.node_tree.nodes['Principled BSDF']
def hedef(ob,im):
    for m in ob.data.materials:
        n=m.node_tree.nodes.get('HEDEF') or m.node_tree.nodes.new('ShaderNodeTexImage'); n.name='HEDEF'; n.image=im; m.node_tree.nodes.active=n
def img(n,w,h,f): 
    i=bpy.data.images.new(n,w,h,alpha=False,float_buffer=f); i.colorspace_settings.name='Non-Color'; return i
def al(i): a=np.zeros(i.size[0]*i.size[1]*4,np.float32); i.pixels.foreach_get(a); return a.reshape(i.size[1],i.size[0],4)[::-1,:,:3]
def sec(ob): bpy.ops.object.select_all(action='DESELECT'); ob.select_set(True); bpy.context.view_layer.objects.active=ob
def yay(kanal):
    for m in mats:
        t=m.node_tree; b=bsdf(m); e=t.nodes.get('YAY') or t.nodes.new('ShaderNodeEmission'); e.name='YAY'; s=b.inputs[kanal]
        for l in list(e.inputs[0].links): t.links.remove(l)
        if s.links: t.links.new(s.links[0].from_socket,e.inputs[0])
        else: v=s.default_value; e.inputs[0].default_value=(*v[:3],1) if hasattr(v,'__len__') else (v,v,v,1)
        t.links.new(e.outputs[0],t.nodes['Material Output'].inputs[0])
def geri():
    for m in mats: m.node_tree.links.new(bsdf(m).outputs[0],m.node_tree.nodes['Material Output'].inputs[0])
R={}
for ad,ob,b1,b2,bl in (('sabit',sab,4096,2048,2048),('guverte',gu,2048,2048,1024)):
    sec(ob); sc.cycles.samples=2
    for kanal,ek,b in (('Base Color','renk',b1),('Roughness','puruz',b2)):
        t0=time.time(); im=img(ad+ek,b,b,True); hedef(ob,im); yay(kanal); bpy.ops.object.bake(type='EMIT'); np.save(f'/tmp/as/oy/ada/{ad}_{ek}.npy',al(im)); print(ad,ek,round(time.time()-t0),flush=True)
geri()
# isik: metal degil, boylece yayinik isik dogru
for m in mats:
    s=bsdf(m).inputs['Metallic']
    for l in list(s.links): m.node_tree.links.remove(l)
    s.default_value=0
for ad,ob,b in (('sabit',sab,2048),('guverte',gu,1024)):
    t0=time.time(); sec(ob); im=img(ad+'isik',b,b,True); hedef(ob,im); sc.cycles.samples=160 if ad=='guverte' else 48; sc.render.bake.use_pass_color=False; sc.render.bake.use_pass_direct=True; sc.render.bake.use_pass_indirect=True; sc.cycles.max_bounces=4; sc.cycles.sample_clamp_indirect=3
    bpy.ops.object.bake(type='DIFFUSE',pass_filter={'DIRECT','INDIRECT'}); np.save(f'/tmp/as/oy/ada/{ad}_isik.npy',al(im)); print(ad,'isik',round(time.time()-t0),flush=True)
