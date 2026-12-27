#!/usr/bin/env bash
# SON CEPHE – güvenli otomatik yayın (bu makinedeki canlı oyuna)
#   sudo bash yayinla.sh "kısa açıklama"                 testler → sürüm artışı → GitHub → canlı → doğrulama
#   sudo bash yayinla.sh "açıklama" --surum 100.0-1      sürüm numarasını elle ver
#   sudo bash yayinla.sh --deneme                        yalnız eşitleme denetimi ve testler; hiçbir şey yayınlanmaz
# Sıra: 1 testler  2 sürüm ve dosya listesi  3 gizli bilgi taraması  4 commit + push  5 temiz paket  6 kurulum.sh (deneme sunucusu, yedek, kesintisiz geçiş)  7 yerel + HTTPS doğrulama
# Testler, tarama ya da gönderme başarısızsa canlıya hiç dokunulmaz. Canlı doğrulama başarısızsa önceki çalışan sürüme dönülür.
# Oyuncu verisi (/opt/soncephe/sunucu/veri: hesaplar, envanter, mekanik.json) hiçbir adımda silinmez ya da değiştirilmez; geçişten önce yedeklenir.
set -euo pipefail
cd "$(dirname "$0")"; KOK="$PWD"; HEDEF="${TARGET:-/opt/soncephe}"; PORT="${PORT:-8080}"; ACIKLAMA=""; YENI=""; DENEME=0
while [ $# -gt 0 ]; do case "$1" in --surum) YENI="${2:?sürüm yaz}"; shift;; --deneme) DENEME=1;; *) ACIKLAMA="$1";; esac; shift; done
dur() { echo "DURDU: $*" >&2; exit 1; }
[ "$(id -u)" = 0 ] || dur "root olarak çalıştır"
[ -e .git ] || dur "proje klasöründen (Git deposu) çalıştır"
[ -f "$HEDEF/sunucu/server.js" ] && [ -d "$HEDEF/sunucu/veri" ] || dur "canlı kurulum bulunamadı: $HEDEF"
exec 9>/run/lock/soncephe-karakter.lock; flock -n 9 || dur "başka bir güncelleme çalışıyor" # karakter-yayin.sh ile aynı kilit
DAL="$(git symbolic-ref --short HEAD)" || dur "bir dalda değilsin"
canli() { curl -fsS -m 12 "$1/api/durum" | node -e 'const r=JSON.parse(require("fs").readFileSync(0,"utf8"));if(!r.ok)process.exit(1);console.log(r.pk?.ad||"?",r.pk?.id||"?")'; }

echo "==> 1/7 Testler"
[ "$DENEME" = 1 ] || node Gelistirme/Betikler/web_esle.cjs
bash testler/yayin-testleri.sh || dur "testler geçmedi, yayınlanmadı"
[ "$DENEME" = 0 ] || { echo "Deneme bitti: yayınlanabilir durumda."; exit 0; }
[ -n "$ACIKLAMA" ] || dur "kısa açıklama yaz: bash yayinla.sh \"ne değişti\""

echo "==> 2/7 Sürüm"
ESKI="$(tr -d ' \r\n' < uygulama/surum.txt)"; CANLI0="$(canli "http://127.0.0.1:$PORT" || true)"; CANLI_AD="${CANLI0%% *}"
if [ -z "$YENI" ]; then # canlıda olan sürüm yazılıysa son sayı bir artar; daha önce yarım kalmış yayın aynı numarayla sürer
  if [ "$ESKI" = "$CANLI_AD" ]; then YENI="${ESKI%-*}-$(( ${ESKI##*-} + 1 ))"; else YENI="$ESKI"; fi; fi
[[ "$YENI" =~ ^[0-9]+\.[0-9]+-[0-9]+$ ]] || dur "sürüm biçimi yanlış: $YENI"
[ "$YENI" != "$CANLI_AD" ] && [ "$(printf '%s\n' "${CANLI_AD:-0}" "$YENI" | sort -V | tail -1)" = "$YENI" ] || dur "canlıda daha yeni ya da aynı sürüm var ($CANLI_AD)"
printf '%s\n' "$YENI" > uygulama/surum.txt; node sunucu/paket_uret.js web "$YENI"; echo "$CANLI_AD → $YENI"

echo "==> 3/7 Gizli bilgi taraması"
git add -A -- web sunucu Gelistirme testler Belgeler uygulama Unity KaynakVarliklar .gitignore ./*.sh ./*.md
DISARIDA="$(git status --porcelain | grep -v '^[AMDRC]  ' || true)"; [ -z "$DISARIDA" ] || dur "commit dışında kalan dosyalar var, önce karar ver:"$'\n'"$DISARIDA"
ALAN="$(awk '/^[[:alnum:].-]+[[:space:]]+\{/ {print $1; exit}' /etc/caddy/soncephe.caddy 2>/dev/null || true)"
git diff --cached --name-only --diff-filter=AM -z | ALAN="$ALAN" VERI="$HEDEF/sunucu/veri" node -e '
  const fs=require("fs"),{execFileSync}=require("child_process"),kotu=[];const kimlik=[];for(const f of ["yetki.json","karakter-sahipleri.json"])try{JSON.stringify(JSON.parse(fs.readFileSync(process.env.VERI+"/"+f)),(k,v)=>{if(/^\d{6,}$/.test(String(v)))kimlik.push(String(v));return v;});}catch{}
  for(const f of fs.readFileSync(0,"utf8").split("\0").filter(Boolean)){if(/(^|\/)(\.env|.*\.(pem|key|keystore|jks|p12))$/.test(f)||/(^|\/)veri\//.test(f)){kotu.push(f+": gizli dosya türü");continue;}
    const ek=execFileSync("git",["diff","--cached","-U0","--",f],{maxBuffer:1<<30}).toString().split("\n").filter(s=>s[0]==="+"&&!s.startsWith("+++"));
    for(const s of ek){const e=/-----BEGIN [A-Z ]*PRIVATE KEY/.test(s)?"özel anahtar":/\b(ghp_|github_pat_|sk-ant-|AKIA)[A-Za-z0-9_-]{12,}/.test(s)?"erişim anahtarı":/[\w.+-]+@(gmail|icloud|hotmail|outlook|yahoo|me|proton)\.\w+/i.test(s)?"e-posta":process.env.ALAN&&s.includes(process.env.ALAN)?"alan adı":kimlik.some(k=>new RegExp("(^|\\D)"+k+"(\\D|$)").test(s))?"hesap numarası":"";if(e){kotu.push(f+": "+e);break;}}}
  if(kotu.length){console.error(kotu.join("\n"));process.exit(1);}console.log("temiz");' || dur "yukarıdaki dosyalarda gizli bilgi olabilir (depo herkese açık), gönderilmedi"

echo "==> 4/7 GitHub"
AD="$(git log -1 --format=%an)"; EP="$(git log -1 --format=%ae)"
git diff --cached --quiet || git -c user.name="$AD" -c user.email="$EP" commit -q -m "$YENI: $ACIKLAMA" -m "${ORTAK_YAZAR:-Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>}"
COMMIT="$(git rev-parse HEAD)"; git push -u origin "$DAL" || dur "GitHub'a gönderilemedi; canlıya dokunulmadı"
[ "$(git ls-remote origin "refs/heads/$DAL" | cut -f1)" = "$COMMIT" ] || dur "GitHub'daki commit doğrulanamadı; canlıya dokunulmadı"

echo "==> 5/7 Temiz paket"
PAKET="$(mktemp -d /var/tmp/soncephe-yayin-XXXXXX)"; trap 'rm -rf -- "$PAKET"' EXIT; git archive "$COMMIT" | tar -x -C "$PAKET"
node -e 'const fs=require("fs"),c=require("crypto"),k=process.argv[1]+"/web/",p=JSON.parse(fs.readFileSync(k+"paket.json"));if(p.ad!==process.argv[2])throw Error("sürüm adı farklı");for(const f in p.dosyalar){const b=fs.readFileSync(k+f);if(b.length!==p.dosyalar[f][0]||c.createHash("sha256").update(b).digest("hex")!==p.dosyalar[f][1])throw Error("özet tutmuyor: "+f);}console.log(Object.keys(p.dosyalar).length+" dosyanın özeti doğru")' "$PAKET" "$YENI" || dur "paket denetimi geçmedi; canlıya dokunulmadı"
ozet() { (cd "$HEDEF/sunucu/veri" && { find hesap -type f ! -name '*.tmp' ! -name '*.simdi' 2>/dev/null; ls -1 ./*.json anahtar 2>/dev/null; } | wc -l;  [ -f "$HEDEF/sunucu/veri/mekanik.json" ] && cksum < "$HEDEF/sunucu/veri/mekanik.json" || echo "mekanik.json yok"); }; VERI0="$(ozet)"

echo "==> 6/7 Canlıya geçiş"
SURUM_ESKI="$(tr -d ' \r\n' < "$HEDEF/uygulama/surum.txt")"; SES=1; ! systemctl is-active --quiet soncephe-livekit || SES=0 # ses sunucusu zaten çalışıyor: dokunulmaz
SONUC=0; SES="$SES" TARGET="$HEDEF" PORT="$PORT" bash "$PAKET/kurulum.sh" "$ALAN" </dev/null || SONUC=1

echo "==> 7/7 Doğrulama"
BEKLENEN="$YENI $(node -p "require('$PAKET/web/paket.json').surum")"
# Canlıdaki paket.json kurulumda yeniden üretilir ve dosya başına "değiştiği sürüm" etiketi farklı olabilir: bayt bayt değil, sürüm kimliği + her dosyanın boyutu ve SHA-256 özeti karşılaştırılır
ayni_liste() { node -e 'const fs=require("fs"),a=JSON.parse(fs.readFileSync(0,"utf8")),b=JSON.parse(fs.readFileSync(process.argv[1],"utf8")),A=a.dosyalar,B=b.dosyalar;process.exit(a.ad===b.ad&&a.surum===b.surum&&Object.keys(A).length===Object.keys(B).length&&Object.keys(B).every(f=>A[f]&&A[f][0]===B[f][0]&&A[f][1]===B[f][1])?0:1)' "$1"; }
ayni_dosya() { [ "$(curl -fsS -m 20 "$1" | sha256sum)" = "$(sha256sum < "$2")" ]; }
dogru() { local i n=""; for i in $(seq 10); do n=""; [ "$(canli "$1" 2>/dev/null)" = "$BEKLENEN" ] || n="sürüm"; [ -n "$n" ] || ayni_dosya "$1/game.js" "$PAKET/web/game.js" || n="game.js"; [ -n "$n" ] || curl -fsS -m 20 "$1/paket.json" | ayni_liste "$PAKET/web/paket.json" || n="dosya listesi"; [ -z "$n" ] && { echo "doğrulandı: $1"; return 0; }; sleep 2; done; echo "doğrulanamadı: $1 ($n)"; return 1; }
[ "$SONUC" = 0 ] && { dogru "http://127.0.0.1:$PORT" || SONUC=1; }; [ "$SONUC" = 0 ] && [ -n "$ALAN" ] && { dogru "https://$ALAN" || SONUC=1; }
VERI1="$(ozet)"; [ "$(echo "$VERI1" | head -1)" -ge "$(echo "$VERI0" | head -1)" ] || { echo "UYARI: hesap ya da kayıt dosyası sayısı azaldı ($VERI0 → $VERI1)"; SONUC=1; }
if [ "$SONUC" != 0 ]; then
  echo "Doğrulama geçmedi." >&2
  if [ "$(tr -d ' \r\n' < "$HEDEF/uygulama/surum.txt")" != "$SURUM_ESKI" ] || ! canli "http://127.0.0.1:$PORT" >/dev/null; then
    [ "$(tr -d ' \r\n' < "${HEDEF}_onceki/uygulama/surum.txt")" = "$SURUM_ESKI" ] || dur "saklanan sürüm $SURUM_ESKI değil, kendiliğinden dönülmedi. Elle bak: ${HEDEF}_onceki"
    TARGET="$HEDEF" bash "$PAKET/kurulum.sh" --geri || dur "GERİ DÖNÜŞ BAŞARISIZ. Kayıtlar: journalctl -u soncephe -n 50"; fi
  dur "yayın geri alındı, canlıda $(canli "http://127.0.0.1:$PORT" || echo '?') çalışıyor. GitHub'daki commit ($COMMIT) duruyor"
fi
mkdir -p "${HEDEF}_yedek"; printf '%s\t%s\t%s\t%s\n' "$(date '+%F %T')" "$SURUM_ESKI" "$YENI" "$COMMIT" >> "${HEDEF}_yedek/yayinlar.tsv"
echo; echo "YAYINDA: $YENI   önceki: $SURUM_ESKI   commit: $COMMIT   dal: $DAL"; echo "Geri dönmek için: sudo bash kurulum.sh --geri"
