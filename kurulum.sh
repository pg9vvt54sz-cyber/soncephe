#!/usr/bin/env bash
# SON CEPHE – VPS kurulumu (Ubuntu 20.04+ / Debian 11+)
# Kullanım:
#   sudo bash kurulum.sh                      -> güncelleme: kayıtlı adres aynen kullanılır (hiç adres verilmediyse http://SUNUCU_IP:8080)
#   sudo bash kurulum.sh oyun.alanadin.com    -> https://oyun.alanadin.com (Caddy ile otomatik SSL)
#   sudo bash kurulum.sh --geri               -> son güncellemeden önceki çalışan sürüme döner (oyuncu verisi değişmez)
# Güncellemede: yeni sürüm önce ayrı kapıda, boş veriyle denenir; oyuncu olsa da beklenmez ve kimse düşmez (süren maçlar eski süreçte biter, sunucu/devir.js);
# yeni sürüm açılmazsa kendiliğinden önceki sürüme dönülür.
# Alan adı kullanacaksan önce alan adının A kaydını VPS'in IP adresine yönlendir.
set -euo pipefail
SRC="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
DOMAIN="${1:-}"; PORT="${PORT:-8080}"; TARGET="${TARGET:-/opt/soncephe}"
GERI=0; if [ "$DOMAIN" = --geri ]; then GERI=1; DOMAIN=""; fi
ONCEKI="${TARGET}_onceki"; HAZIR="${TARGET}_hazirlik"; YD="${TARGET}_yedek"; BIRIM="/etc/systemd/system/soncephe.service"
[ "$(id -u)" -eq 0 ] || { echo "Root olarak çalıştır: sudo bash kurulum.sh"; exit 1; }
# ---------------------------------------------------------------- oyunun adresi: yanlış yazılan adres oyunu eski adresinden sökmesin
CADDY_K="${CADDY_K:-/etc/caddy}"
alan_dogru() { case "$1" in alanadin.com|*.alanadin.com|*.adin.com|*.site.com|*.alanadi.com|example.com|*.example.com) return 1;; esac; [[ "$1" =~ ^[a-z0-9]([a-z0-9-]*[a-z0-9])?(\.[a-z0-9]([a-z0-9-]*[a-z0-9])?)*\.[a-z][a-z0-9-]*[a-z0-9]$ ]]; }
kayitli_alan() { local f a; while IFS= read -r f; do a="$(sed -n '1s/ {$//p' "$f")"; if alan_dogru "$a"; then echo "$a"; return 0; fi; done < <(ls -1 "$CADDY_K/soncephe.caddy" 2>/dev/null; ls -1r "$CADDY_K"/soncephe.caddy.yedek-* 2>/dev/null); return 0; } # şimdiki ayar, bozuksa en yeni yedekten başlayarak son sağlam adres
if [ "$GERI" = 0 ]; then
  KAYITLI="$(kayitli_alan)"; DOMAIN="${DOMAIN,,}"
  if [ -z "$DOMAIN" ]; then DOMAIN="$KAYITLI"; if [ -n "$DOMAIN" ]; then echo "Oyunun kayıtlı adresi kullanılıyor: $DOMAIN"; fi
  elif ! alan_dogru "$DOMAIN"; then echo "HATA: '$DOMAIN' gerçek bir alan adı değil. Hiçbir şey değiştirilmedi."; echo "Şunu çalıştır: sudo bash kurulum.sh${KAYITLI:+ $KAYITLI}"; exit 1
  elif [ "$DOMAIN" != "$KAYITLI" ] && ! getent hosts "$DOMAIN" >/dev/null; then echo "HATA: $DOMAIN adresi internette bulunamadı (yazım hatası olabilir). Hiçbir şey değiştirilmedi.${KAYITLI:+ Kayıtlı adres: $KAYITLI}"; exit 1
  elif [ -n "$KAYITLI" ] && [ "$DOMAIN" != "$KAYITLI" ]; then echo "UYARI: oyunun adresi $KAYITLI yerine $DOMAIN olacak."; fi
fi
command -v apt-get >/dev/null || { echo "Bu betik Ubuntu/Debian içindir. Diğer sistemlerde Docker kullan (BENIOKU.md)."; exit 1; }

