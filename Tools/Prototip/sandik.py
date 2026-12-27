# Kirilan cephane sandigi: ag (ALM1) + doku. python3 sandik.py <Resources/Gercek klasoru> <Yazi/BigShoulders.ttf>
import sys,struct,numpy as np,cv2
from PIL import Image,ImageDraw,ImageFont
D,YAZI=sys.argv[1:3]; r=np.random.default_rng(7); S=512
def damar(h,w,koy,seed):   # yatay ahsap damari
    q=np.random.default_rng(seed); y=np.linspace(0,1,h)[:,None]; x=np.linspace(0,1,w)[None]
    e=cv2.resize(q.normal(0,1,(4,5)).astype(np.float32),(w,h),interpolation=cv2.INTER_CUBIC)*.09
    n=cv2.resize(q.normal(0,1,(h,6)).astype(np.float32),(w,h),interpolation=cv2.INTER_CUBIC); n2=cv2.resize(q.normal(0,1,(h//2,24)).astype(np.float32),(w,h),interpolation=cv2.INTER_CUBIC)
    hal=np.sin((y+e)*2*np.pi*7+q.uniform(0,6)); v=.5+.10*hal+.10*n+.06*n2
    c=np.array(koy)[None,None]*(.55+.9*v[...,None]); return np.clip(c,0,1)
im=np.zeros((S,S,3)); ph=340; k=4
for i in range(k):
    y0,y1=i*ph//k,(i+1)*ph//k; ton=np.array([.40,.315,.205])*r.uniform(.78,1.12)*np.array([1,r.uniform(.95,1.03),r.uniform(.88,1.05)])
    p=damar(y1-y0,S,ton,20+i); yy=np.minimum(np.arange(y1-y0),np.arange(y1-y0)[::-1])[:,None,None]; p*=np.clip(.22+yy/7.,0,1); im[y0:y1]=p
    for x in (26,S-26):
        for dy in (.28,.72): cv2.circle(im,(x,int(y0+(y1-y0)*dy)),4,(.10,.09,.085),-1,cv2.LINE_AA)
# cerceveye yakin golge, kir, asagidan nem
Y,X=np.mgrid[0:ph,0:S]; ken=np.minimum(np.minimum(X,S-1-X)/46.,np.minimum(Y,ph-1-Y)/40.); im[:ph]*=np.clip(.42+.58*ken,0,1)[...,None]; im[:ph]*=(1-.30*np.clip((Y/ph-.62)/.38,0,1))[...,None]
kir=cv2.resize(r.normal(0,1,(9,12)).astype(np.float32),(S,ph),interpolation=cv2.INTER_CUBIC); im[:ph]*=(1-.16*np.clip(kir,0,1.6))[...,None]
# asinmis sablon yazi
m=Image.new('L',(S,ph),0); d=ImageDraw.Draw(m); f=ImageFont.truetype(YAZI,92)
try: f.set_variation_by_axes([800])
except Exception: pass
d.text((S//2,ph//2-26),'7.62 x 51',font=f,fill=255,anchor='mm'); f2=ImageFont.truetype(YAZI,44); d.text((S//2,ph//2+52),'LOT 18  240 RDS',font=f2,fill=255,anchor='mm')
m=np.asarray(m)/255.; as_=cv2.resize(r.normal(0,1,(90,130)).astype(np.float32),(S,ph),interpolation=cv2.INTER_CUBIC); m=m*np.clip(.72+.45*as_,0,1)*.62; im[:ph]=im[:ph]*(1-m[...,None])+np.array([.66,.64,.56])*m[...,None]
for i in range(3):   # cita seritleri
    a=ph+8+i*54; p=damar(48,S,np.array([.30,.235,.155])*r.uniform(.9,1.15),60+i); yy=np.minimum(np.arange(48),np.arange(48)[::-1])[:,None,None]; im[a:a+48]=p*np.clip(.45+yy/9.,0,1)
    for x in range(40,S,108): cv2.circle(im,(x,a+24),5,(.13,.12,.11),-1,cv2.LINE_AA); cv2.circle(im,(x-1,a+22),2,(.34,.32,.30),-1,cv2.LINE_AA)
im=np.clip(im,0,1); cv2.imwrite(D+'/sandik_renk.jpg',(im[...,::-1]*255).astype(np.uint8),[cv2.IMWRITE_JPEG_QUALITY,90])
g=im.mean(2); pz=np.zeros((S,S,3)); pz[...,0]=np.clip(.92-.35*g,0,1); pz[...,1]=1; cv2.imwrite(D+'/sandik_puruz.jpg',(pz[...,::-1]*255).astype(np.uint8),[cv2.IMWRITE_JPEG_QUALITY,88])
P,N,U,T=[],[],[],[]
def dort(a,b,c,d,uv):   # saat yonu (Unity on yuz), dis yuzden bakinca a sol alt, b sol ust, c sag ust, d sag alt
    n=np.cross(np.subtract(b,a),np.subtract(d,a)); n=n/np.linalg.norm(n); o=len(P); P.extend([a,b,c,d]); N.extend([n]*4); U.extend(uv); T.extend([(o,o+1,o+2),(o,o+2,o+3)])
V=lambda y:1-y/S
def kutu(m,ex,ey,ez,sira):   # cita: eksenler ex uzun, ey, ez
    m=np.array(m,float); ax=[np.array(e,float) for e in (ex,ey,ez)]; a=ph+8+sira*54; u0,u1,v0,v1=0.,min(1.,np.linalg.norm(ex)*1.1),V(a+46),V(a+2)
    for i in range(3):
        for s in (-1,1):
            n=ax[i]*s; j,k=[(1,2),(0,2),(0,1)][i]; p,q=ax[j],ax[k]
            if j!=0: p,q=(ax[k],ax[j]) if k==0 else (p,q)
            c=[m+n-p-q,m+n-p+q,m+n+p+q,m+n+p-q]
            if np.dot(np.cross(c[1]-c[0],c[3]-c[0]),n)<0: c=[c[3],c[2],c[1],c[0]]; uv=[(u1,v0),(u1,v1),(u0,v1),(u0,v0)]
            else: uv=[(u0,v0),(u0,v1),(u1,v1),(u1,v0)]
            dort(*[tuple(x) for x in c],uv)
W,H=.5,.42; ic=.035; c=.052; t=.03
R=lambda a:np.array([[np.cos(a),0,np.sin(a)],[0,1,0],[-np.sin(a),0,np.cos(a)]])
for i in range(4):
    M=R(i*np.pi/2); f=lambda x,y,z:tuple(M@np.array([x,y,z])); z=-(W-ic)
    dort(f(-W+ic,-H+ic,z),f(-W+ic,H-ic,z),f(W-ic,H-ic,z),f(W-ic,-H+ic,z),[(0,V(ph)),(0,1),(1,1),(1,V(ph))])
    for y in (-H+c,H-c): kutu(M@np.array([0,y,-(W-t)]),M@np.array([W-2*c,0,0]),M@np.array([0,c,0]),M@np.array([0,0,t]),i%3)
    kutu(M@np.array([-W+c,0,-W+c]),np.array([0,H,0]),M@np.array([c,0,0]),M@np.array([0,0,c]),(i+1)%3)
for s in (1,-1):
    y=s*(H-ic*.6); q=[(-W+ic,y,-W+ic),(-W+ic,y,W-ic),(W-ic,y,W-ic),(W-ic,y,-W+ic)]; dort(*(q if s>0 else q[::-1]),[(0,V(ph)),(0,1),(1,1),(1,V(ph))])
P,N,U=[np.array(a,'<f4') for a in (P,N,U)]; T=np.array(T,'<i4')
with open(D+'/sandik.bytes','wb') as fo: fo.write(b'ALM1'+struct.pack('<iii',len(P),T.size,0)+P.tobytes()+N.tobytes()+U.tobytes()+T.tobytes())
print('kose',len(P),'ucgen',len(T))
