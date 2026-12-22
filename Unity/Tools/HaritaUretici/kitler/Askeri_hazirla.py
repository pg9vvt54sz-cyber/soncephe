# SON CEPHE - "Askeri" kiti hazırlığı: OpenGameArt CC0 kaynakları ph_kit.py'nin beklediği biçime getirilir.
#   hesco-box (Yughues/Nobiax, CC0)           -> hesco/hesco.gltf       (nesneler: hesco_kum, hesco_tas; ortak doku)
#   container-0 (rubberduck, CC0)             -> konteyner/konteyner.gltf (yazılar boyanarak silinir)
#   post-soviet-fence-po-2-and-grate (Mixazzz, CC0) -> po2_cit/po2_cit.gltf  (tek panel)
#   concrete-barriers (Yughues/Nobiax, CC0)   -> t_duvar, beton_kup, tetrapod
# Dokular: *_diff_*.png, *_nor_gl_*.png (Yughues normal haritaları DirectX -> yeşil kanal çevrilir), *_arm_*.png (R=AO, G=pürüz, B=metal)
# kullanım: python -I Askeri_hazirla.py -- <S/oga klasörü> <çıktı klasörü (S/ph/src_Askeri)> [slug ...]
import sys, os, math, json
import bpy, bmesh
import numpy as np
from mathutils import Vector, Matrix
from PIL import Image
from scipy import ndimage

Image.MAX_IMAGE_PIXELS = None
ARG = sys.argv[sys.argv.index('--') + 1:]
OGA, OUT = ARG[0], ARG[1]
ISTENEN = ARG[2:]


def log(*a):
    print(*a, flush=True)


def only(obs):
    for o in bpy.context.view_layer.objects:
        o.select_set(False)
    for o in obs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = obs[0]


def temizle():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def obj_al(yol):
    before = set(bpy.data.objects)
    bpy.ops.wm.obj_import(filepath=yol)
    new = [o for o in bpy.data.objects if o not in before and o.type == 'MESH']
    only(new)
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    return new


def golge(me, angle=math.radians(40)):
    for ad in ('custom_normal',):
        if ad in me.attributes:
            me.attributes.remove(me.attributes[ad])
    bm = bmesh.new(); bm.from_mesh(me)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
    for f in bm.faces:
        f.smooth = True
    for e in bm.edges:
        e.smooth = len(e.link_faces) == 2 and e.calc_face_angle(0.0) < angle
    bm.to_mesh(me); bm.free(); me.update()


def uv_sinir(obs):
    lo = np.array([1e9, 1e9]); hi = -lo
    for o in obs:
        uvl = o.data.uv_layers.active
        uv = np.zeros(len(o.data.loops) * 2); uvl.data.foreach_get('uv', uv); uv = uv.reshape(-1, 2)
        lo = np.minimum(lo, uv.min(0)); hi = np.maximum(hi, uv.max(0))
    return lo, hi


def uv_kirp(obs, resimler, pay=0.004):
    """UV'lerin kapladığı dikdörtgene dokuları kırpar ve UV'leri 0..1'e yayar (atlas karosu boşa gitmesin)"""
    lo, hi = uv_sinir(obs)
    lo = np.clip(lo - pay, 0, 1); hi = np.clip(hi + pay, 0, 1)
    if (hi - lo).min() > 0.9:
        return resimler
    for o in obs:
        uvl = o.data.uv_layers.active
        uv = np.zeros(len(o.data.loops) * 2); uvl.data.foreach_get('uv', uv); uv = uv.reshape(-1, 2)
        uv = (uv - lo) / (hi - lo); uvl.data.foreach_set('uv', uv.ravel())
    out = []
    for im in resimler:
        if im is None:
            out.append(None); continue
        W, H = im.size
        box = (int(round(lo[0] * W)), int(round((1 - hi[1]) * H)), int(round(hi[0] * W)), int(round((1 - lo[1]) * H)))
        out.append(im.crop(box))
    log('  UV kırpma', lo.round(3).tolist(), hi.round(3).tolist(), '->', out[0].size)
    return out