# ---------------------------------------------------------------- oyunu başlatma, sağlık, geri dönüş
var_systemd() { [ -d "/run/systemd/system" ]; }
saglik() { curl -fsS -m 3 "http://127.0.0.1:${1:-$PORT}/saglik" 2>/dev/null; }
saglik_ok() { case "$(saglik "${1:-$PORT}" || true)" in *'"ok":true'*) return 0;; esac; return 1; }
saglik_bekle() { local i; for i in $(seq "${2:-30}"); do if saglik_ok "$1"; then return 0; fi; sleep 1; done; return 1; }
saglik_pid() { saglik | sed -n 's/.*"pid":\([0-9]*\).*/\1/p'; }
kok_pid() { local p; if var_systemd; then p="$(systemctl show -p MainPID --value soncephe 2>/dev/null || true)"; else p="$(pgrep -f "node $TARGET/sunucu/kok.js" | head -1 || true)"; fi; if [ "${p:-0}" -gt 0 ] && tr '\0' ' ' < "/proc/$p/cmdline" 2>/dev/null | grep -q "/kok.js"; then echo "$p"; fi; }
# Oyuncular kopmadan yeni sürüme geçiş: ana işlem (kok.js) yeni süreci açar, o da eskisinden devralır. 1 dönerse eski sürüm çalışmayı sürdürüyor demektir
oyun_yenile() { local k e y i; k="$(kok_pid)"; e="$(saglik_pid || true)"; [ -n "$k" ] && [ -n "$e" ] || return 1; kill -HUP "$k" || return 1
  for i in $(seq 40); do sleep 1; y="$(saglik_pid || true)"; if [ -n "$y" ] && [ "$y" != "$e" ] && saglik_ok; then return 0; fi; done; return 1; }
oyun_yeniden() { # yalnız oyun hizmeti yeniden başlar
  if var_systemd; then systemctl daemon-reload; systemctl reset-failed soncephe 2>/dev/null || true; systemctl restart soncephe || true
  else
    pkill -f "$TARGET/sunucu/(server|kok|ac).js" 2>/dev/null || true
    for _ in $(seq 60); do pgrep -f "$TARGET/sunucu/(server|kok|ac).js" >/dev/null || break; sleep .5; done # eski süreç hesapları yazıp kapansın, sonra yenisi okusun
    sh "$TARGET/sunucu/baslat.sh"
  fi; }
izinler() { # oyun dosyalarını herkes okuyabilir (Caddy); oyuncu verisini (şifre özetleri, imza anahtarı) yalnız oyunun kullanıcısı
  mkdir -p "$TARGET/sunucu/veri"; find "$TARGET" -path "$TARGET/sunucu/veri" -prune -o ! -type l -exec chmod a+rX {} +
  chown -R soncephe: "$TARGET/sunucu/veri"; chmod -R u=rwX,go= "$TARGET/sunucu/veri"; }
geri_don() { # önceki çalışan sürümün dosyaları yerine konur; oyuncu verisine ve hazırlanmış APK'ya dokunulmaz
  [ -f "$ONCEKI/sunucu/server.js" ] || return 1
  rsync -ac --delete --delay-updates --exclude '/sunucu/veri' --exclude '/web/indir' --exclude '/web/unity-icerik' --exclude '/.soncephe.service' --exclude '/.apk.*' "$ONCEKI"/ "$TARGET"/
  if var_systemd && [ -f "$ONCEKI/.soncephe.service" ]; then cp "$ONCEKI/.soncephe.service" "$BIRIM"; fi
  izinler; oyun_yeniden; saglik_bekle "$PORT" 30; }
if [ "$GERI" = 1 ]; then
  [ -f "$ONCEKI/sunucu/server.js" ] || { echo "HATA: saklanmış önceki sürüm yok ($ONCEKI)."; exit 1; }
  if [ -f "$ONCEKI/.soncephe.service" ]; then P="$(sed -n 's/^Environment=PORT=//p' "$ONCEKI/.soncephe.service")"; PORT="${P:-$PORT}"; fi
  echo "==> Önceki sürüme dönülüyor"
  if geri_don; then echo "Önceki sürüm çalışıyor: $(cat "$TARGET/uygulama/surum.txt" 2>/dev/null || true)"; exit 0; fi
  echo "HATA: önceki sürüm de sağlık yanıtı vermedi. Kayıtlar: journalctl -u soncephe -n 50"; exit 1
fi

