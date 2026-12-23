#!/usr/bin/env bash
# SON CEPHE – Android uygulamasının YEREL KODUNU bu sunucuda baştan derler (Ubuntu/Debian; Java ve Android SDK kurar, ~3 GB, ilk sefer ~10 dk, en az 2 GB RAM).
# Normalde GEREKMEZ: hazır kabuk depodadır, APK'yı apk_paketle.sh bir dakikada hazırlar. Bunu yalnız uygulama/yerel/android kodunu değiştirdiysen kullan.
# Kullanım: sudo bash apk_derle.sh [sunucu_adresi]   ör. sudo bash apk_derle.sh wss://alan.adin/ws
# İmza her zaman aynı anahtarla atılır (/etc/soncephe/apk): çıkan APK eskisinin üstüne kurulur.
set -euo pipefail
cd "$(dirname "$0")"; ROOT="$PWD"
[ "$(id -u)" -eq 0 ] || { echo "root olarak çalıştır"; exit 1; }
export DEBIAN_FRONTEND=noninteractive
apt-get update -y
apt-get install -y openjdk-17-jdk-headless unzip curl ca-certificates rsync python3
command -v node >/dev/null || apt-get install -y nodejs npm
export JAVA_HOME=/usr/lib/jvm/java-17-openjdk-$(dpkg --print-architecture)
SDK=/opt/android-sdk; export ANDROID_HOME=$SDK ANDROID_SDK_ROOT=$SDK
if [ ! -x "$SDK/cmdline-tools/latest/bin/sdkmanager" ]; then
  mkdir -p $SDK/cmdline-tools && cd /tmp
  curl -fL -o clt.zip https://dl.google.com/android/repository/commandlinetools-linux-11076708_latest.zip
  rm -rf cmdline-tools && unzip -q clt.zip && mv cmdline-tools $SDK/cmdline-tools/latest && rm clt.zip
fi
yes | $SDK/cmdline-tools/latest/bin/sdkmanager --licenses >/dev/null || true
$SDK/cmdline-tools/latest/bin/sdkmanager "platform-tools" "platforms;android-34" "build-tools;34.0.0" >/dev/null
# depodaki dosyalara dokunulmaz (git pull çakışmasın): derleme ve sonuç ayrı klasörde
KABUK_YER=/opt/soncephe-kabuk/kaynak KABUK_CIKTI=/opt/soncephe-kabuk/hazir bash "$ROOT/uygulama/kabuk/kabuk_yap.sh"
KABUK_DIR=/opt/soncephe-kabuk/hazir bash "$ROOT/apk_paketle.sh" "${1:-}"
