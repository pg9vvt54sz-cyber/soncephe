# SON CEPHE - convert/fix all models for Unity (FBX, real-world scale, LODs, clean rigs)
import bpy, bmesh, sys, os, glob, math, json
from mathutils import Vector, Matrix

SP = '/tmp/claude-0/s/063057783081/scratchpad'
OUT = sys.argv[sys.argv.index('--') + 1]
ONLY = sys.argv[sys.argv.index('--') + 2].split(',') if len(sys.argv) > sys.argv.index('--') + 2 else None
os.makedirs(OUT, exist_ok=True)


def find(pattern_dir, test):
    return [x for x in glob.glob(f'{SP}/raw/{pattern_dir}/*.glb') if test(os.path.basename(x))][0]


SRC = {
    'Erkek': ('blend', f'{SP}/erkek_anim.blend'),
    'Askim': ('glb', f'{SP}/Askim_repaired.glb'),
    'Tererist': ('glb', f'{SP}/raw/Downloads/Tererist.glb'),
    'Zombi': ('glb', f'{SP}/raw/2/zombi.glb'),
    'Kopek': ('blend', f'{SP}/kopek_anim_fixed.blend'),
    'Araba': ('glb', f'{SP}/raw/Assitler1/Araba.glb'),
    'PatlamisAraba': ('glb', find('Downloads', lambda n: n.startswith('Patlam'))),
    'Helikopter': ('glb', f'{SP}/raw/2/Ucak.glb'),
    'YikikBina': ('glb', find('2', lambda n: n.startswith('Y'))),
    'Kask': ('glb', f'{SP}/raw/Assit3/Kask.glb'),
    'ElBombasi': ('glb', find('Assit3', lambda n: n.startswith('El'))),
    'AKM': ('glb', f'{SP}/raw/Assitler/AKM.glb'),
    'M416': ('glb', f'{SP}/raw/Assitler/M416.glb'),
    'M16': ('glb', f'{SP}/raw/Assit4/M16.glb'),
    'Bicak': ('glb', find('Assitler', lambda n: n.startswith('B'))),
}

ACTION_RENAME = {
    'Erkek': {'fire': 'Fire_Rifle', 'run': 'Run_F', 'shoot': 'Kneel_Shoot'},
    'Zombi': {'depressed.001': 'Zombie_Walk', 'defeat_03.001': 'Zombie_Death'},
    'Kopek': {'preset:quadruped:walk.001': 'Dog_Walk'},
}

# weapon reference points in ORIGINAL model space (Blender coords; muzzle toward -X, up +Z)
WEAPON = {
    'AKM': dict(length=0.88, grip=(0.07, 0, 0.125), fore=(-0.25, 0, 0.215), muzzle=(-0.5, 0, 0.245), mag=(-0.05, 0, 0.13), sight=(0.12, 0, 0.29)),
    'M416': dict(length=0.84, grip=(0.12, 0, 0.19), fore=(-0.25, 0, 0.17), muzzle=(-0.5, 0, 0.3), mag=(-0.09, 0, 0.15), sight=(-0.02, 0, 0.44)),
    'M16': dict(length=1.0, grip=(0.07, 0, 0.14), fore=(-0.25, 0, 0.21), muzzle=(-0.489, 0, 0.235), mag=(-0.04, 0, 0.13), sight=(0.1, 0, 0.347)),
    'Bicak': dict(length=0.30, grip=(0.25, 0, 0.13), fore=(0.25, 0, 0.13), muzzle=(-0.5, 0, 0.1), mag=(0.25, 0, 0.13), sight=(0, 0, 0.2)),
}
PROP_SIZE = {  # target size of the longest horizontal side / height (metres)
    'Araba': ('len', 5.9), 'PatlamisAraba': ('len', 4.8), 'Helikopter': ('len', 14.5),
    'YikikBina': ('height', 21.0), 'Kask': ('len', 0.28), 'ElBombasi': ('height', 0.11),
}
CHAR_HEIGHT = {'Erkek': 1.80, 'Askim': 1.68, 'Tererist': 1.78, 'Zombi': 1.76, 'Kopek': 0.68}
LOD = {  # decimate ratios for LOD1, LOD2
    'char': (0.22, 0.06), 'Kopek': (0.2, 0.05), 'YikikBina': (0.15, 0.03), 'Araba': (0.2, 0.05), 'PatlamisAraba': (0.15, 0.04),
    'Helikopter': (0.18, 0.05), 'weapon': (0.25, 0.07), 'Kask': (0.2, 0.06), 'ElBombasi': (0.15, 0.05),
}
report = {}


