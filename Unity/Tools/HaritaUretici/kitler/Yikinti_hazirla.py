# SON CEPHE - "Yikinti" kiti hazırlığı (savaş molozu, kırık duvar, devrik kolon, eğik döşeme, beton blok, yıkık bina).
# Kaynak şekiller: OpenGameArt "Destroyed City Assets" (Fleurman, CC0) - tek FBX, minyatür ölçekli 61 mesh.
# Dokular: Poly Haven CC0 (beton / tuğla / sıva / moloz), parça uzayında kutu izdüşümü ile giydirilir.
# Her parça için: yüksek ayrıntılı sahne (tümsek + yüzlerce tuğla/parça + kaynak plakalar) kurulur, düşük üçgenli
# gövde (voksel birleştirme + azaltma, "kabuk") ve kaynak "kahraman" parçalar tek mesh yapılır, yeni UV açılır
# (smart project) ve Cycles ile PİŞİRİLİR: DIFFUSE (yalnız renk, ışıksız), NORMAL, ROUGHNESS, AO.
# Çıktı: <çıktı>/<slug>/<slug>.gltf + textures/<slug>_diff_*.png, _nor_gl_*.png, _arm_*.png  (ph_kit.py girdisi)
# kullanım: python -I Yikinti_hazirla.py -- <Destroyed_City_Assets.fbx> <src_doku klasörü> <çıktı klasörü> [slug ...]
import sys, os, math, glob, json, time
import bpy, bmesh
import numpy as np
from mathutils import Vector, Matrix, Euler
from mathutils import geometry as mgeo
from PIL import Image, ImageDraw
from scipy import ndimage

ARG = sys.argv[sys.argv.index('--') + 1:]
FBX, DOKU, OUT = ARG[0], ARG[1], ARG[2]
ISTENEN = ARG[3:]

# anahtar: (Poly Haven dokusu, bir karonun gerçek boyu m, seçenekler)
DOKULAR = {
    # kutu=True: yönsüz dokular dünya uzayında üç eksenli (BOX) izdüşümle; diğerleri parça uzayındaki 'src' UV ile
    'beton': ('dirty_concrete', 3.0, dict(toz=0.16, kutu=True, carp=(0.74, 0.74, 0.75))),
    'beton2': ('concrete_wall_008', 2.71, dict(toz=0.16, kutu=True, carp=(0.8, 0.8, 0.8))),
    'beton3': ('concrete_wall_006', 2.0, dict(toz=0.2, kutu=True, carp=(1.25, 1.22, 1.2))),
    'kaba': ('concrete_debris', 2.0, dict(toz=0.08, kutu=True)),
    'moloz': ('rubble', 2.0, dict(toz=0.08, kutu=True, carp=(0.86, 0.85, 0.84))),
    'siva': ('damaged_plaster', 1.85, dict(toz=0.15)),
    'siva2': ('rough_plaster_broken', 1.5, dict(toz=0.15, carp=(0.95, 0.95, 0.97))),
    'boya': ('peeling_painted_wall', 1.8, dict(toz=0.15, carp=(0.9, 0.93, 0.92))),
    'tugla': ('red_brick_03', 1.0, dict(toz=0.12, carp=(0.9, 0.84, 0.84))),
    'tugla2': ('brick_wall_02', 2.0, dict(toz=0.15)),
    'tugla_tek': ('concrete_debris', 0.8, dict(toz=0.22, kutu=True, renk=True)),      # tek tuğla: köşe rengi x doku greni
    'pas': ('rusty_metal_04', 0.7, dict(toz=0.05, kutu=True, carp=(0.8, 0.62, 0.5))),
    'asfalt': ('asphalt_02', 3.0, dict(toz=0.12, kutu=True)),
}
TOZ = (0.60, 0.585, 0.555)
MATS = {}
SRC = {}
GECICI = []          # parça bitince silinecek nesneler


def log(*a):
    print(*a, flush=True)


# ------------------------------------------------------------------ malzeme
def mix_rgba(nt, blend='MIX'):
    m = nt.nodes.new('ShaderNodeMix'); m.data_type = 'RGBA'; m.blend_type = blend
    fa = [s for s in m.inputs if s.name == 'Factor' and s.type == 'VALUE'][0]
    a = [s for s in m.inputs if s.name == 'A' and s.type == 'RGBA'][0]
    b = [s for s in m.inputs if s.name == 'B' and s.type == 'RGBA'][0]
    o = [s for s in m.outputs if s.type == 'RGBA'][0]
    return m, fa, a, b, o


def mat(key):
    if key in MATS:
        return MATS[key]
    slug, tile, opt = DOKULAR[key]
    d = os.path.join(DOKU, slug)

    def bul(*tags):
        for t in tags:
            g = sorted(glob.glob(os.path.join(d, f'{slug}_{t}_*.jpg')) + glob.glob(os.path.join(d, f'{slug}_{t}_*.png')))
            if g:
                return g[0]
        return None
    fd = bul('diff', 'diffuse', 'col'); fn = bul('nor_gl'); fa = bul('arm')
    assert fd, f'doku yok: {slug}'
    m = bpy.data.materials.new('Y_' + key); m.use_nodes = True
    m['tile'] = tile; m['key'] = key
    nt = m.node_tree; b = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
    kutu_ = bool(opt.get('kutu'))
    if kutu_:
        tco = nt.nodes.new('ShaderNodeTexCoord'); mp = nt.nodes.new('ShaderNodeMapping')
        mp.inputs['Scale'].default_value = (1.0 / tile, 1.0 / tile, 1.0 / tile); mp.inputs['Location'].default_value = (0.37, 0.61, 0.13)
        nt.links.new(tco.outputs['Object'], mp.inputs['Vector']); vec = mp.outputs['Vector']
    else:
        uv = nt.nodes.new('ShaderNodeUVMap'); uv.uv_map = 'src'; vec = uv.outputs['UV']

    def doku_dugumu(yol, renkli):
        t = nt.nodes.new('ShaderNodeTexImage'); t.image = bpy.data.images.load(yol, check_existing=True)
        if not renkli:
            t.image.colorspace_settings.name = 'Non-Color'
        if kutu_:
            t.projection = 'BOX'; t.projection_blend = 0.25
        nt.links.new(vec, t.inputs['Vector'])
        return t
    tc = doku_dugumu(fd, True)
    col = tc.outputs['Color']
    if opt.get('renk'):      # tek renk (mesh 'renk' niteliği) x doku greni
        bw = nt.nodes.new('ShaderNodeRGBToBW'); nt.links.new(col, bw.inputs[0])
        ma = nt.nodes.new('ShaderNodeMath'); ma.operation = 'MULTIPLY_ADD'; ma.inputs[1].default_value = 1.5; ma.inputs[2].default_value = 0.45
        nt.links.new(bw.outputs[0], ma.inputs[0])
        at = nt.nodes.new('ShaderNodeAttribute'); at.attribute_name = 'renk'
        _, f_, a_, b_, o_ = mix_rgba(nt, 'MULTIPLY'); f_.default_value = 1.0
        nt.links.new(at.outputs['Color'], a_); nt.links.new(ma.outputs[0], b_); col = o_
    if opt.get('carp'):
        _, f_, a_, b_, o_ = mix_rgba(nt, 'MULTIPLY'); f_.default_value = 1.0
        nt.links.new(col, a_); b_.default_value = (*opt['carp'], 1.0); col = o_
    toz = float(opt.get('toz', 0.0))
    if toz > 0:      # yukarı bakan yüzlere toz
        geo = nt.nodes.new('ShaderNodeNewGeometry'); sep = nt.nodes.new('ShaderNodeSeparateXYZ')
        nt.links.new(geo.outputs['True Normal'], sep.inputs[0])
        mr = nt.nodes.new('ShaderNodeMapRange')
        mr.inputs['From Min'].default_value = 0.2; mr.inputs['From Max'].default_value = 0.95
        mr.inputs['To Min'].default_value = 0.0; mr.inputs['To Max'].default_value = toz
        nt.links.new(sep.outputs['Z'], mr.inputs['Value'])
        _, f_, a_, b_, o_ = mix_rgba(nt, 'MIX')
        nt.links.new(mr.outputs['Result'], f_); nt.links.new(col, a_); b_.default_value = (*TOZ, 1.0); col = o_
    nt.links.new(col, b.inputs['Base Color'])
    if fn:
        tn = doku_dugumu(fn, False)
        nm = nt.nodes.new('ShaderNodeNormalMap'); nm.uv_map = 'src'; nm.inputs['Strength'].default_value = 0.7 if kutu_ else 1.0
        nt.links.new(tn.outputs['Color'], nm.inputs['Color']); nt.links.new(nm.outputs['Normal'], b.inputs['Normal'])
    if fa:
        ta = doku_dugumu(fa, False)
        sp = nt.nodes.new('ShaderNodeSeparateColor'); nt.links.new(ta.outputs['Color'], sp.inputs[0])
        nt.links.new(sp.outputs[1], b.inputs['Roughness'])
    else:
        b.inputs['Roughness'].default_value = 0.9
    b.inputs['Metallic'].default_value = 0.0
    MATS[key] = m
    return m


# ------------------------------------------------------------------ temel yardımcılar
def nesne(ad, me, gecici=True):
    ob = bpy.data.objects.new(ad, me); bpy.context.scene.collection.objects.link(ob)
    if gecici:
        GECICI.append(ob)
    return ob


def only(obs, active=None):
    if not isinstance(obs, (list, tuple)):
        obs = [obs]
    for o in bpy.context.view_layer.objects:
        o.select_set(False)
    for o in obs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = active or obs[0]


