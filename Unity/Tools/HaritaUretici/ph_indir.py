# SON CEPHE - Poly Haven (CC0) model/doku indirici. Hesap gerekmez; lisans CC0 (https://polyhaven.com/license).
# kullanım: python3 -I ph_indir.py <hedef_klasör> <model|doku> <çözünürlük 1k|2k> <slug> [slug...]
# Her varlık kendi boş klasörüne iner; indirilenler güvenilmeyen veri sayılır (yalnızca Blender/PIL ile okunur).
import sys, os, json, time, hashlib, urllib.request

UA = 'SonCepheAssetFetcher/1.0'
API = 'https://api.polyhaven.com'


def get(url, binary=False, tries=4):
    for i in range(tries):
        try:
            rq = urllib.request.Request(url, headers={'User-Agent': UA})
            with urllib.request.urlopen(rq, timeout=120) as r:
                d = r.read()
            return d if binary else json.loads(d)
        except Exception as e:
            if i == tries - 1:
                raise
            time.sleep(2 + 3 * i)


def save(url, path, md5=None):
    if os.path.exists(path) and os.path.getsize(path) > 0:
        return 0
    os.makedirs(os.path.dirname(path), exist_ok=True)
    d = get(url, True)
    if md5 and hashlib.md5(d).hexdigest() != md5:
        raise RuntimeError('md5 uyuşmuyor: ' + url)
    with open(path, 'wb') as f:
        f.write(d)
    return len(d)


def model(dst, slug, res):
    f = get(f'{API}/files/{slug}')
    g = f.get('gltf', {})
    res = res if res in g else sorted(g.keys())[0]
    e = g[res]['gltf']
    out = os.path.join(dst, slug)
    n = save(e['url'], os.path.join(out, os.path.basename(e['url'])), e.get('md5'))
    for rel, inc in (e.get('include') or {}).items():
        if '..' in rel or rel.startswith('/'):
            raise RuntimeError('şüpheli yol: ' + rel)
        n += save(inc['url'], os.path.join(out, rel), inc.get('md5'))
    # yaprak/çit gibi saydam modellerde saydamlık ayrı bir haritadadır (glTF'deki jpg renk dokusunda alfa yok)
    for key, v in f.items():
        if 'alpha' in key.lower() or 'opacity' in key.lower():
            e2 = (v.get(res) or {}).get('jpg') or (v.get(res) or {}).get('png')
            if e2:
                n += save(e2['url'], os.path.join(out, 'textures', os.path.basename(e2['url'])), e2.get('md5'))
    return n, res


def texture(dst, slug, res):
    f = get(f'{API}/files/{slug}')
    out = os.path.join(dst, slug); n = 0; got = []
    for key in ('Diffuse', 'nor_gl', 'Rough', 'arm', 'AO', 'Displacement'):
        e = f.get(key, {}).get(res, {})
        e = e.get('jpg') or e.get('png')
        if not e:
            continue
        n += save(e['url'], os.path.join(out, os.path.basename(e['url'])), e.get('md5')); got.append(key)
    return n, ','.join(got)


if __name__ == '__main__':
    dst, kind, res = sys.argv[1:4]
    for s in sys.argv[4:]:
        try:
            n, info = (model if kind == 'model' else texture)(dst, s, res)
            print(f'{s}: {n/1e6:.1f} MB ({info})', flush=True)
        except Exception as ex:
            print(f'{s}: HATA {ex}', flush=True)
        time.sleep(0.3)
