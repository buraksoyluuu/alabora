import numpy as np,struct
C=np.array([[-1,0,0],[0,0,1],[0,-1,0]],float)
def quat(R):
    from mathutils import Matrix
    q=Matrix(R.tolist()).to_quaternion(); return [q.x,q.y,q.z,q.w]
def cev(M):   # 4x4 dunya -> (pos, quat) unity
    M=np.array(M); R=M[:3,:3]; R=R/np.linalg.norm(R,axis=0); return list(C@M[:3,3])+quat(C@R@C.T)
def bindinv(M):
    M=np.array(M); R=M[:3,:3]; R=R/np.linalg.norm(R,axis=0); r=np.eye(4); r[:3,:3]=C@R@C.T; r[:3,3]=C@M[:3,3]; return np.linalg.inv(r)
def mesh_yaz(yol,P,N,U,T,B=None,W=None,U2=None):
    # P,N blender dunya; T ucgen (blender sirasi). Tekillestir
    P=(np.asarray(P)@C.T).astype('<f4'); N=(np.asarray(N)@C.T).astype('<f4'); U=np.asarray(U,'<f4'); T=np.asarray(T,'<i4')[:,::-1]
    cols=[np.round(P,5),np.round(N,2),np.round(U,5)]+([np.asarray(B,float),np.round(W,3)] if B is not None else [])
    K=np.concatenate(cols,1); _,i,inv=np.unique(K,axis=0,return_index=True,return_inverse=True); inv=inv.reshape(-1)
    P,N,U=P[i],N[i],U[i]; T=inv[T]; T=T[(T[:,0]!=T[:,1])&(T[:,1]!=T[:,2])&(T[:,0]!=T[:,2])]
    f=open(yol,'wb'); f.write(b'ALM1'); f.write(struct.pack('<iii',len(P),T.size,1 if B is not None else 0)); f.write(P.tobytes()); f.write(N.astype('<f4').tobytes()); f.write(U.astype('<f4').tobytes())
    if B is not None: f.write(np.asarray(B)[i].astype('u1').tobytes()); f.write(np.asarray(W)[i].astype('<f4').tobytes())
    f.write(T.astype('<i4').tobytes()); f.close(); print(yol.split('/')[-1],'kose',len(P),'ucgen',len(T))
def anim_yaz(yol,binds,klip):
    # klip: ad -> (fps, dongu, [kare][kemik] = 7 float)
    f=open(yol,'wb'); f.write(b'ALA1'); f.write(struct.pack('<ii',len(binds),len(klip)))
    for b in binds: f.write(np.asarray(b)[:3].astype('<f4').tobytes())
    for ad,(fps,lo,K) in klip.items():
        K=np.asarray(K,'<f4')
        for t in range(1,len(K)):
            s=np.sign((K[t,:,3:]*K[t-1,:,3:]).sum(1)); s[s==0]=1; K[t,:,3:]*=s[:,None]
        n=ad.encode(); f.write(struct.pack('<i',len(n))); f.write(n); f.write(struct.pack('<ifi',len(K),fps,int(lo))); f.write(K.tobytes())
    f.close(); import os; print(yol.split('/')[-1],os.path.getsize(yol)//1024,'KB',{k:len(v[2]) for k,v in klip.items()})
def kose(me,Mw):
    # loop bazli dizi
    n=len(me.loops); me.calc_loop_triangles(); vi=np.zeros(n,np.int32); me.loops.foreach_get('vertex_index',vi); co=np.zeros(len(me.vertices)*3,np.float32); me.vertices.foreach_get('co',co); co=co.reshape(-1,3)
    M=np.array(Mw); P=(co@M[:3,:3].T+M[:3,3])[vi]; no=np.zeros(n*3,np.float32); me.corner_normals.foreach_get('vector',no); R=np.linalg.inv(M[:3,:3]).T; N=no.reshape(-1,3)@R.T; N/=np.maximum(np.linalg.norm(N,axis=1,keepdims=True),1e-9)
    U=np.zeros(n*2,np.float32); (me.uv_layers.active or me.uv_layers[0]).uv.foreach_get('vector',U); t=np.zeros(len(me.loop_triangles)*3,np.int32); me.loop_triangles.foreach_get('loops',t); mi=np.zeros(len(me.loop_triangles),np.int32); me.loop_triangles.foreach_get('material_index',mi)
    return P,N,U.reshape(-1,2),t.reshape(-1,3),vi,mi
def agirlik(ob,vi,sira):
    g={i:sira[v.name] for i,v in enumerate(ob.vertex_groups) if v.name in sira}; B=np.zeros((len(ob.data.vertices),4),int); W=np.zeros((len(ob.data.vertices),4))
    for v in ob.data.vertices:
        d={}
        for x in v.groups:
            if x.group in g: d[g[x.group]]=d.get(g[x.group],0)+x.weight
        for k,(b,w) in enumerate(sorted(d.items(),key=lambda t:-t[1])[:4]): B[v.index,k]=b; W[v.index,k]=w
    W/=np.maximum(W.sum(1,keepdims=True),1e-6); return B[vi],W[vi]
