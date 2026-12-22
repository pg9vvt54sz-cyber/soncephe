# tutus_unity.json (tarayıcı silah uzayı) -> Unity'nin JsonUtility ile okuyabildiği düz şema, Unity prefab uzayında.
#  - Unity'de +X sağdır (tarayıcıda +X sol): konum (-x, y, z), dönüş (x, -y, -z, w); kutularda x için min/max yer değiştirir.
#  - Prefab kökü kabza noktasındadır (kılıf/sırt yuvaları ve eski kod böyle varsayar): bütün konumlardan kabza çıkarılır.
#  - Dönüşler dinlenme pozundan farktır: kemik = silahDönüşü × fark × dinlenme(karakter kökü uzayı).
# kullanım: python unity_aktar.py tutus_unity.json <Unity>/Assets/SonCephe/Data/Tutus/tutus_unity.json
import json, sys
d = json.load(open(sys.argv[1]))
Q = lambda q: [q[0], -q[1], -q[2], q[3]]
out = {'silahlar': [], 'karakterler': [], 'eller': []}
KABZA = {}
for ad, s in d['silah'].items():
    kb = s['kabza']; KABZA[ad] = kb
    P = lambda v, kb=kb: [round(-(v[0] - kb[0]), 5), round(v[1] - kb[1], 5), round(v[2] - kb[2], 5)]
    def kutu(b, P=P):
        a, c = P(b[0]), P(b[1]); return [min(a[i], c[i]) for i in range(3)], [max(a[i], c[i]) for i in range(3)]
    kmin, kmax = kutu(s['kutu'])
    e = dict(ad=ad, tur=s['tur'], gorunenAd=s['ad'], namlu=P(s['muz']), nisangahY=round(s['gez'] - kb[1], 5), kutuMin=kmin, kutuMax=kmax,
             dipcikVar=bool(s.get('dip')), dipcik=P(s['dip']) if s.get('dip') else [0, 0, 0], tetikVar=bool(s.get('tetik')), tetik=P(s['tetik']) if s.get('tetik') else [0, 0, 0],
             kovanVar=bool(s.get('kovan')), kovan=P(s['kovan']) if s.get('kovan') else [0, 0, 0], sarjorVar=bool(s.get('sar')), sarjorMin=[0, 0, 0], sarjorMax=[0, 0, 0])
    if s.get('sar'): e['sarjorMin'], e['sarjorMax'] = kutu(s['sar'])
    out['silahlar'].append(e)
for ad, k in d['kar'].items():
    y = k['yuz']; n, m = y['n'], y['m']; z = y['z']
    on = [round(z[j * n + (n - 1 - i)], 4) for j in range(m) for i in range(n)]      # x aynalanır: sütunlar ters
    # dinlenme pozunda el + 15 parmak ekleminin konumu (karakter kökü uzayı): Unity'deki modelin aynı pozda olduğu testle doğrulanır
    kem = {yan: [c for b in k['kemik'][yan].values() for c in (-b['p'][0], b['p'][1], b['p'][2])] for yan in ('Right', 'Left')}
    out['karakterler'].append(dict(ad=ad, cep=[-k['cep'][0], k['cep'][1], k['cep'][2]], goz=[-k['goz'][0], k['goz'][1], k['goz'][2]], ustKol=k['kol'][0], onKol=k['kol'][1], omuz=k['omuz'],
                                   onX0=round(-(y['x0'] + (n - 1) * y['a']), 5), onY0=y['y0'], onHucre=y['a'], onSutun=n, onSatir=m, on=on, sagElKemik=kem['Right'], solElKemik=kem['Left']))
bos = dict(gecerli=False, p=[0, 0, 0], r=[0, 0, 0, 1], x=[], d=[])
for anahtar, e in d['el'].items():
    kar, silah = anahtar.split('|'); kb = KABZA[silah]; o = dict(karakter=kar, silah=silah)
    for y in 'RLM':
        h = e.get(y)
        o[y] = dict(gecerli=True, p=[round(-(h['p'][0] - kb[0]), 5), round(h['p'][1] - kb[1], 5), round(h['p'][2] - kb[2], 5)], r=Q(h['r']),
                    x=[c for q in h['x'] for c in Q(q)], d=[c for q in h.get('d', []) for c in Q(q)]) if h else bos
    out['eller'].append(o)
json.dump(out, open(sys.argv[2], 'w'), ensure_ascii=False, separators=(',', ':'))
print('silah', len(out['silahlar']), 'karakter', len(out['karakterler']), 'tutuş', len(out['eller']))
