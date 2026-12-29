# RP: sunucu ile Unity arasındaki iletişim

Seviye, puan, görev, ödül ve UC yalnız sunucuda hesaplanır (`sunucu/rp.js`, tablolar `sunucu/rp_veri.js`). Unity gösterir ve istek yollar; hiçbir sayıyı kendisi hesaplayıp kaydetmez.

## Geliştirme sunucusu
```
cd sunucu && npm install && cd ..
node sunucu/gelistirme.js                 # http://127.0.0.1:8790
HOST=0.0.0.0 node sunucu/gelistirme.js    # aynı ağdaki telefondan denemek için
node sunucu/testler/rp_seviye.cjs         # UC ile seviye alma testleri
```
Veri geçici klasördedir (`GELISTIRME_VERI` ile değişir). `/opt/soncephe` içinde, canlı veriyle ya da kendi açmadığı dolu bir klasörle çalışmaz.

**Canlı sunucu `claude/oyun` dalından güncellenir.** Bu daldaki sunucu değişiklikleri kullanıcı onaylamadan oraya gönderilmez.

## İletiler
WebSocket `/ws`, girişten (`hello` → `welcome`) sonra. İstek `{t:'rp', id, is, …}`, yanıt `{t:'ack', id, ok, code, msg, data}`. `data` her başarılı yanıtta RP'nin güncel özetidir.

| `is` | Alanlar | İş |
|---|---|---|
| `al` | `tb:1` ödül tablosunu da ister | Özet |
| `satin` | `no` | RP'yi açar (`fiyat` UC) |
| `seviye` | `n` adet, `no` | UC ile `n` seviye alır (`n × svUc` UC) |
| `gorev` | `k` görev anahtarı ya da `'*'` | Biten görevin puanını alır |
| `odul` | `s:'u'\|'p'`, `sv`; hepsi için `s:'*'` | Seviye ödülünü alır |
| `gordum` | | Sezon sonu bildirimini kapatır |

`no`: her satın alma için istemcinin ürettiği 8-40 karakterlik numara (harf, rakam, `_`, `-`). Yanıt gelmezse **aynı numarayla** yeniden istenir; sunucu ikinci kez UC çekmez. Yeni satın almada yeni numara kullanılır.

### `seviye` yanıtı
`data.s`: `{yeni:1, n, f, sv0, sv}` (adet, ödenen UC, eski ve yeni seviye); yinelenen istekte `{ayni:1, n, sv}`. Özetteki ilgili alanlar: `svUc` seviye fiyatı, `svRp` bir seviyenin puanı, `enSv` son seviye, `sv` seviye, `p` puan, `sa` UC ile alınan seviye, `uc` bakiye, `pr` RP açık mı.

| `code` | Anlamı |
|---|---|
| `uc` | Bakiye yetmiyor |
| `adet` | Adet geçersiz ya da 100. seviyeyi aşıyor |
| `son` | Zaten 100. seviyede |
| `kapali` | Sezon açık değil |
| `is` | Geçersiz istek numarası |
| `hiz` | 20 saniyede 60'tan çok istek |

Kurallar: o anki yarım seviye puanı korunur; görevler tamamlanmış sayılmaz; ödüller ayrıca `odul` ile alınır. RP açılmadan da seviye alınabilir, o zaman yalnız ücretsiz sıra açılır; RP sonradan açılınca premium ödüller de alınabilir.
