#!/usr/bin/env bash
# test_sunucusu.sh'in sınaması: geçici klasörde sahte "canlı oyun", sahte systemctl/caddy/ufw/ss ile. Gerçek hizmete dokunmaz; root ve kurulu npm gerekir.
# Kapsam dışı: gerçek systemd sınırları, gerçek Caddy ve sertifika.
set -uo pipefail
BU="$(cd "$(dirname "$0")" && pwd)"; B="$BU/../test_sunucusu.sh"; T="$(mktemp -d)"; export T; mkdir -p "$T"/{bin,opt/soncephe/sunucu/veri,etc/caddy,birim}; G=0; K=0
CK=$((20000 + RANDOM % 5000)); export ACILIS_SN=15 CK IC=$((CK + 1)) DIS=$((CK + 2)) CANLI="$T/opt/soncephe" HEDEF="$T/opt/soncephe_unity_test" BIRIM="$T/birim" CF="$T/etc/caddy/Caddyfile"
son() { [ -f "$T/pid" ] && kill "$(cat "$T/pid")" 2>/dev/null; kill "$CP" 2>/dev/null; rm -rf "$T"; }; trap son EXIT
cat > "$T/bin/systemctl" <<'S'
#!/bin/bash
echo "$*" >> "$T/systemctl.log"; h=soncephe-unity-test; b="$BIRIM/$h.service"
dur() { [ -f "$T/pid" ] && kill "$(cat "$T/pid")" 2>/dev/null && while kill -0 "$(cat "$T/pid")" 2>/dev/null; do sleep .1; done; rm -f "$T/pid"; }
ac() { ( cd "$(sed -n 's/^WorkingDirectory=//p' "$b")" || exit 1; exec 9>&-; exec env -i PATH="$PATH" $(sed -n 's/^Environment=//p' "$b") $(sed -n 's/^ExecStart=//p' "$b") > "$T/oyun.log" 2>&1 ) & echo $! > "$T/pid"; }
case "$*" in
  "show -p Environment --value soncephe") echo "PORT=$CK HOST=127.0.0.1";;
  "is-active soncephe") echo active;; is-active*$h) [ -f "$T/pid" ] && { case "$*" in *quiet*) ;; *) echo active;; esac; exit 0; }; case "$*" in *quiet*) ;; *) echo inactive;; esac; exit 3;;
  "restart $h"|"start $h") dur; ac;; "stop $h"|"disable --now $h") dur; true;;
  "reload caddy") [ ! -f "$T/reload_bozuk" ];; *) true;;
