#!/bin/bash
# İmzasız IPA üretir (macOS + Xcode gerekir). Kullanım: Tools/Derleme/ipa_olustur.sh [Xcode proje klasörü]
# Önce Unity'de: Son Cephe → Derleme → iOS Xcode Projesi (çıktı: Derleme/iOS)
set -e
XC="${1:-Derleme/iOS}"
OUT="$(pwd)/Derleme"
if [ -d "$XC/Unity-iPhone.xcworkspace" ]; then SRC=(-workspace "$XC/Unity-iPhone.xcworkspace"); else SRC=(-project "$XC/Unity-iPhone.xcodeproj"); fi
xcodebuild "${SRC[@]}" -scheme Unity-iPhone -configuration Release -sdk iphoneos \
  -archivePath "$OUT/SonCephe.xcarchive" archive \
  CODE_SIGNING_ALLOWED=NO CODE_SIGNING_REQUIRED=NO CODE_SIGN_IDENTITY="" DEVELOPMENT_TEAM=""
rm -rf "$OUT/Payload" && mkdir -p "$OUT/Payload"
cp -R "$OUT/SonCephe.xcarchive/Products/Applications/"*.app "$OUT/Payload/"
(cd "$OUT" && rm -f SonCephe_imzasiz.ipa && zip -qry SonCephe_imzasiz.ipa Payload)
echo "Hazır: $OUT/SonCephe_imzasiz.ipa (telefona kurmak için Sideloadly/AltStore ile kendi Apple ID'nizle imzalayın)"
