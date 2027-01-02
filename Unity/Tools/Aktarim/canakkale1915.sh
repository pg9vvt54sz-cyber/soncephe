#!/usr/bin/env bash
# SON CEPHE – Çanakkale 1915'in web'den Unity'ye bütün aktarımı, tek komut. Web dosyaları (web/ ve sunucu/) değiştikçe yeniden koşulur; kaynağı değişmeyen iş atlanır.
#   bash Unity/Tools/Aktarim/canakkale1915.sh [--hepsi]
# SC_WEB: web klasörü (varsayılan: bu deponun web/'i; yanında sunucu/ durur) · SC_OLCUM=olcum.json: mantik/ sınamalarının (SiperTesti, OtTesti) web tarafı da yazılır
# Sıra: çarpışma ve arazi verisi, katalog satırı, taramalı tankın boyası → tüneller, nesneler ve dokular, siper bölgeleri, mini harita → 4096 piksellik büyük harita → artık dosyalar silinir → .meta → kaynak denetimi.
# ~10 dk sürer (başsız tarayıcı). Sayı ayarı değişen gölgelendiriciler (zemin52.js, gok52.js, siperciz52.js, cnk1915.js, ayakizi126.js) ve oynanış (gemi1915.js, roket1915.js, nisan15.js, havan56.js, obus56.js) aktarılmaz; elle taşınır: betik sonunda hangilerinin değiştiği yazılır.
set -euo pipefail
{ # bütün betik önce okunur: koşarken dosyası değişirse bozulmaz
BU="$(cd "$(dirname "$0")" && pwd)"; UNITY="$(cd "$BU/../.." && pwd)"; DEPO="$(cd "$UNITY/.." && pwd)"; export SC_WEB="${SC_WEB:-$DEPO/web}"; HEPSI="${1:-}"
[ -f "$SC_WEB/harita/canakkale.json" ] && [ -f "$SC_WEB/../sunucu/harita.js" ] || { echo "web ya da sunucu klasörü bulunamadı: $SC_WEB"; exit 1; }
# iki kopya (web/harita, sunucu/buyuk) aynı olmalıdır: çarpışma sunucununkinden, görüntü web'inkinden çıkar
for u in json bin; do cmp -s "$SC_WEB/harita/canakkale.$u" "$SC_WEB/../sunucu/buyuk/canakkale.$u" || { echo "HATA: canakkale.$u web ile sunucuda farklı"; exit 1; }; done
elle() { python3 - "$SC_WEB" "$BU/kayit/canakkale1915_elle.json" "$1" <<'P'
import hashlib, json, os, sys
K = {'zemin52.js': 'SCZemin.hlsl, SC_HaritaArazi', 'siperciz52.js': 'SC_HaritaSiper, SC_HaritaSiperKesme, SC_HaritaTel', 'gok52.js': 'SC_HaritaGok, SC_HaritaToz, IsikHesap.cs', 'cnk1915.js': 'SC1915.hlsl, SC_Harita*1915, Sahne1915.cs, Ot1915.cs', 'deniz.js': 'SC_HaritaSu', 'ayakizi126.js': 'SC_HaritaToz (_AYAK), YakinAkisi.cs', 'bolge.js': 'Ag/Bolge.cs, SC_BolgeDuvari',
     'gemi1915.js': 'Surus/Gemiler.cs, GemiHesap.cs, GemiKopugu.cs, SC_HaritaKopuk1915, Arayuz/Mac/GemiEkrani.cs', 'parca15.js': 'Harita/Parca1915.cs', 'roket1915.js': 'Surus/Roketler.cs, RoketHesap.cs, AgirEller.cs', 'nisan15.js': 'Surus/Nisan15.cs, Arayuz/Mac/DurbunEkrani.cs', 'havan56.js': 'Surus/AgirSilahlar.cs, AgirHesap.cs', 'obus56.js': 'Surus/AgirSilahlar.cs, AgirHesap.cs'}
y = {a: hashlib.sha1(open(os.path.join(sys.argv[1], a), 'rb').read()).hexdigest()[:16] for a in K if os.path.exists(os.path.join(sys.argv[1], a))}
if sys.argv[3] == 'yaz': json.dump(y, open(sys.argv[2], 'w'), indent=1); print('özetler kaydedildi'); sys.exit()
e = json.load(open(sys.argv[2])) if os.path.exists(sys.argv[2]) else {}; d = [a for a in y if e.get(a) != y[a]]
print('elle taşınan kaynaklar: ' + ('değişmedi' if not d else 'DEĞİŞTİ → ' + ' · '.join(f'{a} ({K[a]})' for a in d)))
P
}
if [ "$HEPSI" = --tasindi ]; then elle yaz; exit 0; fi
ESKI="$(mktemp)"; trap 'rm -f "$ESKI"' EXIT
{ cat "$BU/kayit/is_canakkale.json" 2>/dev/null || echo '{"is":{}}'; echo; git -C "$DEPO" show HEAD:Unity/Tools/Aktarim/kayit/is_canakkale.json 2>/dev/null || true; } > "$ESKI"
cd "$BU"
node is_harita_veri.mjs canakkale $HEPSI
node katalog.mjs canakkale
node tank_haki.mjs
node is_canakkale.mjs tunel nesne siper mini $HEPSI
node is_harita_net.mjs canakkale
python3 - "$ESKI" "$BU/kayit" "$UNITY/Assets/SonCephe/Art/Web" <<'P'
# önceki aktarımın yazıp artık hiçbir iş kolunun yazmadığı dosyalar (.meta'larıyla) silinir
import glob, json, os, re, sys
eski = set(re.findall(r'"((?:Veri|Dokular|Harita)/[^"]+)"', open(sys.argv[1], encoding='utf-8').read())); simdi = set()
for f in glob.glob(sys.argv[2] + '/*.json'): simdi |= set(re.findall(r'"((?:[A-Z]\w*)/[^"]+)"', open(f, encoding='utf-8').read()))
ad = {re.sub(r'\.\w+$', '', os.path.basename(x)): x for x in eski - simdi}
for kok, _, L in os.walk(sys.argv[3]):  # bir tablo, malzeme ya da model adını anıyorsa dokunulmaz
    for d in L:
        if ad and d.endswith(('.json', '.mat', '.asset', '.prefab', '.glb')):
            s = open(os.path.join(kok, d), encoding='latin-1').read()
            for a in [a for a in ad if a in s]: del ad[a]
n = 0
for x in ad.values():
    for u in ('', '.meta'):
        p = os.path.join(sys.argv[3], x) + u
        if os.path.exists(p): os.remove(p); n += not u
print('artık dosya silindi:', n)
P
python3 "$UNITY/Tools/Derleme/meta_uret.py"
elle bak   # sayıları elle taşıdıktan sonra: bash canakkale1915.sh --tasindi
python3 "$UNITY/Tools/Derleme/kaynak_denetimi.py"
exit 0; }
