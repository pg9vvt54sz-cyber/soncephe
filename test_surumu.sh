#!/bin/bash
# SON CEPHE – ayrı test sürümü. Canlı oyuna, hesaplarına ve ayarlarına dokunmaz: kendi klasörü, verisi, hizmeti ve adresi vardır.
# Oyun deposunun içinde, istenen dal indirildikten sonra: bash test_surumu.sh   |   kaldırmak için: bash test_surumu.sh --kaldir
set -euo pipefail
[ "$(id -u)" = 0 ] || { echo "root olarak çalıştır."; exit 1; }
AD="${AD:-agsohbet.app}"; DIS="${DIS:-8443}"; IC="${IC:-8090}"; CANLI="${CANLI:-/opt/soncephe}"; HEDEF="${HEDEF:-/opt/soncephe_test}"; CF="${CF:-/etc/caddy/Caddyfile}"; SC="$(dirname "$CF")/soncephe-test.caddy"; BIRIM="${BIRIM:-/etc/systemd/system}/soncephe-test.service"; REV="${REV:-FETCH_HEAD}"
[ "$HEDEF" != "$CANLI" ] || { echo "Test klasörü canlı klasörle aynı olamaz."; exit 1; }
caddy_cikar() { [ -f "$CF" ] && grep -qxF "import $SC" "$CF" && { cp -a "$CF" "$CF.test-yedek"; grep -vxF "import $SC" "$CF.test-yedek" > "$CF" || true; }; rm -f "$SC"; }
kaldir() { systemctl disable --now soncephe-test >/dev/null 2>&1 || true; rm -f "$BIRIM"; systemctl daemon-reload || true; if [ -f "$SC" ] || grep -qsxF "import $SC" "$CF"; then caddy_cikar || true; systemctl reload caddy || true; fi; }
if [ "${1:-}" = --kaldir ]; then kaldir; rm -rf "$HEDEF"; if command -v ufw >/dev/null 2>&1; then ufw delete allow "$DIS"/tcp >/dev/null 2>&1 || true; fi; echo "Test sürümü kaldırıldı. Canlı oyun değişmedi."; exit 0; fi

git rev-parse --verify -q "$REV^{commit}" >/dev/null || { echo "İndirilen sürüm bulunamadı ($REV)."; exit 1; }
[ -f "$CANLI/sunucu/server.js" ] || { echo "Canlı oyun $CANLI içinde bulunamadı; bir şey değiştirilmedi."; exit 1; }
BOS="$(df -Pm "$(dirname "$HEDEF")" | awk 'NR==2{print $4}')"; [ "$BOS" -gt 1200 ] || { echo "Diskte yer az ($BOS MB). En az 1200 MB gerekir; bir şey değiştirilmedi."; exit 1; }
systemctl stop soncephe-test >/dev/null 2>&1 || true
for k in "$IC" "$DIS"; do if ss -ltnH "sport = :$k" | grep -q . && ! { [ "$k" = "$DIS" ] && [ -f "$SC" ]; }; then echo "$k numaralı kapı başka bir programda; bir şey değiştirilmedi."; exit 1; fi; done

echo "Dosyalar hazırlanıyor…"
YENI="$HEDEF.yeni"; rm -rf "$YENI"; mkdir -p "$YENI"; git archive "$REV" sunucu web | tar -x -C "$YENI"
rm -rf "$YENI/sunucu/veri" "$YENI/sunucu/node_modules"; cp -a "$CANLI/sunucu/node_modules" "$YENI/sunucu/node_modules"
<<<<<<< HEAD
printf '\nwindow.SC_DENEME = 1; // yalnız test sürümü: geçici yön düğmeleri\n' >> "$YENI/web/config.js"
=======
>>>>>>> canli103
nice -n 15 node "$YENI/sunucu/paket_uret.js" "$YENI/web" "test-$(git rev-parse --short "$REV")" >/dev/null
mkdir -p "$HEDEF/veri"; rm -rf "$HEDEF/sunucu" "$HEDEF/web"; mv "$YENI/sunucu" "$YENI/web" "$HEDEF/"; rm -rf "$YENI"

