import sys,os,cv2; sys.path.insert(0,'/tmp/as'); import post
from multiprocessing import Pool
A=[64,67,70,80,83,86]; B=[12,34]
def f(a):
    p,i,n=a; hit=i in (A if p=='a' else B); fl=None
    if hit: fl=(.572,.645,.05) if p=='a' else (.5,.60,.02)
    im=post.isle(f'/tmp/as/f{p}/{i:03d}.exr',1000+n,fl,W=1280)
    if n%1==0: cv2.imwrite(f'/tmp/as/png/{n:04d}.jpg',im,[1,96])
if __name__=='__main__':
    L=[('a',i,i) for i in range(100)]+[('b',i,100+i) for i in range(44) if os.path.exists(f'/tmp/as/fb/{i:03d}.exr')]
    with Pool(2) as q: q.map(f,L)
