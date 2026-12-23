# Askeri nakliye helikopteri (kendi tasarimimiz; gercek bir modelin kopyasi degil): govde, kabin, motorlar, kuyruk, tekerlek + ana pervane
import bpy,sys,math,bmesh,numpy as np; sys.path.insert(0,'/tmp/as'); src=open('/tmp/as/oy6.py').read()
from ihrac import *; from mathutils import Vector,Matrix; OUT='/tmp/as/oy/'; import gun
i=src.index("def isle("); j=src.index("src=open('/tmp/as/gun.py')"); exec(src[i:j])
def bas():
    global sc,par
    bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene; par=[]
    w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(1,1,1,1)
def V(x,f,z): return Vector((x,-f,z))            # f: ileri (blender -Y)
def panel(m,adim=.62,adz=.41,koyu=.45):              # govde panel cizgileri + kir + egzoz isi
    t=m.node_tree; b=t.nodes['Principled BSDF']; N=lambda k:t.nodes.new(k); L=t.links.new
    tc=N('ShaderNodeTexCoord'); sp=N('ShaderNodeSeparateXYZ'); L(tc.outputs['Object'],sp.inputs[0])
    def cizgi(o,a,kal=.007):
        p=N('ShaderNodeMath'); p.operation='PINGPONG'; p.inputs[1].default_value=a/2; L(o,p.inputs[0]); q=N('ShaderNodeMath'); q.operation='LESS_THAN'; q.inputs[1].default_value=kal; L(p.outputs[0],q.inputs[0]); return q.outputs[0]
    mx=N('ShaderNodeMath'); mx.operation='MAXIMUM'; L(cizgi(sp.outputs[1],adim),mx.inputs[0]); L(cizgi(sp.outputs[2],adz),mx.inputs[1])
    no=N('ShaderNodeTexNoise'); no.inputs['Scale'].default_value=1.7; no.inputs['Detail'].default_value=9; no.inputs['Roughness'].default_value=.65; L(tc.outputs['Object'],no.inputs['Vector'])
    kr=N('ShaderNodeMapRange'); kr.inputs[1].default_value=.35; kr.inputs[2].default_value=.7; kr.inputs[3].default_value=.72; kr.inputs[4].default_value=1.18; L(no.outputs[0],kr.inputs[0])
    lm=N('ShaderNodeMath'); lm.operation='MULTIPLY_ADD'; lm.inputs[1].default_value=-koyu; lm.inputs[2].default_value=1; L(mx.outputs[0],lm.inputs[0])
    ml=N('ShaderNodeMath'); ml.operation='MULTIPLY'; L(kr.outputs[0],ml.inputs[0]); L(lm.outputs[0],ml.inputs[1])
    vm=N('ShaderNodeVectorMath'); vm.operation='SCALE'; L(b.inputs['Base Color'].links[0].from_socket,vm.inputs[0]); L(ml.outputs[0],vm.inputs['Scale']); L(vm.outputs[0],b.inputs['Base Color']); return m
def ekle(bm,mt,bev=0,seg=2,recalc=True):
    me=bpy.data.meshes.new('p')
    if recalc: bmesh.ops.recalc_face_normals(bm,faces=bm.faces)
    bm.to_mesh(me); bm.free()
    for x in (mt if isinstance(mt,(list,tuple)) else [mt]): me.materials.append(x)
    o=bpy.data.objects.new('p',me); sc.collection.objects.link(o)
    if bev: m=o.modifiers.new('b','BEVEL'); m.width=bev; m.segments=seg; m.limit_method='ANGLE'; m.angle_limit=.6
    par.append(o); return o
def kutu(c,s,mt,bev=.01,R=None):
    bm=bmesh.new(); bmesh.ops.create_cube(bm,size=1); bmesh.ops.scale(bm,vec=(s[0],s[1],s[2]),verts=bm.verts)
    if R is not None: bmesh.ops.transform(bm,matrix=R.to_4x4(),verts=bm.verts)
    bmesh.ops.translate(bm,vec=V(*c),verts=bm.verts); return ekle(bm,mt,bev)
