# Karaya oturmus, ikiye bolunmus yuk gemisi: sabit cisimler. Oyun alani 11x34 ayni.
import sys; sys.path.insert(0,'/tmp/as')
from oy_parca import *
import oy_parca as P, json
from ada_ortak import gok, mat, GUN
sc=P.sc; HW,HL=5.5,17.0; R=random.Random(12)
kirmizi=celik('guverteR',(.17,.058,.036),.36,.5,1); siyah=celik('govdeS',(.035,.038,.042),.42,.2); alt=celik('govdeK',(.16,.03,.02),.55,.2); bey=celik('ustyapi',(.60,.60,.56),.33,.15); sar=celik('sariA',(.50,.27,.03),.30,.2); yesil=celik('yesilA',(.06,.15,.10),.36,.2); gri_=celik('griA',(.20,.21,.21),.36,.2); mav=celik('maviA',(.03,.12,.20),.36,.2); tur=celik('turA',(.36,.10,.02),.36,.2)
P.gri=gri_; P.sari=sar
ip=mat('ip',(.30,.22,.13),.95,0,.3,14); kum=mat('kumtorbasi',(.33,.27,.17),.95,0,.25,6,.03); yos=mat('sarmasik',(.05,.12,.02),.7,.3,.4,2); koyu=mat('karanlik',(.012,.012,.013),.8,0,.2)
bas=set(bpy.data.objects); carp=[]
gu=box(-HW,HW,-HL,HL,-.45,0,kirmizi,0); gu.name='guverte'
def cokg(V,F,m,ad='c',bev=0):
    bm=bmesh.new(); vs=[bm.verts.new(v) for v in V]; [bm.faces.new([vs[i] for i in f]) for f in F]; return mesh(ad,bm,m,bev)
def govde(y0,y1,gen,dip=-10.5,adim=1.0,uc=None):   # gemi yan saci: su hattina dogru hafif daralir; siyah ust, kirmizi alt
    for sx in(-1,1):
        n=max(2,int(abs(y1-y0)/adim)); Z=[(-.4,0,siyah),(-2.6,.03,siyah),(-5.2,.12,siyah),(-7.2,.35,alt),(dip,1.3,alt)]
        for a,b in zip(Z,Z[1:]):
            V=[];F=[]
            for i in range(n+1):
                y=y0+(y1-y0)*i/n
                for z,ic,_ in(a,b): V.append((sx*(gen(y)+.1-ic),y,z))
            for i in range(n): F.append((2*i,2*i+1,2*i+3,2*i+2) if sx>0 else (2*i,2*i+2,2*i+3,2*i+1))
            cokg(V,F,b[2])
        for i in range(int(abs(y1-y0)/2.4)+1): y=min(y0,y1)+i*2.4; boru((sx*(gen(y)+.13),y,-.45),(sx*(gen(y)+.05),y,-5.2),.045,siyah,6)
govde(-HL,HL,lambda y:HW)
box(-HW-.14,-HW,-HL,HL,-.5,.10,sar); box(HW,HW+.14,-HL,HL,-.5,.10,sar)
def yirtik(y,yon,gen,z0=-6,m=siyah,ust=0):   # kopma yuzu: katlar, karanlik ic, bukulmus sac dilleri
    box(-gen+.15,gen-.15,min(y,y-yon*.2)-.0,max(y,y-yon*.2),z0-3.5,-.45,koyu,0)
    for z in(-2.9,-5.6): box(-gen+.1,gen-.1,min(y,y+yon*.9),max(y,y+yon*.9),z-.12,z,gri_,.01)
    for x in(-3.6,-1.2,1.3,3.7): box(x-.06,x+.06,min(y,y+yon*.5),max(y,y+yon*.5),z0-3,-.45,gri_,.01)
    x=-gen
    while x<gen:
        w=R.uniform(.35,.95); L=R.uniform(.25,1.25); dz=R.uniform(-.7,.45); x1=min(gen,x+w); xm=(x+x1)/2+R.uniform(-.2,.2)
        cokg([(x,y,ust-.02),(x1,y,ust-.02),(x1-.1,y+yon*L*.5,ust-.02+dz*.25),(xm,y+yon*L,ust+dz),(x+.1,y+yon*L*.45,ust-.02+dz*.2)],[(0,1,2,3,4)],m); x=x1
