#!/bin/bash
# YALNIZ iOS yapılandırması. Unity Build Automation → Advanced Settings → "Pre-Build Script": Unity/Tools/Derleme/xcode_on_denetim.sh
# İsteğe bağlı: alan boşsa ya da betik hatası yapıyı düşürmüyorsa aynı denetimi SCBulut.OnExport yapar (biraz daha geç).
# Unity başlamadan anahtarı ve yüklemeyi dener; çalışmıyorsa derleme burada durur, ücretsiz Mac dakikası boşa gitmez.
[ -n "$BUILD_PLATFORM" ] && [ "$BUILD_PLATFORM" != ios ] && exit 0
for d in "$(dirname "${BASH_SOURCE[0]}")" "$PROJECT_DIRECTORY/Tools/Derleme" "$PROJECT_DIRECTORY/Unity/Tools/Derleme" Unity/Tools/Derleme Tools/Derleme; do
  if [ -f "$d/xcode_aktar.py" ]; then
    python3 "$d/xcode_aktar.py" deneme || exit 1
    [ -n "$DEVOPS_ENV" ] && echo "SC_ON_DENETIM=1" >> "$DEVOPS_ENV"   # Unity içindeki aynı denetim yinelenmez
    exit 0
  fi
done
echo "[SonCephe] HATA: xcode_aktar.py bulunamadı"; exit 1
