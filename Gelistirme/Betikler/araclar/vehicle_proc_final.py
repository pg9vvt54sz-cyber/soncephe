# SON CEPHE - Tripo araç GLB -> sürülebilir araç varlığı (VehicleSpec sözleşmesi, Scripts/Runtime/Vehicles/VehicleSpec.cs)
# kullanım (Blender 5 bpy modülü olan Python):
#   python -I vehicle_proc.py -- inspect <girdi_meshopt_cozulmus.glb> <Ad|ayar.json> <cikis_klasoru>
#   python -I vehicle_proc.py -- build   <girdi_meshopt_cozulmus.glb> <Ad|ayar.json>
#   python -I vehicle_proc.py -- preview <Ad> <cikis.jpg> "ex,ey,ez:tx,ty,tz:lens"   (build'in .blend çıktısından Cycles önizleme)
# Girdi: Tripo Studio text-to-3D GLB (EXT_meshopt sıkıştırması önce gltf-transform ile çözülür).
# Ayarlar aşağıdaki CONFIGS sözlüğünde (tekerlek/kule/pervane konumları ölçülerek belirlendi).
# Blender uzayında araç önü -Y, yukarı +Z. Unity'ye çevrim: U(x,y,z) = (-x, z, -y) (FBX axis_forward=-Z, axis_up=Y, bake).
import sys, os, json, math
import bpy, bmesh
import numpy as np
from mathutils import Vector, Matrix

ART = '/home/user/SonCephe/Assets/SonCephe/Art/Models/Araclar'
PREV_DIR = '/home/user/SonCephe/Belgeler/Onizleme'
HERE = os.path.dirname(os.path.abspath(__file__))


def U(v):
    return {'x': round(-v[0], 3), 'y': round(v[2], 3), 'z': round(-v[1], 3)}


def B(u):  # Unity -> Blender
    return Vector((-u[0], -u[2], u[1]))


def tri_count(ob):
    return sum(len(p.vertices) - 2 for p in ob.data.polygons)


def select_only(ob):
    for o in bpy.context.selected_objects:
        o.select_set(False)
    ob.select_set(True)
    bpy.context.view_layer.objects.active = ob


def decimate(ob, target):
    n = tri_count(ob)
    if n > target:
        m = ob.modifiers.new('dec', 'DECIMATE'); m.ratio = max(0.002, target / n); m.use_collapse_triangulate = True
        select_only(ob); bpy.ops.object.modifier_apply(modifier='dec')
    return ob


def copy_ob(src, name):
    ob = src.copy(); ob.data = src.data.copy(); ob.name = name; ob.data.name = name
    bpy.context.scene.collection.objects.link(ob)
    return ob


# ---------------------------------------------------------------- load + normalise
def load(src, cfg):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=src)
    meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    for o in bpy.context.selected_objects: o.select_set(False)
    for o in meshes: o.select_set(True)
    bpy.context.view_layer.objects.active = meshes[0]
    if len(meshes) > 1:
        bpy.ops.object.join()
    ob = bpy.context.view_layer.objects.active
    bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM')
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    for o in list(bpy.context.scene.objects):
        if o.type != 'MESH':
            bpy.data.objects.remove(o)
    me = ob.data
    V = np.array([v.co[:] for v in me.vertices])
    # level (min AABB volume over small x/y tilts), then z rotation from config
    if cfg.get('level', True):
        S = V[np.random.default_rng(0).choice(len(V), min(20000, len(V)), replace=False)]
        def Rm(rx, ry):
            cx, sx, cy, sy = math.cos(rx), math.sin(rx), math.cos(ry), math.sin(ry)
            return np.array([[cy, 0, sy], [0, 1, 0], [-sy, 0, cy]]) @ np.array([[1, 0, 0], [0, cx, -sx], [0, sx, cx]])
        def vol(M):
            P = S @ M.T; e = P.max(0) - P.min(0); return e[0] * e[1] * e[2]
        best = (vol(np.eye(3)), 0.0, 0.0)
        for step, span in ((math.radians(1), math.radians(8)), (math.radians(0.2), math.radians(1))):
            b0 = best
            for rx in np.arange(b0[1] - span, b0[1] + span + 1e-9, step):
                for ry in np.arange(b0[2] - span, b0[2] + span + 1e-9, step):
                    v = vol(Rm(rx, ry))
                    if v < best[0] * 0.999:
                        best = (v, rx, ry)
        print('LEVEL deg', round(math.degrees(best[1]), 2), round(math.degrees(best[2]), 2))
        V = V @ Rm(best[1], best[2]).T
    rx, ry, rz = [math.radians(a) for a in cfg.get('rot', [0.0, 0.0, cfg.get('rotz', 0.0)])]
    cz, sz, cx, sx, cy, sy = math.cos(rz), math.sin(rz), math.cos(rx), math.sin(rx), math.cos(ry), math.sin(ry)
    Rz = np.array([[cz, -sz, 0], [sz, cz, 0], [0, 0, 1]]); Rx = np.array([[1, 0, 0], [0, cx, -sx], [0, sx, cx]])
    Ry = np.array([[cy, 0, sy], [0, 1, 0], [-sy, 0, cy]])
    V = V @ (Ry @ Rx @ Rz).T
    mn, mx = V.min(0), V.max(0)
    dim = mx - mn
    sc = cfg['length'] / dim[1]
    V = np.stack([(V[:, 0] - (mn[0] + mx[0]) / 2) * sc, (V[:, 1] - (mn[1] + mx[1]) / 2) * sc, (V[:, 2] - mn[2]) * sc], 1)
    me.vertices.foreach_set('co', V.ravel())
    me.update()
    print('DIMS', np.round(V.max(0) - V.min(0), 3).tolist(), 'tris', tri_count(ob))
    return ob, V


# ---------------------------------------------------------------- inspect
def contact_clusters(V, zmax=0.06):
    P = V[V[:, 2] < zmax]
    out = []
    for side in (1, -1):
        Q = P[P[:, 0] * side > 0]
        if len(Q) == 0:
            continue
        ys = np.sort(Q[:, 1]); groups = [[ys[0]]]
        for y in ys[1:]:
            if y - groups[-1][-1] > 0.25: groups.append([y])
            else: groups[-1].append(y)
        for g in groups:
            m = (Q[:, 1] >= g[0]) & (Q[:, 1] <= g[-1])
            out.append(dict(side=side, y0=round(g[0], 3), y1=round(g[-1], 3), n=int(m.sum()),
                            x0=round(float(Q[m, 0].min()), 3), x1=round(float(Q[m, 0].max()), 3)))
    return out


def setup_render(res=(1280, 720), engine='BLENDER_WORKBENCH'):
    sc = bpy.context.scene
    sc.render.engine = engine
    sc.render.resolution_x, sc.render.resolution_y = res
    if engine == 'BLENDER_WORKBENCH':
        sh = sc.display.shading; sh.light = 'STUDIO'; sh.color_type = 'TEXTURE'; sh.show_shadows = False; sh.show_cavity = True
    if not sc.world:
        sc.world = bpy.data.worlds.new('W')
    return sc


def cam_shot(path, loc, target, lens=35, ortho=None):
    sc = bpy.context.scene
    cd = bpy.data.cameras.new('C'); cam = bpy.data.objects.new('C', cd); sc.collection.objects.link(cam); sc.camera = cam
    cam.location = Vector(loc)
    cam.rotation_euler = (Vector(target) - cam.location).to_track_quat('-Z', 'Y').to_euler()
    if ortho:
        cd.type = 'ORTHO'; cd.ortho_scale = ortho
    else:
        cd.lens = lens
    cd.clip_end = 1000
    sc.render.filepath = path
    bpy.ops.render.render(write_still=True)
    bpy.data.objects.remove(cam)


