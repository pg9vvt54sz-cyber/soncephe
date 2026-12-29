#!/usr/bin/env bash
# SON CEPHE – Unity istemcisinin AYRI test sunucusu (VPS'te canlı oyunun yanında). Ayrıntı: BENIOKU.md
# Canlı oyundan hiçbir şey kopyalamaz, okumaz ve değiştirmez: kendi klasörü, kullanıcısı, verisi, kapısı ve hizmeti vardır.
#   bash test_sunucusu.sh                 yalnız denetler ve ne yapacağını yazar; HİÇBİR ŞEY değiştirmez
#   sudo bash test_sunucusu.sh kur        kurar; yalnız sunucunun içinden (127.0.0.1) erişilir, internete açılmaz
#   sudo bash test_sunucusu.sh adres-ac   telefondan erişim için https adresini açar (Caddy'ye ayrı dosya eklenir)
#   sudo bash test_sunucusu.sh adres-kapat | durdur | sifirla (test hesaplarını siler) | kaldir
#   bash test_sunucusu.sh durum
set -euo pipefail
BU="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"; DEPO="$(cd "$BU/../.." && pwd)"
HIZMET=soncephe-unity-test; KISI=soncephe-unity
AD="${AD:-}"; DIS="${DIS:-8444}"; IC="${IC:-8092}"; HEDEF="${HEDEF:-/opt/soncephe_unity_test}"; CANLI="${CANLI:-/opt/soncephe}"; CANLI_HIZMET="${CANLI_HIZMET:-soncephe}"
BDOSYA="${BIRIM:-/etc/systemd/system}/$HIZMET.service"; CF="${CF:-/etc/caddy/Caddyfile}"; SC="$(dirname "$CF")/$HIZMET.caddy"; VERI="$HEDEF/veri"
hata() { echo "HATA: $*" >&2; exit 1; }
kok() { [ "$(id -u)" = 0 ] || hata "root gerekir: sudo bash $0 $IS"; }
var_mi() { command -v "$1" >/dev/null 2>&1; }

