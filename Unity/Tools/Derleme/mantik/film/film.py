#!/usr/bin/env python3
"""Oyuncunun hareketlerini motorsuz filme alır: gerçek hareket motoru + HareketAnimator + HareketIK, Unity'nin Animator'ının taklidiyle.
  SC_UNITY=… python3 film.py <çıktı klasörü> <film adı|hepsi> [karakter] [silah]     ölçümler ve kare.npz   (SIC=10: en büyük 10 sıçrama)
  bpy'li python film_ciz.py <çıktı klasörü> [film adı…]                               resimler
Filmler filmler.py'dedir: [an, olay, değer…]."""
import glob, json, os, subprocess, sys
import numpy as np
BU = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, BU); import klip_yaz as K, filmler
U = os.path.abspath(BU + '/../../../..'); ART = U + '/Assets/SonCephe/Art/Web'; W = U + '/Assets/SonCephe/Scripts/Runtime/Web/'
CIK = sys.argv[1]; SEC = sys.argv[2] if len(sys.argv) > 2 else 'hepsi'; KAR = sys.argv[3] if len(sys.argv) > 3 else 'Ali'; SIL = sys.argv[4] if len(sys.argv) > 4 else None; os.makedirs(CIK, exist_ok=True)
if not os.path.exists(CIK + '/klip.bin') or any(os.path.getmtime(f) > os.path.getmtime(CIK + '/klip.bin') for f in glob.glob(ART + '/Klip/*.glb')): K.yaz(CIK)
g = K.Glb(f'{ART}/Karakter/{KAR}.glb'); KL = K.iskelet(g); F = [dict(f, silah=SIL if SIL is not None and f['silah'] else f['silah']) for f in filmler.FILM if SEC == 'hepsi' or f['ad'] in SEC.split(',') or any(s.endswith('*') and f['ad'].startswith(s[:-1]) for s in SEC.split(','))]
def arac(f): # aracın direksiyonu ve kapı ölçüleri (Kasa içinde)
    b = dict(f['arac'], kar=KAR, boy=json.load(open(ART + '/Veri/kiyafet.json'))['karakter'][KAR]['boyOran'], dy=[], dq=[], kapi=[]); g2 = K.Glb(f"{ART}/Arac/{b.get('model', b['id'])}.glb"); J = g2.j
    for n in J['nodes']:
        if n.get('name') == 'Direksiyon': b['dy'] = n.get('translation', [0, 0, 0]); b['dq'] = n.get('rotation', [0, 0, 0, 1])
    for i in range(4):
        for n in J['nodes']:
            if n.get('name') == f'Kapi_{i}':
                A = [J['accessors'][p['attributes']['POSITION']] for c in n['children'] if 'Bosluk' not in J['nodes'][c]['name'] for p in J['meshes'][J['nodes'][c]['mesh']]['primitives']]; t = n['translation']
                b['kapi'].append([abs(t[0]), t[2], t[2] + min(a['min'][2] for a in A), min(a['min'][1] for a in A), max(a['max'][1] for a in A)])
    return dict(f, arac=b)
if os.environ.get('ARAC'): F = [dict(f, arac=dict(f['arac'], id=os.environ['ARAC'])) if f.get('arac') else f for f in F]
F = [arac(f) if f.get('arac') else f for f in F]
json.dump(dict(kar=KAR, kemik=[dict(ad=b['ad'], ust=b['ust'], p=b['p'], q=b['q']) for b in KL], film=F), open(CIK + '/girdi.json', 'w'))
D = os.environ['SC_UNITY'] + '/Data/'; rt = sorted(glob.glob(D + 'NetCoreRuntime/shared/Microsoft.NETCore.App/*'))[-1]; ref = [f for f in glob.glob(rt + '/*.dll') if os.path.basename(f).startswith(('System', 'mscorlib', 'netstandard'))]
src = [BU + '/../tutus/UnityTaklit.cs', BU + '/AnimatorTaklit.cs', BU + '/FilmSim.cs', BU + '/AracFilm.cs', U + '/Assets/SonCephe/Scripts/Runtime/Map/SCJson.cs', U + '/Assets/SonCephe/Scripts/Editor/WebHareket/HareketKurulumu.cs'] + [W + x for x in ('WebKoordinat.cs', 'Silah/TutusVeri.cs', 'Silah/SilahVeri.cs', 'Silah/SilahHareket.cs', 'Savas/DolumEgrisi.cs', 'Arayuz/Sahneler/LobiTutus.cs', 'Arayuz/Sahneler/LobiTutus.Mac.cs')]
src += [W + 'Hareket/' + x + '.cs' for x in 'BicakYolu DurusGecisi ElIsleri EngelBul HareketAdlari HareketAnimator HareketDurumu HareketHizi HareketIK HareketMotoru HareketTemel HareketVeri HavaHareketi KutuDunyasi MerdivenHareketi OyuncuMantigi TirmanPlani UstGovde PozAtalet YurumeEvresi YuruyusHareketi YuzmeHareketi'.split()] + [W + 'Surus/' + x + '.cs' for x in 'AracOturus KapiBinis AracUzay SurusTemel SurusVeri HavaSurus KaraSurus TankSurus SurusYardim SurusDunyasi SurusHizi MotorDevri UcusHesap GovdeYer'.split()] + [W + 'Arac/AracVeri.cs', W + 'Hareket/KameraMotoru.cs', W + 'Surus/AracSilah.cs'] + [subprocess.run(['grep', '-rl', 'static class WebTablo$', W], capture_output=True, text=True).stdout.split()[0]]
dll = CIK + '/film.dll'
if not os.path.exists(dll) or any(os.path.getmtime(f) > os.path.getmtime(dll) for f in src):
    r = subprocess.run([D + 'NetCoreRuntime/dotnet', D + 'DotNetSdkRoslyn/csc.dll', '-noconfig', '-nologo', '-nostdlib+', '-o+', '-langversion:9.0', '-nowarn:1701,1702,0436,0660,0661,0649,0169,0414,0067', f'-out:{dll}'] + ['-r:' + f for f in ref] + src, capture_output=True, text=True)
    if r.returncode: sys.exit(r.stdout)
    json.dump({'runtimeOptions': {'tfm': 'net' + os.path.basename(rt)[:3], 'framework': {'name': 'Microsoft.NETCore.App', 'version': os.path.basename(rt)}}}, open(CIK + '/film.runtimeconfig.json', 'w'))
