# Ağ protokolü (web 150.0-1 sunucusu ↔ Unity)

Kaynak: `sunucu/*.js`, `web/net-vps.js`, `web/mac.js`. Unity karşılığı `Scripts/Runtime/Web/Ag/`. Sonucu (hasar, UC, ödül, puan) her zaman sunucu verir; istemci yalnız ister ve gösterir.

Yazım: `alan?` olmayabilir. gid: 9 haneli oyuncu no. i: maçtaki kişi no (0-99) ya da araç no. Bütün konumlar metre, yönler radyan, **web ekseninde**; çeviri yalnız `MacCevir` ve `MacPaket` içinde (`WebKoordinat`).

## 1. Adres ve HTTP
`https://alan` → `/api/<ad>` (POST, JSON) ve `wss://alan/ws`. Uygulama gövdeye `uyg:1` ekler; o zaman yenileme anahtarı çerez yerine `yt` alanında gelir. Hata: `{hata, mesaj}` ve HTTP durumu.

| Ad | Gövde | Yanıt |
|---|---|---|
| `durum` (GET) | | `ok, surum, saat, cevrimici, ses:'livekit'\|'aktarma', pk` |
| `kayit` | `ad, sifre, sifre2, kosul:1, cihaz, prof?` | `et` (kısa erişim anahtarı), `yt`, `acct` |
| `giris` | `ad, sifre, cihaz` | aynı |
| `yenile` | `yt` | aynı; 401: oturum bitti ya da ban |
| `cikis` | `et, yt` | |
| `sifre` | `et, sifre, yeni` | yeni anahtarlar |
| `kod` | `et, sifre` | `kod`: kurtarma kodu, bir kez gösterilir |
| `kurtar` | `ad, kod, yeni, cihaz` | girişle aynı |

Cihazda yalnız `yt` saklanır (iOS Anahtar Zinciri, Android Keystore ile şifreli). Şifre saklanmaz.

## 2. WebSocket
| Yön | İleti | Not |
|---|---|---|
| → | `{t:'hello', et, v:9, kisi?}` | ilk ileti; `kisi {n,ch,w,eq,ds,pc}` |
| ← | `{t:'welcome', id, gid, peer, acct, s, mac}` | `acct {ad,id,ozelKar,prof,kurtarma,ozel?,yon?,yet?,sans{uc,K},rp,sz,ul}`; `mac {mi,mod,hr,faz}`: süren maç |
| ← | `eski_surum` 4004, `oturum_yok` 4003, `baska` 4001 | sürüm eski; anahtar geçersiz; hesap başka cihazda açıldı |
| → / ← | `{t:'ping',c}` / `{t:'pong',c,s}` | saniyede bir; 16 sn ses gelmezse hat ölü sayılır |
| → / ← | `{t,id,…}` / `{t:'ack',id,ok,code,msg,data}` | istek ve yanıt; 10 sn sonra "sonuç belirsiz" |
| → | `kisi {n,ch,eq,w,ds,pc}` | karakter değişti |
| → | `psave {prof}` | ayar ve kuşam; ≤ 32768 bayt, `hk`/UC/sayaçlar yok sayılır |
| → | `olc {fps,dus,dus1,p95,is,takilma,sn,mac,d,olcek,hedef,isi,en,boy,gpu,ist,sur}` | maçta dakikada bir akıcılık ölçümü; yanıt yok |
| → | `ara {q}` | oyuncu ara → `{gid,ad,n,lv,kd,cr,ul,on}` |
| → | `bayrak {k}` | → `{ul}` |

Sınırlar (sunucu fazlasını atar): JSON kovası 120, saniyede 60; konum 60, saniyede 45; ses 60, saniyede 32; `m` iletisi < 16384, varlık ≤ 4096 bayt.

### Odalar (varlık)
`join/leave {room}`, `pres {room,data}`; gelen `peers {room,peers:[{peer,by,presence}]}` ve fark `pd {room,d:[{p,by?,d,x?}],git?}`. Oda `''` (boş ad): lobi; `takim-<kod>`: takım. Kalıcı arkadaşlık belgeleri `set/sub/unsub` ve `snap`.
Takım üyesi: `gid,n,lv,ch,w,eq,ds,kd,pc,hr,md,ot,hd,em?`; lider `hr` harita, `md` kip, `ot` boş yerleri doldur; `hd` hazır.

### `yz` (sohbet, davet)
İstek: `al`, `liste`, `gonder{kime,m}`, `okundu{kim,i}`, `sil{kim,i?}`, `engel{gid,ac:1 engelle\|0 kaldır}`, `davet{gid}`, `istek{gid}`, `istekY{gid,ok}`, `devret{gid}`, `at{gid}`.
Gelen `k`: `msg, gun, davet, istek, istekRed, istekOk, lider{g}, cikti, atildi{g,n}, girilmedi{oda,neden}, kop, kopbit`. Sınır: genel 6 ileti/30 sn, özel 20/20 sn.

