# Ali hareketlerini üretme

Depo kökünde Node 22+ ve Blender 4.3 ile çalıştırılır. Modelin kendisi değişmez. Kaynaklar geçici klasörlerde tutulur.

```sh
D=$(mktemp -d)
git clone https://github.com/pmndrs/ecctrl "$D/ecctrl"
git -C "$D/ecctrl" checkout e2cab80
git clone https://github.com/IAFahim/humanoid-clips "$D/clips"
git -C "$D/clips" checkout 41219be
blender -b -t 2 -P araclar/ali/oku.py -- "$D/clips/com.humanoid.clips/Models/UAL2_Standard.fbx" "$D"
node araclar/ali/uret.mjs "$D/ecctrl/public/AnimationLibrary.glb" "$D"
cp web/aliKayit.js Gelistirme/WebOyun/aliKayit.js
node testler/ali-hareket.mjs
```

Kaynak ve hedefin T pozlarında dünya uzayındaki kemik yönlerini eşleştiriyoruz. İkinci koleksiyonun ileri ekseni ters olduğundan önce Y çevresinde yarım tur çeviriyoruz. Kökün yatay yolunu oyun fiziği belirliyor. Dizler ve ayaklar sekiz yön ve çömelme yüksekliği için yeniden çözülüyor. Sürünme için ayrı bir kemik döngüsü üretiliyor. Engel geçişlerinde aynı çıkış kaydı farklı süreler ve kök yolları ile kullanılıyor. Merdivende iniş, çıkış döngüsünün tersidir.

## Kaynak incelemesi

| Depo ve sürüm | Karar |
| --- | --- |
| hh-hang/three-player-controller 29403c7 | MIT. Mobil girişte dairesel sınır ve açı hesabı esas alındı. Lisans aliMotor.js içinde. |
| mshaheerz/fpp-tpp-shooter-starter b7b7103 | Oyuncu ivmesi ve kamera incelendi. Kodun MIT lisansı tüm görsel varlıkları kapsamıyor. Dosya aktarılmadı. |
| theyschool/threejs-fps-02 91002fe | Giriş yönetimi incelendi. Dosya aktarılmadı. |
| SkillsCampMbz2026/bot-royale a99fa50 | Lisans doğrulanamadı. Kullanılmadı. |
| pmndrs/ecctrl e2cab80 | Quaternius UAL Standard, CC0. Kaynak gösterimi example/ui/CopyrightNotice.tsx içinde. |
| IAFahim/humanoid-clips 41219be | Quaternius UAL2 Standard, CC0. LICENSE.md iki koleksiyonun da lisansını belirtiyor. |
| J-Ponzo/gltf-universal-animation-library e24c23c, Kinemiq/free-game-animations 647fcdb, yoannmoinet/nipplejs ea425b3 | Karşılaştırma için indirildi. Ürüne dosya taşınmadı. |

Klip adları ağdaki hareket numaralarını değiştirmez. El tutuşları, silah değiştirme, basamak ve eğim temasları için diğer karakterlerle ortak Three.js katmanları çalışır. Bu testler gerçek telefonlardaki kare hızını veya görsel kaliteyi ölçmez.
