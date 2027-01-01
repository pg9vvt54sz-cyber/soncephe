#!/usr/bin/env python3
"""Silahlı duruşun görsel sınaması (Unity gerekmez): web klipleri + LobiTutus.Mac → resim.
  python3 tutus_sim.py <cikti klasörü> [karakter] [silah]     sayılar ve kare.npz
  python3 tutus_sim.py <klasör> Elif Bicak_komando             bıçak vuruşları
  bpy'li python tutus_ciz.py <cikti klasörü>                  resimler
Gövde klibi klip iskeletinden karaktere dünya dönüşü farkıyla taşınır (Unity'nin insansı aktarımının yaklaşığı)."""
import json, os, struct, subprocess, sys, glob
import numpy as np
BU = os.path.dirname(os.path.abspath(__file__)); U = os.path.abspath(BU + '/../../../..'); ART = U + '/Assets/SonCephe/Art/Web'; KOD = U + '/Assets/SonCephe/Scripts/Runtime'
CIK = sys.argv[1]; KAR = sys.argv[2] if len(sys.argv) > 2 else 'Elif'; SIL = sys.argv[3] if len(sys.argv) > 3 else 'M416'; os.makedirs(CIK, exist_ok=True)
T = {5120: 'i1', 5121: 'u1', 5122: 'i2', 5123: 'u2', 5125: 'u4', 5126: 'f4'}; N = {'SCALAR': 1, 'VEC2': 2, 'VEC3': 3, 'VEC4': 4, 'MAT4': 16}
class Glb:
    def __init__(s, f):
        b = open(f, 'rb').read(); n = struct.unpack('<I', b[12:16])[0]; s.j = json.loads(b[20:20 + n]); s.b = b[28 + n:]
    def al(s, i):
        a = s.j['accessors'][i]; v = s.j['bufferViews'][a['bufferView']]; t = np.dtype(T[a['componentType']]); k = N[a['type']]; o = v.get('byteOffset', 0) + a.get('byteOffset', 0); st = v.get('byteStride', 0)
        if st and st != t.itemsize * k: r = np.stack([np.frombuffer(s.b, t, k, o + st * q) for q in range(a['count'])])
        else: r = np.frombuffer(s.b, t, a['count'] * k, o).reshape(a['count'], k)
        r = r.astype('f8'); return r / {'i1': 127, 'u1': 255, 'i2': 32767, 'u2': 65535}.get(T[a['componentType']], 1) if a.get('normalized') else r
def qm(a, b): x, y, z, w = a; X, Y, Z, W = b; return np.array([w*X+x*W+y*Z-z*Y, w*Y+y*W+z*X-x*Z, w*Z+z*W+x*Y-y*X, w*W-x*X-y*Y-z*Z])
def qi(a): return np.array([-a[0], -a[1], -a[2], a[3]])
def nlerp(a, b, t): b = b if a @ b >= 0 else -b; r = a + (b - a) * t; return r / np.linalg.norm(r)
def iskelet(g):
    J = g.j['nodes']; ust = {c: i for i, n in enumerate(J) for c in n.get('children', [])}; h = next(i for i, n in enumerate(J) if n.get('name') == 'Hips'); L = []
    def gez(i, u):
        n = J[i]; k = len(L); L.append(dict(ad=n.get('name', ''), ust=u, p=n.get('translation', [0, 0, 0]), q=n.get('rotation', [0, 0, 0, 1]), i=i))
        for c in n.get('children', []):
            if 'mesh' not in J[c]: gez(c, k)
    gez(h, -1); return L
def dunya(L, q): G = []; [G.append(np.array(q[i]) if b['ust'] < 0 else qm(G[b['ust']], q[i])) for i, b in enumerate(L)]; return G
K = Glb(f'{ART}/Karakter/{KAR}.glb'); KL = iskelet(K); ALI = iskelet(Glb(f'{ART}/Karakter/Ali.glb')); AAD = {b['ad']: i for i, b in enumerate(ALI)}; AG = dunya(ALI, [b['q'] for b in ALI]); KG = dunya(KL, [b['q'] for b in KL])
klip = {}
def oku(dosya, ad, t):
    if dosya not in klip: klip[dosya] = Glb(f'{ART}/Klip/{dosya}.glb')
    g = klip[dosya]; a = next(x for x in g.j['animations'] if x['name'] == ad); r = {}; son = max(g.al(s['input'])[-1, 0] for s in a['samplers'])
    for c in a['channels']:
        s = a['samplers'][c['sampler']]; z = g.al(s['input'])[:, 0]; v = g.al(s['output']); x = t * son; i = int(np.clip(np.searchsorted(z, x) - 1, 0, len(z) - 1)); j = min(i + 1, len(z) - 1); f = 0 if j == i else np.clip((x - z[i]) / (z[j] - z[i]), 0, 1); n = g.j['nodes'][c['target']['node']]['name']
        r[(n, c['target']['path'])] = nlerp(v[i], v[j], f) if c['target']['path'] == 'rotation' else v[i] + (v[j] - v[i]) * f
    return r
