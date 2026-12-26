#!/usr/bin/env bash
# SON CEPHE – telefon uygulaması yönetimi (VPS'te, root olarak). Hesaplara, veritabanına ve maçlara dokunmaz.
#   sudo bash mobil.sh durum                 uygulama adresi, imza, kaç oyuncu uygulamada / tarayıcıda
#   sudo bash mobil.sh tarayici-kapat        oyun yalnız Android ve iPhone uygulamasında açılır (tarayıcı ve Windows kapanır). Anında geçerli, yeniden başlatma yok.
#                                            Henüz hiçbir telefon yeni uygulamayla girmediyse bekler: ilk uygulama girişinden sonra en geç 1 dakikada kendiliğinden kapanır
#   sudo bash mobil.sh tarayici-ac           geri açar
#   sudo bash mobil.sh imza-ekle <SHA-256>   Google Play'in uygulama imzasını tanıt (Play Console > Uygulama imzalama)
set -euo pipefail
TARGET="${TARGET:-/opt/soncephe}"; PORT="${PORT:-$(sed -n 's/^Environment=PORT=//p' /etc/systemd/system/soncephe.service 2>/dev/null | head -1)}"; PORT="${PORT:-8080}"; I="$TARGET/web/indir"; B="$I/tarayici-kapali"
[ "$(id -u)" -eq 0 ] || { echo "Root olarak çalıştır: sudo bash mobil.sh ${1:-durum}"; exit 1; }
[ -f "$TARGET/sunucu/uygkanit.js" ] || { echo "Önce oyunu güncelle (kurulum.sh); bu sürümde uygulama denetimi yok."; exit 1; }
al() { curl -fsS -m 5 "http://127.0.0.1:$PORT/saglik" 2>/dev/null | node -e 'let s="";process.stdin.on("data",d=>s+=d).on("end",()=>{try{const v=process.argv[1].split(".").reduce((a,k)=>a?.[k],JSON.parse(s));console.log(v??"")}catch{console.log("")}})' "$1"; }
BR=/etc/systemd/system/soncephe-kapat
bekle_sil() { [ -f "$BR.timer" ] || return 0; systemctl disable --now soncephe-kapat.timer >/dev/null 2>&1 || true; rm -f "$BR.timer" "$BR.service"; systemctl daemon-reload; }
kapat() { mkdir -p "$I"; date '+%Y-%m-%d %H:%M' > "$B"; chmod 644 "$B"; for _ in $(seq 8); do sleep 1; [ "$(al tarayici)" != kapali ] || break; done
  [ "$(al tarayici)" = kapali ] || { rm -f "$B"; echo "HATA: sunucu kapatmayı görmedi; geri alındı."; exit 1; }; bekle_sil
  echo "Tarayıcı KAPALI: oyun yalnız Android ve iPhone uygulamasında açılıyor. Hesaplar duruyor. Geri açmak: sudo bash $TARGET/mobil.sh tarayici-ac"; }
case "${1:-durum}" in
  durum)
    [ -n "$(al ok)" ] || { echo "Oyun sunucusu yanıt vermiyor (kapı $PORT)"; exit 1; }
    echo "Tarayıcı             : $(al tarayici)$([ ! -f "$BR.timer" ] || echo "  (ilk uygulama girişinden sonra kendiliğinden kapanacak)")"
    echo "Uygulama adresleri   : $(cat /etc/soncephe/sunucular 2>/dev/null || echo yok)"
    echo "Android uygulaması   : $(node -p 'const o=JSON.parse(require("fs").readFileSync(process.argv[1]));`${o.ad} (${(o.boy/1048576).toFixed(0)} MB)`' "$I/surum.json" 2>/dev/null || echo 'henüz hazır değil')"
    echo "Güncelleme imzası    : $(node "$TARGET/sunucu/imza.js" acik /etc/soncephe/guncelleme/ozel.pem 2>/dev/null || echo yok)"
    echo "Son 7 günde oynayan  : $(al oturum.uygulama) uygulamada ($(al oturum.kanitli) yeni uygulamada, $(al oturum.donanim) donanım belgeli), $(al oturum.tarayici) yalnız tarayıcıda"
    echo "Yedekle, paylaşma    : /etc/soncephe/guncelleme ve /etc/soncephe/apk" ;;
  tarayici-kapat)
    [ -n "$(al ok)" ] || { echo "Oyun sunucusu yanıt vermiyor; hiçbir şey değişmedi."; exit 1; }
    K="$(al oturum.kanitli)"; if [ "${K:-0}" -lt 1 ] && [ "${EMIN:-0}" != 1 ]; then
      command -v systemctl >/dev/null && [ -d /run/systemd/system ] || { echo "KAPATILMADI: henüz hiçbir telefon yeni uygulamayla giriş yapmadı. Uygulamadan bir kez gir, sonra yeniden çalıştır. (Yine de kapat: EMIN=1)"; exit 1; }
      printf '[Unit]\nDescription=SON CEPHE: ilk uygulama girisinden sonra tarayiciyi kapat\n[Service]\nType=oneshot\nEnvironment=TARGET=%s PORT=%s\nExecStart=/bin/bash %s/mobil.sh kapat-dene\n' "$TARGET" "$PORT" "$TARGET" > "$BR.service"
      printf '[Unit]\nDescription=SON CEPHE tarayici kapatma denetimi\n[Timer]\nOnActiveSec=20\nOnUnitInactiveSec=45\nAccuracySec=5\n[Install]\nWantedBy=timers.target\n' > "$BR.timer"
      systemctl daemon-reload; systemctl enable --now soncephe-kapat.timer >/dev/null 2>&1
      echo "Tarayıcı kapatma HAZIR: ilk telefon yeni uygulamayla giriş yapınca en geç 1 dakikada kendiliğinden kapanır (o ana dek kimse dışarıda kalmaz)."; echo "Beklemeden kapatmak: sudo EMIN=1 bash $TARGET/mobil.sh tarayici-kapat     Vazgeçmek: sudo bash $TARGET/mobil.sh tarayici-ac"; exit 0; fi
    kapat ;;
  kapat-dene) K="$(al oturum.kanitli)"; [ "${K:-0}" -ge 1 ] || exit 0; kapat ;;   # zamanlayıcı çağırır
  tarayici-ac) bekle_sil; rm -f "$B"; sleep 4; echo "Tarayıcı: $(al tarayici)" ;;
  imza-ekle)
    X="$(tr -d ': \r\n' <<< "${2:-}" | tr 'A-F' 'a-f')"; [[ "$X" =~ ^[0-9a-f]{64}$ ]] || { echo "SHA-256 parmak izi 64 onaltılık hane olmalı"; exit 1; }
    mkdir -p "$I"; node -e 'const fs=require("fs"),[,f,x]=process.argv;let L=[];try{L=JSON.parse(fs.readFileSync(f))}catch{}fs.writeFileSync(f,JSON.stringify([...new Set([...L,x])]),{mode:0o644})' "$I/imza-ek.json" "$X"; echo "Eklendi" ;;
  *) sed -n '2,8p' "$0"; exit 1 ;;
esac
