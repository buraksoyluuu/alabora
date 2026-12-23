# Ada bolumu ortak: bitkiler, arazi, gok, gunes. Blender (x,y,z) -> Unity (-x,z,-y)
import bpy,bmesh,math,random,numpy as np
from mathutils import Vector,Matrix,noise
GUN=Vector((.52,.50,.69)).normalized()   # gunesin yeri (blender): oyuncunun arka solundan
def mat(ad,col,ro=.7,tr=0,var=.25,sc_=3,bump=0):
    m=bpy.data.materials.new(ad); m.use_nodes=True; t=m.node_tree; b=t.nodes['Principled BSDF']; b.inputs['Roughness'].default_value=ro
    n=t.nodes.new('ShaderNodeTexNoise'); n.inputs['Scale'].default_value=sc_; n.inputs['Detail'].default_value=8; g=t.nodes.new('ShaderNodeNewGeometry'); t.links.new(g.outputs['Position'],n.inputs[0])
    r=t.nodes.new('ShaderNodeValToRGB'); r.color_ramp.elements[0].position=.3; r.color_ramp.elements[1].position=.7; r.color_ramp.elements[0].color=(*[c*(1-var*1.5) for c in col],1); r.color_ramp.elements[1].color=(*[c*(1+var) for c in col],1); t.links.new(n.outputs[0],r.inputs[0])
    o=r.outputs[0]
    if tr:   # yaprak: ada gore ton farki + isik gecirme
        oi=t.nodes.new('ShaderNodeObjectInfo'); h=t.nodes.new('ShaderNodeHueSaturation'); mr=t.nodes.new('ShaderNodeMapRange'); mr.inputs[3].default_value=.6; mr.inputs[4].default_value=1.35; t.links.new(oi.outputs['Random'],mr.inputs[0]); t.links.new(mr.outputs[0],h.inputs['Value'])
        m2=t.nodes.new('ShaderNodeMapRange'); m2.inputs[3].default_value=.47; m2.inputs[4].default_value=.53; t.links.new(oi.outputs['Random'],m2.inputs[0]); t.links.new(m2.outputs[0],h.inputs['Hue']); t.links.new(o,h.inputs['Color']); o=h.outputs[0]
        ts=t.nodes.new('ShaderNodeBsdfTranslucent'); t.links.new(o,ts.inputs[0]); mx=t.nodes.new('ShaderNodeMixShader'); mx.inputs[0].default_value=tr; t.links.new(b.outputs[0],mx.inputs[1]); t.links.new(ts.outputs[0],mx.inputs[2]); t.links.new(mx.outputs[0],t.nodes['Material Output'].inputs[0])
    t.links.new(o,b.inputs['Base Color'])
    if bump: bu=t.nodes.new('ShaderNodeBump'); bu.inputs['Distance'].default_value=bump; t.links.new(n.outputs[0],bu.inputs['Height']); t.links.new(bu.outputs[0],b.inputs['Normal'])
    return m
def agla(ad,V,F,mi,mats):
    me=bpy.data.meshes.new(ad); me.from_pydata(V,[],F); [me.materials.append(m) for m in mats]; me.polygons.foreach_set('material_index',np.array(mi,np.int32)); me.update(); return bpy.data.objects.new(ad,me)
class Yap:
    def __init__(s): s.V=[]; s.F=[]; s.M=[]
    def q(s,a,b,c,d,m): n=len(s.V); s.V+=[tuple(a),tuple(b),tuple(c),tuple(d)]; s.F.append((n,n+1,n+2,n+3)); s.M.append(m)
    def boru(s,P,R,m,k=7):
        n0=len(s.V)
        for i,(p,r) in enumerate(zip(P,R)):
            d=(P[min(i+1,len(P)-1)]-P[max(i-1,0)]).normalized(); a=d.orthogonal().normalized(); b=d.cross(a)
            for j in range(k): u=j*2*math.pi/k; s.V.append(tuple(p+(a*math.cos(u)+b*math.sin(u))*r))
        for i in range(len(P)-1):
            for j in range(k): s.F.append((n0+i*k+j,n0+i*k+(j+1)%k,n0+(i+1)*k+(j+1)%k,n0+(i+1)*k+j)); s.M.append(m)
