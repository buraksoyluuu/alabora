# Oyun sahnesi: sabit cisimler + isik. Blender (x,y,z) -> Unity (-x,z,-y)
import sys; sys.path.insert(0,'/tmp/as')
from oy_parca import *
import oy_parca as P, json
sc=P.sc; HW,HL=5.5,17.0
bas=set(bpy.data.objects)
gu=box(-HW,HW,-HL,HL,-.45,0,deck,0); gu.name='guverte'
carp=[]   # carpisma kutulari (blender: x0,x1,y0,y1,z0,z1)
box(-HW-.12,-HW,-HL-.12,HL+.12,-.5,.035,sari); box(HW,HW+.12,-HL-.12,HL+.12,-.5,.035,sari); box(-HW,HW,-HL-.12,-HL,-.5,.035,sari); box(-HW,HW,HL,HL+.12,-.5,.035,sari)
for sx in(-1,1):
    for y in(-14,-5,5,14): boru((sx*4.6,y,-12),(sx*4.6,y,-.4),.42,gri,20); boru((sx*4.6,y,-3.4),(-sx*4.6,y,-3.4),.14,gri,12)
    for y0,y1 in((-14,-5),(-5,5),(5,14)): boru((sx*4.6,y0,-6.5),(sx*4.6,y1,-1.2),.11,gri,12)
# siper
def S(x,y,s,yaw,z=0): sandik(x,y,s,yaw,z); (z==0) and carp.append((x-s/2-.02,x+s/2+.02,y-s/2-.02,y+s/2+.02,0,s+(.7 if (x,y)==(-3.4,6.2) else 0)))
S(-3.4,6.2,1.15,.08); sandik(-3.45,6.15,.72,.5,1.15); S(-3.5,4.75,1.0,-.06); S(3.3,-1.6,1.15,-.1); S(2.1,-1.75,1.0,.12); S(-2.9,-8.6,1.15,.1)
for x,y,m in((4.35,8.6,mavi),(4.9,8.15,kir),(4.75,9.2,sari),(-4.7,-3.2,kir),(-4.55,-3.9,mavi)): varil(x,y,m); carp.append((x-.29,x+.29,y-.29,y+.29,0,.88))
# kirik korkuluk dipleri
random.seed(9)
for sx in(-1,1):
    for i in range(12):
        y=-15.5+i*2.8; h=random.uniform(.18,.95) if i%4 else 1.1; a=Vector((sx*(HW-.1),y,0)); boru(a,a+Vector((sx*random.uniform(0,.22)*h,random.uniform(-.12,.12)*h,h)),.024,sari,10)
        if i%4==0 and i<11: boru(a+Vector((0,0,1.08)),a+Vector((sx*.25,1.5,.55)),.02,sari,10)
# yan mavnalar (arada deniz boslugu)
for sx in(-1,1):
    box(sx*7.7 if sx>0 else -15.5,15.5 if sx>0 else -7.7,-22,13,-1.5,-.7,gri,.03)
    for y in(-19,-8,3,11): boru((sx*8.6,y,-12),(sx*8.6,y,-1.4),.35,gri,16)