esac
S
cat > "$T/bin/caddy" <<'S'
#!/bin/bash
case "$1" in version) echo "v${CADDY_S:-2.8.4} h1:x";; validate) ! grep -rqs BOZUK "$(dirname "$CF")" && [ ! -f "$T/dogrulama_bozuk" -o ! -f "$(dirname "$CF")/soncephe-unity-test.caddy" ];; esac
S
printf '#!/bin/bash\nfor a; do case "$a" in *:*) k=${a##*:};; esac; done\n(exec 3<>/dev/tcp/127.0.0.1/$k) 2>/dev/null && echo LISTEN; true\n' > "$T/bin/ss"
printf '#!/bin/bash\n[ "$1" = status ] && echo "Status: active"; echo "$*" >> "$T/ufw.log"\n' > "$T/bin/ufw"; printf '#!/bin/bash\ntrue\n' > "$T/bin/journalctl"; chmod +x "$T"/bin/*; export PATH="$T/bin:$PATH"
echo 'canli hesap' > "$CANLI/sunucu/veri/hesaplar.json"; printf 'ornek.com {\n\treverse_proxy 127.0.0.1:%s {\n\t\tstream_close_delay 1h\n\t}\n}\n' "$CK" > "$T/etc/caddy/soncephe.caddy"; printf 'import %s\n' "$T/etc/caddy/soncephe.caddy" > "$CF"
canli_ac() { node -e 'require("http").createServer((q,r)=>r.end(JSON.stringify({ok:true}))).listen(+process.env.CK,"127.0.0.1")' & CP=$!; sleep .7; }; canli_ac
ozet() { (cd "$T" && find opt/soncephe etc -type f | sort | xargs sha256sum) | sha256sum; }; ILK="$(ozet)"
d() { local ad="$1"; shift; if "$@"; then G=$((G + 1)); echo "GEÇTİ $ad"; else K=$((K + 1)); echo "KALDI $ad"; tail -4 "$T/cikti"; fi; }
c() { bash "$B" "$@" > "$T/cikti" 2>&1; }; red() { ! c "$@"; }; ayni() { [ "$ILK" = "$(ozet)" ]; }; istek() { curl -fsS --noproxy '*' -m 8 "$@"; }
kayit() { istek -H 'Content-Type: application/json' -d '{"uyg":1,"ad":"deneme","sifre":"gecici-1234","kosul":1}' "http://127.0.0.1:$IC/api/kayit" | grep -q '"hesap"'; }

d "parametresiz: yalnız denetim, hiçbir dosya oluşmadı" eval 'c && [ ! -e "$HEDEF" ] && [ -z "$(ls "$BIRIM")" ] && ayni'
d "canlı klasör reddedilir" eval 'HEDEF="$CANLI" red kur && HEDEF="$CANLI/x" red kur && HEDEF="${CANLI}_test" red kur && ayni'
d "canlı kapı reddedilir" eval 'IC=$CK red kur && IC=8443 red kur && DIS=8080 red kur && ayni'
kill $CP; wait $CP 2>/dev/null; d "canlı oyun sağlıksızsa kurulmaz" eval 'red kur && [ ! -e "$HEDEF" ]'; canli_ac
d "kurulur ve sağlık yanıtı verir" eval 'c kur && istek "http://127.0.0.1:$IC/saglik" | grep -q "\"ok\":true"'
d "canlı dosyalar ve Caddy değişmedi" ayni
d "veri boş ve ayrı klasörde başladı" eval '[ -f "$HEDEF/veri/GELISTIRME" ] && ! grep -rqs "canli hesap" "$HEDEF"'
d "test hesabı açılıyor" kayit
d "ikinci kurulum hesabı koruyor" eval 'c kur && ! kayit'
d "alan adı yoksa adres açılmaz" red adres-ac; export AD=ornek.com
d "eski Caddy'de adres açılmaz (oyuncular düşerdi)" eval 'CADDY_S=2.6.4 red adres-ac && ayni'
touch "$T/dogrulama_bozuk"; d "doğrulanmayan ayar geri alınır" eval 'red adres-ac && ayni'; rm "$T/dogrulama_bozuk"
touch "$T/reload_bozuk"; d "yenilenemeyen Caddy ayarı geri alınır" eval 'red adres-ac && ayni'; rm "$T/reload_bozuk"
d "adres açılır, canlının site dosyası aynı kalır" eval 'c adres-ac && grep -q "$AD:$DIS" "$T/etc/caddy/soncephe-unity-test.caddy" && grep -c import "$CF" | grep -qx 2'
d "adres-ac ikinci kez de sorunsuz" eval 'c adres-ac && grep -c import "$CF" | grep -qx 2'
rm -f "$HEDEF/veri/GELISTIRME.x"; mv "$HEDEF/veri/GELISTIRME" "$T/isaret"; d "işaretsiz veri silinmez" eval 'red sifirla && red kaldir && [ -d "$HEDEF/veri" ]'; mv "$T/isaret" "$HEDEF/veri/GELISTIRME"
d "sıfırlama yalnız test hesaplarını siler" eval 'c sifirla && kayit && [ -f "$CANLI/sunucu/veri/hesaplar.json" ]'
d "kaldırma her şeyi temizler" eval 'c kaldir && [ ! -e "$HEDEF" ] && [ -z "$(ls "$BIRIM")" ] && ! grep -q unity "$CF"'
sed -i -e :a -e '/^\n*$/{$d;N;ba' -e '}' "$CF"; d "sonunda canlı dosyalar baştaki gibi" ayni
d "canlı hizmete hiç komut verilmedi" eval '! grep -E "(start|stop|restart|reload|disable|enable).* soncephe( |$)" "$T/systemctl.log"'
echo "SONUÇ: $G geçti, $K kaldı"; [ "$K" = 0 ]
