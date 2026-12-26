#!/usr/bin/env bash
# iPhone benzeticisinde baştan sona deneme (macOS, uygulama klasöründe; ios projesi hazır olmalı). .github/workflows/mobil.yml çağırır
set -euo pipefail
D="$1"; cd "$(dirname "$0")/.."
node deneme/cihaz.deneme.mjs hazirla "$D"; mkdir -p "$D/sonuc"; rm -rf www; cp -R "$D/www" www; npx cap copy ios
UD="$(xcrun simctl list devices available -j | node -e 'let s="";process.stdin.on("data",d=>s+=d).on("end",()=>{const L=Object.entries(JSON.parse(s).devices).filter(([k])=>/iOS-(1[89]|2\d)/.test(k)).sort((a,b)=>a[0].localeCompare(b[0],"en",{numeric:true})).flatMap(([k,v])=>v.map(d=>[k,d]));const x=L.filter(([,d])=>/^iPhone 1\d( Pro)?$/.test(d.name)).at(-1)||L.filter(([,d])=>/iPhone/.test(d.name)).at(-1);console.error(x[0],x[1].name);console.log(x[1].udid)})')"
xcrun simctl boot "$UD" & # açılırken derlenir
cd ios/App; set +e
xcodebuild -workspace App.xcworkspace -scheme App -configuration Debug -sdk iphonesimulator -destination "id=$UD" -derivedDataPath "$RUNNER_TEMP/ds" build > "$RUNNER_TEMP/s.log"; grep -E "error: |BUILD" "$RUNNER_TEMP/s.log" | sort -u | head -30; set -e
xcrun simctl bootstatus "$UD" -b; xcrun simctl install "$UD" "$RUNNER_TEMP/ds/Build/Products/Debug-iphonesimulator/App.app"; cd ../..
node deneme/cihaz.deneme.mjs dene "$D" ios
