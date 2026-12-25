#!/bin/bash
# site/ -> SonCephe_VPS/web (yerel three.js, VPS ağ katmanı)
set -e
S=/tmp/claude-0/s/063057783081/scratchpad/web/site; V=/tmp/claude-0/s/063057783081/scratchpad/web/vps; W=/home/user/SonCephe_VPS/web
EP=$(mktemp); cp "$W/paket.json" "$EP" 2>/dev/null || true
rm -rf "$W"; mkdir -p "$W/lib"
cp -r "$S/mj" "$S/s" "$S/img" "$S/harita" "$W/"; rm -f "$W/mj/Zombi.json" "$W/mj/KSR29.json" "$W/mj/M60.json" "$W/mj/VZ61.json"; # kalkan silahlar pakete girmez
 cp "$S/game.js" "$S/manifest.json" "$S/sw.js" "$S/agir.json" "$W/"; [ -f "$S/evler.js" ] && cp "$S/evler.js" "$W/"; cp "$S/stil23.css" "$S/stil26.css" "$S/stil26arac.css" "$S/stil26d.css" "$S/yerde.js" "$W/"; cp "$S/bellek.js" "$S/sandik.js" "$S/tutus.js" "$S/kavrama.js" "$S/sehir.js" "$S/bolgeler.js" "$S/doku.js" "$S/kitveri.js" "$S/kalite.js" "$S/LISANSLAR.md" "$W/"; for y in "$S"/*.js; do f=$(basename "$y" .js) # bütün oyun modülleri
 cp "$S/$f.js" "$W/"; done; cp "$S"/stil*.css "$W/"; cp "$S"/*.bin "$W/"; cp "$S/lib/three.module.js" "$W/lib/"; cp -r "$S/lib/x" "$W/lib/x"
rm -f "$W/img/desen/t_KSR29.webp" "$W/img/desen/t_M60.webp" "$W/img/desen/t_VZ61.webp"; find "$W/img/desen" -type f ! -name 't_*' ! -name 'y.webp' ! -name 'y_*' -delete # y_: sürüm 50 desenleri; tek tek eski desen resimleri kullanılmıyor (t_ sayfaları yerini aldı); asılları site klasöründe durur
cp "$V/net-vps.js" "$V/ws-isci.js" "$V/kapi.js" "$V/kapi.css" "$W/"; cp "$S/ganimet.js" /home/user/SonCephe_VPS/sunucu/ganimet.mjs; cp "$S/kapiveri50.js" /home/user/SonCephe_VPS/sunucu/kapiveri50.mjs; cp "$S/kapicek50.js" /home/user/SonCephe_VPS/sunucu/kapicek50.mjs; cp "$S/tirman.js" /home/user/SonCephe_VPS/sunucu/tirman.mjs; sed "s#./ganimet.js#./ganimet.mjs#" "$S/bolge.js" > /home/user/SonCephe_VPS/sunucu/bolge.mjs; cp "$S/kale56.js" /home/user/SonCephe_VPS/sunucu/buyuk/kale56.mjs; cp "$S/maki56.js" /home/user/SonCephe_VPS/sunucu/buyuk/maki56.mjs; sed "s#'./siper52.js'#'./siper52.mjs'#; s#'./kale56.js'#'./kale56.mjs'#; s#'./maki56.js'#'./maki56.mjs'#" "$S/arazi.js" > /home/user/SonCephe_VPS/sunucu/buyuk/arazi.mjs; cp "$S/siper52.js" /home/user/SonCephe_VPS/sunucu/buyuk/siper52.mjs; for h in canakkale; do cp "$S/harita/$h.json" "$S/harita/$h.bin" /home/user/SonCephe_VPS/sunucu/buyuk/; done; cp "$S"/lib/livekit-client* "$W/lib/"
cat > "$W/config.js" <<'EOC'
// Oyun sunucusu adresi. Boş bırakırsan oyunu açtığın adresteki /ws kullanılır (VPS'te doğrusu budur).
// iOS uygulaması (IPA) için GitHub iş akışı bu dosyayı sunucu adresinle yeniden yazar, ör. 'wss://oyun.alanadin.com/ws'.
window.SC_CONFIG = { server: '' };
EOC
python3 - "$S/index.html" "$W/index.html" <<'EOP'
import sys,re
s=open(sys.argv[1]).read()
s=re.sub(r'<script type="importmap">.*?</script>','<script src="config.js"></script>\n<script src="net-vps.js"></script>',s,count=1,flags=re.S)
assert 'net-vps.js' in s
# lobi ancak oturum onaylanınca yüklenir: game.js yerine kapi.js açılır
k=open('/tmp/claude-0/s/063057783081/scratchpad/web/vps/kapi.html').read()
for a,b in (('<script type="module" src="game.js"></script>','<script type="module" src="kapi.js"></script>'),('<link rel="stylesheet" href="stil19.css">','<link rel="stylesheet" href="stil19.css">\n<link rel="stylesheet" href="kapi.css">'),('<div id="lobiArka"></div>',k+'<div id="lobiArka"></div>')):
    assert s.count(a)==1,a; s=s.replace(a,b)
open(sys.argv[2],'w').write(s)
EOP
# import map kullanılmaz (Safari 16.4 öncesinde yok): 'three' adları dosya yoluna çevrilir
python3 - "$W" <<'EOP'
import re,sys,os,glob
W=sys.argv[1]; n=0
for p in glob.glob(W+'/*.js')+glob.glob(W+'/lib/x/**/*.js',recursive=True):
    s=open(p).read(); L=os.path.relpath(W+'/lib',os.path.dirname(p)); L=L if L.startswith('.') else './'+L
    t=re.sub(r"""((?:from|import)\s*\(?\s*)(['"])three/addons/""",lambda m:m[1]+m[2]+L+'/x/',s); t=re.sub(r"""((?:from|import)\s*\(?\s*)(['"])three\2""",lambda m:m[1]+m[2]+L+'/three.module.js'+m[2],t)
    if t!=s: open(p,'w').write(t); n+=1