### `aj` (klan)
İstek: `al, kur{ad,et,ac,tur,lg}, duzen, ara{q}, bak{id_}, sira{tur:'hafta'\|'toplam'}, katil/geri/davetret{id_}, kabul/ret/davet/davetgeri/cikar/devret{gid}, davet{q}, rol{gid,r}, ayril, sil{ad}, yaz{m}, okundu{i}, takim{gid}`. Gelen `k`: `degis, bitti, istek, girdin, davet, sahip, atildi, msj`.

### `oda` (özel oda)
İstek: `kur{hr,mod,bot,sifre}, gir{no,sifre}, liste, durum, ayril, yer{tk,s}, davet{g}, ayar, at{g}, devret{g}, basla`. Gelen `k`: `durum{o}, cikti{neden}, sahip, davet{no,g,n,hr,mod,x,en}`.

### `rk`, `sl`, `sa`, `uc`, `bil`, `yon`, `rp`
| t | İstekler | Gelen `k` |
|---|---|---|
| `rk` rütbe | `al, sira{mod,sz?}, cer{c}, kart{gid}, profil{gid}` | `fatih` (kademe atladı), `sezon` |
| `sl` salon | `al, profil{gid}, begen{gid}, hediye{gid,k:'cicek'\|'kahve'\|'kupa'}, gordum, gorunur{i,v}, vitrin{r,a}` | `begeni, hediye` |
| `sa` şans | `al, cevir{n:1\|10, no}` | |
| `uc` mağaza | `al, iste{p}, vaz{no}, bonus{i}`; yönetici `liste, onay{no}, ret{no}` | `yeni, onay, ret` |
| `bil` bildirme | `gonder{gid,nd,not}, liste, kapat{gid,en}` | |
| `yon` yönetim | `bul{q}, bak, ban{gid,gun,neden}, banac, yetkili{gid,ver}, hediye{gid,L}` | `bildirim, yetkili, hediye` |
| `rp` | RP_SUNUCU.md | `gun, kalan, bitti` |

**Çift işlem:** `sa cevir`, `rp satin`, `rp seviye` istemcinin ürettiği `no` ile gider. Yanıt gelmezse aynı `no` yeniden yollanır, sunucu ikinci kez UC çekmez. Ödül, bonus ve görev alma sunucuda bir kez yazılır; `uc iste` en çok 3 bekleyen talep açar ve tek başına UC vermez.

## 3. Eşleşme
`{t:'mac', id, is, …}`: `ara{mod,doldur,hr,zorla?}`, `iptal`, `bagla` (maça dön), `birak` (dönmeyi bırak), `seyret{g}`. Kod: `mod, oda, macta, lider, boy, izliyor, hazir` (üye hazır değil; `zorla:1` ile yine de başlar), `arkadas, yok`.
Onaydan sonra `m` iletisi olarak `sira{yer}` ya da `basla` gelir. Kip: `tekli, ikili, manga` ve FPP için sonuna `1`; harita `canakkale, ada, arena, ambar`.

## 4. İkili paketler
### Konum: istemci → sunucu (22 bayt; pilot ve kuleci 29)
| Bayt | İçerik |
|---|---|
| 0 | 2 |
| 1 | yer: 0 bekleme, 1 uçak, 2 hava, 3 yer |
| 2 | bitler: 1 fener, 2 nişan, 4 paraşüt, 8 gece görüşü, 16 susturucu, 32 silah sırtta, 64 bıçak, 128 yumruk |
| 3-4, 5-6, 7-8 | x, y, z × 20 (i16); x ve z'nin 16-19. bitleri 20. baytta |
| 9-10 | yön u16 (0-65535 = 0-6.28319). Oyuncuda **kamera** yönü, sürücüde aracın yönü |
| 11 | eğim × 80 (i8) |
| 12 | hareket no (`AgTablo.Klip`) |
| 13 | bacak dönüşü × 70 |
| 14 / 15 | silah no / atış sayacı |
| 16 | şarjör ilerlemesi; son bit boş şarjör |
| 17 / 18 | araç no (255 yok) / sürücü hızı × 4 |
| 19 | dürbün \| 128, 16 elde bomba, 32 sağa, 64 sola eğilme |
| 20 | x ve z'nin üst 4 biti |
| 21 | 51; 29 baytlıkta araç eğimi × 80 |
| 22-28 | yatış × 80, kule yönü u16, kule eğimi × 80, pervane × 255, hız × 50 (i16) |

