import bpy,math,bmesh,random,struct,os
import numpy as np
from mathutils import Vector,Matrix,Quaternion
G='/home/claude/Alabora/Assets/Resources/Gercek/'
def oku(ad):
    b=open(G+ad+'.bytes','rb').read(); nv,ni,d=struct.unpack('<3I',b[4:16]); f=np.frombuffer(b,np.float32,nv*8,16); v=f[:nv*3].reshape(-1,3); n=f[nv*3:nv*6].reshape(-1,3); u=f[nv*6:].reshape(-1,2); o=16+nv*32+(nv*20 if d else 0); t=np.frombuffer(b,np.int32,ni,o).reshape(-1,3); return v,n,u,t
def yaz(yol,v,n,u,t): open(yol,'wb').write(b'ALM1'+struct.pack('<3I',len(v),t.size,0)+v.astype('<f4').tobytes()+n.astype('<f4').tobytes()+u.astype('<f4').tobytes()+t.astype('<i4').tobytes())
