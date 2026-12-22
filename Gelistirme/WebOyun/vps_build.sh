#!/bin/bash
# site/ -> SonCephe_VPS/web (yerel three.js, VPS ağ katmanı)
set -e
S=/tmp/claude-0/s/063057783081/scratchpad/web/site; V=/tmp/claude-0/s/063057783081/scratchpad/web/vps; W=/home/user/SonCephe_VPS/web
rm -rf "$W"; mkdir -p "$W/lib"
cp -r "$S/mj" "$S/s" "$S/img" "$W/"; cp "$S/game.js" "$S/manifest.json" "$S/sw.js" "$S/agir.json" "$W/"; [ -f "$S/evler.js" ] && cp "$S/evler.js" "$W/"; cp "$S/bellek.js" "$S/sandik.js" "$S/tutus.js" "$S/kavrama.js" "$S/sehir.js" "$S/bolgeler.js" "$S/doku.js" "$S/kitveri.js" "$S/kalite.js" "$S/LISANSLAR.md" "$W/"; for f in yatay jiroskop kiyafet parasut sayfalar canta giris takim gosterge ses gece yukle boyut ara; do cp "$S/$f.js" "$W/"; done; cp "$S/stil19.css" "$W/"; cp "$S/lib/three.module.js" "$W/lib/"; cp -r "$S/lib/x" "$W/lib/x"
cp "$V/net-vps.js" "$W/"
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
open(sys.argv[2],'w').write(s)
EOP
echo "web hazır: $(du -sh $W | cut -f1)"