echo "==> Gerekli paketler"
export DEBIAN_FRONTEND=noninteractive
apt-get update -y
apt-get install -y curl ca-certificates gnupg unzip rsync

echo "==> Node.js (18 veya üstü)"
NODE_OK=0
if command -v node >/dev/null 2>&1; then [ "$(node -p 'process.versions.node.split(".")[0]')" -ge 18 ] && NODE_OK=1; fi
if [ "$NODE_OK" -eq 0 ]; then
  CAND="$(apt-cache policy nodejs 2>/dev/null | awk '/Candidate/{print $2}' | sed 's/^[0-9]*://' | cut -d. -f1)"
  if [ "${CAND:-0}" -ge 18 ] 2>/dev/null; then apt-get install -y nodejs npm
  else curl -fsSL https://deb.nodesource.com/setup_20.x | bash -; apt-get install -y nodejs; fi
fi
node --version

# Dosyaların sıkıştırılmış kopyaları önceden, düşük öncelikle hazırlanır: oyun süreci dosya sıkıştırmakla uğraşmaz
nice -n 15 node "$SRC/sunucu/sikistir.js" "$SRC/web" || echo "UYARI: sıkıştırılmış kopyalar hazırlanamadı (oyun yine çalışır)"

id soncephe >/dev/null 2>&1 || useradd --system --no-create-home --shell /usr/sbin/nologin soncephe

# Yeni sürüm önce canlıya dokunmadan denenir: ayrı klasör, ayrı kapı, geçici boş veri. Açılmazsa kurulum burada durur
echo "==> Yeni sürüm deneniyor (canlı oyun çalışmaya devam ediyor)"
DVERI=""; DPID=""
dene_dur() { [ -z "$DPID" ] || { kill "$DPID" 2>/dev/null || true; wait "$DPID" 2>/dev/null || true; }; DPID=""; }
dene_temizle() { dene_dur; [ -z "$DVERI" ] || rm -rf "$DVERI"; DVERI=""; rm -rf "$HAZIR"; }
trap dene_temizle EXIT
rm -rf "$HAZIR"; mkdir -p "$HAZIR/sunucu" "$HAZIR/web"; rsync -a --exclude '/veri' --exclude '/node_modules' "$SRC/sunucu"/ "$HAZIR/sunucu"/; cp "$SRC/web/index.html" "$HAZIR/web/"
[ ! -d "$TARGET/sunucu/node_modules" ] || cp -a "$TARGET/sunucu/node_modules" "$HAZIR/sunucu/"
(cd "$HAZIR/sunucu" && npm install --omit=dev --no-audit --no-fund) || { echo "HATA: sunucu modülleri kurulamadı. Kurulum durduruldu; canlı oyun DEĞİŞMEDİ."; exit 1; }
chmod -R a+rX "$HAZIR"; DVERI="$(mktemp -d)"; chown soncephe: "$DVERI"; chmod 700 "$DVERI"
DPORT="$(node -e 'const s=require("net").createServer().listen(0,"127.0.0.1",()=>{console.log(s.address().port);s.close()})')"
(cd "$HAZIR/sunucu"; exec setpriv --reuid=soncephe --regid=soncephe --clear-groups env -i PATH="$PATH" PORT="$DPORT" HOST=127.0.0.1 DATA_DIR="$DVERI" WEB_DIR="$HAZIR/web" MAC_ISCI=1 "$(command -v node)" "$HAZIR/sunucu/server.js" > "$HAZIR/deneme.log" 2>&1) & DPID=$!
DENE=1; saglik_bekle "$DPORT" "${DENEME_SN:-60}" || DENE=0
# hesap açılabiliyor mu (şifre modülü ve veri yazma da denenmiş olur; bu hesap yalnız geçici klasördedir)
if [ "$DENE" = 1 ]; then case "$(curl -sS -m 10 -H 'Content-Type: application/json' -d '{"uyg":1,"ad":"deneme","sifre":"gecici-1234","kosul":1}' "http://127.0.0.1:$DPORT/api/kayit" 2>&1 || true)" in *'"hesap"'*) ;; *) DENE=0;; esac; fi
if [ "$DENE" = 0 ]; then
  echo "---- deneme kaydı"; tail -n 25 "$HAZIR/deneme.log"; echo "----"
  echo "HATA: yeni sürüm sağlık denemesini geçemedi. Kurulum durduruldu; canlı oyun DEĞİŞMEDİ ve çalışmaya devam ediyor."; exit 1