def arm_yap(boyut, puruz, ao=None, metal=0.0):
    """puruz: 0..1 dizi ya da sabit"""
    W, H = boyut
    g = np.full((H, W), float(puruz), np.float32) if np.isscalar(puruz) else puruz.astype(np.float32)
    r = np.ones((H, W), np.float32) if ao is None else ao.astype(np.float32)
    b = np.full((H, W), float(metal), np.float32)
    return Image.fromarray((np.clip(np.stack([r, g, b], 2), 0, 1) * 255 + 0.5).astype(np.uint8), 'RGB')


def spec_puruz(spec, taban=0.92, k=0.9, alt=0.45):
    s = np.asarray(spec.convert('L')).astype(np.float32) / 255.0
    return np.clip(taban - k * s, alt, 1.0)


def normal_gl(im):
    """DirectX (yeşil aşağı) normal haritasını OpenGL'e çevir"""
    a = np.asarray(im.convert('RGB')).copy(); a[..., 1] = 255 - a[..., 1]
    return Image.fromarray(a, 'RGB')


def normal_uret(diff, guc=2.0):
    """normal haritası olmayan dokular için: parlaklıktan hafif kabartma"""
    g = np.asarray(diff.convert('L')).astype(np.float32) / 255.0
    g = ndimage.gaussian_filter(g, 1.0)
    dx = ndimage.sobel(g, axis=1) * guc; dy = ndimage.sobel(g, axis=0) * guc
    n = np.stack([-dx, dy, np.ones_like(g)], 2); n /= np.linalg.norm(n, axis=2, keepdims=True)
    return Image.fromarray(((n * 0.5 + 0.5) * 255 + 0.5).astype(np.uint8), 'RGB')


def malzeme(ad, yollar):
    m = bpy.data.materials.new(ad); m.use_nodes = True
    nt = m.node_tree; b = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
    tc = nt.nodes.new('ShaderNodeTexImage'); tc.image = bpy.data.images.load(yollar['diff']); nt.links.new(tc.outputs['Color'], b.inputs['Base Color'])
    if yollar.get('nor_gl'):
        tn = nt.nodes.new('ShaderNodeTexImage'); tn.image = bpy.data.images.load(yollar['nor_gl']); tn.image.colorspace_settings.name = 'Non-Color'
        nm = nt.nodes.new('ShaderNodeNormalMap'); nt.links.new(tn.outputs['Color'], nm.inputs['Color']); nt.links.new(nm.outputs['Normal'], b.inputs['Normal'])
    if yollar.get('arm'):
        ta = nt.nodes.new('ShaderNodeTexImage'); ta.image = bpy.data.images.load(yollar['arm']); ta.image.colorspace_settings.name = 'Non-Color'
        sp = nt.nodes.new('ShaderNodeSeparateColor'); nt.links.new(ta.outputs['Color'], sp.inputs[0])
        nt.links.new(sp.outputs[1], b.inputs['Roughness']); nt.links.new(sp.outputs[2], b.inputs['Metallic'])
    return m


def doku_yaz(slug, ad, diff, nor, arm, boy=None):
    d = os.path.join(OUT, slug, 'textures'); os.makedirs(d, exist_ok=True)
    yol = {}
    for k, im in (('diff', diff), ('nor_gl', nor), ('arm', arm)):
        if im is None:
            continue
        im = im.convert('RGB')
        if boy and im.size != (boy, boy):
            im = im.resize((boy, boy), Image.LANCZOS)
        yol[k] = os.path.join(d, f'{ad}_{k}_1k.png'); im.save(yol[k])
    return yol


def yaz(slug, obs, mat):
    for o in obs:
        o.data.materials.clear(); o.data.materials.append(mat)
        for p in o.data.polygons:
            p.material_index = 0
    only(obs)
    d = os.path.join(OUT, slug); os.makedirs(d, exist_ok=True)
    bpy.ops.export_scene.gltf(filepath=os.path.join(d, slug + '.gltf'), export_format='GLTF_SEPARATE', use_selection=True,
                              export_keep_originals=True, export_yup=True, export_animations=False, export_apply=True)
    for o in obs:
        V = np.array([v.co[:] for v in o.data.vertices])
        log('HAZIR', slug, o.name, sum(len(p.vertices) - 2 for p in o.data.polygons), 'üçgen, boyut', (V.max(0) - V.min(0)).round(3).tolist(),
            'uv', [a.round(3).tolist() for a in uv_sinir([o])])


