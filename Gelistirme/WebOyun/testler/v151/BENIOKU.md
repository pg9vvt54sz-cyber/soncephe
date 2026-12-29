# v151 – performans ölçümü

Gerçek sunucu aynı süreçte, oyun Chromium'da çalışır. Çizim komutları sayılır ama ekran kartına gönderilmez; ölçülen şey oyunun kendi işlemci işidir. Telefon FPS'i değildir.
`KÖK`: içinde `web/` ve `sunucu/` olan klasör (eski sürümü ayrı klasöre açıp aynı komutla karşılaştırın). `CIKTI`: sonuç klasörü (yoksa geçici klasör), `ET`: dosya adı etiketi, `SADE=1`: en az müdahaleli ölçüm.

| Komut | Ne ölçer |
|---|---|
| `node olc.cjs KÖK harita PORT dur,kos,don,cat,arac` | durma, koşma, hızlı kamera, çatışma + patlama, araç. `DERLE=1`: maçta derlenen her gölgelendirici ve çağıran yer |
| `node ek.cjs KÖK harita PORT ucak\|yuz\|dog\|ag` | uçak + paraşüt, su, yeniden doğma, ağ trafiği ve sunucu adımı |
| `node uzun30.cjs KÖK PORT 30` | haritadan haritaya geçerek kesintisiz oyun, dakikada bir bellek ve kare sayımı |
| `node derleme151.cjs KÖK harita PORT [ms]` | maç açıldıktan sonra derlenen gölgelendiriciler ve çağıran yer (beklenen: `[]`) |
| `LST=liste.txt node yuklenen151.cjs KÖK harita PORT` | yüklemede derlenen bütün gölgelendiriciler, çağıran yer ve maçta kullanılıp kullanılmadığı |
| `node golge_ayni.cjs` | yanındaki `eski/` ve `yeni/` klasörlerindeki `three.module.js` ile 90 cisimli sahne; görüntü ve gölge haritası aynı mı (beklenen: AYNI) |
| `node kutu151.mjs ESKİ/game.js YENİ/game.js` | kutu, zemin, itme ve ışın sorguları iki sürümde aynı mı (beklenen: fark 0) |
| `node acik.cjs KÖK harita PORT CDP` + `node calis.cjs CDP panel151.js` | geliştirici paneli açılır, kapanır, iz bırakmaz |
| `node calis.cjs CDP kapi_onbellek151.js` | kapı açılıp kırılınca kutu önbelleği doğru mu |

`harita`: ada, canakkale, arena, ambar.

## Adil karşılaştırma

Oyunun uyarlanır çözünürlüğü takılan sürümde görüntüyü küçültür; o sürüm ölçümde daha hızlı görünür. Bu yüzden `ort.cjs` çözünürlüğü ve tempoyu sabit tutar (yalnız ölçüm tarayıcısında, `kalite.js` yanıtı değiştirilerek). Oyundaki gibi serbest bırakmak için `UYAR=1`.
