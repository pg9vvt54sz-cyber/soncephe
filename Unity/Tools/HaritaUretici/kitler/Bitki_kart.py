# SON CEPHE - Bitki kiti: ağır bitkileri / çim öbeklerini Poly Haven (CC0) modellerinden RENDER edip
# çapraz kart (alfa testli dörtgen) kaynağına çevirir. Çıktı, ph_kit.py'nin okuyabildiği hazır kaynak klasörüdür:
#   <çıktı>/<ad>/<ad>.gltf + <ad>.bin + textures/<ad>_diff_1k.png + textures/<ad>_alpha_1k.png
# Böylece atlas / manifest / FBX / GLB düzeni ph_kit.py ile aynı kalır (kit.json'da "slug": "<ad>", üçgen hedefi kart sayısından büyük).
# kullanım: python -I Bitki_kart.py -- <Bitki_kart.json> <ph kaynak klasörü> <çıktı klasörü> [--geo] [yalnız_ad ...]
#   --geo: render / doku yazma atlanır, yalnız kart geometrisi (gltf + bin + kart.json) yeniden yazılır (düzen denemeleri için)
# Bitki_kart.json: {"kartlar": [{
#    "ad": "kart_cim_1", "karo": 512,                 karo = atlas karosu (kare); 2 görünüm (0 ve 90 derece) karoya alt alta / yan yana dizilir
#    "yukseklik": 0.5 | "genislik": 1.1,              oyun ölçüsü (metre); ph_kit.py'de ayrıca ölçek verilmez (olcek 1)
#    "parcalar": [["slug", "nesne", x, y, donus, olcek], ...],      kaynak metre biriminde elle yerleşim
#    "sacilim": {"slug": "...", "nesneler": [...], "n": 12, "r": 0.3, "tohum": 1, "olcek": [0.8, 1.2], "egim": 25},   (liste de olabilir)
#                                                     egim = kenardaki parçanın dışa yatma açısı (derece; merkezde 0)
#    "duzen": "yildiz" | "kafes",                     yildiz: merkezden geçen 4 düzlem (0/45/90/135; 45'likler aynalı kopya), 8 üçgen
#                                                     kafes: # biçimi, her görünüm +-"ofset" (oyun metresi) kaydırılmış 2 düzlem (biri aynalı), 8 üçgen
#    "yatma": 15,                                    kafes düzlemlerinin üst kenarının dışa yatma açısı (derece): yukarıdan bakışta kartların yüzü görünür
#    "duzlem": 4,                                     yildiz için düzlem sayısı (2 = klasik çapraz, 4 üçgen)
#    "taban_karart": 0.35, "taban_oran": 0.4,         alt kısmı zemine karışsın diye karartma (0 = yok)
#    "alfa_guc": 1.5,                                 ince yaprak/sap alfa testinde kaybolmasın diye alfa çarpanı
#    "isik": 1.6, "yayici": 0.5, "doygunluk": 1.0, "parlaklik": 1.0,   yayici = gölgesiz albedo payı (küçükse kart daha gölgeli/derin)
#    "normal_yatay": 0.3, "cift_kat": true}]}
import sys, os, json, glob, math
import bpy
import numpy as np
from mathutils import Matrix, Vector
from PIL import Image
from scipy import ndimage

SS = 2          # süper örnekleme
SAMPLES = 20
YAYICI = 0.5    # kart renginde gölgesiz albedo payı (kalanı gökyüzü ışığıyla gölgeli)
GEO = False
KAT = 0.0015    # çift kat arası (m); büyürse eğik bakışta arka katın koyu yüzü yaprak kenarından görünür


def log(*a):
    print(*a, flush=True)


