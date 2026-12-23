import bpy,sys,math,numpy as np; sys.path.insert(0,'/tmp/as'); import asker2 as K,gun; from ihrac import *; from mathutils import Vector,Matrix
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene; OUT='/tmp/as/oy/'
FACE=('Eye','Jaw','Lip','Tongue','Mouth','Mass','Canin','Blink','brow','Nose','Cheek','Upperlip')
D={}
def kay(A,M,G,off,S):
    Aw=np.array(A.matrix_world)
    if 'rest' not in D:
        names=[b.name for b in A.data.bones if not any(f in b.name for f in FACE)]; D['names']=names; par={b.name:(b.parent.name if b.parent else None) for b in A.data.bones}
        sira={n:i for i,n in enumerate(names)}
        for b in A.data.bones:
            n=b.name
            while n not in sira and par[n]: n=par[n]
            if b.name not in sira: sira[b.name]=sira.get(n,0)
        D['rest']=[Aw@np.array(A.data.bones[n].matrix_local) for n in names]
        P,N,U,T,vi,mi=kose(M.data,M.matrix_world); B,W=agirlik(M,vi,sira); ad=[m.name.split('.')[0].replace('sm005_','') for m in M.data.materials]; print('MAT',ad,{ad[k]:(U[T[mi==k]].reshape(-1,2).min(0).round(2),U[T[mi==k]].reshape(-1,2).max(0).round(2)) for k in range(len(ad))})
        R={'body':(0,0,.5,1),'head':(.5,.5,.25,.5),'helmet':(.75,.5,.25,.5),'equipment':(.5,0,.5,.5)}
        for k,a in enumerate(ad):
            L=np.unique(T[mi==k]); x,y,w,h=R[a]; q=U[L]; q=q-np.floor(q) if (q.min()<-.01 or q.max()>1.01) else np.clip(q,0,1); U[L]=q*[w,h]+[x,y]
        D['mesh']=(P,N,U,T,B,W)
    o=np.array([off.x,off.y,0]); fr=[]
    for n in D['names']:
        m=Aw@np.array(A.pose.bones[n].matrix); m[:3,3]-=o; fr.append(cev(m))
    g=np.array(G); g[:3,3]-=o; fr.append(cev(g)); D['cur']=fr
K.KAYIT=kay; z=Vector()
import io,contextlib
def klip(anim,frs,**kw):
    r=[]
    for f in frs:
        with contextlib.redirect_stdout(io.StringIO()): K.asker(z,0,anim,f,None,None,**kw)
        r.append(D['cur'])
    return r
KL={}
KL['kosu']=(19.5,1,klip('run',[1+i for i in range(18)],aim=(0,-.03)))
KL['nisan']=(10,1,klip('dur',[5+i*3 for i in range(30)],aim=(0,.02),gp=(-.09,-.25,1.40)))
KL['sendele']=(15,1,klip('m_walk_drunk',[1+i*2 for i in range(24)],aim=(0,.12),gp=(-.09,-.27,1.3)))
KL['cok']=(24,0,klip('m_crouch_in',[1+i*1.5 for i in range(16)],aim=(0,.25),gp=(-.06,-.3,1.28)))
# oturma: uyluk ileri, baldir asagi
kay0=K.KAYIT
def otur(A,M,G,off,S):
    MX=Matrix
    for s_ in 'LR':
        for ad in('Thigh','Calf','Foot'):
            b=A.pose.bones[f'Bip01 {s_} {ad}']
            for c in list(b.constraints): b.constraints.remove(c)
    bpy.context.view_layer.update()
    for s_,ya in(('L',9),('R',-9)):
        P_=lambda n:(A.matrix_world@A.pose.bones[f'Bip01 {s_} {n}'].head).copy()
        def hedef(ad,uc,yon):
            b=A.pose.bones[f'Bip01 {s_} {ad}']; c=(P_(uc)-P_(ad)).normalized(); r=c.rotation_difference(Vector(yon).normalized()).to_matrix().to_4x4(); m=A.matrix_world@b.matrix; b.matrix=A.matrix_world.inverted()@(MX.Translation(m.translation)@r@MX.Translation(-m.translation)@m); bpy.context.view_layer.update()
        hedef('Thigh','Calf',(math.sin(math.radians(ya)),-1,-.06)); hedef('Calf','Foot',(0,-.10,-1))
    kay0(A,M,G,off,S)
K.KAYIT=otur; KL['otur']=(10,1,klip('dur',[5+i*3 for i in range(30)],aim=(0,.42),gp=(-.05,-.24,1.22))); K.KAYIT=kay0
K.KOL=False; KL['dus']=(24,0,klip('m_crouch_in',[1+i*1.5 for i in range(14)])); K.KOL=True
P,N,U,T,B,W=D['mesh']
# silah: tek kemikli, sadelesmis
g=gun.build('sg'); m=g.modifiers.new('d','DECIMATE'); m.ratio=.26; dg=bpy.context.evaluated_depsgraph_get(); gm=bpy.data.meshes.new_from_object(g.evaluated_get(dg)); gm.uv_layers.new(name='u')
Bx=Matrix(((1,0,0,0),(0,0,-1,0),(0,1,0,0),(0,0,0,1))); p2,n2,u2,t2,vi,mi=kose(gm,Bx); u2[:]=(.985,.02)   # atlasin koyu metal kosesi
nb=len(D['names']); b2=np.zeros((len(p2),4),int); b2[:,0]=nb; w2=np.zeros((len(p2),4)); w2[:,0]=1
mesh_yaz(OUT+'asker.bytes',np.r_[P,p2],np.r_[N,n2],np.r_[U,u2],np.r_[T,t2+len(P)],np.r_[B,b2],np.r_[W,w2])
anim_yaz(OUT+'asker_anim.bytes',[bindinv(x) for x in D['rest']]+[np.eye(4)],KL); print('kemik',nb+1)