def tri_count(ob):
    return sum(len(p.vertices) - 2 for p in ob.data.polygons)


def bbox(me):
    V = np.array([v.co[:] for v in me.vertices]); return V.min(0), V.max(0)


def mat_slot(me, key):
    m = mat(key)
    for i, x in enumerate(me.materials):
        if x == m:
            return i
    me.materials.append(m); return len(me.materials) - 1


def kup_uv(me, rng, ust=False):
    """'src' UV: parça uzayında kutu izdüşümü (malzemenin karo boyuna göre), rastgele kaydırma. ust=True: yalnız üstten."""
    while me.uv_layers:
        me.uv_layers.remove(me.uv_layers[0])
    uvl = me.uv_layers.new(name='src')
    if 'renk' not in me.color_attributes:
        me.color_attributes.new('renk', 'FLOAT_COLOR', 'POINT')
    n = len(me.loops)
    co = np.zeros(len(me.vertices) * 3); me.vertices.foreach_get('co', co); co = co.reshape(-1, 3)
    lv = np.zeros(n, np.int64); me.loops.foreach_get('vertex_index', lv)
    npol = len(me.polygons)
    nor = np.zeros(npol * 3); me.polygons.foreach_get('normal', nor); nor = nor.reshape(-1, 3)
    ls = np.zeros(npol, np.int64); me.polygons.foreach_get('loop_start', ls)
    lt = np.zeros(npol, np.int64); me.polygons.foreach_get('loop_total', lt)
    mi = np.zeros(npol, np.int64); me.polygons.foreach_get('material_index', mi)
    tiles = np.array([float(m['tile']) if m else 2.0 for m in me.materials] or [2.0])
    pol_of_loop = np.repeat(np.arange(npol), lt)
    # döngüler çokgen sırasıyla dizilidir (loop_start artan) - Blender bunu garanti eder
    order = np.argsort(ls, kind='stable'); pol_of_loop = np.repeat(order, lt[order])
    ax = np.argmax(np.abs(nor), axis=1)
    if ust:
        ax[:] = 2
    a = ax[pol_of_loop]; c = co[lv]
    u = np.where(a == 0, c[:, 1], c[:, 0]); v = np.where(a == 2, c[:, 1], c[:, 2])
    t = tiles[np.clip(mi[pol_of_loop], 0, len(tiles) - 1)]
    off = rng.random(2) * 7.0
    uv = np.stack([u / t + off[0], v / t + off[1]], 1)
    uvl.data.foreach_set('uv', uv.ravel())


def golge(me, angle=math.radians(42)):
    """FBX'ten gelen (bu dosyada bozuk) özel köşe normallerini atar; açıya göre yumuşak/keskin gölgeleme kurar"""
    for ad in ('custom_normal',):
        if ad in me.attributes:
            me.attributes.remove(me.attributes[ad])
    bm = bmesh.new(); bm.from_mesh(me)
    for f in bm.faces:
        f.smooth = True
    for e in bm.edges:
        e.smooth = len(e.link_faces) == 2 and e.calc_face_angle(0.0) < angle
    bm.to_mesh(me); bm.free(); me.update()


def normal_duzelt(me, kaynak_birlestir=1e-5):
    bm = bmesh.new(); bm.from_mesh(me)
    if kaynak_birlestir:
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=kaynak_birlestir)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me); bm.free(); me.update()


def olcekle(me, hedef):
    """sınır kutusunu hedef (sx, sy, sz) yapar; None olan eksen verilenlerin ortalama çarpanını alır. XY ortalanır, min z = 0."""
    mn, mx = bbox(me); d = np.maximum(mx - mn, 1e-6)
    f = [None if h is None else h / d[i] for i, h in enumerate(hedef)]
    known = [x for x in f if x is not None]; avg = float(np.mean(known)) if known else 1.0
    f = [avg if x is None else x for x in f]
    c = np.array([(mn[0] + mx[0]) / 2, (mn[1] + mx[1]) / 2, mn[2]])
    me.transform(Matrix.Diagonal((f[0], f[1], f[2], 1.0)) @ Matrix.Translation(-Vector(c)))
    me.update()
    return f


def kaynak(ad, tip, mats, hedef=None, rng=None, yatir=False, kalin=None, enbuyuk=None, carpan=(1, 1, 1)):
    """OGA kaynak meshinin kopyası: Z yukarı, metre. tip: 'plaka' (kalınlık Z), 'duvar' (kalınlık Y), 'kiris' (uzun eksen Z), 'kaya'.
    mats: {'ust': anahtar, 'kenar': anahtar, 'pas': anahtar}"""
    o = SRC[ad]; me = o.data.copy()
    me.transform(o.matrix_world.to_3x3().to_4x4()); me.update()
    normal_duzelt(me)
    golge(me)
    mn, mx = bbox(me); d = mx - mn
    if tip == 'duvar' and d[0] < d[1]:
        me.transform(Matrix.Rotation(math.radians(90), 4, 'Z')); me.update()
    names = [m.name if m else '' for m in me.materials]
    sinif = []
    for p in me.polygons:
        nm = names[p.material_index] if p.material_index < len(names) else ''
        n = p.normal
        if 'tal' in nm and 'Rou' in nm:       # Métal_Rouillé
            sinif.append('pas')
        elif tip == 'plaka':
            sinif.append('ust' if abs(n.z) > 0.6 else 'kenar')
        elif tip == 'duvar':
            sinif.append('ust' if abs(n.y) > 0.6 else 'kenar')
        elif tip == 'kiris':
            sinif.append('kenar' if abs(n.z) > 0.6 else 'ust')
        else:
            sinif.append('kenar' if 'Rock' in nm else 'ust')
    me.materials.clear()
    idx = {}
    for k in ('ust', 'kenar', 'pas'):
        idx[k] = mat_slot(me, mats.get(k, mats.get('ust', 'beton')))
    for p, s in zip(me.polygons, sinif):
        p.material_index = idx[s]
    if yatir:        # duvar parçasını yere yatır (kalınlık Z olsun)
        me.transform(Matrix.Rotation(math.radians(-90), 4, 'X')); me.update()
    if enbuyuk is not None:
        mn, mx = bbox(me); d = mx - mn
        hedef = tuple((d / d.max() * enbuyuk * np.array(carpan)).tolist())
    f = olcekle(me, hedef if hedef is not None else (None, None, None))
    if kalin is not None:      # kaynak plakalar 0.05 birim kalın: gerçek kalınlığa getir (sarkan parçalar/donatı ile birlikte)
        a = 1 if (tip == 'duvar' and not yatir) else 2
        g = [1.0, 1.0, 1.0]; g[a] = (kalin / 0.05) / f[a]
        me.transform(Matrix.Diagonal((g[0], g[1], g[2], 1.0))); me.update()
        olcekle(me, (None, None, None))
    kup_uv(me, rng or np.random.default_rng(1))
    return nesne(ad, me)


TUGLA_RENK = [(0.50, 0.22, 0.15), (0.45, 0.18, 0.12), (0.56, 0.27, 0.18), (0.40, 0.17, 0.13), (0.60, 0.36, 0.26), (0.52, 0.30, 0.22),
              (0.47, 0.20, 0.13), (0.52, 0.50, 0.47), (0.66, 0.55, 0.38), (0.58, 0.55, 0.50)]


def renk_ver(me, rng):
    c = np.array(TUGLA_RENK[int(rng.integers(len(TUGLA_RENK)))]) * rng.uniform(0.8, 1.05)
    c = c * 0.82 + c.mean() * 0.18
    lin = np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)
    a = me.color_attributes['renk']
    a.data.foreach_set('color', np.tile(np.append(lin, 1.0), len(me.vertices)))


def kutu(dx, dy, dz, key, rng, kenar=None):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts:
        v.co = Vector((v.co.x * dx, v.co.y * dy, v.co.z * dz))
    me = bpy.data.meshes.new('kutu'); bm.to_mesh(me); bm.free()
    mat_slot(me, key)
    if kenar:
        k = mat_slot(me, kenar)
        for p in me.polygons:
            if abs(p.normal.z) < 0.5:
                p.material_index = k
    kup_uv(me, rng)
    return nesne('kutu', me)


def cokgen_plaka(rng, r, t, ust, kenar, alt=None):
    """düzensiz çokgen prizma (kırık plaka parçası): yarıçap ~r, kalınlık t"""
    n = int(rng.integers(5, 8)); ang = np.sort(rng.uniform(0, 2 * math.pi, n)); rr = r * rng.uniform(0.55, 1.0, n)
    pts = [(rr[i] * math.cos(ang[i]), rr[i] * math.sin(ang[i])) for i in range(n)]
    bm = bmesh.new()
    top = [bm.verts.new((x, y, t / 2)) for x, y in pts]; bot = [bm.verts.new((x * 0.96, y * 0.96, -t / 2)) for x, y in pts]
    ft = bm.faces.new(top); fb = bm.faces.new(bot[::-1]); sides = []
    for i in range(n):
        j = (i + 1) % n; sides.append(bm.faces.new((top[i], bot[i], bot[j], top[j])))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new('plaka'); bm.to_mesh(me); bm.free()
    iu = mat_slot(me, ust); ik = mat_slot(me, kenar); ia = mat_slot(me, alt or ust)
    for p in me.polygons:
        p.material_index = iu if p.normal.z > 0.6 else (ia if p.normal.z < -0.6 else ik)
    kup_uv(me, rng)
    return nesne('plaka', me)


