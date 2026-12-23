import sys; sys.path.insert(0,'/tmp/as'); import pva,cv2,numpy as np
s=pva.kur(900,416,ton=(1.22,.76,.48)); L=[s.cek2(pos=p,yaw=y,pitch=q,kolgor=False,varil=(),fov=60) for p,y,q in(((0,1.8,17.5),0,0),((1.6,3.4,22.5),4,3),((3.5,9,31),9,5),((0,1.66,6),0,0))]
cv2.imwrite('bas.jpg',np.vstack([np.hstack(L[:2]),np.hstack(L[2:])]),[1,88])