print('three yolu yazılan dosya',n)
EOP
# sesler tek pakette (sesler.js): uygulama kabuğu mp3'e özel davransa da modeller gibi okunur
python3 -I - "$W/s" <<'EOP'
import sys,os,json,struct
D=sys.argv[1]; L={}; b=b''
for f in sorted(os.listdir(D)):
    if f.endswith('.mp3') and not f.startswith('motor_'): d=open(D+'/'+f,'rb').read(); L[f[:-4]]=[len(b),len(d)]; b+=d
j=json.dumps(L,separators=(',',':')).encode(); open(D+'/ses.bin','wb').write(struct.pack('<I',len(j))+j+b); print('ses paketi',len(L),'ses',len(b)//1024,'KB')
EOP
# modeller: base64 JSON yerine ikili .glb (Meshopt + KTX2; v28/boyut). Eski biçim için: IKILI=0 bash vps_build.sh
[ "${IKILI:-1}" = 0 ] || bash "$S/../../v28/boyut/ikili_paket.sh" "$W"
# kalkan haritanın dosyaları uygulamaya girmez (tanım: paketler.js › kalkti)
node --input-type=module -e "import fs from 'fs'; const { kalkti } = await import(process.argv[1] + '/paketler.mjs'); let n = 0; for (const d of ['mj', 'harita', 'harita/d', 'img']) for (const f of fs.readdirSync(process.argv[1] + '/' + d)) if (kalkti(d + '/' + f)) { fs.rmSync(process.argv[1] + '/' + d + '/' + f); n++; } const ay = process.argv[1] + '/agir.json', ag = JSON.parse(fs.readFileSync(ay, 'utf8')), say = Object.keys(ag).length; for (const k of Object.keys(ag)) if (!fs.existsSync(process.argv[1] + '/' + k)) delete ag[k]; fs.writeFileSync(ay, JSON.stringify(ag)); console.log('kalkan harita dosyası', n, 'listeden düşen', say - Object.keys(ag).length);" "$(cp "$W/paketler.js" "$W/paketler.mjs"; echo "$W")"
# lobiden indirilen paketler: { paket: [yollar] }  (tanım: paketler.js)
node --input-type=module -e "import fs from 'fs'; const { istegeBagli } = await import(process.argv[1] + '/paketler.mjs'); const L = []; (function g(d, o) { for (const e of fs.readdirSync(d, { withFileTypes: true })) e.isDirectory() ? g(d + '/' + e.name, o + e.name + '/') : L.push(o + e.name); })(process.argv[1], ''); const p = istegeBagli(L); fs.writeFileSync(process.argv[1] + '/paketler.json', JSON.stringify(p)); console.log('paketler', Object.entries(p).map(([a, l]) => a + ' ' + l.length).join(', '));" "$(cp "$W/paketler.js" "$W/paketler.mjs"; echo "$W")"; rm -f "$W/paketler.mjs"
# uygulamaların parçalı güncelleme listesi (yol, boyut, SHA-256, değiştiği sürüm)
[ -s "$EP" ] && cp "$EP" "$W/paket.json"; rm -f "$EP"; node /home/user/SonCephe_VPS/sunucu/paket_uret.js "$W" "$(cat /home/user/soncephe/uygulama/surum.txt 2>/dev/null)"
echo "web hazır: $(du -sh $W | cut -f1)"
