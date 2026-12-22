import re,subprocess,struct,math,numpy as np,cv2,moderngl
R='/home/claude/Alabora/Assets/Resources/Gercek/'
SH='''#define ONIZLEME 1
float4x4 unity_ObjectToWorld; float4x4 pvVP; float3 _WorldSpaceCameraPos;
float4 UnityObjectToClipPos(float4 v){ return mul(pvVP, mul(unity_ObjectToWorld, float4(v.xyz,1))); }
float4 UnityObjectToClipPos(float3 v){ return UnityObjectToClipPos(float4(v,1)); }
'''
ctx=moderngl.create_standalone_context(backend='egl')
def derle(ad):
    s=open(R+'Golge/'+ad+'.shader').read(); h=s[s.index('HLSLPROGRAM')+11:s.index('ENDHLSL')]; h=re.sub(r'#pragma.*','',h); o=open(R+'Golge/AlaboraOrtak.cginc').read(); h=SH+h.replace('#include "AlaboraOrtak.cginc"',o); out={}
    for st,en in(('vert','vert'),('frag','frag')):
        f=f'/tmp/as/pv/{ad}.{st}'; open(f+'.hlsl','w').write(h)
        r=subprocess.run(['glslangValidator','-D','-S',st,'-e',en,'-V','--auto-map-bindings','--auto-map-locations','-o',f+'.spv',f+'.hlsl'],capture_output=True,text=True)
        if r.returncode: raise SystemExit(ad+' '+st+'\n'+r.stdout[-1500:])
        r=subprocess.run(['spirv-cross',f+'.spv','--version','330','--no-es','--glsl-emit-ubo-as-plain-uniforms','--combined-samplers-inherit-bindings'],capture_output=True,text=True)
        if r.returncode: raise SystemExit(r.stderr)
        g=r.stdout; g=g.replace('_entryPointOutput','VAR' if st=='vert' else 'OUTC'); 
        if st=='vert': g=re.sub(r'\bVAR_(\w+)',r'V_\1',g)
        else: g=re.sub(r'\bi_(\w+)',r'V_\1',g)
        g=re.sub(r'SPIRV_Cross_Combined(\w+?)sampler\w+',r'\1',g); g=re.sub(r'\b_Global\b','PvG' if st=='frag' else 'PvG',g)
        g=re.sub(r'layout\(binding = \d+(, std140)?\) ','',g); out[st]=g; open(f+'.glsl','w').write(g)
    return ctx.program(vertex_shader=out['vert'],fragment_shader=out['frag'])
_t={}
def doku(ad,rep=True,duz=None):
    if ad in _t: return _t[ad]
    if duz is not None: a=np.full((4,4,4),duz,np.uint8)
    else:
        a=cv2.imread(R+ad,cv2.IMREAD_UNCHANGED); a=cv2.cvtColor(a,cv2.COLOR_GRAY2RGBA if a.ndim==2 else (cv2.COLOR_BGR2RGBA if a.shape[2]==3 else cv2.COLOR_BGRA2RGBA)); a=a[::-1].copy()
    t=ctx.texture((a.shape[1],a.shape[0]),4,a.tobytes()); t.build_mipmaps(); t.filter=(moderngl.LINEAR_MIPMAP_LINEAR,moderngl.LINEAR); t.anisotropy=8; _t[ad]=t; return t
def ag(ad):
    b=open(R+ad+'.bytes','rb').read(); nv,ni,d=struct.unpack('<iii',b[4:16]); o=16; P=np.frombuffer(b,'<f4',nv*3,o).reshape(-1,3); o+=nv*12; N=np.frombuffer(b,'<f4',nv*3,o).reshape(-1,3); o+=nv*12; U=np.frombuffer(b,'<f4',nv*2,o).reshape(-1,2); o+=nv*8; B=W=None
    if d: B=np.frombuffer(b,'u1',nv*4,o).reshape(-1,4); o+=nv*4; W=np.frombuffer(b,'<f4',nv*4,o).reshape(-1,4); o+=nv*16
    return P,N,U,np.frombuffer(b,'<i4',ni,o).reshape(-1,3),B,W
class Har:
    def __init__(s,ad):
        b=open(R+ad+'.bytes','rb').read(); s.n,k=struct.unpack('<ii',b[4:12]); o=12; m=np.frombuffer(b,'<f4',s.n*12,o).reshape(-1,3,4); o+=s.n*48; s.bind=np.zeros((s.n,4,4)); s.bind[:,:3]=m; s.bind[:,3,3]=1; s.k={}
        for _ in range(k): l,=struct.unpack('<i',b[o:o+4]); o+=4; ad_=b[o:o+l].decode(); o+=l; f,fps,lo=struct.unpack('<ifi',b[o:o+12]); o+=12; s.k[ad_]=(fps,lo,np.frombuffer(b,'<f4',f*s.n*7,o).reshape(f,s.n,7)); o+=f*s.n*28
    def mat(s,ad,t):
        fps,lo,v=s.k[ad]; f=t*fps; a=int(f)%len(v) if lo else min(int(max(f,0)),len(v)-1); x=v[a]; M=np.zeros((s.n,4,4)); M[:,3,3]=1; M[:,:3,3]=x[:,:3]; q=x[:,3:]; X,Y,Z,W=q.T
        M[:,0,0]=1-2*(Y*Y+Z*Z); M[:,0,1]=2*(X*Y-Z*W); M[:,0,2]=2*(X*Z+Y*W); M[:,1,0]=2*(X*Y+Z*W); M[:,1,1]=1-2*(X*X+Z*Z); M[:,1,2]=2*(Y*Z-X*W); M[:,2,0]=2*(X*Z-Y*W); M[:,2,1]=2*(Y*Z+X*W); M[:,2,2]=1-2*(X*X+Y*Y); return M
