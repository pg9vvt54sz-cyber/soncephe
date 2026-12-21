"""SON CEPHE harita önizlemesi (Cycles): düzen JSON'undan bir bölgeyi Unity'deki gibi kurar ve render alır.
Kullanım: python -I city_preview.py -- <ad> x0 y0 x1 y1 "<kamera1>" ["<kamera2>" ...]
  kamera: "dosya:ex,ey,ez:tx,ty,tz:lens"  (harita koordinatı: x=doğu, y=kuzey, z=yükseklik)
"""
import sys, os, json, math, time
import bpy
from mathutils import Vector, Matrix

ART = '/home/user/SonCephe/Assets/SonCephe/Art/Map'
MODELS = '/home/user/SonCephe/Assets/SonCephe/Art/Models'
OUT = os.environ.get('SC_PREV_OUT', '/tmp/claude-0/s/063057783081/scratchpad/map/prev')
SAMPLES = int(os.environ.get('SC_SAMPLES', '64'))
RES = tuple(int(v) for v in os.environ.get('SC_RES', '1600x900').split('x'))

args = sys.argv[sys.argv.index('--') + 1:]
NAME = args[0]
X0, Y0, X1, Y1 = (float(v) for v in args[1:5])
CAMS = args[5:]

LAY = json.load(open(f'{ART}/Duzen/_harita_duzeni.json'))
REG = json.load(open(f'{ART}/Textures/_map_materials.json'))
MDEF = json.load(open(f'{ART}/_malzemeler.json'))
H0 = LAY['zemin_yuksekligi']

bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
LIBC = bpy.data.collections.new('LIB'); sc.collection.children.link(LIBC)
WORLDC = bpy.data.collections.new('DUNYA'); sc.collection.children.link(WORLDC)

_img = {}


def img(path, non_color=False):
    if path in _img:
        return _img[path]
    if not os.path.exists(path):
        _img[path] = None
        return None
    im = bpy.data.images.load(path, check_existing=True)
    if non_color:
        im.colorspace_settings.name = 'Non-Color'
    _img[path] = im
    return im


def pbr(name, base=None, tint=(1, 1, 1), nrm=None, ms=None, color=None, smooth=0.3, metal=0.0, kind='opaque'):
    name = 'SC_' + name          # FBX'in kendi (dokusuz) malzemeleriyle çakışmasın
    if name in bpy.data.materials:
        return bpy.data.materials[name]
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    nt = m.node_tree; N = nt.nodes; Lk = nt.links
    b = N['Principled BSDF']
    if base is not None:
        tn = N.new('ShaderNodeTexImage'); tn.image = base
        mix = N.new('ShaderNodeMix'); mix.data_type = 'RGBA'; mix.blend_type = 'MULTIPLY'
        mix.inputs['Factor'].default_value = 1.0
        Lk.new(tn.outputs['Color'], mix.inputs[6]); mix.inputs[7].default_value = (*tint[:3], 1)
        Lk.new(mix.outputs[2], b.inputs['Base Color'])
        if kind == 'cutout':
            Lk.new(tn.outputs['Alpha'], b.inputs['Alpha'])
    else:
        b.inputs['Base Color'].default_value = (*(color or (0.5, 0.5, 0.5))[:3], 1)
    if nrm is not None:
        nn = N.new('ShaderNodeTexImage'); nn.image = nrm
        nm = N.new('ShaderNodeNormalMap'); nm.inputs['Strength'].default_value = 1.0
        Lk.new(nn.outputs['Color'], nm.inputs['Color']); Lk.new(nm.outputs['Normal'], b.inputs['Normal'])
    if ms is not None:
        mn = N.new('ShaderNodeTexImage'); mn.image = ms
        sep = N.new('ShaderNodeSeparateColor')
        Lk.new(mn.outputs['Color'], sep.inputs['Color'])
        Lk.new(sep.outputs['Red'], b.inputs['Metallic'])
        inv = N.new('ShaderNodeMath'); inv.operation = 'SUBTRACT'; inv.inputs[0].default_value = 1.0
        Lk.new(mn.outputs['Alpha'], inv.inputs[1]); Lk.new(inv.outputs[0], b.inputs['Roughness'])
    else:
        b.inputs['Roughness'].default_value = 1.0 - smooth
        b.inputs['Metallic'].default_value = metal
    if kind == 'transparent':
        b.inputs['Base Color'].default_value = (0.5, 0.58, 0.58, 1)
        b.inputs['Roughness'].default_value = 0.05
        b.inputs['Transmission Weight'].default_value = 0.85
    elif kind == 'water':
        b.inputs['Base Color'].default_value = (0.05, 0.08, 0.08, 1)
        b.inputs['Roughness'].default_value = 0.04
    elif kind == 'emissive':
        c = color or (1, 0.6, 0.2)
        b.inputs['Emission Color'].default_value = (*c[:3], 1)
        b.inputs['Emission Strength'].default_value = 6.0
    return m


