"""Yaprak atlası (saydamlı, 1024): Poly Haven CC0 bitkilerinden dikey resimler + gelincik ve bahar dalı. python yaprak1915.py hucre <model klasörü> <ad> <çıktı> | birles <klasör> <web kökü>"""
import sys, os, math, numpy as np
H = { # ad: (model, [nesne adı, x, y, z, yatış, dönüş, ölçek], görünüş genişliği, merkez)
 'cam': ('pine_sapling_small', [('_a', 0, 0, 0, 0, 0, 1), ('_b', .1, .1, .1, 0, 2, 1), ('_c', -.1, 0, .2, 0, 4, 1)], 1.0, 'ust'),
 'zeytin': ('searsia_lucida', [('_b_LOD1', 0, 0, 0, 0, 0, 1), ('_c_LOD1', .1, .1, .1, 0, 2, 1)], 1.9, 'on'),
 'cali': ('shrub_04', [('_a_LOD1', 0, 0, 0, 0, 0, 1), ('_b_LOD1', .05, .02, 0, 0, 1, 1), ('_c_LOD1', -.06, 0, 0, 0, 2, 1), ('_d_LOD1', -.01, -.03, .02, 0, 4, 1)], .31, 'on'),
 'servi': ('searsia_lucida', [('_d_LOD1', 0, 0, 0, 0, 0, 1), ('_e_LOD1', .1, .1, .1, 0, 2, 1), ('_e_LOD1', -.1, .1, .3, 0, 2, 1)], 1.3, 'on'),
 'ot': ('grass_medium_02', [('_e_geo', 0, 0, 0, 0, 0, 1), ('_d_geo', .1, .02, 0, 0, 1, 1), ('_c_geo', -.1, 0, 0, 0, 2, 1.1), ('_d_geo', -.02, -.03, 0, 0, 4, 1.2), ('_e_geo', -.08, .05, 0, 0, 3, .8), ('_c_geo', .16, .05, 0, 0, 3, .9), ('_b_geo', -.17, .05, 0, 0, 3, 1)], .46, 'on'),
 'ot2': ('wild_rooibos_bush', [('_a_LOD1', 0, 0, 0, 0, 0, 1)], .66, 'on'),
 'sarmasik': ('shrub_04', [('_a_LOD1', x, .1 * i, z, 2.2 + .4 * i, i, 1) for i, (x, z) in enumerate([(0, .1), (.1, .2), (-.1, .22), (.02, .3), (.1, .05), (-.1, .06), (0, .2)])], .34, 'on'),
 'sari': ('flower_ursinia', [('_a_LOD1', 0, 0, 0, 0, 0, 1), ('_b_LOD1', .1, .1, 0, 0, 1, 1.2), ('_c_LOD1', -.1, .1, 0, 0, 1, 1.2), ('_d_LOD1', 0, .05, 0, 0, 3, 1.4)], .42, 'on') }
def hucre(D, ad, cik):
    import bpy, mathutils as M
    m, L, gen, bak = H[ad]; bpy.ops.wm.read_factory_settings(use_empty=True)
    with bpy.data.libraries.load(f'{D}/{m}/{m}.blend') as (a, b): b.objects = [n for n in a.objects if any(n == m + q[0] for q in L)]
    O = {o.name: o for o in b.objects}; S = bpy.context.scene
    for n, x, y, z, ya, yw, s in L: o = O[m + n].copy(); o.matrix_world = M.Matrix.Translation((x, y, z)) @ M.Matrix.Rotation(ya, 4, 'Y') @ M.Matrix.Rotation(yw, 4, 'Z') @ M.Matrix.Scale(s, 4); S.collection.objects.link(o)
    c = bpy.data.objects.new('k', bpy.data.cameras.new('k')); S.collection.objects.link(c); c.data.type = 'ORTHO'; c.data.ortho_scale = gen; S.camera = c
    if bak == 'ust': c.location = (0, 0, 20)
    else: c.location = (0, -20, gen / 2 - gen * .01); c.rotation_euler = (math.pi / 2, 0, 0)
    w = bpy.data.worlds.new('w'); S.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (1, 1, 1, 1); g = bpy.data.objects.new('g', bpy.data.lights.new('g', 'SUN')); g.data.energy = 1.6; g.rotation_euler = (.5, .2, 0); S.collection.objects.link(g)
    S.render.engine = 'CYCLES'; S.cycles.samples = 24; S.cycles.use_denoising = False; S.render.film_transparent = True; S.view_settings.view_transform = 'Standard'; S.cycles.max_bounces = 5; S.cycles.transparent_max_bounces = 16; S.render.resolution_x = S.render.resolution_y = 512; S.render.image_settings.file_format = 'PNG'; S.render.image_settings.color_mode = 'RGBA'; S.render.filepath = f'{cik}/{ad}.png'; bpy.ops.render.render(write_still=True)
