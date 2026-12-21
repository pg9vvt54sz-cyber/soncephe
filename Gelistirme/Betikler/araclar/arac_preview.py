# SON CEPHE - araç önizleme (Cycles): Unity'ye giden dokularla (BaseColor/Normal/MetallicSmoothness)
# kullanım: python -I arac_preview.py -- <arac.blend> <Ad> <cikis.jpg> "ex,ey,ez:tx,ty,tz:lens"
import sys, os, math, json
import bpy
from mathutils import Vector
a = sys.argv[sys.argv.index('--') + 1:]
bpy.ops.wm.open_mainfile(filepath=a[0]); n = a[1]; out = a[2]
cam_s = a[3]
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