def grid_lines(V):
    # thin reference rods every 1 m along y at ground, and z ruler
    mn, mx = V.min(0), V.max(0)
    for y in np.arange(math.floor(mn[1]), math.ceil(mx[1]) + 1, 1.0):
        bpy.ops.mesh.primitive_cube_add(size=1, location=(0, y, -0.02))
        o = bpy.context.active_object; o.scale = (mx[0] - mn[0] + 2, 0.02 if y % 5 else 0.06, 0.02); o.name = 'grid'
    for z in np.arange(0, math.ceil(mx[2]) + 1, 0.5):
        bpy.ops.mesh.primitive_cube_add(size=1, location=(mx[0] + 0.5, mn[1] - 0.5, z))
        o = bpy.context.active_object; o.scale = (0.02, 0.6 if z % 1 == 0 else 0.3, 0.02); o.name = 'grid'


def inspect(src, cfg, out):
    os.makedirs(out, exist_ok=True)
    ob, V = load(src, cfg)
    cl = contact_clusters(V)
    for c in cl: print('CONTACT', c)
    mx = V.max(0); L = max(mx[1] * 2, mx[0] * 2)
    # side profile slices for wheel radius estimation: for each contact cluster report y-extent at heights
    grid_lines(V)
    setup_render((1600, 900))
    n = cfg['id']
    cam_shot(f'{out}/{n}_side.png', (mx[0] + 60, 0, mx[2] / 2), (0, 0, mx[2] / 2), ortho=L * 1.05)
    cam_shot(f'{out}/{n}_top.png', (0, 0, 80), (0, 0.001, 0), ortho=L * 1.05)
    cam_shot(f'{out}/{n}_front.png', (0, -80, mx[2] / 2), (0, 0, mx[2] / 2), ortho=max(mx[0] * 2, mx[2]) * 1.1)
    cam_shot(f'{out}/{n}_34.png', (L * 0.9, -L * 1.1, L * 0.5), (0, 0, mx[2] * 0.4), lens=40)
    np.save(f'{out}/{n}_V.npy', V.astype(np.float32))


# ---------------------------------------------------------------- build helpers
def delete_faces(ob, pred):
    me = ob.data
    bm = bmesh.new(); bm.from_mesh(me)
    kill = [f for f in bm.faces if pred(f.calc_center_median())]
    bmesh.ops.delete(bm, geom=kill, context='FACES')
    loose = [v for v in bm.verts if not v.link_faces]
    bmesh.ops.delete(bm, geom=loose, context='VERTS')
    bm.to_mesh(me); bm.free(); me.update()
    return len(kill)


def parts_material(cfg):
    n = cfg['id']; name = f'{n}_Parca'
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.use_nodes = True
    nt = m.node_tree; bsdf = nt.nodes.get('Principled BSDF')
    img = bpy.data.images.load(os.path.join(ART, n, f'{name}_BaseColor.png'))
    t = nt.nodes.new('ShaderNodeTexImage'); t.image = img
    nt.links.new(t.outputs['Color'], bsdf.inputs['Base Color'])
    bsdf.inputs['Roughness'].default_value = 0.7
    return m


def uv_set(bm, uvl, face, uvs):
    for loop, uv in zip(face.loops, uvs):
        loop[uvl].uv = uv


def make_wheel(name, center, r, w, cfg, mat, seg=28, offsets=(0.0,)):
    """Tire(s) + recessed rim. Mesh in local space (pivot = centre, axle = X). offsets: twin tyres on one axle."""
    bm = bmesh.new(); uvl = bm.loops.layers.uv.new('UVMap')
    for off in offsets:
        _tire(bm, uvl, off, r, w, cfg, seg)
    if len(offsets) > 1:   # axle tube between twin tyres
        add_cyl(bm, Vector((0, 0, 0)), r * 0.18, abs(offsets[-1] - offsets[0]), 'X', 12)
        for f in bm.faces:
            for l in f.loops:
                if not l[uvl].uv.length:
                    l[uvl].uv = (0.2, 0.75)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    me.materials.append(mat)
    for p in me.polygons: p.use_smooth = True
    ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob)
    ob.location = Vector(center)
    return ob


def _tire(bm, uvl, off, r, w, cfg, seg):
    rr = r * cfg.get('rim_ratio', 0.62)
    hw = w / 2
    # profile rings (x, radius): outer tread shoulder rounding, sidewall down to rim, rim dish inset
    prof = [(-hw * 0.55, rr * 0.98), (-hw, r * 0.86), (-hw * 0.92, r * 0.97), (-hw * 0.7, r), (hw * 0.7, r), (hw * 0.92, r * 0.97),
            (hw, r * 0.86), (hw * 0.55, rr * 0.98)]
    rings = []
    for (x, rad) in prof:
        ring = []
        for i in range(seg):
            a = 2 * math.pi * i / seg
            ring.append(bm.verts.new((x + off, rad * math.cos(a), rad * math.sin(a))))
        rings.append(ring)
    # side discs (rim faces) at both ends, inset
    def disc(x, sign):
        c = bm.verts.new((x + off, 0, 0))
        ring = [bm.verts.new((x + off, rr * 0.98 * math.cos(2 * math.pi * i / seg), rr * 0.98 * math.sin(2 * math.pi * i / seg))) for i in range(seg)]
        return c, ring
    for k in range(len(rings) - 1):
        a, b = rings[k], rings[k + 1]
        for i in range(seg):
            j = (i + 1) % seg
            f = bm.faces.new((a[i], a[j], b[j], b[i]))
            # tread region (rings 3-4) -> tread tile; sidewalls -> disc region radial mapping
            if 2 <= k <= 4:
                u0, u1 = i / seg * 0.5, (i + 1) / seg * 0.5
                va, vb = {2: (0.02, 0.1), 3: (0.1, 0.4), 4: (0.4, 0.48)}[k]
                uv_set(bm, uvl, f, [(u0, va), (u1, va), (u1, vb), (u0, vb)])
            else:
                uvs = []
                for v in (a[i], a[j], b[j], b[i]):
                    rad = math.hypot(v.co.y, v.co.z) / r
                    ang = math.atan2(v.co.z, v.co.y)
                    uvs.append((0.75 + 0.245 * rad * math.cos(ang), 0.25 + 0.245 * rad * math.sin(ang)))
                uv_set(bm, uvl, f, uvs)
    for x, sign, inner in ((-hw * 0.35, -1, rings[0]), (hw * 0.35, 1, rings[-1])):
        c, ring = disc(x, sign)
        for i in range(seg):
            j = (i + 1) % seg
            f = bm.faces.new((inner[i], inner[j], ring[j], ring[i]))
            uvs = [(0.75 + 0.245 * 0.6 * math.cos(math.atan2(v.co.z, v.co.y)), 0.25 + 0.245 * 0.6 * math.sin(math.atan2(v.co.z, v.co.y))) for v in (inner[i], inner[j], ring[j], ring[i])]
            uv_set(bm, uvl, f, uvs)
            f2 = bm.faces.new((c, ring[i], ring[j]) if sign > 0 else (c, ring[j], ring[i]))
            uvs = []
            for v in f2.verts:
                rad = math.hypot(v.co.y, v.co.z) / r; ang = math.atan2(v.co.z, v.co.y)
                uvs.append((0.75 + 0.245 * rad * math.cos(ang), 0.25 + 0.245 * rad * math.sin(ang)))
            uv_set(bm, uvl, f2, uvs)


def box_uv_region(bm, uvl, region, scale=1.0):
    u0, v0, u1, v1 = region
    for f in bm.faces:
        n = f.normal
        ax = max(range(3), key=lambda i: abs(n[i]))
        for l in f.loops:
            co = l.vert.co
            p = [co[i] for i in range(3) if i != ax]
            l[uvl].uv = (u0 + (u1 - u0) * ((p[0] * scale) % 1.0), v0 + (v1 - v0) * ((p[1] * scale) % 1.0))


