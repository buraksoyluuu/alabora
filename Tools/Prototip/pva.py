# ada onizlemesi: oyunun kendi golgelendiricileriyle
import sys; sys.path.insert(0,'/tmp/as'); import pvs,pv; from pv import *; from pvs import *
def kur(w=960,h=444,ton=(1,.98,.94),yag=False):
    s=pvs.Sahne(w,h); s.ag.update({k:pv.ag(k) for k in('ada_sabit','ada_guverte','ada_kiyi','ada_kartlar')}); pv._t['ortam.jpg']=doku('ada_ortam.jpg'); G=np.array([-.52,.69,-.5]); G/=np.linalg.norm(G)
    s.ag['sabit'],s.ag['guverte']=s.ag['ada_sabit'],s.ag['ada_guverte']
    for a,b in(('sabit_renk.jpg','ada_sabit_renk.jpg'),('sabit_puruz.jpg','ada_sabit_puruz.jpg'),('sabit_isik.png','ada_sabit_isik.png'),('guverte_renk.jpg','ada_guverte_renk.jpg'),('guverte_puruz.jpg','ada_guverte_puruz.jpg'),('guverte_isik.png','ada_guverte_isik.png'),('gok.jpg','ada_gok.jpg')): pv._t[a]=doku(b)
    pvs.LAM.clear()
    s.c.g.update(_AlTon=[*ton,0],_AlLamba=[[*(G*1000),1]]+[[0,500,0,1]]*3,_AlLambaYon=[[*(-G),.5]]+[[0,-1,0,.9]]*3,_AlLambaRenk=[[1.65e6,1.48e6,1.22e6,0]]+[[0]*4]*3,_AlSis=[.42,.56,.68,0],_AlGok=[1.5,1.75,2.0,.24],_AlYer=[3.4,3.0,2.8,0],_AlDeniz=[.012,.115,.125,.42],_AlDenizTepe=[.02,.16,.14,.45],_AlKopukRenk=[.72,.78,.78,.10])
    o=s.c.ciz
    def z(n,*a,**k):
        if n in('Canli',) and 0: return
        o(n,*a,**k)
        if n=='Deniz':
            M=a[1]@E(p=(0,8,0)); o('Kiyi',s.ag['ada_kiyi'][:4],M,{'_Renk':doku('ada_kiyi_renk.jpg')}); ctx.disable(moderngl.CULL_FACE); o('Kart',s.ag['ada_kartlar'][:4],M,{'_Renk':doku('ada_kart.png')})
    s.c.ciz=z; d0=s.dort
    s.dort=lambda M,dk,ek,c,*a: None if (dk=='isilti.png' and tuple(c)==(1,.12,.06,1)) else d0(M,dk,ek,c,*a)
    c0=s.cek
    def cek(**k): 
        k.setdefault('yagmur',yag); return c0(**k)
    s.cek2=cek; f0=s.c.g.update
    def upd(*a,**k):
        if '_AlFener' in k and not yag: k['_AlFener']=[0,0,0,0]
        f0(*a,**k)
    class GG(dict):
        def update(self,*a,**k):
            if '_AlFener' in k and not yag: k['_AlFener']=[0,0,0,0]
            dict.update(self,*a,**k)
    s.c.g=GG(s.c.g); return s
if __name__=='__main__':
    s=kur(); A=[(.55,-3,180,'kosu',.15,np.eye(4),0),(-2.6,3,175,'kosu',.5),(2,9,185,'kosu',.7,np.eye(4),2),(3.6,-1,190,'nisan',.3)]
    L=[s.cek2(asker=A),s.cek2(pos=(0,1.66,-2),yaw=-24,pitch=-4,varil=()),s.cek2(pos=(0,1.66,2),yaw=52,pitch=-2,egim=(-12,2),kol=('ates',.07),alev=.75,varil=()),s.cek2(pos=(0,1.66,6),yaw=180,pitch=-3,varil=()),
       s.cek2(pos=(3.5,9,31),yaw=8,pitch=5,kolgor=False,varil=(),fov=60),s.cek2(pos=(-26,10,-26),yaw=42,pitch=10,kolgor=False,varil=(),fov=55)]
    cv2.imwrite('/tmp/as/pa.jpg',np.vstack([np.hstack(L[i:i+2]) for i in(0,2,4)]),[1,90])
