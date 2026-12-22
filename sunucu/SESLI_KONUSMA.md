# Sesli sohbet sunucusu (LiveKit) – kısa not

Ücretsiz, kendi VPS'inde çalışır. Sunucu `livekit-server` 1.14.1, istemci `livekit-client` 2.26.3 (ikisi de Apache-2.0). Ses kaydedilmez.

## Kurulum
`sudo bash livekit_kur.sh oyun.alanadin.com` – tekrar çalıştırmak güvenlidir; ayar değişmediyse hizmet yeniden başlamaz. Kaldırma: `sudo bash livekit_kaldir.sh` (`--hepsi` anahtarı da siler).

## Kapılar (VPS sağlayıcının panelindeki güvenlik duvarında da açılmalı)
| Kapı | Ne için |
|---|---|
| 7882/udp | ses (asıl yol) |
| 7881/tcp | UDP engelli ağlarda ses |
| 3478/udp | TURN/STUN |
| 443/tcp | bağlantı kurma (Caddy, zaten açık) |

7880 yalnız sunucunun içindedir, **açılmaz**. Kapı doluysa betik hiçbir şeyi durdurmadan çıkar; başka kapı: `LK_TCP=… LK_UDP=… LK_TURN=…`. Genel IP bulunamazsa: `LK_IP=<IPv4> bash livekit_kur.sh …`.

## Caddy
Alan adının bloğuna (bkz. `Caddyfile.ornek`):
```
@ses path /rtc /rtc/*
reverse_proxy @ses 127.0.0.1:7880
```
`/twirp` (yönetim API'si) dışarı verilmez. Caddy'de erişim günlüğü açılırsa `/rtc` adresindeki kısa ömürlü jeton da günlüğe yazılır; açma ya da süz.

## Denetim
- `systemctl status soncephe-livekit`, `journalctl -u soncephe-livekit -n 50`
- `curl http://127.0.0.1:7880/` → `OK`
- `curl -i https://ALANADI/rtc/v1/validate` → 401 (doğru); `https://ALANADI/twirp/…` → 404 (doğru)
- Bağlanıyor ama ses yoksa: panelde 7882/udp ve 7881/tcp kapalıdır.

## Anahtar
`/etc/soncephe/livekit.env` (yalnız root okur). Değiştirme: `sudo bash livekit_kur.sh ALANADI --anahtar-yenile && sudo systemctl restart soncephe`. O anda konuşanlar birkaç saniye kopup yeni jetonla döner.

## Bilinen sınırlar
- "Yakın" kanalında 60 m sınırını istemci uygular: değiştirilmiş bir istemci uzaktaki yakın/tümü konuşmalarını da dinleyebilir. Takım odası ayrıdır; jetonsuz girilemez.
- 443'ten başka her kapıyı kapatan ağlarda (bazı okul/iş yerleri) ses çalışmaz; TURN/TLS için ikinci IP ya da alan adı gerekir.
- `engelle` tek yönlüdür: engellenen seni duymaya devam eder. Sunucudan susturma: `sustur(oda, kimlik)`.
- Uygulama arka plana geçince mikrofon susar, 1 dakika sonra kapanır.
- Hizmet yeniden başlarsa çıkarılan oyuncuların iptal kaydı silinir; eski jeton en çok kendi süresi (10 dk) kadar geçerlidir.
- Gerçek iPhone/Android'de, Bluetooth kulaklıkla ve gerçek telefon aramasıyla denenmedi.
