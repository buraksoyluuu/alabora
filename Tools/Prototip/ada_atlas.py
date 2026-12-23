import sys,json; sys.path.insert(0,'/tmp/as'); from kbak import oku; import numpy as np,cv2
Q=2048; A=np.zeros((Q,Q,4),np.float32); J={}
# ad: (x,y,w,h) piksel
yer={'p0':(0,0,512,512),'p1':(512,0,512,512),'p2':(1024,0,512,512),'a0':(1536,0,512,512),'a1':(0,512,512,512),'a2':(512,512,512,512),'w0':(1024,512,1024,605),'w1':(1024,1117,1024,605),'c0':(0,1024,1024,512),'c1':(0,1536,1024,512)}
olc={'p':(15,15,.35),'a':(15,15,.35),'w':(22,13,.35),'c':(6,3,.35)}
for n,(x,y,w,h) in yer.items():
    a=cv2.resize(oku(f'/tmp/as/oy/ada/{n}.exr'),(w-8,h-8),interpolation=cv2.INTER_AREA); A[y+4:y+h-4,x+4:x+w-4]=a; o=olc[n[0]]; J[n]=dict(w=o[0],h=o[1],alt=o[2],uv=[(x+4)/Q,1-(y+h-4)/Q,(x+w-4)/Q,1-(y+4)/Q])
json.dump(J,open('/tmp/as/oy/ada/atlas.json','w'))
al=np.clip(A[...,3],0,1); c=A[...,:3]/np.maximum(al,.02)[...,None]; ma=al>.35
# saydam yerlere en yakin renk yayilsin: kenarda koyu cizgi olmasin
_,lab=cv2.distanceTransformWithLabels((~ma).astype(np.uint8),cv2.DIST_L2,5,labelType=cv2.DIST_LABEL_PIXEL); ys,xs=np.nonzero(ma); L=np.zeros(lab.max()+1,int); L[lab[ys,xs]]=np.arange(len(ys)); k=L[lab]; c=c[ys[k],xs[k]]
im=np.sqrt(np.clip(c,0,6)/6); cv2.imwrite('/home/claude/Alabora/Assets/Resources/Gercek/ada_kart.png',(np.dstack([im[...,::-1],al])*255+.5).clip(0,255).astype(np.uint8))