def map_mat(name):
    base = name.split('.')[0]
    d = MDEF.get(base)
    if d is None:
        return None
    if d.get('tex'):
        e = REG[d['tex']]
        return pbr(base, img(f"{ART}/Textures/{e['baseColor']}"), tuple(d.get('tint', (1, 1, 1))),
                   img(f"{ART}/Textures/{e['normal']}", True), img(f"{ART}/Textures/{e.get('ms')}", True) if e.get('ms') else None,
                   smooth=d.get('smooth', 0.3), metal=d.get('metallic', 0.0), kind=d.get('kind', 'opaque'))
    return pbr(base, color=d.get('color'), smooth=d.get('smooth', 0.3), metal=d.get('metallic', 0.0), kind=d.get('kind', 'opaque'))


def tripo_mat(n):
    d = f'{ART}/Tripo/{n}'
    return pbr('T_' + n, img(f'{d}/{n}_BaseColor.png'), (1, 1, 1), img(f'{d}/{n}_Normal.png', True),
               img(f'{d}/{n}_MetallicSmoothness.png', True))


def import_fbx(path):
    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=path)
    return [o for o in bpy.data.objects if o not in before]


_lib = {}
DROP = ('_LOD1', '_LOD2', '_COL')


def lib(kind, asset):
    key = kind + '/' + asset
    if key in _lib:
        return _lib[key]
    if kind == 'bina':
        path = f'{ART}/Binalar/{asset}.fbx'
    elif kind == 'prop':
        path = f'{ART}/Proplar/{asset}.fbx'
    elif kind == 'tripo':
        path = f'{ART}/Tripo/{asset}/{asset}.fbx'
    else:
        path = f'{MODELS}/{asset}.fbx'
    if not os.path.exists(path):
        print('YOK', path); _lib[key] = None; return None
    objs = import_fbx(path)
    col = bpy.data.collections.new('L_' + asset); LIBC.children.link(col)
    for o in objs:
        for c in o.users_collection:
            c.objects.unlink(o)
        if o.type == 'MESH' and (o.name.split('.')[0].endswith(DROP) or (kind == 'zip' and ('LOD1' in o.name or 'LOD2' in o.name))):
            bpy.data.objects.remove(o, do_unlink=True)
            continue
        col.objects.link(o)
        if o.type == 'MESH':
            for s in o.material_slots:
                if s.material is None:
                    continue
                nm = tripo_mat(asset) if kind == 'tripo' else map_mat(s.material.name)
                if nm is not None:
                    s.link = 'OBJECT'; s.material = nm
    _lib[key] = col
    return col


def place(col, x, y, z, yaw, s=1.0):
    e = bpy.data.objects.new('I_' + col.name, None)
    e.instance_type = 'COLLECTION'; e.instance_collection = col
    e.location = (-x, -y, z)
    e.rotation_euler = (0, 0, -math.radians(yaw))
    e.scale = (s, s, s)
    WORLDC.objects.link(e)


def inside(x, y, m=0.0):
    return X0 - m <= x <= X1 + m and Y0 - m <= y <= Y1 + m


t0 = time.time()
n = 0
for p in LAY['yerlesimler']:
    if not inside(p['x'], p['y'], 30):
        continue
    c = lib(p['kind'], p['asset'])
    if c is not None:
        place(c, p['x'], p['y'], p.get('z', H0), p.get('yaw', 0)); n += 1
for t in LAY['agaclar']:
    if inside(t['x'], t['y'], 30):
        c = lib('prop', t['asset'])
        if c is not None:
            place(c, t['x'], t['y'], t['z'], t.get('yaw', 0), t.get('s', 1.0)); n += 1
print('yerlesim', n, 'kutuphane', len(_lib), round(time.time() - t0, 1), 's', flush=True)

# yollar ve köprüler
yol = json.load(open(f'{ART}/Yollar/_yollar.json'))
for c in yol['hucreler']:
    ox, _, oy = c['koken']
    if ox + 256 < X0 - 40 or ox > X1 + 40 or oy + 256 < Y0 - 40 or oy > Y1 + 40:
        continue
    for o in import_fbx(f"{ART}/Yollar/{c['dosya']}"):
        if o.type != 'MESH' or o.name.split('.')[0].endswith('_COL'):
            bpy.data.objects.remove(o, do_unlink=True); continue
        for cc in o.users_collection:
            cc.objects.unlink(o)
        WORLDC.objects.link(o)
        o.location = (-ox, -oy, 0)
        for s in o.material_slots:
            if s.material is not None:
                nm = map_mat(s.material.name)
                if nm is not None:
                    s.link = 'OBJECT'; s.material = nm
