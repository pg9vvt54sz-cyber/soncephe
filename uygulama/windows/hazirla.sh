#!/usr/bin/env bash
# Windows uygulamasının içini hazırlar: oyun dosyaları (www), ortak güncelleme kodu ve sürüm numarası.
# Kullanım: bash hazirla.sh wss://oyun.alanadin.com/ws      (sonra: npm install && npm run kur)
set -euo pipefail
cd "$(dirname "$0")"
HEDEF=windows/www bash ../hazirla.sh "${1:-}"
rm -rf ortak && mkdir ortak && cp ../ortak/guncelle.js ../ortak/imza.js ../ortak/node-depo.js ../ortak/package.json ortak/
rm -f www/acilis/capacitor.js # apk.js kalır: açılış onu yükler, Android olmayınca hiçbir şey yapmaz
# surum.txt (ör. 28.0-1) → Windows sürüm numarası (28.0.1)
node -e "const fs=require('fs'),p=JSON.parse(fs.readFileSync('package.json')),s=fs.readFileSync('../surum.txt','utf8').match(/\d+/g)||[1];p.version=[s[0]||1,s[1]||0,s[2]||0].map(Number).join('.');fs.writeFileSync('package.json',JSON.stringify(p,null,2)+'\n');console.log('Windows sürümü',p.version)"
