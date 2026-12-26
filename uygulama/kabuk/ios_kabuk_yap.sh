#!/usr/bin/env bash
# iPhone kabuğu (oyun dosyaları olmadan, imzasız): derlenmiş App.app → kabuk/ios.kabuk + kabuk/ios.json. macOS'ta çalışır (.github/workflows/mobil.yml).
# Sunucudaki apk_paketle.sh bunun içine güncel oyunu, sunucu adresini ve açık anahtarı koyup SonCephe.ipa yapar. İmza yoktur: iPhone'a kurarken kurulum aracı (AltStore, Sideloadly) ya da Apple geliştirici hesabı imzalar.
# Kullanım: bash ios_kabuk_yap.sh YOL/App.app ÇIKTI_KLASÖRÜ
set -euo pipefail
APP="$1"; CIKTI="$2"; U="$(cd "$(dirname "$0")/.." && pwd)"; mkdir -p "$CIKTI"; T="$(mktemp -d)"
mkdir "$T/Payload"; cp -R "$APP" "$T/Payload/App.app"; rm -rf "$T/Payload/App.app/_CodeSignature" "$T/Payload/App.app/embedded.mobileprovision" "$T/Payload/App.app/public"
mkdir "$T/Payload/App.app/public"; touch "$T/Payload/App.app/public/cordova.js" "$T/Payload/App.app/public/cordova_plugins.js"
rm -f "$CIKTI/ios.kabuk"; (cd "$T" && zip -qry9 "$OLDPWD/kabuk.tmp" Payload) || exit 1; mv kabuk.tmp* "$CIKTI/ios.kabuk"; rm -rf "$T"
AD="$(tr -d ' \r\n' < "$U/surum.txt")"; KOD="$(node -p "const n=('$AD'.match(/\\d+/g)||[1]).map(Number);(n[0]||1)*1000000+(n[1]||0)*1000+(n[2]||0)")"
printf '{"kod":%s,"ad":"%s","kaynak":"%s","ozet":"%s"}\n' "$KOD" "$AD" "$(bash "$U/kabuk/kaynak_ozet.sh" ios)" "$(shasum -a 256 "$CIKTI/ios.kabuk" | cut -c1-64)" > "$CIKTI/ios.json"; cat "$CIKTI/ios.json"
