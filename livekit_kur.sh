#!/usr/bin/env bash
# SON CEPHE – sesli sohbet sunucusu (LiveKit) kurulumu. Ubuntu 22.04+/Debian 12+, systemd.
#   sudo bash livekit_kur.sh oyun.alanadin.com                  kur / güncelle (tekrar çalıştırmak güvenlidir)
#   sudo bash livekit_kur.sh oyun.alanadin.com --anahtar-yenile API anahtarını değiştir
# İsteğe bağlı ortam: LK_TCP=7881 LK_UDP=7882 LK_TURN=3478 (kapı çakışırsa), LK_IP=<sunucunun genel IPv4'ü> (otomatik bulunamazsa)
# Çalışan başka hiçbir hizmete dokunmaz; Caddy ayarını değiştirmez, eklenecek satırları yazar.
set -euo pipefail
SURUM=1.14.1
case "$(uname -m)" in # özetler resmî sürümün checksums.txt dosyasındandır
  x86_64) MIMARI=amd64; OZET=29343c0fec9fd0ef87e68fd339eb7aae4b8c9c22217db7b5695bb0290f91eb54 ;;
  aarch64|arm64) MIMARI=arm64; OZET=b1c0e69aee187f43b31bf819abd269458a1d592cea10a6b2e7b839739740d21b ;;
  *) echo "HATA: desteklenmeyen işlemci: $(uname -m)"; exit 1 ;;
esac
HEDEF=/opt/soncephe-livekit; AYAR=/etc/soncephe; ENVD=$AYAR/livekit.env; YAML=$AYAR/livekit.yaml; KIM=soncephe-ses; HIZMET=soncephe-livekit
BIRIM=/etc/systemd/system/$HIZMET.service; HTTP=7880; TCP=${LK_TCP:-7881}; UDP=${LK_UDP:-7882}; TURN=${LK_TURN:-3478}; IPV4=${LK_IP:-}
dur() { echo "HATA: $*" >&2; exit 1; }

[ "$(id -u)" -eq 0 ] || dur "Root olarak çalıştır: sudo bash livekit_kur.sh <alan adı>"
DOMAIN="${1:-}"; YENILE=0; [ "${2:-}" = "--anahtar-yenile" ] && YENILE=1
[[ "$DOMAIN" =~ ^[A-Za-z0-9]([A-Za-z0-9-]*[A-Za-z0-9])?(\.[A-Za-z0-9]([A-Za-z0-9-]*[A-Za-z0-9])?)+$ ]] || dur "Alan adı gerekli (tarayıcı mikrofonu yalnız HTTPS'te açar). Örnek: sudo bash livekit_kur.sh oyun.alanadin.com"
for p in "$TCP" "$UDP" "$TURN"; do [[ "$p" =~ ^[0-9]{4,5}$ ]] && [ "$p" -ge 1024 ] && [ "$p" -le 65535 ] || dur "Geçersiz kapı: $p (1024-65535)"; done
[ -z "$IPV4" ] || [[ "$IPV4" =~ ^([0-9]{1,3}\.){3}[0-9]{1,3}$ ]] || dur "Geçersiz LK_IP: $IPV4"
[ -d /run/systemd/system ] || dur "systemd bulunamadı; sesli sohbet sunucusu bu sistemde otomatik kurulamaz. Oyun, sesli sohbet olmadan çalışmaya devam eder."
for k in curl tar sha256sum openssl ss ip; do command -v $k >/dev/null || dur "'$k' komutu yok. Kur: apt-get install -y curl tar coreutils openssl iproute2"; done

