import sys; sys.path.insert(0,'/tmp/as'); from doku import *; from kbak import oku; import json,shutil,os
A='/tmp/as/oy/ada/'
def gemi():
    for a in('sabit','guverte'):
        c=srgb(np.load(A+a+'_renk.npy')); yaz('ada_'+a+'_renk.jpg',u8(c),90)
        p=np.load(A+a+'_puruz.npy')[...,0]; yaz('ada_'+a+'_puruz.jpg',u8(cv2.resize(p,(1024,1024) if a=='sabit' else (2048,2048),interpolation=3)),93)
        L=deno(np.load(A+a+'_isik.npy')); yaz('ada_'+a+'_isik.png',u8(hdr(L)))
        shutil.copy(A+a+'.bytes',O+'ada_'+a+'.bytes')
    s=json.load(open(A+'sahne.json')); L=['kutu %.3f %.3f %.3f %.3f %.3f %.3f'%(-(x0+x1)/2,(z0+z1)/2,-(y0+y1)/2,x1-x0,z1-z0,y1-y0) for x0,x1,y0,y1,z0,z1 in s['carp']]+['yuva %.3f %.3f %.3f'%(-x,z,-y) for x,y,z in s['nest'][:2]]
    open(O+'ada_sahne.txt','w').write('\n'.join(L)+'\n'); print('\n'.join(L))
def kiyi():
    yaz('ada_kiyi_renk.jpg',u8(hdr(np.load(A+'kiyi_renk.npy'))),92); shutil.copy(A+'kiyi.bytes',O+'ada_kiyi.bytes'); shutil.copy(A+'kart.bytes',O+'ada_kartlar.bytes')
def pano():
    c=oku(A+'pano.exr')[...,:3]; yaz('ada_gok.jpg',u8(hdr(c)),92); yaz('ada_ortam.jpg',u8(hdr(cv2.resize(c,(2048,1024),interpolation=cv2.INTER_AREA))),93)
for k in sys.argv[1:]: globals()[k]()
