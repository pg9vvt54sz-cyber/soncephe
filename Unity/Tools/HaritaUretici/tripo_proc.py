# SON CEPHE - Tripo GLB -> oyun varlığı: gerçek ölçü, zemine oturtma, LOD1/LOD2, basit collider, Unity URP dokuları, FBX + JSON
# kullanım: python -I tripo_proc.py -- <girdi.glb> <ad> <hedef_yukseklik_m|L=uzunluk_m> <kategori> [lod1_tri] [lod2_tri] [col_tri]
import sys, os, json, math
import bpy, bmesh
from mathutils import Vector

ROOT = '/home/user/SonCephe/Assets/SonCephe/Art/Map/Tripo'
PREV = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'onizleme')


def tri_count(ob):
    return sum(len(p.vertices) - 2 for p in ob.data.polygons)


def decimated_copy(src, name, target, coll):
    ob = src.copy(); ob.data = src.data.copy(); ob.name = name
    coll.objects.link(ob)
    n = tri_count(ob)
    if n > target:
        m = ob.modifiers.new('dec', 'DECIMATE'); m.ratio = max(0.002, target / n); m.use_collapse_triangulate = True
        bpy.context.view_layer.objects.active = ob
        for o in bpy.context.selected_objects: o.select_set(False)
        ob.select_set(True)
        bpy.ops.object.modifier_apply(modifier='dec')
    return ob


def save_img(img, path, size=None):
    img2 = img.copy()
    if size and max(img2.size) > size:
        img2.scale(size, size)
    # biçim uzantıyla aynı olmalı: içeriği JPEG olan .png dosyasını Unity bozuk sayabilir
    img2.filepath_raw = path; img2.file_format = 'JPEG' if path.endswith('.jpg') else 'PNG'
    img2.save()
    bpy.data.images.remove(img2)