def make_part(name, build, mat, region, origin):
    bm = bmesh.new()
    build(bm)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    uvl = bm.loops.layers.uv.new('UVMap')
    box_uv_region(bm, uvl, region, 0.8)
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    me.materials.append(mat)
    ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob)
    ob.location = Vector(origin)
    return ob


def add_box(bm, c, s, rot=None):
    r = bmesh.ops.create_cube(bm, size=1.0)
    M = Matrix.Diagonal((s[0], s[1], s[2], 1.0))
    if rot: M = rot @ M
    bmesh.ops.transform(bm, matrix=Matrix.Translation(c) @ M, verts=r['verts'])


def add_cyl(bm, c, rad, depth, axis='Y', seg=16, rad2=None):
    r = bmesh.ops.create_cone(bm, cap_ends=True, segments=seg, radius1=rad, radius2=rad2 if rad2 is not None else rad, depth=depth)
    rot = {'X': Matrix.Rotation(math.pi / 2, 4, 'Y'), 'Y': Matrix.Rotation(math.pi / 2, 4, 'X'), 'Z': Matrix.Identity(4)}[axis]
    bmesh.ops.transform(bm, matrix=Matrix.Translation(c) @ rot, verts=r['verts'])


def make_turret(cfg, mat):
    t = cfg['turret']; pv = Vector(t['pivot_b'])   # ring centre (Blender)
    def kule(bm):
        add_cyl(bm, Vector((0, 0, 0.06)), 0.55, 0.12, 'Z', 24)              # ring
        add_cyl(bm, Vector((0, 0, 0.16)), 0.42, 0.10, 'Z', 20)              # traverse plate
        # gun shield (front = -Y), slightly raked
        add_box(bm, Vector((0, -0.42, 0.55)), (0.95, 0.04, 0.62), Matrix.Rotation(math.radians(-12), 4, 'X'))
        add_box(bm, Vector((0.5, -0.25, 0.5)), (0.04, 0.4, 0.5))
        add_box(bm, Vector((-0.5, -0.25, 0.5)), (0.04, 0.4, 0.5))
        add_box(bm, Vector((0, 0.05, 0.36)), (0.12, 0.12, 0.4))             # pintle post
        add_box(bm, Vector((0.2, 0.25, 0.34)), (0.25, 0.2, 0.2))            # ammo can
    kule = make_part('Kule', kule, mat, (0.02, 0.52, 0.48, 0.98), pv)
    gp = Vector(t['gun_rel'])          # trunnion relative to ring centre
    def namlu(bm):
        add_box(bm, Vector((0, 0.18, 0)), (0.16, 0.7, 0.18))                # receiver (rear = +Y)
        add_box(bm, Vector((0, 0.6, -0.02)), (0.05, 0.18, 0.1))             # spade grips
        add_cyl(bm, Vector((0, -0.55, 0.02)), 0.045, 1.0, 'Y', 12)          # barrel
        add_cyl(bm, Vector((0, -1.0, 0.02)), 0.06, 0.12, 'Y', 12)           # muzzle brake
        add_box(bm, Vector((0.14, 0.1, -0.02)), (0.12, 0.25, 0.12))         # feed tray / box
    nam = make_part('Namlu', namlu, mat, (0.02, 0.52, 0.48, 0.98), pv + gp)
    nam.parent = kule; nam.location = gp
    return kule, nam


def make_prop(name, pos, rad, mat, blades=6, hub_r=0.6):
    """Swept, twisted turboprop blades + hub ring. Pivot = hub, spin axis = Blender Y (Unity Z). Front = -Y."""
    bm = bmesh.new(); uvl = bm.loops.layers.uv.new('UVMap')
    add_cyl(bm, Vector((0, -0.025, 0)), hub_r, 0.45, 'Y', 24)
    for f in bm.faces:
        for l in f.loops: l[uvl].uv = (0.6, 0.6)
    secs = 7
    for k in range(blades):
        a = 2 * math.pi * k / blades
        sd = Vector((math.cos(a), 0, math.sin(a)))           # span direction
        td = Vector((-math.sin(a), 0, math.cos(a)))          # rotation direction
        rings = []
        for i in range(secs):
            t = i / (secs - 1)
            rr = hub_r * 0.9 + (rad - hub_r * 0.9) * t
            chord = 0.55 * (1 - 0.55 * t * t) + 0.08
            beta = math.radians(48 - 30 * t)
            sweep = 0.35 * t * t
            cdir = td * math.cos(beta) + Vector((0, -1, 0)) * math.sin(beta)
            ndir = td.cross(sd) if False else (cdir.cross(sd)).normalized()
            thick = 0.06 * (1 - 0.6 * t)
            c = sd * rr + Vector((0, sweep, 0)) + td * (0.12 * t)
            pts = [c - cdir * chord * 0.35, c + ndir * thick, c + cdir * chord * 0.65, c - ndir * thick * 0.4]
            rings.append([bm.verts.new(p) for p in pts])
        for i in range(secs - 1):
            for j in range(4):
                f = bm.faces.new((rings[i][j], rings[i][(j + 1) % 4], rings[i + 1][(j + 1) % 4], rings[i + 1][j]))
                for l in f.loops:
                    tt = (math.hypot(l.vert.co.x, l.vert.co.z) - hub_r * 0.9) / (rad - hub_r * 0.9)
                    l[uvl].uv = (0.52 + 0.46 * min(max(tt, 0), 1), 0.75)
        f = bm.faces.new(list(reversed(rings[-1])))
        for l in f.loops: l[uvl].uv = (0.97, 0.75)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    me.materials.append(mat)
    ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob)
    ob.location = Vector(pos)
    return ob


def split_off(ob, pred, name, pivot):
    """Move faces matching pred into a new object whose origin is pivot (keeps body UVs/material)."""
    part = copy_ob(ob, name)
    delete_faces(part, lambda p: not pred(p))
    delete_faces(ob, pred)
    part.data.transform(Matrix.Translation(-Vector(pivot)))
    part.location = Vector(pivot)
    return part


# ---------------------------------------------------------------- textures
def find_img(sock):
    if not sock or not sock.is_linked: return None
    n = sock.links[0].from_node
    while n and n.type != 'TEX_IMAGE':
        ins = [i for i in n.inputs if i.is_linked]
        n = ins[0].links[0].from_node if ins else None
    return n.image if n else None


def img_np(img):
    w, h = img.size
    a = np.empty(w * h * 4, dtype=np.float32); img.pixels.foreach_get(a)
    return a.reshape(h, w, 4)


def save_np(arr, path, alpha=True):
    from PIL import Image
    a = np.clip(arr, 0, 1)
    a = (a[::-1] * 255 + 0.5).astype(np.uint8)
    Image.fromarray(a if alpha else a[..., :3], 'RGBA' if alpha else 'RGB').save(path)


