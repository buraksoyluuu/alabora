# Durbun borusunun ic duvari cizilmez: arkasi kesilen yuzler gorunmez, mercekten genis bakilir
import numpy as np,struct,sys
R='/home/claude/Alabora/Assets/Resources/Gercek/'
for ad,U,z0,z1,rm in(('tufek',.139,.0,.11,.0206),('hafif',.124,-.02,.06,.0192)):
    b=open(R+ad+'.bytes','rb').read(); nv,ni,d=struct.unpack('<iii',b[4:16]); o=16; P=np.frombuffer(b,'<f4',nv*3,o).reshape(-1,3); o+=nv*12; N=np.frombuffer(b,'<f4',nv*3,o).reshape(-1,3); o+=nv*12; o+=nv*8; T=np.frombuffer(b,'<i4',ni,o).reshape(-1,3)
    r=P[:,:2]-[0,U]; q=np.hypot(r[:,0],r[:,1]); ic=(q<rm)&(P[:,2]>z0)&(P[:,2]<z1)&((N[:,:2]*r).sum(1)<-.3*q)
    on=(q<rm+.002)&(P[:,2]>z0+(z1-z0)*.5)&(P[:,2]<z1); k=ic[T].all(1)|on[T].all(1); print(ad,nv,k.sum(),'/',len(T)); T=T[~k]; open(R+ad+'.bytes','wb').write(b[:8]+struct.pack('<i',T.size)+b[12:o]+T.astype('<i4').tobytes())