def cycles_mat(mat):
    """glTF malzemesini Cycles için sadeleştir: dağınık renk + alfa dosyasından saydamlık."""
    diff = None
    for n in mat.node_tree.nodes:
        if n.type == 'TEX_IMAGE' and n.image:
            p = bpy.path.abspath(n.image.filepath); b = os.path.basename(p).lower()
            if '_diff_' in b:
                diff = p
    if not diff:
        return
    alpha = None
    for c in (diff.replace('_diff_', '_alpha_'), diff.replace('_diff_', '_opacity_')):
        if os.path.exists(c):
            alpha = c; break
    nt = mat.node_tree; nt.nodes.clear()
    out = nt.nodes.new('ShaderNodeOutputMaterial')
    td = nt.nodes.new('ShaderNodeTexImage'); td.image = bpy.data.images.load(diff, check_existing=True)
    bd = nt.nodes.new('ShaderNodeBsdfDiffuse'); nt.links.new(td.outputs['Color'], bd.inputs['Color'])
    em = nt.nodes.new('ShaderNodeEmission'); nt.links.new(td.outputs['Color'], em.inputs['Color']); em.inputs['Strength'].default_value = 1.0
    bs = nt.nodes.new('ShaderNodeMixShader'); bs.inputs[0].default_value = YAYICI
    nt.links.new(bd.outputs[0], bs.inputs[1]); nt.links.new(em.outputs[0], bs.inputs[2])
    if alpha:
        ta = nt.nodes.new('ShaderNodeTexImage'); ta.image = bpy.data.images.load(alpha, check_existing=True)
        ta.image.colorspace_settings.name = 'Non-Color'
        tr = nt.nodes.new('ShaderNodeBsdfTransparent'); mx = nt.nodes.new('ShaderNodeMixShader')
        nt.links.new(ta.outputs['Color'], mx.inputs[0]); nt.links.new(tr.outputs[0], mx.inputs[1]); nt.links.new(bs.outputs[0], mx.inputs[2])
        nt.links.new(mx.outputs[0], out.inputs['Surface'])
    else:
        nt.links.new(bs.outputs[0], out.inputs['Surface'])