for c in yol['kopruler']:
    x, _, y = c['konum']
    if not inside(x, y, 120):
        continue
    for o in import_fbx(f"{ART}/Yollar/{c['dosya']}"):
        if o.type != 'MESH' or o.name.split('.')[0].endswith('_COL'):
            bpy.data.objects.remove(o, do_unlink=True); continue
        for cc in o.users_collection:
            cc.objects.unlink(o)
        WORLDC.objects.link(o)
        o.location = (-x, -y, 0)
        for s in o.material_slots:
            if s.material is not None:
                nm = map_mat(s.material.name)
                if nm is not None:
                    s.link = 'OBJECT'; s.material = nm

# arazi: 2 m ızgara, splat ile 4 doku karışımı
ar = LAY['arazi']; R = ar['cozunurluk']; HS = ar['yukseklik_olcegi']; SZ = LAY['harita_m']
import array
raw = array.array('H'); raw.frombytes(open(f"{ART}/Duzen/{ar['yukseklik_raw']}", 'rb').read())
st = SZ / (R - 1)
M = 260
i0 = max(0, int((X0 - M) / st)); i1 = min(R - 1, int((X1 + M) / st) + 1)
j0 = max(0, int((Y0 - M) / st)); j1 = min(R - 1, int((Y1 + M) / st) + 1)
verts = []; faces = []; uvs = []
W = i1 - i0 + 1
for j in range(j0, j1 + 1):
    for i in range(i0, i1 + 1):
        verts.append((-i * st, -j * st, raw[j * R + i] / 65535.0 * HS - 0.03))
for j in range(j1 - j0):
    for i in range(W - 1):
        a = j * W + i
        faces.append((a, a + 1, a + W + 1, a + W))
me = bpy.data.meshes.new('Arazi'); me.from_pydata(verts, [], faces)
uvl = me.uv_layers.new(name='UV')
for poly in me.polygons:
    for li in poly.loop_indices:
        v = verts[me.loops[li].vertex_index]
        uvl.data[li].uv = (-v[0] / SZ, -v[1] / SZ)
me.shade_smooth() if hasattr(me, 'shade_smooth') else None
ter = bpy.data.objects.new('Arazi', me); WORLDC.objects.link(ter)
tm = bpy.data.materials.new('Arazi'); tm.use_nodes = True
N = tm.node_tree.nodes; Lk = tm.node_tree.links; b = N['Principled BSDF']
uvn = N.new('ShaderNodeUVMap'); uvn.uv_map = 'UV'
spl = N.new('ShaderNodeTexImage'); spl.image = img(f"{ART}/Duzen/{ar['splat']}", True); spl.interpolation = 'Linear'
Lk.new(uvn.outputs['UV'], spl.inputs['Vector'])
sep = N.new('ShaderNodeSeparateColor'); Lk.new(spl.outputs['Color'], sep.inputs['Color'])
chans = [sep.outputs['Red'], sep.outputs['Green'], sep.outputs['Blue'], spl.outputs['Alpha']]
acc_c = None; acc_n = None
for k, layer in enumerate(['Cim', 'Toprak', 'Orman_Zemini', 'Moloz']):
    e = REG[layer]
    sc_n = N.new('ShaderNodeVectorMath'); sc_n.operation = 'SCALE'; sc_n.inputs['Scale'].default_value = SZ / e['tile_m']
    Lk.new(uvn.outputs['UV'], sc_n.inputs[0])
    tx = N.new('ShaderNodeTexImage'); tx.image = img(f"{ART}/Textures/{e['baseColor']}")
    Lk.new(sc_n.outputs[0], tx.inputs['Vector'])
    mulc = N.new('ShaderNodeMix'); mulc.data_type = 'RGBA'; mulc.blend_type = 'MULTIPLY'; mulc.inputs['Factor'].default_value = 1
    Lk.new(tx.outputs['Color'], mulc.inputs[6]); Lk.new(chans[k], mulc.inputs[7])
    if acc_c is None:
        acc_c = mulc.outputs[2]
    else:
        add = N.new('ShaderNodeMix'); add.data_type = 'RGBA'; add.blend_type = 'ADD'; add.inputs['Factor'].default_value = 1
        Lk.new(acc_c, add.inputs[6]); Lk.new(mulc.outputs[2], add.inputs[7]); acc_c = add.outputs[2]
Lk.new(acc_c, b.inputs['Base Color']); b.inputs['Roughness'].default_value = 0.92
tn = N.new('ShaderNodeTexImage'); tn.image = img(f"{ART}/Textures/{REG['Moloz']['normal']}", True)
sc2 = N.new('ShaderNodeVectorMath'); sc2.operation = 'SCALE'; sc2.inputs['Scale'].default_value = SZ / 4.0
Lk.new(uvn.outputs['UV'], sc2.inputs[0]); Lk.new(sc2.outputs[0], tn.inputs['Vector'])
nmap = N.new('ShaderNodeNormalMap'); nmap.inputs['Strength'].default_value = 0.6
Lk.new(tn.outputs['Color'], nmap.inputs['Color']); Lk.new(nmap.outputs['Normal'], b.inputs['Normal'])
ter.data.materials.append(tm)

