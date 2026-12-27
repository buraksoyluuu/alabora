# Dort ULTRA silahin modeli. Yazar koordinati Unity ile ayni: x sag, y yukari, z ileri (metre). Kabza z=0 civari, namlu ekseni y=0.066
import sys; sys.path.insert(0,'Tools/Prototip/ultra')
from ortak import *
pi=math.pi
def U(x,y,z): return Vector((x,z,y))
class S:
    def __init__(s): s.p=[]
def temizle():
    bpy.ops.wm.read_factory_settings(use_empty=True); random.seed(7)
MAT={}
#            renk (srgb 0-1), puruz, asinma, kir, desen
M={'celik':((.155,.16,.17),.40,.55,.35),'koyu':((.085,.088,.095),.50,.45,.3),'siyah':((.04,.042,.045),.62,.22,.35),'parlak':((.42,.43,.44),.24,.2,.35),'kaucuk':((.03,.03,.031),.86,.0,.45),
   'gri':((.215,.245,.26),.55,1.0,1.0),'kirmizi':((.30,.055,.04),.55,1.0,.9),'pirinc':((.33,.245,.13),.36,.45,.95),'sari':((.42,.31,.09),.60,1.0,.9),'zeytin':((.135,.145,.105),.62,1.0,.95),
   'turuncu':((.31,.125,.055),.62,1.25,1.1),'bakir':((.37,.20,.125),.38,.35,.9),'seramik':((.42,.41,.38),.50,.2,1.0),'mavi':((.10,.125,.15),.52,1.0,.8),'halat':((.40,.33,.215),.92,.0,.6),'pas':((.27,.12,.055),.82,.3,.5),
   'isik':((.55,.88,1.0),.2,.0,.0),'kirisik':((.95,.12,.05),.3,.0,.0),'cam':((.02,.035,.045),.08,.0,.05)}
def mat(ad):
    if ad in MAT:
        try: MAT[ad].name; return MAT[ad]
        except ReferenceError: pass
    m=bpy.data.materials.new(ad); m.use_nodes=True; MAT[ad]=m; t=m.node_tree; N=t.nodes; N.clear(); K=t.links.new; c,r,asin,kir=M[ad]; lin=lambda q:tuple(x**2.2 for x in q)
    out=N.new('ShaderNodeOutputMaterial'); em=N.new('ShaderNodeEmission'); em.name='EM'; K(em.outputs[0],out.inputs[0])
    tc=N.new('ShaderNodeNewGeometry'); pos=tc.outputs['Position']
    def noise(s,d=6,ro=.6):
        x=N.new('ShaderNodeTexNoise'); x.inputs['Scale'].default_value=s; x.inputs['Detail'].default_value=d; x.inputs['Roughness'].default_value=ro; K(pos,x.inputs['Vector']); return x.outputs[0]
    def mr(v,a,b,c0=0,d=1):
        x=N.new('ShaderNodeMapRange'); x.inputs[1].default_value=a; x.inputs[2].default_value=b; x.inputs[3].default_value=c0; x.inputs[4].default_value=d; K(v,x.inputs[0]); return x.outputs[0]
    def ma(op,a,b):
        x=N.new('ShaderNodeMath'); x.operation=op
        for i,v in enumerate((a,b)):
            if isinstance(v,(int,float)): x.inputs[i].default_value=v
            else: K(v,x.inputs[i])
        return x.outputs[0]
    def mix(f,A,B):
        x=N.new('ShaderNodeMix'); x.data_type='RGBA'; K(f,x.inputs[0])
        for k,v in ((6,A),(7,B)):
            if isinstance(v,tuple): x.inputs[k].default_value=(*v,1)
            else: K(v,x.inputs[k])
        return x.outputs[2]
    # kenar asinmasi: yuvarlatilmis normal ile asil normalin farki
    be=N.new('ShaderNodeBevel'); be.samples=8; be.inputs['Radius'].default_value=.0028; vm=N.new('ShaderNodeVectorMath'); vm.operation='DOT_PRODUCT'; K(be.outputs[0],vm.inputs[0]); K(tc.outputs['Normal'],vm.inputs[1])
    kenar=mr(vm.outputs['Value'],.995,.90); n1=noise(55); n2=noise(240,4,.7); nb=noise(9,8,.65)
    ao=N.new('ShaderNodeAmbientOcclusion'); ao.samples=16; ao.inputs['Distance'].default_value=.035; aoV=ao.outputs['AO']
    w=ma('MINIMUM',ma('MULTIPLY',ma('MULTIPLY',kenar,mr(n1,.34,.6)),asin*1.35),1.) if asin>0 else None
    cizik=ma('MULTIPLY',mr(n2,.68,.74),asin*.55) if asin>0 else None
    L=lin(c); renk=mix(ma('MULTIPLY',mr(nb,.4,.72),kir*.55),L,tuple(x*.5+.004 for x in L)); renk=mix(ma('MULTIPLY',mr(aoV,.95,.35),kir),renk,(.012,.0095,.0075))
    met=(.30,.305,.31) if ad not in('pirinc','bakir') else (.72,.5,.25)
    if w is not None: renk=mix(ma('MAXIMUM',w,cizik),renk,met)
    ru=ma('ADD',r,ma('MULTIPLY',ma('SUBTRACT',nb,.5),.35)); ru=ma('ADD',ru,ma('MULTIPLY',ma('SUBTRACT',n2,.5),.18))
    if w is not None: ru=ma('SUBTRACT',ru,ma('MULTIPLY',w,.18))
    rgb=N.new('ShaderNodeCombineColor'); K(ma('MINIMUM',ma('MAXIMUM',ru,.05),1.),rgb.inputs[0]); K(aoV,rgb.inputs[1])
    if ad in('isik','kirisik'): rgb.inputs[2].default_value=1
    m['renk']=1; r1=N.new('NodeReroute'); r1.name='R1'; K(renk,r1.inputs[0]); r2=N.new('NodeReroute'); r2.name='R2'; K(rgb.outputs[0],r2.inputs[0]); K(r1.outputs[0],em.inputs[0])
    im=N.new('ShaderNodeTexImage'); im.name='HEDEF'; N.active=im; return m
