# SON CEPHE - kit manifestine kaynak kaydı: ph_kit.py her modele 'Poly Haven "<slug>" (CC0)' yazar;
# OpenGameArt kaynaklı kitlerde gerçek kaynak sayfası / yazar / lisans bu betikle işlenir (ph_kit.py'den SONRA çalıştırılır).
# kullanım: python -I OGA_kayit.py <kit_X.json> <X_kaynak.json>
#   X_kaynak.json: {"lisans": "...", "dokular": [...], "varsayilan": {"url","yazar","lisans","not"}, "slug": {"<slug>": {...}}}
import sys, json

man_yol, kay_yol = sys.argv[1], sys.argv[2]
man = json.load(open(man_yol, encoding='utf-8')); kay = json.load(open(kay_yol, encoding='utf-8'))
var = kay.get('varsayilan', {})
for ad, m in man['models'].items():
    k = dict(var); k.update(kay.get('slug', {}).get(m.get('slug', ''), {}))
    if not k.get('url'):
        raise SystemExit(f'{ad}: kaynak kaydı yok ({m.get("slug")})')
    m['kaynak'] = {'url': k['url'], 'yazar': k['yazar'], 'lisans': k['lisans']}
    m['notes'] = f'OpenGameArt "{k["baslik"]}" - {k["yazar"]} ({k["lisans"]}) {k["url"]}' + ('; ' + k['not'] if k.get('not') else '')
man['lisans'] = kay['lisans']
if kay.get('dokular'):
    man['dokular'] = kay['dokular']
json.dump(man, open(man_yol, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
print('kaynak kaydı yazıldı:', man_yol, len(man['models']), 'model')