def main():
    a = sys.argv[sys.argv.index('--') + 1:]
    src, name, size_spec, cat = a[0], a[1], a[2], a[3]
    lod1_t = int(a[4]) if len(a) > 4 else 12000
    lod2_t = int(a[5]) if len(a) > 5 else 1500
    col_t = int(a[6]) if len(a) > 6 else 2500
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=src)
    meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    for o in bpy.context.selected_objects: o.select_set(False)
    for o in meshes: o.select_set(True)
    bpy.context.view_layer.objects.active = meshes[0]
    if len(meshes) > 1:
        bpy.ops.object.join()
    ob = bpy.context.view_layer.objects.active
    # clear parents (glTF importer may add empties) keeping transform
    bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM')
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    for o in list(bpy.context.scene.objects):
        if o.type != 'MESH':
            bpy.data.objects.remove(o)
    # auto-level: rotation (x, y, then z) minimising the axis-aligned bounding box volume
    if os.environ.get('SC_LEVEL', '1') == '1':
        import numpy as np
        from mathutils import Matrix
        V = np.array([v.co[:] for v in ob.data.vertices])
        if len(V) > 20000:
            V = V[np.random.default_rng(0).choice(len(V), 20000, replace=False)]
        def R(rx, ry, rz):
            cx, sx, cy, sy, cz, sz = math.cos(rx), math.sin(rx), math.cos(ry), math.sin(ry), math.cos(rz), math.sin(rz)
            Rx = np.array([[1, 0, 0], [0, cx, -sx], [0, sx, cx]]); Ry = np.array([[cy, 0, sy], [0, 1, 0], [-sy, 0, cy]])
            Rz = np.array([[cz, -sz, 0], [sz, cz, 0], [0, 0, 1]])
            return Rz @ Ry @ Rx
        def vol(M):
            P = V @ M.T; e = P.max(0) - P.min(0); return e[0] * e[1] * e[2]
        best = (vol(np.eye(3)), 0.0, 0.0, 0.0)
        for step, span in ((math.radians(3), math.radians(45)), (math.radians(0.5), math.radians(3))):
            b0 = best
            for rx in np.arange(b0[1] - span, b0[1] + span + 1e-9, step):
                for ry in np.arange(b0[2] - span, b0[2] + span + 1e-9, step):
                    v = vol(R(rx, ry, 0.0))
                    if v < best[0]:
                        best = (v, rx, ry, 0.0)
        b0 = best
        for rz in np.arange(-math.pi / 4, math.pi / 4, math.radians(0.5)):
            v = vol(R(b0[1], b0[2], rz))
            if v < best[0]:
                best = (v, b0[1], b0[2], rz)
        M3 = R(best[1], best[2], best[3])
        print('LEVEL deg', [round(math.degrees(a), 1) for a in best[1:]])
        Mb = Matrix([list(M3[0]), list(M3[1]), list(M3[2])]).to_4x4()
        ob.data.transform(Mb); ob.data.update()
    # scale to real size
    bb = [v.co.copy() for v in ob.data.vertices]
    mn = Vector((min(v.x for v in bb), min(v.y for v in bb), min(v.z for v in bb)))
    mx = Vector((max(v.x for v in bb), max(v.y for v in bb), max(v.z for v in bb)))
    dim = mx - mn
    if size_spec.startswith('L='):
        s = float(size_spec[2:]) / max(dim.x, dim.y)
    else:
        s = float(size_spec) / dim.z
    me = ob.data
    for v in me.vertices:
        v.co = Vector(((v.co.x - (mn.x + mx.x) / 2) * s, (v.co.y - (mn.y + mx.y) / 2) * s, (v.co.z - mn.z) * s))
    me.update()
    ob.name = f'{name}_LOD0'
    dims = [round(d * s, 2) for d in dim]
    coll = bpy.context.scene.collection
    # textures -> Unity URP (BaseColor, Normal, MetallicSmoothness)
    out_dir = os.path.join(ROOT, name); os.makedirs(out_dir, exist_ok=True)
    tex = {}
    mat = me.materials[0] if me.materials else None
    if mat and mat.use_nodes:
        bsdf = next((n for n in mat.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'), None)
        def img_of(sock):
            if not sock or not sock.is_linked:
                return None
            n = sock.links[0].from_node
            while n and n.type != 'TEX_IMAGE':
                ins = [i for i in n.inputs if i.is_linked]
                n = ins[0].links[0].from_node if ins else None
            return n.image if n else None
        if bsdf:
            bc = img_of(bsdf.inputs['Base Color'])
            if bc:
                p = os.path.join(out_dir, f'{name}_BaseColor.jpg'); save_img(bc, p); tex['baseColor'] = os.path.basename(p)
            nm = img_of(bsdf.inputs['Normal'])
            if nm:
                p = os.path.join(out_dir, f'{name}_Normal.jpg'); save_img(nm, p); tex['normal'] = os.path.basename(p)
            mr = img_of(bsdf.inputs['Roughness']) or img_of(bsdf.inputs['Metallic'])
            if mr:
                w, h = mr.size
                px = list(mr.pixels[:])
                out = [0.0] * len(px)
                for i in range(0, len(px), 4):
                    out[i] = px[i + 2]; out[i + 1] = px[i + 2]; out[i + 2] = px[i + 2]   # metallic (B)
                    out[i + 3] = 1.0 - px[i + 1]                                         # smoothness = 1 - roughness (G)
                im2 = bpy.data.images.new(f'{name}_MS', w, h, alpha=True)
                im2.pixels[:] = out
                p = os.path.join(out_dir, f'{name}_MetallicSmoothness.png')
                im2.filepath_raw = p; im2.file_format = 'PNG'; im2.save(); tex['metallicSmoothness'] = os.path.basename(p)
    # LODs + collider
    l1 = decimated_copy(ob, f'{name}_LOD1', lod1_t, coll)
    l2 = decimated_copy(ob, f'{name}_LOD2', lod2_t, coll)
    col = decimated_copy(ob, f'{name}_COL', col_t, coll)
    col.data.materials.clear()
    info = dict(name=name, cat=cat, dims=dims, scale=round(s, 4),
                tris={k: tri_count(o) for k, o in (('LOD0', ob), ('LOD1', l1), ('LOD2', l2), ('COL', col))},
                textures=tex, source='Tripo Studio (image/text to 3D)')
    # export FBX (textures kept as separate PNG files)
    for o in bpy.context.scene.objects:
        o.select_set(o.type == 'MESH')
    bpy.ops.export_scene.fbx(filepath=os.path.join(out_dir, f'{name}.fbx'), use_selection=True, object_types={'MESH'},
                             apply_unit_scale=True, apply_scale_options='FBX_SCALE_NONE', axis_forward='-Z', axis_up='Y',
                             path_mode='STRIP', mesh_smooth_type='FACE', bake_space_transform=True, add_leaf_bones=False)
    json.dump(info, open(os.path.join(out_dir, f'{name}.json'), 'w'), indent=1, ensure_ascii=False)
    # preview (LOD0 only)
    try:
        os.makedirs(PREV, exist_ok=True)
        for o in (l1, l2, col):
            o.hide_render = True
        sc = bpy.context.scene
        sc.render.engine = 'BLENDER_WORKBENCH'
        sh = sc.display.shading; sh.light = 'STUDIO'; sh.color_type = 'TEXTURE'; sh.show_shadows = True; sh.show_cavity = True
        sc.render.resolution_x, sc.render.resolution_y = 960, 720
        sc.world = bpy.data.worlds.new('W')
        cd = bpy.data.cameras.new('C'); cam = bpy.data.objects.new('C', cd); coll.objects.link(cam); sc.camera = cam
        R = max(dims); hgt = dims[2]
        cam.location = Vector((-R * 1.0, -R * 1.45, hgt * 0.8 + R * 0.25))
        cam.rotation_euler = (Vector((0, 0, hgt * 0.4)) - cam.location).to_track_quat('-Z', 'Y').to_euler()
        cd.lens = 32
        sc.render.filepath = os.path.join(PREV, f'tripo_{name}.png')
        bpy.ops.render.render(write_still=True)
    except Exception as e:
        print('preview failed', e)
    print('RESULT', json.dumps(info, ensure_ascii=False))


main()