# ------------------------------------------------------------------ Yughues (hesco, beton bariyerler)
def parlat(im, obs, hedef=118.0, enfazla=1.7):
    """çok koyu albedoyu (UV'nin kullandığı alanın ortalamasına göre) hedef parlaklığa çeker"""
    a = np.asarray(im.convert('RGB')).astype(np.float32)
    lo, hi = uv_sinir(obs); H, W = a.shape[:2]
    b = a[int((1 - hi[1]) * H):int((1 - lo[1]) * H), int(lo[0] * W):int(hi[0] * W)]
    ort = float(b.mean()); k = min(enfazla, max(1.0, hedef / max(ort, 1.0)))
    log('  albedo ortalaması', round(ort, 1), 'kazanç', round(k, 2))
    return Image.fromarray(np.clip(a * k, 0, 255).astype(np.uint8), 'RGB')


def yughues(slug, klasor, objler, boy=1024, kirp=True):
    """objler: [(obj dosyası, nesne adı)]; klasor'da diffuse.tga / normal.tga / specular.tga"""
    temizle()
    obs = []
    for dosya, ad in objler:
        new = obj_al(os.path.join(klasor, dosya))
        if len(new) > 1:
            only(new); bpy.ops.object.join(); new = [bpy.context.view_layer.objects.active]
        new[0].name = ad; new[0].data.name = ad; golge(new[0].data); obs.append(new[0])
    diff = Image.open(os.path.join(klasor, 'diffuse.tga')).convert('RGB')
    nor = normal_gl(Image.open(os.path.join(klasor, 'normal.tga')))
    spec = Image.open(os.path.join(klasor, 'specular.tga')).convert('RGB').resize(diff.size, Image.LANCZOS)
    if kirp:
        diff, nor, spec = uv_kirp(obs, [diff, nor, spec])
        diff = parlat(diff, obs)
    arm = arm_yap(spec.size, spec_puruz(spec))
    yol = doku_yaz(slug, slug, diff, nor, arm, boy)
    yaz(slug, obs, malzeme('M_' + slug, yol))


def hesco():
    yughues('hesco', os.path.join(OGA, 'hesco', 'x'), [('hesco_sand.obj', 'hesco_kum'), ('hesco_stones.obj', 'hesco_tas')], boy=2048, kirp=False)


def t_duvar():
    yughues('t_duvar', os.path.join(OGA, 'concrete_barriers', 'x', 'wall'), [('wall.obj', 't_duvar')])


def beton_kup():
    yughues('beton_kup', os.path.join(OGA, 'concrete_barriers', 'x', 'cube'), [('cube.obj', 'beton_kup')])


def tetrapod():
    yughues('tetrapod', os.path.join(OGA, 'concrete_barriers', 'x', 'hedra'), [('hedra.obj', 'tetrapod')])


# ------------------------------------------------------------------ konteyner (rubberduck)
def yazi_sil(im):
    """beyaz şablon yazıları (gerçek kurum adı, kod numaraları) siler: her sütunda üst/alt boya rengi arasında doğrusal geçiş"""
    a = np.asarray(im.convert('RGB')).astype(np.float32)
    mx = a.max(2); mn = a.min(2)
    lab, n = ndimage.label(mn >= 254)
    alan = ndimage.sum(np.ones_like(lab), lab, np.arange(1, n + 1))
    arka = np.isin(lab, 1 + np.nonzero(alan > 4000)[0])            # ada dışı beyaz zemin (yazıdaki saf beyazlar değil)
    ic = ndimage.binary_erosion(~arka, iterations=5)               # ada kenarlarına dokunma
    yazi = (mn > 165) & ((mx - mn) < 50) & ic
    yazi = ndimage.binary_dilation(yazi, iterations=4) & ~arka
    out = a.copy(); H, W = yazi.shape; ys = np.arange(H)
    rng = np.random.default_rng(3)
    for x in np.nonzero(yazi.any(0))[0]:
        m = yazi[:, x]; iyi = ~m & ~arka[:, x]
        if iyi.sum() < 4:
            continue
        for c in range(3):
            out[m, x, c] = np.interp(ys[m], ys[iyi], a[iyi, x, c])
    gren = ndimage.gaussian_filter(rng.normal(0, 4.0, (H, W)), 0.7)
    yum = ndimage.gaussian_filter(out, (1.2, 0.6, 0))
    out = np.where(yazi[..., None], yum + gren[..., None], out)
    log('  yazı silindi: piksel oranı', round(float(yazi.mean()), 4))
    return Image.fromarray(np.clip(out, 0, 255).astype(np.uint8), 'RGB')


