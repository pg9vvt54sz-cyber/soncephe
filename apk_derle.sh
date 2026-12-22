#!/usr/bin/env bash
# SON CEPHE – Android APK'yı bu sunucuda derler (Ubuntu/Debian).
# Kullanım: bash apk_derle.sh [sunucu_adresi]   ör. bash apk_derle.sh wss://alan.adin/ws
# Çıktı: derlenmis/SonCephe.apk  (ayrıca oyun sitesinden indirilebilir: /indir/SonCephe.apk)
set -euo pipefail
cd "$(dirname "$0")"; ROOT="$PWD"; SUNUCU="${1:-}"
[ "$(id -u)" -eq 0 ] || { echo "root olarak çalıştır"; exit 1; }
export DEBIAN_FRONTEND=noninteractive
apt-get update -y
apt-get install -y openjdk-17-jdk-headless unzip curl ca-certificates
command -v node >/dev/null || apt-get install -y nodejs npm
export JAVA_HOME=/usr/lib/jvm/java-17-openjdk-amd64
SDK=/opt/android-sdk; export ANDROID_HOME=$SDK ANDROID_SDK_ROOT=$SDK
if [ ! -x "$SDK/cmdline-tools/latest/bin/sdkmanager" ]; then
  mkdir -p $SDK/cmdline-tools && cd /tmp
  curl -fL -o clt.zip https://dl.google.com/android/repository/commandlinetools-linux-11076708_latest.zip
  rm -rf cmdline-tools && unzip -q clt.zip && mv cmdline-tools $SDK/cmdline-tools/latest && rm clt.zip
fi
yes | $SDK/cmdline-tools/latest/bin/sdkmanager --licenses >/dev/null || true
$SDK/cmdline-tools/latest/bin/sdkmanager "platform-tools" "platforms;android-34" "build-tools;34.0.0" >/dev/null
cd "$ROOT/uygulama"
npm install --no-audit --no-fund
bash hazirla.sh "$SUNUCU"
[ -d android ] || npx cap add android
bash android_ayarla.sh
npx cap sync android
cd android && chmod +x gradlew && ./gradlew --no-daemon assembleDebug
mkdir -p "$ROOT/derlenmis" "$ROOT/web/indir"
cp app/build/outputs/apk/debug/app-debug.apk "$ROOT/derlenmis/SonCephe.apk"; cp "$ROOT/derlenmis/SonCephe.apk" "$ROOT/derlenmis/SON_CEPHE.apk"
cp "$ROOT/derlenmis/SonCephe.apk" "$ROOT/web/indir/SonCephe.apk"
[ -d /opt/soncephe/web ] && mkdir -p /opt/soncephe/web/indir && cp "$ROOT/derlenmis/SonCephe.apk" /opt/soncephe/web/indir/ || true
echo "APK hazır: $ROOT/derlenmis/SonCephe.apk"
echo "Telefondan indirme: http://SUNUCU_IP:8080/indir/SonCephe.apk"
