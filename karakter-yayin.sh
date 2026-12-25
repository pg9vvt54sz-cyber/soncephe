#!/usr/bin/env bash
# Mevcut Son Cephe kurulumunu günceller. Özel eşleştirmeleri standart girdiden JSON olarak alır.
set -euo pipefail
cd "$(dirname "$0")"
hedef=/opt/soncephe
veri="$hedef/sunucu/veri"
izin="$veri/karakter-sahipleri.json"
[[ $EUID == 0 && -f "$hedef/sunucu/server.js" && -d "$veri" ]] && id soncephe >/dev/null || {
  echo 'Mevcut Son Cephe kurulumu veya root yetkisi bulunamadı.' >&2
  exit 1
}
[[ ! -e .git ]] || { echo 'Git arşivinden çalıştırın.' >&2; exit 1; }
exec 9>/run/lock/soncephe-karakter.lock
flock -n 9 || { echo 'Başka bir güncelleme çalışıyor.' >&2; exit 1; }
surum=$(cat uygulama/surum.txt)
eski=$(cat "$hedef/uygulama/surum.txt" 2>/dev/null || true)
[[ "$(printf '%s\n' "$eski" "$surum" | sort -V | tail -1)" == "$surum" ]] || {
  echo "Daha yeni sürüm kurulu ($eski). Kurulum durdu." >&2; exit 1
}
alan=$(awk '/^[[:alnum:].-]+[[:space:]]+\{/ {print $1; exit}' /etc/caddy/soncephe.caddy 2>/dev/null || true)
if [[ -z "$alan" ]]; then
  read -rp 'Oyun alan adını yaz. Yalnız IP kullanıyorsan IP yaz. ' alan </dev/tty
fi
if [[ "$alan" == IP ]]; then alan=""
elif [[ ! "$alan" =~ ^[[:alnum:]][[:alnum:].-]*\.[[:alnum:]-]+$ ]]; then
  echo 'Alan adını kontrol et.' >&2; exit 1
fi
tmp=$(mktemp -d)
trap 'rm -rf -- "$tmp"' EXIT
cat > "$tmp/karakter-sahipleri.json"
node sunucu/testler/karakter59.cjs
DATA_DIR="$tmp" node - "$izin" <<'JS'
const fs = require('fs'), assert = require('assert/strict'), crypto = require('crypto');
const kar = require('./sunucu/kar55.js'), eski = process.argv[2];
const yeni = JSON.parse(fs.readFileSync(process.env.DATA_DIR+'/karakter-sahipleri.json'));
const adlar = ['Ali','Askim','Ahu','Aysun','Kumru'];
assert.deepEqual(Object.keys(yeni).sort(), adlar.sort());
for (const ad of adlar) {
  if (kar.ozelKar(yeni[ad]) !== ad) throw Error('Yetki hatası '+ad);
}
if (fs.existsSync(eski)) {
  const onceki = JSON.parse(fs.readFileSync(eski));
  for (const [ad,id] of Object.entries(onceki)) {
    if (yeni[ad] !== id) throw Error('Mevcut yetki farklı, değiştirilmedi. '+ad);
  }
}
const paket = require('./web/paket.json');
assert.equal(paket.ad, fs.readFileSync('uygulama/surum.txt','utf8').trim());
for (const ad of ['mj/Kumru.glb','img/esya/kar_kumru.webp']) {
  const b = fs.readFileSync('web/'+ad);
  assert.equal(crypto.createHash('sha256').update(b).digest('hex'),paket.dosyalar[ad][1]);
}
JS
if [[ -f "$izin" ]]; then
  install -d -m 700 "${hedef}_yedek"
  install -m 600 "$izin" "${hedef}_yedek/karakter-$(date +%Y%m%d-%H%M%S).json"
fi
yeni=$(mktemp "$veri/.karakter-XXXXXX")
install -o soncephe -g "$(id -gn soncephe)" -m 600 "$tmp/karakter-sahipleri.json" "$yeni"
mv -fT "$yeni" "$izin"
TARGET="$hedef" bash kurulum.sh "$alan" </dev/null
kontrol() {
  curl -fsS --max-time 12 "$1/api/durum" | node -e '
    const r=JSON.parse(require("fs").readFileSync(0,"utf8")), p=require("./web/paket.json");
    if (!r.ok || r.pk?.ad!==p.ad || r.pk?.id!==p.surum) throw Error("Canlı sürüm doğrulanamadı");
  '
  curl -fsS --max-time 25 "$1/mj/Kumru.glb" | cmp - web/mj/Kumru.glb
}
kontrol http://127.0.0.1:8080
if [[ -n "$alan" ]]; then kontrol "https://$alan"; fi
echo "Son Cephe $surum yayında. Kumru modeli ve yetki dosyası doğrulandı."
