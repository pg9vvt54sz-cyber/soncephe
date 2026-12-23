#!/usr/bin/env bash
# SON CEPHE – VPS kurulumu (Ubuntu 20.04+ / Debian 11+)
# Kullanım:
#   sudo bash kurulum.sh                      -> http://SUNUCU_IP:8080
#   sudo bash kurulum.sh oyun.alanadin.com    -> https://oyun.alanadin.com (Caddy ile otomatik SSL)
# Alan adı kullanacaksan önce alan adının A kaydını VPS'in IP adresine yönlendir.
set -euo pipefail
SRC="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
DOMAIN="${1:-}"; PORT="${PORT:-8080}"; TARGET=/opt/soncephe
[ "$(id -u)" -eq 0 ] || { echo "Root olarak çalıştır: sudo bash kurulum.sh"; exit 1; }
command -v apt-get >/dev/null || { echo "Bu betik Ubuntu/Debian içindir. Diğer sistemlerde Docker kullan (BENIOKU.md)."; exit 1; }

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

echo "==> Dosyalar: $TARGET"
mkdir -p "$TARGET"
rm -f "$TARGET/web/paket.json" # kopyalama sürerken uygulamalara güncelleme sunulmaz (liste en son yazılır)
# Güncellemeden önce hesap verisinin yedeği alınır; en yeni 5 yedek tutulur. Geri dönmek için: oyunu durdur, arşivi "$TARGET/sunucu" içine aç, oyunu başlat
if [ -n "$(ls -A "$TARGET/sunucu/veri" 2>/dev/null)" ]; then
  YD="${TARGET}_yedek"; mkdir -p "$YD"; chmod 700 "$YD"
  if tar -C "$TARGET/sunucu" --warning=no-file-changed --exclude='veri/sunucu.log' -czf "$YD/hesaplar-$(date +%Y%m%d-%H%M%S).tar.gz" veri || [ $? = 1 ]; then echo "Hesaplar yedeklendi: $YD"; else echo "HATA: hesaplar yedeklenemedi, kurulum durduruldu (oyun çalışmaya devam ediyor)."; exit 1; fi
  ls -1t "$YD"/hesaplar-*.tar.gz | tail -n +6 | while read -r E; do rm -f -- "$E"; done
fi
if [ "$SRC" != "$TARGET" ]; then rsync -a --delete --delay-updates --exclude 'sunucu/veri' --exclude 'sunucu/node_modules' --exclude '/web/paket.json' --exclude '/web/indir' "$SRC"/ "$TARGET"/; fi
# Uygulamaların (APK, IPA, EXE) parçalı güncellemesi için kaynak listesi: her dosyanın yolu, boyutu ve SHA-256 özeti
node "$TARGET/sunucu/paket_uret.js" "$TARGET/web" "$(cat "$TARGET/uygulama/surum.txt" 2>/dev/null | tr -d ' \r\n')" || echo "UYARI: kaynak listesi üretilemedi (oyun çalışır, uygulamalar güncelleme almaz)"
cd "$TARGET/sunucu" && npm install --omit=dev --no-audit --no-fund
id soncephe >/dev/null 2>&1 || useradd --system --no-create-home --shell /usr/sbin/nologin soncephe
mkdir -p "$TARGET/sunucu/veri"; chmod -R a+rX "$TARGET"; chown -R soncephe: "$TARGET/sunucu/veri"

BIND=0.0.0.0; [ -n "$DOMAIN" ] && BIND=127.0.0.1
cat > /etc/systemd/system/soncephe.service <<EOF
[Unit]
Description=SON CEPHE oyun sunucusu
After=network.target

[Service]
User=soncephe
WorkingDirectory=$TARGET/sunucu
Environment=PORT=$PORT
Environment=HOST=$BIND
EnvironmentFile=-/etc/soncephe/livekit.env
ExecStart=$(command -v node) $TARGET/sunucu/server.js
Restart=always
RestartSec=3
NoNewPrivileges=true

