import bpy,math
from mathutils import Vector,Matrix
KAYIT=None; KOL=True
def skin():
    r={}
    for k in ('body','head','helmet','equipment'):
        m=bpy.data.materials.new('a_'+k); m.use_nodes=True; n=m.node_tree; b=n.nodes['Principled BSDF']
        t=n.nodes.new('ShaderNodeTexImage'); t.image=bpy.data.images.load(f'/tmp/as/tx/s_{k}_a.png'); n.links.new(t.outputs[0],b.inputs['Base Color'])
        u=n.nodes.new('ShaderNodeTexImage'); u.image=bpy.data.images.load(f'/tmp/as/tx/s_{k}_n.png'); u.image.colorspace_settings.name='Non-Color'
        q=n.nodes.new('ShaderNodeNormalMap'); n.links.new(u.outputs[0],q.inputs['Color']); n.links.new(q.outputs[0],b.inputs['Normal']); b.inputs['Roughness'].default_value={'body':.45,'head':.4,'helmet':.25,'equipment':.4}[k]
        r['sm005_'+k]=m
    return r
def rest_frame(A,s):
    h=A.data.bones[f'Bip01 {s} Hand']; M=A.matrix_world
    p=lambda n:M@A.data.bones[f'Bip01 {s} {n}'].head_local
    al=(p('Finger2')-p('Hand')).normalized(); th=(p('Finger0')-p('Hand')); th=(th-al*th.dot(al)).normalized()
    return Matrix((al,th,al.cross(th))).transposed()
def asker(loc,yaw,anim,fr,gunobj,sk,aim=(0,0),gp=(-.09,-.27,1.36)):
    sc=bpy.context.scene; n0=set(bpy.data.objects)
    bpy.ops.wm.fbx_import(filepath='/tmp/as/sol/M4.fbx'); a=[o for o in bpy.data.objects if o not in n0]; A=[o for o in a if o.type=='ARMATURE'][0]; M=[o for o in a if o.type=='MESH'][0]; A.animation_data_clear()
    n1=set(bpy.data.objects); bpy.ops.wm.fbx_import(filepath=f'/tmp/as/sol/{anim}.fbx'); b_=[o for o in bpy.data.objects if o not in n1]; S=[o for o in b_ if o.type=='ARMATURE'][0]
    sc.frame_set(int(fr),subframe=fr-int(fr)) if fr is not None else None; sb={b.name.split('.')[0]:b.name for b in S.pose.bones}
    armk=('Clavicle','UpperArm','Forearm','Hand','Finger')
    for b in A.pose.bones:
        if b.name in sb and (not KOL or not any(k in b.name for k in armk)):
            c=b.constraints.new('COPY_ROTATION'); c.target=S; c.subtarget=sb[b.name]
    p=A.pose.bones['Bip01 Pelvis']; c=p.constraints.new('COPY_LOCATION'); c.target=S; c.subtarget=sb['Bip01 Pelvis']
    bpy.context.view_layer.update()
    pel=A.matrix_world@p.head; off=Vector((pel.x,pel.y,0)); dz=pel.z-1.0
    G=Matrix.Translation(off+Vector((gp[0],gp[1],gp[2]+dz)))@Matrix.Rotation(aim[0],4,'Z')@Matrix.Rotation(aim[1],4,'X')
    # silah ekseni: ileri -Y, yukari Z, sag -X
    W=lambda r,f,u:G@Vector((-r,-f,u))
    R3=G.to_3x3(); fw=R3@Vector((0,-1,0)); up=R3@Vector((0,0,1)); rt=R3@Vector((-1,0,0))
    T={'R':(W(.03,-.075,-.028),(fw*.9-up*.25-rt*.2),up+fw*.25),'L':(W(-.045,.265,.0),(fw*.45+rt*.55+up*.35),fw*.7-rt*.5+up*.2)}
    for s,(pos,al,th) in (T.items() if KOL else ()):
        ub=A.pose.bones[f'Bip01 {s} UpperArm']; fa=A.pose.bones[f'Bip01 {s} Forearm']; ha=A.pose.bones[f'Bip01 {s} Hand']; w=lambda b:A.matrix_world@b.head
        sh=w(ub).copy(); l1=(w(fa)-sh).length; l2=(w(ha)-w(fa)).length; D=pos-sh; d=min(D.length,(l1+l2)*.995); D.normalize(); print(s,'mesafe',round(d,3),'kol',round(l1+l2,3))
        x=(l1*l1-l2*l2+d*d)/(2*d); hh=math.sqrt(max(l1*l1-x*x,0)); pole=Vector((-.45 if s=='R' else .3,.1,-1)); pole=(pole-D*pole.dot(D)).normalized(); elb=sh+D*x+pole*hh; hd=sh+D*d
        def turn(b,ch,tg):
            c=(w(ch)-w(b)).normalized(); r=c.rotation_difference((tg-w(b)).normalized()).to_matrix().to_4x4(); m=A.matrix_world@b.matrix
            b.matrix=A.matrix_world.inverted()@(Matrix.Translation(m.translation)@r@Matrix.Translation(-m.translation)@m); bpy.context.view_layer.update()
        turn(ub,fa,elb); turn(fa,ha,hd)
        h=A.pose.bones[f'Bip01 {s} Hand']; al=al.normalized(); th=(th-al*th.dot(al)).normalized(); F=Matrix((al,th,al.cross(th))).transposed(); RF=rest_frame(A,s)
        rb=(A.matrix_world@A.data.bones[h.name].matrix_local); sca=rb.to_scale(); ro=(F@RF.inverted()@rb.to_3x3().normalized()).to_4x4()
        h.matrix=A.matrix_world.inverted()@Matrix.Translation(A.matrix_world@h.head)@ro@Matrix.Diagonal((*sca,1)); bpy.context.view_layer.update()
        ax=al.cross(th)  # avuc normali +/-, kivirma ekseni = basparmak yonu
        for k in range(1,5):
            for j,(x,an) in enumerate((('',55),('1',60),('2',35))):
                fb=A.pose.bones[f'Bip01 {s} Finger{k}{x}']; sg=(1 if s=='R' else -1)
                m=A.matrix_world@fb.matrix; rr=Matrix.Rotation(math.radians(an*sg*(.35 if (s=='R' and k==1) else 1)),4,th)
                fb.matrix=A.matrix_world.inverted()@(Matrix.Translation(m.translation)@rr@Matrix.Translation(-m.translation)@m); bpy.context.view_layer.update()
    if KAYIT: KAYIT(A,M,G,off,S); [bpy.data.objects.remove(x) for x in a+b_]; return
    dg=bpy.context.evaluated_depsgraph_get(); me=bpy.data.meshes.new_from_object(M.evaluated_get(dg)); me.transform(M.matrix_world)
    lo=min(v.co.z for v in me.vertices)
    o=bpy.data.objects.new('asker',me); sc.collection.objects.link(o)
    for i,m in enumerate(me.materials):
        k=m.name.split('.')[0]; me.materials[i]=sk[k]
    g=bpy.data.objects.new('silah3',gunobj.data); sc.collection.objects.link(g)
    # silah yerel: L(r,f,u)=(-r,u,f)
    B=Matrix(((1,0,0,0),(0,0,-1,0),(0,1,0,0),(0,0,0,1)))
    P=Matrix.Translation(loc)@Matrix.Rotation(yaw,4,'Z')@Matrix.Translation(-off-Vector((0,0,lo if anim!='run' else min(lo,0))))
    o.matrix_world=P; g.matrix_world=P@G@B
    for x in a+b_: bpy.data.objects.remove(x)
    return o,g