def export_textures(ob, cfg, out_dir, size):
    n = cfg['id']; tex = {}
    mat = ob.data.materials[0]
    bsdf = next(x for x in mat.node_tree.nodes if x.type == 'BSDF_PRINCIPLED')
    bc = find_img(bsdf.inputs['Base Color']); nm = find_img(bsdf.inputs['Normal'])
    mr = find_img(bsdf.inputs['Roughness']) or find_img(bsdf.inputs['Metallic'])
    def rs(img):
        if max(img.size) > size:
            img = img.copy(); img.scale(size, size)
        return img
    bca = None
    if bc:
        bca = img_np(rs(bc)); save_np(bca, f'{out_dir}/{n}_BaseColor.png', alpha=False); tex['baseColor'] = f'{n}_BaseColor.png'
    if nm:
        save_np(img_np(rs(nm)), f'{out_dir}/{n}_Normal.png', alpha=False); tex['normal'] = f'{n}_Normal.png'
    if mr:
        a = img_np(rs(mr)); ms = np.stack([a[..., 2], a[..., 2], a[..., 2], 1.0 - a[..., 1]], -1)
        save_np(ms, f'{out_dir}/{n}_MetallicSmoothness.png'); tex['metallicSmoothness'] = f'{n}_MetallicSmoothness.png'
    # burnt wreck texture: soot, char and rust over the body albedo (sRGB image values)
    if bca is not None:
        h, w = bca.shape[:2]
        rng = np.random.default_rng(5)
        def noise(cells):
            g = rng.random((cells + 1, cells + 1)).astype(np.float32)
            from PIL import Image
            im = Image.fromarray((g * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC)
            return np.asarray(im, dtype=np.float32) / 255.0
        nz = noise(8) * 0.5 + noise(32) * 0.3 + noise(128) * 0.2
        lum = bca[..., :3].mean(-1, keepdims=True)
        char = np.array([0.06, 0.055, 0.05]); rust = np.array([0.32, 0.16, 0.08]); ash = np.array([0.35, 0.33, 0.3])
        out = lum * 0.35 + char * 0.65
        out = np.where((nz > 0.62)[..., None], out * 0.4 + rust * 0.6 * (0.7 + 0.6 * nz[..., None]), out)
        out = np.where((nz < 0.25)[..., None], out * 0.5 + ash * 0.5, out)
        save_np(np.concatenate([out, np.ones((h, w, 1))], -1), f'{out_dir}/{n}_Enkaz_BaseColor.png', alpha=False)
        tex['enkazBaseColor'] = f'{n}_Enkaz_BaseColor.png'
    return tex


# ---------------------------------------------------------------- build
def build(src, cfg):
    n = cfg['id']; out_dir = os.path.join(ART, n); os.makedirs(out_dir, exist_ok=True)
    ob, V = load(src, cfg)
    ob.name = f'{n}_LOD0'; ob.data.name = f'{n}_LOD0'
    body_mat = ob.data.materials[0]
    tex = export_textures(ob, cfg, out_dir, cfg.get('tex', 2048))
    body_mat.name = f'{n}_Govde'
    # parts atlas
    rim = cfg.get('rim_rgb', '80,86,58')
    parts_atlas(out_dir, n, rim)
    pmat = parts_material(cfg)
    tex_parts = {'baseColor': f'{n}_Parca_BaseColor.png', 'normal': f'{n}_Parca_Normal.png', 'metallicSmoothness': f'{n}_Parca_MetallicSmoothness.png'}
    # remove fused geometry: wheels, props, gun
    removed = {}
    split_parts = []
    t = cfg.get('turret')
    if t and t.get('mode') == 'split':
        kb, nb = t['kule_box'], t['namlu_box']
        inb = lambda p, b: all(b[0][i] <= p[i] <= b[1][i] for i in range(3))
        nam = split_off(ob, lambda p: inb(p, nb), 'Namlu', t['gun_pivot_b'])
        kule = split_off(ob, lambda p: inb(p, kb), 'Kule', t['pivot_b'])
        decimate(nam, t.get('namlu_tris', 3000)); decimate(kule, t.get('kule_tris', 8000))
        nam.parent = kule; nam.location = Vector(t['gun_pivot_b']) - Vector(t['pivot_b'])
        split_parts = [kule, nam]
        print('SPLIT tris kule', tri_count(kule), 'namlu', tri_count(nam))
    for wh in cfg['wheels']:
        c = Vector(wh['c']); cut_r = wh['r'] * cfg.get('cut_scale', 1.03)
        for (x0, x1) in wh['bands']:
            removed[wh['name']] = removed.get(wh['name'], 0) + delete_faces(
                ob, lambda p, c=c, r=cut_r, x0=x0, x1=x1: x0 <= p.x <= x1 and (p.y - c.y) ** 2 + (p.z - c.z) ** 2 <= r * r)
    for bx in cfg.get('cut_boxes', []):
        lo, hi = Vector(bx[0]), Vector(bx[1])
        removed['box'] = removed.get('box', 0) + delete_faces(ob, lambda p, lo=lo, hi=hi: all(lo[i] <= p[i] <= hi[i] for i in range(3)))
    hubs = [Vector(pr['tip']) for pr in cfg.get('props', [])]
    for pr in cfg.get('props', []):
        tip = Vector(pr['tip']); others = [h for h in hubs if (h - tip).length > 0.1]; R = pr['cut_R']
        def pp(p, tip=tip, others=others, R=R):
            dy = p.y - tip.y; d = math.hypot(p.x - tip.x, p.z - tip.z)
            if any(math.hypot(p.x - h.x, p.z - h.z) < 1.3 for h in others):
                return False
            return ((0.35 <= dy <= 0.95 and 0.62 <= d <= R) or (0.95 < dy <= 1.15 and 0.85 <= d <= R)
                    or (1.15 < dy <= 1.9 and 1.35 <= d <= R))
        removed[pr['name']] = delete_faces(ob, pp)
    print('REMOVED', removed)
    decimate(ob, cfg.get('lod0', 40000))
    for p in ob.data.polygons: p.use_smooth = False
    # wheels / turret / props
    wheels = []
    for wh in cfg['wheels']:
        w = make_wheel(wh['name'], wh['c'], wh['r'], wh['w'], cfg, pmat, offsets=wh.get('offsets', [0.0]))
        wheels.append(w)
    extras = list(split_parts)
    if t and t.get('mode') != 'split':
        extras += list(make_turret(cfg, pmat))
    for pr in cfg.get('props', []):
        extras.append(make_prop(pr['name'], pr['c'], pr['r'], pmat, pr.get('blades', 6)))
    # LODs
    l1 = decimate(copy_ob(ob, f'{n}_LOD1'), int(tri_count(ob) * 0.25))
    l2 = decimate(copy_ob(ob, f'{n}_LOD2'), int(tri_count(ob) * 0.06))
    # convex collider from body (clamped above wheel bottoms so it never drags on the ground)
    zc = cfg.get('col_zmin', 0.4)
    P = np.array([v.co[:] for v in l1.data.vertices])
    if cfg.get('col_box'):
        lo, hi = np.array(cfg['col_box'][0]), np.array(cfg['col_box'][1])
        P = P[np.all((P >= lo) & (P <= hi), 1)]
    P[:, 2] = np.maximum(P[:, 2], zc)
    bm = bmesh.new()
    for p in P: bm.verts.new(p)
    hull = bmesh.ops.convex_hull(bm, input=bm.verts)
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
    me = bpy.data.meshes.new(f'{n}_COL'); bm.to_mesh(me); bm.free()
    col = bpy.data.objects.new(f'{n}_COL', me); bpy.context.scene.collection.objects.link(col)
    bpy.ops.object.select_all(action='DESELECT')
    decimate(col, 240)
    select_only(col); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.mesh.convex_hull(); bpy.ops.mesh.quads_convert_to_tris(); bpy.ops.object.mode_set(mode='OBJECT')
    if tri_count(col) > 255:
        decimate(col, 200)
    # wreck: body (LOD1 level) + charred rims, lowered onto the ground, noise-deformed
    enk = decimate(copy_ob(ob, f'{n}_Enkaz'), cfg.get('enkaz_tris', 6000))
    drop = cfg.get('enkaz_drop', 0.0)
    rng = np.random.default_rng(3)
    me = enk.data
    Pv = np.array([v.co[:] for v in me.vertices])
    k = rng.normal(size=(6, 3)); ph = rng.random(6) * 6.28
    d = sum(np.sin(Pv @ k[i] * 0.9 + ph[i])[:, None] * rng.normal(size=3) * 0.05 for i in range(6))
    Pv = Pv + d; Pv[:, 2] -= drop
    Pv[:, 2] = np.maximum(Pv[:, 2], 0.0)
    me.vertices.foreach_set('co', Pv.ravel()); me.update()
    em = bpy.data.materials.new(f'{n}_Enkaz'); em.use_nodes = True
    if tex.get('enkazBaseColor'):
        nt = em.node_tree; t = nt.nodes.new('ShaderNodeTexImage'); t.image = bpy.data.images.load(f'{out_dir}/{tex["enkazBaseColor"]}')
        nt.links.new(t.outputs['Color'], nt.nodes['Principled BSDF'].inputs['Base Color'])
    me.materials.clear(); me.materials.append(em)
    for sp in split_parts:    # burnt turret / gun stay on the wreck
        cp = copy_ob(sp, 'tmp_sp'); cp.parent = None; cp.matrix_world = sp.matrix_world.copy()
        decimate(cp, 1500); cp.data.materials.clear(); cp.data.materials.append(em)
        select_only(cp); bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
        cp.data.transform(Matrix.Translation((0, 0, -drop)))
        cp.select_set(True); enk.select_set(True); bpy.context.view_layer.objects.active = enk
        bpy.ops.object.join()
    for wh in (cfg['wheels'] if cfg.get('enkaz_rims', True) else []):
        rim = make_wheel('tmp_rim', wh['c'], wh['r'] * cfg.get('rim_ratio', 0.62), wh['w'] * 0.5, cfg, em, seg=12, offsets=wh.get('offsets', [0.0]))
        rim.location.z = wh['r'] * cfg.get('rim_ratio', 0.62)
        rim.location.z = max(rim.location.z, wh['c'][2] - drop)
        select_only(rim); bpy.ops.object.transform_apply(location=True)
        rim.select_set(True); enk.select_set(True); bpy.context.view_layer.objects.active = enk
        bpy.ops.object.join()
    # spec JSON (Unity space)
    tris = {'LOD0': tri_count(ob), 'LOD1': tri_count(l1), 'LOD2': tri_count(l2), 'COL': tri_count(col), 'Enkaz': tri_count(enk),
            'Teker': tri_count(wheels[0]) if wheels else 0, 'parca': sum(tri_count(e) for e in extras)}
    bbV = np.array([v.co[:] for v in ob.data.vertices])
    allV = np.concatenate([bbV] + [np.array([(w.matrix_world @ v.co)[:] for v in w.data.vertices]) for w in wheels + extras])
    mn, mx = allV.min(0), allV.max(0)
    spec = dict(id=n, displayName=cfg['displayName'], kind=cfg['kind'], mass=cfg['mass'],
                size={'x': round(mx[0] - mn[0], 3), 'y': round(mx[2] - mn[2], 3), 'z': round(mx[1] - mn[1], 3)},
                centerOfMass=U(cfg['com_b']), maxHealth=cfg['maxHealth'], fuelCapacity=cfg['fuelCapacity'],
                fuelPerKm=cfg['fuelPerKm'], maxSpeedKmh=cfg['maxSpeedKmh'], enginePower=cfg['enginePower'],
                wheels=[dict(name=w['name'], pos=U(w['c']), radius=w['r'], width=w['w'], steer=w['steer'], drive=w['drive']) for w in cfg['wheels']],
                seats=[dict(role=s['role'], pos=U(s['pos_b']), yaw=s.get('yaw', 0.0), exit=U(s['exit_b']), exposed=s.get('exposed', False)) for s in cfg['seats']],
                rotors=[dict(name=p['name'], pivot=U(p['c']), axis={'x': 0, 'y': 0, 'z': 1}, maxRpm=p.get('rpm', 1100)) for p in cfg.get('props', [])],
                turretPivot=U(cfg['turret']['pivot_b']) if cfg.get('turret') else {'x': 0, 'y': 0, 'z': 0},
                muzzle=U(cfg['turret']['muzzle_b']) if cfg.get('turret') else {'x': 0, 'y': 0, 'z': 0},
                weaponId=cfg.get('weaponId', ''), cameraOffset=cfg['cameraOffset'], smokePoint=U(cfg['smoke_b']))
    for k2, v2 in cfg.get('extra_points', {}).items():
        spec[k2] = U(v2)
    spec['materials'] = {f'{n}_Govde': tex, f'{n}_Parca': tex_parts, f'{n}_Enkaz': {'baseColor': tex.get('enkazBaseColor', ''), 'normal': tex.get('normal', '')}}
    spec['tris'] = tris
    spec['source'] = 'Tripo Studio text-to-3D (HD) + Blender işleme (Tools/HaritaUretici/vehicle_proc.py); tekerlek/kule/pervane prosedürel'
    json.dump(spec, open(f'{out_dir}/{n}.json', 'w'), indent=1, ensure_ascii=False)
    # export
    for o in bpy.context.scene.objects:
        o.select_set(o.type == 'MESH')
    bpy.ops.export_scene.fbx(filepath=f'{out_dir}/{n}.fbx', use_selection=True, object_types={'MESH'},
                             apply_unit_scale=True, apply_scale_options='FBX_SCALE_NONE', axis_forward='-Z', axis_up='Y',
                             path_mode='STRIP', mesh_smooth_type='FACE', bake_space_transform=True, add_leaf_bones=False)
    print('RESULT', json.dumps({'id': n, 'tris': tris, 'size': spec['size']}))
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(cfg['work'], f'{n}.blend'))