# Ali hesaba bağlıdır: ilk kurulumda yalnız Ali'nin sahibinin hesabı canlıdan KOPYALANIR (canlı kayıt okunur, değişmez). Test ilerlemesi canlıya geçmez.
S="$CANLI/sunucu/veri/karakter-sahipleri.json"
if [ -f "$S" ]; then cp "$S" "$HEDEF/veri/"; ID="$(node -p 'String(JSON.parse(require("fs").readFileSync(process.argv[1],"utf8")).Ali||"")' "$S")"
  mkdir -p "$HEDEF/veri/hesap"; [[ "$ID" =~ ^[1-9][0-9]{8}$ ]] && [ -f "$CANLI/sunucu/veri/hesap/$ID.json" ] && [ ! -f "$HEDEF/veri/hesap/$ID.json" ] && cp "$CANLI/sunucu/veri/hesap/$ID.json" "$HEDEF/veri/hesap/"
else echo "UYARI: karakter-sahipleri.json yok; test sürümünde Ali seçilemez."; fi
chown -R root:root "$HEDEF"; chmod 755 "$HEDEF"; chmod -R a+rX "$HEDEF/sunucu" "$HEDEF/web"; chown -R soncephe:soncephe "$HEDEF/veri"; chmod -R go-rwx "$HEDEF/veri"

cat > "$BIRIM" <<EOF
[Unit]
Description=SON CEPHE ayri test surumu
After=network.target
[Service]
User=soncephe
WorkingDirectory=$HEDEF/sunucu
Environment=NODE_ENV=production PORT=$IC HOST=127.0.0.1 DATA_DIR=$HEDEF/veri WEB_DIR=$HEDEF/web MAC_ISCI=1
ExecStart=$(command -v node) $HEDEF/sunucu/kok.js
Restart=on-failure
RestartSec=3
Nice=10
CPUWeight=20
MemoryMax=1500M
NoNewPrivileges=true
[Install]
WantedBy=multi-user.target
EOF
systemctl daemon-reload; systemctl enable soncephe-test >/dev/null 2>&1; systemctl restart soncephe-test
OK=0; for i in $(seq 40); do case "$(curl -fsS -m 3 "http://127.0.0.1:$IC/saglik" 2>/dev/null || true)" in *'"ok":true'*) OK=1; break;; esac; sleep 1; done
[ "$OK" = 1 ] || { kaldir; echo "HATA: test sürümü açılmadı ve kapatıldı. Canlı oyun değişmedi."; exit 1; }

# adres: https://AD:DIS – canlının Caddy dosyası (soncephe.caddy) değişmez, ayrı dosya eklenir
printf '%s:%s {\n\theader X-Robots-Tag "noindex, nofollow"\n\treverse_proxy 127.0.0.1:%s\n}\n' "$AD" "$DIS" "$IC" > "$SC"
if ! grep -qxF "import $SC" "$CF"; then cp -a "$CF" "$CF.test-yedek"; printf '\nimport %s\n' "$SC" >> "$CF"; fi
if ! caddy validate --config "$CF" --adapter caddyfile >/dev/null 2>&1 || ! systemctl reload caddy; then kaldir; echo "HATA: adres ayarı kabul edilmedi, geri alındı. Canlı oyun değişmedi."; exit 1; fi
if command -v ufw >/dev/null 2>&1 && ufw status | grep -q "Status: active"; then ufw allow "$DIS"/tcp >/dev/null; fi
sleep 3; KOD="$(curl -s -o /dev/null -m 15 -w '%{http_code}' --resolve "$AD:$DIS:127.0.0.1" "https://$AD:$DIS/saglik" || true)"
echo "Canlı oyun: $(systemctl is-active soncephe || true)"; [ "$KOD" = 200 ] && echo "Hazır: https://$AD:$DIS" || echo "Test sunucusu çalışıyor ama adres henüz yanıt vermedi (kod $KOD): https://$AD:$DIS"