GRUP=[]   # (nesne)
def ekle(bm,mt,bev=.0012,yum=True,seg=2,ad='g'):
    me=bpy.data.meshes.new(ad); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(me); bm.free(); me.materials.append(mat(mt)); o=bpy.data.objects.new(ad,me); bpy.context.scene.collection.objects.link(o)
    if bev>0: m=o.modifiers.new('b','BEVEL'); m.width=bev; m.segments=seg; m.limit_method='ANGLE'; m.angle_limit=math.radians(35); m.harden_normals=False
    for f in me.polygons: f.use_smooth=yum
    me.set_sharp_from_angle(angle=math.radians(38)); o['grup']=AKTIF; GRUP.append(o); return o
AKTIF='govde'
def kutu(x0,x1,y0,y1,z0,z1,mt,bev=.0016):
    bm=bmesh.new(); bmesh.ops.create_cube(bm,size=1)
    for v in bm.verts: a=v.co.copy(); v.co=U((x0+x1)/2+a.x*(x1-x0),(y0+y1)/2+a.z*(y1-y0),(z0+z1)/2+a.y*(z1-z0))
    return ekle(bm,mt,bev)
def torna(pr,mt,mrk=(0,.066),seg=28,eks='z',x0=0,bev=0,kapak=True,z0=0):
    """pr: [(z,r)...] eksen boyunca donel yuzey"""
    bm=bmesh.new(); hal=[]
    for z,r in pr:
        h=[]
        for i in range(seg):
            a=2*pi*i/seg; c,s=math.cos(a)*r,math.sin(a)*r
            if eks=='z': p=U(mrk[0]+c,mrk[1]+s,z0+z)
            elif eks=='x': p=U(x0+z,mrk[0]+c,mrk[1]+s)
            else: p=U(mrk[0]+c,x0+z,mrk[1]+s)
            h.append(bm.verts.new(p))
        hal.append(h)
    for a,b in zip(hal,hal[1:]):
        for i in range(seg): bm.faces.new((a[i],a[(i+1)%seg],b[(i+1)%seg],b[i]))
    if kapak:
        for h in (hal[0],hal[-1]): bm.faces.new(h)
    return ekle(bm,mt,bev)