fi
dene_dur; echo "Yeni sürüm denemeyi geçti."

# Oyuncu olsa da beklenmez. Ana işlem ve hizmet ayarı değişmediyse geçiş oyuncular bağlıyken yapılır; değiştiyse (ilk kez) hizmet bir kez yeniden başlar
ESKI_KOK="$(cksum < "$TARGET/sunucu/kok.js" 2>/dev/null || true)"; ESKI_BIRIM="$(cksum < "$BIRIM" 2>/dev/null || true)"

echo "==> Dosyalar: $TARGET"
mkdir -p "$TARGET"
# Çalışan sürüm geri dönüş için saklanır (yalnız 1 adet). Değişmeyen dosyalar sabit bağdır: diskte ikinci kez yer kaplamaz.
# Canlı sürüm şu anda yanıt vermiyorsa eldeki eski (çalıştığı bilinen) kopya korunur.
if [ "$SRC" != "$TARGET" ] && [ -f "$TARGET/sunucu/server.js" ] && { [ ! -d "$ONCEKI" ] || saglik_ok; }; then
  rm -rf "$ONCEKI.yeni"; mkdir -p "$ONCEKI.yeni"
  if rsync -a --link-dest="$TARGET"/ --exclude '/sunucu/veri' --exclude '/web/indir' --exclude '/web/unity-icerik' --exclude '/.apk.*' "$TARGET"/ "$ONCEKI.yeni"/; then
    [ ! -f "$BIRIM" ] || cp -p "$BIRIM" "$ONCEKI.yeni/.soncephe.service"
    rm -rf "$ONCEKI"; mv "$ONCEKI.yeni" "$ONCEKI"; echo "Çalışan sürüm saklandı: $ONCEKI (dönmek için: sudo bash kurulum.sh --geri)"
  else rm -rf "$ONCEKI.yeni"; echo "HATA: çalışan sürüm saklanamadı (disk dolu olabilir). Kurulum durduruldu; canlı oyun DEĞİŞMEDİ."; exit 1; fi
fi
rm -f "$TARGET/web/paket.json" # kopyalama sürerken uygulamalara güncelleme sunulmaz (liste en son yazılır)
# Güncellemeden önce hesap verisinin yedeği alınır; en yeni 5 yedek tutulur. Geri dönmek için: oyunu durdur, arşivi "$TARGET/sunucu" içine aç, oyunu başlat
if [ -n "$(ls -A "$TARGET/sunucu/veri" 2>/dev/null)" ]; then
  mkdir -p "$YD"; chmod 700 "$YD"
  if tar -C "$TARGET/sunucu" --warning=no-file-changed --exclude='veri/sunucu.log' --exclude='veri/yedek' --exclude='*.tmp' --exclude='*.simdi' -czf "$YD/hesaplar-$(date +%Y%m%d-%H%M%S).tar.gz" veri || [ $? = 1 ]; then echo "Hesaplar yedeklendi: $YD"; else echo "HATA: hesaplar yedeklenemedi, kurulum durduruldu (oyun çalışmaya devam ediyor)."; exit 1; fi
  ls -1t "$YD"/hesaplar-*.tar.gz | tail -n +6 | while read -r E; do rm -f -- "$E"; done
fi
# -c: dosyalar içeriğine göre karşılaştırılır (boyutu ve saati aynı kalmış değişik dosya atlanmasın)
if [ "$SRC" != "$TARGET" ]; then rsync -ac --delete --delay-updates --exclude 'sunucu/veri' --exclude 'sunucu/node_modules' --exclude '/web/paket.json' --exclude '/web/indir' --exclude '/web/unity-icerik' "$SRC"/ "$TARGET"/; fi
# Uygulamaların (APK, IPA, EXE) parçalı güncellemesi için kaynak listesi: her dosyanın yolu, boyutu ve SHA-256 özeti
node "$TARGET/sunucu/paket_uret.js" "$TARGET/web" "$(cat "$TARGET/uygulama/surum.txt" 2>/dev/null | tr -d ' \r\n')" || echo "UYARI: kaynak listesi üretilemedi (oyun çalışır, uygulamalar güncelleme almaz)"
mkdir -p "$TARGET/web/unity-icerik" # Unity uygulamasının oyun içi güncellemesi (Unity/Belgeler/GUNCELLEME.md): kurulumlar bu klasöre dokunmaz
mkdir -p "$TARGET/sunucu/node_modules"; rsync -a --delete --delay-updates "$HAZIR/sunucu/node_modules"/ "$TARGET/sunucu/node_modules"/ # denemede çalıştığı görülen modüller
dene_temizle; trap - EXIT; cd "$TARGET/sunucu"; izinler

