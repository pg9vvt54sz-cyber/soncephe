# SON CEPHE - yeni şehir (v2) varlıklarını Unity projesine aktarır:
#   1) Kit FBX + doku atlasları  ->  Assets/SonCephe/Art/Map/Kitler/<Kit>/
#   2) Tek kayıt                 ->  Assets/SonCephe/Art/Map/Kitler/_kitler.json  (SCSehirKurucu okur)
#   3) Fotoğraf doku setleri     ->  Assets/SonCephe/Art/Map/Textures/Foto_<Ad>_*.{jpg,png}
#                                    + _map_materials.json'a "Foto_<Ad>" anahtarları (var olanlara dokunulmaz)
# kullanım: python3 -I sehir_kit_aktar.py <ph_out_klasoru> <fbx_denetim.json> <hizalama.json> <bulut_bilgi.json> <kitveri.js>
#   fbx_denetim.json : Blender ile okunan FBX içerikleri (nesne adları, üçgen sayıları)
#   hizalama.json    : web (three.js) uzayı ile Unity FBX uzayı arasındaki ölçek/dönüş uyumu (model başına)
# Dosya silmez; aynı adlı hedefi yalnızca içerik farklıysa yeniden yazar.
import sys, os, json, shutil, filecmp

A = '/home/user/SonCephe/Assets/SonCephe/Art/Map'
KITLER = ['Agac', 'Askeri', 'Bitki', 'Doga', 'Esya', 'Mobilya', 'Sokak', 'Yikinti']
LEVHA = ['P_Levha_Dur', 'P_Levha_Hiz', 'P_Levha_Park', 'P_Levha_Yaya']


def kopya(src, dst):
    if os.path.exists(dst) and filecmp.cmp(src, dst, shallow=False):
        return 0
    shutil.copyfile(src, dst)
    return 1


def r3(v):
    return [round(float(x), 3) for x in v]