# ışık: güneş + gökyüzü
sun = bpy.data.lights.new('Gunes', 'SUN'); sun.energy = 4.2; sun.angle = math.radians(1.2); sun.color = (1.0, 0.93, 0.82)
so = bpy.data.objects.new('Gunes', sun); sc.collection.objects.link(so)
ELEV, AZ = float(os.environ.get('SC_ELEV', '32')), float(os.environ.get('SC_AZ', '215'))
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
    sky.sun_disc = False
    sky.sun_elevation = math.radians(ELEV)
    sky.sun_rotation = math.radians(AZ + 180)
    if hasattr(sky, 'air_density'):
        sky.air_density = 1.6
    if hasattr(sky, 'dust_density'):
        sky.dust_density = 4.0
    w.node_tree.links.new(sky.outputs['Color'], bg.inputs['Color'])
    bg.inputs['Strength'].default_value = 0.35
except Exception as ex:
    print('gokyuzu', ex)
    bg.inputs['Color'].default_value = (0.55, 0.6, 0.68, 1); bg.inputs['Strength'].default_value = 1.0

sc.render.engine = 'CYCLES'
sc.cycles.device = 'CPU'
sc.cycles.samples = SAMPLES
sc.cycles.use_adaptive_sampling = True
sc.cycles.max_bounces = 4; sc.cycles.diffuse_bounces = 2; sc.cycles.glossy_bounces = 2; sc.cycles.transmission_bounces = 4
try:
    sc.cycles.use_denoising = True
    sc.cycles.denoiser = 'OPENIMAGEDENOISE'
except Exception as ex:
    print('denoise', ex)
sc.view_settings.view_transform = 'AgX' if 'AgX' in [i.identifier for i in sc.view_settings.bl_rna.properties['view_transform'].enum_items] else 'Filmic'
try:
    sc.view_settings.look = 'AgX - Medium High Contrast'
except Exception:
    pass
sc.view_settings.exposure = float(os.environ.get('SC_EXPOSURE', '0.0'))
sc.render.resolution_x, sc.render.resolution_y = RES
sc.render.image_settings.file_format = 'PNG'
LIBC.hide_render = False
bpy.context.view_layer.layer_collection.children['LIB'].exclude = True

# atmosferik pus: sınırlı hacim kutusu (sonsuz dünya hacmi güneşi yutar)
DENS = float(os.environ.get('SC_HAZE', '0.0006'))
if DENS > 0:
    cx, cy = (X0 + X1) / 2, (Y0 + Y1) / 2
    bpy.ops.mesh.primitive_cube_add(size=1, location=(-cx, -cy, H0 + 60))
    hz = bpy.context.active_object; hz.name = 'Pus'
    hz.scale = (2600, 2600, 160)
    for c in hz.users_collection:
        c.objects.unlink(hz)
    WORLDC.objects.link(hz)
    vm = bpy.data.materials.new('Pus'); vm.use_nodes = True
    vn = vm.node_tree.nodes
    vn.remove(vn['Principled BSDF'])
    vol = vn.new('ShaderNodeVolumePrincipled')
    vol.inputs['Density'].default_value = DENS
    vol.inputs['Color'].default_value = (0.88, 0.86, 0.82, 1)
    vol.inputs['Anisotropy'].default_value = 0.3
    vm.node_tree.links.new(vol.outputs['Volume'], vn['Material Output'].inputs['Volume'])
    hz.data.materials.append(vm)
    sc.cycles.volume_bounces = 0
    sc.cycles.volume_step_rate = 8.0

cd = bpy.data.cameras.new('Kam'); cam = bpy.data.objects.new('Kam', cd); sc.collection.objects.link(cam); sc.camera = cam
cd.clip_start = 0.1; cd.clip_end = 3000
os.makedirs(OUT, exist_ok=True)
for spec in CAMS:
    fn, e, t, lens = spec.split(':')
    ex, ey, ez = (float(v) for v in e.split(',')); tx, ty, tz = (float(v) for v in t.split(','))
    loc = Vector((-ex, -ey, ez)); tgt = Vector((-tx, -ty, tz))
    cam.location = loc
    cam.rotation_euler = (tgt - loc).to_track_quat('-Z', 'Y').to_euler()
    cd.lens = float(lens)
    sc.render.filepath = f'{OUT}/{NAME}_{fn}.png'
    t1 = time.time()
    bpy.ops.render.render(write_still=True)
    print('render', fn, round(time.time() - t1, 1), 's', flush=True)