BIND=0.0.0.0; [ -n "$DOMAIN" ] && BIND=127.0.0.1
mkdir -p /etc/systemd/system
cat > "$BIRIM" <<EOF
[Unit]
Description=SON CEPHE oyun sunucusu
After=network.target

[Service]
User=soncephe
WorkingDirectory=$TARGET/sunucu
Environment=PORT=$PORT
Environment=HOST=$BIND
EnvironmentFile=-/etc/soncephe/livekit.env
# isteğe bağlı: ikinci maç sunucusu ve sınırlar (BENIOKU.md > Kalabalık)
EnvironmentFile=-/etc/soncephe/mac.env
LimitNOFILE=65536
ExecStart=$(command -v node) $TARGET/sunucu/kok.js
ExecReload=/bin/kill -HUP \$MAINPID
Restart=always
RestartSec=3
NoNewPrivileges=true
UMask=0077

[Install]
WantedBy=multi-user.target
EOF
# Günlük veri yedeği: her gece bir arşiv, en yeni 7'si kalır (yalnız root okur)
cat > /etc/systemd/system/soncephe-yedek.service <<EOF
[Unit]
Description=SON CEPHE günlük veri yedeği

[Service]
Type=oneshot
ExecStart=$(command -v node) $TARGET/sunucu/yedek.js $YD $TARGET/sunucu/veri
Nice=19
IOSchedulingClass=idle
UMask=0077
EOF
cat > /etc/systemd/system/soncephe-yedek.timer <<EOF
[Unit]
Description=SON CEPHE günlük veri yedeği (her gece)

[Timer]
OnCalendar=*-*-* 04:20:00
RandomizedDelaySec=600
Persistent=true

[Install]
WantedBy=timers.target
EOF
if var_systemd; then
  systemctl daemon-reload
  systemctl enable soncephe >/dev/null
  systemctl enable --now soncephe-yedek.timer >/dev/null 2>&1 || echo "UYARI: günlük yedek zamanlayıcısı açılamadı"
else
  echo "UYARI: systemd yok; sunucu arka planda başlatılıyor (yeniden başlatmada elle: bash $TARGET/sunucu/baslat.sh)"
  printf '#!/bin/sh\nsu -s /bin/sh soncephe -c "umask 077; cd %s/sunucu && PORT=%s HOST=%s YEDEK_DIR=%s/sunucu/veri/yedek nohup %s %s/sunucu/kok.js >> veri/sunucu.log 2>&1 &"\n' "$TARGET" "$PORT" "$BIND" "$TARGET" "$(command -v node)" "$TARGET" > "$TARGET/sunucu/baslat.sh"
fi
CANLI=0; if [ -n "$ESKI_KOK" ] && [ "$ESKI_KOK" = "$(cksum < "$TARGET/sunucu/kok.js")" ] && { ! var_systemd || [ "$ESKI_BIRIM" = "$(cksum < "$BIRIM")" ]; } && [ -n "$(kok_pid)" ]; then CANLI=1; fi
if [ "$CANLI" = 1 ]; then
  echo "==> Oyuncular bağlı kalırken yeni sürüme geçiliyor"
  if oyun_yenile; then echo "Geçiş tamam: kimse düşmedi; süren maçlar eski süreçte bitecek."
  else
    echo "---- oyunun son kayıtları"; if var_systemd; then journalctl -u soncephe -n 25 --no-pager 2>/dev/null || true; else tail -n 25 "$TARGET/sunucu/veri/sunucu.log" 2>/dev/null || true; fi; echo "----"
    if saglik_ok && [ -f "$ONCEKI/sunucu/server.js" ]; then rsync -ac --delete --delay-updates --exclude '/sunucu/veri' --exclude '/web/indir' --exclude '/web/unity-icerik' --exclude '/.soncephe.service' --exclude '/.apk.*' "$ONCEKI"/ "$TARGET"/; izinler; echo "HATA: yeni sürüm devralamadı. Önceki sürüm hiç kapanmadan çalışıyor; güncelleme YAPILMADI. Yukarıdaki kayıtları gönder."; exit 1; fi
    oyun_yeniden
  fi
