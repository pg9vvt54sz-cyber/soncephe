#!/usr/bin/env bash
# iOS projesini oyuna göre ayarlar: yatay ekran, tam ekran, durum çubuğu gizli, ikon. (macOS'ta çalışır)
set -euo pipefail
cd "$(dirname "$0")"
PL=ios/App/App/Info.plist; PB=/usr/libexec/PlistBuddy
for K in UISupportedInterfaceOrientations "UISupportedInterfaceOrientations~ipad"; do
  $PB -c "Delete :$K" "$PL" 2>/dev/null || true
  $PB -c "Add :$K array" "$PL"
  $PB -c "Add :$K:0 string UIInterfaceOrientationLandscapeRight" "$PL"
  $PB -c "Add :$K:1 string UIInterfaceOrientationLandscapeLeft" "$PL"
done
for K in UIRequiresFullScreen UIStatusBarHidden; do $PB -c "Delete :$K" "$PL" 2>/dev/null || true; $PB -c "Add :$K bool true" "$PL"; done
$PB -c "Delete :UIViewControllerBasedStatusBarAppearance" "$PL" 2>/dev/null || true
$PB -c "Add :UIViewControllerBasedStatusBarAppearance bool false" "$PL"
$PB -c "Delete :CFBundleDisplayName" "$PL" 2>/dev/null || true
$PB -c "Add :CFBundleDisplayName string Son Cephe" "$PL"
$PB -c "Delete :NSAppTransportSecurity" "$PL" 2>/dev/null || true
$PB -c "Add :NSAppTransportSecurity dict" "$PL"
$PB -c "Add :NSAppTransportSecurity:NSAllowsArbitraryLoads bool true" "$PL"
$PB -c "Delete :NSMotionUsageDescription" "$PL" 2>/dev/null || true
$PB -c "Add :NSMotionUsageDescription string Son Cephe, telefonu çevirerek nişan alman için hareket sensörünü kullanır." "$PL"
$PB -c "Delete :NSMicrophoneUsageDescription" "$PL" 2>/dev/null || true
$PB -c "Add :NSMicrophoneUsageDescription string Son Cephe, takım arkadaşlarınla sesli konuşman için mikrofonu kullanır." "$PL"
# güncellenen dosyaları uygulama klasöründen okuyan kabuk (yerel/ios): ana ekranın sınıfı değiştirilir
AD=ios/App/App/AppDelegate.swift; SB=ios/App/App/Base.lproj/Main.storyboard
grep -q 'class OyunGorunumu' "$AD" || cat yerel/ios/KaynakYolu.swift >> "$AD"
sed -i.bak 's/customClass="CAPBridgeViewController" customModule="Capacitor"/customClass="OyunGorunumu" customModule="App" customModuleProvider="target"/' "$SB"; rm -f "$SB.bak"
grep -q 'customClass="OyunGorunumu"' "$SB" || { echo "HATA: Main.storyboard beklenen biçimde değil"; exit 1; }
$PB -c "Set :CFBundleShortVersionString $(sed 's/-.*//' surum.txt | tr -d ' \r\n')" "$PL" 2>/dev/null || true
cp kaynak/ikon-1024.png ios/App/App/Assets.xcassets/AppIcon.appiconset/AppIcon-512@2x.png
echo "iOS ayarları tamam"