# ---- koruma: klasörler ve kapılar canlıyla ya da eski web test sürümüyle (8090/8443, /opt/soncephe_test) çakışamaz
koru() {
  case "$HEDEF" in /*) ;; *) hata "HEDEF tam yol olmalı.";; esac
  case "$HEDEF/" in "$CANLI"/*|"${CANLI}_test"/*|"${CANLI}_onceki"/*|"${CANLI}_yedek"/*|"${CANLI}_hazirlik"/*|/|/opt/|/etc/*|/usr/*|/var/) hata "HEDEF ($HEDEF) canlı oyuna ya da sisteme ait.";; esac
  local k; for k in "$IC" "$DIS"; do [[ "$k" =~ ^[0-9]+$ ]] && [ "$k" -gt 1024 ] && [ "$k" -lt 65536 ] || hata "geçersiz kapı: $k"
    case " 8080 7880 7881 8090 8443 $(canli_kapi) " in *" $k "*) hata "$k canlı oyunun, ses sunucusunun ya da web test sürümünün kapısı.";; esac; done
  [ "$IC" != "$DIS" ] || hata "iç ve dış kapı aynı olamaz."; }
canli_kapi() { systemctl show -p Environment --value "$CANLI_HIZMET" 2>/dev/null | tr ' ' '\n' | sed -n 's/^PORT=//p' | head -1 || true; }
dinleyen() { ss -ltnH "sport = :$1" 2>/dev/null | grep -q .; }
saglik() { case "$(curl -fsS --noproxy '*' -m 3 "http://127.0.0.1:$1/saglik" 2>/dev/null || true)" in *'"ok":true'*) return 0;; esac; return 1; }
canli_iyi() { local k; k="$(canli_kapi)"; saglik "${k:-8080}"; }
bekle() { local i; for i in $(seq "$2"); do saglik "$1" && return 0; sleep 1; done; return 1; }
gerekenler() { local e=""; for k in node npm curl ss systemctl tar git; do var_mi "$k" || e="$e $k"; done; [ -z "$e" ] || hata "eksik program:$e"
  [ "$(node -p 'process.versions.node.split(".")[0]')" -ge 18 ] || hata "Node.js 18 ya da üstü gerekir."
  [ -f "$DEPO/sunucu/gelistirme.js" ] || hata "bu betik unity-migration dalındaki depodan çalıştırılmalı."
  case "$DEPO/" in "$CANLI"/*) hata "depo canlı kurulumun içinde olamaz.";; esac
  local ust bos ram; ust="$(dirname "$HEDEF")"; bos="$(df -Pm "$ust" | awk 'NR==2{print $4}')"; [ "$bos" -ge 1000 ] || hata "diskte yer az ($bos MB; en az 1000 MB)."
  ram="$(awk '/MemAvailable/{print int($2/1024)}' /proc/meminfo)"; [ "$ram" -ge 900 ] || hata "boş bellek az ($ram MB; en az 900 MB). Canlı oyun zorlanmasın diye kurulmaz."
  if dinleyen "$IC" && ! systemctl is-active --quiet "$HIZMET"; then hata "$IC kapısı başka bir programda. Başka kapı: IC=8093"; fi; }

birim_yaz() { sed -e "s#@HEDEF@#$HEDEF#g" -e "s#@CANLI@#$CANLI#g" -e "s#@IC@#$IC#g" -e "s#@KISI@#$KISI#g" -e "s#@NODE@#$(command -v node)#g" "$BU/hizmet.sablon"; }

plan() { koru; gerekenler; echo "Denetim geçti. Hiçbir şey değiştirilmedi. 'kur' şunları yapacak:"
  echo "  klasör      $HEDEF (sunucu/, web/, veri/)"; echo "  veri        $VERI – boş başlar; canlı hesaplardan hiçbir şey kopyalanmaz"
  echo "  kullanıcı   $KISI (canlı oyunun klasörünü göremez)"; echo "  hizmet      $HIZMET, 127.0.0.1:$IC"; echo "  adres       'adres-ac' verilene kadar yok"
  if canli_iyi; then echo "  canlı oyun  şu anda sağlıklı"; else echo "  canlı oyun  sağlık yanıtı yok: 'kur' bu durumda başlamaz"; fi; }

kur() { kok; koru; gerekenler; canli_iyi || hata "canlı oyun sağlık yanıtı vermiyor. Önce o düzelmeli; bir şey değiştirilmedi."
  exec 9>/run/lock/$HIZMET.lock; flock -n 9 || hata "başka bir kurulum sürüyor."
  id "$KISI" >/dev/null 2>&1 || useradd --system --no-create-home --shell /usr/sbin/nologin "$KISI"
  local y="$HEDEF.yeni"; rm -rf "$y"; mkdir -p "$y/web"; tar -C "$DEPO" --exclude=sunucu/veri --exclude=sunucu/node_modules --exclude=sunucu/testler -cf - sunucu | tar -xf - -C "$y"
  cp "$BU/index.html" "$y/web/index.html"
  (cd "$y/sunucu" && nice -n 15 npm ci --omit=dev --no-audit --no-fund) || { rm -rf "$y"; hata "sunucu modülleri kurulamadı; bir şey değiştirilmedi."; }
  systemctl stop "$HIZMET" 2>/dev/null || true
  mkdir -p "$VERI"; rm -rf "$HEDEF/sunucu" "$HEDEF/web"; mv "$y/sunucu" "$y/web" "$HEDEF/"; rm -rf "$y"
  chown -R root:root "$HEDEF/sunucu" "$HEDEF/web"; chmod 755 "$HEDEF"; chmod -R a+rX,go-w "$HEDEF/sunucu" "$HEDEF/web"; chown -R "$KISI:" "$VERI"; chmod -R u=rwX,go= "$VERI"
  birim_yaz > "$BDOSYA"; systemctl daemon-reload; systemctl enable "$HIZMET" >/dev/null 2>&1; systemctl restart "$HIZMET"
  if ! bekle "$IC" "${ACILIS_SN:-60}"; then journalctl -u "$HIZMET" -n 25 --no-pager 2>/dev/null || true; systemctl disable --now "$HIZMET" >/dev/null 2>&1 || true; hata "test sunucusu açılmadı ve kapatıldı. Canlı oyun değişmedi."; fi
  canli_koru; echo "Test sunucusu çalışıyor: http://127.0.0.1:$IC (yalnız bu makineden). Canlı oyun sağlıklı."; }
# Canlı oyun yanıt vermiyorsa test sunucusu hemen durdurulur.
canli_koru() { sleep 2; canli_iyi && return 0; sleep 3; canli_iyi && return 0; systemctl stop "$HIZMET" || true; hata "canlı oyun yanıt vermedi; test sunucusu durduruldu. Canlı kayıtlar: journalctl -u $CANLI_HIZMET -n 50"; }

caddy_dogru() { caddy validate --config "$CF" --adapter caddyfile >/dev/null 2>&1; }
caddy_cikar() { if [ -f "$CF" ] && grep -qxF "import $SC" "$CF"; then local t; t="$(mktemp)"; grep -vxF "import $SC" "$CF" > "$t" || true; cat "$t" > "$CF"; rm -f "$t"; rm -f "$SC"; return 0; fi; rm -f "$SC"; return 1; }
adres_ac() { kok; koru; [[ "$AD" =~ ^[A-Za-z0-9][A-Za-z0-9.-]*\.[A-Za-z]{2,}$ ]] || hata "alan adı gerekir: sudo AD=oyun.ornek.com bash $0 adres-ac"
  saglik "$IC" || hata "önce 'kur' ile test sunucusunu çalıştır."; var_mi caddy && [ -f "$CF" ] || hata "Caddy bulunamadı."
  # Caddy ayarı yenilenince canlı oyuncular düşmesin: 2.7+ ve canlı sitede stream_close_delay şart
  local s; s="$(caddy version | sed 's/^v//; s/[^0-9.].*//')"; [ "$(printf '2.7.0\n%s\n' "$s" | sort -V | head -1)" = 2.7.0 ] || hata "Caddy $s eski: ayar yenilenince canlı oyuncular kopardı. Bir şey değiştirilmedi."
  grep -qs stream_close_delay "$(dirname "$CF")/soncephe.caddy" || hata "canlı oyunun Caddy ayarında stream_close_delay yok; yenileme oyuncuları düşürebilir. Bir şey değiştirilmedi."
  caddy_dogru || hata "Caddy'nin şu anki ayarı zaten hatalı; bir şey değiştirilmedi."
  if dinleyen "$DIS" && [ ! -f "$SC" ]; then hata "$DIS kapısı başka bir programda. Başka kapı: DIS=8445"; fi
  local e; e="$(mktemp -d)"; cp -p "$CF" "$e/Caddyfile"; [ ! -f "$SC" ] || cp -p "$SC" "$e/site"
  geri() { cat "$e/Caddyfile" > "$CF"; if [ -f "$e/site" ]; then cp -p "$e/site" "$SC"; else rm -f "$SC"; fi; }
  printf '%s:%s {\n\theader X-Robots-Tag "noindex, nofollow"\n\treverse_proxy 127.0.0.1:%s {\n\t\tstream_close_delay 1h\n\t}\n}\n' "$AD" "$DIS" "$IC" > "$SC"; chmod 644 "$SC"
  grep -qxF "import $SC" "$CF" || printf '\nimport %s\n' "$SC" >> "$CF"
  if ! caddy_dogru; then geri; rm -rf "$e"; hata "adres ayarı doğrulanamadı; eski ayar geri kondu, Caddy yenilenmedi."; fi
  if ! systemctl reload caddy || ! { sleep 2; canli_iyi; }; then geri; systemctl reload caddy || true; rm -rf "$e"; hata "Caddy yenilenemedi ya da canlı oyun yanıt vermedi; eski ayar geri kondu."; fi
  rm -rf "$e"; if var_mi ufw && ufw status | grep -q "Status: active"; then ufw allow "$DIS"/tcp >/dev/null; fi
  echo "Adres açıldı: https://$AD:$DIS   Unity geliştirme adresi: wss://$AD:$DIS/ws"; }