else oyun_yeniden; fi
# Yeni sürüm 30 saniye içinde sağlık yanıtı vermezse kendiliğinden önceki sürüme dönülür
if ! saglik_bekle "$PORT" 30; then
  echo "---- oyunun son kayıtları"; if var_systemd; then journalctl -u soncephe -n 25 --no-pager 2>/dev/null || true; else tail -n 25 "$TARGET/sunucu/veri/sunucu.log" 2>/dev/null || true; fi; echo "----"
  if [ ! -f "$ONCEKI/sunucu/server.js" ]; then echo "HATA: oyun sunucusu açılmadı (saklanmış önceki sürüm yok)."; exit 1; fi
  echo "HATA: yeni sürüm 30 saniye içinde sağlık yanıtı vermedi; önceki sürüme dönülüyor."
  if geri_don; then echo "ÖNCEKİ SÜRÜME DÖNÜLDÜ: oyun önceki sürümle çalışıyor, hesaplar duruyor. Güncelleme YAPILMADI; yukarıdaki kayıtları gönder."
  else echo "HATA: önceki sürüm de sağlık yanıtı vermedi. Kayıtlar: journalctl -u soncephe -n 50. Veri yedeği: $YD"; fi
  exit 1
fi

if [ -n "$DOMAIN" ]; then
  echo "==> Caddy (HTTPS) – $DOMAIN"
  if ! command -v caddy >/dev/null 2>&1; then
    apt-get install -y debian-keyring debian-archive-keyring apt-transport-https
    curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/gpg.key' | gpg --dearmor --yes -o /usr/share/keyrings/caddy-stable-archive-keyring.gpg
    curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/debian.deb.txt' > /etc/apt/sources.list.d/caddy-stable.list
    apt-get update -y && apt-get install -y caddy
  fi
  # Oyunun ayarı ayrı dosyadadır; Caddy'de başka sitelerin varsa onlara dokunulmaz. Eski ayar her seferinde yedeklenir.
  CF="$CADDY_K/Caddyfile"; SC="$CADDY_K/soncephe.caddy"; mkdir -p "$CADDY_K"; touch "$CF" "$SC"
  ZAMAN="$(date +%Y%m%d-%H%M%S)"; cp -p "$CF" "$CF.yedek-$ZAMAN"; cp -p "$SC" "$SC.yedek-$ZAMAN"
  # Caddy ayarı yenilenince (sertifika, başka site eklenmesi) oyundakilerin bağlantısı kopmasın: açık bağlantılar 1 saat korunur (Caddy 2.7+)
  KORU=""; CV="$(caddy version 2>/dev/null | sed 's/^v//; s/[^0-9.].*//')"; if [ -n "$CV" ] && [ "$(printf '2.7.0\n%s\n' "$CV" | sort -V | head -1)" = "2.7.0" ]; then KORU=" {
		stream_close_delay 1h
	}"; fi
  # Oyun dosyalarını Caddy diskten verir; oyun sürecine yalnız bağlantı, hesap ve sağlık istekleri gider.
  caddy_yaz() { if [ "$1" = ayri ]; then cat > "$SC" <<EOF
$DOMAIN {
	@ses path /rtc /rtc/*
	handle @ses {
		reverse_proxy 127.0.0.1:7880
	}
	@oyun path /ws /api/* /saglik
	handle @oyun {
		reverse_proxy 127.0.0.1:$PORT$KORU
	}
	handle {
		root * $TARGET/web
		header X-Content-Type-Options nosniff
		header Referrer-Policy strict-origin-when-cross-origin
		# Kod 'private': aradaki CDN (Cloudflare vb.) saklamaz ve süresini değiştirmez; yoksa oyuncular güncellemeden sonra saatlerce eski oyunu görür
		@belge path / *.html
		header @belge Cache-Control "no-cache, no-transform"
		header @belge X-Frame-Options SAMEORIGIN
		header @belge Content-Security-Policy "frame-ancestors 'self'; object-src 'none'; base-uri 'self'"
		@kod not path / *.html /mj/* /m/* /s/* /img/*
		header @kod Cache-Control "private, no-cache"
		@surumlu {
			path /mj/* /m/* /s/* /img/*
			query v=*
		}
		header @surumlu Cache-Control "public, max-age=604800"
		@surumsuz {
			path /mj/* /m/* /s/* /img/*
			not query v=*
		}
		header @surumsuz Cache-Control "public, no-cache"
		header /sw.js Service-Worker-Allowed /
		@uyg header_regexp Origin ^(soncephe://oyun|capacitor://localhost|ionic://localhost|https?://localhost)\$
		header @uyg Access-Control-Allow-Origin {http.request.header.Origin}
		header @uyg Access-Control-Expose-Headers "Content-Range, Content-Length, ETag"
		header @uyg +Vary Origin
		@sor method OPTIONS
		handle @sor {
			header Access-Control-Allow-Methods "GET, HEAD, OPTIONS"
			header Access-Control-Allow-Headers Range
			header Access-Control-Max-Age 86400
			respond 204
		}
		@aralik header Range *
		handle @aralik {
			file_server
		}
		handle {
			encode gzip
			file_server {
				precompressed gzip
			}
		}
	}
}
EOF
  else cat > "$SC" <<EOF
$DOMAIN {
	encode gzip
	@ses path /rtc /rtc/*
	reverse_proxy @ses 127.0.0.1:7880
	reverse_proxy 127.0.0.1:$PORT$KORU
}
EOF
  fi; chmod 644 "$SC"; }
  caddy_ayni() { cmp -s "$CF" "$CF.yedek-$ZAMAN" && cmp -s "$SC" "$SC.yedek-$ZAMAN" && { ! var_systemd || systemctl is-active --quiet caddy; } && curl -s -o /dev/null -m 5 -k --resolve "$DOMAIN:443:127.0.0.1" "https://$DOMAIN/index.html"; } # ayar aynıysa Caddy yenilenmez: açık bağlantılara dokunulmaz
  caddy_yenile() { if var_systemd; then systemctl enable caddy >/dev/null; systemctl reload-or-restart caddy; else caddy reload --config "$CF" 2>/dev/null || caddy start --config "$CF"; fi; }
  caddy_yaz ayri
  if ! caddy validate --config "$SC" --adapter caddyfile >/dev/null 2>&1; then caddy_yaz tek; fi
  if ! grep -qxF "import $SC" "$CF"; then node "$TARGET/sunucu/caddy_ayar.js" "$CF" "$DOMAIN" "$SC"; fi
  if ! caddy validate --config "$CF" --adapter caddyfile >/dev/null 2>&1; then
    cp -p "$CF.yedek-$ZAMAN" "$CF"; cp -p "$SC.yedek-$ZAMAN" "$SC"
    echo "HATA: Caddy ayarı doğrulanamadı; eski ayar geri yüklendi. Oyun sunucusu çalışıyor ama HTTPS ayarı değişmedi."; exit 1
  fi
  if caddy_ayni; then rm -f "$CF.yedek-$ZAMAN" "$SC.yedek-$ZAMAN"; echo "Caddy ayarı aynı, dokunulmadı."; else caddy_yenile; fi
  # Caddy dosyaları okuyamıyorsa (izin vb.) eski düzene dönülür: site açık kalır
  sleep 2; KOD="$(curl -s -o /dev/null -m 10 -w '%{http_code}' -k --resolve "$DOMAIN:443:127.0.0.1" "https://$DOMAIN/index.html" || true)"
  case "$KOD" in 403|404|500) echo "UYARI: Caddy oyun dosyalarını okuyamadı ($KOD); dosyaları oyun sunucusu verecek."; caddy_yaz tek; caddy_yenile;; esac
  case "$(curl -s -m 10 -k --resolve "$DOMAIN:443:127.0.0.1" "https://$DOMAIN/saglik" || true)" in *'"ok":true'*) echo "Adres denetimi: https://$DOMAIN oyuna bağlı.";; *) echo "UYARI: https://$DOMAIN oyuna bağlanmıyor. Bu çıktıyı gönder; Caddy kayıtları: journalctl -u caddy -n 30";; esac
  # Sesli konuşma sunucusu (LiveKit, ücretsiz, bu makinede). Kurulamazsa oyun etkilenmez. İstemiyorsan: SES=0 bash kurulum.sh alan.adi
  if [ "${SES:-1}" = 1 ] && var_systemd; then
    LKO="$(cksum < /etc/soncephe/livekit.env 2>/dev/null || true)" # ses anahtarı değişmediyse oyun ikinci kez yeniden başlatılmaz (oyuncular iki kez düşmesin)
    if bash "$TARGET/livekit_kur.sh" "$DOMAIN"; then if [ "$LKO" != "$(cksum < /etc/soncephe/livekit.env 2>/dev/null || true)" ]; then systemctl restart soncephe; saglik_bekle "$PORT" 30 || true; fi; else echo "Sesli konuşma sunucusu kurulamadı; oyun, yalnız takıma açık eski ses yoluyla çalışmayı sürdürür."; fi
  fi
fi

if command -v ufw >/dev/null 2>&1 && ufw status | grep -q "Status: active"; then
  ufw allow 80/tcp >/dev/null; ufw allow 443/tcp >/dev/null; [ -z "$DOMAIN" ] && ufw allow "$PORT"/tcp >/dev/null
fi

echo "==> Kontrol"
saglik && echo
# görme özelliği sürüm 55'te oyundan kalktı: eski izin kaydı da silinir
(cd "$TARGET/sunucu" && node yetki.js gorsil) || true
# oyun içi yönetim (ban, eşya gönderme): yalnız bir kez ve yalnız bu adla kayıtlı hesap varsa. Geri almak: node sunucu/yetki.js yonetici al Ali
(cd "$TARGET/sunucu" && node yetki.js yoneticiilk Ali) || true
# özel araçlar ve desenler: yalnız bu adlarla kayıtlı hesaplara, ad başına bir kez. Geri almak: node sunucu/yetki.js ozel al Esma
(cd "$TARGET/sunucu" && node yetki.js ozelilk Ali Esma) || true
# ikilide Fatih: yalnız bu adlarla kayıtlı hesaplara, ad başına bir kez. Yeniden vermek: node sunucu/yetki.js fatih Ali ikili
(cd "$TARGET/sunucu" && node yetki.js fatihilk Ali Esma) || true
IP="$(curl -fsS https://api.ipify.org 2>/dev/null || hostname -I | awk '{print $1}')"
# Android uygulaması: hazır kabuk + güncel oyun, bu sunucudaki sabit anahtarla imzalanır (arka planda, düşük öncelikle; oyun beklemez). İstemiyorsan: APK=0
if [ "${APK:-1}" = 1 ] && [ -s "$TARGET/uygulama/kabuk/android.kabuk" ]; then
  if [ -n "$DOMAIN" ]; then APK_SUNUCU="wss://$DOMAIN/ws"; APK_SAYFA="https://$DOMAIN/indir/index.html"; else APK_SUNUCU="ws://$IP:$PORT/ws"; APK_SAYFA="http://$IP:$PORT/indir/index.html"; fi
  APK_KOMUT="exec nice -n 19 bash $TARGET/apk_paketle.sh $APK_SUNUCU"
  if var_systemd && command -v systemd-run >/dev/null; then systemctl reset-failed soncephe-apk 2>/dev/null || true; systemd-run --quiet --collect --unit=soncephe-apk --property=IOSchedulingClass=idle --property=StandardOutput=append:/var/log/soncephe-apk.log --property=StandardError=append:/var/log/soncephe-apk.log /bin/bash -c "$APK_KOMUT" 2>/dev/null || (setsid nohup bash -c "$APK_KOMUT" >> /var/log/soncephe-apk.log 2>&1 &)
  else (setsid nohup bash -c "$APK_KOMUT" >> /var/log/soncephe-apk.log 2>&1 &); fi
  echo; echo "Android uygulaması arka planda hazırlanıyor (1-3 dakika): $APK_SAYFA"; echo "  Günlük: /var/log/soncephe-apk.log    İmza anahtarı: /etc/soncephe/apk (yedekle, kimseyle paylaşma)"
fi
echo
if [ -n "$DOMAIN" ]; then echo "Hazır: https://$DOMAIN   (SSL sertifikası ilk açılışta birkaç saniye sürebilir)"; else echo "Hazır: http://$IP:$PORT"; echo "Not: iPhone'da ana ekrana tam ekran uygulama olarak eklemek ve jiroskop için HTTPS gerekir: sudo bash kurulum.sh alan.adin.com"; fi
if var_systemd; then echo "Kayıtlar: journalctl -u soncephe -f    Yeniden başlat: systemctl restart soncephe"; else echo "Kayıtlar: $TARGET/sunucu/veri/sunucu.log"; fi
