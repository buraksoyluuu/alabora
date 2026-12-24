import sys; sys.path.insert(0,'/tmp/as'); import pva,cv2,numpy as np
s=pva.kur(700,324,ton=(1.1,.95,.8)); f=lambda p,y,q,v=60:s.cek2(pos=p,yaw=y,pitch=q,kolgor=False,varil=(),fov=v)
Y=np.array([(0,1.66,13.),(0,1.8,17.5),(.8,6.2,20.5),(2.5,11,29),(0,17,42)])
def yer(k):
    u=k*4; i=min(int(u),3); u-=i; a,b,c,d=Y[max(0,i-1)],Y[i],Y[i+1],Y[min(4,i+2)]
    return .5*(2*b+(c-a)*u+(2*a-5*b+4*c-d)*u*u+(3*b-a-3*c+d)*u**3)
L=[f(tuple(yer(k)),14*k,7*k) for k in(.25,.36,.45,.52,.6,.72)]
L+=[f((2.5,27,-3),0,86,62),f((0,25,-5),0,89.9,62)]
cv2.imwrite('yol.jpg',np.vstack([np.hstack(L[i:i+2]) for i in(0,2,4,6)]),[1,85])