def yaprakli(ad,seed,M,H=13,yog=1.0,genis=1.0):
    r=random.Random(seed); y=Yap(); egri=[Vector((0,0,0))]; d=Vector((r.uniform(-.15,.15),r.uniform(-.15,.15),1))
    for i in range(6): egri.append(egri[-1]+d*H*.095); d=(d+Vector((r.uniform(-.2,.2),r.uniform(-.2,.2),0))).normalized()
    y.boru(egri,[H*.026*(1-.1*i) for i in range(7)],0); uc=egri[-1]; kume=[]
    for i in range(int(13*genis)):
        a=r.uniform(0,6.28); e=r.uniform(-.1,1.1); L=H*r.uniform(.12,.34)*(1.15 if e<.5 else .9)*genis; q=uc+Vector((math.cos(a)*math.cos(e),math.sin(a)*math.cos(e),math.sin(e)*.95))*L; kume.append((q,H*r.uniform(.085,.15)))
        y.boru([egri[r.randint(3,5)],(uc+q)/2+Vector((0,0,-H*.02)),q],[H*.011,H*.008,H*.004],0,5)
    for q,R in kume:
        for _ in range(int(420*yog*(R/(H*.12))**2)):
            v=Vector((r.gauss(0,1),r.gauss(0,1),r.gauss(0,1))).normalized(); p=q+Vector((v.x*R*1.15,v.y*R*1.15,v.z*R*.72))*r.uniform(.72,1.05); n=(v+Vector((r.uniform(-.7,.7),r.uniform(-.7,.7),r.uniform(0,.9)))).normalized(); a=n.orthogonal().normalized(); a=Matrix.Rotation(r.uniform(0,6.28),3,n)@a; b=n.cross(a); s=H*r.uniform(.013,.024)
            y.q(p-a*s*.45,p-b*s*1.0,p+a*s*.45,p+b*s*1.1,1)
    return agla(ad,y.V,y.F,y.M,M)
def palmiye(ad,seed,M,H=13):
    r=random.Random(seed); y=Yap(); a0=r.uniform(0,6.28); eg=r.uniform(.12,.42); P=[]
    for i in range(13): t=i/12; P.append(Vector((math.cos(a0)*eg*H*t*t*.8,math.sin(a0)*eg*H*t*t*.8,H*.86*t)))
    y.boru(P,[H*(.02-.009*i/12)*(1.55 if i==0 else 1)*(1+.10*(i%2)) for i in range(13)],0,8); T=P[-1]
    for k in range(21):
        az=k*2.399+r.uniform(-.2,.2); kat=k/21; e=1.25-kat*1.75+r.uniform(-.1,.1); L=H*r.uniform(.34,.43); Q=[T.copy()]; d=Vector((math.cos(az)*math.cos(e),math.sin(az)*math.cos(e),math.sin(e)))
        for i in range(12): Q.append(Q[-1]+d*L/12); d=(d+Vector((0,0,-.115-.05*kat))).normalized()
        y.boru(Q,[H*.0045*(1-i/14) for i in range(13)],2,4)
        for i in range(1,12):
            for u in(0,.33,.66):
                p=Q[i].lerp(Q[i+1],u); d=(Q[i+1]-Q[i]).normalized(); s_=d.cross(Vector((0,0,1))).normalized(); t=(i+u)/12; l=L*.27*math.sin(math.pi*min(1,.12+t*.86))**.7
                for sg in(-1,1):
                    c=(s_*sg+d*.55+Vector((0,0,-.38-r.uniform(0,.3)))).normalized(); w=d*L*.012; y.q(p-w,p+w,p+c*l*.6+w*.9+Vector((0,0,.03*l)),p+c*l-Vector((0,0,.12*l)),2)
    for k in range(6): az=k*1.05; p=T+Vector((math.cos(az),math.sin(az),-.6))*H*.018; y.boru([p+Vector((0,0,-H*.012)),p,p+Vector((0,0,H*.012))],[H*.006,H*.013,H*.006],0,6)
    return agla(ad,y.V,y.F,y.M,M)
def cali(ad,seed,M,H=2.6):
    r=random.Random(seed); y=Yap()
    for k in range(70):
        az=r.uniform(0,6.28); e=r.uniform(.25,1.35); L=H*r.uniform(.55,1.05); p0=Vector((r.uniform(-.5,.5)*H,r.uniform(-.3,.3)*H,0)); Q=[p0]; d=Vector((math.cos(az)*math.cos(e),math.sin(az)*math.cos(e),math.sin(e)))
        for i in range(5): Q.append(Q[-1]+d*L/5); d=(d+Vector((0,0,-.22))).normalized()
        s_=d.cross(Vector((0,0,1))).normalized(); W=[.02,.07,.10,.085,.05,.004]
        for i in range(5): y.q(Q[i]-s_*W[i]*H,Q[i]+s_*W[i]*H,Q[i+1]+s_*W[i+1]*H,Q[i+1]-s_*W[i+1]*H,1 if k%3 else 2)
    return agla(ad,y.V,y.F,y.M,M)