Aralık: 78 ms; yakında gerçek oyuncu varken ve arenada 32 ms; pilot en çok 50 ms. Değişmeyen paket 330 ms'de bir. Hatta 4000 bayttan çok bekleyen varsa atlanır.

### Anlık görüntü: sunucu → istemci
`[2, u32 saat, u8 n, u8 nz, u8 na]`, n × 23 bayt kişi, nz × 9 bayt (kullanılmaz), na × 10 bayt araç, varsa `0x51` hava aracı ve kule bölümü. Kişi yönü bakış yönüdür (sunucu π eklemiştir). Ara değer kuralı `Ara.cs` (web/ara.js): 90-320 ms uyarlanan gecikme, en çok 240 ms ileri sürme.

### Ses (LiveKit yoksa ya da ulaşılamıyorsa: `SesKonusma.Yedekte`)
Giden `[1, ADPCM paketi]`, gelen `[1, 9 bayt gid, ADPCM paketi]`; 16 kHz, 640 örnek, 324 bayt.

## 5. Maç iletileri `{t:'m', k, …}`
### İstemci → sunucu
| k | Alanlar | Kural (sunucu) |
|---|---|---|
| `vur` | `i, tur:'mermi', kafa, x,y,zz, a,b,c` | namlu yeri ve yön; silahın atış aralığı ve menzili denetlenir. `tur:'bicak'(ag?)`, `'yumruk'`, `'arac'`; `'govde'` araca (`las` lastik) |
| `dis` | `i` | düşman işareti |
| `nd` | `x,y,z,a,b,c,tur:'sis'?` | en az 600 ms ara, 4 m içinden |
| `dus` | `n` | düşme hızı |
| `al` / `at` | `id,yv?,el?` / `e,n,x,y,z` | |
| `iyi` | `e:'med'\|'bandaj'\|'enerji'` | uygulama bitince yollanır |
| `kal` | `i, dur?` | kaldırma 3,9 sn, 3,4 m |
| `sn` / `cnt` | `L:[[tür,adet]]` / `v` | ölenin çantası / dönüş için çanta özeti (< 2600; arenada yok) |
| `bin` | `i, s, g?` | `i:-1` iner |
| `top, mg, hb, fz, fzK, tur, agor, kor, ac, yrd` | | araç silahları, turbo, görünüm, korna, çarpma, yardım uçağı |
| `hvn, obs` | `is:'bin'\|'in'\|'nis'\|'at'\|'dol', i, y, u` | havan, obüs |
| `kapi` / `cam` | `i,d` (3: vuruldu + namlu) / `L` | |
| `yaz, emj, isr, mik, izle` | `m` ≤ 120 / `n` / `p:[x,z]\|null` / `a` / `i` | arenada `yaz` yok |
| `tkp, dvr, dvrC` | `i` / `i` (-1 geri al) / `g, ok` | birlikte atlama takibi ve devri |
| `kale` | `is:'iste'\|'cagir'\|'cevap'\|'destek'` | |
| `ara, arn` | `e` / | arena silah seçimi, tablo |
| `don, izt, ayril` | | durum yenile (2 sn'de bir), takım izle, ayrıl |

### Sunucu → istemci
| Konu | k |
|---|---|
| Başlangıç | `basla` (ilk ve dönüşte `don:1`: `konum, st, cnt, olu, alinan, dusen, sandik, ben55`), `sira{yer}`, `durum{g,b,kalan}`, `kisi{L,uye?}`, `yeniden{ben,…}` (kişi numaraları değişti), `savas`, `ucs{n}`, `ark` |
| Durum | `say{s,g,tk}`, `tk{L}`, `can{h,en,z,kl,kd,dn,kan,v?,vt?,vx?,vz?}`, `bayil{i,kim,s,tur}`, `kalk{i,kim}`, `kurt{kim}`, `kurtS{ok,i}`, `olum{i,kim,s,tur,kf,g,sk,ef,x,y,z,rv?}` |
| Ateş | `isb{n,kf,o:1 öldü\|2 bayıldı,m}`, `vr{i,y,n}`, `vi{i,e}`, `ats{s,g}`, `atk{r}`, `dis`, `vz{x,z}` |
| Yazı, izleme | `yaz{i,no,n,m}`, `yazHiz`, `emj{i,n}`, `bkn{L}`, `dvrI`, `dvrS`, `izt{tk,n,h,L}`, `izbit` |
| Eşya | `al{id,i,el,n}`, `alyok{id,yok}`, `dr{id,kind,n,x,y,z,i,ds?}`, `sn{s}`, `drop{d,yas}`, `dropin{s,yas}` |
| Patlama | `nd`, `pat{x,y,z,r,bm?}`, `sis`, `kb`, `kbb`, `hc{hc,hcy}`, `sb`, `hvn, hvnN, hvnA, hvnP`, `obs, obsN, obsD, obsA, obsP`, `fzA, fzP, fzU, fzM, fzK` |
| Araç | `binS{ok,i,s,n}`, `agr`, `aTur`, `aCan`, `aLas`, `yakit`, `muh`, `topA`, `mgA`, `hvP`, `aYeni`, `hbA`, `hbM`, `yrd`, `kor`, `aIn`, `duz{x,y,z}` (yerim düzeltildi) |
| Harita | `kp{L:[[kapı,durum,kişi]]\|s:1}`, `cm{L\|s:1}`, `tel{l}` |
| Çanakkale | `c55{n,kp}`, `rv, rvc, dog55, kalk55, uc55`, `kamo, kask55`, `kale, kaleH, kaleC, kaleD, kaleG, kaleI, kaleY` |
| Arena, Ambar | `ar{f,kal,mk,tur,tt,sav,am,sk,al}`, `art{L}`, `ars{kz,n,sk,mvp,mo,bit,yari}`, `arb` (üssümde doğdum), `ard{i,x,z}`, `aras`, `masa{id,e,n}` |
| Sonuç | `sonT{L}`, `son{place,won,kills,dmg,xp,kp0,kp1,kpd,rpB,prof,…}`, `bitti` |

Eşya yerleri ve güvenli bölge mesajla gelmez: `basla.tohum`dan hesaplanır (`Bolge.cs`; ganimet harita kolunda).

### Yükseklik ve hız kuralları (bilinmezse hata doğar)
- `basla.yer` yalnız `[x, z]`'dir. Yerde doğulan haritada (Çanakkale) ve dönüşte `konum: [x, y, z, yön]` de gelir; istemci `MacBaslangic.Yerim`'i ondan doldurur. y = 0 bildirilirse sunucu 5 m'ye kadar kabul eder ve oyuncu yerin altında sayılır: patlama ona işlemez (`AG_TESTLERI.md` › Bomba).
- Kara aracının paketinde yükseklik yoktur: `MacAraci.Konum.y` 0'dır, zeminden bulunur. Hava aracında gelir.
- Uçağın hızı haritaya göredir: Karayel 92, ötekiler 58 m/sn (`MacGiris.UcusHizi`); boyası `go.ds` (`MacGiris.Boya`).
- Havada araçtan inen oyuncu ilk paketinde `Hava` bildirmelidir; `Yer` bildirirse sunucu onu havada durur sayar. Yolcu, araçtayken aracın yerini bildirir.
- Havan ve obüsün güncel durumu `Mac.Havan(i)` ve `Mac.Obus(i)` ile okunur (atış iletisi ayrıca durum iletisi doğurmaz).

## 6. Kopma ve dönüş
Hat koparsa 400 ms'den başlayıp artan aralıklarla yeniden bağlanılır. Maçtaki yer sunucuda `KOPUK_SN` kadar durur; bağlanınca `welcome.mac` doludur, istemci `mac bagla` ile döner ve `basla {don:1}` alır. Uygulama kapanıp açıldıysa oyuncuya sorulur (`Mac.DonusOnerisi`).

## 7. Sesli konuşma
`{t:'ses'}` → `{tur:'aktarma'}` ya da `{tur:'livekit', url, takim, mac}` (her biri `{oda,jeton}`). İz adı kanaldır: `takim, yakin, tumu`; otomatik abonelik kapalı, 24 kbit/sn, dtx, `tumu` dışında red.
Odalar `SesKonusma.Otomatik` iken kendiliğinden kurulur. Ayrıntı, eksik paket ve yedek yol: `LIVEKIT.md`.

## 8. Sınama
Sonuçlar ve kapsam: `AG_TESTLERI.md`.
```
python3 Unity/Tools/Derleme/derleme_denetimi.py editor
export AG_WEB=<150.0-1 kaynağı> AG_SUNUCU=<gelistirme.js klasörü, node_modules kurulu>
Unity/Tools/Derleme/mantik/ag_testi.sh                                  # sayılar + lobi, Ambar, Çanakkale akışı
Unity/Tools/Derleme/mantik/ag_testi.sh bomba neden|mesafe|eski [haritalar]
Unity/Tools/Derleme/mantik/ag_testi.sh mac savas|ada|arena|hat          # AG_BOLUM=füze gibi: yalnız o alt bölüm
Unity/Tools/Derleme/mantik/ag_testi.sh ses
```
Aynı anda birden çok koşu için her birine ayrı `AG_KAPI` (iki kapı kullanır) ve `SC_EK` verilir.
