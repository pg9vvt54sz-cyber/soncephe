from ortam import *
bpy.ops.wm.open_mainfile(filepath=W+'sehir.blend'); hava(gun=2.6); oyunisigi((.75,.75,.75),(.6,.6,.6)); sc=bpy.context.scene
for o in bpy.data.objects:
    if o.name.startswith('uzak'): o.hide_render=True
c=bpy.data.cameras.new('k'); c.type='ORTHO'; c.ortho_scale=240; c.clip_end=500; o=bpy.data.objects.new('k',c); o.location=(0,0,120); o.rotation_euler=(0,0,0); bpy.context.collection.objects.link(o); sc.camera=o
oyunciz(W+'kus.png',1024,1024,6,.6)
