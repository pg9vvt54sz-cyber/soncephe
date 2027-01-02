#!/usr/bin/env python3
"""Unity klipleri → web: Tools/Animasyon/ali_hareket ile yapılan hareketleri (Art/Web/Klip/*.glb) web sürümünün kendi biçimine çevirir.
aliKlip.js (Depar, çömelik bekleme), aliYatKlip.js (yatma, kalkma), aliZipKlip.js (zıplama) yerinde değişir; aliEkKlip.js (pencere, tırmanma, bayılma, alma, sandık, bomba, kaldırma) baştan yazılır.
is_hareket.mjs'in tersidir; iki kez çalıştırılınca sonuç değişmez. python3 Unity/Tools/Aktarim/klip_web.py"""
import sys, os, re, json, base64, numpy as np
KOK = os.path.abspath(os.path.join(os.path.dirname(__file__), '../../..')); sys.path.insert(0, KOK + '/Unity/Tools/Derleme/mantik/film'); import klip_yaz as K
WEB, KL = KOK + '/web/', KOK + '/Unity/Assets/SonCephe/Art/Web/Klip/'; BIRIM = .947906 / .51104736  # m / iskelet birimi (Ali)

def glb(ad):
    g = K.Glb(KL + ad + '.glb'); D = {}
    for a in g.j.get('animations', []):
        c = D[a['name']] = {}
        for ch in a['channels']: s = a['samplers'][ch['sampler']]; c[(g.j['nodes'][ch['target']['node']]['name'], ch['target']['path'])] = (g.al(s['input']).ravel(), g.al(s['output']))
    return D
class Js:
    def __init__(s, f): s.f = f; s.s = open(WEB + f).read()
    def al(s, ad): m = re.search(r'\b' + ad + r' = ', s.s); v, b = json.JSONDecoder().raw_decode(s.s, m.end()); return v, m.end(), b
    def yaz(s, ad, v): _, a, b = s.al(ad); s.s = s.s[:a] + json.dumps(v) + s.s[b:]
    def veri(s, ad, kanal): return np.frombuffer(base64.b64decode(s.al(ad)[0]), '<i2').reshape(-1, kanal)
    def bitir(s): open(WEB + s.f, 'w').write(s.s)
ali = Js('aliKlip.js'); KEMIK = ali.al('KEMIK')[0]; SABIT = ali.al('SABIT')[0]; PAD = list(ali.al('PARMAK')[0]); NK = len(KEMIK)
b64 = lambda a: base64.b64encode(np.asarray(a).round().clip(-32767, 32767).astype('<i2').tobytes()).decode()

def ornek(c, n, ad=KEMIK, dongu=False):
    """klipten n örnek: [kemik dönüşleri, kalça (iskelet birimi)]; döngüde son kare yazılmaz"""
    T = max(t.max() for t, _ in c.values()); ts = np.arange(n) * T / (n if dongu else n - 1); Q = []
    for b in ad:
        t, q = c[(b, 'rotation')]; q = q.astype(float).copy()
        for i in range(1, len(q)):
            if q[i] @ q[i - 1] < 0: q[i] *= -1
        o = np.stack([np.interp(ts, t, q[:, k]) for k in range(4)], 1); Q.append(o / np.linalg.norm(o, axis=1, keepdims=True))
    t, h = c[('Hips', 'translation')]; return np.concatenate(Q, 1), np.stack([np.interp(ts, t, h[:, k]) for k in range(3)], 1) / BIRIM, float(T)
def mat(q): x, y, z, w = q; return np.array([[1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)], [2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)], [2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)]])
def bilek(q, h):
    G, P = {}, {}
    for i, b in enumerate(KEMIK):
        r = mat(q[i * 4:i * 4 + 4]); u = SABIT['ust'].get(b); G[b] = G[u] @ r if u else r; P[b] = P[u] + G[u] @ np.array(SABIT['ofs'][b]) if u else h
    return np.concatenate([P['Left_Foot'], P['Right_Foot']])
def degis(L, V, yeni):
    """kayıtları yerine koyar; ilk örnek numaraları yeniden yazılır. yeni: ad → (dizi, süre | None)"""
    o, D, S = 0, [], []
    for k in L:
        v, T = yeni.get(k[0], (V[k[1]:k[1] + k[2]], None)); S.append([k[0], o, len(v), k[3] if T is None else round(T, 4), *k[4:]]); D.append(v); o += len(v)
    return S, np.concatenate(D)

# ---- ayakta: depar ve çömelik bekleme
L, V = ali.al('KLIP')[0], ali.veri('VERI', 102); k = {a[0]: a for a in L}; yeni = {}; A, C = glb('ali'), glb('comel')
ADIM = 7.3611 * .4426 / BIRIM / k['Depar'][4]  # kayıttaki adım, çevrimin kendi boyuna göre bu kadar uzatılmıştır (aliAnim.js 'adim'); web yine uzatacağı için geri alınır
def yaz102(c, n, eski, adim=1, yuk=0):
    q, h, T = ornek(c, n, dongu=True); B = np.array([bilek(a, b) for a, b in zip(q, h)])
    for j in (2, 5): m = B[:, j].mean(); B[:, j] = m + (B[:, j] - m) / adim
    h = h.copy(); h[:, 1] += yuk / BIRIM; e = V[eski[1]:eski[1] + eski[2]]; i = (np.arange(n) * eski[2] / n).astype(int); return np.concatenate([q * 32767, h * 16384, B * 16384, e[i, 97:]], 1), T