def konteyner():
    """20 ft konteyner: gerçek ölçüye (6.06 x 2.44 x 2.59 m) eksen bazında ölçeklenir; şablon yazılar silinir"""
    temizle()
    k = os.path.join(OGA, 'container', 'x')
    bpy.context.preferences.filepaths.use_scripts_auto_execute = False
    with bpy.data.libraries.load(os.path.join(k, 'container.blend'), link=False) as (src, dst):
        dst.objects = [n for n in src.objects if n == 'container']
    o = dst.objects[0]
    bpy.context.scene.collection.objects.link(o)
    for m in list(o.modifiers):
        o.modifiers.remove(m)
    only([o]); bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    me = o.data
    V = np.array([v.co[:] for v in me.vertices]); mn = V.min(0); d = V.max(0) - mn
    log('  kaynak boyut', d.round(3).tolist())
    hedef = np.array([6.06, 2.44, 2.59]) if d[0] > d[1] else np.array([2.44, 6.06, 2.59])
    V = (V - mn) * (hedef / d); V[:, :2] -= hedef[:2] / 2
    me.vertices.foreach_set('co', V.ravel()); me.update()
    o.name = 'konteyner'; me.name = 'konteyner'
    for u in list(me.uv_layers):
        if u.name != 'UVMap' and len(me.uv_layers) > 1:
            me.uv_layers.remove(u)
    T = os.path.join(k, 'textures')
    diff = yazi_sil(Image.open(os.path.join(T, 'container.png')))
    nor = Image.open(os.path.join(T, 'container_w_noise_norm.png')).convert('RGB').resize(diff.size, Image.LANCZOS)
    ao = Image.open(os.path.join(T, 'container_ao.png')).convert('L').resize(diff.size, Image.LANCZOS)
    diff, nor, ao = uv_kirp([o], [diff, nor, ao])
    a = np.asarray(diff).astype(np.float32)
    pas = np.clip(((a[..., 0] - a[..., 2]) - 28) / 50.0, 0, 1)          # paslı (kızıl) yerler daha pürüzlü
    arm = arm_yap(diff.size, 0.55 + 0.35 * pas, ao=0.35 + 0.65 * np.asarray(ao).astype(np.float32) / 255.0)
    yol = doku_yaz('konteyner', 'konteyner', diff, nor, arm, 1024)
    golge(me, math.radians(35))
    yaz('konteyner', [o], malzeme('M_konteyner', yol))


# ------------------------------------------------------------------ PO-2 beton çit (Mixazzz)
def mesh_adalari(bm):
    seen = set(); out = []
    for f in bm.faces:
        if f in seen:
            continue
        st = [f]; seen.add(f); cur = []
        while st:
            g = st.pop(); cur.append(g)
            for v in g.verts:
                for h in v.link_faces:
                    if h not in seen:
                        seen.add(h); st.append(h)
        out.append(cur)
    return out