def profil(pts,x0,x1,mt,bev=.002):
    """yandan gorunus (z,y) cokgeni, x kalinligi"""
    bm=bmesh.new(); a=[bm.verts.new(U(x0,y,z)) for z,y in pts]; b=[bm.verts.new(U(x1,y,z)) for z,y in pts]; n=len(pts)
    bm.faces.new(a); bm.faces.new(b[::-1])
    for i in range(n): bm.faces.new((a[i],a[(i+1)%n],b[(i+1)%n],b[i]))
    return ekle(bm,mt,bev)
def hortum(nok,r,mt,seg=10,alt=6):
    """Catmull-Rom boru"""
    P=[Vector(p) for p in nok]; Q=[P[0]*2-P[1]]+P+[P[-1]*2-P[-2]]; yol=[]
    for i in range(1,len(Q)-2):
        for k in range(alt):
            t=k/alt; a,b,c,d=Q[i-1:i+3]; yol.append(.5*((2*b)+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*b-a-3*c+d)*t**3))
    yol.append(P[-1]); bm=bmesh.new(); hal=[]; ust=Vector((0,1,0)) if abs((yol[1]-yol[0]).normalized().y)<.9 else Vector((1,0,0))
    for i,p in enumerate(yol):
        d=(yol[min(i+1,len(yol)-1)]-yol[max(i-1,0)]).normalized(); s=d.cross(ust).normalized(); ust=s.cross(d).normalized(); hal.append([bm.verts.new(U(*(p+s*math.cos(2*pi*j/seg)*r+ust*math.sin(2*pi*j/seg)*r))) for j in range(seg)])
    for a,b in zip(hal,hal[1:]):
        for i in range(seg): bm.faces.new((a[i],a[(i+1)%seg],b[(i+1)%seg],b[i]))
    bm.faces.new(hal[0]); bm.faces.new(hal[-1]); return ekle(bm,mt,0)
def civata(x,y,z,r=.0042,yon=1,mt='parlak'): torna([(0,r),(yon*.0022,r),(yon*.003,r*.8)],mt,(y,z),6,'x',x)
def simit(mrk,R,r,mt,eks='x',x0=0,s1=28,s2=8,bol=None):
    bm=bmesh.new(); hal=[]; n=s1
    for i in range(n if bol is None else bol+1):
        a=2*pi*i/n; h=[]
        for j in range(s2):
            b=2*pi*j/s2; q=R+r*math.cos(b); k=r*math.sin(b); c,s=math.cos(a)*q,math.sin(a)*q
            h.append(bm.verts.new(U(x0+k,mrk[0]+c,mrk[1]+s) if eks=='x' else U(mrk[0]+c,mrk[1]+s,x0+k)))
        hal.append(h)
    m=len(hal)
    for i in range(m if bol is None else m-1):
        a,b=hal[i],hal[(i+1)%m]
        for j in range(s2): bm.faces.new((a[j],a[(j+1)%s2],b[(j+1)%s2],b[j]))
    return ekle(bm,mt,0)
def kabza(mt='siyah',arka='koyu'):
    profil([(.030,.026),(-.024,.028),(-.031,.004),(-.048,-.070),(-.044,-.077),(-.010,-.077),(-.006,-.068),(.014,.002)],-.0155,.0155,mt,.0045)
    for i in range(6): kutu(-.0165,.0165,-.058+i*.011,-.053+i*.011,-.034+i*.0032,-.010+i*.0035,'kaucuk',.0008)
    # tetik korkulugu ve tetik
    hortum([(0,.022,.030),(0,-.004,.036),(0,-.012,.052),(0,-.006,.074),(0,.022,.080)],.0032,'celik',8,4); profil([(.050,.026),(.058,.026),(.054,.012),(.048,.002),(.044,.004),(.050,.014)],-.003,.003,'parlak',.0008)
def omuzluk(y=.066,renk='koyu'):
    kutu(-.012,.012,y-.012,y+.012,-.20,-.03,'celik',.003); profil([(-.274,y+.034),(-.262,y+.038),(-.19,y+.022),(-.19,y-.02),(-.225,y-.06),(-.262,y-.075),(-.274,y-.070)],-.017,.017,renk,.004); profil([(-.286,y+.034),(-.273,y+.036),(-.273,y-.072),(-.286,y-.066)],-.018,.018,'kaucuk',.004)
