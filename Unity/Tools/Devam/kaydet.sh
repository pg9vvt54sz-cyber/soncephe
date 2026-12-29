#!/bin/bash
# Çalışan kolların (S/is/<kol>) o anki hâlini, commit edilmemiş dosyalar dahil, GitHub'daki calisma/<kol> dalına kaydeder.
# Kolun kendi dalına, dosyalarına ve git dizinine dokunmaz: geçici dizinle ağaç yazar, önceki kaydın ve kolun son commit'inin üstüne ekler (zorla gönderme yok).
#   kaydet.sh <S klasörü> [dakika]      dakika verilirse o kadar süre 10 dakikada bir yineler
set -u; S=${1:?S klasörü}; SURE=${2:-0}; SON=$((SECONDS + SURE * 60)); exec 9>"$S/kaydet.lock"; flock -n 9 || { echo "başka bir kayıt döngüsü çalışıyor"; exit 0; }
kaydet() { local d=$1 k; k=$(basename "$d"); ( cd "$d" || exit; gd=$(git rev-parse --git-dir) || exit
  ix=$(mktemp "$S/ix-XXXX"); cp "$gd/index" "$ix"; export GIT_INDEX_FILE="$ix"; trap 'rm -f "$ix" "$ix.lock"' EXIT
  git add -A -- . 2>/dev/null; agac=$(git write-tree) || exit
  onceki=$(git rev-parse -q --verify "refs/remotes/origin/calisma/$k" || true); bas=$(git rev-parse HEAD)
  [ -n "$onceki" ] && [ "$(git rev-parse "$onceki^{tree}")" = "$agac" ] && exit
  p=(-p "$bas"); if [ -n "$onceki" ] && ! git merge-base --is-ancestor "$onceki" "$bas"; then p=(-p "$onceki"); git merge-base --is-ancestor "$bas" "$onceki" || p+=(-p "$bas"); fi
  if [ "$agac" = "$(git rev-parse "$bas^{tree}")" ] && { [ -z "$onceki" ] || git merge-base --is-ancestor "$onceki" "$bas"; }; then c=$bas; else
    c=$(git commit-tree "$agac" "${p[@]}" -m "Ara kayıt: $k $(date -u '+%d.%m.%Y %H:%M') UTC (yarım iş, birleştirilmez)

Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_014MmSR83uFtbJ7LdfxJTqYd"); fi
  if git push -q origin "$c:refs/heads/calisma/$k" 2>"$S/kaydet.hata"; then git update-ref "refs/remotes/origin/calisma/$k" "$c"; echo "$(date -u +%H:%M) $k ${c:0:9}"; else echo "$(date -u +%H:%M) $k GÖNDERİLEMEDİ: $(tail -1 "$S/kaydet.hata" | cut -c1-200)"; fi ); }
while :; do for d in "$S"/is/*/; do kaydet "${d%/}"; done | tee -a "$S/kaydet.log"; [ $SECONDS -lt $SON ] || break; sleep 600; done
