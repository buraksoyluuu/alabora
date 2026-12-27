import sys; sys.path.insert(0,'Tools/Prototip/ultra')
import ultra; from ultra import *
# pisirilmis hali gosterir: ad... -> onizleme
NN={}
def yukle(ad,parca,sc,kok,doku,boy=1.9):
    v,n,u,t=oku_yol(kok+parca+'.bytes'); _,ix,inv=np.unique(np.round(v,5),axis=0,return_index=True,return_inverse=True); inv=inv.reshape(-1); V=v[ix]; T=t[:,[0,2,1]]; W=inv[T]; ok=(W[:,0]!=W[:,1])&(W[:,1]!=W[:,2])&(W[:,0]!=W[:,2]); T=T[ok]; W=W[ok]
    me=bpy.data.meshes.new('ag_'+parca); me.from_pydata([(float(q[0]),float(q[2]),float(q[1])) for q in V],[],[tuple(int(x) for x in q) for q in W]); uv=me.uv_layers.new(); uv.data.foreach_set('uv',u[T.reshape(-1)].astype(np.float32).ravel()); me.polygons.foreach_set('use_smooth',[True]*len(me.polygons)); me.set_sharp_from_angle(angle=math.radians(38)); me.update()
    m=bpy.data.materials.new(parca); m.use_nodes=True; T=m.node_tree; b=T.nodes['Principled BSDF']; a=T.nodes.new('ShaderNodeTexImage'); a.image=bpy.data.images.load(doku+ad+'_renk.jpg',check_existing=True); mu=T.nodes.new('ShaderNodeMix'); mu.data_type='RGBA'; mu.blend_type='MULTIPLY'; mu.inputs[0].default_value=1; mu.inputs[7].default_value=(boy,boy,boy,1); mu.clamp_result=False; T.links.new(a.outputs[0],mu.inputs[6]); T.links.new(mu.outputs[2],b.inputs['Base Color'])
    p=T.nodes.new('ShaderNodeTexImage'); p.image=bpy.data.images.load(doku+ad+'_puruz.jpg',check_existing=True); p.image.colorspace_settings.name='Non-Color'; se=T.nodes.new('ShaderNodeSeparateColor'); T.links.new(p.outputs[0],se.inputs[0]); T.links.new(se.outputs[0],b.inputs['Roughness']); b.inputs['Metallic'].default_value=.55
    T.links.new(a.outputs[0],b.inputs['Emission Color']); ml=T.nodes.new('ShaderNodeMath'); ml.operation='MULTIPLY'; ml.inputs[1].default_value=2.2; T.links.new(se.outputs[2],ml.inputs[0]); T.links.new(ml.outputs[0],b.inputs['Emission Strength'])
    me.materials.append(m); o=bpy.data.objects.new('n_'+parca,me); sc.collection.objects.link(o); return o
def oku_yol(y):
    b=open(y,'rb').read(); nv,ni,d=struct.unpack('<3I',b[4:16]); f=np.frombuffer(b,np.float32,nv*8,16); return f[:nv*3].reshape(-1,3),f[nv*3:nv*6].reshape(-1,3),f[nv*6:].reshape(-1,2),np.frombuffer(b,np.int32,ni,16+nv*32).reshape(-1,3)
def cek(ad,parcalar,kok,doku,cikti,w,h,yer=(-.95,1.05,.36),hed=(0,.20,.04),fov=36,sam=40,boy=1.9):
    temizle(); sc=bpy.context.scene
    for p in parcalar: yukle(ad,p,sc,kok,doku,boy)
    isiklandir(sc,yer,hed,fov,w,h,sam); sc.render.filepath=cikti; sc.render.image_settings.file_format='PNG'; sc.render.image_settings.color_mode='RGBA'; bpy.ops.render.render(write_still=True)
PAR={'poseidon':['poseidon'],'kasirga':['kasirga','kasirga_namlu'],'capa':['capa','capa_zipkin'],'simsek':['simsek']}
if __name__=='__main__':
    O='Tools/Prototip/ultra/out/'
    for ad in sys.argv[1:]: cek(ad,PAR[ad],O,O,O+ad+'_bak.png',960,540)