def demir(rng, bas, yon, uzun, kiv=0.35, r=0.014, n=3):
    """inşaat demiri: bas noktasından yon doğrultusunda, hafif kıvrık, üçgen kesitli çubuk"""
    p = Vector(bas); d = Vector(yon).normalized(); pts = [p.copy()]
    for i in range(n):
        d = (d + Vector(rng.normal(0, kiv, 3)) + Vector((0, 0, -0.12 * kiv * (i + 1)))).normalized()
        p = p + d * (uzun / n); pts.append(p.copy())
    bm = bmesh.new(); rings = []
    for i, q in enumerate(pts):
        t = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
        a = t.orthogonal().normalized(); b = t.cross(a)
        rings.append([bm.verts.new(q + (a * math.cos(k * 2.094) + b * math.sin(k * 2.094)) * r) for k in range(3)])
    for i in range(len(rings) - 1):
        for k in range(3):
            bm.faces.new((rings[i][k], rings[i][(k + 1) % 3], rings[i + 1][(k + 1) % 3], rings[i + 1][k]))
    bm.faces.new(rings[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new('demir'); bm.to_mesh(me); bm.free()
    mat_slot(me, 'pas'); kup_uv(me, rng)
    return nesne('demir', me)


def kolon_mesh(rng, L, a, b=None, kirik=(True, True), demirli=(False, True), key='beton2'):
    """betonarme kolon/kiriş parçası: Z ekseni boyunca 0..L, pahlı kare kesit, kırık uçlar, uçtan çıkan donatı"""
    b = b or a; c = min(a, b) * 0.07
    prof = [(-a / 2 + c, -b / 2), (a / 2 - c, -b / 2), (a / 2, -b / 2 + c), (a / 2, b / 2 - c), (a / 2 - c, b / 2), (-a / 2 + c, b / 2),
            (-a / 2, b / 2 - c), (-a / 2, -b / 2 + c)]
    bm = bmesh.new()
    jag = min(0.16, a * 0.4)
    r0 = [bm.verts.new((x, y, (rng.uniform(-jag, jag * 0.3) if kirik[0] else 0.0))) for x, y in prof]
    r1 = [bm.verts.new((x, y, L + (rng.uniform(-jag * 0.3, jag) if kirik[1] else 0.0))) for x, y in prof]
    c0 = bm.verts.new((rng.uniform(-a, a) * 0.2, rng.uniform(-b, b) * 0.2, rng.uniform(-jag, jag) * 0.8 if kirik[0] else 0.0))
    c1 = bm.verts.new((rng.uniform(-a, a) * 0.2, rng.uniform(-b, b) * 0.2, L + (rng.uniform(-jag, jag) * 0.8 if kirik[1] else 0.0)))
    n = len(prof); yan = []; uc = []
    for i in range(n):
        j = (i + 1) % n
        yan.append(bm.faces.new((r0[i], r0[j], r1[j], r1[i])))
        uc.append(bm.faces.new((r0[j], r0[i], c0))); uc.append(bm.faces.new((r1[i], r1[j], c1)))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    for f in bm.faces:
        f.smooth = False
    me = bpy.data.meshes.new('kolon'); iy = mat_slot(me, key); iu = mat_slot(me, 'kaba')
    for f in yan:
        f.material_index = iy
    for f in uc:
        f.material_index = iu
    bm.to_mesh(me); bm.free(); me.update()
    kup_uv(me, rng)
    obs = [nesne('kolon', me)]
    for uci, var in enumerate(demirli):
        if not var:
            continue
        for sx in (-1, 1):
            for sy in (-1, 1):
                z = (L - 0.06) if uci else 0.06
                obs.append(demir(rng, (sx * (a / 2 - 0.06), sy * (b / 2 - 0.06), z), (sx * 0.15, sy * 0.15, 1.0 if uci else -1.0),
                                 float(rng.uniform(0.3, 0.6)), kiv=0.3, r=0.016))
    return birlestir(obs, 'kolon') if len(obs) > 1 else obs[0]


def uygula(ob, loc=(0, 0, 0), rot=(0, 0, 0), M=None):
    """dönüşümü mesh'e işler (rot derece, XYZ Euler)"""
    if M is None:
        M = Matrix.Translation(Vector(loc)) @ Euler([math.radians(a) for a in rot], 'XYZ').to_matrix().to_4x4()
    ob.data.transform(M); ob.data.update()
    return ob


def kopya(ob, ad=None, gecici=True):
    c = ob.copy(); c.data = ob.data.copy(); c.name = ad or ob.name
    bpy.context.scene.collection.objects.link(c)
    if gecici:
        GECICI.append(c)
    return c


def birlestir(obs, ad):
    obs = [o for o in obs if o is not None]
    only(obs, obs[0])
    if len(obs) > 1:
        bpy.ops.object.join()
    ob = bpy.context.view_layer.objects.active; ob.name = ad
    for o in obs[1:]:
        if o in GECICI:
            GECICI.remove(o)
    return ob


def azalt(ob, hedef):
    n = tri_count(ob)
    if n > hedef:
        only(ob)
        m = ob.modifiers.new('dec', 'DECIMATE'); m.ratio = max(0.002, hedef / n); m.use_collapse_triangulate = True
        bpy.ops.object.modifier_apply(modifier='dec')
    return ob


def zemin_kes(ob, z=0.0):
    """z altında kalanı at (kapak yok), tabana bakan ve yere yapışık yüzleri sil"""
    bm = bmesh.new(); bm.from_mesh(ob.data)
    bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, z), plane_no=(0, 0, 1), clear_inner=True)
    sil = [f for f in bm.faces if f.normal.z < -0.7 and max(v.co.z for v in f.verts) < z + 0.02]
    if sil:
        bmesh.ops.delete(bm, geom=sil, context='FACES')
    bm.to_mesh(ob.data); bm.free(); ob.data.update()


def keskin(ob, angle=math.radians(42)):
    """ph_kit.py'deki smooth() ile aynı kural (pişirme ve oyun normalleri uyuşsun)"""
    me = ob.data; bm = bmesh.new(); bm.from_mesh(me)
    for f in bm.faces:
        f.smooth = True
    for e in bm.edges:
        e.smooth = len(e.link_faces) == 2 and e.calc_face_angle(0.0) < angle
    bm.to_mesh(me); bm.free(); me.update()


# ------------------------------------------------------------------ gürültü ve tümsek
def fbm(x, y, seed, freq=1.0, oct=4, gain=0.5):
    tot = np.zeros_like(x, dtype=np.float64); amp = 1.0; norm = 0.0
    for o in range(oct):
        r = np.random.default_rng(seed * 131 + o * 17 + 5).random((64, 64))
        xi = x * freq + 13.7 * o; yi = y * freq + 7.3 * o
        x0 = np.floor(xi).astype(np.int64); y0 = np.floor(yi).astype(np.int64)
        fx = xi - x0; fy = yi - y0; fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy)
        a = r[x0 % 64, y0 % 64]; b = r[(x0 + 1) % 64, y0 % 64]; c = r[x0 % 64, (y0 + 1) % 64]; d = r[(x0 + 1) % 64, (y0 + 1) % 64]
        tot += amp * ((a * (1 - fx) + b * fx) * (1 - fy) + (c * (1 - fx) + d * fx) * fy)
        norm += amp; amp *= gain; freq *= 2.0
    return tot / norm * 2.0 - 1.0


