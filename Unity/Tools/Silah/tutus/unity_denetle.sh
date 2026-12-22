#!/usr/bin/env bash
# Unity silah tutuşu: veriyi yeniden üretir ve Unity Editor gerektirmeyen bütün denetimleri çalıştırır.
# kullanım: bash Tools/Silah/tutus/unity_denetle.sh [numpy+scipy olan python] [bpy (Blender) olan python]
set -euo pipefail
cd "$(dirname "$0")/../../.."
PY="${1:-python3}"; BPY="${2:-}"; T=Tools/Silah/tutus; A=Assets/SonCephe
echo "== 1) veri: tarayıcı uzayı -> Unity prefab uzayı"
python3 $T/unity_aktar.py $T/tutus_unity.json $A/Data/Tutus/tutus_unity.json
echo "== 2) el/parmak eklemleri: tarayıcı ↔ Unity aynası"
"$PY" -I $T/unity_dogrula.py $A/Data/Tutus/tutus_unity.json $T/geo $T/tutus_unity.json
echo "== 3) silahın gövdeye yerleşimi: kavrama.js ↔ WeaponHolder.Grip.cs"
"$PY" -I $T/unity_yerlesim_kiyas.py Web/kavrama.js $A/Scripts/Runtime/Weapons/WeaponGripProfile.cs $T/tutus_unity.json $A/Data/Tutus/tutus_unity.json $T/geo
if [ -n "$BPY" ]; then
  echo "== 4) karakter FBX: varsayılan poz = bağlama pozu"
  "$BPY" -I $T/unity_poz_kontrol.py -- "$PWD/$A/Art/Models/Erkek.fbx" "$PWD/$A/Art/Models/Askim.fbx" "$PWD/$A/Art/Models/Tererist.fbx" 2>&1 | grep kemik
  echo "== 5) karakter FBX dinlenme pozu = tutuş verisinin pozu"
  "$BPY" -I $T/unity_rest_kiyas.py -- $T/tutus_unity.json "$PWD/$A/Art/Models" 2>&1 | grep -v "^Blender\|^$\|FBX version\|Data are loaded" | tail -8
  echo "== 6) silah FBX'leri veri kutusuna oturunca tarayıcı geometrisiyle çakışıyor mu"
  "$BPY" -I $T/unity_model_kiyas.py -- $A/Data/Tutus/tutus_unity.json "$PWD/$A/Art/Models" $T/geo $T/tutus_unity.json 2>&1 | grep -v "^Blender\|^$\|FBX version\|Data are loaded" | tail -14
else
  echo "(4-6 atlandı: Blender python verilmedi)"
fi
