import bpy,sys,math,os,time; sys.path.insert(0,'/tmp/as'); import asker
from mathutils import Vector,Matrix
part=sys.argv[-1]; B=part=='b'; bpy.ops.wm.open_mainfile(filepath=f"/tmp/as/{'h2' if B else 'h1'}.blend"); sc=bpy.context.scene
O=bpy.data.objects
for o in list(O):
    if o.name.startswith('asker') or o.name.startswith('silah3'): O.remove(o)
g0=O['Karabina']; root=O['gozroot']; R0=root.matrix_world.copy(); cam=sc.camera; C0=cam.matrix_world.copy(); sea=O['deniz']
sk={'sm005_'+k:bpy.data.materials['a_'+k] for k in('body','head','helmet','equipment')}
bar=min((o for o in O if o.name.startswith('varil')),key=lambda o:abs(sum((v.co.x for v in o.data.vertices))/len(o.data.vertices)-1.9)+abs(sum((v.co.y for v in o.data.vertices))/len(o.data.vertices)+10.3))
bc=Vector((1.9,-10.3,.3)); ax=(Matrix.Rotation(1.15,3,'Z')@Vector((0,1,0))).normalized(); rd=ax.cross(Vector((0,0,1))); rd*=1 if rd.x>0 else -1
fl=bpy.data.lights.new('nf','POINT'); fl.color=(1,.62,.25); fl.shadow_soft_size=.05; fo=O.new('nf',fl); sc.collection.objects.link(fo); fo.location=(-.06,-.85,1.6)
sc.cycles.samples=14; sc.cycles.seed=1; sc.render.resolution_percentage=50; sc.render.use_persistent_data=False
im=sc.render.image_settings; im.media_type='MULTI_LAYER_IMAGE'; im.file_format='OPEN_EXR_MULTILAYER'; im.color_depth='16'; FPS=24; N=44 if B else 100; T0=3.3 if B else 0
shots=[12,34] if B else [64,67,70,80,83,86]
def ss(a,b,x): x=min(max((x-a)/(b-a),0),1); return x*x*(3-2*x)
clipN=1+0
for i in range(N):
    out=f"/tmp/as/f{part}/{i:03d}.exr"
    if os.path.exists(out): continue
    t=T0+i/FPS; st=time.time()
    til=-2-12*ss(.5,3.6,t); sea.rotation_euler=(math.radians(1.2+1.3*math.sin(t*.8)),math.radians(til),0); sea.location.z=-5.2+.5*math.sin(t*.9)
    s=.5*.55*max(t-.8,0)**2; bar.matrix_world=Matrix.Translation(bc+rd*s)@Matrix.Rotation((s/.3)*(1 if ax.cross(Vector((0,0,1))).dot(rd)<0 else -1),4,ax)@Matrix.Translation(-bc)
    rec=sum(math.exp(-(i-k)/2.2) for k in shots if i>=k); rec=min(rec,1.6); hit=i in shots
    sway=Matrix.Rotation(math.radians(.35*math.sin(t*2.1)),4,'Z')@Matrix.Rotation(math.radians(.3*math.sin(t*3.3+1)),4,'X')
    p=Matrix.Translation(C0.translation); pi=p.inverted(); hd=Matrix.Rotation(math.radians(-(til+14)*.10),4,'Y')@Matrix.Rotation(math.radians(.22*math.sin(t*1.7)-.35*rec),4,'X')@Matrix.Rotation(math.radians(.25*math.sin(t*1.1)),4,'Z')
    if B:
        X=-.55+.35*ss(1.5,4,t); Y=abs(-23.6+3.4*t); lag=.25*math.sin(t*2.3)
        hd=Matrix.Rotation(math.radians(3.7-math.degrees(math.atan(-X/Y))+lag),4,'Z')@Matrix.Rotation(math.radians(math.degrees(math.atan(.4/Y))-2.9+.2*math.sin(t*3.1)-.8*rec),4,'X')
    cam.matrix_world=p@hd@pi@C0
    k=.35 if B else 1
    root.matrix_world=p@hd@(Matrix.Identity(4) if B else sway)@Matrix.Translation((0,.022*rec*k,.004*rec*k))@Matrix.Rotation(math.radians(-1.5*rec*k),4,'X')@pi@R0
    fl.energy=(3 if B else 11) if hit else 0
    L=[]
    v=3.4
    for (x,y0,dx,ph,w) in ((-.55,-23.6,.0,0,-.03),(1.5,-28.5,.02,.37,.05),(-2.0,-34,.0,.7,-.05)):
        y=y0+v*t; yaw=math.pi+w-.04*(1-ss(.5,3.6,t)); fr=1+((ph*18+t*30*.62)%18); L+=asker.asker(Vector((x+dx*t+.35*ss(1.5,4,t),y,0)),yaw,'run',fr,g0,sk,(0,-.03+.02*math.sin(t*9+ph*6)))
    L+=asker.asker(Vector((5.0,-10.6,0)),math.pi+.42,'dur',5+t*20,g0,sk,(0,.02),(-.09,-.25,1.4))
    sc.frame_set(10+int(i*1.0)); bpy.context.view_layer.update()
    sc.render.filepath=out; bpy.ops.render.render(write_still=True)
    for o in L:
        me=o.data; O.remove(o)
        if me.users==0: bpy.data.meshes.remove(me)
    for a in list(bpy.data.actions):
        if a.users==0: bpy.data.actions.remove(a)
    for a in list(bpy.data.armatures):
        if a.users==0: bpy.data.armatures.remove(a)
    print('KARE',part,i,round(time.time()-st,1),flush=True)
