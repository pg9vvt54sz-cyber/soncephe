#!/bin/bash
# site/ -> SonCephe_VPS/web (yerel three.js, VPS ağ katmanı)
set -e
S=/tmp/claude-0/s/063057783081/scratchpad/web/site; V=/tmp/claude-0/s/063057783081/scratchpad/web/vps; W=/home/user/SonCephe_VPS/web
rm -rf "$W"; mkdir -p "$W/lib"
cp -r "$S/mj" "$S/s" "$S/img" "$W/"; rm -f "$W/mj/Zombi.json"; cp "$S/game.js" "$S/manifest.json" "$S/sw.js" "$S/agir.json" "$W/"; [ -f "$S/evler.js" ] && cp "$S/evler.js" "$W/"; cp "$S/stil23.css" "$W/"; cp "$S/bellek.js" "$S/sandik.js" "$S/tutus.js" "$S/kavrama.js" "$S/sehir.js" "$S/bolgeler.js" "$S/doku.js" "$S/kitveri.js" "$S/kalite.js" "$S/LISANSLAR.md" "$W/"; for f in sis gorme takip sosyal yatay jiroskop kiyafet parasut sayfalar canta giris takim gosterge ses gece yukle boyut ara mac sesag sesler sohbet ganimet harita karakterler; do [ -f "$S/$f.js" ] || continue; cp "$S/$f.js" "$W/"; done; cp "$S/stil19.css" "$W/"; cp "$S/lib/three.module.js" "$W/lib/"; cp -r "$S/lib/x" "$W/lib/x"
cp "$V/net-vps.js" "$V/kapi.js" "$V/kapi.css" "$W/"; cp "$S/ganimet.js" /home/user/SonCephe_VPS/sunucu/ganimet.mjs; cp "$S"/lib/livekit-client* "$W/lib/"
cat > "$W/config.js" <<'EOC'
// Oyun sunucusu adresi. Boş bırakırsan oyunu açtığın adresteki /ws kullanılır (VPS'te doğrusu budur).
// iOS uygulaması (IPA) için GitHub iş akışı bu dosyayı sunucu adresinle yeniden yazar, ör. 'wss://oyun.alanadin.com/ws'.
window.SC_CONFIG = { server: '' };
EOC
python3 - "$S/index.html" "$W/index.html" <<'EOP'
import sys,re
s=open(sys.argv[1]).read()
s=re.sub(r'<script type="importmap">.*?</script>','<script src="config.js"></script>\n<script src="net-vps.js"></script>\n<script type="importmap">{"imports":{"three":"./lib/three.module.js","three/addons/":"./lib/x/"}}</script>',s,count=1,flags=re.S)
assert 'net-vps.js' in s
# lobi ancak oturum onaylanınca yüklenir: game.js yerine kapi.js açılır
k=open('/tmp/claude-0/s/063057783081/scratchpad/web/vps/kapi.html').read()
for a,b in (('<script type="module" src="game.js"></script>','<script type="module" src="kapi.js"></script>'),('<link rel="stylesheet" href="stil19.css">','<link rel="stylesheet" href="stil19.css">\n<link rel="stylesheet" href="kapi.css">'),('<div id="lobiArka"></div>',k+'<div id="lobiArka"></div>')):
    assert s.count(a)==1,a; s=s.replace(a,b)
open(sys.argv[2],'w').write(s)
EOP
echo "web hazır: $(du -sh $W | cut -f1)"