def malz(): return [mat('govde',(.13,.095,.065),.9,0,.35,2.5),mat('yaprak',(.045,.105,.018),.55,.35,.4,.7),mat('hurma',(.075,.15,.025),.45,.35,.3,.6)]
def gok(sc,guc=1.0):
    w=bpy.data.worlds.new('g'); sc.world=w; w.use_nodes=True; t=w.node_tree; K=t.links.new; N=t.nodes.new; bg=t.nodes['Background']; tc=N('ShaderNodeTexCoord'); s=N('ShaderNodeSeparateXYZ'); K(tc.outputs['Generated'],s.inputs[0])
    r=N('ShaderNodeValToRGB'); e=r.color_ramp.elements; e[0].position=0; e[0].color=(.62,.76,.86,1); e[1].position=.75; e[1].color=(.045,.16,.42,1); x=e.new(.18); x.color=(.27,.50,.76,1); K(s.outputs[2],r.inputs[0])
    # bulut: ufka dogru basik
    dv=N('ShaderNodeVectorMath'); dv.operation='DIVIDE'; ad=N('ShaderNodeMath'); ad.inputs[1].default_value=.16; mx0=N('ShaderNodeMath'); mx0.operation='MAXIMUM'; mx0.inputs[1].default_value=0; K(s.outputs[2],mx0.inputs[0]); K(mx0.outputs[0],ad.inputs[0]); cb=N('ShaderNodeCombineXYZ'); [K(ad.outputs[0],cb.inputs[i]) for i in range(3)]; K(tc.outputs['Generated'],dv.inputs[0]); K(cb.outputs[0],dv.inputs[1])
    n=N('ShaderNodeTexNoise'); n.inputs['Scale'].default_value=1.15; n.inputs['Detail'].default_value=11; n.inputs['Roughness'].default_value=.56; n.inputs['Distortion'].default_value=.25; K(dv.outputs[0],n.inputs[0]); mr=N('ShaderNodeMapRange'); mr.interpolation_type='SMOOTHSTEP'; mr.inputs[1].default_value=.50; mr.inputs[2].default_value=.72; K(n.outputs[0],mr.inputs[0])
    sh=N('ShaderNodeValToRGB'); sh.color_ramp.elements[0].position=.5; sh.color_ramp.elements[0].color=(1.25,1.22,1.16,1); sh.color_ramp.elements[1].position=.85; sh.color_ramp.elements[1].color=(.55,.60,.68,1); K(n.outputs[0],sh.inputs[0])
    m=N('ShaderNodeMix'); m.data_type='RGBA'; K(mr.outputs[0],m.inputs['Factor']); K(r.outputs[0],m.inputs['A']); K(sh.outputs[0],m.inputs['B']); K(m.outputs['Result'],bg.inputs[0]); bg.inputs[1].default_value=guc
    l=bpy.data.lights.new('gun','SUN'); l.energy=5.2; l.angle=.012; l.color=(1,.90,.74); o=bpy.data.objects.new('gun',l); sc.collection.objects.link(o); o.rotation_euler=GUN.to_track_quat('Z','Y').to_euler()
def pn(x,y,s,o=4): return sum(noise.noise(Vector((x*s*2**i,y*s*2**i,i*7.3)))*.5**i for i in range(o))
def kiyi(X,Z):   # unity x,z -> (denizden yukseklik, kiyiya uzaklik)
    n=pn(X,Z,.035); yan=abs(X)-(29+5*n+max(0,-Z-8)*.85+(2 if X>0 else 0)); on=Z-(25.5+3.5*pn(X+50,Z,.06)+.004*X*X); k=5.0; a=max(yan,on); h=max(k-abs(yan-on),0)/k; d=a+h*h*k*.25
    if d<0: return max(-4,d*.35),d
    H=1.7*(1-math.exp(-d/7)); t=max(0,d-9); H+=t*.30+max(0,pn(X,Z,.05,5))*min(t*.6,9)+3.5*max(0,pn(X-9,Z+4,.11,3))*min(1,t/6)
    return H,d
