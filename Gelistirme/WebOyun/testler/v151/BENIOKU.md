# v151 – performans ölçümü

Gerçek sunucu aynı süreçte, oyun Chromium'da çalışır. Çizim komutları sayılır ama ekran kartına gönderilmez; ölçülen şey oyunun kendi işlemci işidir. Telefon FPS'i değildir.
`KÖK`: içinde `web/` ve `sunucu/` olan klasör (eski sürümü ayrı klasöre açıp aynı komutla karşılaştırın). `CIKTI`: sonuç klasörü (yoksa geçici klasör), `ET`: dosya adı etiketi, `SADE=1`: en az müdahaleli ölçüm.

| Komut | Ne ölçer |
|---|---|
| `node olc.cjs KÖK harita PORT dur,kos,don,cat,arac` | durma, koşma, hızlı kamera, çatışma + patlama, araç. `DERLE=1`: maçta derlenen her gölgelendirici ve çağıran yer |
| `node ek.cjs KÖK harita PORT ucak\|yuz\|dog\|ag` | uçak + paraşüt, su, yeniden doğma, ağ trafiği ve sunucu adımı |
| `node uzun30.cjs KÖK PORT 30` | haritadan haritaya geçerek kesintisiz oyun, dakikada bir bellek ve kare sayımı |
| `node tekrar151.cjs KÖK PORT canakkale,arena,canakkale` | aynı haritaya ikinci giriş; silinmiş dokuyla çizim, bombalı saldırıda yarıda kalan kare (beklenen: 0) |
| `node perde.cjs KÖK PORT canakkale` | yüklemedeki uzun kareler perdenin arkasında mı, perde açıldıktan sonra kaç tane var |
| `node shader_ag.cjs KÖK arena\|ambar PORT` | çevrim içi haritalarda bozuk gölgelendirici var mı (ada, canakkale: `v142/golgehata142`) |
| `node havan151.cjs KÖK PORT` | Çanakkale'de havan ve obüs: görünme, başına geçme, bırakma |
| `KISA=1 node yigin151.cjs KÖK PORT canakkale` | maçtan lobiye dönünce kalan bellek; `KISA` olmadan en büyük diziler ve onları tutan nesne |
| `SIRA=canakkale:.3,ambar:.01,canakkale:.01 node sira151.cjs KÖK PORT 9` | verilen harita sırasında kısa oyun (dakika); yarıda kalan çizimi nesnesiyle yazar (beklenen: yok) |
| `node der_ucak151.cjs KÖK PORT` | Karayel Adası'nda uçaktan inişe kadar derlenen programlar: çizimi beklettiren mi, boş karede mi |
| `node derleme151.cjs KÖK harita PORT [ms]` | maç açıldıktan sonra derlenen gölgelendiriciler ve çağıran yer (beklenen: `[]`) |
| `LST=liste.txt node yuklenen151.cjs KÖK harita PORT` | yüklemede derlenen bütün gölgelendiriciler, çağıran yer ve maçta kullanılıp kullanılmadığı |
| `node golge_ayni.cjs` | yanındaki `eski/` ve `yeni/` klasörlerindeki `three.module.js` ile 90 cisimli sahne; görüntü ve gölge haritası aynı mı (beklenen: AYNI) |
| `node kutu151.mjs ESKİ/game.js YENİ/game.js` | kutu, zemin, itme ve ışın sorguları iki sürümde aynı mı (beklenen: fark 0) |
| `node acik.cjs KÖK harita PORT CDP` + `node calis.cjs CDP panel151.js` | geliştirici paneli açılır, kapanır, iz bırakmaz |
| `node calis.cjs CDP kapi_onbellek151.js` | kapı açılıp kırılınca kutu önbelleği doğru mu |

`harita`: ada, canakkale, arena, ambar.

## Adil karşılaştırma

Oyunun uyarlanır çözünürlüğü takılan sürümde görüntüyü küçültür; o sürüm ölçümde daha hızlı görünür. Bu yüzden `ort.cjs` çözünürlüğü ve tempoyu sabit tutar (yalnız ölçüm tarayıcısında, `kalite.js` yanıtı değiştirilerek). Oyundaki gibi serbest bırakmak için `UYAR=1`.

## Test sayfası isteyen eski sınamalar

`v98/ort98.cjs` kullananlar `/site/test.html` ister: `web/index.html`in `config.js`, `net-vps.js` satırları çıkarılmış, `kapi.js` yerine `game.js` konmuş hâli; gerisi `web/`. Depodaki `Gelistirme/WebOyun/test.html` eskidir, onunla açılmaz.
