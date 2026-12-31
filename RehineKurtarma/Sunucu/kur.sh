#!/bin/bash
# REHİNE KURTARMA oyun sunucusunu Ubuntu VPS'e kurar ya da günceller. Aynı komut yeniden çalıştırılınca günceller.
#   curl -fsSL https://raw.githubusercontent.com/pg9vvt54sz-cyber/soncephe/claude/gifted-keller-gatrln/RehineKurtarma/Sunucu/kur.sh | sudo bash
# Yaptıkları: /opt/rehine, /var/lib/rehine, "rehine" kullanıcısı, "rehine" servisi, UFW açıksa tek kural (oyun kapısı).
# Yapmadıkları: SON CEPHE, veritabanı, Caddy, LiveKit ve SSH ayarlarına dokunmaz; hiçbir servisi durdurmaz, dosya silmez.
set -euo pipefail
kur() {
DEPO="${REHINE_DEPO:-https://github.com/pg9vvt54sz-cyber/soncephe.git}"; DAL="${REHINE_DAL:-claude/gifted-keller-gatrln}"; KAPI="${REHINE_KAPI:-7777}"
K=/opt/rehine; V=/var/lib/rehine; Y=/var/backups/rehine; S=/etc/systemd/system/rehine.service; T=$(date +%Y%m%d-%H%M%S)
de() { echo "[rehine] $*"; }; dur() { echo "[rehine] DURDU: $*" >&2; exit 1; }
trap 'echo "[rehine] DURDU: $LINENO. satırda hata. Çalışan oyunlara dokunulmadı." >&2' ERR
[ "$(id -u)" = 0 ] || dur "Komutun başında sudo olmalı."
[[ "$KAPI" =~ ^[0-9]+$ ]] || dur "Kapı sayı olmalı."
[ "$(df --output=avail -m /opt | tail -1)" -gt 2500 ] || dur "Diskte en az 2,5 GB boş yer gerekli."
sahip=$(ss -Hltnp "sport = :$KAPI" 2>/dev/null || true)
if [ -n "$sahip" ] && ! systemctl is-active --quiet rehine; then dur "$KAPI kapısını başka bir program kullanıyor: $sahip"; fi

de "1/6 Gerekli paketler"
eksik=(); command -v git >/dev/null || eksik+=(git); command -v curl >/dev/null || eksik+=(curl)
dotnet --list-sdks 2>/dev/null | grep -q '^8\.' || eksik+=(dotnet-sdk-8.0)
if [ ${#eksik[@]} -gt 0 ]; then export DEBIAN_FRONTEND=noninteractive NEEDRESTART_MODE=l; apt-get update -qq; apt-get install -y -qq --no-install-recommends "${eksik[@]}" >/dev/null; fi

de "2/6 Oyun sunucusunun kaynağı (yalnız gereken klasörler)"
mkdir -p "$K"; rm -rf "$K/kaynak.yeni"
git clone -q --depth 1 --filter=blob:none --sparse --branch "$DAL" "$DEPO" "$K/kaynak.yeni"
git -C "$K/kaynak.yeni" sparse-checkout set --no-cone /RehineKurtarma/Sunucu/ /RehineKurtarma/Assets/Rehine/Cekirdek/ /RehineKurtarma/Assets/Rehine/Resources/Carpisma.bytes
SURUM=$(git -C "$K/kaynak.yeni" rev-parse --short HEAD)

de "3/6 Derleme ve deneme maçı ($SURUM)"
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1 DOTNET_CLI_HOME="$K/.dotnet"; rm -rf "$K/yeni"
dotnet publish "$K/kaynak.yeni/RehineKurtarma/Sunucu/RehineSunucu.csproj" -c Release -o "$K/yeni" -v q >"$K/derleme.log" 2>&1 || { tail -20 "$K/derleme.log"; dur "Sunucu derlenemedi."; }
timeout 120 dotnet "$K/yeni/rehine-sunucu.dll" dene 1 | tail -1 || dur "Deneme maçı bitmedi."

de "4/6 Yedek"
mkdir -p "$Y" "$V"; chmod 700 "$Y"
if [ -n "$(ls -A "$V")" ]; then tar -czf "$Y/veri-$T.tgz" -C "$V" .; de "Hesaplar yedeklendi: $Y/veri-$T.tgz"; fi
[ -f "$S" ] && cp -a "$S" "$Y/rehine.service-$T"

de "5/6 Servis"
id rehine >/dev/null 2>&1 || useradd --system --no-create-home --home-dir "$V" --shell /usr/sbin/nologin rehine
chown -R rehine:rehine "$V"; chmod 700 "$V"
cat >"$S" <<SERVIS
[Unit]
Description=Rehine Kurtarma oyun sunucusu
After=network-online.target
Wants=network-online.target

[Service]
User=rehine
Group=rehine
WorkingDirectory=$K/calisan
ExecStart=/usr/bin/env dotnet $K/calisan/rehine-sunucu.dll
Environment=REHINE_KAPI=$KAPI REHINE_VERI=$V DOTNET_gcServer=0 DOTNET_CLI_TELEMETRY_OPTOUT=1
# LiveKit anahtarı burada, yalnız sunucuda durur; dosya yoksa oyun sesli sohbetsiz çalışır
EnvironmentFile=-/etc/soncephe/livekit.env
EnvironmentFile=-/etc/rehine.env
Restart=always
RestartSec=3
MemoryMax=2G
CPUWeight=80
NoNewPrivileges=true
ProtectSystem=strict
ProtectHome=true
PrivateTmp=true
PrivateDevices=true
ReadWritePaths=$V
LimitNOFILE=8192

[Install]
WantedBy=multi-user.target
SERVIS
rm -rf "$K/onceki"; [ -d "$K/calisan" ] && cp -a "$K/calisan" "$K/onceki"
systemctl stop rehine 2>/dev/null || true
rm -rf "$K/calisan" "$K/kaynak"; mv "$K/yeni" "$K/calisan"; mv "$K/kaynak.yeni" "$K/kaynak"
systemctl daemon-reload; systemctl enable -q rehine; systemctl restart rehine

acik() { for _ in $(seq 20); do if (exec 3<>"/dev/tcp/127.0.0.1/$KAPI") 2>/dev/null; then return 0; fi; sleep 1; done; return 1; }
if ! acik; then
  journalctl -u rehine -n 25 --no-pager || true
  if [ -d "$K/onceki" ]; then rm -rf "$K/calisan"; cp -a "$K/onceki" "$K/calisan"; systemctl restart rehine; dur "Yeni sürüm açılmadı, önceki sürüme dönüldü."; fi
  dur "Sunucu açılmadı; neden yukarıda."
fi

de "6/6 Güvenlik duvarı"
if command -v ufw >/dev/null && ufw status | grep -q '^Status: active'; then ufw allow "$KAPI/tcp" comment 'Rehine Kurtarma' >/dev/null; de "UFW: yalnız $KAPI/tcp eklendi, öteki kurallar aynı."; else de "UFW kapalı; duvara dokunulmadı."; fi

SES="kapalı (LiveKit anahtarı bulunamadı)"; sleep 1; journalctl -u rehine -n 30 --no-pager 2>/dev/null | grep -q 'sesli sohbet açık' && SES="anahtar bulundu, açık"
echo; de "TAMAM. Sürüm $SURUM, kapı $KAPI, sesli sohbet: $SES."
de "Dışarıdan bağlanılamıyorsa VPS firmasının panelindeki güvenlik duvarında da $KAPI/tcp açılmalı."
}
kur </dev/null   # borudan çalışırken alt komutlar betiğin kalanını yutmasın