adres_kapat() { kok; koru; if caddy_cikar; then if caddy_dogru; then systemctl reload caddy; else echo "UYARI: Caddy ayarında başka bir hata var; dosyadan çıkarıldı ama Caddy yenilenmedi." >&2; fi; fi; if var_mi ufw; then ufw delete allow "$DIS"/tcp >/dev/null 2>&1 || true; fi; echo "Dış adres kapalı."; }
isaretli() { [ -f "$VERI/GELISTIRME" ] || hata "$VERI içinde GELISTIRME işareti yok: test verisi olduğu kesin değil, silinmedi."; }

IS="${1:-plan}"
case "$IS" in
  plan) plan;; kur) kur;; adres-ac) adres_ac;; adres-kapat) adres_kapat;;
  durdur) kok; systemctl disable --now "$HIZMET"; echo "Test sunucusu durdu. Verisi duruyor.";;
  sifirla) kok; koru; isaretli; systemctl stop "$HIZMET"; find "$VERI" -mindepth 1 -delete; systemctl start "$HIZMET"; bekle "$IC" "${ACILIS_SN:-60}" || hata "test sunucusu açılmadı."; echo "Test hesapları silindi, sunucu boş veriyle açık.";;
  kaldir) kok; koru; [ ! -d "$VERI" ] || [ -z "$(ls -A "$VERI")" ] || isaretli; adres_kapat; systemctl disable --now "$HIZMET" >/dev/null 2>&1 || true; rm -f "$BDOSYA"; systemctl daemon-reload; rm -rf "$HEDEF"; if id "$KISI" >/dev/null 2>&1; then userdel "$KISI" || true; fi; echo "Test sunucusu kaldırıldı. Canlı oyun değişmedi.";;
  durum) echo "test:  $(systemctl is-active "$HIZMET" 2>/dev/null || true), sağlık $(saglik "$IC" && echo iyi || echo yok)"; echo "canlı: $(systemctl is-active "$CANLI_HIZMET" 2>/dev/null || true), sağlık $(canli_iyi && echo iyi || echo yok)"; [ ! -f "$SC" ] && echo "dış adres: kapalı" || echo "dış adres: $(head -1 "$SC" | tr -d ' {')";;
  *) hata "bilinmeyen iş: $IS";;
esac
