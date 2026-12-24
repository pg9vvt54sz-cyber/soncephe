#!/bin/bash
# bütün kiti sıkıştır: CIKTI=<klasör> bash hepsi.sh
cd "$(dirname "$0")"; N="nice -n 12 node sik.mjs"
IZIN=1 SADE='{"GozetlemeKulesi_LOD0":[0.78,0.004],"TunelAgiz_LOD0":[0.75,0.004],"TopTabya_LOD0":[0.66,0.005],"KomutaSiginak_LOD0":[0.66,0.005],"KiyiTopu_LOD0":[0.66,0.005],"SahraTopu_LOD0":[0.7,0.004],"DemirHalka_A_LOD0":[0.6,0.004],"TelRulo_A_LOD0":[0.7,0.004],"TelRulo_B_LOD0":[0.7,0.004],"Esya_LOD0":[0.7,0.004],"Tekne_LOD0":[0.7,0.004],"TelgrafDirek_LOD0":[0.7,0.004]}' $N SiperKit
IZIN=1 SADE='{"Ucurum_A_LOD0":[0.6,0.006],"Ucurum_B_LOD0":[0.8,0.006],"Ucurum_C_LOD0":[0.6,0.006]}' $N KayaKit
$N SavasUcagi
IZIN=1 SADE='{"LOD0":[0.21,0.04],"LOD1":[0.35,0.04]}' $N TankEnkaz
SADE='{"govde_LOD0":[0.75,0.004],"kule_LOD0":[0.8,0.004]}' $N SiperTanki
echo BITTI
