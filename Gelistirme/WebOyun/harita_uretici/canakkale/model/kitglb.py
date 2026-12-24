# SiperKit.glb: bütün kit parçaları tek dosyada. Düğüm: <Ad> > <Ad>_LOD0/1/2; malzemeler kit / toprak / kesme / isik
import sys, importlib, json
from parca import *
MODUL = [m for m in ('kit1', 'kit2', 'kit3', 'kit4', 'kit5') if os.path.exists(f'{KOK}/kod/{m}.py')]
def jpg(ad, b=2048, kal=90):
    a, c = f'{KOK}/ara/{ad}.png', f'{KOK}/ara/{ad}.jpg'
    if not os.path.exists(c) or os.path.getmtime(c) < os.path.getmtime(a): im = Image.open(a).convert('RGB'); im = im.resize((im.width // 2, im.height // 2), Image.LANCZOS) if im.width > 1024 and ad.endswith('_n') else im; im.save(c, quality=kal)
    return c
def yaz(cik='SiperKit'):
    g = Glb(); kd, kn, td, tn = (g.doku(jpg(a)) for a in ('kit_d', 'kit_n', 'toprak_d', 'toprak_n')); se = g.doku(KOK + '/ara/kesme_d.png'); sn = g.doku(jpg('kesme_n'))
    M = [g.malzeme('kit', kd, kn, None, .88, 0.), g.malzeme('toprak', td, tn, None, .97, 0.), g.malzeme('kesme', se, sn, None, .85, 0., kes=.42, cift=True), g.malzeme('isik', se, None, None, .4, 0., isik=((1., .92, .80), se)), g.malzeme('metal', g.doku(jpg('metal_d')), g.doku(jpg('metal_n')), None, .62, .25), g.malzeme('ot', se, sn, None, .95, 0., kes=.42), g.malzeme('teluzak', se, None, None, 1., 0., saydam=True)]; B = {}
    for mod in MODUL:
        m = importlib.import_module(mod)
        for ad, k in m.KITLER.items():
            n = g.dugum(ad); kay = dict(tur=k['bilgi'].get('tur'), lod=[f'{ad}_LOD{d}' for d in range(len(k['lod']))], ucgen=[])
            for d in range(len(k['lod'])):
                p = m.pis(ad, d); me, u = g.ag(f'{ad}_LOD{d}', [(P, N, U, C, M[i]) for P, N, U, C, i in bol(p)]); g.dugum(f'{ad}_LOD{d}', me, ata=n); kay['ucgen'].append(u)
                if d == 0: kay['kutu'] = [[round(float(x), 3) for x in p[0].min(0)], [round(float(x), 3) for x in p[0].max(0)]]; kay['malzeme'] = [['kit', 'toprak', 'kesme', 'isik', 'metal', 'ot', 'teluzak'][i] for i in np.unique(p[4])]
            B[ad] = kay
    json.dump(B, open(KOK + '/ara/kit_olcu.json', 'w'), ensure_ascii=False); print(len(B), 'model', g.yaz(f'{KOK}/ham/{cik}.glb') // 1024, 'KB')
if __name__ == '__main__': yaz()