yirtik(-HL,-1,HW); yirtik(HL,1,HW)
# --- siperler: ambar kapaklari, vinc makinesi, kum torbasi, sandik
def ambar(x,y,w,l,h=.95):
    box(x-w/2,x+w/2,y-l/2,y+l/2,0,h-.12,gri_,.02); box(x-w/2-.08,x+w/2+.08,y-l/2-.08,y+l/2+.08,h-.12,h,yesil,.02)
    for i in range(int(l/.62)): box(x-w/2,x+w/2,y-l/2+.3+i*.62,y-l/2+.36+i*.62,h,h+.05,yesil,.01)
    for sx in(-1,1):
        for i in range(int(l/.8)): box(x+sx*(w/2)-.05,x+sx*(w/2)+.05,y-l/2+.4+i*.8,y-l/2+.47+i*.8,.05,h-.13,gri_,.008)
    carp.append((x-w/2-.08,x+w/2+.08,y-l/2-.08,y+l/2+.08,0,h))
ambar(1.0,2.6,2.3,2.2); ambar(-1.5,-6.6,2.3,2.2)
def torba(x,y,nx,nz,yaw=0):
    for j in range(nz):
        for i in range(nx-(j%2)):
            bpy.ops.mesh.primitive_uv_sphere_add(segments=14,ring_count=8,location=(0,0,0)); o=bpy.context.object; o.scale=(.33,.19,.12); bpy.ops.object.transform_apply(location=False,rotation=False,scale=True); o.data.materials.append(kum); o.data.shade_smooth(); o.location=(x+(i-(nx-1-(j%2))/2)*.56+R.uniform(-.03,.03),y+R.uniform(-.03,.03),.11+j*.185); o.rotation_euler=(0,0,R.uniform(-.12,.12))
    carp.append((x-nx*.28,x+nx*.28,y-.2,y+.2,0,nz*.185+.04))
torba(-3.4,7.6,4,5); torba(3.5,9.6,3,5); torba(3.4,-3.2,4,5); torba(-3.7,-12.0,3,5)
def S(x,y,s,yaw,ek=0): sandik(x,y,s,yaw,0); carp.append((x-s/2-.02,x+s/2+.02,y-s/2-.02,y+s/2+.02,0,s+ek))
S(-3.7,1.0,1.1,.06,.7); sandik(-3.72,1.0,.7,.5,1.1); S(3.3,-10.6,1.15,-.08); S(-4.4,-2.6,.95,.1)
# irgat (halat makinesi)
def irgat(x,y):
    box(x-.75,x+.75,y-.5,y+.5,0,.14,sar,.02); boru((x-.62,y,.55),(x+.62,y,.55),.30,ip,20); [boru((x+k,y,.55),(x+k+.05,y,.55),.47,sar,22) for k in(-.68,.62)]; box(x-.95,x-.72,y-.3,y+.3,.1,.8,gri_,.03); carp.append((x-.95,x+.75,y-.5,y+.5,0,1.0))
irgat(4.2,4.7) if 0 else irgat(-4.2,12.0)
for x,y,m in((4.75,-7.0,mav),(4.35,-7.6,tur),(-4.8,5.0,tur)): varil(x,y,m); carp.append((x-.29,x+.29,y-.29,y+.29,0,.88))
# kirik kupeste
for sx in(-1,1):
    for i in range(12):
        y=-15.5+i*2.8; h=R.uniform(.2,.95) if i%4 else 1.1; a=Vector((sx*(HW-.08),y,0)); boru(a,a+Vector((sx*R.uniform(0,.25)*h,R.uniform(-.12,.12)*h,h)),.026,bey,10)
        if i%4==0 and i<11: boru(a+Vector((0,0,1.08)),a+Vector((sx*.3,1.5,.5)),.022,bey,10)
# --- ayri parca yardimcisi: verilen islevi calistirir, eklenen cisimleri donusumle oynatir
def parca(f,M):
    once=set(bpy.data.objects); f(); bpy.context.view_layer.update()
    for o in bpy.data.objects:
        if o not in once: o.matrix_world=M@o.matrix_world