class Tumsek:
    """moloz tümseği: düzensiz kenarlı, engebeli yükseklik alanı"""

    def __init__(self, rx, ry, h, seed, adim=0.05, merkez=(0.0, 0.0), sivri=0.4, engebe=0.22):
        self.rx, self.ry, self.h, self.cx, self.cy, self.adim = rx, ry, h, merkez[0], merkez[1], adim
        rng = np.random.default_rng(seed)
        self.xs = np.arange(-rx * 1.3, rx * 1.3 + adim, adim) + self.cx
        self.ys = np.arange(-ry * 1.3, ry * 1.3 + adim, adim) + self.cy
        X, Y = np.meshgrid(self.xs, self.ys, indexing='ij')
        xn = (X - self.cx) / rx; yn = (Y - self.cy) / ry
        th = np.arctan2(yn, xn); r = np.hypot(xn, yn)
        p = rng.uniform(0, 6.28, 5)
        R = 1 + 0.15 * np.sin(2 * th + p[0]) + 0.10 * np.sin(3 * th + p[1]) + 0.07 * np.sin(5 * th + p[2]) + 0.04 * np.sin(9 * th + p[3])
        R = R / 1.30
        t = np.clip(r / R, 0, 1.5)
        tt = np.clip(t, 0, 1)
        prof = (1 - sivri) * np.cos(tt * math.pi / 2) ** 2 + sivri * (1 - tt)
        env = np.clip(prof * 3.0, 0, 1)
        n1 = fbm(X, Y, seed, freq=0.9 / max(0.6, min(rx, ry) * 0.5), oct=3)
        n2 = fbm(X, Y, seed + 3, freq=3.2, oct=3)
        Z = h * prof * (1.0 + engebe * 1.2 * n1) + env * (0.05 * h + 0.03) * n2
        Z = np.where(t >= 1.0, -0.08, Z)
        self.Z = Z

    def yuk(self, x, y):
        fx = (np.asarray(x, dtype=np.float64) - self.xs[0]) / self.adim; fy = (np.asarray(y, dtype=np.float64) - self.ys[0]) / self.adim
        nx, ny = self.Z.shape
        fx = np.clip(fx, 0, nx - 1.001); fy = np.clip(fy, 0, ny - 1.001)
        i = np.floor(fx).astype(int); j = np.floor(fy).astype(int); a = fx - i; b = fy - j
        Z = self.Z
        return (Z[i, j] * (1 - a) + Z[i + 1, j] * a) * (1 - b) + (Z[i, j + 1] * (1 - a) + Z[i + 1, j + 1] * a) * b

    def normal(self, x, y, e=0.12):
        dx = (self.yuk(x + e, y) - self.yuk(x - e, y)) / (2 * e); dy = (self.yuk(x, y + e) - self.yuk(x, y - e)) / (2 * e)
        return Vector((-float(dx), -float(dy), 1.0)).normalized()

    def mesh(self, key, rng, kati=False, alt=-0.45):
        """yükseklik alanı yüzeyi; kati=True ise alt kapaklı kapalı gövde (voksel birleştirme için)"""
        nx, ny = self.Z.shape
        Z = np.maximum(self.Z, -0.08)
        X, Y = np.meshgrid(self.xs, self.ys, indexing='ij')
        V = np.stack([X.ravel(), Y.ravel(), Z.ravel()], 1)
        ii, jj = np.meshgrid(np.arange(nx - 1), np.arange(ny - 1), indexing='ij')
        a = (ii * ny + jj).ravel(); b = ((ii + 1) * ny + jj).ravel(); c = ((ii + 1) * ny + jj + 1).ravel(); d = (ii * ny + jj + 1).ravel()
        F = np.stack([a, b, c, d], 1)
        if not kati:
            keep = (Z.ravel()[F] > -0.02).any(1); F = F[keep]
            faces = [tuple(f) for f in F.tolist()]; verts = V.tolist()
        else:
            n = len(V); Vb = V.copy(); Vb[:, 2] = alt
            faces = [tuple(f) for f in F.tolist()] + [(f[3] + n, f[2] + n, f[1] + n, f[0] + n) for f in F.tolist()]
            # kenar duvarları
            def kenar(idx):
                for k in range(len(idx) - 1):
                    faces.append((idx[k + 1], idx[k], idx[k] + n, idx[k + 1] + n))
            kenar([i * ny for i in range(nx)]); kenar([i * ny + ny - 1 for i in range(nx)][::-1])
            kenar([j for j in range(ny)][::-1]); kenar([(nx - 1) * ny + j for j in range(ny)])
            verts = np.vstack([V, Vb]).tolist()
        me = bpy.data.meshes.new('tumsek'); me.from_pydata(verts, [], faces); me.update()
        if not kati:
            bm = bmesh.new(); bm.from_mesh(me)
            bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
            bm.to_mesh(me); bm.free()
            for p in me.polygons:
                p.use_smooth = True
            mat_slot(me, key); kup_uv(me, rng, ust=True)
        else:
            normal_duzelt(me, 0)
        return nesne('tumsek', me)


# ------------------------------------------------------------------ parça kurucu
class Parca:
    def __init__(self, slug, seed):
        self.slug = slug; self.rng = np.random.default_rng(seed); self.seed = seed
        self.yuksek = []      # pişirme kaynağı (yüksek ayrıntı, malzemeli)
        self.dusuk = []       # oyuna giden keskin parçalar ("kahraman")
        self.kutle = []       # voksel kabuğa girecek kapalı gövdeler
        self.T = None; self.kabuk_tri = 0; self.voksel = 0.04

    def tumsek(self, rx, ry, h, key='kaba', merkez=(0, 0), adim=0.05, **kw):
        self.T = Tumsek(rx, ry, h, self.seed, adim=adim, merkez=merkez, **kw)
        self.yuksek.append(self.T.mesh(key, self.rng))
        self.kutle.append(self.T.mesh(key, self.rng, kati=True))
        return self.T

    def kahraman(self, ob, loc=(0, 0, 0), rot=(0, 0, 0), dec=None, M=None, kutle=False):
        """ob yüksek listesine girer; kopyası (istenirse azaltılmış) oyun meshine girer"""
        uygula(ob, loc, rot, M)
        self.yuksek.append(ob)
        if kutle:
            self.kutle.append(kopya(ob)); return ob
        lo = kopya(ob)
        if dec:
            azalt(lo, dec)
        self.dusuk.append(lo)
        return ob

    def yasla(self, ob, x, y, dik=0.0, yaw=0.0, gom=0.08, dec=None):
        """plakayı (kalınlık Z) tümsek yamacına yatırır: üst yüzü dışarı/yukarı bakar; 'dik' derece kadar daha dikleştirilir"""
        T = self.T; n = T.normal(x, y, e=0.45)
        h = Vector((n.x, n.y, 0.0))
        h = h.normalized() if h.length > 1e-3 else Vector((1, 0, 0))
        ang = math.acos(max(-1.0, min(1.0, n.z))) + math.radians(dik)
        n2 = Vector((0, 0, 1)) * math.cos(ang) + h * math.sin(ang)
        q = Vector((0, 0, 1)).rotation_difference(n2).to_matrix().to_4x4()
        M = Matrix.Translation(Vector((x, y, float(T.yuk(x, y)))) - n2 * gom) @ q @ Matrix.Rotation(math.radians(yaw), 4, 'Z')
        return self.kahraman(ob, M=M, dec=dec)

    def yatir(self, ob, x, y, yon, dec=None, yuksel=0.0):
        """Z eksenli kirişi (0..L) yere/tümseğe yatırır: iki ucu yüzeye oturur. yon: derece (XY'de doğrultu)"""
        T = self.T; mn, mx = bbox(ob.data); L = float(mx[2] - mn[2]); r = float(min(mx[0] - mn[0], mx[1] - mn[1])) / 2
        d = Vector((math.cos(math.radians(yon)), math.sin(math.radians(yon)), 0.0))
        p0 = Vector((x, y, 0.0)) - d * (L / 2); p1 = Vector((x, y, 0.0)) + d * (L / 2)
        z0 = max(0.0, float(T.yuk(p0.x, p0.y))) if T is not None else 0.0; z1 = max(0.0, float(T.yuk(p1.x, p1.y))) if T is not None else 0.0
        A = Vector((p0.x, p0.y, z0 + r * 0.85 + yuksel)); B = Vector((p1.x, p1.y, z1 + r * 0.85 + yuksel))
        q = Vector((0, 0, 1)).rotation_difference((B - A).normalized()).to_matrix().to_4x4()
        return self.kahraman(ob, M=Matrix.Translation(A) @ q @ Matrix.Rotation(float(self.rng.uniform(-0.2, 0.2)), 4, 'Z'), dec=dec)

    def sac(self, n, tur, boy, keys, gom=(-0.25, 0.7), hmin=0.03, egim=22, alan=None):
        """tümsek yüzeyine n parça saç. tur: 'tugla' | 'parca' | 'plaka'"""
        T = self.T; rng = self.rng; k = 0; dene = 0
        while k < n and dene < n * 60:
            dene += 1
            x = rng.uniform(-T.rx * 1.2, T.rx * 1.2) + T.cx; y = rng.uniform(-T.ry * 1.2, T.ry * 1.2) + T.cy
            if alan and not alan(x, y):
                continue
            h = float(T.yuk(x, y))
            if h < hmin:
                continue
            s = float(np.exp(rng.uniform(math.log(boy[0]), math.log(boy[1]))))
            key = keys[int(rng.integers(len(keys)))]
            if tur == 'tugla':
                yarim = rng.random() < 0.3
                ob = kutu(0.22 * s * (0.5 if yarim else 1.0), 0.105 * s, 0.065 * s, key, rng); kal = 0.065 * s; buyuk = 0.22 * s
                renk_ver(ob.data, rng)
            elif tur == 'plaka':
                kal = float(rng.uniform(0.09, 0.2)); ob = cokgen_plaka(rng, s * 0.5, kal, key[0], key[1], key[2] if len(key) > 2 else None); buyuk = s
            else:
                ad = ('Rock_1', 'Rock_2', 'Rock_3', 'Rock_1')[int(rng.integers(4))]
                ob = kaynak(ad, 'kaya', {'ust': key[0], 'kenar': key[1]}, rng=rng, enbuyuk=s, carpan=rng.uniform(0.75, 1.25, 3))
                me = ob.data; mn, mx = bbox(me); me.transform(Matrix.Translation((0, 0, -(mx[2] - mn[2]) / 2)))
                kal = float(mx[2] - mn[2]); buyuk = s
            nrm = T.normal(x, y)
            q = Vector((0, 0, 1)).rotation_difference(nrm).to_matrix().to_4x4()
            if rng.random() < 0.10:
                rr = Euler(rng.uniform(0, 6.28, 3).tolist()).to_matrix().to_4x4()
            else:
                rr = Euler((math.radians(rng.normal(0, egim)), math.radians(rng.normal(0, egim)), rng.uniform(0, 6.28))).to_matrix().to_4x4()
            p = Vector((x, y, h)) + nrm * (kal * 0.5 * float(rng.uniform(*gom)))
            uygula(ob, M=Matrix.Translation(p) @ q @ rr)
            self.yuksek.append(ob)
            if buyuk > 0.24:
                self.kutle.append(kopya(ob))
            k += 1
        return k