def boru(a,b,r,mt,n=12,r2=None):
    a,b=V(*a),V(*b); d=b-a; bm=bmesh.new(); bmesh.ops.create_cone(bm,cap_ends=True,segments=n,radius1=r,radius2=r2 or r,depth=d.length); bmesh.ops.transform(bm,matrix=Matrix.Translation((a+b)/2)@d.to_track_quat('Z','Y').to_matrix().to_4x4(),verts=bm.verts); return ekle(bm,mt)
def loft(S,mt,nf=90,na=64,sinif=None,kapa=True,x0=0):
    S=np.array(S,float); f0,f1=S[0,0],S[-1,0]; u=np.linspace(0,1,nf); fs=f0+(f1-f0)*u; A=[]
    from scipy.interpolate import PchipInterpolator as PI
    o=np.argsort(S[:,0]); I=[PI(S[o,0],S[o,k]) for k in range(1,5)]
    bm=bmesh.new(); H=[]
    for f in fs:
        w,h,z,e=[float(q(f)) for q in I]; r=[]
        for k in range(na):
            a=2*math.pi*(k+.5)/na; c,s=math.cos(a),math.sin(a); r.append(bm.verts.new(V(x0+w*math.copysign(abs(c)**(2/e),c),f,z+h*math.copysign(abs(s)**(2/e),s))))
        H.append(r)
    for p,q in zip(H,H[1:]):
        for k in range(na):
            v=(p[k],p[(k+1)%na],q[(k+1)%na],q[k]); c=sum((x.co for x in v),Vector())/4; m=sinif(c.x,-c.y,c.z) if sinif else 0
            if m is None: continue
            bm.faces.new(v).material_index=m
    if kapa: bm.faces.new(H[0]); bm.faces.new(H[-1][::-1])
    return ekle(bm,mt)
def bitir(ad,boy,ist=None):
    bpy.context.view_layer.update(); dg=bpy.context.evaluated_depsgraph_get()
    for o in par: me=bpy.data.meshes.new_from_object(o.evaluated_get(dg)); o.modifiers.clear(); o.data=me
    bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in par]; bpy.context.view_layer.objects.active=par[0]; bpy.ops.object.join(); g=par[0]; g.data.shade_smooth(); g.data.set_sharp_from_angle(angle=.6)
    bpy.ops.wm.save_as_mainfile(filepath=f'/tmp/as/{ad}.blend'); isle(g,ad,boy,Matrix())
bas()
boya=panel(gun.gunmat('boya',(.040,.047,.036),.05,.62,.35)); koyu=gun.gunmat('koyu',(.012,.013,.013),.3,.55,.3); cam=gun.gunmat('cam',(.010,.016,.018),0,.07,0); ic=gun.gunmat('ic',(.05,.052,.046),0,.7,.2); metal=gun.gunmat('metal',(.10,.10,.10),.8,.38,.5); last=gun.gunmat('last',(.010,.010,.010),0,.85,0); kum=gun.gunmat('kum',(.10,.085,.055),0,.85,.1); acik=gun.gunmat('acik',(.30,.31,.28),0,.6,.3); isi=gun.gunmat('isi',(.035,.025,.018),.7,.5,.4)
def sinif(x,f,z):
    ax=abs(x)
    if -.95<f<1.12 and ax>.75 and .72<z<2.30: return None               # acik kabin kapisi
    if 2.55<f<4.02 and z>1.50+max(0,(f-3.2))*.10 and z<2.52-(f-2.55)*.10:   # on cam ve yan camlar; aralarinda dikmeler
        if ax<.035 or abs(f-3.02)<.045 and ax>.55: return 0
        return 1
    if 1.42<f<2.38 and ax>.75 and 1.50<z<2.18: return 1                  # pilot kapi cami
    if 2.45<f<4.05 and .95<z<1.22 and ax>.45 and f>3.0: return 1            # ayak cami
    if -1.75<f<-1.20 and ax>.6 and 1.62<z<2.10: return 1                  # arka kucuk pencere
    return 0