UST = ('Spine', 'Chest', 'UpperChest', 'Neck', 'Head', 'Left_Shoulder', 'Left_UpperArm', 'Left_LowerArm', 'Left_Hand', 'Right_Shoulder', 'Right_UpperArm', 'Right_LowerArm', 'Right_Hand')
def poz(govde, silah, t):
    a = oku(*govde, t); s = oku(*silah, t) if silah else {}; q = []
    for b in ALI: n = b['ad']; k = (n, 'rotation'); ust = n in UST or any(x in n for x in ('Index', 'Middle', 'Ring', 'Pinky', 'Thumb')); q.append(s[k] if ust and k in s else a.get(k, np.array(b['q'])))
    G = dunya(ALI, q); W = []; r = []
    for i, b in enumerate(KL):
        u = W[b['ust']] if b['ust'] >= 0 else np.array([0, 0, 0, 1.]); n = AAD.get(b['ad']); w = qm(u, b['q']) if n is None else qm(qm(G[n], qi(AG[n])), KG[i]); w = w / np.linalg.norm(w); W.append(w); r.append(qm(qi(u), w).tolist())
    h = a.get(('Hips', 'translation'), np.array(ALI[0]['p'])); d = (h - np.array(ALI[0]['p'])) * (KL[0]['p'][1] / ALI[0]['p'][1]); return r, (np.array(KL[0]['p']) + d).tolist()
def karis(a, b, w, uz=UST): # üst gövde katmanı: kemik kemik, yerel dönüşte
    return [nlerp(np.array(x), np.array(y), w).tolist() if KL[i]['ad'] in uz or any(s in KL[i]['ad'] for s in ('Index', 'Middle', 'Ring', 'Pinky', 'Thumb')) else x for i, (x, y) in enumerate(zip(a, b))]
def eski(ad, t): # eski_temel klipleri kendi iskeletinden taşınır
    L = iskelet(Glb(f'{ART}/Klip/eski_temel.glb')); a = oku('eski_temel', ad, t); A0 = {b['ad']: i for i, b in enumerate(L)}; G0 = dunya(L, [b['q'] for b in L]); G = dunya(L, [a.get((b['ad'], 'rotation'), np.array(b['q'])) for b in L]); W = []; r = []
    for i, b in enumerate(KL):
        u = W[b['ust']] if b['ust'] >= 0 else np.array([0, 0, 0, 1.]); n = A0.get(b['ad']); w = qm(u, b['q']) if n is None else qm(qm(G[n], qi(G0[n])), KG[i]); w = w / np.linalg.norm(w); W.append(w); r.append(qm(qi(u), w).tolist())
    return r
BIC = SIL.startswith('Bicak_'); TUR = '' if BIC else json.load(open(ART + '/Veri/silahlar.json'))['silahlar'][SIL]['tur']; S = 'silah_' + TUR; kare = []; ZIP = 0 if 'basham' in sys.argv else 1 # basham: baş düzeltmesi kapalı (eski hâl)
def ekle(ad, govde, silah, t, tekrar=1, **k): q, h = poz(govde, silah and (S, silah), t); [kare.append(dict(k, ad=ad, q=q, hip=h, evre=t)) for _ in range(tekrar)]
if BIC: # bıçak: bekleme ve üç vuruş (tutus_ciz.py sag | sol | sap)
    for no, n in ((0, 'dur'), (1, 'sag'), (2, 'sol'), (3, 'sap')):
        for t in ((0,) if no == 0 else (.1, .2, .3, .38, .5, .7, .95)):
            q, h = poz(('ali', 'Bekle'), None, .3); kare.append(dict(ad=f'{n}{int(t * 100):02}', q=q if no == 0 else karis(q, eski('Knife_Attack', t), .4), hip=h, no=no, evre=t))