def kabuk_yap(P, hedef_tri):
    """kütle gövdelerini voksel ile birleştir, zemini kes, üçgen azalt -> oyun için tek parça 'kabuk'"""
    obs = [kopya(o) for o in P.kutle]
    for o in obs:
        while o.data.materials:
            o.data.materials.pop()
    ob = birlestir(obs, 'kabuk')
    only(ob)
    m = ob.modifiers.new('r', 'REMESH'); m.mode = 'VOXEL'; m.voxel_size = P.voksel; m.adaptivity = 0.0
    bpy.ops.object.modifier_apply(modifier='r')
    bm = bmesh.new(); bm.from_mesh(ob.data)
    bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, 0.0), plane_no=(0, 0, 1), clear_inner=True)
    # küçük kopuk adaları at
    seen = set(); adalar = []
    for f in bm.faces:
        if f in seen:
            continue
        st = [f]; seen.add(f); isl = []
        while st:
            g = st.pop(); isl.append(g)
            for e in g.edges:
                for h in e.link_faces:
                    if h not in seen:
                        seen.add(h); st.append(h)
        adalar.append(isl)
    adalar.sort(key=len, reverse=True)
    for isl in adalar[1:]:
        if len(isl) < 0.03 * len(adalar[0]):
            bmesh.ops.delete(bm, geom=isl, context='FACES')
    bm.to_mesh(ob.data); bm.free(); ob.data.update()
    n0 = tri_count(ob)
    azalt(ob, hedef_tri)
    bm = bmesh.new(); bm.from_mesh(ob.data)
    for e in bm.edges:
        if len(e.link_faces) == 1:
            for v in e.verts:
                if v.co.z < 0.12:
                    v.co.z = 0.0
    bm.to_mesh(ob.data); bm.free(); ob.data.update()
    log('  kabuk', n0, '->', tri_count(ob), 'üçgen')
    return ob


def uv_alan_orani(me, N=512):
    """UV üçgen alanları toplamı / kapladığı piksel alanı (>1.1 ise çakışma var)"""
    uvl = me.uv_layers.active.data; uv = np.array([d.uv[:] for d in uvl])
    lo = uv.min(0); span = max(1e-9, float((uv.max(0) - lo).max())); uv = (uv - lo) / span
    im = Image.new('L', (N, N), 0); dr = ImageDraw.Draw(im); alan = 0.0
    for p in me.polygons:
        q = uv[list(p.loop_indices)]
        for k in range(1, len(q) - 1):
            alan += abs((q[k][0] - q[0][0]) * (q[k + 1][1] - q[0][1]) - (q[k + 1][0] - q[0][0]) * (q[k][1] - q[0][1])) / 2
        dr.polygon([(a * (N - 1), b * (N - 1)) for a, b in q], fill=255)
    kap = float((np.asarray(im) > 0).mean())
    return alan / max(kap, 1e-9)


def uv_ac(ob, tek_ada, aci):
    me = ob.data
    while me.uv_layers:
        me.uv_layers.remove(me.uv_layers[0])
    me.uv_layers.new(name='bake')
    bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.triangulate(bm, faces=bm.faces); sinir = any(len(e.link_faces) == 1 for e in bm.edges)
    bm.to_mesh(me); bm.free(); me.update()
    only(ob)
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT')
    ok = False
    if tek_ada and sinir:
        for yontem in ('MINIMUM_STRETCH', 'ANGLE_BASED'):
            try:
                bpy.ops.uv.unwrap(method=yontem, margin=0.01)
            except Exception as ex:
                log('  unwrap', yontem, 'olmadı:', str(ex)[:80]); continue
            bpy.ops.object.mode_set(mode='OBJECT')
            oran = uv_alan_orani(me)
            log(f'  kabuk UV {yontem}: alan oranı {oran:.3f}')
            bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT')
            if oran < 1.12:
                ok = True; break
    if not ok:
        bpy.ops.uv.smart_project(angle_limit=math.radians(aci), island_margin=0.01, area_weight=0.0, correct_aspect=True, scale_to_bounds=False)
    bpy.ops.object.mode_set(mode='OBJECT')


def uv_maske(me, N):
    im = Image.new('L', (N, N), 0); dr = ImageDraw.Draw(im)
    uvl = me.uv_layers.active.data
    for p in me.polygons:
        pts = [(uvl[li].uv[0] * N, (1.0 - uvl[li].uv[1]) * N) for li in p.loop_indices]
        dr.polygon(pts, fill=255, outline=255)
    return np.asarray(im) > 0


def pisir(P, low, N, kafes, isin, ao_k=0.5):
    sc = bpy.context.scene
    highs = [o for o in P.yuksek]
    hi = birlestir(highs, 'yuksek')
    bm_mat = bpy.data.materials.new('BAKE'); bm_mat.use_nodes = True
    nt = bm_mat.node_tree; tex = nt.nodes.new('ShaderNodeTexImage'); nt.nodes.active = tex
    low.data.materials.clear(); low.data.materials.append(bm_mat)
    for p in low.data.polygons:
        p.material_index = 0
    res = {}
    for tur in ('DIFFUSE', 'NORMAL', 'ROUGHNESS', 'AO'):
        t0 = time.time()
        img = bpy.data.images.new(f'{P.slug}_{tur}', N, N, alpha=True)
        img.generated_color = (0, 0, 0, 0)
        if tur != 'DIFFUSE':
            img.colorspace_settings.name = 'Non-Color'
        tex.image = img; nt.nodes.active = tex
        only([hi, low], low)
        sc.cycles.samples = 32 if tur == 'AO' else 3
        kw = dict(type=tur, use_selected_to_active=True, cage_extrusion=kafes, max_ray_distance=isin, margin=3, margin_type='EXTEND',
                  use_clear=True, target='IMAGE_TEXTURES')
        if tur == 'DIFFUSE':
            kw['pass_filter'] = {'COLOR'}
        if tur == 'NORMAL':
            kw['normal_space'] = 'TANGENT'
        bpy.ops.object.bake(**kw)
        buf = np.zeros(N * N * 4, np.float32); img.pixels.foreach_get(buf)
        res[tur] = buf.reshape(N, N, 4)[::-1].copy()
        bpy.data.images.remove(img)
        log(f'  pişti {tur} {time.time() - t0:.1f}s alfa ort {res[tur][..., 3].mean():.3f}')
    mask = uv_maske(low.data, N)
    alpha = res['DIFFUSE'][..., 3]
    gecerli = alpha > 0.5
    if gecerli.mean() > 0.98 or gecerli.mean() < 0.02:      # alfa bilgi vermiyorsa UV maskesi
        gecerli = mask
    kacan = float((mask & ~gecerli).sum()) / max(1, int(mask.sum()))
    idx = ndimage.distance_transform_edt(~gecerli, return_distances=False, return_indices=True)

    def doldur(a):
        return a[idx[0], idx[1]]
    dif = doldur(res['DIFFUSE'][..., :3]); nor = doldur(res['NORMAL'][..., :3]); rgh = doldur(res['ROUGHNESS'][..., :1])[..., 0]
    ao = doldur(res['AO'][..., :1])[..., 0]
    # teğet normali sınırla: ters yüze çarpan ışınlar (nz<0) düz yapılır, çok dik olanlar ~63 dereceye çekilir (kararma / pırıltı olmasın)
    nv = nor * 2.0 - 1.0; ters = nv[..., 2] < 0.0
    nv[ters] = (0.0, 0.0, 1.0)
    xy = np.hypot(nv[..., 0], nv[..., 1]); lim = 0.893
    kis = np.where(xy > lim, lim / np.maximum(xy, 1e-6), 1.0)
    nv[..., 0] *= kis; nv[..., 1] *= kis; nv[..., 2] = np.sqrt(np.clip(1.0 - nv[..., 0] ** 2 - nv[..., 1] ** 2, 0.0, 1.0))
    nor = nv * 0.5 + 0.5
    ters_oran = float((ters & mask).sum()) / max(1, int(mask.sum()))
    ao = ndimage.gaussian_filter(ao, sigma=1.3 * N / 1024.0)      # 32 örnekli AO'nun benek gürültüsünü yumuşat
    ao2 = 0.18 + 0.82 * np.clip((ao - 0.12) / 0.80, 0, 1)
    dif = dif * (1.0 - ao_k + ao_k * ao2)[..., None]
    arm = np.stack([ao2, rgh, np.zeros_like(rgh)], 2)
    d = os.path.join(OUT, P.slug, 'textures'); os.makedirs(d, exist_ok=True)
    sfx = f'{N // 1024}k' if N >= 1024 else str(N)
    yol = {}
    for ad, a in (('diff', dif), ('nor_gl', nor), ('arm', arm)):
        yol[ad] = os.path.join(d, f'{P.slug}_{ad}_{sfx}.png')
        Image.fromarray((np.clip(a, 0, 1) * 255 + 0.5).astype(np.uint8), 'RGB').save(yol[ad])
    siyah = float(((dif.max(2) < 0.03) & mask).sum()) / max(1, int(mask.sum()))
    log(f'  doluluk {mask.mean():.2f}  kaçan ışın {kacan * 100:.2f}%  ters normal {ters_oran * 100:.2f}%  siyah piksel {siyah * 100:.2f}%  ort renk {dif[mask].mean(0).round(3).tolist()}')
    bpy.data.materials.remove(bm_mat)
    if hi in GECICI:
        GECICI.remove(hi)
    bpy.data.objects.remove(hi)
    return yol, dict(doluluk=round(float(mask.mean()), 3), kacan=round(kacan, 4), siyah=round(siyah, 4), ters_normal=round(ters_oran, 4))