def build(card, src_root, out_root):
    global YAYICI
    ad = card['ad']; YAYICI = float(card.get('yayici', 0.5))
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc = bpy.context.scene; root = sc.collection
    parts = [list(p) + [0.0, 0.0] for p in card.get('parcalar', [])]      # slug, nesne, x, y, dönüş, ölçek, eğim, eğim yönü
    sac = card.get('sacilim', [])
    if isinstance(sac, dict):
        sac = [sac]
    for s in sac:
        r2 = np.random.default_rng(int(s.get('tohum', 1)))
        for i in range(int(s['n'])):
            a = r2.uniform(0, 2 * math.pi); u = math.sqrt(r2.uniform(0, 1)); rr = s['r'] * u
            lo, hi = s.get('olcek', [1, 1])
            parts.append([s['slug'], s['nesneler'][i % len(s['nesneler'])], rr * math.cos(a) * s.get('ex', 1.0), rr * math.sin(a),
                          r2.uniform(0, 360), r2.uniform(lo, hi), float(s.get('egim', 0.0)) * u, a])
    slugs = sorted({p[0] for p in parts})
    lib = {}
    for slug in slugs:
        g = glob.glob(os.path.join(src_root, slug, '*.gltf'))
        before = set(bpy.data.objects)
        bpy.ops.import_scene.gltf(filepath=g[0])
        for o in bpy.data.objects:
            if o not in before and o.type == 'MESH':
                lib[(slug, o.name)] = o
    for m in bpy.data.materials:
        cycles_mat(m)
    inst = []
    for slug, name, x, y, rot, s, tilt, tdir in parts:
        o = lib[(slug, name)]
        V = np.array([o.matrix_world @ v.co for v in o.data.vertices])
        c = Vector(((V[:, 0].min() + V[:, 0].max()) / 2, (V[:, 1].min() + V[:, 1].max()) / 2, V[:, 2].min()))
        d = o.copy(); root.objects.link(d); d.parent = None
        # dışa yatırma: yön tdir, eksen ona dik yatay eksen
        ax = Vector((-math.sin(tdir), math.cos(tdir), 0.0))
        d.matrix_world = (Matrix.Translation((x, y, 0)) @ Matrix.Rotation(math.radians(tilt), 4, ax) @ Matrix.Rotation(math.radians(rot), 4, 'Z')
                          @ Matrix.Scale(s, 4) @ Matrix.Translation(-c) @ o.matrix_world)
        inst.append(d)
    for o in lib.values():
        o.hide_render = True
    bpy.context.view_layer.update()
    P = np.concatenate([np.array([o.matrix_world @ v.co for v in o.data.vertices]) for o in inst])
    zmin = float(P[:, 2].min())
    cen = np.array([(P[:, 0].min() + P[:, 0].max()) / 2, (P[:, 1].min() + P[:, 1].max()) / 2, 0.0])
    P = P - cen
    angs = [0.0, math.pi / 2]
    Wsrc = 2 * max(np.abs(P[:, 0] * math.cos(a) + P[:, 1] * math.sin(a)).max() for a in angs) * 1.04
    Hsrc = P[:, 2].max() * 1.03
    if 'yukseklik' in card:
        k = card['yukseklik'] / P[:, 2].max()
    elif 'genislik' in card:
        k = card['genislik'] / (Wsrc / 1.04)
    else:
        k = float(card.get('olcek', 1.0))
    # karo düzeni: 2 görünüm alt alta (geniş bitki) ya da yan yana (uzun bitki)
    t = int(card.get('karo', 512))
    if Wsrc >= Hsrc:
        cols, rows = 1, 2
    else:
        cols, rows = 2, 1
    cw, ch = t // cols, t // rows
    # render ayarları
    sc.render.engine = 'CYCLES'; sc.cycles.device = 'CPU'; sc.cycles.samples = SAMPLES; sc.cycles.use_denoising = False
    sc.cycles.transparent_max_bounces = 48; sc.cycles.max_bounces = 3; sc.cycles.diffuse_bounces = 2
    sc.render.film_transparent = True; sc.render.threads_mode = 'FIXED'; sc.render.threads = 3
    sc.view_settings.view_transform = 'Standard'; sc.view_settings.look = 'None'
    sc.render.image_settings.file_format = 'PNG'; sc.render.image_settings.color_mode = 'RGBA'
    w = bpy.data.worlds.new('W'); w.use_nodes = True; sc.world = w
    bg = next(n for n in w.node_tree.nodes if n.type == 'BACKGROUND')
    bg.inputs[0].default_value = (1, 1, 1, 1); bg.inputs[1].default_value = float(card.get('isik', 1.6))
    # kameraya görünmeyen koyu zemin: taban doğal olarak kararır, alttan ışık gelmez
    bm_me = bpy.data.meshes.new('zemin'); r = Wsrc * 6
    bm_me.from_pydata([(-r, -r, 0), (r, -r, 0), (r, r, 0), (-r, r, 0)], [], [(0, 1, 2, 3)])
    gz = bpy.data.objects.new('zemin', bm_me); root.objects.link(gz); gz.location = Vector((cen[0], cen[1], min(0.0, zmin)))
    gm = bpy.data.materials.new('zemin'); gm.use_nodes = True
    gb = next(n for n in gm.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'); gb.inputs['Base Color'].default_value = (0.16, 0.15, 0.12, 1); gb.inputs['Roughness'].default_value = 1
    bm_me.materials.append(gm); gz.visible_camera = False
    cd = bpy.data.cameras.new('C'); cam = bpy.data.objects.new('C', cd); root.objects.link(cam); sc.camera = cam
    cd.type = 'ORTHO'; cd.clip_start = 0.01; cd.clip_end = 1000
    ppm = max(cw / Wsrc, ch / Hsrc) * SS
    rx, ry = max(8, int(round(Wsrc * ppm))), max(8, int(round(Hsrc * ppm)))
    sc.render.resolution_x = rx; sc.render.resolution_y = ry; sc.render.resolution_percentage = 100
    cd.ortho_scale = Wsrc if rx >= ry else Hsrc
    os.makedirs(os.path.join(out_root, ad, 'textures'), exist_ok=True)
    tmp = os.path.join(out_root, ad, '_render')
    os.makedirs(tmp, exist_ok=True)
    tile = np.zeros((t, t, 4), np.float32)
    views = []
    dg = float(card.get('doygunluk', 1.0)); pl = float(card.get('parlaklik', 1.0))
    for i, a in enumerate(angs):
        n = Vector((-math.sin(a), math.cos(a), 0))
        cam.location = Vector(cen) + Vector((0, 0, Hsrc / 2)) - n * (Wsrc * 4 + 5)
        # kamera -Z ekseni n yönüne bakar, Y ekseni yukarı (dünya Z) kalır; görüntünün sağı = (cos a, sin a)
        cam.rotation_euler = n.to_track_quat('-Z', 'Y').to_euler()
        cx, cy = (i % cols) * cw, (i // cols) * ch
        hw = Wsrc / 2 * k; hh = Hsrc * k
        u0, u1 = (cx + 2.5) / t, (cx + cw - 2.5) / t
        v_top, v_bot = (cy + 2.5) / t, (cy + ch - 0.75) / t
        ins = 2.5 / cw       # görünümün kırpılan kenarını geometride de aynı oranda içeri al
        views.append(dict(a=a, x0=-hw * (1 - 2 * ins), x1=hw * (1 - 2 * ins), z1=hh * (1 - 2.5 / ch), uv=(u0, u1, v_top, v_bot)))
        if GEO:
            continue
        sc.render.filepath = os.path.join(tmp, f'v{i}.png')
        bpy.ops.render.render(write_still=True)
        im = np.asarray(Image.open(sc.render.filepath).convert('RGBA')).astype(np.float32) / 255.0
        # ön çarpımlı küçültme (kenar halesi olmasın)
        pm = im.copy(); pm[..., :3] *= pm[..., 3:4]
        chans = [np.asarray(Image.fromarray(pm[..., c]).resize((cw, ch), Image.BOX)) for c in range(4)]
        pm = np.stack(chans, -1); al = pm[..., 3]
        rgb = np.where(al[..., None] > 1e-4, pm[..., :3] / np.maximum(al[..., None], 1e-4), 0)
        if dg != 1.0 or pl != 1.0:
            gri = rgb.mean(-1, keepdims=True); rgb = np.clip((gri + (rgb - gri) * dg) * pl, 0, 1)
        al = np.clip(al * float(card.get('alfa_guc', 1.5)), 0, 1)
        tk = float(card.get('taban_karart', 0.0))
        if tk > 0:
            yy = (np.arange(ch)[::-1] / max(ch - 1, 1))[:, None]          # 0 = taban, 1 = tepe
            f = 1.0 - tk * np.clip(1.0 - yy / float(card.get('taban_oran', 0.4)), 0, 1) ** 1.5
            rgb = rgb * f[..., None]
        # hücre kenarında 2 piksel boşluk (komşu görünüme sızmasın); taban kenarı hariç
        al[:2, :] = 0; al[:, :2] = 0; al[:, -2:] = 0
        tile[cy:cy + ch, cx:cx + cw, :3] = rgb; tile[cy:cy + ch, cx:cx + cw, 3] = al
        log('  görünüm', i, round(math.degrees(a)), 'render', rx, ry, '-> hücre', cw, ch, 'doluluk', round(float((al > 0.5).mean()), 3))
    if not GEO:
        # saydam piksellere kenar rengini yay
        al = tile[..., 3]; mask = al > 0.35
        rgb = tile[..., :3]
        if mask.any() and not mask.all():
            idx = ndimage.distance_transform_edt(~mask, return_distances=False, return_indices=True)
            rgb = rgb[idx[0], idx[1]]
        tdir = os.path.join(out_root, ad, 'textures')
        Image.fromarray((np.clip(rgb, 0, 1) * 255 + 0.5).astype(np.uint8), 'RGB').save(os.path.join(tdir, f'{ad}_diff_1k.png'))
        Image.fromarray((np.clip(al, 0, 1) * 255 + 0.5).astype(np.uint8), 'L').save(os.path.join(tdir, f'{ad}_alpha_1k.png'))
    # kart düzeni: (görünüm, düzlem açısı [derece], normal yönünde kayma [oyun metresi], aynalı mı)
    duzen = card.get('duzen', 'yildiz')
    if duzen == 'kafes':
        of = float(card.get('ofset', 0.14))
        # hafif çarpık # : tam kare kafes yukarıdan bakınca yapay duruyor
        planes = [(0, 7.0, -of, False), (0, -6.0, of * 0.9, True), (1, 96.0, -of * 0.95, False), (1, 84.0, of * 1.05, True)]
    else:
        nd = int(card.get('duzlem', 4))
        if nd == 2:
            planes = [(0, 0.0, 0.0, False), (1, 90.0, 0.0, False)]
        else:
            planes = [(0, 0.0, 0.0, False), (1, 45.0, 0.0, True), (1, 90.0, 0.0, False), (0, 135.0, 0.0, True)]
    # Normaller yüzey normali DEĞİL: yukarı + biraz dışa (bitki tek parça gibi aydınlansın, düzlemler tahta gibi ayrışmasın).
    # Çift taraflı malzemede motorlar arka yüzde normali ters çevirdiği için her düzlem ÇİFT KAT yazılır:
    # ön kat -n yönüne, arka kat +n yönüne bakar, aralarında KAT kadar boşluk; hangi yandan bakılırsa bakılsın yakın kat ön yüzünü gösterir.
    ny_ = float(card.get('normal_yatay', 0.3)); cift = bool(card.get('cift_kat', True)); yat = math.tan(math.radians(float(card.get('yatma', 0.0))))
    # glTF (Y yukarı: Blender (x, y, z) -> (x, z, -y))
    pos = []; nor = []; uv = []; idx = []
    for vi, adeg, off, mir in planes:
        a = math.radians(adeg)
        q = views[vi]; dx, dy = math.cos(a), math.sin(a); nx, ny = -math.sin(a), math.cos(a)
        u0, u1, vt, vb = q['uv']
        if mir:
            u0, u1 = u1, u0
        for kat in ((-1, 1) if cift else (0,)):
            b = len(pos); o2 = off + kat * KAT / 2
            for (xx, zz, uu, vv) in ((q['x0'], 0, u0, vb), (q['x1'], 0, u1, vb), (q['x1'], q['z1'], u1, vt), (q['x0'], q['z1'], u0, vt)):
                o3 = o2 + (yat * zz * (1.0 if off > 0 else -1.0) if off != 0 else 0.0)        # üst kenar dışa yatar
                bx, by = dx * xx + nx * o3, dy * xx + ny * o3
                if cift:
                    sg = 1.0 if xx > 0 else -1.0
                    nv = np.array((dx * sg * ny_ + nx * o2 * 0.5, dy * sg * ny_ + ny * o2 * 0.5, 1.0)); nv /= np.linalg.norm(nv)
                else:
                    nv = np.array((-nx, -ny, 0.0))
                pos.append((bx, zz, -by)); nor.append((nv[0], nv[2], -nv[1])); uv.append((uu, vv))
            idx += [b, b + 1, b + 2, b, b + 2, b + 3] if kat <= 0 else [b, b + 2, b + 1, b, b + 3, b + 2]
    pos = np.array(pos, np.float32); nor = np.array(nor, np.float32); uv = np.array(uv, np.float32); idx = np.array(idx, np.uint16)
    blob = pos.tobytes() + nor.tobytes() + uv.tobytes() + idx.tobytes()
    o1 = pos.nbytes; o2 = o1 + nor.nbytes; o3 = o2 + uv.nbytes
    g = dict(asset=dict(version='2.0', generator='SonCephe Bitki_kart'), scene=0, scenes=[dict(nodes=[0])], nodes=[dict(mesh=0, name=ad)],
             meshes=[dict(name=ad, primitives=[dict(attributes=dict(POSITION=0, NORMAL=1, TEXCOORD_0=2), indices=3, material=0)])],
             materials=[dict(name=ad, doubleSided=True, alphaMode='MASK', alphaCutoff=0.5,
                             pbrMetallicRoughness=dict(baseColorTexture=dict(index=0), metallicFactor=0.0, roughnessFactor=0.9))],
             textures=[dict(source=0)], images=[dict(uri=f'textures/{ad}_diff_1k.png')],
             buffers=[dict(uri=f'{ad}.bin', byteLength=len(blob))],
             bufferViews=[dict(buffer=0, byteOffset=0, byteLength=pos.nbytes, target=34962), dict(buffer=0, byteOffset=o1, byteLength=nor.nbytes, target=34962),
                          dict(buffer=0, byteOffset=o2, byteLength=uv.nbytes, target=34962), dict(buffer=0, byteOffset=o3, byteLength=idx.nbytes, target=34963)],
             accessors=[dict(bufferView=0, componentType=5126, count=len(pos), type='VEC3', min=pos.min(0).tolist(), max=pos.max(0).tolist()),
                        dict(bufferView=1, componentType=5126, count=len(nor), type='VEC3'),
                        dict(bufferView=2, componentType=5126, count=len(uv), type='VEC2'),
                        dict(bufferView=3, componentType=5123, count=len(idx), type='SCALAR')])
    open(os.path.join(out_root, ad, f'{ad}.bin'), 'wb').write(blob)
    json.dump(g, open(os.path.join(out_root, ad, f'{ad}.gltf'), 'w'))
    json.dump(dict(ad=ad, kaynak=slugs, boyut=[round(Wsrc * k, 3), round(Hsrc * k, 3)], olcek=round(k, 4), ucgen=len(idx) // 3, duzen=duzen),
              open(os.path.join(out_root, ad, 'kart.json'), 'w'))
    for f in glob.glob(os.path.join(tmp, '*')):
        os.remove(f)
    os.rmdir(tmp)
    log('KART', ad, 'parça', len(parts), 'üçgen(kaynak)', sum(len(o.data.polygons) for o in inst), 'oyun boyutu',
        round(Wsrc * k, 2), 'x', round(Hsrc * k, 2), 'ölçek', round(k, 3), 'hücre', cw, 'x', ch, 'kart üçgeni', len(idx) // 3)


def main():
    a = sys.argv[sys.argv.index('--') + 1:]
    cfg = json.load(open(a[0], encoding='utf-8'))
    global GEO
    GEO = '--geo' in a[3:]
    only_ = set(x for x in a[3:] if x != '--geo')
    for card in cfg['kartlar']:
        if only_ and card['ad'] not in only_:
            continue
        build(card, a[1], a[2])


main()