def load(name):
    kind, path = SRC[name]
    if kind == 'blend':
        bpy.ops.wm.open_mainfile(filepath=path)
    else:
        bpy.ops.wm.read_factory_settings(use_empty=True)
        bpy.ops.import_scene.gltf(filepath=path)
    for o in list(bpy.data.objects):
        if o.name.lower().startswith('icosphere') or o.type in ('EMPTY',) and o.name.startswith(('IK_', 'POLE_')):
            bpy.data.objects.remove(o)
    for o in list(bpy.data.objects):
        if o.type in ('LIGHT', 'CAMERA') or (o.type == 'MESH' and len(o.data.vertices) < 50):
            bpy.data.objects.remove(o)
    mesh = [o for o in bpy.data.objects if o.type == 'MESH'][0]
    arm = next((o for o in bpy.data.objects if o.type == 'ARMATURE'), None)
    return mesh, arm


def select_only(objs):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]


def strip_rig(mesh, arm):
    for m in list(mesh.modifiers):
        if m.type == 'ARMATURE':
            mesh.modifiers.remove(m)
    mw = mesh.matrix_world.copy()
    mesh.parent = None
    mesh.matrix_world = mw
    mesh.vertex_groups.clear()
    if arm:
        bpy.data.objects.remove(arm)


def components(bm):
    seen = set(); comps = []
    for v in bm.verts:
        if v.index in seen:
            continue
        stack = [v]; comp = []; seen.add(v.index)
        while stack:
            x = stack.pop(); comp.append(x)
            for e in x.link_edges:
                y = e.other_vert(x)
                if y.index not in seen:
                    seen.add(y.index); stack.append(y)
        comps.append(comp)
    return comps


def remove_ground_plates(mesh):
    bm = bmesh.new(); bm.from_mesh(mesh.data); bm.verts.ensure_lookup_table()
    kill = []
    for comp in components(bm):
        zs = [v.co.z for v in comp]; xs = [v.co.x for v in comp]; ys = [v.co.y for v in comp]
        if max(zs) - min(zs) < 0.012 and min(zs) < 0.015 and (max(xs) - min(xs)) > 0.3 and (max(ys) - min(ys)) > 0.2:
            kill.extend(comp)
    bmesh.ops.delete(bm, geom=list(set(kill)), context='VERTS')
    bm.to_mesh(mesh.data); bm.free()
    return len(kill)


def split_rotors(mesh):
    """separate main + tail rotor faces into their own objects with pivots at the hubs"""
    def main_sel(bm):
        faces = [f for f in bm.faces if all(v.co.z > 0.226 and v.co.x > -0.27 for v in f.verts)]
        vs = [v.co for f in faces for v in f.verts]
        hub = Vector(((max(v.x for v in vs) + min(v.x for v in vs)) / 2, (max(v.y for v in vs) + min(v.y for v in vs)) / 2, max(v.z for v in vs) - 0.01))
        return [f.index for f in faces], hub

    def tail_sel(bm):
        faces = [f for f in bm.faces if all(v.co.x < -0.33 and 0.015 < v.co.y < 0.04 and v.co.z > 0.12 for v in f.verts)]
        vs = [v.co for f in faces for v in f.verts]
        if not vs:
            return [], None
        hub = Vector(((max(v.x for v in vs) + min(v.x for v in vs)) / 2, sum(v.y for v in vs) / len(vs), (max(v.z for v in vs) + min(v.z for v in vs)) / 2))
        return [f.index for f in faces], hub

    out = {}
    for key, fn in (('Rotor_Main', main_sel), ('Rotor_Tail', tail_sel)):
        bm = bmesh.new(); bm.from_mesh(mesh.data); bm.faces.ensure_lookup_table()
        sel, pivot = fn(bm)
        bm.free()
        if not sel:
            continue
        idx = set(sel)
        select_only([mesh])
        bpy.context.tool_settings.mesh_select_mode = (False, False, True)
        for v in mesh.data.vertices: v.select = False
        for e in mesh.data.edges: e.select = False
        for p in mesh.data.polygons:
            p.select = p.index in idx
        bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.separate(type='SELECTED'); bpy.ops.object.mode_set(mode='OBJECT')
        new = [o for o in bpy.context.selected_objects if o != mesh][0]
        new.name = key
        out[key] = (tuple(round(a, 4) for a in pivot), len(idx))
    return out


