import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, math
import bgen_run as RUN
RUN.reset()
D='/home/user/SonCephe/Assets/SonCephe/Art/Map/Yollar'
for n in ('Yol_3_2','Yol_4_2'):
    bpy.ops.import_scene.fbx(filepath=f'{D}/{n}.fbx')
    for ob in bpy.context.selected_objects:
        # place chunk at its unity origin -> blender (-X, -Z)
        cx, cy = map(int, n.split('_')[1:])
        ob.location = (-cx*256, -cy*256, 0)
        if ob.name.endswith('_COL'): ob.hide_render=True
sc = RUN.setup_render((960, 600)); sc.display.shading.color_type='TEXTURE'
# intersection at map (1024, 640) -> blender (-1024, -640)
RUN.render('/tmp/claude-0/s/063057783081/scratchpad/map/prev/kavsak_ust.png', (-1024, -640, 120), (-1024, -640, 0), ortho=70)
RUN.render('/tmp/claude-0/s/063057783081/scratchpad/map/prev/kavsak_persp.png', (-1050, -600, 32), (-1024, -640, 20), 24)