# ---------------------------------------------------------------- parts atlas (tekerlek/silah/pervane dokusu)
N = 1024; H = N // 2


def noise(n, cells, seed):
    r = np.random.default_rng(seed)
    g = r.random((cells + 1, cells + 1))
    x = np.linspace(0, cells, n, endpoint=False)
    i = x.astype(int); f = x - i; f = f * f * (3 - 2 * f)
    a = g[i][:, i]; b = g[i + 1][:, i]; c = g[i][:, i + 1]; d = g[i + 1][:, i + 1]
    fy = f[:, None]; fx = f[None, :]
    return (a * (1 - fy) + b * fy) * (1 - fx) + (c * (1 - fy) + d * fy) * fx

def fbm(n, seed):
    return sum(noise(n, 4 * 2 ** k, seed + k) * 0.5 ** k for k in range(5)) / 1.94

def normal_from_height(h, s):
    gy, gx = np.gradient(h)
    nx, ny, nz = -gx * s, gy * s, np.ones_like(h)
    l = np.sqrt(nx * nx + ny * ny + nz * nz)
    return np.stack([nx / l, ny / l, nz / l], -1) * 0.5 + 0.5

def parts_atlas(out, name, rim_rgb):
    from PIL import Image
    rim = (np.array([float(c) for c in rim_rgb.split(',')]) / 255.0) ** 2.2   # sRGB -> linear
    alb = np.zeros((N, N, 3)); hgt = np.zeros((N, N)); met = np.zeros((N, N)); smo = np.zeros((N, N))
    # image rows: row 0 = top (v=1). Region helper uses (row slice, col slice)
    bot = slice(H, N); top = slice(0, H); L = slice(0, H); R = slice(H, N)
    # 1) tread: u along circumference (x), v across width (y). Chevron lugs.
    yy, xx = np.mgrid[0:H, 0:H] / H
    lug = ((xx * 24 + np.abs(yy - 0.5) * 3.0) % 1.0) < 0.55
    centre = np.abs(yy - 0.5) < 0.06
    th = np.where(lug & ~centre, 1.0, 0.25) * (np.abs(yy - 0.5) < 0.47)
    n1 = fbm(H, 11)
    alb[bot, L] = (0.014 + 0.01 * n1[..., None]) * np.array([1, 1, 1.05]) + (th[..., None] * 0.03)
    hgt[bot, L] = th * 0.8 + n1 * 0.1
    smo[bot, L] = 0.1 + 0.08 * th
    # 2) sidewall + rim disc: centre of the square = wheel axis, radius 1 = tire outer
    cy, cx = np.mgrid[0:H, 0:H]; dx = (cx + 0.5) / H * 2 - 1; dy = (cy + 0.5) / H * 2 - 1
    r = np.sqrt(dx * dx + dy * dy); ang = np.arctan2(dy, dx)
    rim_r = 0.62
    rubber = r > rim_r
    side = np.zeros((H, H, 3)); hs = np.zeros((H, H)); ms = np.zeros((H, H)); ss = np.zeros((H, H))
    n2 = fbm(H, 21)
    side[rubber] = (0.025 + 0.015 * n2[rubber])[:, None] * np.array([1, 1, 1.05])
    hs[rubber] = 0.6 + 0.2 * np.sin(np.clip((r[rubber] - rim_r) / (1 - rim_r), 0, 1) * np.pi)
    ss[rubber] = 0.14
    disc = ~rubber
    dirt = 0.75 + 0.25 * n2
    side[disc] = (rim[None, :] * dirt[disc][:, None])
    # bolt circle, hub, lip
    lip = (r > rim_r - 0.05) & disc
    hub = r < 0.2
    bolts = (np.abs(r - 0.3) < 0.03) & ((np.mod(ang, np.pi / 4) < 0.12) | (np.mod(ang, np.pi / 4) > np.pi / 4 - 0.12))
    holes = (np.abs(r - 0.45) < 0.06) & (np.mod(ang + np.pi / 8, np.pi / 4) < 0.25)
    side[lip] *= 0.8; side[hub] *= 0.7; side[bolts] = [0.25, 0.25, 0.24]; side[holes] = [0.03, 0.03, 0.03]
    hs[disc] = 0.4; hs[hub] = 0.7; hs[bolts] = 0.8; hs[holes] = 0.0; hs[lip] = 0.55
    ms[disc] = 0.55; ms[holes] = 0; ss[disc] = 0.35
    alb[bot, R] = side; hgt[bot, R] = hs; met[bot, R] = ms; smo[bot, R] = ss
    # 3) dark gun metal (parkerized), slight wear
    n3 = fbm(H, 31)
    alb[top, L] = (0.07 + 0.05 * n3[..., None]) * np.array([1, 1.02, 1.0])
    hgt[top, L] = n3 * 0.2; met[top, L] = 0.85; smo[top, L] = 0.35 + 0.15 * n3
    # 4) propeller blades: matte black with yellow-ish tips at u>0.9 (tips toward +u)
    n4 = fbm(H, 41)
    pa = np.ones((H, H, 3)) * (0.04 + 0.02 * n4[..., None])
    xx4 = np.mgrid[0:H, 0:H][1] / H
    pa[xx4 > 0.92] = [0.55, 0.45, 0.08]
    alb[top, R] = pa; hgt[top, R] = n4 * 0.1; met[top, R] = 0.2; smo[top, R] = 0.35
    os.makedirs(out, exist_ok=True)
    srgb = np.clip(alb, 0, 1) ** (1 / 2.2)
    Image.fromarray((srgb * 255).astype(np.uint8)).save(os.path.join(out, f'{name}_Parca_BaseColor.png'))
    Image.fromarray((normal_from_height(hgt, 6.0) * 255).astype(np.uint8)).save(os.path.join(out, f'{name}_Parca_Normal.png'))
    ms_img = np.stack([met, met, met, smo], -1)
    Image.fromarray((np.clip(ms_img, 0, 1) * 255).astype(np.uint8), 'RGBA').save(os.path.join(out, f'{name}_Parca_MetallicSmoothness.png'))
    print('atlas ok', name)