def sarmasik(x0,x1,y0,y1,z,n,uz=2.2):   # kenardan sarkan yesillik
    V=[];F=[]
    for _ in range(n):
        p=Vector((R.uniform(x0,x1),R.uniform(y0,y1),z)); L=R.uniform(.3,uz)
        for k in range(int(L/.09)):
            q=p+Vector((R.uniform(-.14,.14),R.uniform(-.14,.14),.08-k*.09)); a=Vector((R.uniform(-1,1),R.uniform(-1,1),R.uniform(-.3,.3)))*.10; b=Vector((R.uniform(-.4,.4),R.uniform(-.4,.4),-1))*.13; i=len(V); V+=[tuple(q-a*.5),tuple(q+b*.5),tuple(q+a*.5),tuple(q-b*.4)]; F.append((i,i+1,i+2,i+3))
    cokg(V,F,yos,'yesillik')
# --- BAS (on parca): ormana saplanmis, hafif yan yatik
def basgen(y):   # y: -20.5 .. -43
    t=max(0,min(1,(-20.5-y)/22.5)); return 5.9*(1-t**2.6)+.12
def bas_():
    y0=-20.6; n=22; ys=[y0-22.3*i/n for i in range(n+1)]
    govde(-42.6,y0,basgen,-10.5,1.0)
    V=[(s*basgen(y),y,0) for y in ys for s in(-1,1)]; cokg(V,[(2*i,2*i+1,2*i+3,2*i+2) for i in range(n)],kirmizi); box(-5.8,5.8,y0-.5,y0,-.45,0,kirmizi,.0)
    yirtik(y0,1,5.9)
    # yukseltilmis bas guverte + kupeste
    zk=2.3; yk=-27.5; ys2=[yk-15.2*i/16 for i in range(17)]; V=[(s*basgen(y),y,zk) for y in ys2 for s in(-1,1)]; cokg(V,[(2*i,2*i+1,2*i+3,2*i+2) for i in range(16)],kirmizi)
    g=basgen(yk); box(-g,g,yk-.15,yk,0,zk,bey,.02); [box(x-.42,x+.42,yk-.02,yk+.05,.05,1.95,yesil,.03) for x in(-2.6,2.6)]; [boru((x,yk+.02,1.45),(x,yk+.09,1.45),.15,koyu,16) for x in(-2.6,2.6)]
    for sx in(-1,1):
        V=[];F=[]
        for y in ys2: V+=[(sx*(basgen(y)+.1),y,-.4),(sx*(basgen(y)+.35),y,zk+1.05)]
        for i in range(16): F.append((2*i,2*i+1,2*i+3,2*i+2) if sx<0 else (2*i,2*i+2,2*i+3,2*i+1))
        cokg(V,F,siyah); cokg([(a*(1-.012*sx*sx) if k==0 else a,b,c) for (a,b,c) in V for k in(1,)],[tuple(reversed(f)) for f in F],bey)
        for i in range(5): boru((sx*2.0,yk+.1,.3+i*.45),(sx*1.35,yk+.1,.3+i*.45),.025,sar,8)
    KK=lambda p,q:korkuluk(p,q); KK((-g+.2,yk-.1,zk),(-1.0,yk-.1,zk)); KK((1.0,yk-.1,zk),(g-.2,yk-.1,zk))
    # direk ve gozcu sepeti
    boru((0,-25.0,0),(0,-25.0,12.5),.22,bey,16); boru((0,-25,9.2),(3.4,-22.6,7.0),.09,sar,10); boru((-2.6,-25,10.2),(2.6,-25,10.2),.06,bey,10); box(-1.15,1.15,-25.95,-24.05,5.9,6.0,gri_,.01); korkuluk((-1.1,-24.1,6),(1.1,-24.1,6)); korkuluk((-1.1,-25.9,6),(-1.1,-24.1,6)); korkuluk((1.1,-25.9,6),(1.1,-24.1,6))
    for i in range(14): boru((-.18,-24.72,.4+i*.4),(.18,-24.72,.4+i*.4),.018,gri_,6)
    for a,b in(((0,-25,12),(5.2,-21.5,.1)),((0,-25,12),(-5.2,-21.5,.1)),((0,-25,12),(0,-40,2.4))): boru(a,b,.016,koyu,5)
    boru((-1.6,-31,zk+.7),(1.6,-31,zk+.7),.42,ip,18); [boru((x,-31,zk+.7),(x+.09,-31,zk+.7),.72,sar,22) for x in(-1.75,1.66)]; box(-2.2,2.2,-31.6,-30.4,zk,zk+.2,gri_,.02)
    kont(-3.6,-23.9,math.radians(4),tur,0) if 0 else None; sandik(3.8,-22.4,1.2,.2); sandik(2.7,-22.6,.9,-.3); varil(-4.2,-22.2,mav); varil(-3.6,-22.6,sar)
    sarmasik(-5.9,-4.6,-26,-21,.05,60,4.5); sarmasik(4.6,5.9,-27,-21,.05,60,4.5); sarmasik(-5,5,yk-.1,yk+.15,zk+.05,70,1.9)