def bitir(P, N, kabuk_tri=0, kafes=0.12, isin=0.6, uv_aci=62, kes=True, ao_k=0.5):
    """düşük mesh = kabuk + kahramanlar; UV; pişir; glTF yaz"""
    sc = bpy.context.scene
    lows = []
    if P.kutle and kabuk_tri > 0:
        lows.append(kabuk_yap(P, kabuk_tri))
    for o in P.kutle:
        if o in GECICI:
            GECICI.remove(o)
        bpy.data.objects.remove(o)
    P.kutle = []
    T = P.T
    for lo in P.dusuk:
        if kes:
            zemin_kes(lo)
        if T is not None:      # tümseğin içinde kalan yüzleri at
            bm = bmesh.new(); bm.from_mesh(lo.data)
            sil = []
            for f in bm.faces:
                if all(v.co.z < float(T.yuk(v.co.x, v.co.y)) - (0.1 + 1.5 * P.voksel) for v in f.verts):
                    sil.append(f)
            if sil:
                bmesh.ops.delete(bm, geom=sil, context='FACES')
            bm.to_mesh(lo.data); bm.free()
        lows.append(lo)
    kabuk = lows[0] if (lows and lows[0].name.startswith('kabuk')) else None
    for o in lows:
        bm = bmesh.new(); bm.from_mesh(o.data)
        bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
        bm.to_mesh(o.data); bm.free(); o.data.update()
        while o.data.color_attributes:
            o.data.color_attributes.remove(o.data.color_attributes[0])
    if kabuk is not None:
        uv_ac(kabuk, True, uv_aci)
    kahr = [o for o in lows if o is not kabuk]
    if kahr:
        kh = birlestir(kahr, 'kahraman'); uv_ac(kh, False, uv_aci)
        lows = ([kabuk] if kabuk is not None else []) + [kh]
    low = birlestir(lows, P.slug)
    sc.tool_settings.use_uv_select_sync = True
    only(low)
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT')
    try:
        bpy.ops.uv.select_all(action='SELECT')
    except Exception:
        pass
    bpy.ops.uv.average_islands_scale()
    try:
        bpy.ops.uv.pack_islands(rotate=True, margin_method='FRACTION', margin=0.008, shape_method='CONCAVE')
    except Exception as ex:
        log('  pack_islands (yedek):', str(ex)[:100]); bpy.ops.uv.pack_islands(rotate=True, margin=0.01)
    bpy.ops.object.mode_set(mode='OBJECT')
    keskin(low)
    mn, mx = bbox(low.data)
    log(f'  düşük mesh {tri_count(low)} üçgen, boyut {(mx - mn).round(2).tolist()}, min z {mn[2]:.3f}')
    if os.environ.get('YIK_OLCU'):      # yalnız ölçü denemesi (pişirme yok)
        return
    yol, olcu = pisir(P, low, N, kafes, isin, ao_k)
    # son malzeme + glTF
    m = bpy.data.materials.new('M_' + P.slug); m.use_nodes = True
    nt = m.node_tree; b = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
    tc = nt.nodes.new('ShaderNodeTexImage'); tc.image = bpy.data.images.load(yol['diff']); nt.links.new(tc.outputs['Color'], b.inputs['Base Color'])
    tn = nt.nodes.new('ShaderNodeTexImage'); tn.image = bpy.data.images.load(yol['nor_gl']); tn.image.colorspace_settings.name = 'Non-Color'
    nm = nt.nodes.new('ShaderNodeNormalMap'); nt.links.new(tn.outputs['Color'], nm.inputs['Color']); nt.links.new(nm.outputs['Normal'], b.inputs['Normal'])
    ta = nt.nodes.new('ShaderNodeTexImage'); ta.image = bpy.data.images.load(yol['arm']); ta.image.colorspace_settings.name = 'Non-Color'
    sp = nt.nodes.new('ShaderNodeSeparateColor'); nt.links.new(ta.outputs['Color'], sp.inputs[0])
    nt.links.new(sp.outputs[1], b.inputs['Roughness']); nt.links.new(sp.outputs[2], b.inputs['Metallic'])
    low.data.materials.clear(); low.data.materials.append(m)
    d = os.path.join(OUT, P.slug)
    only(low)
    bpy.ops.export_scene.gltf(filepath=os.path.join(d, P.slug + '.gltf'), export_format='GLTF_SEPARATE', use_selection=True,
                              export_keep_originals=True, export_yup=True, export_animations=False, export_apply=True)
    olcu.update(ucgen=tri_count(low), boyut=[round(float(v), 2) for v in (mx - mn)], doku=N)
    json.dump(olcu, open(os.path.join(d, 'olcu.json'), 'w'), indent=1)
    log('HAZIR', P.slug, json.dumps(olcu))
    # temizlik
    for o in list(GECICI):
        try:
            bpy.data.objects.remove(o)
        except Exception:
            pass
    GECICI.clear()
    for me in list(bpy.data.meshes):
        if me.users == 0:
            bpy.data.meshes.remove(me)
    for im in (tc.image, tn.image, ta.image):
        bpy.data.images.remove(im)
    bpy.data.materials.remove(m)


# ------------------------------------------------------------------ duvar (çokgen kesit)
def basamak(rng, L, hedef, adim=(0.11, 0.44), sapma=0.22, kat=0.075, zmin=0.3, zmax=9.0, taban=None):
    """tuğla sırası basamaklı kırık üst çizgi: [(x, z), ...] soldan sağa. hedef(x) -> yükseklik"""
    x = 0.0; pts = []
    ph = rng.uniform(0, 6.28, 3); dal = rng.uniform(0.7, 1.3, 3)
    while x < L - 1e-6:
        w = float(rng.integers(int(adim[0] / 0.11), int(adim[1] / 0.11) + 1)) * 0.11
        x2 = min(L, x + w)
        if L - x2 < 0.15:
            x2 = L
        xm = (x + x2) / 2
        dalga = math.sin(xm * 2.1 * dal[0] + ph[0]) * 0.6 + math.sin(xm * 4.7 * dal[1] + ph[1]) * 0.3 + math.sin(xm * 9.5 * dal[2] + ph[2]) * 0.15
        z = float(hedef(xm) + dalga * sapma * 1.6 + rng.normal(0, 0.05)); z = min(zmax, max(zmin, round(z / kat) * kat))
        if taban is not None:
            z = max(z, taban((x + x2) / 2))
        pts += [(x, z), (x2, z)]; x = x2
    out = [pts[0]]
    for p in pts[1:]:
        if abs(p[0] - out[-1][0]) > 1e-6 or abs(p[1] - out[-1][1]) > 1e-6:
            out.append(p)
    return out


def centik(ust, x0, x1, z):
    """üst çizgiye dikdörtgen çentik (üstü kopmuş pencere): x0..x1 arası z'ye iner"""
    def zat(x):
        for (a, za), (b, zb) in zip(ust[:-1], ust[1:]):
            if a <= x <= b and abs(za - zb) < 1e-6:
                return za
        return ust[-1][1]
    xs = sorted({round(p[0], 4) for p in ust})
    x0 = min(xs, key=lambda v: abs(v - x0)); x1 = min(xs, key=lambda v: abs(v - x1))      # ince dilim kalmasın
    sol = [p for p in ust if p[0] < x0 - 1e-6]; sag = [p for p in ust if p[0] > x1 + 1e-6]
    return sol + [(x0, zat(x0 - 1e-4)), (x0, z), (x1, z), (x1, zat(x1 + 1e-4))] + sag


def duvar(rng, ust, L, t, mats, delikler=(), ad='duvar', kapilar=()):
    """XZ düzleminde çokgen kesitli duvar; y = -t/2 ön (mats['on']), +t/2 arka (mats['arka']); kırık kenar mats['kirik'],
    pencere içi mats['ic']. ust: [(x,z)...] üst çizgi (x 0..L). delikler: [(x0,z0,x1,z1)]"""
    alt = [(L, 0.0)]
    for (x0, x1, hk) in sorted(kapilar, key=lambda k: -k[0]):      # kapı: alt kenarda çentik
        alt += [(x1, 0.0), (x1, hk), (x0, hk), (x0, 0.0)]
    outer = [(0.0, 0.0)] + list(ust) + alt
    n_ust = 1 + len(ust)
    loops = [outer] + [[(a, b), (a, d), (c, d), (c, b)] for a, b, c, d in delikler]
    flat = [p for lp in loops for p in lp]
    tris = mgeo.tessellate_polygon([[Vector((x, z, 0.0)) for x, z in lp] for lp in loops])
    bm = bmesh.new()
    vf = [bm.verts.new((x - L / 2, -t / 2, z)) for x, z in flat]; vb = [bm.verts.new((x - L / 2, t / 2, z)) for x, z in flat]
    im = {}
    me = bpy.data.meshes.new(ad)
    for k in ('on', 'arka', 'kirik', 'ic'):
        im[k] = mat_slot(me, mats[k])
    for a, b, c in tris:
        try:
            f = bm.faces.new((vf[a], vf[b], vf[c])); f.material_index = im['on']
            f = bm.faces.new((vb[c], vb[b], vb[a])); f.material_index = im['arka']
        except ValueError:
            pass
    base = 0
    for li, lp in enumerate(loops):
        n = len(lp)
        for i in range(n):
            j = (i + 1) % n
            a, b = base + i, base + j
            f = bm.faces.new((vf[a], vf[b], vb[b], vb[a]))
            kapi = li == 0 and i >= n_ust and (j >= n_ust or j == 0) and not (lp[i][1] == 0.0 and lp[j][1] == 0.0)
            f.material_index = im['ic'] if (li > 0 or kapi) else im['kirik']
        base += n
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me); bm.free(); me.update()
    kup_uv(me, rng)
    return nesne(ad, me)