def deri(a,h,M):
    P,N,U,T,B,W=a; K=M@h.bind; S=(K[B]*W[...,None,None]).sum(1); return (S[:,:3,:3]@P[...,None])[...,0]+S[:,:3,3],(S[:,:3,:3]@N[...,None])[...,0],U,T
def E(x=0,y=0,z=0,p=(0,0,0),s=(1,1,1)):   # Unity Euler ZXY
    x,y,z=map(math.radians,(x,y,z)); cx,sx,cy,sy,cz,sz=math.cos(x),math.sin(x),math.cos(y),math.sin(y),math.cos(z),math.sin(z)
    Rx=np.array([[1,0,0],[0,cx,-sx],[0,sx,cx]]); Ry=np.array([[cy,0,sy],[0,1,0],[-sy,0,cy]]); Rz=np.array([[cz,-sz,0],[sz,cz,0],[0,0,1]]); M=np.eye(4); M[:3,:3]=Ry@Rx@Rz@np.diag(s); M[:3,3]=p; return M
class Cizer:
    def __init__(s,w,h): s.w,s.h=w,h; s.f=ctx.framebuffer([ctx.renderbuffer((w,h),4,samples=4)],ctx.depth_renderbuffer((w,h),samples=4)); s.o=ctx.framebuffer([ctx.renderbuffer((w,h),4)]); s.pr={}; s.g={}
    def basla(s,cam,fov,near=.05,far=3000):   # cam: 4x4 Unity (sol el)
        s.f.use(); ctx.clear(0,0,0,1); ctx.enable(moderngl.DEPTH_TEST); ctx.enable(moderngl.CULL_FACE); ctx.front_face='cw'; ctx.cull_face='back'; V=np.linalg.inv(cam); f=1/math.tan(math.radians(fov/2)); a=s.w/s.h; P=np.zeros((4,4)); P[0,0]=f/a; P[1,1]=f; P[2,2]=(far+near)/(far-near); P[2,3]=-2*far*near/(far-near); P[3,2]=1; s.vp=P@V; s.eye=cam[:3,3]
    def set(s,p,n,v):
        for k in p:
            if k==n or k.endswith('.'+n): p[k].write(np.asarray(v,'<f4').tobytes())
    def ciz(s,ad,geo,M,tex={},uni={},renk=None,saydam=False,derin=True):
        if ad not in s.pr: s.pr[ad]=derle(ad)
        p=s.pr[ad]; P,N,U,T=geo; s.set(p,'unity_ObjectToWorld',M.astype('f4')); s.set(p,'pvVP',s.vp.astype('f4')); s.set(p,'_WorldSpaceCameraPos',s.eye)
        for k,v in {**s.g,**uni}.items(): s.set(p,k,v)
        for i,(k,t) in enumerate({**tex,'_AlOrtam':doku('ortam.jpg')}.items()):
            if k in p: t.use(i); p[k].value=i
        at={}; ln=[]; 
        for nm in p:
            m=p[nm]
            if isinstance(m,moderngl.Attribute): at[m.location]=nm
        src={}
        for nm in at.values():
            src[nm]=P if 'vertex' in nm else (N if 'normal' in nm else (renk if 'color' in nm else U))
        def pad(a,k): a=np.asarray(a,'f4'); return np.c_[a,np.ones((len(a),k-a.shape[1]),'f4')] if a.shape[1]<k else a[:,:k]
        vb=[(ctx.buffer(pad(v,p[k].dimension).astype('f4').tobytes()),f'{p[k].dimension}f',k) for k,v in src.items()]
        va=ctx.vertex_array(p,vb,ctx.buffer(np.asarray(T,'<i4').tobytes()),index_element_size=4)
        if saydam: ctx.enable(moderngl.BLEND); ctx.blend_func=(moderngl.ONE,moderngl.ONE_MINUS_SRC_ALPHA); s.f.depth_mask=False
        if not derin: s.f.depth_mask=False
        (ctx.disable if ad in('Gok','Deniz','Isilti') else ctx.enable)(moderngl.CULL_FACE); va.render(); ctx.disable(moderngl.BLEND); s.f.depth_mask=True; va.release(); [b[0].release() for b in vb]
    def al(s): ctx.copy_framebuffer(s.o,s.f); return np.frombuffer(s.o.read(components=3),np.uint8).reshape(s.h,s.w,3)[::-1,:,::-1].copy()
