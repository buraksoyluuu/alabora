import bpy,math
bpy.ops.wm.open_mainfile(filepath='/tmp/as/oy1.blend'); sc=bpy.context.scene
c=bpy.data.cameras.new('c'); o=bpy.data.objects.new('c',c); sc.collection.objects.link(o); sc.camera=o; o.location=(0,4,1.5); o.rotation_euler=(math.pi/2,0,math.pi); c.type='PANO'; c.panorama_type='EQUIRECTANGULAR'
sc.render.engine='CYCLES'; sc.cycles.use_denoising=True; sc.render.resolution_x=2048; sc.render.resolution_y=1024; im=sc.render.image_settings; im.file_format='OPEN_EXR'; im.color_depth='16'
sc.cycles.samples=48; sc.render.filepath='/tmp/as/oy/ortam.exr'; bpy.ops.render.render(write_still=True)
for x in bpy.data.objects:
    if x.type in('MESH','LIGHT'): x.hide_render=True
sc.cycles.samples=8; sc.render.filepath='/tmp/as/oy/gok.exr'; bpy.ops.render.render(write_still=True)