def main():
    ph, fden, fhiz, fbil, fkv = sys.argv[1:6]
    den = json.load(open(fden)); hiz = json.load(open(fhiz)); bil = json.load(open(fbil))
    t = open(fkv, encoding='utf-8').read(); i = t.index('export const KITV = ') + len('export const KITV = ')
    kitv, _ = json.JSONDecoder().raw_decode(t[i:])
    sehir = json.load(open(A + '/Duzen/sehir_duzeni.json', encoding='utf-8'))
    kullanim = {k: len(v) for k, v in sehir['ornek'].items()}
    kayit = {'surum': 1,
             'aciklama': 'Şehir v2 model kaydı. Yollar Assets/SonCephe/Art/Map klasörüne göredir. Unity yerel uzayı; web (three.js) yerel uzayı bunun X aynasıdır.',
             'kitler': {}, 'modeller': {}}
    say = {'fbx': 0, 'doku': 0, 'foto': 0}

    # ---- 1) kitler
    for kit in KITLER:
        kj = json.load(open(f'{ph}/{kit}/kit_{kit}.json', encoding='utf-8'))
        hedef = f'{A}/Kitler/{kit}'; os.makedirs(hedef, exist_ok=True)
        kopya(f'{ph}/{kit}/kit_{kit}.json', f'{hedef}/kit_{kit}.json')
        for f in sorted(os.listdir(f'{ph}/{kit}/unity/Textures')):
            kopya(f'{ph}/{kit}/unity/Textures/{f}', f'{hedef}/{f}'); say['doku'] += 1
        tex = kj['textures']
        kayit['kitler'][kit] = {
            'klasor': f'Kitler/{kit}', 'mat': kj['mat'], 'alfa': bool(kj.get('alfa')), 'alfa_esik': kj.get('alfa_esik', 0.5),
            # Ağaç kitinde yapraklar iki yönlü geometridir (tek yüz yeter); Bitki kartları çift yüzlü çizilir
            'cift_yuzlu': bool(kj.get('cift_yuzlu', kit == 'Bitki')),
            'baseColor': tex['baseColor'], 'normal': tex['normal'], 'ms': tex['ms'], 'lisans': kj.get('lisans', 'CC0')}
        models = kj['models']; models = list(models.values()) if isinstance(models, dict) else models
        by = {m['name']: m for m in models}
        for f in sorted(os.listdir(f'{ph}/{kit}/unity/Proplar')):
            if not f.endswith('.fbx'): continue
            ad = f[:-4]; src = f'{ph}/{kit}/unity/Proplar/{f}'
            nes = {k: v for k, v in den[src].items() if 'v' in v}
            if not nes.get(ad + '_LOD0') or nes[ad + '_LOD0']['t'] == 0:
                raise SystemExit(f'BOŞ FBX: {src}')
            kopya(src, f'{hedef}/{f}'); say['fbx'] += 1
            m = by.get(ad)
            l0 = nes[ad + '_LOD0']
            # Blender (x,y,z) -> Unity (-x, z, -y)
            mn = [-l0['mx'][0], l0['mn'][2], -l0['mx'][1]]; mx = [-l0['mn'][0], l0['mx'][2], -l0['mn'][1]]
            if m:
                b = m['bounds_unity']; mn = [min(b[0][k], b[1][k]) for k in range(3)]; mx = [max(b[0][k], b[1][k]) for k in range(3)]
            col = (m or {}).get('col') or ('box' if ad + '_COL' in nes else 'none')
            e = {'ad': ad, 'kit': kit, 'tur': 'kit', 'fbx': f'Kitler/{kit}/{f}', 'mat': (m or {}).get('mat', kj['mat']),
                 'cat': (m or {}).get('cat', ''), 'sinir': [r3(mn), r3(mx)], 'boy': r3([mx[k] - mn[k] for k in range(3)]),
                 'col': col, 'lod': [s for s in ('_LOD0', '_LOD1', '_LOD2') if ad + s in nes],
                 'col_ag': ad + '_COL' if ad + '_COL' in nes else None,
                 'tris': {s[1:]: nes[ad + s]['t'] for s in ('_LOD0', '_LOD1', '_LOD2', '_COL') if ad + s in nes},
                 'web_olcek': 1.0, 'sehirde': kullanim.get(ad, 0)}
            if m and m.get('lights'):
                li = m['lights'][0]; e['isik'] = {'pos': r3(li['pos']), 'menzil': li.get('range', 16), 'siddet': li.get('intensity', 1.0)}
            if col == 'capsule' and m:
                gm = m.get('govde_merkez_unity', [0, 0, 0]); h = m.get('govde_h') or (mx[1] - mn[1])
                e['kapsul'] = {'r': round(m.get('govde_r') or kitv.get(ad, {}).get('r', 0.25), 3), 'h': round(h, 3), 'merkez': r3([gm[0], h / 2, gm[2]])}
            # web'deki görünürlük sınıfı (sehir.js model()): 0 küçük ayrıntı, 1 orta, 2 büyük
            enb = max(e['boy'])
            e['gor'] = 0 if kit == 'Mobilya' or enb < 1.0 else 2 if kit != 'Sokak' and (enb >= 6 or (kit == 'Yikinti' and enb >= 3.2)) else 1
            if m is None: e['not'] = 'kit kaydında yok; ölçüler FBX içeriğinden'
            kayit['modeller'][ad] = e

    # ---- Tripo ve ZIP modelleri (FBX'ler zaten projede)
    for ad, m in sehir['model'].items():
        if m['kit'] != 'tripo': continue
        b = bil[ad]; zipm = '/Art/Models/' in b['fbx']
        mn = [-b['fbx_mx'][0], b['fbx_mn'][2], -b['fbx_mx'][1]]; mx = [-b['fbx_mn'][0], b['fbx_mx'][2], -b['fbx_mn'][1]]
        s = hiz[ad]['olcek']; s = 1.0 if abs(s - 1) < 0.012 else round(s, 3)
        e = {'ad': ad, 'kit': 'Tripo', 'tur': 'zip' if zipm else 'tripo',
             'fbx': None if zipm else f'Tripo/{ad}/{ad}.fbx', 'mat': None if zipm else 'T_' + ad,
             'sinir': [r3(mn), r3(mx)], 'boy': r3([mx[k] - mn[k] for k in range(3)]), 'col': 'mesh',
             'lod': ['_LOD0', '_LOD1', '_LOD2'], 'col_ag': None if zipm else ad + '_COL',
             'web_olcek': s, 'web_boy': m['boy'], 'gor': 2, 'sehirde': kullanim.get(ad, 0),
             'hizalama': {'yaw_fark_derece': hiz[ad]['yaw'], 'olcek': hiz[ad]['olcek'], 'ort_sapma_m': hiz[ad]['hata_m']}}
        if zipm: e['not'] = 'Art/Models altındaki ZIP modeli; prefab: SCPrefabBuilder.PropPrefabPath'
        kayit['modeller'][ad] = e

    # ---- prosedürel trafik levhaları (FBX yok; SCSehirKurucu ağ üretir: 2,3 m direk + 0,62 m levha, yüz yerel +Z)
    kayit['kitler']['Levha'] = {'klasor': None, 'mat': 'Sehir_Levha', 'alfa': True, 'alfa_esik': 0.5, 'cift_yuzlu': False, 'prosedurel': True}
    for k, ad in enumerate(LEVHA):
        kayit['modeller'][ad] = {'ad': ad, 'kit': 'Levha', 'tur': 'prosedurel', 'fbx': None, 'mat': 'Sehir_Levha', 'atlas_sira': k,
                                 'sinir': [[-0.31, 0.0, -0.03], [0.31, 2.73, 0.036]], 'boy': [0.62, 2.73, 0.066], 'col': 'capsule',
                                 'kapsul': {'r': 0.05, 'h': 2.3, 'merkez': [0, 1.15, 0]}, 'lod': [], 'col_ag': None, 'web_olcek': 1.0, 'gor': 1,
                                 'sehirde': kullanim.get(ad, 0)}

    eksik = [ad for ad in sehir['ornek'] if ad not in kayit['modeller']]
    if eksik: raise SystemExit('kayıtta karşılığı olmayan örnek adları: ' + ', '.join(eksik))
    json.dump(kayit, open(A + '/Kitler/_kitler.json', 'w', encoding='utf-8'), indent=1, ensure_ascii=False)

    # ---- 3) fotoğraf dokuları
    dj = json.load(open(f'{ph}/Dokular/dokular.json', encoding='utf-8'))
    reg_yol = A + '/Textures/_map_materials.json'
    reg = json.load(open(reg_yol, encoding='utf-8')); once = json.dumps(reg, sort_keys=True)
    eklenen = 0
    for ad, v in dj['unity'].items():
        yeni = {}
        for f in v['dosyalar']:
            kopya(f'{ph}/Dokular/unity/{f}', f'{A}/Textures/Foto_{f}'); say['foto'] += 1
            yeni['baseColor' if '_BaseColor' in f else 'normal' if '_Normal' in f else 'ms'] = 'Foto_' + f
        eski = reg.get(ad, {})
        yeni.update({'tile_m': v['tile_m'], 'tint': [1, 1, 1], 'kind': eski.get('kind', 'opaque'),
                     'notes': f"fotoğraf dokusu (Poly Haven CC0: {', '.join(v['kaynak'])}); '{ad}' setinin karşılığı", 'yerine': ad})
        if reg.get('Foto_' + ad) != yeni:
            reg['Foto_' + ad] = yeni; eklenen += 1
    # var olan anahtarlar değişmedi mi
    kontrol = {k: v for k, v in reg.items() if not k.startswith('Foto_')}
    assert json.dumps(kontrol, sort_keys=True) == json.dumps({k: v for k, v in json.loads(once).items() if not k.startswith('Foto_')}, sort_keys=True)
    if eklenen:
        json.dump(reg, open(reg_yol, 'w', encoding='utf-8'), indent=1, ensure_ascii=False)
    kopya(f'{ph}/Dokular/dokular.json', A + '/Textures/_foto_dokular.json')
    tur = {}
    for e in kayit['modeller'].values(): tur[e['tur']] = tur.get(e['tur'], 0) + 1
    print('SONUC', json.dumps({'kopyalanan': say, 'kayit_model': len(kayit['modeller']), 'tur': tur, 'foto_anahtar': len(dj['unity']), 'yeni_anahtar': eklenen,
                               'web_olcek': {k: v['web_olcek'] for k, v in kayit['modeller'].items() if v['web_olcek'] != 1.0}}, ensure_ascii=False))


main()