def on_kabza(z,y0,mt='siyah'):
    profil([(z-.017,y0),(z+.017,y0),(z+.014,y0-.085),(z-.012,y0-.088)],-.014,.014,mt,.005)
    for i in range(5): kutu(-.0152,.0152,y0-.075+i*.013,y0-.069+i*.013,z-.0125,z+.0135,'kaucuk',.0008)
def nisan(z,y):
    kutu(-.009,.009,y,y+.006,z-.022,z+.022,'koyu'); kutu(-.013,.013,y+.006,y+.034,z-.016,z+.016,'siyah',.004); kutu(-.0095,.0095,y+.010,y+.030,z+.0155,z+.0172,'cam',.0006); kutu(-.0095,.0095,y+.010,y+.030,z-.0172,z-.0155,'cam',.0006)

def poseidon():
    """Gemi su topu: yanginci monitoru; tambur govde, vana carki, pirinc nozul, iki kollu hortum"""
    kabza(); omuzluk(renk='gri')
    torna([(-.035,.030),(-.028,.040),(.0,.043),(.010,.043)],'koyu',seg=32); torna([(.006,.052),(.012,.056),(.020,.056),(.026,.052)],'parlak',seg=36)
    torna([(.022,.047),(.026,.0495),(.150,.0495),(.156,.047)],'gri',seg=36); torna([(.150,.052),(.155,.057),(.163,.057),(.168,.052)],'parlak',seg=36)
    for z in (.016,.159):
        for i in range(10): a=2*pi*i/10+.2; torna([(-.010,.0046),(.010,.0046)],'pirinc',(math.cos(a)*.0525,.066+math.sin(a)*.0525),6,z0=z)
    torna([(.165,.044),(.200,.034),(.215,.032),(.330,.032),(.336,.034)],'gri',seg=32)
    for z in (.232,.262,.292): torna([(0,.0335),(.003,.0358),(.011,.0358),(.014,.0335)],'celik',z0=z,seg=32)
    torna([(.334,.040),(.340,.0435),(.366,.0435),(.372,.040)],'pirinc',seg=32)
    for i in range(8):
        a=2*pi*i/8; kutu(-.0045,.0045,.0,.0,0,0,'pirinc') if False else torna([(.338,.0062),(.368,.0062)],'pirinc',(math.cos(a)*.0425,.066+math.sin(a)*.0425),8)
    # nozul: icbukey, disi pirinc, agzi kirmizi lastik
    torna([(.370,.034),(.410,.030),(.500,.0285),(.560,.034),(.590,.041),(.602,.044),(.612,.044),(.612,.034),(.596,.031),(.540,.023),(.470,.021)],'pirinc',seg=36,kapak=False); torna([(.470,.0215),(.471,.001)],'siyah',seg=36,kapak=False); torna([(.584,.043),(.590,.0475),(.606,.0475),(.611,.0445)],'kirmizi',seg=36,kapak=False)
    for i in range(4): a=pi/4+i*pi/2; kutu(math.cos(a)*.016-.0012,math.cos(a)*.016+.0012,.066+math.sin(a)*.016-.0012,.066+math.sin(a)*.016+.0012,.50,.585,'celik',0)
    # ust vana carki
    torna([(0,.015),(.022,.013),(.026,.009),(.052,.007)],'pirinc',(0,.088),16,'y',.108); simit2((0,.158,.088),.033,.0052,'kirmizi')
    for i in range(5): a=2*pi*i/5; hortum([(0,.157,.088),(math.cos(a)*.032,.158,.088+math.sin(a)*.032)],.0034,'kirmizi',8,2)
    torna([(0,.0085),(.006,.0085),(.009,.006)],'pirinc',(0,.088),8,'y',.156)
    # basinc saati (oyuncuya bakar)
    torna([(0,.006),(.012,.006)],'pirinc',(-.030,.026),10,'y',.104); torna([(0,.017),(.012,.018),(.014,.016)],'pirinc',(-.030,.130),24,z0=.018); torna([(-.0006,.0152),(.001,.0152)],'seramik',(-.030,.130),24,z0=.0176); kutu(-.0305,-.0295,.129,.1415,.0165,.0172,'kirisik',0)
    # yan hortumlar
    for s in (-1,1): torna([(0,.013),(s*.016,.013),(s*.018,.011)],'pirinc',(.050,.075),14,'x',s*.040); hortum([(s*.055,.050,.075),(s*.071,.044,.078),(s*.070,.022,.120),(s*.052,.018,.190),(s*.036,.034,.232),(s*.026,.046,.243)],.0098,'kaucuk',12,7)
    # alt tasiyici ve on kabza
    kutu(-.012,.012,.008,.036,.05,.34,'celik',.003); on_kabza(.33,.012); kutu(-.0135,.0135,.004,.012,.29,.37,'koyu',.002)
    for z in (.10,.20): civata(.012,.022,z); civata(-.012,.022,z,yon=-1)
    # sari ikaz bandi
    torna([(.060,.0502),(.0605,.0506),(.0755,.0506),(.076,.0502)],'sari',seg=36,kapak=False)
    kutu(-.004,.004,.110,.118,.196,.204,'celik'); torna([(0,.0028),(.012,.002)],'kirisik',(0,.200),8,'y',.100)
