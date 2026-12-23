# uzak ada: ormanli tepeler, goge islenmis panorama. Kamera su yuzeyine yakin.
import sys; sys.path.insert(0,'/tmp/as'); from ada_ortak import *
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene; M=malz(); gok(sc,1.0); r=random.Random(5)
kaya=mat('kaya',(.17,.15,.125),.9,0,.5,.05,1.5); top=mat('toprak',(.035,.06,.018),.95,0,.4,.08,1)
def tepe(X,Z):   # deniz yonu (-Z) acik
    R=math.hypot(X,Z); a=math.atan2(X,Z); ac=max(0,min(1,(2.25-abs(a))/.55)); t=max(0,min(1,(R-95)/330)); 
    rg=1-abs(pn(X,Z,.0042,5))*1.9; h=(t**1.1)*(62+88*max(0,pn(X+300,Z,.0035,3)+.35))*max(.15,rg)*ac + 9*pn(X,Z,.02,4)*t*ac+max(0,(R-90)/40)*3*ac
    pk=math.exp(-((X+150)**2+(Z-430)**2)/(2*95**2))*150+math.exp(-((X-240)**2+(Z-330)**2)/(2*80**2))*95; return h+pk*ac-1.5
na,nr=420,130; V=[];F=[]
for j in range(nr):
    R=85*(9.5)**(j/(nr-1))
    for i in range(na): a=i*2*math.pi/na; X,Z=math.sin(a)*R,math.cos(a)*R; V.append((-X,-Z,tepe(X,Z)))
for j in range(nr-1):
    for i in range(na): n=(i+1)%na; F.append((j*na+i,j*na+n,(j+1)*na+n,(j+1)*na+i))
o=agla('tepeler',V,F,[0]*len(F),[top,kaya]); sc.collection.objects.link(o); o.data.shade_smooth()
mi=np.array([1 if p.normal.z<.62 else 0 for p in o.data.polygons],np.int32); o.data.polygons.foreach_set('material_index',mi)
if o.data.polygons[0].normal.z<0: o.data.flip_normals()
A=[yaprakli('a%d'%i,i+1,M,13,.55,1+.15*(i%3)) for i in range(5)]+[palmiye('p%d'%i,i*5+3,M,14) for i in range(2)]
say=0
for _ in range(60000):
    a=r.uniform(-2.3,2.3); R=92*(8.2)**(r.random()**1.25); X,Z=math.sin(a)*R,math.cos(a)*R; h=tepe(X,Z)
    if h<1.0: continue
    e=4; eg=math.hypot(tepe(X+e,Z)-tepe(X-e,Z),tepe(X,Z+e)-tepe(X,Z-e))/(2*e)
    if eg>1.35 and r.random()<.85: continue
    k=A[r.randint(5,6)] if h<7 and r.random()<.6 else A[r.randint(0,4)]
    b=bpy.data.objects.new('x',k.data); sc.collection.objects.link(b); s=r.uniform(.65,1.25)*(1+R/900); b.location=(-X,-Z,h-.8); b.rotation_euler=(0,0,r.uniform(0,6.28)); b.scale=(s,s,s*r.uniform(.8,1.1)); say+=1
    if say>=15000: break
print('agac',say,flush=True)
# hafif pus
sc.render.engine='CYCLES'; vl=sc.view_layers[0]; vl.use_pass_z=True
bpy.ops.mesh.primitive_plane_add(size=9000,location=(0,0,-.6)); dz=mat('su',(.02,.09,.10),.12,0,.1,.3); bpy.context.object.data.materials.append(dz)
c=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',c); sc.collection.objects.link(co); sc.camera=co; co.location=(0,0,1.4); co.rotation_euler=(math.pi/2,0,math.pi); c.type='PANO'; c.panorama_type='EQUIRECTANGULAR'; c.clip_end=20000
sc.cycles.use_denoising=True; sc.cycles.samples=36; sc.cycles.max_bounces=4; sc.render.resolution_x=4096; sc.render.resolution_y=2048; sc.view_settings.view_transform='Raw'; im=sc.render.image_settings
im.media_type='MULTI_LAYER_IMAGE'; im.file_format='OPEN_EXR_MULTILAYER'; im.color_depth='16'; sc.render.filepath='/tmp/as/oy/ada/pano.exr'; bpy.ops.render.render(write_still=True); print('PANO TAMAM')
