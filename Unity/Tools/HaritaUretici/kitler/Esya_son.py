# SON CEPHE - kit kayıt dosyasına (kit_<Kit>.json) model başına yazar / lisans / kaynak adresi ekler.
# ph_kit.py yalnız slug yazıyor; ORTAK.md her model için yazar + lisans istiyor. Poly Haven kataloğundan (models.json) okunur.
# "Esya" ve "Bitki" kitleri için kullanılır (slug alanı Poly Haven slug'ı; "kaynak_slug" varsa o kullanılır).
# kullanım: python3 -I Esya_son.py <kit_<Kit>.json> <S/ph/models.json>
import sys, json

p, cat = sys.argv[1], json.load(open(sys.argv[2], encoding='utf-8'))
man = json.load(open(p, encoding='utf-8'))
eksik = []
for ad, e in man['models'].items():
    slug = e.get('kaynak_slug') or e['slug']
    c = cat.get(slug)
    if c is None:
        eksik.append(f'{ad}: {slug}'); continue
    yz = ', '.join((c.get('authors') or {}).keys())
    e['author'] = yz
    e['licence'] = 'CC0'
    e['url'] = f'https://polyhaven.com/a/{slug}'
    e['notes'] = f'Poly Haven "{slug}" ({yz}), CC0'
json.dump(man, open(p, 'w', encoding='utf-8'), indent=1, ensure_ascii=False)
print('yazar eklendi:', len(man['models']) - len(eksik), 'model;', 'katalogda yok:', eksik)