elif 'lobi' in sys.argv: ekle('lobi', ('ali', 'Bekle'), None, 0)
elif 'zip' in sys.argv: # silahla zıplama: çöküş, uçuş, iniş (tutus_ciz.py zip)
    for ad, u in (('Dur_K', (.6,)), ('Dur_U', (.05, .35, .6, .9)), ('In_Normal', (.15, .4))):
        for t in u: ekle(f'zip_{ad[:3]}{ad[-1]}{int(t * 100)}', ('zip', ad), 'Bekle', t, 20, hava=1 if ad != 'In_Normal' else .6, zip=ZIP)
    for t in (.2, .5, .8): ekle(f'zipkos{int(t * 100)}', ('zip', 'Kos_S_U'), 'Kos', t, 20, hava=1, hiz=5, zip=ZIP)
elif 'ziphepsi' in sys.argv: # bütün zıplama, uçuş ve iniş klipleri: baş nereye bakıyor (bas_olc.py)
    for ad in sorted(x['name'] for x in Glb(f'{ART}/Klip/zip.glb').j['animations']):
        for t in (.1, .3, .5, .7, .9): ekle(f'{ad}_{int(t * 100)}', ('zip', ad), 'Kos' if 'Kos' in ad or 'Depar' in ad else 'Yuru' if 'Yuru' in ad else 'Bekle', t, 12, hava=.6 if ad.startswith('In') else 1, zip=ZIP, hiz=6.3 if 'Depar' in ad else 4.2 if 'Kos' in ad else 1.6 if 'Yuru' in ad else 0)
else:
    ekle('bekle', ('ali', 'Bekle'), 'Bekle', .3, 30)
    for i in range(24): ekle(f'yuru{i:02}', ('ali', 'Yuru_I'), 'Yuru', i / 24, hiz=1.6, dt=.045)
    for i in range(24): ekle(f'kos{i:02}', ('ali', 'Kos_I'), 'Kos', i / 24, hiz=4.2, dt=.03)
    for i in range(24): ekle(f'depar{i:02}', ('ali', 'Depar_I'), 'Depar', i / 24, hiz=6.3, depar=1, dt=.027)
    ekle('nisan', ('ali', 'Bekle'), 'Nisan', .3, 30, nisan=1); ekle('nisanyuk', ('ali', 'Bekle'), 'Nisan', .3, 25, nisan=1, pitch=.6); ekle('nisanalt', ('ali', 'Bekle'), 'Nisan', .3, 25, nisan=1, pitch=-.6)
    com = next(a['name'] for a in Glb(f'{ART}/Klip/comel.glb').j['animations'] if 'Bekle' in a['name'] or 'Dur' in a['name'] or 'Idle' in a['name']); ekle('comel', ('comel', com), 'Comel', .3, 30, com=1)
    yt = [a['name'] for a in Glb(f'{ART}/Klip/yat.glb').j['animations']]; y0 = next((x for x in yt if x in ('YatBek', 'Yat_Bekle')), yt[0]); print('yat klipleri', yt[:20], '->', y0); ekle('yat', ('yat', y0), 'Yat', .3, 30, yat=1)
    [ekle(f'doldur{i:02}', ('ali', 'Bekle'), 'Doldur', i / 12, 4, dolum=i / 12.01) for i in range(12)]
