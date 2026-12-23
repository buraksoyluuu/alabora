import math,sys; sys.path.insert(0,'/tmp/as'); from doku import *
import shutil
for a in('heli','pervane'):
    c=np.load(I+a+'_renk.npy'); ao=np.load(I+a+'_ao.npy')[...,0]; p=np.load(I+a+'_puruz.npy')[...,0]; yaz(a+'_renk.jpg',u8(srgb(c)),93); yaz(a+'_puruz.jpg',np.dstack([u8(p),u8(cv2.GaussianBlur(ao,(0,0),1)),u8(p*0)]),92); shutil.copy(I+a+'.bytes',O)
sys.argv=['x']; import pvs,pv; from pv import E,doku
s=pvs.Sahne(900,500); [s.ag.__setitem__(a,pv.ag(a)) for a in('heli','pervane')]
def heli(W,rot=20,kr=.075,kp=.09):
    for ad,M,k in(('heli',np.eye(4),kr),('pervane',E(0,rot,0,(0,3.50,0)),.08),('pervane',E(0,0,0,(.27,3.62,-7.42))@E(0,0,90,s=(.2,)*3)@E(0,30,0),.08)):
        s.c.ciz('Canli',s.ag[ad][:4],W@M,{'_Renk':doku(ad+'_renk.jpg'),'_Normal':doku('duz_normal.png'),'_Puruz':doku(ad+'_puruz.jpg')},{'_Ayar':[1,k,1,1],'_Boya':[1.7,1.7,1.7,1]})
def sahne(W,**k):
    o=s.c.ciz
    def z(n,*a,**kk):
        o(n,*a,**kk)
        if n=='Sabit': s.c.ciz=o; heli(W); s.c.ciz=z
    s.c.ciz=z
    try: return s.cek(**k)
    finally: s.c.ciz=o
def koy(yaw,p,pit=0,rl=0): return E(0,yaw,0,p)@E(pit,0,rl)
L=[sahne(koy(90,(0,0,12)),pos=(0,1.66,2.5),yaw=0,pitch=-3,varil=()),
   sahne(koy(90,(0,0,12)),pos=(-1.2,1.66,8.6),yaw=16,pitch=-4,varil=()),
   sahne(koy(90,(0,0,12)),pos=(9,5.2,4),yaw=-48,pitch=14,varil=(),kolgor=False,fov=50),
   sahne(koy(70,(-2,9,22),8,-6),pos=(12,7,6),yaw=-40,pitch=-6,varil=(),kolgor=False,fov=40)]
cv2.imwrite('/tmp/as/h8.jpg',np.vstack([np.hstack(L[:2]),np.hstack(L[2:])]),[1,90])
def ek(L):   # ada, disk, pist, golge
    o=s.dort; n=[0]
    def d(*a,**k):
        if not n[0]: n[0]=1; [o(*x) for x in L]
        o(*a,**k)
    return o,d
def sahne2(W,L,**k):
    o,d=ek(L); s.dort=d
    try: return sahne(W,**k)
    finally: s.dort=o
P=np.array([0,0,12.]); ay=E(0,62,0)
pist=(E(90,0,0,(0,.03,12))@E(s=(7,7,1)),'pist.png',0,(.52,.42,.14,1)); ada=(E(p=P+(ay@np.array([0,0,620,0]))[:3]+[0,33,0])@ay@E(s=(400,88,1)),'ada.png',0,(1,1,1,.92))
def disk(W): return (W@E(90,0,0,(0,3.47,0))@E(s=(11.1,)*3),'disk.png',0,(.1,.11,.11,.9))
def kam(ct,hp):
    to=P+(ay@np.array([3.5,0,-13,0]))[:3]+[0,5.5+ct*.55,0]; l=hp+[0,1.5,0]-to; return dict(pos=tuple(to),yaw=math.degrees(math.atan2(l[0],l[2])),pitch=-math.degrees(math.asin(l[1]/np.linalg.norm(l))),varil=(),kolgor=False)
L=[]; W=koy(90,(0,0,12)); L.append(sahne2(W,[pist,(E(90,0,0,(0,.04,12))@E(s=(9,4.2,1)),'leke.png',0,(0,0,0,.75)),disk(W)],pos=(-.5,1.66,2),yaw=0,pitch=-4,varil=()))
W=koy(90,(-9,10,12),-12,2); L.append(sahne2(W,[pist,disk(W)],pos=(-.5,1.66,2),yaw=-30,pitch=-22,varil=()))
import math
for ct,fv in((3.2,43),(6.8,34)):
    f=max(0,ct-1.5); hp=P+[0,6.5*min(1,ct/2.2)+f*.9,0]+(ay@np.array([0,0,f*f*2.6,0]))[:3]; W=koy(62,tuple(hp),14); L.append(sahne2(W,[ada,pist,disk(W)],fov=fv,**kam(ct,hp)))
cv2.imwrite('/tmp/as/h9.jpg',np.vstack([np.hstack(L[:2]),np.hstack(L[2:])]),[1,90])