yeni['Depar'] = (yaz102(A['Depar_I'], 32, k['Depar'], ADIM)[0], None)
for a in ('ComBekle', 'ComNefes'): v, T = yaz102(C['ComBekle'], 24, k['ComBekle'], 1, .115); yeni[a] = (v, 3.8)  # .115: aliAnim.js ALCAK, oyun kalçayı o kadar indirir
L, V = degis(L, V, yeni); ali.yaz('KLIP', L); ali.yaz('VERI', b64(V)); ali.bitir()

# ---- yatma ve kalkma: yükselme eğrisi klip yapılırken yazılan sayılardır (HareketVeri.cs)
y = Js('aliYatKlip.js'); G = glb('yat'); cs = open(KOK + '/Unity/Assets/SonCephe/Scripts/Runtime/Web/Hareket/HareketVeri.cs').read(); yeni = {}
for a in ('YatCom', 'YatDik', 'KalkCom', 'KalkDik'):
    e = np.array([float(x) for x in re.search(r'double\[\] ' + a + r' = \{([^}]*)\}', cs).group(1).split(',')]); q, h, T = ornek(G[a], len(e)); yeni[a] = (np.concatenate([q * 32767, h * 16384, e[:, None] * 16384], 1), T)
L, V = degis(y.al('YKLIP')[0], y.veri('YVERI', 92), yeni); y.yaz('YKLIP', L); y.yaz('YVERI', b64(V)); y.bitir()

# ---- zıplama
z = Js('aliZipKlip.js'); G = glb('zip'); yeni = {}
for a in ['Dur_K', 'Dur_U', 'Ileri_K', 'Ileri_U', 'In_Normal', 'In_Hafif'] + [f'{x}_{s}_U' for x in ('Yuru', 'Kos', 'Depar') for s in 'SL']: n = len(G[a][('Hips', 'translation')][0]); q, h, T = ornek(G[a], n); yeni[a] = (np.concatenate([q * 32767, h * 16384], 1), None)
L, V = degis(z.al('ZKLIP')[0], z.veri('ZVERI', 91), yeni); z.yaz('ZKLIP', L); z.yaz('ZVERI', b64(V)); z.bitir()

# ---- yeni dosya: gövde 22 kemik; 'el' takımında parmaklar da yazılır
T_, E_ = glb('tir'), glb('el'); S, D, F, o = [], [], [], 0
for G, adlar, kare in ((T_, ['Pencere_Dur', 'Pencere_Kos', 'Tir_Orta_Dur', 'Tir_Orta_Kos', 'Tir_Yuksek_Dur', 'Tir_Yuksek_Kos', 'Duvar_Dur', 'Duvar_Kos'], 40), (E_, list(E_), 30)):
    for a in adlar:
        T = max(t.max() for t, _ in G[a].values()); dg = a in ('Bomba_Tut', 'Bomba_Ger', 'Sandik_Sec', 'Yarali_Surun', 'Yarali_Bekle'); n = max(8, int(round(T * (12 if dg and a != 'Yarali_Surun' else kare))) + (0 if dg else 1)); q, h, _ = ornek(G[a], n, dongu=dg); S.append([a, o, n, round(float(T), 4), 1 if dg else 0]); D.append(np.concatenate([q * 32767, h * 16384], 1)); o += n
        if G is E_: p, _, _ = ornek(G[a], n, PAD, dg); F.append(p * 127)
f = np.concatenate(F).round().astype('i1'); bas = S[8][1]
open(WEB + 'aliEkKlip.js', 'w').write(f"""// SON CEPHE – Ali'nin elle hazırlanan hareketleri: pencere, tırmanma, bayılma ve sürünme, kaldırma, yerden ve sandıktan alma, bomba. Çizimlere göre Unity/Tools/Animasyon/ali_hareket ile yapıldı.
// Üretici: Unity/Tools/Aktarim/klip_web.py (elle değiştirilmez). örnek: 22 kemik × dönüş(4) · kalça(3). satır: ad, ilk örnek, örnek sayısı, süre (sn), döngü mü. EPARMAK: {bas}. örnekten sonra 30 parmak kemiği × dönüş(4), bayt
export const EKLIP = {json.dumps(S)};
export const EKANAL = {NK * 4 + 3}, EILK = {bas}, EPAD = {json.dumps(PAD)};
export const EVERI = "{b64(np.concatenate(D))}";
export const EPARMAK = "{base64.b64encode(f.tobytes()).decode()}";
""")
for a in ('aliKlip', 'aliYatKlip', 'aliZipKlip', 'aliEkKlip'): print(a, os.path.getsize(WEB + a + '.js') // 1024, 'KB')
