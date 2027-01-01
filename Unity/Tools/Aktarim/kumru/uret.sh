#!/bin/bash
# uret.sh <boş çalışma klasörü> : Kumru.fbx → oyundaki dört Kumru dosyası. Gerekenler BENIOKU.md'de (PY, MESHOPT, WEB).
set -e; K=$(cd "$(dirname "$0")" && pwd); U=$K/../../..; H=$U/../KaynakVarliklar/Tripo_ham/Kumru_2027; C=$(mkdir -p "$1" && cd "$1" && pwd); PY=${PY:-python3}; : "${WEB:?WEB=<claude/oyun dalındaki web klasörü>}" "${MESHOPT:?MESHOPT=<meshoptimizer/index.js>}"; export MESHOPT
[ -e "$C/web" ] || cp -r "$WEB" "$C/web"
$PY -I $K/oku.py $H/Kumru.fbx $C/yeni.npz; $PY -I $K/maske.py $C/yeni.npz $H/Kumru_basecolor.jpg $C/sac.npy
$PY -I $K/oturt.py $C/yeni.npz $C/sac.npy "$WEB/mj/Kumru.glb" $H/Kumru_basecolor.jpg $H/Kumru_normal.jpg $C/Kumru_web.glb 32000; cp $C/Kumru_web.glb $C/web/mj/Kumru.glb
$PY -I $K/bas.py $C/Kumru_web_ek.npz $H/Kumru_basecolor.jpg "$WEB/img/kostum/sivil_Kumru.bin" "$WEB/lod.bin" $C/web
export SC_WEB=$C/web SC_HEDEF=$C/cikti; P=(); for i in kostum.kralice kostum.buzperisi '^karakter' '^sivil'; do timeout 300 node $K/../is_kumru.mjs "$i" & P+=($!); done; for p in "${P[@]}"; do wait $p; done
for f in kralice buzperisi; do $PY -I $K/sac_ustte.py $C/cikti/Kostum/${f}_Kumru.glb $C/Kumru_web_ek.npz; done
for f in Karakter/Kumru Kostum/kralice_Kumru Kostum/buzperisi_Kumru Kostum/sivil_Kumru; do cmp -s $C/cikti/$f.glb $U/Assets/SonCephe/Art/Web/$f.glb && echo "aynı   $f" || echo "FARKLI $f"; done; echo "çıktı: $C/cikti (oyuna kendisi kopyalamaz)"