def simit2(m,R,r,mt):
    bm=bmesh.new(); hal=[]
    for i in range(30):
        a=2*pi*i/30; h=[]
        for j in range(9): b=2*pi*j/9; q=R+r*math.cos(b); h.append(bm.verts.new(U(m[0]+math.cos(a)*q,m[1]+r*math.sin(b),m[2]+math.sin(a)*q)))
        hal.append(h)
    for i in range(30):
        for j in range(9): bm.faces.new((hal[i][j],hal[i][(j+1)%9],hal[(i+1)%30][(j+1)%9],hal[(i+1)%30][j]))
    return ekle(bm,mt,0)

def kasirga():
    """Alti dongulu dondurmeli makineli: govde, motor, sandik, serit"""
    global AKTIF
    kabza(); omuzluk(renk='koyu')
    kutu(-.036,.036,.026,.112,-.035,.115,'zeytin',.005); kutu(-.039,.039,.040,.098,.0,.030,'celik',.003); kutu(-.039,.039,.040,.098,.075,.100,'celik',.003)
    for s in (-1,1):
        for z in (.008,.022,.083,.093):
            for y in (.048,.090): civata(s*.039,y,z,yon=s)
    torna([(.110,.040),(.116,.046),(.176,.046),(.184,.042)],'celik',seg=36)
    for i in range(10): a=2*pi*i/10; kutu2(a,.0465,.122,.170)
    # motor
    torna([(-.030,.019),(-.024,.0225),(.080,.0225),(.086,.019)],'koyu',(0,.139),24); 
    for i in range(7): torna([(0,.0232),(.0015,.0248),(.005,.0248),(.0065,.0232)],'celik',(0,.139),24,z0=-.012+i*.013)
    hortum([(.012,.150,-.028),(.030,.145,-.045),(.040,.110,-.035),(.040,.085,-.010)],.0042,'kirmizi',8,6); hortum([(-.004,.156,-.028),(.030,.158,-.055),(.046,.112,-.044),(.041,.072,-.010)],.0042,'kaucuk',8,6)
    # tasima kolu
    hortum([(0,.112,.105),(0,.170,.110),(0,.190,.090),(0,.192,.02),(0,.176,-.010),(0,.158,-.015)],.0062,'celik',10,6); torna([(-.03,.0098),(.03,.0098)],'kaucuk',(0,.1925),14,z0=.052)
    # sandik ve serit
    kutu(-.105,-.046,-.078,.040,-.005,.120,'zeytin',.004); kutu(-.107,-.044,.034,.046,-.008,.123,'zeytin',.003); kutu(-.106,-.1045,-.060,.020,.020,.095,'sari',.0005); kutu(-.049,-.036,.020,.040,.02,.09,'celik')
    for i in range(9):
        t=i/8; a=pi*.95*t; x=-.076+.0+.040*(1-math.cos(a))/2*1.0; y=.046+math.sin(a)*.040+t*.018; torna([(-.030,.0055),(.010,.0055),(.014,.004),(.028,.0035),(.036,.0012)],'pirinc',(x,y),10,z0=.055); kutu(x-.0062,x+.0062,y-.0018,y+.0018,.036,.044,'koyu',0)
    # on kelepce
    on_kabza(.215,.028); kutu(-.014,.014,.018,.034,.10,.245,'celik',.003)
    kutu(-.008,.008,.112,.120,.0,.0,'koyu') if False else None
    AKTIF='namlu'
    for i in range(6):
        a=2*pi*i/6; torna([(.180,.0088),(.640,.0088),(.642,.0112),(.668,.0112),(.670,.0098),(.670,.0062),(.655,.0062)],'koyu',(math.cos(a)*.0245,.066+math.sin(a)*.0245),14,kapak=False); torna([(.656,.0064),(.6565,.0008)],'siyah',(math.cos(a)*.0245,.066+math.sin(a)*.0245),14,kapak=False)
    torna([(.180,.0085),(.655,.0085)],'celik',seg=14)
    for z,r in ((.184,.040),(.330,.0375),(.480,.0375),(.618,.0375)): torna([(0,r-.002),(.0025,r),(.0125,r),(.015,r-.002)],'celik',seg=30,z0=z)
    for z in (.337,.487,.625):
        for i in range(6): a=2*pi*(i+.5)/6; torna([(-.009,.0035),(.010,.0035)],'parlak',(math.cos(a)*.030,.066+math.sin(a)*.030),6,z0=z)
    AKTIF='govde'