# ------------------------------------------------------------------ parçalar
BETON = ('beton', 'kaba'); TUGLAK = ('tugla', 'tugla'); SIVAK = ('siva', 'tugla', 'boya')


def karisik(P, n_tugla, n_parca, n_plaka, boy_parca=(0.12, 0.45), boy_plaka=(0.35, 0.8)):
    P.sac(n_parca, 'parca', boy_parca, [BETON, BETON, ('kaba', 'kaba'), ('tugla2', 'kaba'), ('beton2', 'kaba')])
    P.sac(n_plaka, 'plaka', boy_plaka, [('beton', 'kaba'), ('siva', 'tugla', 'boya'), ('beton2', 'kaba'), ('boya', 'tugla', 'siva2')], egim=28)
    P.sac(n_tugla, 'tugla', (1.0, 1.4), ['tugla_tek'], hmin=0.015, egim=22)


def p_moloz_k(P):
    T = P.tumsek(1.25, 1.02, 0.60, adim=0.035)
    karisik(P, 110, 45, 7, (0.1, 0.38), (0.3, 0.6))
    s = kaynak('Face_pleine_2_3', 'duvar', {'ust': 'beton', 'kenar': 'kaba'}, hedef=(1.05, 1.1, 0.14), rng=P.rng, yatir=True)
    P.kahraman(s, loc=(0.25, 0.1, float(T.yuk(0.25, 0.1)) - 0.12), rot=(18, -24, 35))
    P.kahraman(demir(P.rng, (-0.35, -0.2, float(T.yuk(-0.35, -0.2)) - 0.05), (-0.5, -0.3, 1.0), 0.55))
    P.kahraman(demir(P.rng, (-0.15, 0.35, float(T.yuk(-0.15, 0.35)) - 0.05), (-0.2, 0.5, 1.0), 0.45))
    P.voksel = 0.035
    bitir(P, 1024, kabuk_tri=260, kafes=0.16)


def p_moloz_o(P):
    T = P.tumsek(2.55, 2.05, 1.42, adim=0.05)
    karisik(P, 300, 125, 22, (0.12, 0.55), (0.4, 0.95))
    s = kaynak('Étage_5_4', 'plaka', {'ust': 'beton', 'kenar': 'kaba'}, hedef=(1.5, 2.6, None), kalin=0.2, rng=P.rng)
    P.yasla(s, 0.6, -0.8, dik=14, yaw=15, gom=0.1)
    k = kolon_mesh(P.rng, 2.3, 0.3)
    P.kahraman(k, loc=(-0.55, 0.35, float(T.yuk(-0.55, 0.35)) - 0.8), rot=(6, -68, 12))
    r = kaynak('Rock_3', 'kaya', {'ust': 'beton', 'kenar': 'kaba'}, hedef=(0.62, 0.55, 0.95), rng=P.rng)
    P.kahraman(r, loc=(1.6, -1.25, 0.02), rot=(78, 0, 60), dec=150)
    for (x, y, d) in ((-0.6, 0.9, (-0.3, 0.6, 1)), (0.9, 0.3, (0.6, 0.2, 1)), (-0.9, -0.9, (-0.3, -0.7, 0.8))):
        P.kahraman(demir(P.rng, (x, y, float(T.yuk(x, y)) - 0.05), d, 0.7))
    P.voksel = 0.045
    bitir(P, 1024, kabuk_tri=560, kafes=0.17)


def p_moloz_b(P):
    T = P.tumsek(5.3, 4.1, 2.35, adim=0.065, engebe=0.3)
    karisik(P, 620, 280, 50, (0.15, 0.85), (0.5, 1.5))
    s = kaynak('Étage_3_6', 'plaka', {'ust': 'beton', 'kenar': 'kaba'}, hedef=(3.3, 3.3, None), kalin=0.22, rng=P.rng)
    P.yasla(s, 2.1, -1.5, dik=5, yaw=25, gom=0.14)
    s = kaynak('Étage_5_4', 'plaka', {'ust': 'beton2', 'kenar': 'kaba'}, hedef=(2.1, 3.4, None), kalin=0.22, rng=P.rng)
    P.yasla(s, -2.7, -1.5, dik=10, yaw=-55, gom=0.1)
    f = kaynak('Face_2_3', 'duvar', {'ust': 'siva', 'kenar': 'tugla'}, hedef=(2.7, 2.6, 0.26), rng=P.rng, yatir=True)
    P.yasla(f, -0.9, 2.4, dik=20, yaw=15, gom=0.08, dec=220)
    k = kolon_mesh(P.rng, 3.2, 0.38)
    P.kahraman(k, loc=(0.4, 0.5, float(T.yuk(0.4, 0.5)) - 1.0), rot=(8, -66, -25))
    k = kolon_mesh(P.rng, 2.4, 0.36, demirli=(True, False))
    P.yatir(k, -3.5, 1.3, 70)
    r = kaynak('Rock_3', 'kaya', {'ust': 'beton', 'kenar': 'kaba'}, hedef=(0.8, 0.7, 1.25), rng=P.rng)
    P.kahraman(r, loc=(3.7, -2.0, 0.03), rot=(80, 0, 130), dec=150)
    r = kaynak('Rock_2', 'kaya', {'ust': 'beton2', 'kenar': 'kaba'}, hedef=(1.2, 1.5, 0.45), rng=P.rng)
    P.kahraman(r, loc=(3.0, 2.6, float(T.yuk(3.0, 2.6)) - 0.1), rot=(14, -10, 40), dec=130)
    for i in range(7):
        a = P.rng.uniform(0, 6.28); rr = P.rng.uniform(0.3, 0.75)
        x = math.cos(a) * 5.3 * rr * 0.8; y = math.sin(a) * 4.1 * rr * 0.8
        P.kahraman(demir(P.rng, (x, y, float(T.yuk(x, y)) - 0.05), (math.cos(a) * 0.5, math.sin(a) * 0.5, 1.0), float(P.rng.uniform(0.6, 1.1)), r=0.017))
    P.voksel = 0.07
    bitir(P, 2048, kabuk_tri=1150, kafes=0.2)


