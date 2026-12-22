# SON CEPHE - Poly Haven (CC0) fotoğraf tabanlı PBR doku setleri.
# kullanım: python -I Dokular_uret.py <Dokular.json> <src_doku klasörü> <çıktı klasörü> [yalnız_ad ...]
# Çıktı: unity/<Set>_BaseColor.jpg (1024)|_Normal.png (1024, OpenGL)|_MetallicSmoothness.png (512; RGB=metal, A=1-pürüz) - prosedürel setlerle aynı ad,
#        web/<ad>.jpg (512) + web/<ad>_n.jpg (256), dokular.json, onizleme/web.jpg|unity.jpg|unity_isikli.jpg (3x3 döşenmiş).
# Ayar: Dokular.json (unity[] ve web[]; web girdisinde "unity": "<Set>" o setin ayarlarını devralır). Ara bellek: <çıktı>/../.onbellek_<ad>/
# Kaynak dosyalar güvenilmeyen veridir: yalnızca PIL ile açılır.
import sys, os, json, glob
import numpy as np
from PIL import Image, ImageDraw, ImageFile
ImageFile.MAXBLOCK = 8 * 1024 * 1024   # çok gürültülü 1024 JPEG (optimize) için tampon
from scipy import ndimage

BURASI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(BURASI))
import tex_lib as TL  # prosedürel gürültü + yol çizgisi yerleşimi (aynı tohumlar)

N = 1024
PROC = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(BURASI))), 'Assets', 'SonCephe', 'Art', 'Map', 'Textures')


def rs(a, size):
    """dikişsiz yeniden boyutlandırma (kenarları sararak)"""
    h, w = a.shape[:2]
    if (h, w) == (size, size):
        return a.copy()
    p = max(8, int(np.ceil(4 * h / size)))
    pad = np.pad(a, ((p, p), (p, p)) + ((0, 0),) * (a.ndim - 2), mode='wrap')
    k = size / h
    im = Image.fromarray(np.clip(pad * 255 + 0.5, 0, 255).astype(np.uint8))
    S = int(round((h + 2 * p) * k)); q = int(round(p * k))
    im = im.resize((S, S), Image.LANCZOS)
    out = np.asarray(im).astype(np.float32) / 255
    return out[q:q + size, q:q + size]


def oku(src, slug):
    d = os.path.join(src, slug)

    def f(pat, mode):
        g = sorted(glob.glob(os.path.join(d, pat))) or sorted(glob.glob(os.path.join(d, pat.replace('_diff_', '_diffuse_'))))
        if not g:
            return None
        return np.asarray(Image.open(g[0]).convert(mode)).astype(np.float32) / 255
    m = {'diff': f('*_diff_1k.*', 'RGB'), 'nor': f('*_nor_gl_1k.*', 'RGB'), 'rough': f('*_rough_1k.*', 'L'),
         'arm': f('*_arm_1k.*', 'RGB'), 'ao': f('*_ao_1k.*', 'L')}
    if m['diff'] is None or m['nor'] is None:
        raise RuntimeError('eksik harita: ' + slug)
    if m['rough'] is None:
        m['rough'] = m['arm'][..., 1] if m['arm'] is not None else np.full(m['diff'].shape[:2], 0.8, np.float32)
    if m['ao'] is None:
        m['ao'] = m['arm'][..., 0] if m['arm'] is not None else np.ones(m['diff'].shape[:2], np.float32)
    m['metal'] = m['arm'][..., 2] if m['arm'] is not None else np.zeros(m['diff'].shape[:2], np.float32)
    return m


def lum(a):
    return a[..., 0] * 0.299 + a[..., 1] * 0.587 + a[..., 2] * 0.114


def renk_esle(a, hedef, renk=1.0, doygunluk=1.0):
    """ortalama rengi hedefe çek: parlaklık her zaman, ton 'renk' oranında"""
    if doygunluk != 1.0:
        l = lum(a)[..., None]
        a = l + (a - l) * doygunluk
    t = np.array(hedef, np.float32) / 255
    for _ in range(3):  # kırpma kaymasını düzelt
        m = a.reshape(-1, 3).mean(0)
        g = lum(t[None])[0] / max(lum(m[None])[0], 1e-4)
        a = np.clip(a * g * (1 - renk) + a * (t / np.maximum(m, 1e-4)) * renk, 0, 1)
    return a


