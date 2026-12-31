#!/bin/bash
# İmzasız IPA üretir (macOS + Xcode gerekir). Kullanım: Araclar/Derleme/ipa_olustur.sh [Xcode proje klasörü]
set -e
XC="${1:-Derleme/iOS}"
OUT="$(pwd)/Derleme"
if [ -d "$XC/Unity-iPhone.xcworkspace" ]; then SRC=(-workspace "$XC/Unity-iPhone.xcworkspace"); else SRC=(-project "$XC/Unity-iPhone.xcodeproj"); fi
xcodebuild "${SRC[@]}" -scheme Unity-iPhone -configuration Release -sdk iphoneos \
  -archivePath "$OUT/Rehine.xcarchive" archive \
  CODE_SIGNING_ALLOWED=NO CODE_SIGNING_REQUIRED=NO CODE_SIGN_IDENTITY="" DEVELOPMENT_TEAM=""
rm -rf "$OUT/Payload" && mkdir -p "$OUT/Payload"
cp -R "$OUT/Rehine.xcarchive/Products/Applications/"*.app "$OUT/Payload/"
(cd "$OUT" && rm -f Rehine_imzasiz.ipa && zip -qry Rehine_imzasiz.ipa Payload)
echo "Hazır: $OUT/Rehine_imzasiz.ipa (telefona kurmak için Siboot ile kendi Apple hesabınızla imzalayın)"