parca(bas_,Matrix.Translation((0,-20.6,0))@Matrix.Rotation(math.radians(3.2),4,'Y')@Matrix.Rotation(math.radians(-2.6),4,'X')@Matrix.Translation((0,20.6,.15)))
# --- KIC (arka parca): kopru binasi, denize dogru batik ve yan yatik
def kic():
    y0=20.4; govde(y0,46,lambda y:5.9,-10.5,2.0); box(-5.9,5.9,y0,46,-.45,0,kirmizi,.0); yirtik(y0,-1,5.9)
    box(-5.0,5.0,25,37,0,3.0,bey,.04); box(-4.6,4.6,25.8,36,3.0,5.8,bey,.04); box(-5.9,5.9,26.4,33,5.8,8.5,bey,.04); box(-6.2,6.2,26.1,33.3,8.5,8.7,gri_,.02)
    for z,k,w in((1.5,5,.5),(4.3,5,.5),(7.0,9,.98)):
        yy={1.5:25,4.3:25.8,7.0:26.4}[z]
        for i in range(k): x=(i-(k-1)/2)*(1.75 if k==5 else 1.24); box(x-w/2,x+w/2,yy-.03,yy+.05,z-.42,z+.45,koyu,.02); box(x-w/2-.06,x+w/2+.06,yy-.015,yy+.03,z-.48,z+.51,gri_,.01)
    for z,yy in((3.0,25.1),(5.8,25.9)): korkuluk((-4.9,yy-.05,z),(4.9,yy-.05,z))
    boru((0,34.5,5.8),(0,35,11.5),1.05,mav,24); boru((0,34.9,10.1),(0,34.95,10.7),1.07,sar,24); boru((0,29,8.7),(0,29,13),.1,bey,10); boru((-1.6,29,11.2),(1.6,29,11.2),.05,bey,8)
    sarmasik(-4.9,4.9,24.9,25.1,3.05,60,2.4)
parca(kic,Matrix.Translation((0,20.4,-1.0))@Matrix.Rotation(math.radians(-8),4,'Y')@Matrix.Rotation(math.radians(3.5),4,'X')@Matrix.Translation((0,-20.4,0)))
# --- isaret kuleleri (nisanci yuvasi), kayaliga oturmus
def kule(x,y,h):
    M0=Matrix.Translation((0,0,0)); once=set(bpy.data.objects); kafes(x,y,1.25,.8,h+11,sar,8)
    for o in bpy.data.objects:
        if o not in once: o.location.z-=11
    box(x-1.15,x+1.15,y-1.15,y+1.15,h,h+.1,gri_,.01); z=h+.1; c=[(x-1.1,y-1.1,z),(x+1.1,y-1.1,z),(x+1.1,y+1.1,z),(x-1.1,y+1.1,z)]
    for i in range(4): korkuluk(c[i],c[(i+1)%4])
    boru((x,y-1,z),(x,y-1,z+3.4),.05,gri_,8); boru((x,y-1,z+3.4),(x,y-1,z+3.75),.16,tur,14)
