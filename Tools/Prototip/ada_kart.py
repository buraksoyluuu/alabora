# agac kartlari: saydam zeminli, gunesli on goruntu
import sys; sys.path.insert(0,'/tmp/as'); from ada_ortak import *
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene; M=malz(); gok(sc,.9)
sc.render.engine='CYCLES'; sc.cycles.samples=48; sc.cycles.use_denoising=True; sc.render.film_transparent=True; sc.view_settings.view_transform='Raw'; im=sc.render.image_settings; im.file_format='OPEN_EXR'; im.color_mode='RGBA'; im.color_depth='16'
c=bpy.data.cameras.new('c'); c.type='ORTHO'; co=bpy.data.objects.new('c',c); sc.collection.objects.link(co); sc.camera=co
L=[('p0',palmiye('p0',3,M),13),('p1',palmiye('p1',8,M),13),('p2',palmiye('p2',21,M),13),('a0',yaprakli('a0',1,M),13),('a1',yaprakli('a1',5,M,13,1,1.15),13),('a2',yaprakli('a2',9,M,13,1.1,.8),13),('w0',None,20),('w1',None,20),('c0',cali('c0',1,M),2.9),('c1',cali('c1',4,M),2.9)]
def duvar(sd):   # sik orman parcasi
    r=random.Random(sd); T=[x[1] for x in L if x[1]]; e=bpy.data.objects.new('duvar',None); sc.collection.objects.link(e); K=[]
    for i in range(26):
        z=r.uniform(-6,2); k=T[3+i%3] if i<13 else (T[i%3] if i<17 else T[6+i%2]); o=bpy.data.objects.new('d',k.data); s=r.uniform(.55,.85) if i<17 else r.uniform(1.1,1.9); o.location=(r.uniform(-6.8,6.8),z+(2.5 if i>=17 else 0),-r.uniform(.5,3.2) if i<13 else -.2); o.rotation_euler=(0,0,r.uniform(0,6.28)); o.scale=(s,)*3; sc.collection.objects.link(o); o.hide_render=True; K.append(o)
    return K
L=[(n,[o] if o else duvar(3+len(n)+ord(n[1])),H) for n,o,H in L]
for n,o,H in L:
    for q in o:
        if q.name not in sc.collection.objects: sc.collection.objects.link(q)
        q.hide_render=True
# kamera +y'den -y'ye bakar (oyuncunun baktigi yon); oyuncuya gunes arkadan
co.rotation_euler=(math.radians(86),0,math.pi)
import os
for n,o,H in L:
    if os.environ.get('YAL') and n[0]!=os.environ['YAL']: continue
    [setattr(q,'hide_render',False) for q in o]; w=15.0 if H==13 else (22.0 if H==20 else 6.0); h=15.0 if H==13 else (13.0 if H==20 else 3.0); sc.render.resolution_x=512 if H==13 else 1024; sc.render.resolution_y=int(sc.render.resolution_x*h/w); c.ortho_scale=max(w,h); co.location=(0,60,h/2-.35+60*math.tan(math.radians(4)))
    sc.render.filepath=f'/tmp/as/oy/ada/{n}.exr'; bpy.ops.render.render(write_still=True); [setattr(q,'hide_render',True) for q in o]; print(n,flush=True)