def kutu2(a,r,z0,z1):
    c,s=math.cos(a),math.sin(a); bm=bmesh.new(); bmesh.ops.create_cube(bm,size=1)
    for v in bm.verts: q=v.co.copy(); x=r+q.x*.004; y=q.z*.009; v.co=U(c*x-s*y,.066+s*x+c*y,(z0+z1)/2+q.y*(z1-z0))
    ekle(bm,'siyah',.0008)

def capa():
    """Zipkin topu: agir gemi zipkini; geri tepme silindirleri, halat makarasi, yay kolu"""
    global AKTIF
    kabza(); omuzluk(renk='turuncu')
    profil([(-.045,.026),(-.045,.092),(-.020,.112),(.120,.112),(.165,.100),(.165,.030),(.140,.020)],-.034,.034,'turuncu',.004); profil([(-.030,.040),(-.030,.086),(-.012,.098),(.105,.098),(.140,.090),(.140,.042),(.125,.036)],-.0365,.0365,'celik',.002)
    for s in (-1,1):
        for z,y in ((-.020,.048),(-.020,.082),(.050,.090),(.050,.044),(.128,.084),(.128,.048)): civata(s*.0365,y,z,.0055,s)
    torna([(.150,.034),(.158,.040),(.186,.040),(.194,.034)],'celik',seg=32); torna([(.190,.0285),(.470,.0285),(.474,.033),(.500,.0345),(.520,.0345),(.524,.032),(.524,.0225),(.505,.0195),(.20,.0195)],'koyu',seg=32,kapak=False)
    for z in (.232,.300,.368,.436): torna([(0,.0290),(.002,.0325),(.012,.0325),(.014,.0290)],'turuncu',seg=32,z0=z)
    # ust geri tepme silindirleri
    for s in (-1,1): torna([(.02,.0115),(.026,.013),(.200,.013),(.206,.0115)],'celik',(s*.018,.122),18); torna([(.206,.0065),(.330,.0065)],'parlak',(s*.018,.122),14); 
    kutu(-.030,.030,.092,.132,.326,.344,'turuncu',.003); kutu(-.032,.032,.104,.138,.022,.040,'turuncu',.003); kutu(-.032,.032,.104,.138,.160,.178,'turuncu',.003)
    # halat makarasi (alt)
    for s in (-1,1): torna([(0,.050),(s*.004,.052),(s*.007,.052),(s*.010,.048)],'turuncu',(-.036,.135),36,'x',s*.026); 
    for s in (-1,1):
        for i in range(5): a=2*pi*i/5; torna([(0,.0085),(s*.0014,.0085)],'siyah',(-.036+math.cos(a)*.032,.135+math.sin(a)*.032),14,'x',s*.0355)
        torna([(0,.012),(s*.008,.012),(s*.010,.009)],'parlak',(-.036,.135),12,'x',s*.036)
    for i in range(11): simit((-.036,.135),.038+(i%2)*.0015,.0027,'halat','x',-.0235+i*.0047,30,7)
    kutu(-.010,.010,-.010,.030,.122,.148,'celik',.002); hortum([(0,.004,.160),(0,.012,.210),(0,.030,.300),(0,.034,.420),(0,.036,.500)],.0036,'halat',8,8); simit((0,.036),.007,.0022,'parlak','z',.500,16,7)
    on_kabza(.265,.036); kutu(-.012,.012,.028,.040,.225,.310,'celik',.002)
    # yan kurma kolu
    torna([(0,.009),(.022,.009)],'celik',(.070,.080),14,'x',.036); hortum([(.050,.070,.080),(.052,.098,.052),(.052,.118,.030)],.0055,'celik',10,4); torna([(-.013,.0105),(.013,.0105)],'kaucuk',(.052,.121),12,z0=.027)
    AKTIF='zipkin'   # mermi: ucunda acilan dilli zipkin
    torna([(.10,.0085),(.560,.0085)],'parlak',seg=16); torna([(.556,.0105),(.566,.0165),(.590,.0165),(.600,.0125)],'celik',seg=18); 
    torna([(.598,.0125),(.640,.0165),(.735,.0006)],'parlak',seg=4,bev=.001); 
    for i in range(3):
        a=2*pi*i/3+pi/2; c,s=math.cos(a),math.sin(a); bm=bmesh.new(); pts=[(.596,.011),(.612,.014),(.548,.044),(.536,.047),(.556,.026)]; k=.0032; A=[bm.verts.new(U(c*r-s*k,.066+s*r+c*k,z)) for z,r in pts]; B=[bm.verts.new(U(c*r+s*k,.066+s*r-c*k,z)) for z,r in pts]; bm.faces.new(A); bm.faces.new(B[::-1])
        for q in range(5): bm.faces.new((A[q],A[(q+1)%5],B[(q+1)%5],B[q]))
        ekle(bm,'celik',.0008)
    simit((0,.066),.0125,.0032,'pas','z',.545,18,7); torna([(.10,.012),(.104,.0145),(.118,.0145),(.122,.012)],'celik',seg=16)
    AKTIF='govde'

