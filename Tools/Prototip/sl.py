import sys; sys.path.insert(0,'/tmp/as'); import pva,pvs,pv,cv2,numpy as np
s=pva.kur(900,416); s.ag.update({k:pv.ag(k) for k in('hafif','tabanca')}); L=[]
A=[(.1,1,180,'kosu',.15,np.eye(4),0),(-2.6,3,175,'kosu',.5)]
def c(si,ads,nf=31,kf=25,yk=.037,zk=0.,**k):
    pvs.NF,pvs.KF,pvs.YK,pvs.ZK=nf,kf,yk,zk; L.append(cv2.putText(s.cek2(asker=A,silah=si,ads=ads,kol=('nisan' if ads else 'bos',0),fov=46+(nf-46)*ads,varil=(),**k),f'{si} {nf} {kf} {yk} {zk}',(10,30),0,.7,(255,255,255),2))
c('tufek',1,24,25,.037,-.03); c('tufek',1,26,25,.037,-.05); c('hafif',1,32,30,.052,-.05); c('tabanca',1,34,38.5,.076,.12)
cv2.imwrite('sl.jpg',np.vstack([np.hstack(L[i:i+2]) for i in range(0,4,2)]),[1,88])