loft([(4.62,.10,.10,1.20,2),(4.50,.40,.30,1.21,2.3),(4.15,.68,.52,1.26,2.6),(3.6,.90,.76,1.38,3),(3.0,1.04,.95,1.50,3.4),(2.3,1.10,1.02,1.55,3.8),(1.0,1.12,1.03,1.56,4),(-1.2,1.10,1.01,1.58,3.8),(-2.0,.92,.86,1.70,3.2),(-2.8,.56,.58,1.88,2.6),(-3.7,.36,.42,2.0,2.3),(-5.6,.26,.30,2.12,2.2),(-7.15,.17,.24,2.24,2.2)],[boya,cam],112,80,sinif)
# kabin ici
kutu((0,.08,.66),(2.0,2.2,.06),koyu,0); kutu((0,-1.05,1.50),(2.0,.05,1.7),ic,0); kutu((0,1.20,1.50),(2.0,.05,1.7),ic,0); kutu((0,.08,2.36),(1.9,2.2,.06),ic,0)
for x in(-.32,.32): kutu((x,-.78,.98),(.52,.42,.10),kum,.03); kutu((x,-.98,1.32),(.52,.08,.62),kum,.03); kutu((x,.92,.98),(.52,.42,.10),kum,.03); kutu((x,1.10,1.32),(.52,.08,.62),kum,.03)
for s in(-1,1):
    for f in(-.95,1.12): boru((s*1.105,f,.74),(s*1.105,f,2.28),.028,koyu)
    kutu((s*1.10,.08,2.31),(.07,2.15,.05),koyu,.01); kutu((s*1.10,.08,.70),(.07,2.15,.06),koyu,.01)
    # geriye kaymis kapi
    kutu((s*1.155,-1.86,1.50),(.05,1.62,1.52),boya,.02); kutu((s*1.185,-1.62,1.78),(.02,.56,.50),cam,.01); kutu((s*1.185,-2.28,1.78),(.02,.50,.50),cam,.01); kutu((s*1.16,-.9,2.34),(.05,3.4,.04),metal,.005)
    kutu((s*1.02,1.95,1.02),(.03,.9,.03),metal,.004)
    # motorlar
    loft([(1.18,.25,.23,2.66,2.4),(1.0,.31,.29,2.66,2.4),(.2,.34,.32,2.68,2.6),(-.9,.32,.31,2.70,2.4),(-1.55,.22,.22,2.72,2.1)],boya,36,32,x0=s*.50)
    boru((s*.50,1.19,2.66),(s*.50,1.10,2.66),.215,koyu,24); boru((s*.50,1.24,2.66),(s*.50,1.12,2.66),.10,metal,16,.05)
    boru((s*.52,-1.35,2.72),(s*.72,-1.92,2.76),.20,isi,20,.18); boru((s*.715,-1.905,2.76),(s*.73,-1.94,2.762),.155,koyu,20)
    # tekerlek takimi
    boru((s*.95,1.75,.95),(s*1.34,1.62,.30),.055,metal); boru((s*.95,1.15,.70),(s*1.32,1.60,.30),.04,koyu); boru((s*1.22,1.62,.30),(s*1.46,1.62,.30),.30,last,28); boru((s*1.21,1.62,.30),(s*1.475,1.62,.30),.14,metal,18)
    # arka yatay kanat
    bm=bmesh.new(); q=[bm.verts.new(V(s*x,f,z)) for x,f,z in((.10,-6.25,2.30),(1.55,-6.45,2.30),(1.55,-6.95,2.30),(.10,-7.08,2.30),(.10,-6.25,2.38),(1.55,-6.45,2.335),(1.55,-6.95,2.335),(.10,-7.08,2.38))]
    for k in((0,1,2,3),(7,6,5,4),(0,4,5,1),(1,5,6,2),(2,6,7,3),(3,7,4,0)): bm.faces.new([q[a] for a in k])
    ekle(bm,boya,.012)