# ---------------------------------------------------------------- Cycles önizleme
def preview(blend, n, out, cam_s):
    bpy.ops.wm.open_mainfile(filepath=blend)
    ART = f'/home/user/SonCephe/Assets/SonCephe/Art/Models/Araclar/{n}'
    MAPTEX = '/home/user/SonCephe/Assets/SonCephe/Art/Map/Textures'
    sc = bpy.context.scene
    spec = json.load(open(f'{ART}/{n}.json'))


    def img(p, data=False):
        im = bpy.data.images.load(p, check_existing=True)
        if data: im.colorspace_settings.name = 'Non-Color'
        return im


    def unity_mat(name, t):
        m = bpy.data.materials.new('SC_' + name); m.use_nodes = True
        N = m.node_tree.nodes; L = m.node_tree.links; b = N['Principled BSDF']
        bc = N.new('ShaderNodeTexImage'); bc.image = img(f'{ART}/{t["baseColor"]}'); L.new(bc.outputs['Color'], b.inputs['Base Color'])
        if t.get('normal'):
            nt = N.new('ShaderNodeTexImage'); nt.image = img(f'{ART}/{t["normal"]}', True)
            nm = N.new('ShaderNodeNormalMap'); L.new(nt.outputs['Color'], nm.inputs['Color']); L.new(nm.outputs['Normal'], b.inputs['Normal'])
        if t.get('metallicSmoothness'):
            ms = N.new('ShaderNodeTexImage'); ms.image = img(f'{ART}/{t["metallicSmoothness"]}', True)
            sep = N.new('ShaderNodeSeparateColor'); L.new(ms.outputs['Color'], sep.inputs['Color']); L.new(sep.outputs['Red'], b.inputs['Metallic'])
            inv = N.new('ShaderNodeMath'); inv.operation = 'SUBTRACT'; inv.inputs[0].default_value = 1.0
            L.new(ms.outputs['Alpha'], inv.inputs[1]); L.new(inv.outputs[0], b.inputs['Roughness'])
        return m


    mats = {k: unity_mat(k, v) for k, v in spec['materials'].items() if v.get('baseColor')}
    for o in list(sc.objects):
        if o.type != 'MESH': continue
        if o.name.endswith(('_LOD1', '_LOD2', '_COL', '_Enkaz')):
            o.hide_render = True; continue
        for i, s in enumerate(o.data.materials):
            key = s.name.split('.')[0]
            if key in mats: o.data.materials[i] = mats[key]
        for p in o.data.polygons: p.use_smooth = o.name.startswith(('Teker_', 'Pervane_'))

    # ground
    bpy.ops.mesh.primitive_plane_add(size=400, location=(0, 0, 0)); g = bpy.context.active_object
    gm = bpy.data.materials.new('SC_Zemin'); gm.use_nodes = True; N = gm.node_tree.nodes; L = gm.node_tree.links; b = N['Principled BSDF']
    tc = N.new('ShaderNodeTexCoord'); mp = N.new('ShaderNodeMapping'); mp.inputs['Scale'].default_value = (100, 100, 1)
    L.new(tc.outputs['UV'], mp.inputs['Vector'])
    gb = N.new('ShaderNodeTexImage'); gb.image = img(f'{MAPTEX}/Asfalt_BaseColor.jpg'); L.new(mp.outputs['Vector'], gb.inputs['Vector']); L.new(gb.outputs['Color'], b.inputs['Base Color'])
    gn = N.new('ShaderNodeTexImage'); gn.image = img(f'{MAPTEX}/Asfalt_Normal.png', True); L.new(mp.outputs['Vector'], gn.inputs['Vector'])
    nm = N.new('ShaderNodeNormalMap'); L.new(gn.outputs['Color'], nm.inputs['Color']); L.new(nm.outputs['Normal'], b.inputs['Normal'])
    b.inputs['Roughness'].default_value = 0.85
    g.data.materials.append(gm)

    sun = bpy.data.lights.new('Gunes', 'SUN'); sun.energy = 4.0; sun.angle = math.radians(1.5); sun.color = (1.0, 0.92, 0.8)
    so = bpy.data.objects.new('Gunes', sun); sc.collection.objects.link(so)
    ELEV, AZ = 28, 215
    so.rotation_euler = (math.radians(90 - ELEV), 0, math.radians(AZ))
    w = bpy.data.worlds.new('Gok'); sc.world = w; w.use_nodes = True
    wn = w.node_tree.nodes; bg = wn['Background']
    try:
        sky = wn.new('ShaderNodeTexSky')
        for t in ('MULTIPLE_SCATTERING', 'NISHITA', 'SINGLE_SCATTERING'):
            try:
                sky.sky_type = t; break
            except Exception:
                pass
        sky.sun_disc = False; sky.sun_elevation = math.radians(ELEV); sky.sun_rotation = math.radians(AZ + 180)
        if hasattr(sky, 'dust_density'): sky.dust_density = 3.0
        w.node_tree.links.new(sky.outputs['Color'], bg.inputs['Color']); bg.inputs['Strength'].default_value = 0.4
    except Exception as ex:
        print('gok', ex); bg.inputs['Color'].default_value = (0.55, 0.6, 0.68, 1)

    e, t, lens = cam_s.split(':')
    cd = bpy.data.cameras.new('C'); cam = bpy.data.objects.new('C', cd); sc.collection.objects.link(cam); sc.camera = cam
    cam.location = Vector([float(x) for x in e.split(',')])
    cam.rotation_euler = (Vector([float(x) for x in t.split(',')]) - cam.location).to_track_quat('-Z', 'Y').to_euler()
    cd.lens = float(lens); cd.clip_end = 3000
    sc.render.engine = 'CYCLES'; sc.cycles.device = 'CPU'; sc.cycles.samples = int(os.environ.get('SC_SAMPLES', '32'))
    sc.cycles.max_bounces = 4; sc.cycles.diffuse_bounces = 2; sc.cycles.glossy_bounces = 2
    try:
        sc.cycles.use_denoising = True; sc.cycles.denoiser = 'OPENIMAGEDENOISE'
    except Exception as ex:
        print('denoise', ex)
    sc.view_settings.view_transform = 'AgX'
    try: sc.view_settings.look = 'AgX - Medium High Contrast'
    except Exception: pass
    sc.view_settings.exposure = float(os.environ.get('SC_EXPOSURE', '-0.45'))
    sc.render.resolution_x, sc.render.resolution_y = 1280, 720
    sc.render.image_settings.file_format = 'PNG'
    sc.render.filepath = out.replace('.jpg', '.png')
    bpy.ops.render.render(write_still=True)
    from PIL import Image
    Image.open(sc.render.filepath).convert('RGB').save(out, quality=88)
    os.remove(sc.render.filepath)
    print('PREVIEW', out)