def add_lods(mesh, ratios, weld=True):
    base = mesh.name
    mesh.name = base + '_LOD0'
    lods = [mesh]
    for i, r in enumerate(ratios, start=1):
        c = mesh.copy(); c.data = mesh.data.copy(); c.name = base + f'_LOD{i}'
        bpy.context.scene.collection.objects.link(c)
        if c.parent is None and mesh.parent is not None:
            c.parent = mesh.parent
        select_only([c])
        if weld:
            bm = bmesh.new(); bm.from_mesh(c.data)
            bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0008)
            bm.to_mesh(c.data); bm.free()
        d = c.modifiers.new('dec', 'DECIMATE'); d.ratio = r; d.use_collapse_triangulate = True
        with bpy.context.temp_override(object=c, active_object=c, selected_objects=[c]):
            bpy.ops.object.modifier_move_to_index(modifier='dec', index=0)
            bpy.ops.object.modifier_apply(modifier='dec')
        lods.append(c)
    return [(o.name, len(o.data.polygons)) for o in lods]


def rename_material(mesh, name):
    for slot in mesh.material_slots:
        if slot.material:
            slot.material.name = 'M_' + name
    mesh.data.name = name + '_Mesh'


def bounds(objs):
    mn = Vector((1e9,) * 3); mx = Vector((-1e9,) * 3)
    for o in objs:
        for v in o.data.vertices:
            w = o.matrix_world @ v.co
            mn = Vector(map(min, mn, w)); mx = Vector(map(max, mx, w))
    return mn, mx


def export(path, armature=False):
    kw = dict(filepath=path, use_selection=False, object_types={'ARMATURE', 'MESH', 'EMPTY'}, apply_unit_scale=True,
              apply_scale_options='FBX_SCALE_NONE', axis_forward='-Z', axis_up='Y', add_leaf_bones=False,
              path_mode='STRIP', mesh_smooth_type='FACE', use_mesh_modifiers=False, primary_bone_axis='Y',
              secondary_bone_axis='X', armature_nodetype='NULL')
    if armature:
        kw.update(bake_anim=True, bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False,
                  bake_anim_force_startend_keying=True, bake_anim_simplify_factor=0.0, bake_space_transform=False)
    else:
        kw.update(bake_anim=False, bake_space_transform=True)
    bpy.ops.export_scene.fbx(**kw)