r = subprocess.run([D + 'NetCoreRuntime/dotnet', dll, ART, CIK, CIK + '/girdi.json', CIK + '/cikti.json'], capture_output=True, text=True); print(r.stdout, r.stderr[-2500:])
if r.returncode: sys.exit(1)
if os.environ.get('YALNIZ'): sys.exit(0) # yalnız ölçüm, çizim verisi yok
# deri: kemikler web eksenine geri çevrilir
def mat(p, q): x, y, z, w = q; return np.array([[1-2*(y*y+z*z), 2*(x*y-z*w), 2*(x*z+y*w), p[0]], [2*(x*y+z*w), 1-2*(x*x+z*z), 2*(y*z-x*w), p[1]], [2*(x*z-y*w), 2*(y*z+x*w), 1-2*(x*x+y*y), p[2]], [0, 0, 0, 1]])
web = lambda v: mat([-v[0], v[1], v[2]], [v[3], -v[4], -v[5], v[6]]); C = json.load(open(CIK + '/cikti.json')); dugum = {b['i']: i for i, b in enumerate(KL)}; out = {}
sk = g.j['skins'][0]; IB = g.al(sk['inverseBindMatrices']).reshape(-1, 4, 4).transpose(0, 2, 1); PR = [p for n in g.j['nodes'] if 'mesh' in n for p in g.j['meshes'][n['mesh']]['primitives']]
def topla(L): of = np.cumsum([0] + [len(v) for v, _ in L]); return np.concatenate([v for v, _ in L]), np.concatenate([i + o for (_, i), o in zip(L, of)])
V, yuz = topla([(g.al(p['attributes']['POSITION']), g.al(p['indices']).astype(int).reshape(-1, 3)) for p in PR]); JO = np.concatenate([g.al(p['attributes']['JOINTS_0']).astype(int) for p in PR]); WE = np.concatenate([g.al(p['attributes']['WEIGHTS_0']) for p in PR]); V4 = np.c_[V, np.ones(len(V))]; out['yuz'] = yuz
SL = {}
for s in {f['silah'] for f in C if f['silah']}: h = K.Glb(f'{ART}/Silah/{s}.glb'); v, i = topla([(h.al(p['attributes']['POSITION']), h.al(p['indices']).astype(int).reshape(-1, 3)) for n in h.j['nodes'] if 'mesh' in n and n['name'] not in ('Drb_Kapak', 'Fisek', 'Drb_RayTak') for p in h.j['meshes'][n['mesh']]['primitives']]); SL[s] = np.c_[v, np.ones(len(v))]; out['yuz_' + s] = i
ust = []
for f in C:
    for n, c in enumerate(f['kare']):
        k0 = web(c['kok']); t = np.linalg.inv(k0); t2 = np.eye(4); t2[:3, 3] = [-k0[0, 3], .15 - k0[1, 3] if k0[1, 3] > 4 else 0, -k0[2, 3]]; yon = np.eye(4); yon[:3, :3] = t[:3, :3] if not f['ad'].startswith('yon_') else np.eye(3); e = yon @ t2
        OL = np.diag([c['olc']] * 3 + [1.]); M = np.stack([web(c['k'][dugum[x]]) @ OL @ IB[q] if x in dugum else np.eye(4) for q, x in enumerate(sk['joints'])]); p = np.einsum('nk,nkij,nj->ni', WE, M[JO], V4); p[:, 3] = 1; a = f"{f['ad']}|{n:02}"; out['g|' + a] = (e @ p.T).T[:, :3].astype('f4')
        if c['silah']: out['s|' + a] = (e @ web(c['silah']) @ OL @ SL[f['silah']].T).T[:, :3].astype('f4')
        if c.get('esya'):
            et, eo = c['esya'][:2]
            if et not in SL: h = K.Glb(f'{ART}/Esya/{et}.glb'); v, i = topla([(h.al(q['attributes']['POSITION']), h.al(q['indices']).astype(int).reshape(-1, 3)) for w in h.j['nodes'] if 'mesh' in w for q in h.j['meshes'][w['mesh']]['primitives']]); SL[et] = np.c_[v, np.ones(len(v))]; out['yuz_' + et] = i
            out['e|' + a] = (e @ web(c['esya'][2:]) @ np.diag([eo, eo, eo, 1.]) @ SL[et].T).T[:, :3].astype('f4')
        ust.append(dict(esya=(c.get('esya') or [None])[0], a=a, t=c['t'], dur=c['dur'], y=c['kok'][1], kok=[-c['kok'][0], c['kok'][1], c['kok'][2]], tas=int(c['kok'][1] > 4)))
out['bilgi'] = np.array(json.dumps(dict(kare=ust, silah={f['ad']: f['silah'] for f in C}, kutu={f['ad']: f.get('kutu') for f in F}))); np.savez(CIK + '/kare.npz', **out)
