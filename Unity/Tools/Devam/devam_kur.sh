#!/bin/bash
# Yeni makinede bütün çalışma ortamını kurar; var olanı yeniden kurmaz. Yarım işler GitHub'daki calisma/<kol> dallarından gelir.
#   devam_kur.sh <boş ya da eski S klasörü>      (indirme ~2-6 dk; parça parça ve yeniden başlatılabilir)
set -euo pipefail
S=$(mkdir -p "${1:?S klasörü}" && cd "$1" && pwd); D=$(cd "$(dirname "$0")/../../.." && pwd); cd "$D"; mkdir -p "$S"/{is,cikti,unity/ed,unity/ios,unity/is}
cat > "$S/ortam.sh" <<O
export S=$S SC_WEB=$S/web150/web SC_HEDEF=$S/cikti SC_UNITY=$S/unity/ed/Editor SC_IOS=$S/unity/ios SC_IS=$S/unity/is A=$D/Unity/Tools/Aktarim U=$D/Unity
export SC_DXC=$S/dxc/bin/dxc
O
sed "s#S (devam_kur.sh yazdırır)#$S#" "$D/Unity/Tools/Devam/ORTAK.md" > "$S/ORTAK.md"
git worktree prune
# 150.0-1 web kaynağı (salt okunur)
if [ ! -d "$S/web150" ]; then git fetch -q origin claude/oyun; git cat-file -e d289c1c || git fetch -q --unshallow origin claude/oyun; git worktree add -q --detach "$S/web150" d289c1c; fi
[ -d "$S/web150/sunucu/node_modules" ] || (cd "$S/web150/sunucu" && npm ci --no-audit --no-fund)
[ -d "$S/sunucu_kopya" ] || { cp -r sunucu "$S/sunucu_kopya"; ln -s "$S/web150/sunucu/node_modules" "$S/sunucu_kopya/node_modules"; }
# Unity'nin derleyicisi, dll'leri ve paketleri (Editor çalışmaz, lisans gerekmez)
V=$(sed -n 's/^m_EditorVersion: //p' Unity/ProjectSettings/ProjectVersion.txt); R=$(sed -n 's/^m_EditorVersionWithRevision: .*(\(.*\))$/\1/p' Unity/ProjectSettings/ProjectVersion.txt); B=https://download.unity3d.com/download_unity/$R; X="--retry 3 -fsSL"
if [ ! -f "$S/unity/ed.tamam" ]; then curl $X "$B/LinuxEditorInstaller/Unity-$V.tar.xz" | tar -xJ -C "$S/unity/ed" --wildcards 'Editor/Data/Managed/*' 'Editor/Data/NetStandard/*' 'Editor/Data/NetCoreRuntime/*' 'Editor/Data/DotNetSdkRoslyn/*' 'Editor/Data/Resources/PackageManager/Editor/*' 'Editor/Data/Resources/PackageManager/BuiltInPackages/*'; touch "$S/unity/ed.tamam"; fi
if [ ! -f "$S/unity/ios.tamam" ]; then curl $X "$B/LinuxEditorTargetInstaller/UnitySetup-iOS-Support-for-Editor-$V.tar.xz" | tar -xJ -C "$S/unity/ios" --wildcards '*/Variations/il2cpp/Managed/*'; touch "$S/unity/ios.tamam"; fi
# Gölgelendirici denetimi için DXC
if [ ! -x "$S/dxc/bin/dxc" ]; then mkdir -p "$S/dxc"; curl $X -o "$S/dxc/d.tgz" https://github.com/microsoft/DirectXShaderCompiler/releases/download/v1.8.2505.1/linux_dxc_2025_07_14.x86_64.tar.gz; tar -xzf "$S/dxc/d.tgz" -C "$S/dxc"; fi
# Yarım kollar: calisma/<kol> son hâlini açar. Henüz unity-migration'a girmemiş olanlar gelir.
git fetch -q origin unity-migration '+refs/heads/calisma/*:refs/remotes/origin/calisma/*'
for r in $(git for-each-ref --format='%(refname:short)' refs/remotes/origin/calisma/); do k=${r##*/}; grep -qx "$k" Unity/Tools/Devam/biten.txt && continue; mkdir -p "$S/tmp_$k" "$S/unity/is_$k"; [ -d "$S/is/$k" ] && continue
  if git merge-base --is-ancestor "$r" origin/unity-migration; then echo "$k: bitmiş ve birleşmiş"; continue; fi
  git worktree add -q --no-checkout -B "is/$k" "$S/is/$k" "$r"; (cd "$S/is/$k" && git sparse-checkout set Unity sunucu .github && git checkout -q "is/$k"); echo "$k: yarım iş açıldı ($(git log -1 --format=%s "$r" | cut -c1-90))"; done
echo "Hazır. Ortam: . $S/ortam.sh"