for name in SRC:
    if ONLY and name not in ONLY:
        continue
    mesh, arm = load(name)
    info = {}
    rename_material(mesh, name)
    if name in ('Erkek', 'Askim', 'Tererist', 'Zombi', 'Kopek'):
        mesh.name = name
        arm.name = 'Armature'
        for a in list(bpy.data.actions):
            nn = ACTION_RENAME.get(name, {}).get(a.name)
            if nn:
                a.name = nn
            a.use_fake_user = True
        if arm.animation_data:
            arm.animation_data.action = None
        arm.data.pose_position = 'POSE'
        for pb in arm.pose.bones:
            pb.location = (0, 0, 0); pb.rotation_quaternion = (1, 0, 0, 0); pb.scale = (1, 1, 1)
        mn, mx = bounds([mesh])
        info['height_units'] = round(mx.z - mn.z, 4)
        info['unity_global_scale'] = round(CHAR_HEIGHT[name] / (mx.z - mn.z), 4)
        info['lods'] = add_lods(mesh, LOD['Kopek' if name == 'Kopek' else 'char'])
        info['actions'] = sorted(a.name for a in bpy.data.actions)
        export(f'{OUT}/{name}.fbx', armature=True)
    else:
        if arm:
            strip_rig(mesh, arm)
            info['rig_removed'] = True
        # bake world transform into the mesh, drop helper empties
        mw = mesh.matrix_world.copy(); mesh.parent = None
        mesh.data.transform(mw); mesh.matrix_world = Matrix.Identity(4)
        for o in list(bpy.data.objects):
            if o.type == 'EMPTY':
                bpy.data.objects.remove(o)
        mesh.name = name
        if name == 'Araba':
            info['ground_plate_verts_removed'] = remove_ground_plates(mesh)
        extra = []
        if name == 'Helikopter':
            info['rotors'] = split_rotors(mesh)
            extra = [o for o in bpy.data.objects if o.name.startswith('Rotor_')]
        if name in WEAPON:
            w = WEAPON[name]
            s = w['length'] / 1.0
            # rotate muzzle(-X) to -Y, move grip to origin, scale
            T = Matrix.Scale(s, 4) @ Matrix.Rotation(math.radians(90), 4, 'Z') @ Matrix.Translation(-Vector(w['grip']))
            mesh.data.transform(T @ mesh.matrix_world); mesh.matrix_world = Matrix.Identity(4)
            pts = {}
            for k in ('fore', 'muzzle', 'mag', 'sight'):
                b = T @ Vector(w[k])
                pts[k] = [round(-b.x, 4), round(b.z, 4), round(-b.y, 4)]  # Blender -> Unity (x,y,z)
            info['unity_points'] = pts
        else:
            mn, mx = bounds([mesh] + extra)
            mode, size = PROP_SIZE[name]
            if mode == 'len':
                s = size / max(mx.x - mn.x, mx.y - mn.y)
            else:
                s = size / (mx.z - mn.z)
            ctr = Vector(((mn.x + mx.x) / 2, (mn.y + mx.y) / 2, mn.z))
            if name == 'ElBombasi':
                ctr = Vector(((mn.x + mx.x) / 2, (mn.y + mx.y) / 2, (mn.z + mx.z) / 2))
            T = Matrix.Scale(s, 4) @ Matrix.Translation(-ctr)
            for o in [mesh] + extra:
                wm = o.matrix_world.copy()
                o.data.transform(T @ wm)
                o.matrix_world = Matrix.Identity(4)
            if extra:
                # rotors: move geometry so their origin is the hub
                for o in extra:
                    piv = T @ (Vector(info['rotors'][o.name][0]))
                    o.data.transform(Matrix.Translation(-piv)); o.location = piv
                    info['rotors'][o.name] = {'unity_pivot': [round(-piv.x, 3), round(piv.z, 3), round(-piv.y, 3)], 'faces': info['rotors'][o.name][1]}
            mn2, mx2 = bounds([mesh] + extra)
            info['size_m'] = [round(mx2.x - mn2.x, 3), round(mx2.z - mn2.z, 3), round(mx2.y - mn2.y, 3)]  # unity x,y,z
        key = 'weapon' if name in WEAPON else name
        info['lods'] = add_lods(mesh, LOD[key])
        for o in extra:
            o.parent = None
        export(f'{OUT}/{name}.fbx', armature=False)
    report[name] = info
    print('EXPORTED', name, json.dumps(info, ensure_ascii=False))

rp = f'{OUT}/_export_report.json'
full = json.load(open(rp)) if os.path.exists(rp) else {}
full.update(report)
json.dump(full, open(rp, 'w'), ensure_ascii=False, indent=1)
