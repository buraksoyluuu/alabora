import sys; sys.path.insert(0,'/tmp/as'); from ihrac import *; import bpy
bpy.ops.wm.open_mainfile(filepath='/tmp/as/ada_gemi.blend')
for n in('sabit','guverte'):
    o=bpy.data.objects[n]; me=o.data
    if n=='sabit': me.shade_smooth(); me.set_sharp_from_angle(angle=.55)
    P,N,U,T,vi,mi=kose(me,o.matrix_world); mesh_yaz('/tmp/as/oy/ada/'+n+'.bytes',P,N,U,T)
