# SON CEPHE - "Esya" kiti için Poly Haven kaynaklarının hazırlanması (Blender gerekmez).
# Bazı Poly Haven dosyalarında aynı mesh birden çok düğümde kullanılıyor (ör. old_military_crate a/b kopyaları,
# flood_lights setindeki lambalar); ph_kit.py bunlarda "multi user" hatası verir. Bu betik yalnız istenen
# düğümleri sahnede bırakan bir .gltf kopyası + .bin + textures klasörünü <hedef>/<slug>/ altına yazar.
# Kit json'u verilirse, hazırlık gerektirmeyen diğer slug'lar hedefe sembolik bağ olarak eklenir; böylece
# ph_kit.py tek kaynak kökü (hedef) ile çalıştırılabilir.
# kullanım: python3 -I Esya_hazirla.py <kaynak_kök> <hedef_kök> [kit.json]
import sys, os, json, glob, shutil

SEC = {
    # kapalı sandık (a kopyası); üstündeki bez örtü (cloth) alınmıyor
    'old_military_crate': ['old_military_crate_a', 'old_military_crate_latch_a', 'old_military_crate_lid_a', 'old_military_crate_loop_a'],
    # ayaklı tek projektör (kablo yok: UV'si 0..1 dışına taşıyor)
    'flood_lights': ['flood_lights_standing_single_bar', 'flood_lights_standing_single_light',
                     'flood_lights_standing_single_stand', 'flood_lights_standing_single_support'],
}


def main():
    src, dst = sys.argv[1], sys.argv[2]
    for slug, keep in SEC.items():
        g = glob.glob(os.path.join(src, slug, '*.gltf'))
        if not g:
            print('kaynak yok', slug); continue
        d = os.path.join(dst, slug)
        if os.path.isdir(d):
            shutil.rmtree(d)
        shutil.copytree(os.path.join(src, slug), d)
        p = os.path.join(d, os.path.basename(g[0]))
        j = json.load(open(p, encoding='utf-8'))
        nodes = j['nodes']
        idx = [i for i, n in enumerate(nodes) if n.get('name') in keep]
        missing = set(keep) - {nodes[i].get('name') for i in idx}
        if missing:
            print('UYARI', slug, 'bulunamadı:', sorted(missing))
        for i in idx:
            nodes[i].pop('children', None)
        child = {c for n in nodes for c in n.get('children', [])}
        if any(i in child for i in idx):
            print('UYARI', slug, 'seçilen düğümlerin ebeveyni var; dönüşümleri kontrol et')
        # Blender sahnede olmayan düğümleri de içe aktarıyor; bu yüzden düğüm listesi de daraltılır
        j['nodes'] = [nodes[i] for i in idx]; nodes = j['nodes']; idx = list(range(len(nodes)))
        j.pop('animations', None); j.pop('skins', None)
        for s in j['scenes']:
            s['nodes'] = idx
        # aynı mesh iki seçili düğümde kullanılıyorsa bildir
        ms = [nodes[i].get('mesh') for i in idx]
        if len(ms) != len(set(ms)):
            print('UYARI', slug, 'seçilen düğümler mesh paylaşıyor')
        json.dump(j, open(p, 'w', encoding='utf-8'))
        print('OK', slug, len(idx), 'düğüm ->', d)
    if len(sys.argv) > 3:
        for m in json.load(open(sys.argv[3], encoding='utf-8'))['models']:
            slug = m['slug']; d = os.path.join(dst, slug)
            if slug in SEC or os.path.lexists(d):
                continue
            os.symlink(os.path.abspath(os.path.join(src, slug)), d)


main()
