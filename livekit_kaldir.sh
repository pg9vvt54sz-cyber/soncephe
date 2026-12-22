#!/usr/bin/env bash
# SON CEPHE – sesli sohbet sunucusunu kaldırır. Oyuna ve diğer hizmetlere dokunmaz.
#   sudo bash livekit_kaldir.sh             hizmeti, dosyaları ve kendi ufw kurallarını siler; anahtarı saklar
#   sudo bash livekit_kaldir.sh --hepsi     anahtarı da siler
set -euo pipefail
[ "$(id -u)" -eq 0 ] || { echo "Root olarak çalıştır: sudo bash livekit_kaldir.sh"; exit 1; }
HIZMET=soncephe-livekit; AYAR=/etc/soncephe
if [ -d /run/systemd/system ]; then systemctl disable --now $HIZMET >/dev/null 2>&1 || true; fi
if command -v ufw >/dev/null 2>&1 && LC_ALL=C ufw status | grep -q "^Status: active" && [ -f $AYAR/livekit.yaml ]; then
  T="$(sed -n 's/^  tcp_port: //p' $AYAR/livekit.yaml)"; mapfile -t U < <(sed -n 's/^  udp_port: //p' $AYAR/livekit.yaml)
  for k in "$T/tcp" "${U[@]/%//udp}"; do if LC_ALL=C ufw status | grep "^$k " | grep -q "$HIZMET"; then ufw delete allow "$k" >/dev/null || true; fi; done
fi
rm -f /etc/systemd/system/$HIZMET.service $AYAR/livekit.yaml /etc/sysctl.d/60-$HIZMET.conf; rm -rf /opt/soncephe-livekit
[ "${1:-}" = "--hepsi" ] && rm -f $AYAR/livekit.env; rmdir $AYAR 2>/dev/null || true
if [ -d /run/systemd/system ]; then systemctl daemon-reload; systemctl reset-failed $HIZMET 2>/dev/null || true; fi
id soncephe-ses >/dev/null 2>&1 && userdel soncephe-ses 2>/dev/null || true
echo "Sesli sohbet sunucusu kaldırıldı. Caddyfile'daki @ses satırlarını ve sağlayıcı panelindeki 7881/tcp, 7882/udp, 3478/udp izinlerini elle kaldırabilirsin."
