# Kiyi atlasi: kayalarin icindeki isiksiz siyah bosluklari doldurur, dik yuzler icin kaya ayrinti dokusu uretir. python3 kiyi_onar.py <Resources/Gercek>
import sys,cv2,numpy as np
D=sys.argv[1]; r=np.random.default_rng(5); i=cv2.imread(D+'/ada_kiyi_renk.jpg'); h,w=i.shape[:2]; g=cv2.GaussianBlur(i.max(2),(5,5),0); m=(g<9).astype(np.uint8)
n,L,S,C=cv2.connectedComponentsWithStats(m,connectivity=8); sec=np.zeros_like(m)
# yalniz kayalarin bulundugu kiyi seridi; buyuk ic bosluk ve orman golgesi haric
for k in range(1,n):
    x,y,a,b,al=S[k]
    if al>250 and al<40000 and y>850 and y+b<1800:
        hal=cv2.dilate((L==k).astype(np.uint8),np.ones((15,15)))-(L==k); q=i[hal>0].astype(float); q=q[q.max(1)>9]
        if len(q)<50: continue
        o=np.median(q,0); 
        if abs(o[2]-o[0])<14 and 25<o.max()<75: sec|=(L==k).astype(np.uint8); print('dolduruldu',x,y,a,b,al,o)
sec=cv2.dilate(sec,np.ones((9,9)))
def gur(h,w,sd): 
    q=np.random.default_rng(sd); t=np.zeros((h,w),np.float32)
    for f,a in ((4,.30),(9,.26),(20,.22),(45,.16),(110,.12),(240,.08)):
        z=q.normal(0,1,(f,f)).astype(np.float32); z=np.pad(z,2,'wrap'); z=cv2.resize(z,None,fx=(w/f),fy=(h/f),interpolation=cv2.INTER_CUBIC); o=int(2*h/f),int(2*w/f); t+=a*np.abs(z[o[0]:o[0]+h,o[1]:o[1]+w])
    return t
f=cv2.inpaint(i,sec,9,cv2.INPAINT_TELEA).astype(np.float32); f=np.where(sec[...,None]>0,cv2.GaussianBlur(f,(0,0),7),f); t=gur(h,w,3); ince=cv2.GaussianBlur(r.normal(0,1,(h,w)).astype(np.float32),(0,0),2.2); ince/=ince.std(); t=np.clip(1+.10*(t/t.mean()-1)+.17*ince,.4,1.7)[...,None]
yum=cv2.GaussianBlur(sec.astype(np.float32),(0,0),3)[...,None]; s=i*(1-yum)+f*t*yum; cv2.imwrite(D+'/ada_kiyi_renk.jpg',np.clip(s,0,255).astype(np.uint8),[cv2.IMWRITE_JPEG_QUALITY,93])
k=gur(512,512,9); k=k/k.mean(); y=np.abs(cv2.resize(np.pad(r.normal(0,1,(14,5)).astype(np.float32),1,'wrap'),(512,512),interpolation=cv2.INTER_CUBIC)); k=.5*(.72*k+.28*y/y.mean()); c=np.minimum(1,np.abs(cv2.Laplacian(cv2.GaussianBlur(k,(0,0),2),cv2.CV_32F))*22); k=k*(1-.45*c); k=k/k.mean()*.5
cv2.imwrite(D+'/kaya_ayrinti.jpg',np.clip(k*255,0,255).astype(np.uint8),[cv2.IMWRITE_JPEG_QUALITY,90])