def etek(P, rx, ry, h, n_tugla, n_parca, merkez=(0, 0), adim=0.04):
    P.tumsek(rx, ry, h, merkez=merkez, adim=adim, sivri=0.6)
    P.sac(n_parca, 'parca', (0.1, 0.33), [BETON, ('kaba', 'kaba'), ('tugla2', 'kaba')])
    P.sac(max(2, n_parca // 6), 'plaka', (0.3, 0.55), [('siva', 'tugla', 'boya'), ('boya', 'tugla', 'siva')], egim=25)
    P.sac(n_tugla, 'tugla', (1.0, 1.4), ['tugla_tek'], hmin=0.012, egim=22)


def p_duvar_1(P):
    """tuğla + sıva duvar, pencere boşluklu: 4.6 m x 2.9 m, 0.3 m kalın"""
    rng = P.rng; L = 4.62

    def hedef(x):
        return 2.85 - 0.55 * max(0.0, (x - 2.6)) ** 1.25 if x > 0.5 else 2.3 + x
    ust = basamak(rng, L, hedef, sapma=0.16, zmin=0.6, zmax=2.92, taban=lambda x: 2.55 if 0.6 < x < 2.4 else 0.0)
    ust = centik(ust, 3.08, 3.9, 0.95)
    # pencere 1 tam; pencere 2 üstü kırık (çentik olarak üst çizgiye işlenir)
    d = duvar(rng, ust, L, 0.30, dict(on='siva', arka='boya', kirik='tugla', ic='siva2'), delikler=[(0.95, 0.95, 2.05, 2.25)])
    etek(P, 2.7, 0.85, 0.34, 150, 34, merkez=(0.2, -0.15))
    P.kahraman(d, loc=(0, 0, -0.02))
    P.voksel = 0.035
    bitir(P, 1024, kabuk_tri=190, kafes=0.14)


def p_duvar_2(P):
    """beton panel duvar (kaynak Face_pleine_1): 3.9 m x 2.35 m, 0.24 m kalın, donatılı"""
    f = kaynak('Face_pleine_1_3', 'duvar', {'ust': 'beton2', 'kenar': 'kaba'}, hedef=(3.9, None, 2.35), kalin=0.24, rng=P.rng)
    etek(P, 2.2, 0.75, 0.27, 70, 34, merkez=(0.3, 0.1))
    P.kahraman(f, loc=(0, 0, -0.02), dec=260)
    P.voksel = 0.035
    bitir(P, 1024, kabuk_tri=150, kafes=0.14)


def p_duvar_3(P):
    """köşe duvar kalıntısı (L): 3.3 m + 2.4 m kol, köşede 2.7 m, uçlarda alçak"""
    rng = P.rng
    a = duvar(rng, basamak(rng, 3.3, lambda x: 2.65 - 0.62 * x, sapma=0.14, zmin=0.45, zmax=2.75), 3.3, 0.30,
              dict(on='boya', arka='siva2', kirik='tugla', ic='siva2'))
    b = duvar(rng, basamak(rng, 2.4, lambda x: 2.7 - 0.9 * max(0, x - 1.75), sapma=0.12, zmin=0.9, zmax=2.75,
                           taban=lambda x: 2.4 if 0.5 < x < 1.9 else 0.0), 2.4, 0.30,
              dict(on='siva2', arka='boya', kirik='tugla', ic='siva2'), delikler=[(0.75, 1.0, 1.65, 2.1)])
    etek(P, 1.9, 1.5, 0.42, 150, 40, merkez=(-0.35, -0.45))
    P.kahraman(a, loc=(0.0, 0.15, -0.02))                       # x: -1.65..1.65, y = 0.15
    P.kahraman(b, loc=(-1.5, -1.05, -0.02), rot=(0, 0, -90))     # köşe (-1.5, 0.15); kol -y yönüne
    P.voksel = 0.04
    bitir(P, 1024, kabuk_tri=220, kafes=0.14)


def p_kolon(P):
    """devrik betonarme kolon: iki kırık parça + donatı, ~4.6 m uzun, 0.42 m kesit"""
    rng = P.rng
    etek(P, 2.5, 0.8, 0.2, 70, 30)
    k = kolon_mesh(rng, 2.9, 0.42, 0.40, kirik=(True, True), demirli=(False, True))
    P.yatir(k, -0.8, 0.05, 3)
    k2 = kolon_mesh(rng, 1.35, 0.42, 0.40, kirik=(True, True), demirli=(False, False))
    P.yatir(k2, 1.65, -0.17, -14)
    P.voksel = 0.035
    bitir(P, 1024, kabuk_tri=150, kafes=0.14)


def p_doseme(P):
    """molozun üstüne yaslanmış kırık döşeme plağı"""
    T = P.tumsek(1.75, 1.5, 0.95, merkez=(0.55, 0.0), adim=0.045)
    karisik(P, 150, 70, 12, (0.12, 0.45), (0.35, 0.8))
    s = kaynak('Étage_2_6', 'plaka', {'ust': 'beton', 'kenar': 'kaba'}, hedef=(3.5, 3.3, None), kalin=0.22, rng=P.rng)
    P.kahraman(s, loc=(-0.25, 0.0, 0.83), rot=(4, -27, 6))
    P.voksel = 0.045
    bitir(P, 1024, kabuk_tri=330, kafes=0.17)


def p_blok_1(P):
    r = kaynak('Rock_3', 'kaya', {'ust': 'beton', 'kenar': 'kaba'}, hedef=(0.72, 0.62, 1.2), rng=P.rng)
    P.kahraman(r, loc=(0, 0.6, 0.28), rot=(90, 0, 0), dec=170)
    P.kahraman(demir(P.rng, (0.25, 0.2, 0.36), (1.0, 0.3, 0.5), 0.4, kiv=0.25, r=0.014))
    P.kahraman(demir(P.rng, (0.25, -0.1, 0.32), (1.0, -0.2, 0.35), 0.36, kiv=0.25, r=0.014))
    bitir(P, 512, kafes=0.03, isin=0.2)


def p_blok_2(P):
    r = kaynak('Rock_2', 'kaya', {'ust': 'beton2', 'kenar': 'kaba'}, hedef=(1.15, 0.9, 0.52), rng=P.rng)
    P.kahraman(r, loc=(0, 0, -0.03), rot=(0, 0, 0), dec=150)
    bitir(P, 512, kafes=0.03, isin=0.2)


def p_bina_1(P):
    """yıkık iki katlı köşe bina kabuğu: 6.9 x 5.7 m taban, ~6.3 m yükseklik; ön + sol duvar iki kat, arka/sağ duvar kalıntısı,
    köşede birinci kat döşemesi (kaynak plaka), yaslanmış çökmüş plak, kolon, içeride moloz"""
    rng = P.rng
    dis = dict(on='siva', arka='boya', kirik='tugla', ic='siva2'); ic = dict(on='boya', arka='siva', kirik='tugla', ic='siva2')
    # ön duvar (x: -3.3..3.3, y = -2.7), dış yüz -Y
    F = duvar(rng, basamak(rng, 6.6, lambda x: 6.2 if x < 3.9 else 6.2 - 1.6 * (x - 3.9), sapma=0.2, zmin=1.5, zmax=6.3,
                           taban=lambda x: 5.6 if x < 3.85 else (2.6 if 4.2 < x < 5.7 else 0.0)), 6.6, 0.30, dis,
              delikler=[(0.75, 0.95, 1.85, 2.25), (0.75, 3.95, 1.85, 5.25), (2.6, 3.95, 3.7, 5.25), (4.4, 0.95, 5.5, 2.25)],
              kapilar=[(2.65, 3.6, 2.1)])
    P.kahraman(F, loc=(0, -2.7, -0.02))
    # sol duvar (y: -2.7..2.7, x = -3.3), iç yüz +X
    Sd = duvar(rng, basamak(rng, 5.4, lambda y: 6.0 if y < 2.4 else 6.0 - 1.15 * (y - 2.4), sapma=0.2, zmin=2.0, zmax=6.3,
                            taban=lambda y: 5.6 if y < 2.35 else (2.6 if 3.1 < y < 4.6 else 0.0)), 5.4, 0.30, ic,
               delikler=[(1.0, 0.95, 2.1, 2.25), (1.0, 3.95, 2.1, 5.25), (3.3, 0.95, 4.4, 2.25)])
    P.kahraman(Sd, loc=(-3.3, 0, -0.02), rot=(0, 0, 90))
    # arka duvar kalıntısı (x: -3.3..-0.3, y = 2.7), iç yüz -Y
    B = duvar(rng, basamak(rng, 3.0, lambda x: 2.6 - 0.7 * x, sapma=0.14, zmin=0.4, zmax=2.8), 3.0, 0.30, ic)
    P.kahraman(B, loc=(-1.8, 2.7, -0.02))
    # sağ duvar kalıntısı (y: -2.7..-0.5, x = 3.3), dış yüz +X
    R = duvar(rng, basamak(rng, 2.2, lambda y: 1.9 - 0.55 * y, sapma=0.12, zmin=0.5, zmax=2.1), 2.2, 0.30, dis)
    P.kahraman(R, loc=(3.3, -1.6, -0.02), rot=(0, 0, 90))
    # içeride moloz
    T = P.tumsek(2.5, 2.1, 1.05, merkez=(0.9, 0.5), adim=0.055)
    karisik(P, 260, 110, 20, (0.12, 0.6), (0.4, 1.0))
    # birinci kat döşemesi (köşede) + çökmüş plak + kolon
    d1 = kaynak('Étage_2_6', 'plaka', {'ust': 'beton', 'kenar': 'kaba'}, hedef=(3.5, 3.5, None), kalin=0.22, rng=rng)
    mn, mx = bbox(d1.data)
    P.kahraman(d1, loc=(-1.45, -0.85, 3.2 - (mx[2] - mn[2])), rot=(0, 0, 0))
    d2 = kaynak('Étage_5_4', 'plaka', {'ust': 'beton', 'kenar': 'kaba'}, hedef=(3.0, 3.2, None), kalin=0.22, rng=rng)
    P.kahraman(d2, loc=(1.1, -0.95, 1.35), rot=(0, 55, 0))
    k = kolon_mesh(rng, 3.0, 0.36, kirik=(False, True), demirli=(False, True))
    P.kahraman(k, loc=(0.12, 0.72, -0.02))
    k2 = kolon_mesh(rng, 2.4, 0.34, demirli=(True, False))
    P.yatir(k2, 0.3, 1.9, 25)
    for (x, y) in ((1.6, 1.2), (0.2, -0.2), (2.2, 0.0)):
        P.kahraman(demir(rng, (x, y, float(T.yuk(x, y)) - 0.05), (rng.uniform(-0.4, 0.4), rng.uniform(-0.4, 0.4), 1.0), 0.8, r=0.017))
    P.voksel = 0.055
    bitir(P, 2048, kabuk_tri=430, kafes=0.18)


PARCALAR = {
    'yik_moloz_k': (p_moloz_k, 11), 'yik_moloz_o': (p_moloz_o, 23), 'yik_moloz_b': (p_moloz_b, 37),
    'yik_duvar_1': (p_duvar_1, 41), 'yik_duvar_2': (p_duvar_2, 53), 'yik_duvar_3': (p_duvar_3, 67),
    'yik_kolon': (p_kolon, 71), 'yik_doseme': (p_doseme, 83), 'yik_blok_1': (p_blok_1, 97), 'yik_blok_2': (p_blok_2, 101),
    'yik_bina_1': (p_bina_1, 113),
}


def main():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc = bpy.context.scene
    bpy.ops.import_scene.fbx(filepath=FBX)
    bpy.context.view_layer.update()
    for o in list(bpy.data.objects):
        if o.type == 'MESH':
            SRC[o.name] = o; o.hide_render = True
    sc.render.engine = 'CYCLES'; sc.cycles.device = 'CPU'; sc.cycles.use_denoising = False
    sc.render.threads_mode = 'FIXED'; sc.render.threads = 4
    sc.world = bpy.data.worlds.new('W')
    try:
        sc.world.light_settings.distance = 0.9
    except Exception as ex:
        log('ao mesafe ayarlanamadı', ex)
    # AO için zemin
    bm = bmesh.new(); bmesh.ops.create_grid(bm, x_segments=1, y_segments=1, size=40.0)
    gm = bpy.data.meshes.new('zemin'); bm.to_mesh(gm); bm.free()
    g = nesne('zemin', gm, gecici=False); g.location.z = -0.004
    os.makedirs(OUT, exist_ok=True)
    for slug, (fn, seed) in PARCALAR.items():
        if ISTENEN and slug not in ISTENEN:
            continue
        t0 = time.time(); log('PARCA', slug)
        fn(Parca(slug, seed))
        log(f'  süre {time.time() - t0:.1f}s')


main()