json.dump(dict(kar=KAR, silah=SIL, lobi='lobi' in sys.argv, kemik=[dict(ad=b['ad'], ust=b['ust'], p=b['p'], q=b['q']) for b in KL], kare=kare), open(CIK + '/girdi.json', 'w'))
# derle ve koş
D = os.environ['SC_UNITY'] + '/Data/'; rt = sorted(glob.glob(D + 'NetCoreRuntime/shared/Microsoft.NETCore.App/*'))[-1]; ref = [f for f in glob.glob(rt + '/*.dll') if os.path.basename(f).startswith(('System', 'mscorlib', 'netstandard'))]
W = KOD + '/Web/'; src = [BU + '/UnityTaklit.cs', BU + '/TutusSim.cs', KOD + '/Map/SCJson.cs'] + [W + x for x in ('WebKoordinat.cs', 'Silah/TutusVeri.cs', 'Silah/SilahVeri.cs', 'Silah/SilahHareket.cs', 'Savas/DolumEgrisi.cs', 'Hareket/HareketTemel.cs', 'Hareket/HareketHizi.cs', 'Hareket/UstGovde.cs', 'Hareket/BicakYolu.cs', 'Arayuz/Sahneler/LobiTutus.cs', 'Arayuz/Sahneler/LobiTutus.Mac.cs')] + [subprocess.run(['grep', '-rl', 'static class WebTablo$', W], capture_output=True, text=True).stdout.split()[0]]
r = subprocess.run([D + 'NetCoreRuntime/dotnet', D + 'DotNetSdkRoslyn/csc.dll', '-noconfig', '-nologo', '-nostdlib+', '-langversion:9.0', '-nowarn:1701,1702,0436,0660,0661', f'-out:{CIK}/sim.dll'] + ['-r:' + f for f in ref] + src, capture_output=True, text=True)
if r.returncode: sys.exit(r.stdout)
json.dump({'runtimeOptions': {'tfm': 'net' + os.path.basename(rt)[:3], 'framework': {'name': 'Microsoft.NETCore.App', 'version': os.path.basename(rt)}}}, open(CIK + '/sim.runtimeconfig.json', 'w'))
r = subprocess.run([D + 'NetCoreRuntime/dotnet', CIK + '/sim.dll', ART, CIK + '/girdi.json', CIK + '/cikti.json'], capture_output=True, text=True); son = {}
for l in r.stdout.splitlines(): son[l.split(' ')[0]] = l
print('\n'.join(son.values()), r.stderr[-1500:])
if r.returncode: sys.exit(1)
# deri: kemiklerin yeri web eksenine geri çevrilir
def mat(p, q): x, y, z, w = q; return np.array([[1-2*(y*y+z*z), 2*(x*y-z*w), 2*(x*z+y*w), p[0]], [2*(x*y+z*w), 1-2*(x*x+z*z), 2*(y*z-x*w), p[1]], [2*(x*z-y*w), 2*(y*z+x*w), 1-2*(x*x+y*y), p[2]], [0, 0, 0, 1]])
web = lambda v: mat([-v[0], v[1], v[2]], [v[3], -v[4], -v[5], v[6]]); C = json.load(open(CIK + '/cikti.json')); dugum = {b['i']: i for i, b in enumerate(KL)}; out = {}
sk = K.j['skins'][0]; IB = K.al(sk['inverseBindMatrices']).reshape(-1, 4, 4).transpose(0, 2, 1); PR = [p for n in K.j['nodes'] if 'mesh' in n for p in K.j['meshes'][n['mesh']]['primitives']]
V = [K.al(p['attributes']['POSITION']) for p in PR]; JO = [K.al(p['attributes']['JOINTS_0']).astype(int) for p in PR]; WE = [K.al(p['attributes']['WEIGHTS_0']) for p in PR]; I = [K.al(p['indices']).astype(int).reshape(-1, 3) for p in PR]; of = np.cumsum([0] + [len(v) for v in V]); out['yuz'] = np.concatenate([i + o for i, o in zip(I, of)]); V, JO, WE = map(np.concatenate, (V, JO, WE)); V4 = np.c_[V, np.ones(len(V))]
g = Glb(f'{ART}/Silah/{SIL}.glb'); sp = [p for n in g.j['nodes'] if 'mesh' in n and n['name'] not in ('Drb_Kapak', 'Fisek', 'Drb_RayTak') for p in g.j['meshes'][n['mesh']]['primitives']]; SV = [g.al(p['attributes']['POSITION']) for p in sp]; of = np.cumsum([0] + [len(v) for v in SV]); out['syuz'] = np.concatenate([g.al(p['indices']).astype(int).reshape(-1, 3) + o for p, o in zip(sp, of)]); SV = np.concatenate(SV); SV4 = np.c_[SV, np.ones(len(SV))]
for i, k in enumerate(kare):
    if i + 1 < len(kare) and kare[i + 1]['ad'] == k['ad']: continue
    if not BIC and k['ad'][-2:].isdigit() and int(k['ad'][-2:]) % 6 and not k['ad'].startswith('doldur') and 'hepsi' not in sys.argv: continue
    c = C[i]; M = np.stack([web(c['k'][dugum[n]]) @ IB[q] if n in dugum else np.eye(4) for q, n in enumerate(sk['joints'])]); out['g_' + k['ad']] = np.einsum('nk,nkij,nj->ni', WE, M[JO], V4)[:, :3]; out['s_' + k['ad']] = (web(c['silah']) @ SV4.T).T[:, :3]
np.savez(CIK + '/kare.npz', **out)