def po2_cit():
    """kaynak sahnesi yüzlerce metrelik çit hattı: içinden tek panel (+iki ayak) ayıklanır"""
    temizle()
    new = obj_al(os.path.join(OGA, 'po2_fence', 'x', 'src', 'zaborec.obj'))
    o = new[0]; me = o.data
    mi = next(i for i, m in enumerate(me.materials) if m and 'zaborclear' in m.name)
    bm = bmesh.new(); bm.from_mesh(me)
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index != mi], context='FACES')
    bm.faces.ensure_lookup_table()
    seen = set(); adalar = []
    for f in bm.faces:
        if f in seen:
            continue
        st = [f]; seen.add(f); cur = []
        while st:
            g = st.pop(); cur.append(g)
            for v in g.verts:
                for h in v.link_faces:
                    if h not in seen:
                        seen.add(h); st.append(h)
        V = np.array([v.co[:] for g in cur for v in g.verts])
        adalar.append((cur, V.min(0), V.max(0)))
    panel = None
    for cur, a, b in adalar:
        d = b - a
        if len(cur) == 2 and d[1] < 0.02 and 3.0 < d[0] < 3.5 and 3.0 < d[2] < 3.6:
            panel = (a, b); break
    a, b = panel
    log('  panel', a.round(2).tolist(), b.round(2).tolist())
    tut = set()
    for cur, p, q in adalar:
        c = (p + q) / 2
        if not (a[0] - 0.45 <= c[0] <= b[0] + 0.45 and abs(c[1] - a[1]) < 0.7 and p[0] > a[0] - 0.8 and q[0] < b[0] + 0.8):
            continue
        if (q[0] - p[0]) < 0.02 and not (a[0] - 0.01 <= c[0] <= b[0] + 0.01):       # komşu panelin uç yüzü olmasın
            continue
        tut.update(cur)
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if f not in tut], context='FACES')
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
    ys_ = [v.co.y for f in bm.faces if len(f.verts) and abs(f.normal.y) > 0.9 and f.calc_area() > 5.0 for v in f.verts]
    cy_panel = (min(ys_) + max(ys_)) / 2
    log('  panel kalınlığı', round(max(ys_) - min(ys_), 3))
    # UV: her yüz adasını 0..1 içine kaydır (kaynak tekrar eden dokuya güveniyor)
    uvl = bm.loops.layers.uv.active
    seen = set()
    for f in bm.faces:
        if f in seen:
            continue
        st = [f]; seen.add(f); cur = []
        while st:
            g = st.pop(); cur.append(g)
            for e in g.edges:
                for h in e.link_faces:
                    if h not in seen:
                        seen.add(h); st.append(h)
        U = np.array([l[uvl].uv[:] for g in cur for l in g.loops]); lo = U.min(0); hi = U.max(0)
        kay = -np.floor(lo + 1e-4); hi2 = hi + kay
        kay -= np.maximum(hi2 - 1.0, 0.0)
        for g in cur:
            for l in g.loops:
                l[uvl].uv = (min(1.0, max(0.0, l[uvl].uv[0] + kay[0])), min(1.0, max(0.0, l[uvl].uv[1] + kay[1])))
    # normaller dışa: panel yüzleri panel merkezinden, ayak kutuları kendi merkezlerinden dışarı baksın
    pm = Vector(((a[0] + b[0]) / 2, a[1], (a[2] + b[2]) / 2))
    for ada in mesh_adalari(bm):
        V = np.array([v.co[:] for g in ada for v in g.verts]); am = Vector(((V.min(0) + V.max(0)) / 2).tolist())
        mer = am if len(ada) >= 5 else pm
        for g in ada:
            d = g.calc_center_median() - mer
            if len(ada) < 5 and abs(g.normal.y) > 0.9:
                d = Vector((0, g.calc_center_median().y - cy_panel, 0))
            if g.normal.dot(d) < 0:
                g.normal_flip()
    bm.normal_update()
    bm.to_mesh(me); bm.free(); me.update()
    V = np.array([v.co[:] for v in me.vertices]); mn = V.min(0); mx = V.max(0)
    V -= np.array([(mn[0] + mx[0]) / 2, (mn[1] + mx[1]) / 2, mn[2]])
    me.vertices.foreach_set('co', V.ravel()); me.update()
    o.name = 'po2_cit'; me.name = 'po2_cit'
    diff = Image.open(os.path.join(OGA, 'po2_fence', 'x', 'textures', 'medicsubsta_zaborclear.png')).convert('RGB')
    yol = doku_yaz('po2_cit', 'po2_cit', diff, normal_uret(diff, 1.2), arm_yap(diff.size, 0.9), 512)
    golge(me)
    yaz('po2_cit', [o], malzeme('M_po2_cit', yol))


PARCALAR = {'hesco': hesco, 't_duvar': t_duvar, 'beton_kup': beton_kup, 'tetrapod': tetrapod, 'konteyner': konteyner, 'po2_cit': po2_cit}


def main():
    os.makedirs(OUT, exist_ok=True)
    for slug, fn in PARCALAR.items():
        if ISTENEN and slug not in ISTENEN:
            continue
        log('PARCA', slug); fn()


if __name__ == '__main__':
    main()