Z=-.7
kont(-9.25,3.6,math.radians(89),mavi,Z); kont(-9.35,3.9,math.radians(91.5),kir,Z+2.6); kont(-9.4,-3.9,math.radians(90),yes,Z); kont(-9.6,-12.0,math.radians(88),mavi,Z)
kont(9.3,-.6,math.radians(91),kir,Z); kont(9.6,-8.0,math.radians(88.5),beyaz,Z); kont(9.4,-8.2,math.radians(91),mavi,Z+2.6); kont(9.3,6.9,math.radians(90),yes,Z)
for i in range(6): boru((8.1+.24*(i%3)+(.12 if i>2 else 0),11.2,Z+.12+.21*(i//3)),(8.1+.24*(i%3)+(.12 if i>2 else 0),12.9,Z+.12+.21*(i//3)),.11,gri,16)
def KK(p,q):
    p,q=Vector(p),Vector(q); n=max(1,int((q-p).length/1.7))
    for i in range(n+1): a=p.lerp(q,i/n); boru(a,a+Vector((0,0,1.1)),.024,sari,8)
    for h in(.55,1.1): boru(p+Vector((0,0,h)),q+Vector((0,0,h)),.02,sari,8)
# uzak kule platformu
box(-15,15,-46,-20.5,-1.2,-.5,gri,.03); KK((-14.8,-20.7,-.5),(14.8,-20.7,-.5))
kafes(-.9,-30,3.3,1.0,26,sari); box(-7.4,-3.6,-33,-26,-.5,2.7,beyaz); kafes(9.6,-22.5,.5,.35,9.5,gri,8)
direk=[((6.9,-5.2,4.7)),((-7.9,-.4,4.6))]
for p in direk: boru((p[0]+(.9 if p[0]>0 else -.4),p[1]-.25,Z),(p[0]+(.9 if p[0]>0 else -.4),p[1]-.25,p[2]+.1),.05,gri,12); boru((p[0]+(.9 if p[0]>0 else -.4),p[1]-.25,p[2]),(p[0],p[1],p[2]),.03,gri,8)
W_=(1,.66,.34); LAMBA=[]
def IS(p,t,e,c,a): isik(p,t,e,c,a); LAMBA.append((p,t,e,c,a))
IS((9.6,-22,9.3),(.5,-8,0),5200,W_,80); IS((6.9,-5.2,4.7),(.6,1.5,0),1150,W_,100); IS((-7.9,-.4,4.6),(-.5,6.5,0),800,W_,100); IS((-3.2,-25.8,3.2),(-1,-13,0),1500,(.75,.87,1),100)
rl=bpy.data.lights.new('k','POINT'); rl.energy=90; rl.color=(1,.05,.02); o=bpy.data.objects.new('k',rl); sc.collection.objects.link(o); o.location=(-.9,-29,12)
# gok + gunes
w=bpy.data.worlds.new('g'); sc.world=w; w.use_nodes=True; t=w.node_tree; bg=t.nodes['Background']; tc=t.nodes.new('ShaderNodeTexCoord'); mp=t.nodes.new('ShaderNodeMapping'); mp.inputs['Scale'].default_value=(1,1,1.9); t.links.new(tc.outputs['Generated'],mp.inputs[0]); no=t.nodes.new('ShaderNodeTexNoise'); no.inputs['Scale'].default_value=2.1; no.inputs['Detail'].default_value=12; no.inputs['Roughness'].default_value=.58; no.inputs['Distortion'].default_value=.5; t.links.new(mp.outputs[0],no.inputs[0])
cr=t.nodes.new('ShaderNodeValToRGB'); cr.color_ramp.elements[0].position=.33; cr.color_ramp.elements[0].color=(.022,.03,.04,1); cr.color_ramp.elements[1].position=.7; cr.color_ramp.elements[1].color=(.26,.31,.35,1); t.links.new(no.outputs[0],cr.inputs[0])
s=t.nodes.new('ShaderNodeSeparateXYZ'); t.links.new(tc.outputs['Generated'],s.inputs[0]); mr=t.nodes.new('ShaderNodeMapRange'); mr.inputs[1].default_value=-.05; mr.inputs[2].default_value=.3; mr.inputs[3].default_value=.8; mr.inputs[4].default_value=0; t.links.new(s.outputs[2],mr.inputs[0])
mx=t.nodes.new('ShaderNodeMix'); mx.data_type='RGBA'; mx.inputs['B'].default_value=(.24,.3,.335,1); t.links.new(mr.outputs[0],mx.inputs['Factor']); t.links.new(cr.outputs[0],mx.inputs['A']); t.links.new(mx.outputs['Result'],bg.inputs[0])
l=bpy.data.lights.new('gun','SUN'); l.energy=.9; l.angle=.35; l.color=(.75,.86,1); o=bpy.data.objects.new('gun',l); sc.collection.objects.link(o); o.rotation_euler=(-.75,.5,0)
json.dump(dict(carp=carp,lamba=LAMBA,hw=HW,hl=HL),open('/tmp/as/oy/sahne.json','w'))
# birlestir + UV
dg=bpy.context.evaluated_depsgraph_get(); st=[o for o in bpy.data.objects if o.type=='MESH' and o not in bas and o.name!='guverte']
for o in st:
    me=bpy.data.meshes.new_from_object(o.evaluated_get(dg)); o.modifiers.clear(); o.data=me; me.transform(o.matrix_world); o.matrix_world=Matrix()
    ce=sum((v.co for v in me.vertices),Vector())/len(me.vertices); d=max(4,min(abs(v.co.y-9)+abs(v.co.x)*.5 for v in me.vertices)); a=me.attributes.new('olcek','FLOAT','FACE'); a.data.foreach_set('value',[min(1,7/d) if ce.z>-1.3 or ce.y<-20 else .12]*len(me.polygons))
gm=bpy.data.meshes.new_from_object(gu.evaluated_get(dg)); gu.modifiers.clear(); gu.data=gm
bpy.ops.object.select_all(action='DESELECT')
for o in st: o.select_set(True)
bpy.context.view_layer.objects.active=st[0]; bpy.ops.object.join(); S0=st[0]; S0.name='sabit'; me=S0.data
print('SABIT v',len(me.vertices),'ucgen',sum(len(p.vertices)-2 for p in me.polygons))
import numpy as np
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=math.radians(60),island_margin=0); bpy.ops.uv.average_islands_scale(); bpy.ops.object.mode_set(mode='OBJECT')
uv=np.zeros(len(me.loops)*2,np.float32); me.uv_layers[0].uv.foreach_get('vector',uv); fs=np.zeros(len(me.polygons),np.float32); me.attributes['olcek'].data.foreach_get('value',fs); lt=np.zeros(len(me.polygons),np.int32); me.polygons.foreach_get('loop_total',lt); uv=uv.reshape(-1,2)*np.repeat(fs,lt)[:,None]; me.uv_layers[0].uv.foreach_set('vector',uv.ravel())
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.uv.select_all(action='SELECT'); bpy.ops.uv.pack_islands(rotate=True,margin_method='FRACTION',margin=.0012,shape_method='AABB'); bpy.ops.object.mode_set(mode='OBJECT')
me.uv_layers[0].uv.foreach_get('vector',uv.ravel()) if False else None
# guverte ust yuz UV
u=gm.uv_layers.new(name='UVMap') if not gm.uv_layers else gm.uv_layers[0]
for p in gm.polygons:
    for li in p.loop_indices:
        v=gm.vertices[gm.loops[li].vertex_index].co; u.uv[li].vector=((v.x+HW)/(2*HW),(v.y+HL)/(2*HL)) if p.normal.z>.5 else (.002,.002)
bpy.ops.wm.save_as_mainfile(filepath='/tmp/as/oy1.blend'); print('TAMAM')