# pervane kaidesi
loft([(1.05,.10,.10,2.72,2.4),(.75,.34,.26,2.78,2.6),(.1,.42,.38,2.86,2.8),(-.8,.36,.32,2.84,2.6),(-1.9,.18,.18,2.64,2.2),(-2.7,.08,.08,2.46,2)],boya,44,40)
boru((0,0,3.10),(0,0,3.52),.105,metal,20); boru((0,0,3.16),(0,0,3.24),.22,koyu,24)
# dikey kuyruk
bm=bmesh.new(); prof=[(-6.35,2.36),(-7.30,3.98),(-7.88,3.98),(-7.62,2.9),(-7.45,2.05),(-6.9,1.90)]; W=[.10,.045,.04,.05,.06,.07]; a=[bm.verts.new(V(-w,f,z)) for (f,z),w in zip(prof,W)]; b=[bm.verts.new(V(w,f,z)) for (f,z),w in zip(prof,W)]; bm.faces.new(a); bm.faces.new(b[::-1])
for k in range(6): bm.faces.new((a[k],b[k],b[(k+1)%6],a[(k+1)%6]))
ekle(bm,boya,.018); boru((.04,-7.42,3.62),(.30,-7.42,3.62),.075,metal,16)
boru((0,-6.75,2.0),(0,-7.0,1.02),.045,metal); boru((-.075,-7.02,.98),(.075,-7.02,.98),.17,last,22); boru((-.08,-7.02,.98),(.08,-7.02,.98),.07,metal,14)
# ayrinti: anten, proje, tarayici, tutamak, silecek
kutu((0,-3.1,2.56),(.025,.34,.26),koyu,.006); kutu((0,-4.6,1.66),(.02,.26,.20),koyu,.006); boru((.0,4.05,.80),(.0,4.05,.66),.13,koyu,18); boru((0,4.12,.62),(0,3.98,.62),.11,cam,18)
boru((.42,3.72,.66),(.42,3.80,.60),.085,acik,16); boru((0,4.62,1.20),(0,5.02,1.19),.012,metal,8)
for s in(-1,1): boru((s*.35,3.93,1.78),(s*.12,3.55,2.12),.010,koyu,6)
for f in(2.0,-2.6): kutu((0,f,.56 if f>0 else 1.36),(.12,.3,.04),koyu,.01)
# kuyrukta numara
for s in(-1,1):
    c=bpy.data.curves.new('n','FONT'); c.body='07'; c.size=.40; c.extrude=.004; c.align_x='CENTER'; o=bpy.data.objects.new('n',c); sc.collection.objects.link(o)
    o.matrix_world=Matrix.Translation(V(s*.338,-4.35,1.94))@Matrix.Rotation(math.radians(90 if s>0 else -90),4,'Z')@Matrix.Rotation(math.radians(90),4,'X'); bpy.context.view_layer.update()
    me=bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); me.transform(o.matrix_world); me.materials.clear(); me.materials.append(acik); k=bpy.data.objects.new('nn',me); sc.collection.objects.link(k); bpy.data.objects.remove(o); par.append(k)
bitir('heli',2048)
# ana pervane: 4 pala (kuyruk pervanesi ayni ag, kucultulmus)
bas(); pala=gun.gunmat('pala',(.014,.015,.015),.1,.5,.3); uc=gun.gunmat('uc',(.42,.30,.04),0,.6,.2); metal=gun.gunmat('metal',(.10,.10,.10),.8,.38,.5)
for k in range(4):
    R=Matrix.Rotation(math.pi/2*k,4,'Z')
    for r0,r1,m in((.75,5.15,pala),(5.15,5.55,uc)):
        bm=bmesh.new(); H=[]
        for r in np.linspace(r0,r1,9 if m is pala else 3):
            t=math.radians(9-1.3*r); c=.23 if r>1.1 else .13; dz=-.010*max(0,r-1)**1.6; H.append([bm.verts.new(Vector((r,x*math.cos(t),z+x*math.sin(t)+dz))) for x,z in((-c,0),(-c*.45,.030),(c*.4,.026),(c,0),(c*.4,-.014),(-c*.45,-.016))])
        for p,q in zip(H,H[1:]):
            for a in range(6): bm.faces.new((p[a],p[(a+1)%6],q[(a+1)%6],q[a]))
        bm.faces.new(H[0]); bm.faces.new(H[-1][::-1]); bmesh.ops.transform(bm,matrix=R,verts=bm.verts); ekle(bm,m)
    bm=bmesh.new(); bmesh.ops.create_cube(bm,size=1); bmesh.ops.scale(bm,vec=(.85,.13,.075),verts=bm.verts); bmesh.ops.translate(bm,vec=(.46,0,0),verts=bm.verts); bmesh.ops.transform(bm,matrix=R,verts=bm.verts); ekle(bm,metal,.02)
boru((0,0,-.10),(0,0,.13),.19,metal,24); boru((0,0,.13),(0,0,.20),.13,metal,20,.05)
bitir('pervane',512); print('TAMAM')