echo "==> Kapılar denetleniyor"
BIZ="$(systemctl show -p MainPID --value $HIZMET 2>/dev/null || echo 0)"
kapi() { # tür kapı : boş mu, ya da kendi hizmetimiz mi kullanıyor
  local s; s="$(ss -H -ln"$1"p "sport = :$2")"; [ -z "$s" ] && return 0
  if [ "${BIZ:-0}" != 0 ] && ! grep -v "pid=$BIZ," <<<"$s" | grep -q .; then return 0; fi
  local ad; ad="$(grep -o '"[^"]*"' <<<"$s" | sort -u | tr -d '"' | paste -sd, -)"; local tur=TCP; [ "$1" = u ] && tur=UDP
  dur "$tur $2 kapısını başka bir program kullanıyor (${ad:-bilinmiyor}). Hiçbir şey değiştirilmedi. ${3:-}"
}
kapi t $HTTP; kapi t "$TCP" "Başka kapıyla dene: LK_TCP=7891"; kapi u "$UDP" "Başka kapıyla dene: LK_UDP=7892"; kapi u "$TURN" "Başka kapıyla dene: LK_TURN=3479"

echo "==> LiveKit $SURUM ($MIMARI)"
mkdir -p $HEDEF; chmod 755 $HEDEF
if [ "$(cat $HEDEF/surum 2>/dev/null)" != "$SURUM $OZET" ] || [ ! -x $HEDEF/livekit-server ]; then
  GEC="$(mktemp -d)"; trap 'rm -rf "$GEC"' EXIT
  curl -fsSL --retry 3 --proto '=https' -o "$GEC/lk.tgz" "https://github.com/livekit/livekit/releases/download/v$SURUM/livekit_${SURUM}_linux_$MIMARI.tar.gz" || dur "İndirilemedi. İnternet bağlantısını denetleyip yeniden dene."
  echo "$OZET  $GEC/lk.tgz" | sha256sum -c --quiet - || dur "İndirilen dosyanın özeti tutmuyor; kurulmadı."
  tar -xzf "$GEC/lk.tgz" -C "$GEC" --no-same-owner livekit-server LICENSE
  install -m 755 "$GEC/livekit-server" $HEDEF/livekit-server.yeni; install -m 644 "$GEC/LICENSE" $HEDEF/LICENSE
  mv -f $HEDEF/livekit-server.yeni $HEDEF/livekit-server; echo "$SURUM $OZET" > $HEDEF/surum
fi
id $KIM >/dev/null 2>&1 || useradd --system --no-create-home --home-dir /nonexistent --shell /usr/sbin/nologin $KIM

yaz() { # dosya kip : stdin'i yazar (yarım dosya kalmaz)
  local t; t="$(mktemp "$1.XXXXXX")"; cat > "$t"; chmod "$2" "$t"
  mv -f "$t" "$1"; }

mkdir -p $AYAR; umask 077
# Anahtar bir kez üretilir, ekrana yazılmaz. Dosyayı yalnız root okur; systemd iki hizmete de ortam değişkeni olarak verir.
AN=""; GI=""
if [ -f $ENVD ] && [ $YENILE = 0 ]; then AN="$(sed -n 's/^LIVEKIT_KEY=//p' $ENVD)"; GI="$(sed -n 's/^LIVEKIT_SECRET=//p' $ENVD)"; fi
if [ -z "$AN" ] || [ -z "$GI" ]; then AN="SC$(openssl rand -hex 8)"; GI="$(openssl rand -hex 32)"; echo "==> Yeni API anahtarı üretildi ($ENVD)"; fi
yaz $ENVD 600 <<S
# SON CEPHE sesli sohbet anahtarı. Paylaşma, depoya koyma. Değiştirmek için: livekit_kur.sh <alan adı> --anahtar-yenile
LIVEKIT_KEY=$AN
LIVEKIT_SECRET=$GI
LIVEKIT_KEYS="$AN: $GI"
LIVEKIT_URL=wss://$DOMAIN
LIVEKIT_IC=http://127.0.0.1:$HTTP
S
chown root:root $ENVD

ARAYUZ="$(ip -o -4 route show default | awk '{for(i=1;i<NF;i++) if($i=="dev"){print $(i+1); exit}}')"
yaml() { # $1 boşsa genel IP STUN ile bulunur
  yaz $YAML 644 <<S
# livekit_kur.sh tarafından yazılır (gizli bilgi içermez)
port: $HTTP
bind_addresses: ["127.0.0.1"]   # dışarıya yalnız Caddy üzerinden /rtc
rtc:
  tcp_port: $TCP
  udp_port: $UDP
$(if [ -n "$1" ]; then echo "  use_external_ip: false"; echo "  node_ip: $1"; else echo "  use_external_ip: true"; fi)
$([ -n "$ARAYUZ" ] && echo "  interfaces: { includes: [\"$ARAYUZ\"] }   # docker vb. ağlar istemciye bildirilmez")
turn:
  enabled: true
  udp_port: $TURN
  relay_range_start: 30000      # yalnız sunucunun kendi içinde; güvenlik duvarında açılmaz
  relay_range_end: 30999
room:
  auto_create: true
  empty_timeout: 120
  departure_timeout: 30
  max_participants: 110
  enabled_codecs: [{ mime: audio/opus }, { mime: audio/red }]   # görüntü kodeği yok
audio: { update_interval: 300 }
token_revocation: { enabled: true, ttl: 65m }   # çıkarılan oyuncunun eski jetonu geçmez
limit: { num_tracks: -1, subscription_limit_audio: 40, subscription_limit_video: 1, max_metadata_size: 1024, max_attributes_size: 1024, max_room_name_length: 96, max_participant_identity_length: 96, max_participant_name_length: 64, max_api_request_body_size: 65536 }
logging: { level: error, pion_level: error, json: false }   # yalnız hatalar; bağlantı günlüğü (oyuncu, IP) tutulmaz
S
}
# önceki kurulumda IP elle yazıldıysa korunur (değiştirmek için LK_IP=... ver)
[ -n "$IPV4" ] || [ ! -f $YAML ] || IPV4="$(sed -n 's/^  node_ip: //p' $YAML)"
yaml "$IPV4"

# UDP alım tamponunun ÜST SINIRI (yalnız düşükse yükseltilir; öteki programların varsayılanı değişmez)
if [ "$(cat /proc/sys/net/core/rmem_max 2>/dev/null || echo 9999999)" -lt 5000000 ]; then
  printf '# SON CEPHE sesli sohbet\nnet.core.rmem_max = 5000000\n' > /etc/sysctl.d/60-$HIZMET.conf; chmod 644 /etc/sysctl.d/60-$HIZMET.conf; sysctl -q -p /etc/sysctl.d/60-$HIZMET.conf 2>/dev/null || true
fi

CEK=$(nproc); KOTA=$(( CEK * 70 )); RAM=$(( $(awk '/MemTotal/{print $2}' /proc/meminfo) / 1024 )); BELLEK=$(( RAM / 2 )); [ $BELLEK -le 1536 ] || BELLEK=1536; [ $BELLEK -ge 512 ] || BELLEK=512 # ölçüm: 200 bağlantı ≈ 420 MB
yaz $BIRIM 644 <<S
[Unit]
Description=SON CEPHE sesli sohbet sunucusu (LiveKit)
After=network-online.target
Wants=network-online.target
StartLimitIntervalSec=0

[Service]
User=$KIM
Group=$KIM
EnvironmentFile=$ENVD
Environment=GOMEMLIMIT=$(( BELLEK * 9 / 10 ))MiB
ExecStart=$HEDEF/livekit-server --config $YAML
Restart=always
RestartSec=5
TimeoutStopSec=8
# kaynak sınırları: oyun sunucusu ve diğer hizmetler aç kalmasın
CPUQuota=$KOTA%
CPUWeight=80
MemoryMax=${BELLEK}M
TasksMax=512
LimitNOFILE=65536
# yalıtım
NoNewPrivileges=true
CapabilityBoundingSet=
ProtectSystem=strict
ProtectHome=true
PrivateTmp=true
PrivateDevices=true
ProtectKernelTunables=true
ProtectKernelModules=true
ProtectControlGroups=true
ProtectClock=true
ProtectHostname=true
RestrictSUIDSGID=true
RestrictRealtime=true
RestrictNamespaces=true
LockPersonality=true
MemoryDenyWriteExecute=true
RestrictAddressFamilies=AF_INET AF_INET6 AF_UNIX AF_NETLINK
SystemCallArchitectures=native
UMask=0077

[Install]
WantedBy=multi-user.target
S
umask 022

if command -v ufw >/dev/null 2>&1 && LC_ALL=C ufw status | grep -q "^Status: active"; then
  echo "==> ufw kuralları"; for k in "$TCP/tcp" "$UDP/udp" "$TURN/udp"; do ufw allow "$k" comment "$HIZMET" >/dev/null; done
fi

echo "==> Hizmet"
systemctl daemon-reload; systemctl enable $HIZMET >/dev/null 2>&1
saglikli() { local i; for ((i = 0; i < $1; i++)); do curl -fsS --noproxy '*' -m 2 "http://127.0.0.1:$HTTP/" >/dev/null 2>&1 && [ "$(systemctl is-active $HIZMET)" = active ] && return 0; sleep 1; done; return 1; }
ozet() { cat $ENVD $YAML $BIRIM $HEDEF/surum | sha256sum | cut -d' ' -f1; } # çalışan hizmet son ayarla mı başlatıldı (önceki kurulum yarıda kesilmiş olabilir)
if [ "$(cat $HEDEF/uygulanan 2>/dev/null)" != "$(ozet)" ] || ! systemctl is-active --quiet $HIZMET; then systemctl restart $HIZMET || true; fi
if ! saglikli 40; then
  [ -z "$IPV4" ] || { journalctl -u $HIZMET -n 15 --no-pager -o cat || true; dur "Ses sunucusu başlamadı. Oyun etkilenmez."; }
  echo "    Genel IP STUN ile bulunamadı; doğrudan yazılıyor"
  IPV4="$(ip -4 route get 1.1.1.1 2>/dev/null | sed -n 's/.* src \([0-9.]*\).*/\1/p' | head -1)"
  if [ -z "$IPV4" ] || [[ "$IPV4" =~ ^(10\.|127\.|192\.168\.|169\.254\.|172\.(1[6-9]|2[0-9]|3[01])\.|100\.(6[4-9]|[7-9][0-9]|1[01][0-9]|12[0-7])\.) ]]; then IPV4="$(curl -4 -fsS -m 8 https://api.ipify.org 2>/dev/null || true)"; fi
  [[ "$IPV4" =~ ^([0-9]{1,3}\.){3}[0-9]{1,3}$ ]] || { systemctl stop $HIZMET; dur "Sunucunun genel IP'si bulunamadı. Şöyle çalıştır: LK_IP=<IPv4> bash livekit_kur.sh $DOMAIN"; }
  yaml "$IPV4"; systemctl restart $HIZMET
  saglikli 20 || { journalctl -u $HIZMET -n 15 --no-pager -o cat || true; dur "Ses sunucusu başlamadı. Oyun etkilenmez."; }
fi

ozet > $HEDEF/uygulanan; chmod 600 $HEDEF/uygulanan
[ $YENILE = 0 ] || echo "==> Anahtar değişti: oyun sunucusunu da yeniden başlat (systemctl restart soncephe)"

cat <<S

Ses sunucusu çalışıyor. API yalnız 127.0.0.1:$HTTP üzerinde; dışarıya kapalı.

1) VPS sağlayıcının güvenlik duvarında (panel) AÇIK olması gerekenler:
     $TCP/tcp   ses (UDP engelli ağlar için)
     $UDP/udp   ses (asıl yol)
     $TURN/udp   TURN/STUN
     443/tcp    zaten açık (Caddy)
   $HTTP AÇILMAZ.

2) Caddyfile'da alan adının bloğuna, öteki reverse_proxy satırından önce:
	@ses path /rtc /rtc/*
	reverse_proxy @ses 127.0.0.1:$HTTP
   Sonra: caddy validate --config /etc/caddy/Caddyfile && systemctl reload caddy

3) Oyunun systemd biriminde [Service] altına:  EnvironmentFile=-$ENVD

Denetim: systemctl status $HIZMET    Günlük: journalctl -u $HIZMET -f
S