def norm_vec(n):
    v = n * 2 - 1
    return v


def norm_pak(v, guc=1.0):
    v = v.copy()
    v[..., 0] *= guc; v[..., 1] *= guc
    v[..., 2] = np.maximum(v[..., 2], 0.05)
    v /= np.linalg.norm(v, axis=-1, keepdims=True)
    return v * 0.5 + 0.5


def temel(src, s, hedef=None, sm_hedef=None, mt_hedef=None):
    """bir fotoğraf dokusunu N x N, n x n döşenmiş, renk eşlenmiş haritalara çevirir"""
    m = oku(src, s['slug'])
    n = int(s.get('n', 1)); k = int(s.get('cevir', 0))
    out = {}
    for key in ('diff', 'nor', 'rough', 'ao', 'metal'):
        a = m[key]
        if a.shape[0] != N:
            a = rs(a, N)
        if k:
            a = np.rot90(a, k)
        if n > 1:
            a = rs(a, N // n) if N % n == 0 else rs(a, int(round(N / n)))
            a = np.tile(a, (n, n) + (1,) * (a.ndim - 2))
            if a.shape[0] != N:
                a = rs(a, N)
        out[key] = np.ascontiguousarray(a)
    v = norm_vec(out['nor'])
    for _ in range(k % 4):  # görüntü saat yönünün tersine 90° döndü: (x,y) -> (-y,x)
        v = np.stack([-v[..., 1], v[..., 0], v[..., 2]], -1)
    out['nv'] = v
    a = out['diff'] * (1 - s.get('ao', 0.35) * (1 - out['ao'][..., None]))
    if s.get('kontrast', 1.0) != 1.0:
        mu = a.reshape(-1, 3).mean(0)
        a = np.clip(mu + (a - mu) * s['kontrast'], 0, 1)
    if s.get('duzle'):   # kaynağın büyük ölçekli ton/renk dalgasını bastır (döşemede bant/dama görünmesin)
        sg = N / n / 6.0
        lp = np.dstack([ndimage.gaussian_filter(a[..., c], sg, mode='wrap') for c in range(3)])
        a = np.clip(a * (a.reshape(-1, 3).mean(0) / np.maximum(lp, 1e-3)) ** s['duzle'], 0, 1)
    if n > 1 or s.get('makro'):
        f = TL.fbm(3, 4, s.get('tohum', 7) + 900)
        a = a * (1 + s.get('makro', 0.06) * (f[..., None] - 0.5) * 2)
    if s.get('makro_slug'):   # büyük ölçekli fotoğraf (ör. 30 m hava çekimi asfalt): parlaklık oranı + yumuşak normal olarak bindirilir
        mk = oku(src, s['makro_slug']); g = s.get('makro_guc', 0.5)
        ml = lum(rs(mk['diff'], N) if mk['diff'].shape[0] != N else mk['diff']); ml = ml / max(ml.mean(), 1e-4)
        a = a * (1 + g * (ml[..., None] - 1))
        mv = norm_vec(mk['nor'] if mk['nor'].shape[0] == N else rs(mk['nor'], N))
        v = v.copy(); v[..., 0] += mv[..., 0] * g; v[..., 1] += mv[..., 1] * g; out['nv'] = v
    if s.get('normal_ort', True):   # döşenen (periyodik) bir yüzeyin ortalama eğimi sıfırdır: taramadan gelen genel eğikliği çıkar
        v = out['nv'].copy(); v[..., 0] -= v[..., 0].mean(); v[..., 1] -= v[..., 1].mean(); out['nv'] = v
    out['kaynak_ort'] = [int(round(x * 255)) for x in out['diff'].reshape(-1, 3).mean(0)]
    if hedef is not None:
        a = renk_esle(a, hedef, s.get('renk', 0.7), s.get('doygunluk', 1.0))
    out['a'] = np.clip(a, 0, 1)
    sm = 1 - out['rough']
    if sm_hedef is not None:
        sm = np.clip(sm - sm.mean() + sm_hedef, 0.02, 0.95)
    out['sm'] = sm
    mt = np.zeros_like(sm)
    if s.get('metal') == 'gri':   # fotoğrafın metal kanalı boşsa: doymamış (çıplak galvaniz) yerler metal, pas/boya değil
        d = out['diff']; sat = (d.max(-1) - d.min(-1)) / np.maximum(d.max(-1), 1e-3)
        mt = np.clip(1 - sat / s.get('metal_doy', 0.30), 0, 1)
    elif s.get('metal'):
        mt = out['metal']
    if s.get('metal') and mt_hedef is not None and mt.mean() > 1e-3:
        mt = np.clip(mt * (mt_hedef / mt.mean()), 0, 1)
    out['mt'] = mt
    return out


def yukseklik_normali(v, h, guc):
    """mevcut normale bir yükseklik alanının eğimini ekle"""
    hn = TL.normal_from_height(h, guc)
    v = v.copy()
    v[..., 0] += hn[..., 0]; v[..., 1] += hn[..., 1]
    return v


def catlak(o, hucre, tohum, koyu=0.6, gen=0.014):
    cr = TL.cracks(hucre, tohum, gen, 0.3)
    o['a'] = TL.lerp(o['a'], o['a'] * 0.35, cr * koyu)
    o['nv'] = yukseklik_normali(o['nv'], -cr, 3.0)
    return cr


# ---------------------------------------------------------------- özel bileşimler
def ozel_yol(o, s):
    """tex_lib.tex_road ile aynı çizgi yerleşimi (U=enine), fotoğraf asfalt üstüne yıpranmış boya"""
    lanes = s['serit']; width_m = s['tile_m']; center = s.get('orta', 'solid'); seed = s['tohum']
    ys, xs = np.mgrid[0:N, 0:N]
    u = xs / N * width_m; v = ys / N * width_m
    paint = np.zeros((N, N)); lw = 0.12

    def line(pos, dashed, w=lw):
        mm = np.abs(u - pos) < w / 2
        if dashed:
            mm &= (v % 7.0) < 3.0
        return mm
    lane_w = width_m / lanes
    for i in range(1, lanes):
        pos = i * lane_w
        if i == lanes // 2:
            if center == 'solid':
                paint = np.maximum(paint, line(pos - 0.1, False)); paint = np.maximum(paint, line(pos + 0.1, False))
            else:
                paint = np.maximum(paint, line(pos, True))
        else:
            paint = np.maximum(paint, line(pos, True))
    paint = np.maximum(paint, line(0.35, False)); paint = np.maximum(paint, line(width_m - 0.35, False))
    wear = TL.fbm(16, 5, seed + 30)
    paint = paint * np.clip((wear - 0.2) * 2.4, 0, 1) * np.clip((TL.vnoise(128, seed + 31) - 0.1) * 6, 0, 1)
    boya_bas(o, TL.blur(paint, 0.6), s)


def ozel_yaya(o, s):
    ys, xs = np.mgrid[0:N, 0:N]
    u = xs / N * 4.0; v = ys / N * 4.0
    stripe = ((u % 1.0) < 0.5) & (v > 0.4) & (v < 3.6)
    wear = TL.fbm(12, 5, 41)
    paint = stripe * np.clip((wear - 0.15) * 2.5, 0, 1) * np.clip((TL.vnoise(128, 42) - 0.08) * 6, 0, 1)
    boya_bas(o, TL.blur(paint.astype(float), 0.7), s)


def boya_bas(o, paint, s):
    a = o['a']
    l = lum(a); det = l / np.maximum(ndimage.uniform_filter(l, 9, mode='wrap'), 1e-3)   # agrega boyanın altından görünsün
    # asfaltın çukur/çatlak yerlerinde boya tutmaz
    cuk = np.clip((0.82 - det) * 4, 0, 1)
    paint = paint * (1 - cuk) * s.get('boya', 0.78)
    pc = TL.col(*s.get('boya_renk', [196, 193, 180]))[None, None] * np.clip(0.55 + 0.45 * det, 0.6, 1.15)[..., None]
    o['a'] = np.clip(TL.lerp(a, pc, paint), 0, 1)
    o['sm'] = np.clip(o['sm'] + paint * 0.1, 0, 1)
    v = o['nv'].copy(); v[..., 0] *= (1 - 0.35 * paint); v[..., 1] *= (1 - 0.35 * paint); o['nv'] = v
    o['boya'] = paint


def ozel_web_yol(o, s, src):
    """tarayıcı oyununun canvas yolu: U=14 m enine, V=28 m boyuna; ortada 8 kesik çizgi, iki kenarda ince şerit"""
    ys, xs = np.mgrid[0:N, 0:N]
    u = xs / N; v = ys / N
    paint = ((np.abs(u - 0.5) < 3 / 256) & ((v * 8) % 1.0 < 34 / 64)).astype(float)
    kenar = (((u > 8 / 256) & (u < 12 / 256)) | ((u > 1 - 12 / 256) & (u < 1 - 8 / 256))).astype(float) * 0.6
    paint = np.maximum(paint, kenar)
    wear = TL.fbm(16, 5, 330)
    paint = paint * np.clip((wear - 0.2) * 2.4, 0, 1) * np.clip((TL.vnoise(128, 331) - 0.1) * 6, 0, 1)
    boya_bas(o, TL.blur(paint, (1.2, 0.6)), s)


def ozel_siva(o, s, src):
    """dökülmüş sıva: altından fotoğraf tuğla; dikey kir akıntısı; çatlak"""
    t = s['tohum']
    st = TL.blur(np.clip((TL.vnoise(48, t + 3) - 0.45) * 2.5, 0, 1), (40, 1.2)) * (0.5 + 0.5 * TL.fbm(4, 4, t + 4))
    grime = np.clip((TL.fbm(5, 6, t + 5) - 0.5) * 1.8, 0, 1)
    kir = np.clip(st * s.get('akinti', 0.3) + grime * s.get('kir', 0.2), 0, 1)
    o['a'] = TL.lerp(o['a'], o['a'] * np.array([0.60, 0.56, 0.50]), kir)
    if s.get('tugla'):
        b = temel(src, s['tugla'], s['tugla'].get('hedef'))
        chip = TL.fbm(6, 6, t + 6)
        es = s.get('dokuk', 0.80)
        hole = np.clip((chip - es) * 14, 0, 1)
        rim = np.clip(np.clip((chip - es + 0.03) * 14, 0, 1) - hole, 0, 1)
        o['a'] = TL.lerp(o['a'], b['a'] * 0.92, hole)
        o['a'] = TL.lerp(o['a'], o['a'] * 0.72, rim * 0.8)
        h3 = hole[..., None]
        v = o['nv'] * (1 - h3) + b['nv'] * h3
        o['nv'] = yukseklik_normali(v, -TL.blur(hole, 1.0), 5.0)
        o['sm'] = o['sm'] * (1 - hole) + np.clip(b['sm'] - b['sm'].mean() + 0.1, 0, 1) * hole
    if s.get('catlak'):
        catlak(o, s['catlak'], t + 8)


def ozel_icduvar(o, s, src):
    t = s['tohum']
    damp = np.clip((TL.fbm(4, 5, t + 2) - 0.6) * 2, 0, 1) * TL.blur(np.clip((TL.vnoise(16, t + 3) - 0.3), 0, 1), (30, 2))
    o['a'] = TL.lerp(o['a'], o['a'] * np.array([0.74, 0.68, 0.52]), np.clip(damp * 1.5, 0, 1) * s.get('nem', 0.5))
    soot = np.clip((TL.fbm(5, 5, t + 4) - 0.7) * 2.5, 0, 1)
    o['a'] = TL.lerp(o['a'], o['a'] * 0.3, soot * s.get('is', 0.35))
    catlak(o, s.get('catlak', 3), t + 5, 0.5, 0.012)


def ozel_beton(o, s, src):
    """kalıp betonu: leke + dikey akıntı + çatlak (tex_lib.tex_concrete ile aynı fikir)"""
    t = s['tohum']
    stains = np.clip((TL.fbm(5, 6, t + 3) - 0.55) * 2, 0, 1)
    streak = TL.blur(np.clip((TL.vnoise(64, t + 4) - 0.55) * 3, 0, 1), (18, 0.8))
    k = np.clip(stains * 0.5 + streak * 0.5, 0, 1) * s.get('kir', 0.45)
    o['a'] = TL.lerp(o['a'], o['a'] * np.array([0.62, 0.60, 0.56]), k)
    if s.get('catlak'):
        catlak(o, s['catlak'], t + 5, 0.7, 0.016)


def ozel_yanik(o, s, src):
    """yanmış araç sacı: is + kül"""
    t = s['tohum']
    soot = np.clip((TL.fbm(4, 6, t) - 0.35) * 1.8, 0, 1)
    o['a'] = TL.lerp(o['a'], o['a'] * np.array([0.24, 0.21, 0.20]) + 0.02, soot * s.get('is', 0.75))
    ash = np.clip((TL.fbm(9, 5, t + 2) - 0.68) * 4, 0, 1)
    o['a'] = TL.lerp(o['a'], np.array([0.47, 0.455, 0.43]) * (0.75 + 0.5 * lum(o['a'])[..., None]), ash * 0.5)
    o['sm'] = o['sm'] * (1 - 0.5 * soot)
    o['mt'] = o['mt'] * (1 - 0.7 * soot)


OZEL = {'beton': ozel_beton, 'yanik': ozel_yanik, 'yol': lambda o, s, src: ozel_yol(o, s), 'yaya': lambda o, s, src: ozel_yaya(o, s), 'web_yol': ozel_web_yol,
        'siva': ozel_siva, 'ic_duvar': ozel_icduvar}


def uret(src, s, hedef, sm_hedef, mt_hedef=None):
    o = temel(src, s, hedef, sm_hedef, mt_hedef)
    if s.get('ozel'):
        OZEL[s['ozel']](o, s, src)
        if s.get('ozel') in ('siva', 'ic_duvar', 'beton', 'yanik') and hedef is not None:   # hasar eklendikten sonra parlaklığı yeniden hedefe çek
            o['a'] = renk_esle(o['a'], hedef, 0.0)
    return o


def kaydet_jpg(a, yol, q, alt=None):
    Image.fromarray(np.clip(a * 255 + 0.5, 0, 255).astype(np.uint8), 'RGB').save(yol, quality=q, optimize=True, subsampling=(1 if q < 90 else 0) if alt is None else alt)


def sayfa(liste, yol, C=5, T=110):
    """3x3 döşenmiş önizleme sayfası; liste = [(ad, rgb uint8 dizi)]"""
    W = T * 3 + 8
    rows = (len(liste) + C - 1) // C
    sh = Image.new('RGB', (W * C, (W + 16) * rows + 4), (20, 20, 20)); d = ImageDraw.Draw(sh)
    for i, (ad, a) in enumerate(liste):
        im = Image.fromarray(a).resize((T, T), Image.LANCZOS)
        x, y = (i % C) * W + 4, (i // C) * (W + 16)
        for p in range(3):
            for q in range(3):
                sh.paste(im, (x + p * T, y + 16 + q * T))
        d.text((x + 2, y + 2), ad, fill=(255, 230, 80))
    sh.save(yol, quality=88)


def golgeli(a, nv):
    L = np.array([-0.45, 0.55, 0.7]); L /= np.linalg.norm(L)
    v = nv / np.linalg.norm(nv, axis=-1, keepdims=True)
    sh = np.clip(v @ L, 0, 1)
    return (np.clip(a * (0.35 + 0.95 * sh[..., None]), 0, 1) * 255).astype(np.uint8)


WEB_BUTCE = 1_600_000   # web klasörü toplamı (bayt)
URETIM_ALANLARI = {'slug', 'n', 'cevir', 'ao', 'kontrast', 'makro', 'makro_slug', 'makro_guc', 'tohum', 'renk', 'doygunluk', 'hedef',
                   'puruzsuz', 'metal', 'metal_doy', 'ozel', 'tugla', 'catlak', 'dokuk', 'akinti', 'kir', 'is', 'nem', 'duzle', 'serit', 'orta', 'boya', 'boya_renk'}


def main():
    cfg = json.load(open(sys.argv[1], encoding='utf-8')); src = sys.argv[2]; out = sys.argv[3]; yalniz = set(sys.argv[4:])
    kat = json.load(open(cfg['katalog'], encoding='utf-8')) if os.path.exists(cfg.get('katalog', '')) else {}
    for d in ('unity', 'web', 'onizleme'):
        os.makedirs(os.path.join(out, d), exist_ok=True)
    P = os.path.join(out, 'onizleme'); W = os.path.join(out, 'web'); U = os.path.join(out, 'unity')
    K = os.path.join(os.path.dirname(os.path.abspath(out)), '.onbellek_' + os.path.basename(os.path.abspath(out)))   # önizleme ara belleği (teslim klasörünün dışında)
    os.makedirs(K, exist_ok=True)
    mp = os.path.join(out, 'dokular.json')
    man = json.load(open(mp, encoding='utf-8')) if (yalniz and os.path.exists(mp)) else {}
    man.setdefault('lisans', 'CC0 1.0 (Poly Haven, https://polyhaven.com/license) - atıf zorunlu değil'); man.setdefault('unity', {}); man.setdefault('web', {})
    UN = {s['ad']: s for s in cfg['unity']}

    def yazar(slug):
        return sorted((kat.get(slug, {}).get('authors') or {}).keys())

    def kaynak(s):
        ks = [s['slug']] + ([s['makro_slug']] if s.get('makro_slug') else []) + ([s['tugla']['slug']] if s.get('tugla') else [])
        return ks, {k: yazar(k) for k in ks}

    def proc(ad):
        eski = np.asarray(Image.open(os.path.join(PROC, ad + '_BaseColor.jpg')).convert('RGB')).reshape(-1, 3).mean(0)
        ms = np.asarray(Image.open(os.path.join(PROC, ad + '_MetallicSmoothness.png')).convert('RGBA')).reshape(-1, 4).mean(0) / 255
        return [float(x) for x in eski], float(ms[3]), float(ms[0])

    def kaynak_m(s):
        return round((kat.get(s['slug'], {}).get('dimensions') or [0])[0] / 1000, 2)

    def web_yaz(s, o):
        ad = s['ad']
        a = rs(o['a'].astype(np.float32), 512)
        np.save(os.path.join(K, '.w_' + ad + '.npy'), (np.clip(a, 0, 1) * 255 + 0.5).astype(np.uint8))
        ds = [ad + '.jpg']
        if s.get('normal_web'):
            nn = rs(norm_pak(o['nv'], s.get('normal', 1.0)).astype(np.float32), 256)
            kaydet_jpg(norm_pak(nn * 2 - 1, s.get('normal_web_guc', 1.0)), os.path.join(W, ad + '_n.jpg'), s.get('kalite_n', 86), 0); ds.append(ad + '_n.jpg')
        ks, ys = kaynak(s)
        man['web'][ad] = {'kaynak': ks, 'yazar': ys, 'lisans': 'CC0', 'tile_m': s['tile_m'], 'tekrar': s.get('n', 1), 'kaynak_m': kaynak_m(s),
                          'yerine': s.get('yerine', ''), 'unity_karsiligi': s.get('unity', ''),
                          'ort_renk': [int(round(x)) for x in a.reshape(-1, 3).mean(0) * 255],
                          'onerilen_puruz': round(float(1 - o['sm'].mean()), 2), 'onerilen_metal': round(float(o['mt'].mean()), 2),
                          'dosyalar': ds, 'not': s.get('not', '')}
        print('web', ad, ks, man['web'][ad]['ort_renk'], flush=True)

    def web_birles(s):
        if not s.get('unity'):
            return s, False
        b = dict(UN[s['unity']]); b.pop('not', None); b.update(s)
        return b, not (set(s) & URETIM_ALANLARI)   # True: Unity setiyle birebir aynı üretim (yalnızca küçültülür)

    bagli = {}
    for s in cfg['web']:
        b, ayni = web_birles(s)
        if ayni:
            bagli.setdefault(s['unity'], []).append(b)

    for s in cfg['unity']:
        ad = s['ad']
        if yalniz and ad not in yalniz and not any(b['ad'] in yalniz for b in bagli.get(ad, [])):
            continue
        eski, esm, emt = proc(ad)
        o = uret(src, s, s.get('hedef', eski), s.get('puruzsuz', esm), emt)
        if not yalniz or ad in yalniz:
            kaydet_jpg(o['a'], os.path.join(U, ad + '_BaseColor.jpg'), 90)
            Image.fromarray(np.clip(norm_pak(o['nv'], s.get('normal', 1.0)) * 255 + 0.5, 0, 255).astype(np.uint8), 'RGB').save(os.path.join(U, ad + '_Normal.png'), optimize=True)
            ms = np.dstack([o['mt'], o['mt'], o['mt'], o['sm']]).astype(np.float32)
            ms = np.dstack([rs(ms[..., :3], 512), rs(np.repeat(ms[..., 3:], 3, 2), 512)[..., :1]])
            Image.fromarray(np.clip(ms * 255 + 0.5, 0, 255).astype(np.uint8), 'RGBA').save(os.path.join(U, ad + '_MetallicSmoothness.png'), optimize=True)
            yeni = (o['a'].reshape(-1, 3).mean(0) * 255)
            ks, ys = kaynak(s)
            man['unity'][ad] = {'kaynak': ks, 'yazar': ys, 'lisans': 'CC0', 'tile_m': s['tile_m'], 'tekrar': s.get('n', 1), 'kaynak_m': kaynak_m(s),
                                'yerine': ad + ' (prosedürel, tex_lib.py)', 'ort_renk_once': [int(round(x)) for x in eski],
                                'ort_renk': [int(round(x)) for x in yeni], 'ort_puruzsuzluk': round(float(o['sm'].mean()), 3),
                                'ort_metal': round(float(o['mt'].mean()), 3), 'boyut': [N, N, 512],
                                'dosyalar': [ad + '_BaseColor.jpg', ad + '_Normal.png', ad + '_MetallicSmoothness.png'], 'not': s.get('not', '')}
            print('unity', ad, ks, 'ort', man['unity'][ad]['ort_renk_once'], '->', man['unity'][ad]['ort_renk'], 'metal %.2f sm %.2f' % (o['mt'].mean(), o['sm'].mean()), flush=True)
        for b in bagli.get(ad, []):
            if not yalniz or ad in yalniz or b['ad'] in yalniz:
                web_yaz(b, o)
        del o

    for s in cfg['web']:
        b, ayni = web_birles(s)
        if ayni or (yalniz and b['ad'] not in yalniz):
            continue
        hedef = b.get('hedef'); smh = None; mth = None
        if b.get('unity'):
            e = proc(b['unity']); hedef = hedef or e[0]; smh = e[1]; mth = e[2]
        web_yaz(b, uret(src, b, hedef, b.get('puruzsuz', smh), mth))

    # web renk dosyaları: kalite 82'den başla, bütçe aşılırsa en büyük dosyanın kalitesini düşür
    adlar = [s['ad'] for s in cfg['web'] if os.path.exists(os.path.join(K, '.w_' + s['ad'] + '.npy'))]
    kal = {a: next(s for s in cfg['web'] if s['ad'] == a).get('kalite', 82) for a in adlar}
    dz = {a: np.load(os.path.join(K, '.w_' + a + '.npy')).astype(np.float32) / 255 for a in adlar}
    for a in adlar:
        kaydet_jpg(dz[a], os.path.join(W, a + '.jpg'), kal[a], 2)

    def toplam():
        return sum(os.path.getsize(f) for f in glob.glob(os.path.join(W, '*')))
    while toplam() > WEB_BUTCE:
        a = max((x for x in adlar if kal[x] > 66), key=lambda x: os.path.getsize(os.path.join(W, x + '.jpg')), default=None)
        if a is None:
            break
        kal[a] -= 3; kaydet_jpg(dz[a], os.path.join(W, a + '.jpg'), kal[a], 2)
    for a in adlar:
        man['web'].setdefault(a, {})['jpg_kalite'] = kal[a]; man['web'][a]['bayt'] = os.path.getsize(os.path.join(W, a + '.jpg'))

    # önizleme sayfaları (3x3 döşenmiş)
    def oku8(f, m='RGB'):
        return np.asarray(Image.open(os.path.join(U, f)).convert(m)).astype(np.float32) / 255
    UL = [s['ad'] for s in cfg['unity'] if os.path.exists(os.path.join(U, s['ad'] + '_BaseColor.jpg'))]   # yazılan dosyaların kendisinden
    sayfa([(a, (oku8(a + '_BaseColor.jpg') * 255).astype(np.uint8)) for a in UL], os.path.join(P, 'unity.jpg'))
    sayfa([(a, golgeli(oku8(a + '_BaseColor.jpg'), oku8(a + '_Normal.png') * 2 - 1)) for a in UL], os.path.join(P, 'unity_isikli.jpg'))
    sayfa([(x['ad'], np.asarray(Image.open(os.path.join(W, x['ad'] + '.jpg')).convert('RGB'))) for x in cfg['web'] if os.path.exists(os.path.join(W, x['ad'] + '.jpg'))], os.path.join(P, 'web.jpg'))   # yazılan JPEG'in kendisi
    man['web_toplam_bayt'] = toplam(); man['web_butce_bayt'] = WEB_BUTCE
    man['karsiligi_olmayan_setler'] = cfg.get('atlanan', {})
    man['aciklama'] = cfg.get('manifest_aciklama', '')
    json.dump(man, open(mp, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print('web toplam', man['web_toplam_bayt'], 'kalite', kal)


if __name__ == '__main__':
    main()