CONFIGS = {
 "ZirhliArac": {
  "id": "ZirhliArac",
  "displayName": "Zırhlı Araç",
  "kind": 2,
  "length": 6.2,
  "rotz": 0,
  
  "lod0": 38000,
  "tex": 2048,
  "rim_rgb": "62,68,48",
  "rim_ratio": 0.6,
  "cut_scale": 1.03,
  "mass": 12000,
  "maxHealth": 2500,
  "fuelCapacity": 300,
  "fuelPerKm": 0.6,
  "maxSpeedKmh": 95,
  "enginePower": 1.6,
  "weaponId": "Makineli_127",
  "cameraOffset": {
   "x": 0,
   "y": 3.5,
   "z": -9.5
  },
  "com_b": [
   0,
   0,
   0.95
  ],
  "smoke_b": [
   1.4,
   1.9,
   2.2
  ],
  "col_zmin": 0.6,
  "enkaz_drop": 0.27,
  "enkaz_tris": 6000,
  "wheels": [
   {
    "name": "Teker_0",
    "c": [
     1.256,
     -1.654,
     0.691
    ],
    "r": 0.691,
    "w": 0.4,
    "bands": [
     [
      1.0,
      1.52
     ]
    ],
    "steer": True,
    "drive": True
   },
   {
    "name": "Teker_1",
    "c": [
     -1.256,
     -1.654,
     0.691
    ],
    "r": 0.691,
    "w": 0.4,
    "bands": [
     [
      -1.52,
      -1.0
     ]
    ],
    "steer": True,
    "drive": True
   },
   {
    "name": "Teker_2",
    "c": [
     1.256,
     1.633,
     0.691
    ],
    "r": 0.691,
    "w": 0.4,
    "bands": [
     [
      1.0,
      1.52
     ]
    ],
    "steer": False,
    "drive": True
   },
   {
    "name": "Teker_3",
    "c": [
     -1.256,
     1.633,
     0.691
    ],
    "r": 0.691,
    "w": 0.4,
    "bands": [
     [
      -1.52,
      -1.0
     ]
    ],
    "steer": False,
    "drive": True
   }
  ],
  "turret": {
   "mode": "split",
   "pivot_b": [
    0,
    0.55,
    2.6
   ],
   "gun_pivot_b": [
    0,
    -0.12,
    2.98
   ],
   "muzzle_b": [
    0,
    -1.97,
    3.08
   ],
   "kule_box": [
    [
     -0.9,
     -0.08,
     2.6
    ],
    [
     0.9,
     1.3,
     3.5
    ]
   ],
   "namlu_box": [
    [
     -0.24,
     -2.05,
     2.7
    ],
    [
     0.24,
     -0.08,
     3.4
    ]
   ],
   "kule_tris": 8000,
   "namlu_tris": 3000
  },
  "seats": [
   {
    "role": 0,
    "pos_b": [
     0.5,
     -1.2,
     1.25
    ],
    "yaw": 0,
    "exit_b": [
     2.2,
     -1.2,
     0
    ],
    "exposed": False
   },
   {
    "role": 2,
    "pos_b": [
     0,
     0.45,
     1.35
    ],
    "yaw": 0,
    "exit_b": [
     -2.2,
     0.0,
     0
    ],
    "exposed": False
   },
   {
    "role": 1,
    "pos_b": [
     0.55,
     1.6,
     1.25
    ],
    "yaw": 90,
    "exit_b": [
     0.6,
     3.9,
     0
    ],
    "exposed": False
   },
   {
    "role": 1,
    "pos_b": [
     -0.55,
     1.6,
     1.25
    ],
    "yaw": -90,
    "exit_b": [
     -0.6,
     3.9,
     0
    ],
    "exposed": False
   }
  ]
 },
 "AskeriKamyon": {
  "id": "AskeriKamyon",
  "displayName": "Askerî Kamyon",
  "kind": 1,
  "length": 7.0,
  "rotz": 0,
  
  "lod0": 38000,
  "tex": 2048,
  "rim_rgb": "58,64,46",
  "rim_ratio": 0.58,
  "cut_scale": 1.03,
  "mass": 9000,
  "maxHealth": 1800,
  "fuelCapacity": 250,
  "fuelPerKm": 0.5,
  "maxSpeedKmh": 85,
  "enginePower": 1.3,
  "weaponId": "",
  "cameraOffset": {
   "x": 0,
   "y": 4.0,
   "z": -11.0
  },
  "com_b": [
   0,
   -0.2,
   1.0
  ],
  "smoke_b": [
   -0.95,
   -0.9,
   2.4
  ],
  "col_zmin": 0.45,
  "enkaz_drop": 0.24,
  "enkaz_tris": 6000,
  "wheels": [
   {
    "name": "Teker_0",
    "c": [
     0.897,
     -2.441,
     0.586
    ],
    "r": 0.586,
    "w": 0.376,
    "bands": [
     [
      0.66,
      1.3
     ]
    ],
    "steer": True,
    "drive": True
   },
   {
    "name": "Teker_1",
    "c": [
     -0.897,
     -2.441,
     0.586
    ],
    "r": 0.586,
    "w": 0.376,
    "bands": [
     [
      -1.3,
      -0.66
     ]
    ],
    "steer": True,
    "drive": True
   },
   {
    "name": "Teker_2",
    "c": [
     0.897,
     1.048,
     0.586
    ],
    "r": 0.586,
    "w": 0.376,
    "bands": [
     [
      0.66,
      1.3
     ]
    ],
    "steer": False,
    "drive": True
   },
   {
    "name": "Teker_3",
    "c": [
     -0.897,
     1.048,
     0.586
    ],
    "r": 0.586,
    "w": 0.376,
    "bands": [
     [
      -1.3,
      -0.66
     ]
    ],
    "steer": False,
    "drive": True
   },
   {
    "name": "Teker_4",
    "c": [
     0.897,
     2.376,
     0.586
    ],
    "r": 0.586,
    "w": 0.376,
    "bands": [
     [
      0.66,
      1.3
     ]
    ],
    "steer": False,
    "drive": True
   },
   {
    "name": "Teker_5",
    "c": [
     -0.897,
     2.376,
     0.586
    ],
    "r": 0.586,
    "w": 0.376,
    "bands": [
     [
      -1.3,
      -0.66
     ]
    ],
    "steer": False,
    "drive": True
   }
  ],
  "seats": [
   {
    "role": 0,
    "pos_b": [
     0.42,
     -1.3,
     1.45
    ],
    "yaw": 0,
    "exit_b": [
     1.9,
     -1.3,
     0
    ],
    "exposed": False
   },
   {
    "role": 1,
    "pos_b": [
     -0.42,
     -1.3,
     1.45
    ],
    "yaw": 0,
    "exit_b": [
     -1.9,
     -1.3,
     0
    ],
    "exposed": False
   },
   {
    "role": 1,
    "pos_b": [
     0.8,
     1.2,
     1.6
    ],
    "yaw": 90,
    "exit_b": [
     0.5,
     4.1,
     0
    ],
    "exposed": True
   },
   {
    "role": 1,
    "pos_b": [
     -0.8,
     2.2,
     1.6
    ],
    "yaw": -90,
    "exit_b": [
     -0.5,
     4.1,
     0
    ],
    "exposed": True
   }
  ]
 },
 "NakliyeUcagi": {
  "id": "NakliyeUcagi",
  "displayName": "Nakliye Uçağı",
  "kind": 4,
  "length": 30.0,
  "level": False,
  "rot": [
   0.75,
   1.3,
   -113.9
  ],
  
  "lod0": 58000,
  "tex": 2048,
  "rim_rgb": "92,94,92",
  "rim_ratio": 0.6,
  "cut_scale": 1.04,
  "mass": 40000,
  "maxHealth": 6000,
  "fuelCapacity": 5000,
  "fuelPerKm": 3.0,
  "maxSpeedKmh": 480,
  "enginePower": 3.0,
  "weaponId": "",
  "cameraOffset": {
   "x": 0,
   "y": 8.0,
   "z": -34.0
  },
  "com_b": [
   0.2,
   -2.5,
   3.5
  ],
  "smoke_b": [
   5.12,
   -5.0,
   4.5
  ],
  "col_zmin": 1.0,
  "col_box": [
   [
    -2.6,
    -16,
    0
   ],
   [
    3.0,
    16,
    7.2
   ]
  ],
  "enkaz_drop": 0.95,
  "enkaz_tris": 9000,
  "enkaz_rims": False,
  "wheels": [
   {
    "name": "Teker_0",
    "c": [
     0.41,
     -11.14,
     0.55
    ],
    "r": 0.55,
    "w": 0.42,
    "offsets": [
     -0.3,
     0.3
    ],
    "bands": [
     [
      -0.16,
      0.35
     ],
     [
      0.45,
      0.98
     ]
    ],
    "steer": True,
    "drive": False
   },
   {
    "name": "Teker_1",
    "c": [
     1.02,
     -0.534,
     0.64
    ],
    "r": 0.64,
    "w": 0.48,
    "offsets": [
     -0.34,
     0.34
    ],
    "bands": [
     [
      0.4,
      0.99
     ],
     [
      1.08,
      1.65
     ]
    ],
    "steer": False,
    "drive": False
   },
   {
    "name": "Teker_2",
    "c": [
     -0.77,
     -0.774,
     0.64
    ],
    "r": 0.64,
    "w": 0.48,
    "offsets": [
     -0.34,
     0.34
    ],
    "bands": [
     [
      -1.4,
      -0.8
     ],
     [
      -0.72,
      -0.12
     ]
    ],
    "steer": False,
    "drive": False
   },
   {
    "name": "Teker_3",
    "c": [
     1.02,
     0.82,
     0.64
    ],
    "r": 0.64,
    "w": 0.48,
    "offsets": [
     -0.34,
     0.34
    ],
    "bands": [
     [
      0.4,
      0.99
     ],
     [
      1.08,
      1.65
     ]
    ],
    "steer": False,
    "drive": False
   },
   {
    "name": "Teker_4",
    "c": [
     -0.77,
     0.55,
     0.64
    ],
    "r": 0.64,
    "w": 0.48,
    "offsets": [
     -0.34,
     0.34
    ],
    "bands": [
     [
      -1.4,
      -0.8
     ],
     [
      -0.72,
      -0.12
     ]
    ],
    "steer": False,
    "drive": False
   }
  ],
  "props": [
   {
    "name": "Pervane_0",
    "tip": [
     8.51,
     -7.329,
     4.562
    ],
    "c": [
     8.51,
     -6.53,
     4.562
    ],
    "r": 2.55,
    "cut_R": 2.75,
    "blades": 6,
    "rpm": 1000
   },
   {
    "name": "Pervane_1",
    "tip": [
     5.12,
     -7.549,
     4.507
    ],
    "c": [
     5.12,
     -6.75,
     4.507
    ],
    "r": 2.55,
    "cut_R": 2.75,
    "blades": 6,
    "rpm": 1000
   },
   {
    "name": "Pervane_2",
    "tip": [
     -5.432,
     -8.007,
     4.603
    ],
    "c": [
     -5.432,
     -7.207,
     4.603
    ],
    "r": 2.55,
    "cut_R": 2.75,
    "blades": 6,
    "rpm": 1000
   },
   {
    "name": "Pervane_3",
    "tip": [
     -9.035,
     -6.685,
     4.711
    ],
    "c": [
     -9.035,
     -5.885,
     4.711
    ],
    "r": 2.55,
    "cut_R": 2.75,
    "blades": 6,
    "rpm": 1000
   }
  ],
  "extra_points": {
   "jumpPoint": [
    0.2,
    10.5,
    3.6
   ],
   "rampHinge": [
    0.2,
    4.0,
    1.8
   ]
  },
  "seats": [
   {
    "role": 0,
    "pos_b": [
     0.75,
     -11.8,
     2.9
    ],
    "yaw": 0,
    "exit_b": [
     4.0,
     -10.0,
     0
    ],
    "exposed": False
   },
   {
    "role": 1,
    "pos_b": [
     -0.35,
     -11.8,
     2.9
    ],
    "yaw": 0,
    "exit_b": [
     -3.6,
     -10.0,
     0
    ],
    "exposed": False
   }
  ]
 }
}

WORK = os.environ.get('SC_ARAC_WORK') or os.path.join(__import__('tempfile').gettempdir(), 'sc_arac_work')


def load_cfg(arg):
    c = dict(CONFIGS[arg]) if arg in CONFIGS else json.load(open(arg))
    c.setdefault('work', WORK)
    os.makedirs(c['work'], exist_ok=True)
    return c


if __name__ == '__main__':
    a = sys.argv[sys.argv.index('--') + 1:]
    if a[0] == 'preview':
        preview(os.path.join(WORK, f'{a[1]}.blend'), a[1], a[2], a[3])
    elif a[0] == 'inspect':
        inspect(a[1], load_cfg(a[2]), a[3])
    else:
        build(a[1], load_cfg(a[2]))
