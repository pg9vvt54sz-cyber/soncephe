#!/bin/bash
# YALNIZ iOS yapılandırması. Unity Build Automation → Advanced Settings → "Pre-Build Script": Unity/Tools/Derleme/xcode_on_denetim.sh
# Unity başlamadan anahtarı ve yüklemeyi dener; çalışmıyorsa derleme burada durur, ücretsiz Mac dakikası boşa gitmez.
[ -n "$BUILD_PLATFORM" ] && [ "$BUILD_PLATFORM" != ios ] && exit 0
for d in "$(dirname "${BASH_SOURCE[0]}")" "$PROJECT_DIRECTORY/Tools/Derleme" "$PROJECT_DIRECTORY/Unity/Tools/Derleme" Unity/Tools/Derleme Tools/Derleme; do
  if [ -f "$d/xcode_aktar.py" ]; then python3 "$d/xcode_aktar.py" deneme; exit $?; fi
done
echo "[SonCephe] HATA: xcode_aktar.py bulunamadı"; exit 1