[Install]
WantedBy=multi-user.target
EOF
if [ -d /run/systemd/system ]; then
  systemctl daemon-reload
  systemctl enable soncephe >/dev/null
  systemctl restart soncephe
else
  echo "UYARI: systemd yok; sunucu arka planda başlatılıyor (yeniden başlatmada elle: bash $TARGET/sunucu/baslat.sh)"
  printf '#!/bin/sh\nsu -s /bin/sh soncephe -c "cd %s/sunucu && PORT=%s HOST=%s nohup node server.js >> veri/sunucu.log 2>&1 &"\n' "$TARGET" "$PORT" "$BIND" > "$TARGET/sunucu/baslat.sh"
  pkill -f "$TARGET/sunucu/server.js" 2>/dev/null || true
  for _ in $(seq 60); do pgrep -f "$TARGET/sunucu/server.js" >/dev/null || break; sleep .5; done # eski süreç hesapları yazıp kapansın, sonra yenisi okusun
  su -s /bin/sh soncephe -c "cd $TARGET/sunucu && PORT=$PORT HOST=$BIND nohup node $TARGET/sunucu/server.js >> veri/sunucu.log 2>&1 &"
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
  CF=/etc/caddy/Caddyfile; SC=/etc/caddy/soncephe.caddy; mkdir -p /etc/caddy; touch "$CF" "$SC"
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
		# Kod 'private': aradaki CDN (Cloudflare vb.) saklamaz ve süresini değiştirmez; yoksa oyuncular güncellemeden sonra saatlerce eski oyunu görür
		@belge path / *.html /sw.js
		header @belge Cache-Control "no-cache, no-transform"
		@kod not path / *.html /sw.js /mj/* /m/* /s/* /img/*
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
  caddy_yenile() { if [ -d /run/systemd/system ]; then systemctl enable caddy >/dev/null; systemctl reload-or-restart caddy; else caddy reload --config "$CF" 2>/dev/null || caddy start --config "$CF"; fi; }
  caddy_yaz ayri
  if ! caddy validate --config "$SC" --adapter caddyfile >/dev/null 2>&1; then caddy_yaz tek; fi
  if ! grep -qxF "import $SC" "$CF"; then node "$TARGET/sunucu/caddy_ayar.js" "$CF" "$DOMAIN" "$SC"; fi
  if ! caddy validate --config "$CF" --adapter caddyfile >/dev/null 2>&1; then
    cp -p "$CF.yedek-$ZAMAN" "$CF"; cp -p "$SC.yedek-$ZAMAN" "$SC"
    echo "HATA: Caddy ayarı doğrulanamadı; eski ayar geri yüklendi. Oyun sunucusu çalışıyor ama HTTPS ayarı değişmedi."; exit 1
  fi
  caddy_yenile
  # Caddy dosyaları okuyamıyorsa (izin vb.) eski düzene dönülür: site açık kalır
  sleep 2; KOD="$(curl -s -o /dev/null -m 10 -w '%{http_code}' -k --resolve "$DOMAIN:443:127.0.0.1" "https://$DOMAIN/index.html" || true)"
  case "$KOD" in 403|404|500) echo "UYARI: Caddy oyun dosyalarını okuyamadı ($KOD); dosyaları oyun sunucusu verecek."; caddy_yaz tek; caddy_yenile;; esac
  # Sesli konuşma sunucusu (LiveKit, ücretsiz, bu makinede). Kurulamazsa oyun etkilenmez. İstemiyorsan: SES=0 bash kurulum.sh alan.adi
  if [ "${SES:-1}" = 1 ] && [ -d /run/systemd/system ]; then
    if bash "$TARGET/livekit_kur.sh" "$DOMAIN"; then systemctl restart soncephe; else echo "Sesli konuşma sunucusu kurulamadı; oyun, yalnız takıma açık eski ses yoluyla çalışmayı sürdürür."; fi
  fi
fi

if command -v ufw >/dev/null 2>&1 && ufw status | grep -q "Status: active"; then
  ufw allow 80/tcp >/dev/null; ufw allow 443/tcp >/dev/null; [ -z "$DOMAIN" ] && ufw allow "$PORT"/tcp >/dev/null
fi

sleep 3
echo "==> Kontrol"
curl -fsS "http://127.0.0.1:$PORT/saglik" && echo
# "görme" yetkisi: yalnız bir kez ve yalnız bu adla kayıtlı hesap varsa verilir. Geri almak: node sunucu/yetki.js al Ali
(cd "$TARGET/sunucu" && node yetki.js ilk Ali) || true
# oyun içi yönetim (ban, eşya gönderme): yalnız bir kez ve yalnız bu adla kayıtlı hesap varsa. Geri almak: node sunucu/yetki.js yonetici al Ali
(cd "$TARGET/sunucu" && node yetki.js yoneticiilk Ali) || true
# özel araçlar ve desenler: yalnız bu adlarla kayıtlı hesaplara, ad başına bir kez. Geri almak: node sunucu/yetki.js ozel al Esma
(cd "$TARGET/sunucu" && node yetki.js ozelilk Ali Esma) || true
IP="$(curl -fsS https://api.ipify.org 2>/dev/null || hostname -I | awk '{print $1}')"
# Android uygulaması: hazır kabuk + güncel oyun, bu sunucudaki sabit anahtarla imzalanır (arka planda, düşük öncelikle; oyun beklemez). İstemiyorsan: APK=0
if [ "${APK:-1}" = 1 ] && [ -s "$TARGET/uygulama/kabuk/android.kabuk" ]; then
  if [ -n "$DOMAIN" ]; then APK_SUNUCU="wss://$DOMAIN/ws"; APK_SAYFA="https://$DOMAIN/indir/index.html"; else APK_SUNUCU="ws://$IP:$PORT/ws"; APK_SAYFA="http://$IP:$PORT/indir/index.html"; fi
  APK_KOMUT="exec nice -n 19 bash $TARGET/apk_paketle.sh $APK_SUNUCU"
  if [ -d /run/systemd/system ] && command -v systemd-run >/dev/null; then systemctl reset-failed soncephe-apk 2>/dev/null || true; systemd-run --quiet --collect --unit=soncephe-apk --property=IOSchedulingClass=idle --property=StandardOutput=append:/var/log/soncephe-apk.log --property=StandardError=append:/var/log/soncephe-apk.log /bin/bash -c "$APK_KOMUT" 2>/dev/null || (setsid nohup bash -c "$APK_KOMUT" >> /var/log/soncephe-apk.log 2>&1 &)
  else (setsid nohup bash -c "$APK_KOMUT" >> /var/log/soncephe-apk.log 2>&1 &); fi
  echo; echo "Android uygulaması arka planda hazırlanıyor (1-3 dakika): $APK_SAYFA"; echo "  Günlük: /var/log/soncephe-apk.log    İmza anahtarı: /etc/soncephe/apk (yedekle, kimseyle paylaşma)"
fi
echo
if [ -n "$DOMAIN" ]; then echo "Hazır: https://$DOMAIN   (SSL sertifikası ilk açılışta birkaç saniye sürebilir)"; else echo "Hazır: http://$IP:$PORT"; echo "Not: iPhone'da ana ekrana tam ekran uygulama olarak eklemek ve jiroskop için HTTPS gerekir: sudo bash kurulum.sh alan.adin.com"; fi
if [ -d /run/systemd/system ]; then echo "Kayıtlar: journalctl -u soncephe -f    Yeniden başlat: systemctl restart soncephe"; else echo "Kayıtlar: $TARGET/sunucu/veri/sunucu.log"; fi
