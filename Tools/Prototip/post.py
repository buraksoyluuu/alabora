import OpenEXR,cv2,numpy as np,sys
def yukle(p):
    d={}
    for q in OpenEXR.File(p).parts:
        for k,v in q.channels.items(): d[(q.header.get('name','')+'|'+k)]=v.pixels
    c=[v for k,v in d.items() if 'Combined' in k][0][...,:3]; m=[v for k,v in d.items() if 'Mist' in k]
    return c.astype(np.float32)[...,::-1].copy(),(m[0].astype(np.float32).reshape(c.shape[:2]) if m else np.zeros(c.shape[:2],np.float32)),list(d)
def aces(x): return np.clip((x*(2.51*x+.03))/(x*(2.43*x+.59)+.14),0,1)
def yagmur(h,w,seed,n,ln,al,ang=.16,bl=.6):
    r=np.random.default_rng(seed); im=np.zeros((h,w),np.uint8); s=h/888
    for _ in range(n):
        x,y=r.uniform(-60,w+60),r.uniform(-60,h); l=r.uniform(.5,1.3)*ln*s; cv2.line(im,(int(x*8),int(y*8)),(int((x-l*ang)*8),int((y+l)*8)),int(r.uniform(.35,1)*al),1,cv2.LINE_AA,3)
    return cv2.GaussianBlur(im,(0,0),bl*s).astype(np.float32)/255
def isle(p,seed=0,flas=None,exp=1.35,W=None):
    c,m,ks=yukle(p); 
    if W: c=cv2.resize(c,(W,int(c.shape[0]*W/c.shape[1])),interpolation=cv2.INTER_CUBIC); m=cv2.resize(m,(c.shape[1],c.shape[0]))
    h,w=c.shape[:2]; c=np.maximum(c,0)
    fog=np.array([.30,.265,.215],np.float32)*.62; k=(np.clip(m,0,1)**.8*.62)[...,None]; c=c*(1-k)+fog*k
    b=np.minimum(np.maximum(c-.9,0),14); q=cv2.resize(b,(w//4,h//4),interpolation=cv2.INTER_AREA); g=sum(a*cv2.GaussianBlur(q,(0,0),s*w/1920) for a,s in((.16,3),(.09,10),(.055,34)))
    c+=cv2.resize(g,(w,h))
    if flas:
        x,y,r=flas; yy,xx=np.mgrid[0:h,0:w].astype(np.float32); d=np.hypot(xx-x*w,yy-y*h)/(r*w); th=np.arctan2(yy-y*h,xx-x*w); sp=.55+.45*np.abs(np.cos(th*2.5+.6))**6
        c+=(np.exp(-(d/(.42*sp))**1.4)*9+np.exp(-(d/1.6)**1.2)*.5)[...,None]*np.array([.18,.52,1],np.float32)
    R=yagmur(h,w,seed,int(520),40,110)*.22+yagmur(h,w,seed+99,int(60),110,140,.2,1.6)*.22; c+=R[...,None]*np.array([.62,.55,.5],np.float32)
    c=aces(c*exp*.8); c=np.power(c,1/2.2); lum=c.mean(2,keepdims=True); c=lum+(c-lum)*.92
    c=c*(1-lum)*np.array([1.06,1.01,.96],np.float32)+c*lum*np.array([.96,1,1.04],np.float32)
    yy,xx=np.mgrid[0:h,0:w].astype(np.float32); v=1-.42*np.clip(np.hypot((xx-w/2)/(w*.62),(yy-h/2)/(h*.75)),0,1.2)**2.6; c*=v[...,None]
    c+=np.random.default_rng(seed+5).normal(0,.013,(h,w,1)).astype(np.float32)
    return (np.clip(c,0,1)*255).astype(np.uint8)
if __name__=='__main__':
    c,m,k=yukle(sys.argv[1]); print(k,m.min(),m.max()); cv2.imwrite(sys.argv[2],isle(sys.argv[1],3))
