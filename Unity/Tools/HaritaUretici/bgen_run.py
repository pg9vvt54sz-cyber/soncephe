# SON CEPHE - building runner: build variants -> blender objects -> verify walkability -> preview -> FBX + metadata
import sys, os, json, math, time
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
import bgen_core as C
from bgen_core import FH, Acc

OUT = '/home/user/SonCephe/Assets/SonCephe/Art/Map/Binalar'
PREV = ''+os.path.join(os.path.dirname(os.path.abspath(__file__)),'onizleme')+''


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)


_IMG = {}


def tex_avg(tex):
    info = C.TEXREG[tex]
    path = os.path.join(C.TEXDIR, info['baseColor'])
    img = bpy.data.images.load(path, check_existing=True)
    if tex in _IMG:
        return img, _IMG[tex]
    px = img.pixels[:]
    n = len(px) // 4
    stride = max(1, n // 4000)
    r = g = b = 0.0; k = 0
    for i in range(0, n, stride):
        r += px[4 * i]; g += px[4 * i + 1]; b += px[4 * i + 2]; k += 1
    _IMG[tex] = (r / k, g / k, b / k)
    return img, _IMG[tex]


def get_mat(name):
    if name in bpy.data.materials:
        return bpy.data.materials[name]
    d = C.MATDEF[name]
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    nt = m.node_tree; bsdf = nt.nodes['Principled BSDF']
    if d.get('tex'):
        img, avg = tex_avg(d['tex'])
        tn = nt.nodes.new('ShaderNodeTexImage'); tn.image = img
        mix = nt.nodes.new('ShaderNodeMix'); mix.data_type = 'RGBA'; mix.blend_type = 'MULTIPLY'
        mix.inputs['Factor'].default_value = 1.0
        nt.links.new(tn.outputs['Color'], mix.inputs[6])
        mix.inputs[7].default_value = (*d['tint'], 1)
        nt.links.new(mix.outputs[2], bsdf.inputs['Base Color'])
        col = tuple(avg[i] * d['tint'][i] for i in range(3))
    else:
        col = d.get('color', (0.5, 0.5, 0.5, 1))[:3]
        if d.get('kind') == 'transparent':
            col = (0.55, 0.65, 0.65)
        if d.get('kind') == 'collider':
            col = (1, 0, 1)
        bsdf.inputs['Base Color'].default_value = (*col, 1)
    m.diffuse_color = (*col, 1)
    return m


def make_obj(name, acc, off, coll=None):
    me = bpy.data.meshes.new(name + '_Mesh')
    verts = [(x + off[0], y + off[1], z + off[2]) for (x, y, z) in acc.v]
    me.from_pydata(verts, [], acc.f)
    uvl = me.uv_layers.new(name='UVMap')
    li = 0
    for p, uvs in zip(me.polygons, acc.uv):
        for k, idx in enumerate(p.loop_indices):
            uvl.data[idx].uv = uvs[k]
    mats = []
    for m in acc.m:
        if m not in mats:
            mats.append(m)
    for m in mats:
        me.materials.append(get_mat(m))
    mi = {m: i for i, m in enumerate(mats)}
    for p, m in zip(me.polygons, acc.m):
        p.material_index = mi[m]
    me.validate(clean_customdata=False)
    ob = bpy.data.objects.new(name, me)
    (coll or bpy.context.scene.collection).objects.link(ob)
    return ob


def to_unity(p, off):
    x, y, z = p[0] + off[0], p[1] + off[1], p[2] + off[2]
    return [round(-x, 3), round(z, 3), round(-y, 3)]


def door_objects(b, off, coll):
    out = []
    for i, d in enumerate(b.doors):
        w = d['u1'] - d['u0'] - 0.02; h = d['h']
        a = Acc()
        a.box((0.0, -0.022, 0.0), (w, 0.022, h), d['mat'])
        a.box((w - 0.12, -0.07, 1.0), (w - 0.1, 0.07, 1.04), 'Krom')
        if d['axis'] == 'x':
            hx = d['u0'] + 0.01 if d['hinge_lo'] else d['u1'] - 0.01
            hinge = (hx, d['c'], d['z'] + 0.005); rot = 0.0 if d['hinge_lo'] else math.pi
            opn = (0, d['swing'], 0)
        else:
            hy = d['u0'] + 0.01 if d['hinge_lo'] else d['u1'] - 0.01
            hinge = (d['c'], hy, d['z'] + 0.005); rot = math.pi / 2 if d['hinge_lo'] else -math.pi / 2
            opn = (d['swing'], 0, 0)
        ob = make_obj(f'Kapi_{i:02d}', a, (0, 0, 0), coll)
        ob.location = Vector(hinge) + Vector(off)
        ob.rotation_euler = (0, 0, rot)
        out.append(dict(name=ob.name, width=round(w, 3), height=round(h, 3), kind=d['kind'], level=d['level'],
                        open=[-opn[0], opn[2], -opn[1]], hinge=to_unity(hinge, off)))
    return out


# ------------------------------------------------------------------ walkability verification
def walk_check(b, col_obj, step=0.25, r=0.29):
    dg = bpy.context.evaluated_depsgraph_get()
    me = col_obj.data
    verts = [col_obj.matrix_world @ v.co for v in me.vertices]
    polys = [list(p.vertices) for p in me.polygons]
    ex = b.extent; m = 2.5
    gx0, gy0, gx1, gy1 = ex[0] - m, ex[1] - m, ex[2] + m, ex[3] + m
    off = Vector(col_obj['sc_off'])
    # ground plane around the building (outside only - inside the slab covers it)
    base = len(verts)
    verts += [Vector((gx0 + off.x, gy0 + off.y, 0.0)), Vector((gx1 + off.x, gy0 + off.y, 0.0)),
              Vector((gx1 + off.x, gy1 + off.y, 0.0)), Vector((gx0 + off.x, gy1 + off.y, 0.0))]
    polys.append([base, base + 1, base + 2, base + 3])
    bvh = BVHTree.FromPolygons(verts, polys)
    down = Vector((0, 0, -1)); up = Vector((0, 0, 1))
    dirs = [Vector((math.cos(a), math.sin(a), 0)) for a in [i * math.pi / 4 for i in range(8)]]
    nx = int((gx1 - gx0) / step) + 1; ny = int((gy1 - gy0) / step) + 1
    ztop = max(b.roofz, b.F * FH) + 6.0
    nodes = {}   # (i,j) -> list of z
    for i in range(nx):
        for j in range(ny):
            x = gx0 + i * step + off.x; y = gy0 + j * step + off.y
            o = Vector((x, y, ztop)); zs = []
            for _ in range(40):
                hit = bvh.ray_cast(o, down, 100.0)
                if hit[0] is None:
                    break
                loc, nrm = hit[0], hit[1]
                if nrm.z > 0.7:
                    p = loc + Vector((0, 0, 0.04))
                    if bvh.ray_cast(p, up, 1.75)[0] is None:
                        okc = True
                        for hz in (0.45, 1.3):
                            q = loc + Vector((0, 0, hz))
                            for dv in dirs:
                                if bvh.ray_cast(q, dv, r)[0] is not None:
                                    okc = False; break
                            if not okc:
                                break
                        if okc:
                            zs.append(loc.z)
                o = loc - Vector((0, 0, 0.01))
                if o.z < -2:
                    break
            if zs:
                nodes[(i, j)] = zs
    # BFS from entrance points
    def nearest(p, zt=0.6):
        best = None; bd = 1e9
        ci = int(round((p[0] - gx0) / step)); cj = int(round((p[1] - gy0) / step))
        for di in range(-3, 4):
            for dj in range(-3, 4):
                for z in nodes.get((ci + di, cj + dj), []):
                    d = abs(di) + abs(dj) + abs(z - p[2]) * 4
                    if abs(z - p[2]) < zt and d < bd:
                        bd = d; best = (ci + di, cj + dj, z)
        return best
    seen = set(); q = []
    for kind, p in b.entr:
        if kind == 'roof':
            continue
        s = nearest(p)
        if s:
            k = (s[0], s[1], round(s[2], 2))
            if k not in seen:
                seen.add(k); q.append(s)
    while q:
        i, j, z = q.pop()
        for di in (-1, 0, 1):
            for dj in (-1, 0, 1):
                if di == 0 and dj == 0:
                    continue
                for z2 in nodes.get((i + di, j + dj), []):
                    if abs(z2 - z) <= 0.42:
                        k = (i + di, j + dj, round(z2, 2))
                        if k not in seen:
                            seen.add(k); q.append((i + di, j + dj, z2))
    reach = {}
    for (i, j, z) in seen:
        reach.setdefault((i, j), []).append(z)
    total = sum(len(v) for v in nodes.values())
    bad_rooms = []
    for room in b.rooms:
        x0, y0, x1, y1 = room['rect']; zf = room['z']
        ok = False
        for i in range(int((x0 + 0.2 - gx0) / step), int((x1 - 0.2 - gx0) / step) + 1):
            for j in range(int((y0 + 0.2 - gy0) / step), int((y1 - 0.2 - gy0) / step) + 1):
                if any(abs(z - zf) < 0.45 for z in reach.get((i, j), [])):
                    ok = True; break
            if ok:
                break
        if not ok and b.alive((x0 + x1) / 2, (y0 + y1) / 2, zf + 0.5):
            bad_rooms.append((room['level'], room['type'], [round(v, 2) for v in room['rect']]))
    roof_ok = None
    for kind, p in b.entr:
        if kind == 'roof':
            s = nearest(p, 0.5)
            roof_ok = bool(s and (s[0], s[1], round(s[2], 2)) in seen)
    levels = {}
    for (i, j, z) in seen:
        lv = int(round(z / FH)) if z > -0.5 else 0
        levels[lv] = levels.get(lv, 0) + 1
    if bad_rooms:
        try:
            from PIL import Image, ImageDraw
            bl = sorted(set(r[0] for r in bad_rooms))
            S = 4
            for lv in bl:
                im = Image.new('RGB', (nx * S, ny * S), (20, 20, 20)); d = ImageDraw.Draw(im)
                for (i, j), zs in nodes.items():
                    for z in zs:
                        if abs(z - lv * FH) < 0.5:
                            col = (60, 200, 60) if (i, j, round(z, 2)) in seen else (200, 60, 60)
                            d.rectangle([i * S, (ny - 1 - j) * S, i * S + S - 1, (ny - 1 - j) * S + S - 1], fill=col)
                for room in b.rooms:
                    if room['level'] == lv:
                        x0, y0, x1, y1 = room['rect']
                        d.rectangle([(x0 - gx0) / step * S, (ny - 1 - (y1 - gy0) / step) * S, (x1 - gx0) / step * S, (ny - 1 - (y0 - gy0) / step) * S], outline=(255, 255, 0))
                for o in b.ops:
                    if o['level'] == lv and o['kind'] in ('door', 'balc', 'store'):
                        if o['axis'] == 'x':
                            x0, x1, y0, y1 = o['u0'], o['u1'], o['c'] - 0.1, o['c'] + 0.1
                        else:
                            x0, x1, y0, y1 = o['c'] - 0.1, o['c'] + 0.1, o['u0'], o['u1']
                        d.rectangle([(x0 - gx0) / step * S, (ny - 1 - (y1 - gy0) / step) * S, (x1 - gx0) / step * S, (ny - 1 - (y0 - gy0) / step) * S], outline=(0, 160, 255))
                im.save(f'{PREV}/{b.name}_walk{lv}.png')
        except Exception as e:
            print('debug img failed', e)
    return dict(nodes=total, reach=len(seen), bad_rooms=bad_rooms, roof=roof_ok, levels=dict(sorted(levels.items())))


# ------------------------------------------------------------------ preview
def setup_render(res=(960, 600)):
    sc = bpy.context.scene
    sc.render.engine = 'BLENDER_WORKBENCH'
    sh = sc.display.shading
    sh.light = 'STUDIO'; sh.color_type = 'MATERIAL'; sh.show_shadows = True; sh.show_cavity = True
    sh.cavity_type = 'WORLD'
    sc.display.shadow_focus = 0.6
    sc.render.resolution_x, sc.render.resolution_y = res
    sc.render.film_transparent = False
    sc.world = bpy.data.worlds.new('W') if not sc.world else sc.world
    return sc


def render(path, loc, target, lens=28, ortho=None, clip=None):
    sc = bpy.context.scene
    cam = bpy.data.objects.get('PrevCam')
    if not cam:
        cd = bpy.data.cameras.new('PrevCam'); cam = bpy.data.objects.new('PrevCam', cd); sc.collection.objects.link(cam)
    sc.camera = cam
    cam.location = Vector(loc)
    cam.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat('-Z', 'Y').to_euler()
    if ortho:
        cam.data.type = 'ORTHO'; cam.data.ortho_scale = ortho
    else:
        cam.data.type = 'PERSP'; cam.data.lens = lens
    cam.data.clip_start = clip[0] if clip else 0.1
    cam.data.clip_end = clip[1] if clip else 1000
    sc.render.filepath = path
    bpy.ops.render.render(write_still=True)


def build_one(fn, args, verify=True, preview=True, export=True):
    reset()
    t0 = time.time()
    b = fn(*args[0], **args[1])
    parts = b.assemble()
    off = (-b.W / 2, -b.D / 2, 0.0)
    coll = bpy.data.collections.new(b.name); bpy.context.scene.collection.children.link(coll)
    objs = {}
    for k, acc in parts.items():
        if not acc.f:
            continue
        ob = make_obj(f'{b.name}_{k}', acc, off, coll)
        objs[k] = ob
    objs['COL']['sc_off'] = list(off)
    doors = door_objects(b, off, coll)
    info = dict(name=b.name, cat=b.cat, W=b.W, D=b.D, floors=b.F, roof=round(b.roofz, 2),
                extent=[round(v, 2) for v in (b.extent[0] + off[0], b.extent[1] + off[1], b.extent[2] + off[0], b.extent[3] + off[1])],
                tris={k: a.tris() for k, a in parts.items()},
                doors=doors,
                loot=[to_unity(l[:3], off) + [l[3]] for l in b.loot],
                lights=[to_unity(l, off) for l in b.lights],
                entrances=[dict(kind=k, pos=to_unity(p, off)) for k, p in b.entr],
                props=[dict(kind=k, pos=to_unity(p, off), yaw=round(math.degrees(math.atan2(-math.cos(r), -math.sin(r))), 1)) for k, p, r in b.props],
                rooms=len(b.rooms), notes=b.notes,
                collapse=bool(b.collapse))
    if verify:
        info['walk'] = walk_check(b, objs['COL'])
    if preview:
        os.makedirs(PREV, exist_ok=True)
        setup_render()
        for k in ('COL', 'LOD1', 'LOD2'):
            if k in objs:
                objs[k].hide_render = True
        for d in coll.objects:
            if d.name.startswith('Kapi_'):
                pass
        ex = b.extent
        R = max(ex[2] - ex[0], ex[3] - ex[1])
        h = max(b.roofz, 3.0)
        render(f'{PREV}/{b.name}_dis.png', (-R * 1.1, -R * 1.5, h * 0.7 + 4), (0, 0, h * 0.4), 30)
        # plan cut at floor 1 (or 0)
        for lv in sorted(set([0, min(1, b.F - 1)])):
            z = lv * FH + 1.6
            render(f'{PREV}/{b.name}_plan{lv}.png', (0, 0, h + 30), (0, 0, 0), ortho=R * 1.15, clip=(h + 30 - z, 200))
        objs['LOD1'].hide_render = False
        for k, ob in objs.items():
            if k != 'LOD1':
                ob.hide_render = True
        for d in coll.objects:
            if d.name.startswith('Kapi_'):
                d.hide_render = True
        render(f'{PREV}/{b.name}_lod1.png', (-R * 1.1, -R * 1.5, h * 0.7 + 4), (0, 0, h * 0.4), 30)
    if export:
        os.makedirs(OUT, exist_ok=True)
        for ob in bpy.context.scene.objects:
            ob.select_set(ob.name in coll.objects)
        bpy.ops.export_scene.fbx(filepath=f'{OUT}/{b.name}.fbx', use_selection=True, object_types={'MESH', 'EMPTY'},
                                 apply_unit_scale=True, apply_scale_options='FBX_SCALE_NONE', axis_forward='-Z', axis_up='Y',
                                 path_mode='STRIP', mesh_smooth_type='FACE', use_mesh_modifiers=False, bake_anim=False,
                                 bake_space_transform=True, add_leaf_bones=False)
    info['secs'] = round(time.time() - t0, 1)
    return info


if __name__ == '__main__':
    import bgen_variants as V
    args = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else sys.argv[1:]
    only = args[0].split(',') if args and args[0] != 'all' else None
    flags = set(args[1:])
    meta_path = os.path.join(OUT, '_binalar.json')
    meta = json.load(open(meta_path)) if os.path.exists(meta_path) else {}
    for name, fn, a, kw in V.VARIANTS:
        if only and name not in only:
            continue
        info = build_one(fn, ((name,) + tuple(a), kw), verify='noverify' not in flags, preview='noprev' not in flags,
                         export='noexport' not in flags)
        meta[name] = info
        w = info.get('walk', {})
        print(f"[{name}] tris={info['tris']} doors={len(info['doors'])} loot={len(info['loot'])} walk={w.get('reach')}/{w.get('nodes')} "
              f"roof={w.get('roof')} bad={w.get('bad_rooms')} levels={w.get('levels')} {info['secs']}s", flush=True)
        os.makedirs(OUT, exist_ok=True)
        json.dump(meta, open(meta_path, 'w'), indent=1, ensure_ascii=False)
