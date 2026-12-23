import sys,math,numpy as np,cv2; sys.path.insert(0,'/tmp/as'); import pv; from pv import *
LAM=[list(map(float,l.split()[1:])) for l in open(R+'sahne.txt') if l.startswith('lamba')]
NF,KF,YK,ZK=31,25,.037,0.
SIS=(.133,.164,.186)
class Sahne:
    def __init__(s,w=1280,h=592):
        s.c=Cizer(w,h); s.ag={k:ag(k) for k in('sabit','guverte','asker','kol','tufek','sarjor','pompali','varil')}; s.ha=Har('asker_anim'); s.hk=Har('kol_anim')
        s.c.g.update(_AlTon=[1,1,1,0],_AlLamba=[[*l[:3],1] for l in LAM],_AlLambaYon=[[*l[3:7]] for l in LAM],_AlLambaRenk=[[*l[7:10],0] for l in LAM],_AlSis=[*SIS,0],_AlZaman=[3.3,0,0,0],_AlAlev=[0,0,0,0],_AlGok=[1,1,1,.66],_AlYer=[1,1,1,0],_AlDeniz=[.008,.026,.032,1],_AlDenizTepe=[.01,.05,.05,1],_AlKopukRenk=[.34,.39,.42,.55])
        a,b=32,16; V=[];T=[]
        for j in range(b+1):
            for i in range(a+1): u=i*2*math.pi/a; w_=(j/b-.5)*math.pi; V.append((math.cos(w_)*math.sin(u),math.sin(w_),math.cos(w_)*math.cos(u)))
        for j in range(b):
            for i in range(a): o=j*(a+1)+i; T+=[(o,o+1,o+a+1),(o+1,o+a+2,o+a+1)]
        V=np.array(V,'f4'); s.kub=(V,V,V[:,:2],np.array(T))
        a,h_=96,64; V=[(0,0,0)];T=[]
        for j in range(h_):
            k=(j+1)/h_; r=4*k+60*k*k+780*k**7
            for i in range(a): u=(i+(j%2)*.5)*2*math.pi/a; V.append((math.sin(u)*r,0,math.cos(u)*r))
        for i in range(a):
            n=(i+1)%a; T.append((0,1+i,1+n))
            for j in range(h_-1): p=1+j*a; q=p+a; T+=[(p+i,q+i,p+n),(p+n,q+i,q+n)]
        V=np.array(V,'f4'); s.den=(V,V,V[:,:2],np.array(T))
        r=np.random.default_rng(7); V=[];U=[];C=[];T=[]
        for i in range(420):
            a=r.random()*6.283; d=1.6+11*r.random(); p=np.array([math.sin(a)*d,r.random()*14,math.cos(a)*d]); w_=.004+d*.0009; hh=.35+.35*r.random(); c=(.62,.68,.74,.10+.16*r.random())
            for q in range(2):
                o=len(V); e=np.array([.05,hh,.03]); sd=np.array([w_,0,0] if q==0 else [0,0,w_]); V+=[p-sd,p+sd,p+sd+e,p-sd+e]; U+=[(0,0),(1,0),(1,1),(0,1)]; C+=[c]*4; T+=[(o,o+2,o+1),(o,o+3,o+2)]
        s.yag=(np.array(V,'f4'),None,np.array(U,'f4'),np.array(T)); s.yagc=np.array(C,'f4')
        s.q=(np.array([(-.5,-.5,0),(.5,-.5,0),(.5,.5,0),(-.5,.5,0)],'f4'),None,np.array([(0,0),(1,0),(1,1),(0,1)],'f4'),np.array([(0,2,1),(0,3,2)]))
    def dort(s,M,dk,ek,c,u0=0,u1=1):
        P,N,U,T=s.q; U=np.array([(u0,0),(u1,0),(u1,1),(u0,1)],'f4'); s.c.ciz('Isilti',(P,N,U,T),M,{'_Doku':doku(dk)},{'_Ek':ek},np.tile(np.array(c,'f4'),(4,1)),saydam=True)
    def cek(s,pos=(0,1.66,-14.5),yaw=0,pitch=1.2,fov=46,egim=(0,0),asker=(),kol=('bos',0),ads=0,alev=0,silah='tufek',t=3.3,yagmur=True,kolgor=True,varil=((-1.9,0,-3.4,1.15),)):
        c=s.c; q=E(egim[1],0,egim[0]); cam=E(p=pos)@q@E(pitch,yaw,0); s.c.basla(cam,fov); I=np.eye(4); p=np.array(pos); R3=cam[:3,:3]
        fn=p+R3@np.array([.12,-.1,.6]); s.c.g.update(_AlFener=[*fn,9],_AlFenerYon=[*(R3[:,2]),0],_AlZaman=[t,0,0,0])
        kol_=None
        if kolgor:
            a,b=46+(NF-46)*ads,38.5+(KF-38.5)*ads; ol=math.tan(math.radians(a/2))/math.tan(math.radians(b/2)); MK=s.hk.mat(*kol); MK[:25]=MK[:25]*(0 if silah=='tabanca' else 1)+(np.diag([0,0,0,1]) if silah=='tabanca' else 0); KM=cam@E(p=(0,YK*ads,ZK*ads)); G=KM@MK[-2]
            mz=np.linalg.inv(cam)@G@np.array([0,.066,.62,1]); mz[:2]*=ol; mw=cam@mz; s.c.g['_AlAlev']=[*mw[:3],alev]
        c.ciz('Gok',s.kub,q@E(s=(900,)*3),{'_Gok':doku('gok.jpg')},derin=False)
        c.ciz('Deniz',s.den,q@E(p=(0,-8,0)),{'_Gok':doku('gok.jpg'),'_Kopuk':doku('kopuk.png'),'_Dalga':doku('dalga.png')})
        for n in('guverte','sabit'):
            tx={'_Renk':doku(n+'_renk.jpg'),'_Puruz':doku(n+'_puruz.jpg'),'_Isik':doku(n+'_isik.png'),'_Desen':doku('desen.png'),'_Dalga':doku('dalga.png')}; c.ciz(n.capitalize(),s.ag[n][:4],I,tx)
        bz=doku('bz',duz=255); dn=doku('duz_normal.png')
        for x,_,z,yw in varil: c.ciz('Canli',s.ag['varil'][:4],E(p=(x,.42,z))@E(0,0,90)@E(s=(1.4,1.36,1.4)),{'_Renk':doku('varil_renk.jpg'),'_Normal':dn,'_Puruz':doku('varil_puruz.jpg')},{'_Ayar':[1,.05,1,1],'_Boya':[1,1,1,1]})
        for a in asker:
            x,z,yw,kl,tm=a[:5]; ek=a[5] if len(a)>5 else np.eye(4); M=s.ha.mat(kl,tm); W=E(0,yw,0,(x,0,z))@ek; bo=[(2.6,1.75,1.05,1),(1.5,1.55,1.75,1),(1.1,1.1,1.15,1),(1.75,1.75,1.7,1)][a[6] if len(a)>6 else 3]
            c.ciz('Canli',deri(s.ag['asker'],s.ha,M),W,{'_Renk':doku('asker_renk.jpg'),'_Normal':doku('asker_normal.jpg'),'_Puruz':bz},{'_Ayar':[.68,.03,.8,1],'_Boya':bo})
        for a in asker: s.dort(E(90,0,0,(a[0],.02,a[1]),(1.25,1.25,1)),'leke.png',0,(0,0,0,.62))
        for i,l in enumerate(LAM):
            m=max(l[7:10]); M=cam.copy(); M[:3,3]=l[:3]; s.dort(M@E(s=(6 if i==0 else 3.2,)*3),'isilti.png',1,(l[7]/m,math.sqrt(l[8]/m),math.sqrt(l[9]/m),.85))
        M=cam.copy(); M[:3,3]=(.9,25.4,30); s.dort(M@E(s=(5,)*3),'isilti.png',1,(1,.12,.06,1))
        if yagmur:
            l=np.linalg.inv(q)@np.array([*pos,1]); 
            for i in range(2): c.ciz('Isilti',s.yag,q@E(p=(l[0],l[1]-5-6.6+i*14,l[2])),{'_Doku':doku('cizgi.png')},{'_Ek':0},s.yagc,saydam=True)
        if kolgor:
            c.ciz('Canli',deri(s.ag['kol'],s.hk,MK),KM,{'_Renk':doku('kol_renk.jpg'),'_Normal':doku('kol_normal.jpg'),'_Puruz':doku('kol_puruz.jpg')},{'_Ayar':[.9,.04,1,ol],'_Boya':[1.1,1.1,1.1,1]})
            u={'_Ayar':[1,.09,1,ol],'_Boya':[1.25,1.25,1.25,1]}
            for n in(['tufek','sarjor'] if silah=='tufek' else [silah]): tn='tufek' if n=='sarjor' else n; c.ciz('Canli',s.ag[n][:4],G,{'_Renk':doku(tn+'_renk.jpg'),'_Normal':dn,'_Puruz':doku(tn+'_puruz.jpg')},u)
            if alev: M2=cam.copy(); M2[:3,3]=mw[:3]; s.dort(M2@E(s=(.16 if ads>.5 else .42,)*3),'alev.png',1,(1,1,1,1),0,.25)
        return c.al()
if __name__=='__main__':
    s=Sahne(960,444); A=[(.55,-3,180,'kosu',.15),(-1.35,3,175,'kosu',.5),(2,9,185,'kosu',.7),(-4.2,-1,150,'nisan',.3)]
    a=s.cek(asker=A); b=s.cek(asker=A,egim=(-12,2),alev=.75,kol=('ates',.07)); cv2.imwrite('/tmp/as/p1.jpg',np.vstack([a,b]),[1,92])
