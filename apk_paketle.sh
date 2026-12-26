#!/usr/bin/env bash
# SON CEPHE – Android (APK) ve iPhone (imzasız IPA) uygulamasını bu sunucuda hazırlar: hazır kabuk (uygulama/kabuk/android.kabuk) + güncel oyun + sunucu adresi + SENİN imzan.
# Android SDK ya da Gradle gerekmez; yaklaşık 1 dakika sürer. kurulum.sh bunu her güncellemede arka planda kendisi çalıştırır.
# Kullanım: sudo bash apk_paketle.sh wss://oyun.alanadin.com/ws      (adres bir kez yazılınca hatırlanır)
# Adres birden çok olabilir: "wss://203.0.113.5/ws wss://oyun.alanadin.com/ws" (ilki asıl, sonrakiler yedek)
# Çıktı: /opt/soncephe/web/indir/ → https://oyun.alanadin.com/indir/index.html (sayfa), SonCephe.apk (dosya), surum.json (uygulamanın baktığı bilgi)
#
# İMZA ANAHTARI: /etc/soncephe/apk/ klasöründe BİR KEZ üretilir ve hep o kullanılır. Android bir uygulamanın üstüne yalnız aynı anahtarla imzalanmış
# olanı kurar. Bu klasörü yedekle; kaybolursa herkes uygulamayı silip yeniden kurmak zorunda kalır. Kimseyle paylaşma, depoya koyma.
set -euo pipefail
unset _JAVA_OPTIONS JAVA_TOOL_OPTIONS 2>/dev/null || true
SRC="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"; TARGET="${TARGET:-/opt/soncephe}"; GIZLI="${APK_ANAHTAR:-/etc/soncephe/apk}"
[ "$(id -u)" -eq 0 ] || { echo "Root olarak çalıştır: sudo bash apk_paketle.sh"; exit 1; }
umask 077; mkdir -p "$GIZLI"; chmod 700 "$GIZLI"
exec 9>"$GIZLI/.kilit"; flock -w 900 9 || { echo "Başka bir paketleme sürüyor"; exit 1; }
WEB="$TARGET/web"; [ -f "$WEB/index.html" ] || WEB="$SRC/web"
INDIR="$WEB/indir"; KABUK="$SRC/uygulama/kabuk"; HAZIR="${KABUK_DIR:-$KABUK}"
SUNUCU="${1:-}"; [ -n "$SUNUCU" ] || SUNUCU="$(cat "$GIZLI/sunucu" 2>/dev/null || true)"
[[ "$SUNUCU" =~ ^wss://[A-Za-z0-9.:-]+/ws(\ wss://[A-Za-z0-9.:-]+/ws)*$ ]] || { echo "Sunucu adresini yaz: sudo bash apk_paketle.sh wss://oyun.alanadin.com/ws"; exit 1; }
[ -s "$HAZIR/android.kabuk" ] || { echo "Android kabuğu yok: $HAZIR/android.kabuk"; exit 1; }
oku() { node -p "JSON.parse(require('fs').readFileSync(process.argv[1]))[process.argv[2]]" "$HAZIR/android.json" "$1"; }
[ "$(sha256sum "$HAZIR/android.kabuk" | cut -c1-64)" = "$(oku ozet)" ] || { echo "Android kabuğu eksik ya da bozuk indi (git pull komutunu yeniden çalıştır)"; exit 1; }
KOD="$(oku kod)"; AD="$(oku ad)"
[ "$(bash "$KABUK/kaynak_ozet.sh")" = "$(oku kaynak)" ] || echo "UYARI: uygulamanın yerel kodu değişmiş ama kabuk yeniden derlenmemiş (uygulama/kabuk/kabuk_yap.sh); eldeki kabuk kullanılıyor."

# imzalama aracı: küçük apksigner paketi (Java ile gelir); yoksa Android SDK'nınki
IMZA="${APKSIGNER:-}"; [ -n "$IMZA" ] || IMZA="$(command -v apksigner || true)"; [ -n "$IMZA" ] || IMZA="$(ls /opt/android-sdk/build-tools/*/apksigner 2>/dev/null | tail -1 || true)"
if [ -z "$IMZA" ] || ! command -v keytool >/dev/null || ! command -v python3 >/dev/null; then
  export DEBIAN_FRONTEND=noninteractive; APTB='-o DPkg::Lock::Timeout=300'; apt-get $APTB update -y >/dev/null; apt-get $APTB install -y --no-install-recommends python3 default-jre-headless apksigner >/dev/null
  [ -n "$IMZA" ] || IMZA="$(command -v apksigner)"
fi

if [ ! -s "$GIZLI/anahtar.p12" ]; then
  if [ -s "$INDIR/surum.json" ] && [ "${YENI_ANAHTAR:-0}" != 1 ]; then
    echo "HATA: imza anahtarı kayıp ($GIZLI) ama daha önce uygulama yayınlanmış. Yedeğini geri koy."; echo "Yedek yoksa YENI_ANAHTAR=1 ile yeni anahtar üretilir; o zaman herkes uygulamayı bir kez silip yeniden kurmalıdır."; exit 1
  fi
  head -c 32 /dev/urandom | od -An -tx1 | tr -d ' \n' > "$GIZLI/parola"; chmod 600 "$GIZLI/parola"
  keytool -genkeypair -keystore "$GIZLI/anahtar.yeni" -storetype PKCS12 -alias soncephe -keyalg RSA -keysize 3072 -validity 14600 -dname "CN=SON CEPHE" -storepass:file "$GIZLI/parola" -keypass:file "$GIZLI/parola" >/dev/null 2>&1 || { echo "HATA: imza anahtarı üretilemedi"; rm -f "$GIZLI/anahtar.yeni"; exit 1; }
  chmod 600 "$GIZLI/anahtar.yeni"; mv "$GIZLI/anahtar.yeni" "$GIZLI/anahtar.p12"
  echo "İmza anahtarı üretildi: $GIZLI (bu klasörü güvenli bir yere yedekle)"
fi
printf '%s' "$SUNUCU" > "$GIZLI/sunucu"

IS="$(mktemp -d "$TARGET/.apk.XXXXXX" 2>/dev/null || mktemp -d)"; trap 'rm -rf "$IS"' EXIT
( umask 022; mkdir -p "$IS/kaynak/uygulama" "$IS/kaynak/sunucu"; cp "$SRC/sunucu/paket_uret.js" "$IS/kaynak/sunucu/"; cp -R "$SRC/uygulama/ortak" "$SRC/uygulama/hazirla.sh" "$SRC/uygulama/surum.txt" "$IS/kaynak/uygulama/"; cd "$IS/kaynak/uygulama" && ANAHTAR="$(node "$SRC/sunucu/imza.js" acik "${IMZA_ANAHTAR:-/etc/soncephe/guncelleme/ozel.pem}")" ANAHTAR_GEREK=1 WEB="$WEB" HEDEF="$IS/www" bash hazirla.sh "$SUNUCU" )
python3 -I "$KABUK/apk_doldur.py" "$HAZIR/android.kabuk" "$IS/www" "$IS/ham.apk"
IPA=0; if [ -s "$HAZIR/ios.kabuk" ] && [ "$(sha256sum "$HAZIR/ios.kabuk" | cut -c1-64)" = "$(node -p "JSON.parse(require('fs').readFileSync(process.argv[1])).ozet" "$HAZIR/ios.json")" ]; then python3 -I "$KABUK/apk_doldur.py" "$HAZIR/ios.kabuk" "$IS/www" "$IS/SonCephe.ipa" && IPA=1; fi
rm -rf "$IS/www"
JAVA_TOOL_OPTIONS="-Xmx320m" "$IMZA" sign --ks "$GIZLI/anahtar.p12" --ks-type PKCS12 --ks-key-alias soncephe --ks-pass "file:$GIZLI/parola" --out "$IS/imzali.apk" "$IS/ham.apk"
"$IMZA" verify --print-certs "$IS/imzali.apk" > "$IS/sertifika" || { echo "HATA: imza doğrulanamadı"; exit 1; }
rm -f "$IS/ham.apk"; SHA="$(sha256sum "$IS/imzali.apk" | cut -c1-64)"; BOY="$(stat -c %s "$IS/imzali.apk")"; SERT="$(grep -m1 -i 'certificate SHA-256' "$IS/sertifika" | grep -oE '[0-9a-f]{64}')"

umask 022; mkdir -p "$INDIR"; DOSYA="SonCephe-$KOD-${SHA:0:8}.apk"
chmod 644 "$IS/imzali.apk"; mv "$IS/imzali.apk" "$INDIR/$DOSYA"; ln -f "$INDIR/$DOSYA" "$INDIR/.yeni.apk"; mv -f "$INDIR/.yeni.apk" "$INDIR/SonCephe.apk"
[ "$IPA" = 0 ] || { chmod 644 "$IS/SonCephe.ipa"; mv -f "$IS/SonCephe.ipa" "$INDIR/SonCephe.ipa"; echo "iPhone dosyası hazır (imzasız): $INDIR/SonCephe.ipa"; }
ICERIK="$(tr -d ' \r\n' < "$SRC/uygulama/surum.txt")"
node - "$INDIR" "$KOD" "$AD" "$BOY" "$SHA" "$DOSYA" "$SERT" "$ICERIK" "$IPA" <<'JS'
const [, , d, kod, ad, boy, sha, dosya, imza, icerik, ipa] = process.argv, fs = require('fs'), yaz = (f, s) => { fs.writeFileSync(d + '/.' + f, s); fs.renameSync(d + '/.' + f, d + '/' + f); };
// "kod" yalnız uygulamanın kabuğu değişince büyür: oyuncuya ancak o zaman yeni APK indirtilir; oyun dosyaları zaten parça parça güncellenir
yaz('index.html', `<!DOCTYPE html><html lang="tr"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>SON CEPHE – Uygulama</title><style>
body{margin:0;min-height:100vh;box-sizing:border-box;padding:32px 20px;background:#0c0e10;color:#e9ecef;font:16px/1.55 system-ui,sans-serif}main{max-width:540px;margin:auto}h1{margin:0;font-size:30px;letter-spacing:.05em;color:#f1c65c}h2{font-size:17px;margin:26px 0 6px}a.i{display:block;margin:20px 0 8px;padding:15px;border-radius:5px;background:#e2ad36;color:#1a1306;font-weight:700;text-align:center;text-decoration:none}small,li{color:#c3c9cf}ol{margin:0;padding-left:20px}li{margin:5px 0}.u{border-left:3px solid #e2ad36;padding:2px 0 2px 13px;margin-top:22px}</style></head><body><main>
<h1>SON CEPHE</h1><p style="margin:4px 0 0">Android uygulaması · sürüm ${icerik.replace(/-1$/, '').replace('-', '.')} · ${(boy / 1048576).toFixed(0)} MB</p><a class="i" href="SonCephe.apk" download>Uygulamayı indir</a>
<h2>Kurulum</h2><ol><li>İnen dosyaya dokun. Telefon sorarsa "Bu kaynaktan izin ver"i aç.</li><li>"Kur"a, sonra "Aç"a bas.</li><li>Bundan sonra yeni sürümler uygulamanın içinden iner; bu sayfaya yeniden gelmen gerekmez.</li></ol>
<div class="u"><b>"Uygulama yüklenmedi" ya da "paket çakışıyor" yazarsa</b><br><small>Telefonunda daha önce başka yerden kurduğun SON CEPHE vardır. Kullanıcı adını ve şifreni bildiğinden emin ol, eski uygulamayı sil ve bunu kur. Yalnız bir kez gerekir; hesabın ve ilerlemen sunucuda durur.</small></div>
<h2>iPhone</h2>${ipa === '1' ? '<small>iPhone dosyası Apple imzası taşımaz; dokunarak kurulmaz. Bilgisayarda Sideloadly ya da AltStore ile, kendi Apple kimliğinle kurulur. Ücretsiz Apple kimliğiyle kurulan uygulama 7 günde bir yenilenmelidir.</small><a class="i" href="SonCephe.ipa" download>iPhone dosyasını indir (IPA)</a>' : '<small>iPhone uygulaması hazırlanıyor.</small>'}</main></body></html>`);
yaz('surum.json', JSON.stringify({ bicim: 1, paket: 'com.soncephe.oyun', kod: +kod, ad, boy: +boy, sha, dosya, imza, icerik }) + '\n');
JS
ls -1t "$INDIR"/SonCephe-*.apk | tail -n +3 | while read -r E; do rm -f -- "$E"; done # süren indirmeler yarım kalmasın diye bir önceki paket durur
echo "APK hazır: $INDIR/SonCephe.apk ($((BOY / 1048576)) MB, uygulama sürümü $AD, imza $(printf %.16s "$SERT")…)"
