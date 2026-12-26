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
# yalnız HTTPS/WSS: şifresiz bağlantı ve sertifika istisnası yoktur (NSAllowsLocalNetworking: benzetici denemesi, yalnız yerel ağ)
$PB -c "Add :NSAppTransportSecurity:NSAllowsLocalNetworking bool true" "$PL"
$PB -c "Delete :ITSAppUsesNonExemptEncryption" "$PL" 2>/dev/null || true; $PB -c "Add :ITSAppUsesNonExemptEncryption bool false" "$PL"
$PB -c "Delete :LSApplicationCategoryType" "$PL" 2>/dev/null || true; $PB -c "Add :LSApplicationCategoryType string public.app-category.games" "$PL"
$PB -c "Delete :NSMotionUsageDescription" "$PL" 2>/dev/null || true
$PB -c "Add :NSMotionUsageDescription string Son Cephe, telefonu çevirerek nişan alman için hareket sensörünü kullanır." "$PL"
$PB -c "Delete :NSMicrophoneUsageDescription" "$PL" 2>/dev/null || true
$PB -c "Add :NSMicrophoneUsageDescription string Son Cephe, takım arkadaşlarınla sesli konuşman için mikrofonu kullanır." "$PL"
# güncellenen dosyaları uygulama klasöründen okuyan kabuk (yerel/ios): ana ekranın sınıfı değiştirilir
AD=ios/App/App/AppDelegate.swift; SB=ios/App/App/Base.lproj/Main.storyboard
grep -q 'class OyunGorunumu' "$AD" || cat yerel/ios/KaynakYolu.swift >> "$AD"
sed -i.bak 's/customClass="CAPBridgeViewController" customModule="Capacitor"/customClass="OyunGorunumu" customModule="App" customModuleProvider="target"/' "$SB"; rm -f "$SB.bak"
grep -q 'customClass="OyunGorunumu"' "$SB" || { echo "HATA: Main.storyboard beklenen biçimde değil"; exit 1; }
# Capacitor 8 ekranı storyboard'dan değil SceneDelegate'ten kurar: orada da bizim sınıfımız olmalı (yoksa güncelleme ve uygulama kanıtı çalışmaz)
SD=ios/App/App/SceneDelegate.swift
if [ -f "$SD" ]; then sed -i.bak 's/rootViewController = CAPBridgeViewController()/rootViewController = OyunGorunumu()/' "$SD"; rm -f "$SD.bak"; grep -q 'rootViewController = OyunGorunumu()' "$SD" || { echo "HATA: SceneDelegate.swift beklenen biçimde değil"; exit 1; }; fi
# yapı numarası: mağaza her yüklemede büyümesini ister (99.0-4 → 99000004)
$PB -c "Set :CFBundleVersion $(node -p "const n=(require('fs').readFileSync('surum.txt','utf8').match(/\\d+/g)||[1]).map(Number);(n[0]||1)*1000000+(n[1]||0)*1000+(n[2]||0)")" "$PL"
$PB -c "Set :CFBundleShortVersionString $(sed 's/-.*//' surum.txt | tr -d ' \r\n')" "$PL" 2>/dev/null || true
cp kaynak/ikon-1024.png ios/App/App/Assets.xcassets/AppIcon.appiconset/AppIcon-512@2x.png
cp yerel/ios/PrivacyInfo.xcprivacy ios/App/App/
ruby yerel/ios/dosya_ekle.rb ios/App/App.xcodeproj PrivacyInfo.xcprivacy
echo "iOS ayarları tamam"
