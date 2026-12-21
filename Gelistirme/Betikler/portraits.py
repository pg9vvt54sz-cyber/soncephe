import bpy, math, glob, os
from mathutils import Vector
SP = '/tmp/claude-0/s/063057783081/scratchpad'
OUT = '/home/user/SonCephe/Assets/SonCephe/Art/UI'
def g(d, pred): return [x for x in glob.glob(f'{SP}/raw/{d}/*.glb') if pred(os.path.basename(x))][0]
def setup(res_x, res_y):
    sc = bpy.context.scene
    sc.render.engine = 'CYCLES'; sc.cycles.samples = 48; sc.cycles.use_denoising = True
    sc.render.film_transparent = True; sc.render.resolution_x = res_x; sc.render.resolution_y = res_y
    sc.view_settings.view_transform = 'AgX'
    key = bpy.data.lights.new('key', 'AREA'); key.energy = 120; key.color = (1.0, 0.72, 0.45); key.size = 1.0
    ko = bpy.data.objects.new('key', key); sc.collection.objects.link(ko)
    fill = bpy.data.lights.new('fill', 'AREA'); fill.energy = 40; fill.color = (0.55, 0.68, 1.0); fill.size = 1.5
    fo = bpy.data.objects.new('fill', fill); sc.collection.objects.link(fo)
    rim = bpy.data.lights.new('rim', 'AREA'); rim.energy = 90; rim.color = (1.0, 0.6, 0.3); rim.size = 0.6
    ro = bpy.data.objects.new('rim', rim); sc.collection.objects.link(ro)
    w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True
    w.node_tree.nodes['Background'].inputs[0].default_value = (0.2, 0.18, 0.17, 1); w.node_tree.nodes['Background'].inputs[1].default_value = 0.6
    return ko, fo, ro
def aim(o, target):
    o.rotation_euler = (Vector(target) - o.location).to_track_quat('-Z', 'Y').to_euler()
def portrait(path, name, head_z, face_y=-1, zoom=0.30, arm_rest=True):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=path)
    for o in list(bpy.data.objects):
        if o.name.lower().startswith('icosphere'): bpy.data.objects.remove(o)
    arm = next((o for o in bpy.data.objects if o.type == 'ARMATURE'), None)
    if arm:
        if arm.animation_data: arm.animation_data.action = None
        arm.data.pose_position = 'POSE'
        for pb in arm.pose.bones:
            pb.rotation_mode = 'QUATERNION'; pb.rotation_quaternion = (1, 0, 0, 0); pb.location = (0, 0, 0)
        # arms down (relaxed) so they don't cross the frame
        for side, sgn in (('Left', 1), ('Right', -1)):
            b = arm.pose.bones.get(side + '_UpperArm')
            if b:
                import mathutils
                bpy.context.view_layer.update()
                M = b.matrix.copy(); h = b.head.copy()
                R = mathutils.Matrix.Rotation(math.radians(72 * sgn), 4, 'Y')
                b.matrix = mathutils.Matrix.Translation(h) @ R @ mathutils.Matrix.Translation(-h) @ M
    bpy.context.view_layer.update()
    ko, fo, ro = setup(512, 512)
    sc = bpy.context.scene
    cd = bpy.data.cameras.new('c'); cam = bpy.data.objects.new('c', cd); sc.collection.objects.link(cam); sc.camera = cam
    cd.type = 'ORTHO'; cd.ortho_scale = zoom
    tgt = Vector((0, 0, head_z))
    cam.location = Vector((0.12, -1.2 * (1 if face_y < 0 else -1), head_z + 0.02)); aim(cam, tgt)
    ko.location = Vector((0.6, -0.8, head_z + 0.5)); aim(ko, tgt)
    fo.location = Vector((-0.8, -0.6, head_z + 0.1)); aim(fo, tgt)
    ro.location = Vector((-0.3, 0.9, head_z + 0.4)); aim(ro, tgt)
    sc.render.filepath = f'{OUT}/Portraits/{name}.png'
    bpy.ops.render.render(write_still=True)
def icon(path, name, rotz=0.0, zoom=1.15, elev=0.25):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=path)
    for o in list(bpy.data.objects):
        if o.name.lower().startswith('icosphere'): bpy.data.objects.remove(o)
    meshes = [o for o in bpy.data.objects if o.type == 'MESH']
    dg = bpy.context.evaluated_depsgraph_get()
    pts = []
    for o in meshes:
        ev = o.evaluated_get(dg); me = ev.to_mesh()
        pts += [ev.matrix_world @ v.co for v in list(me.vertices)[::5]]
        ev.to_mesh_clear()
    mn = Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts))); mx = Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts)))
    c = (mn + mx) / 2; size = max(mx - mn)
    ko, fo, ro = setup(512, 256)
    sc = bpy.context.scene
    cd = bpy.data.cameras.new('c'); cam = bpy.data.objects.new('c', cd); sc.collection.objects.link(cam); sc.camera = cam
    cd.type = 'ORTHO'; cd.ortho_scale = size * zoom
    a = math.radians(rotz)
    cam.location = c + Vector((math.sin(a) * 3, -math.cos(a) * 3, elev * 3)); aim(cam, c)
    ko.location = c + Vector((1.5, -2, 2)); aim(ko, c); ko.data.energy = 300 * size * size + 60
    fo.location = c + Vector((-2, -1.5, 0.5)); aim(fo, c); fo.data.energy = 120 * size * size + 20
    ro.location = c + Vector((0, 2, 1.5)); aim(ro, c); ro.data.energy = 200 * size * size + 30
    sc.render.filepath = f'{OUT}/Icons/{name}.png'
    bpy.ops.render.render(write_still=True)

portrait(f'{SP}/raw/Assit4/Erkek.glb', 'Erkek', 0.88)
portrait(f'{SP}/Askim_repaired.glb', 'Askim', 0.885)
portrait(f'{SP}/raw/Downloads/Tererist.glb', 'Tererist', 0.88)
portrait(f'{SP}/raw/2/zombi.glb', 'Zombi', 0.9)
icon(f'{SP}/raw/Assitler/AKM.glb', 'AKM'); icon(f'{SP}/raw/Assitler/M416.glb', 'M416'); icon(f'{SP}/raw/Assit4/M16.glb', 'M16')
icon(g('Assitler', lambda n: n.startswith('B')), 'Bicak'); icon(g('Assit3', lambda n: n.startswith('El')), 'ElBombasi', rotz=20, zoom=1.2)
icon(f'{SP}/raw/Assit3/Kask.glb', 'Kask', rotz=35, zoom=1.15); icon(g('Assitler1', lambda n: not n.startswith('Araba')), 'Kopek', rotz=60, zoom=1.05)
icon(f'{SP}/raw/Assitler1/Araba.glb', 'Araba', rotz=35, zoom=1.05); icon(f'{SP}/raw/2/Ucak.glb', 'Helikopter', rotz=35, zoom=1.05)
icon(g('Downloads', lambda n: n.startswith('Patlam')), 'PatlamisAraba', rotz=35, zoom=1.05)