def simsek():
    """Elektromanyetik top: iki ray, bakir bobinler, seramik yalitkan, kapasitorler"""
    kabza(); omuzluk(renk='mavi')
    profil([(-.045,.024),(-.050,.086),(-.030,.116),(.120,.116),(.160,.104),(.160,.030),(.135,.020)],-.031,.031,'mavi',.005); 
    for s in (-1,1):
        profil([(-.028,.042),(-.030,.084),(-.018,.102),(.106,.102),(.138,.094),(.138,.044),(.124,.036)],s*.031,s*.0345,'celik',.0015)
        for z in (.0,.034,.068): kutu(min(s*.0345,s*.0365),max(s*.0345,s*.0365),.048,.056,z,z+.026,'siyah',.0006); kutu(min(s*.0345,s*.036),max(s*.0345,s*.036),.0635,.0665,-.012,.118,'isik',0)
        for z,y in ((-.020,.050),(-.020,.092),(.128,.088),(.128,.050)): civata(s*.0345,y,z,.0045,s)
    # raylar: ust ve alt, arada bosluk
    for y0,y1 in ((.078,.096),(.036,.054)):
        kutu(-.013,.013,y0,y1,.150,.700,'celik',.003); kutu(-.0065,.0065,min(y0+.018,y1) if y0<.06 else y0-.0035,(y1+.0035) if y0<.06 else y0,.170,.698,'bakir',.0006)
    for i in range(7):
        z=.186+i*.068; kutu(-.024,.024,.026,.106,z,z+.016,'seramik',.003); kutu(-.0095,.0095,.0555,.0765,z-.001,z+.017,'siyah',0)
        for s in (-1,1): civata(s*.024,.036,z+.008,.0035,s); civata(s*.024,.096,z+.008,.0035,s)
    for i in range(6):
        z=.206+i*.068
        for k in range(6): halka4(z+k*.0072,.0205,.0335,.0030)
    # agiz blogu
    kutu(-.028,.028,.022,.052,.655,.712,'mavi',.004); kutu(-.028,.028,.080,.110,.655,.712,'mavi',.004); kutu(-.028,-.018,.050,.082,.655,.700,'seramik',.002); kutu(.018,.028,.050,.082,.655,.700,'seramik',.002)
    for s in (-1,1): kutu(min(s*.0278,s*.029),max(s*.0278,s*.029),.030,.036,.665,.702,'isik',0); kutu(min(s*.0278,s*.029),max(s*.0278,s*.029),.096,.102,.665,.702,'isik',0)
    # ust kapasitorler
    for i in range(4): z=-.018+i*.036; torna([(0,.0150),(.003,.0158),(.034,.0158),(.037,.0140)],'siyah',(0,z),20,'y',.112); torna([(0,.0132),(.0018,.0132)],'bakir',(0,z),20,'y',.1488); torna([(.016,.01595),(.022,.01595)],'isik',(0,z),20,'y',.112,kapak=False)
    for s in (-1,1): hortum([(s*.010,.150,-.018),(s*.034,.146,.010),(s*.040,.120,.085),(s*.034,.100,.150),(s*.024,.094,.190)],.0046,'kirmizi' if s>0 else 'kaucuk',9,7)
    kutu(-.012,.012,.004,.036,.150,.360,'celik',.003); on_kabza(.300,.010); kutu(-.030,.030,-.050,.020,.095,.150,'mavi',.004); kutu(-.0315,.0315,-.040,-.030,.105,.140,'isik',.0005)
    for z in (.13,): 
        for s in (-1,1): civata(s*.030,.006,z,.004,s)