def gelincik(renk, yurek, n, yap, th):
    from PIL import Image, ImageDraw, ImageFilter
    r = np.random.default_rng(th); G = 1024; I = Image.new('RGBA', (G, G), (0, 0, 0, 0)); d = ImageDraw.Draw(I)
    for i in range(46): # gövde otları
        x = r.uniform(200, 824); e = x + r.uniform(-130, 130); h = r.uniform(180, 420); q = [(x + (e - x) * t ** 1.6 + 0, G - h * t) for t in np.linspace(0, 1, 9)]; c = int(r.uniform(70, 120)); [d.line([q[k], q[k + 1]], fill=(c, c + 22, c // 2 + 8, 255), width=int(13 - k * 1.3)) for k in range(8)]
    for i in range(n):
        x, y, R = r.uniform(110, 914), r.uniform(110, 620), r.uniform(66, 104); xb = 512 + (x - 512) * .45; q = [(xb + (x - xb) * t ** 1.5, G - (G - y) * t) for t in np.linspace(0, 1, 14)]; d.line(q, fill=(86, 104, 48, 255), width=9); yat = r.uniform(.55, 1)
        for k in range(yap):
            a = k / yap * 6.283 + r.uniform(-.15, .15); P = [(x + math.cos(a + f) * R * g * 1.0, y + math.sin(a + f) * R * g * yat) for f, g in [(-.95, .1), (-.85, .7), (-.55, 1 + r.uniform(-.08, .08)), (-.15, .94 + r.uniform(-.08, .08)), (.2, 1.02 + r.uniform(-.08, .08)), (.6, .96), (.85, .66), (.95, .1)]]; v = r.uniform(.72, 1.08) * (.8 + .25 * (math.sin(a) < 0)); d.polygon(P, fill=tuple(int(min(255, c * v)) for c in renk) + (255,))
            for f in np.linspace(-.6, .6, 7): d.line([(x + math.cos(a + f * .6) * R * .25, y + math.sin(a + f * .6) * R * .25 * yat), (x + math.cos(a + f) * R * .9, y + math.sin(a + f) * R * .9 * yat)], fill=tuple(int(c * v * .82) for c in renk) + (255,), width=2)
        d.ellipse([x - R * .2, y - R * .2 * yat, x + R * .2, y + R * .2 * yat], fill=yurek + (255,))
    return I.resize((512, 512), Image.LANCZOS)
def bahar(th):
    from PIL import Image, ImageDraw
    r = np.random.default_rng(th); G = 1024; I = Image.new('RGBA', (G, G), (0, 0, 0, 0)); d = ImageDraw.Draw(I); U = []
    def dal(x, y, a, L, w, s):
        for k in range(7): x2, y2 = x + math.cos(a) * L / 7, y + math.sin(a) * L / 7; d.line([(x, y), (x2, y2)], fill=(74, 56, 50, 255), width=int(w)); x, y = x2, y2; a += r.uniform(-.25, .25); w = max(3, w * .9); U.append((x, y)) if s else None; (dal(x, y, a + r.choice([-1, 1]) * r.uniform(.5, 1), L * .6, w * .7, s + 1) if s < 3 and r.random() < .6 else None)
    dal(512, 1020, -1.57, 760, 20, 0); dal(512, 900, -2.2, 520, 14, 1); dal(512, 860, -.9, 520, 14, 1)
    for x, y in U * 2:
        if math.hypot(x - 512, (y - 430) * 1.05) > 400 + 70 * math.sin(x * .03) * math.cos(y * .021): continue
        x = min(960, max(64, x + r.uniform(-40, 40))); y = max(64, y + r.uniform(-40, 40)); R = r.uniform(12, 20); v = r.uniform(.8, 1.05); f = r.uniform(0, 6)
        for k in range(5): a = f + k * 1.2566; d.ellipse([x + math.cos(a) * R * .6 - R * .5, y + math.sin(a) * R * .6 - R * .5, x + math.cos(a) * R * .6 + R * .5, y + math.sin(a) * R * .6 + R * .5], fill=(int(242 * v), int(168 * v), int(188 * v), 255))
        d.ellipse([x - R * .18, y - R * .18, x + R * .18, y + R * .18], fill=(190, 80, 90, 255))
    return I.resize((512, 512), Image.LANCZOS)
def birles(D, KOK):
    from PIL import Image
    from scipy import ndimage as nd
    YER = {'cam': (0, 0, 512), 'zeytin': (512, 0, 512), 'servi': (0, 512, 256), 'cali': (256, 512, 256), 'ot': (512, 512, 256), 'ot2': (768, 512, 256), 'gelincik': (0, 768, 256), 'sari': (256, 768, 256), 'bahar': (512, 768, 256), 'sarmasik': (768, 768, 256)}; O = np.zeros((1024, 1024, 4))
    HD = {'cam': (52, 72, 30), 'zeytin': (104, 116, 82), 'servi': (40, 58, 30), 'cali': (86, 104, 46), 'ot': (150, 138, 74), 'ot2': (104, 104, 58), 'sarmasik': (70, 92, 40), 'sari': None}
    for a, (x, y, g) in YER.items():
        I = gelincik((214, 30, 22), (26, 14, 16), 9, 4, 5) if a == 'gelincik' else bahar(4) if a == 'bahar' else Image.open(f'{D}/{a}.png'); n = np.asarray(I.resize((g, g), Image.LANCZOS), float); al = n[..., 3] / 255; c = n[..., :3]; h = HD.get(a)
        if a == 'sari': s = (c[..., 0] > c[..., 1] * 1.25) & (c[..., 0] > 110); c[s] = c[s][:, :1] * np.array([[1, .82, .16]]) * 1.05; c = np.clip(c * 1.15, 0, 255)
        if h: M_ = (c * al[..., None]).sum((0, 1)) / al.sum(); c = np.clip(c * (np.array(h) * 1.15 / M_), 0, 255)
        k = 3; al[:k] = al[-k // 2 * 0 - 1:] = 0; al[:, :k] = al[:, -k:] = 0; al = np.clip(al * 1.35, 0, 1); d_, ix = nd.distance_transform_edt(al < .5, return_indices=True); c = c[ix[0], ix[1]]; O[y:y + g, x:x + g, :3] = c; O[y:y + g, x:x + g, 3] = al * 255
    im = Image.fromarray(O.astype(np.uint8), 'RGBA'); im.save(KOK + '/web/harita/c1915/yaprak.png', optimize=True); z = Image.new('RGBA', (1024, 1024), (150, 165, 190, 255)); z.alpha_composite(im); z.convert('RGB').save(D + '/yaprak_bak.jpg'); print(os.path.getsize(KOK + '/web/harita/c1915/yaprak.png') >> 10, 'KB')
def yesil(KOK):
    """Kullanıcı isteği: bütün bitkiler yeşil. Atlasın pembe, kırmızı ve sarı hücreleri yaprağa ve yeşil ota çevrilir (dal ve sap kahverengisi kalır)"""
    from PIL import Image
    f = KOK + '/web/harita/c1915/yaprak.png'; im = Image.open(f).convert('RGBA'); z = im.crop((512, 0, 1024, 512)).resize((256, 256), Image.LANCZOS).transpose(Image.FLIP_LEFT_RIGHT); im.paste(z, (512, 768)); a = np.asarray(im, float).copy()
    def boya(x, y, g, hd, esik=None, kar=1.0): # parlaklık deseni korunur, renk yeşile çekilir
        c = a[y:y + g, x:x + g, :3]; l = c @ np.array([.3, .55, .15]); m = (a[y:y + g, x:x + g, 3] > 128) & (l > 0); M_ = esik(c) if esik else np.ones(l.shape, bool); o = l[m & M_].mean() if (m & M_).any() else 1; n = np.clip(np.array(hd, float) * (1 + (l / o - 1) * kar)[..., None], 0, 255); c[M_] = n[M_]
    boya(0, 768, 256, (78, 128, 44), lambda c: c[..., 0] > c[..., 1] * 1.1, .8); boya(256, 768, 256, (88, 132, 46), None, .9); boya(512, 768, 256, (74, 116, 44), lambda c: c[..., 1] > c[..., 2] * 1.06, 1); boya(512, 512, 256, (84, 124, 44), None, .9); boya(768, 512, 256, (72, 108, 42), None, .95); boya(512, 0, 512, (82, 118, 56), lambda c: c[..., 1] > c[..., 2] * 1.10, 1)
    Image.fromarray(a.astype(np.uint8), 'RGBA').save(f, optimize=True)
if __name__ == '__main__': {'hucre': hucre, 'birles': birles, 'yesil': yesil}[sys.argv[1]](*sys.argv[2:])
