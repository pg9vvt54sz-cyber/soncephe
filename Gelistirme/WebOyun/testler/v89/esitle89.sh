#!/bin/bash
# sürüm 89 modüllerini ve listeleri web/ klasörüne taşır (depo kökünden: bash Gelistirme/WebOyun/testler/v89/esitle89.sh)
set -e; cd "$(dirname "$0")/../../../.."; G=Gelistirme/WebOyun
python3 $G/testler/v80/esitle80.py ada89.js adayapi89.js cam89.js camveri89.js buyuk.js arazi.js evler.js game.js mac.js sesler.js haritalar.js paketler.js odaui.js sayfalar.js bolge.js "$@"
cp $G/harita/ada.json $G/harita/ada.bin web/harita/; cp $G/harita/ada/* web/harita/ada/
python3 $G/boyut.py web; cp web/boyut.js $G/boyut.js
node --input-type=module -e "import fs from 'fs'; import { istegeBagli } from '$PWD/$G/paketler.js'; const L = []; (function g(d, o) { for (const e of fs.readdirSync(d, { withFileTypes: true })) e.isDirectory() ? g(d + '/' + e.name, o + e.name + '/') : L.push(o + e.name); })('web', ''); const p = istegeBagli(L); fs.writeFileSync('web/paketler.json', JSON.stringify(p)); console.log(Object.fromEntries(Object.entries(p).map(([a, b]) => [a, b.length])));"