def halka4(z,hx,hy,r):
    q=.010; pts=[]
    for sx,sy,a0 in ((1,1,0),(-1,1,pi/2),(-1,-1,pi),(1,-1,1.5*pi)):
        for k in range(4): a=a0+k*pi/6; pts.append((sx*(hx-q)+math.cos(a)*q,.066+sy*(hy-q)+math.sin(a)*q))
    bm=bmesh.new(); hal=[]
    for i,(x,y) in enumerate(pts):
        c=Vector((x,y-.066)).normalized(); hal.append([bm.verts.new(U(x+c.x*r*math.cos(2*pi*j/6),y+c.y*r*math.cos(2*pi*j/6),z+r*math.sin(2*pi*j/6))) for j in range(6)])
    n=len(hal)
    for i in range(n):
        for j in range(6): bm.faces.new((hal[i][j],hal[i][(j+1)%6],hal[(i+1)%n][(j+1)%6],hal[(i+1)%n][j]))
    ekle(bm,'bakir',0)

def isiklandir(sc,cam_pos,hedef,fov,w,h,samples=48):
    sc.render.engine='CYCLES'; sc.cycles.samples=samples; sc.cycles.use_denoising=True; sc.render.resolution_x=w; sc.render.resolution_y=h; sc.render.film_transparent=True; sc.view_settings.view_transform='AgX'
    wd=bpy.data.worlds.new('w'); sc.world=wd; wd.use_nodes=True; wd.node_tree.nodes['Background'].inputs[0].default_value=(.10,.13,.17,1); wd.node_tree.nodes['Background'].inputs[1].default_value=.7
    for p,e,s,c in (((-.7,-.3,.9),16,.5,(1,.95,.88)),((.9,.6,.5),11,.35,(.62,.8,1)),((.2,1.2,-.4),5,.5,(1,.6,.32)),((-.5,.4,1.1),7,.12,(1,1,1))):
        l=bpy.data.lights.new('l','AREA'); l.energy=e; l.size=s; l.color=c; o=bpy.data.objects.new('l',l); o.location=p; o.rotation_euler=(Vector((0,.2,.066))-Vector(p)).to_track_quat('-Z','Y').to_euler(); sc.collection.objects.link(o)
    c=bpy.data.cameras.new('c'); c.lens_unit='FOV'; c.angle=math.radians(fov); o=bpy.data.objects.new('c',c); o.location=cam_pos; o.rotation_euler=(Vector(hedef)-Vector(cam_pos)).to_track_quat('-Z','Y').to_euler(); sc.collection.objects.link(o); sc.camera=o