kule(8.6,-5.5,3.4); kule(-8.8,-12.0,4.2)
NEST=[(8.6,-5.5,3.5),(-8.8,-12.0,4.3),(0,-24.75,6.2)]
# direkli vinc: govdenin yaninda egilmis bumba
boru((-6.6,3.0,-11),(-6.6,3.0,7.5),.32,sar,18); boru((-6.6,3.0,5.8),(-7.8,-6.2,9.6),.17,sar,14); boru((-6.6,3.0,7.4),(-7.8,-6.2,9.6),.02,koyu,5); boru((-7.8,-6.2,9.6),(-7.75,-6.2,3.0),.018,koyu,5)
kont(7.4,14.5,math.radians(82),mav,-8.3); kont(-9.4,8.4,math.radians(63),tur,-8.6)
gok(sc,1.0)
json.dump(dict(carp=carp,nest=NEST),open('/tmp/as/oy/ada/sahne.json','w'))
# birlestir + UV
dg=bpy.context.evaluated_depsgraph_get(); st=[o for o in bpy.data.objects if o.type=='MESH' and o not in bas and o.name!='guverte']
for o in st:
    me=bpy.data.meshes.new_from_object(o.evaluated_get(dg)); o.modifiers.clear(); o.data=me; me.transform(o.matrix_world); o.matrix_world=Matrix()
    ce=sum((v.co for v in me.vertices),Vector())/len(me.vertices); d=max(4,min(abs(v.co.y-8)*.8+abs(v.co.x)*.5 for v in me.vertices)); a=me.attributes.new('olcek','FLOAT','FACE'); k=min(1,7/d); k=.10 if ce.z<-4.5 else k; k=min(k,.16) if ce.y>22 else k; k*=.5 if o.name.startswith('yesillik') else 1; a.data.foreach_set('value',[k]*len(me.polygons))
gm=bpy.data.meshes.new_from_object(gu.evaluated_get(dg)); gu.modifiers.clear(); gu.data=gm
bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in st]
bpy.context.view_layer.objects.active=st[0]; bpy.ops.object.join(); S0=st[0]; S0.name='sabit'; me=S0.data
print('GEMI v',len(me.vertices),'ucgen',sum(len(p.vertices)-2 for p in me.polygons),flush=True)
import numpy as np
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=math.radians(60),island_margin=0); bpy.ops.uv.average_islands_scale(); bpy.ops.object.mode_set(mode='OBJECT')
uv=np.zeros(len(me.loops)*2,np.float32); me.uv_layers[0].uv.foreach_get('vector',uv); fs=np.zeros(len(me.polygons),np.float32); me.attributes['olcek'].data.foreach_get('value',fs); lt=np.zeros(len(me.polygons),np.int32); me.polygons.foreach_get('loop_total',lt); uv=uv.reshape(-1,2)*np.repeat(fs,lt)[:,None]; me.uv_layers[0].uv.foreach_set('vector',uv.ravel())
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.uv.select_all(action='SELECT'); bpy.ops.uv.pack_islands(rotate=True,margin_method='FRACTION',margin=.0012,shape_method='AABB'); bpy.ops.object.mode_set(mode='OBJECT')
u=gm.uv_layers.new(name='UVMap') if not gm.uv_layers else gm.uv_layers[0]
for p in gm.polygons:
    for li in p.loop_indices:
        v=gm.vertices[gm.loops[li].vertex_index].co; u.uv[li].vector=((v.x+HW)/(2*HW),(v.y+HL)/(2*HL)) if p.normal.z>.5 else (.002,.002)
bpy.ops.wm.save_as_mainfile(filepath='/tmp/as/ada_gemi.blend')
# hizli bakis
import os
if os.environ.get('BAK'):
    c=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',c); sc.collection.objects.link(co); sc.camera=co; c.angle=math.radians(74); bpy.ops.mesh.primitive_plane_add(size=600,location=(0,0,-8)); bpy.context.object.data.materials.append(mat('su',(.02,.12,.12),.1))
    sc.render.engine='CYCLES'; sc.cycles.samples=10; sc.cycles.use_denoising=True; sc.render.resolution_x=960; sc.render.resolution_y=444; sc.view_settings.view_transform='AgX'
    for i,(p,t) in enumerate((((0,14.5,1.66),(0,0,1.4)),((0,2,1.66),(1,-20,2.5)),((0,-8,1.66),(0,20,2.5)),((22,14,9),(0,-8,0)))):
        co.location=p; co.rotation_euler=(Vector(t)-Vector(p)).to_track_quat('-Z','Y').to_euler(); sc.render.filepath=f'/tmp/as/g{i}.png'; bpy.ops.render.render(write_still=True)
print('TAMAM',flush=True)
