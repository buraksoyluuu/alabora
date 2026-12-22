import numpy as np,cv2,os
O='/home/claude/Alabora/Assets/Resources/Gercek/'; I='/tmp/as/oy/'; T='/tmp/as/tx/'
def srgb(x): x=np.clip(x,0,1); return np.where(x<=.0031308,x*12.92,1.055*np.power(np.maximum(x,1e-9),1/2.4)-.055)
def u8(x,seed=0): return np.clip(x*255+np.random.default_rng(seed).uniform(0,1,x.shape),0,255).astype(np.uint8)
def yaz(n,rgb,q=92): cv2.imwrite(O+n,rgb[...,::-1] if rgb.ndim==3 else rgb,[1,q] if n.endswith('jpg') else [16,9]); print(n,rgb.shape[:2],os.path.getsize(O+n)//1024,'KB')
def hdr(x): return np.sqrt(np.clip(x,0,6)/6)
def deno(x,ma=None):   # isik haritasi: kenar koruyan yumusatma
    y=np.log1p(np.maximum(x,0)*8).astype(np.float32); y=cv2.bilateralFilter(y,7,.35,2.2); y=cv2.bilateralFilter(y,7,.25,2.2); return (np.expm1(y))/8
def tile_noise(n,oct_,seed,falloff=.6):
    r=np.random.default_rng(seed); a=np.zeros((n,n),np.float32); am=1
    for o in oct_:
        g=r.normal(size=(o,o)).astype(np.float32); g=np.pad(g,3,mode='wrap'); s=n/o; big=cv2.resize(g,None,fx=s,fy=s,interpolation=cv2.INTER_CUBIC); k=int(3*s); a+=am*big[k:k+n,k:k+n]; am*=falloff
    a-=a.min(); return a/a.max()
def nrm(h,st):
    dx=(np.roll(h,-1,1)-np.roll(h,1,1))*st; dy=(np.roll(h,-1,0)-np.roll(h,1,0))*st; l=np.sqrt(dx*dx+dy*dy+1); return np.dstack([-dx/l,dy/l,1/l])*.5+.5   # goruntu y asagi
if __name__=='__main__':
    for a in('sabit','guverte'):
        c=srgb(np.load(I+a+'_renk.npy')); yaz(a+'_renk.jpg',u8(c),90)
        p=np.load(I+a+'_puruz.npy')[...,0]; yaz(a+'_puruz.jpg',u8(cv2.resize(p,(1024,1024) if a=='sabit' else (2048,2048),interpolation=3)),93)
        L=np.load(I+a+'_isik.npy'); L=deno(L); yaz(a+'_isik.png',u8(hdr(L)))
    c=np.load(I+'tufek_renk.npy'); ao=np.load(I+'tufek_ao.npy')[...,0]; yaz('tufek_renk.jpg',u8(srgb(c)),94); p=np.load(I+'tufek_puruz.npy')[...,0]; yaz('tufek_puruz.jpg',np.dstack([u8(p),u8(cv2.GaussianBlur(ao,(0,0),1.2)),u8(p*0)]),93)
    for a in('pompali','varil'):
        c=np.load(I+a+'_renk.npy'); ao=np.load(I+a+'_ao.npy')[...,0]; p=np.load(I+a+'_puruz.npy')[...,0]; yaz(a+'_renk.jpg',u8(srgb(c)),93); yaz(a+'_puruz.jpg',np.dstack([u8(p),u8(cv2.GaussianBlur(ao,(0,0),1.2)),u8(p*0)]),92)
    cv2.imwrite(O+'duz_normal.png',np.full((8,8,3),(255,128,128),np.uint8))
    r=lambda f,s:cv2.resize(cv2.imread(T+f)[...,::-1],s,interpolation=cv2.INTER_AREA)
    yaz('kol_renk.jpg',r('arm_a2.png',(1024,1024)),93); yaz('kol_normal.jpg',r('arm_n.png',(1024,1024)),95); m=r('arm_m.png',(1024,1024)); yaz('kol_puruz.jpg',np.dstack([255-m[...,1] if 0 else 255-m[...,1],np.full_like(m[...,0],255),m[...,0]*0]),92)
    for ek in('a','n'):
        A=np.zeros((1024,2048,3),np.uint8); A[:]=(128,128,255) if ek=='n' else 0
        A[:,:1024]=r(f's_body_{ek}.png',(1024,1024)); A[:512,1024:1536]=r(f's_head_{ek}.png',(512,512)); A[:512,1536:]=r(f's_helmet_{ek}.png',(512,512)); A[512:,1024:]=r(f's_equipment_{ek}.png',(1024,512))
        if ek=='a': A[980:,1980:]=(14,14,15)
        else: A[980:,1980:]=(128,128,255)
        yaz('asker_renk.jpg' if ek=='a' else 'asker_normal.jpg',A,93)
    # baklava desen (0.6 m)
    n=512; yy,xx=(np.mgrid[0:n,0:n]+.5)/n*.6; Pp=.075; u=(xx+yy)/Pp; v=(xx-yy)/Pp; fu=u-np.floor(u)-.5; fv=v-np.floor(v)-.5; ck=(np.abs(np.floor(u)+np.floor(v))%2)>.5
    lz=lambda a,b:np.clip(1-((a*2.3)**2+(b*7.5)**2-.45)/.75,0,1); h=np.where(ck,lz(fu,fv),lz(fv,fu)).astype(np.float32); h=cv2.GaussianBlur(np.tile(h,(3,3)),(0,0),1.6)[n:2*n,n:2*n]; g=tile_noise(n,[8,16,32,64,128],3,.75)
    N=nrm(h*1.0+g*.12,7); yaz('desen.png',np.dstack([u8(N),u8(np.clip(.32+.36*g+.16*h,0,1))])[...,[2,1,0,3]][...,::1] if 0 else np.dstack([u8(N),u8(np.clip(.30+.40*g+.14*h,0,1))])) if 0 else cv2.imwrite(O+'desen.png',np.dstack([u8(N)[...,::-1],u8(np.clip(.30+.40*g+.14*h,0,1))]))
    yaz('dalga.png',u8(nrm(tile_noise(256,[6,12,24,48],5,.62),14)))
    a=tile_noise(256,[5,10,20,40,80],8,.68); b=1-np.abs(tile_noise(256,[7,14,28,56],9,.6)*2-1); yaz('kopuk.png',u8(np.clip(a*.5+b*.55,0,1)))
    q=np.linspace(-1,1,128); X,Y=np.meshgrid(q,q); R=np.hypot(X,Y); gl=np.clip(np.exp(-(R/.2)**1.3)*.9+np.exp(-(R/.45)**2)*.18,0,1)*np.clip((1-R)*3,0,1); bl=np.clip(1-R,0,1); bl=bl*bl*(3-2*bl)
    cv2.imwrite(O+'isilti.png',np.dstack([np.full((128,128,3),255,np.uint8),u8(gl)])); cv2.imwrite(O+'leke.png',np.dstack([np.full((128,128,3),255,np.uint8),u8(bl)]))
    s=np.exp(-(X[:16*8:4]/.45)**2)*np.clip((1-np.abs(Y[::4]))*1.6,0,1); cv2.imwrite(O+'cizgi.png',np.dstack([np.full((*s.shape,3),255,np.uint8),u8(s)]))
    th=np.arctan2(Y,X); rg=np.random.default_rng(3); al=np.zeros((128,512),np.float32)
    for k in range(4):   # namlu alevi 4 cesit
        f=sum(rg.uniform(.3,1)*np.abs(np.cos(th*rg.choice([1.5,2.5,3.5])+rg.uniform(0,6)))**5 for _ in range(3)); d=R/(.28+.2*f); al[:,k*128:(k+1)*128]=np.clip(np.exp(-d**1.6)*1.5,0,1)*np.clip((1-R)*4,0,1)
    cv2.imwrite(O+'alev.png',np.dstack([np.full((128,512),120,np.uint8),np.full((128,512),205,np.uint8),np.full((128,512),255,np.uint8),u8(al)]))
    import OpenEXR
    for a,b in(('ortam','ortam.jpg'),('gok','gok.jpg')):
        c=OpenEXR.File(I+a+'.exr').channels(); c=(c['RGB'] if 'RGB' in c else c['RGBA']).pixels[...,:3].astype(np.float32); yaz(b,u8(hdr(c)),94)
