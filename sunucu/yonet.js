// SON CEPHE – oyun içi yönetim: süreli hesap kapatma (ban) ve kilitli eşya gönderme.
// Yetki yalnız yetki.json'daki 'yonetici' listesindedir (node yetki.js yonetici ver <ad>) ve HER istekte burada denetlenir; telefondaki düğmeler yalnız görünümdür.
// Ban: hesap.ban = { bit, neden, kim, t } (süre denetimi hesap.js › banBak). Gönderilen eşya: hesap.prof.hk (kilit denetimi kademe.js › gecer).
'use strict';
const fs = require('fs'), path = require('path'), KDM = require('./kademe.js');
const GID = /^\d{9}$/, SURE = { 1: 86400000, 7: 7 * 86400000, 365: 365 * 86400000 }, ADT = /[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u202a-\u202e\u2066-\u2069\ufeff]/g;
// Sandıktan çıkan kıyafetler (telefondaki kiyafet.js KATALOG'unda sn > 0 olanlar)
const GIYSI = Object.keys(KDM.GIYSI).filter(k => !KDM.GIYSI[k].rp && !KDM.GIYSI[k].yok); // RP eşyaları elle gönderilemez: yalnız RP'den kazanılır
const kural = T => Object.keys(T).filter(a => T[a][1].g !== 99 && !T[a][1].rp && !T[a][1].yok && Object.keys(T[a][1]).some(k => T[a][1][k] > 0));
// gönderilebilen bütün anahtarlar: d desen, k sandık, b bıçak, e eldiven, c çerçeve, a araç, y giysi
const HEDIYE = new Set([...kural(KDM.DESEN).map(a => 'd.' + a), ...kural(KDM.KASA).map(a => 'k.' + a), ...kural(KDM.BICAK).map(a => 'b.' + a), ...kural(KDM.ELDIVEN).map(a => 'e.' + a), ...kural(KDM.CERCEVE).map(a => 'c.' + a), ...Object.keys(KDM.ARAC).filter(a => !KDM.ARAC[a].rp && !KDM.ARAC[a].yok).map(a => 'a.' + a), ...GIYSI.map(a => 'y.' + a), ...Object.keys(KDM.OZEL_SN).filter(a => !KDM.OZEL_SN[a].yok).map(a => 'o.' + a)]);
const nedenTemiz = v => [...String(v ?? '').replace(ADT, ' ').replace(/\s+/g, ' ').trim()].slice(0, 120).join('');

class Yonetim {
  // C: H, SOS, acik (gid → bağlantı), send, at(gid): oyuncuyu maçtan ve oyundan çıkarır, macta(gid), gunluk
  constructor(veri, C) { this.C = C; this.f = path.join(veri, 'yonetim.jsonl'); }
  // kim, kime, ne zaman, ne, neden: silinmeyen kayıt
  kaydet(c, a, is, ek) { const { H, gunluk } = this.C, k = H.gid.get(c.gid), o = { t: new Date().toISOString(), is, kim: c.gid, kimAd: k?.ad, kime: a.gid, kimeAd: a.ad, ...ek }; try { fs.appendFileSync(this.f, JSON.stringify(o) + '\n', { mode: 0o600 }); } catch (e) { console.error('yönetim kaydı yazılamadı', e.message); } gunluk?.(`YÖNETİM ${o.kimAd} → ${o.kimeAd} (${a.gid}): ${is}${ek.gun ? ` ${ek.gun} gün` : ''}${ek.neden ? ' · ' + ek.neden : ''}${ek.L ? ` · ${ek.L.length} eşya` : ''}`); }
  durum(a) { const { H, SOS, acik, macta } = this.C, p = a.prof || {}, b = H.banBak(a); return { gid: a.gid, ad: a.ad, n: p.name || a.ad, on: acik.has(a.gid) ? macta(a.gid) ? 2 : 1 : 0, yon: SOS.yonetici(a.gid) ? 1 : 0, yet: SOS.yetkili(a.gid) ? 1 : 0, oz: SOS.ozelMi(a.gid) ? 1 : 0, ban: b ? { bit: b.bit, neden: b.neden, t: b.t, kim: H.gid.get(b.kim)?.ad || '' } : null, s: Date.now(), p: { level: p.level || 1, kp: p.kp || 0, kpEn: p.kpEn || 0, enk: p.enk || 0, hk: p.hk || [] } }; }
  mesaj(c, m, ack) { const { H, SOS, acik, send, at } = this.C, hata = (k, t) => ack(false, k, t);
    if (!SOS.yonetici(c.gid)) return hata('yetki', 'Bu işlem için yetkin yok'); if (H.dolu('yon' + c.gid, 120, 60000)) return hata('hiz', 'Çok hızlı, biraz bekle'); H.art('yon' + c.gid, 60000);
    const g = m.is === 'bul' ? H.ara(m.q)?.gid : m.gid, a = typeof g === 'string' && GID.test(g) ? H.gid.get(g) : null; if (!a) return hata('yok', 'Oyuncu bulunamadı');
    switch (m.is) {
      case 'bul': case 'bak': return ack(true, null, null, this.durum(a));
      case 'ban': { const ms = Object.hasOwn(SURE, m.gun) ? SURE[m.gun] : 0, neden = nedenTemiz(m.neden); if (!ms) return hata('sure', 'Ban süresi geçersiz'); if ([...neden].length < 3) return hata('neden', 'Ban nedenini yaz (en az 3 harf)'); if (a.gid === c.gid) return hata('kendin', 'Kendini banlayamazsın'); if (SOS.yonetici(a.gid)) return hata('yonetici', 'Başka bir yöneticiyi banlayamazsın');
        const t = Date.now(); a.ban = { bit: t + ms, neden, kim: c.gid, t }; this.C.onay?.(a, t); H.kirli.add(a); this.kaydet(c, a, 'ban', { gun: +m.gun, bit: new Date(a.ban.bit).toISOString(), neden }); at(a.gid); return ack(true, null, null, { ...this.durum(a), on: 0 }); }
      case 'banac': { const b = H.banBak(a); if (!b) return hata('yok', 'Bu hesap zaten açık'); delete a.ban; this.C.onayGeri?.(a, b.t); H.kirli.add(a); this.kaydet(c, a, 'ban kaldırıldı', { eskiNeden: b.neden, eskiBit: new Date(b.bit).toISOString() }); return ack(true, null, null, this.durum(a)); }
      // yetkili (yalnız bakan) rolü: yalnız yönetici verir ve alır
      case 'yetkili': { const ver = m.ver === 1; if (a.gid === c.gid) return hata('kendin', 'Kendi yetkini değiştiremezsin'); if (SOS.yonetici(a.gid)) return hata('yonetici', 'Bu oyuncu zaten yönetici'); if (SOS.yetkili(a.gid) === ver) return hata('ayni', ver ? 'Bu oyuncu zaten yetkili' : 'Bu oyuncunun yetkisi yok'); if (ver && H.banBak(a)) return hata('ban', 'Banlı hesaba yetki verilemez'); if (ver && SOS.yetkililer().length >= 50) return hata('dolu', 'En çok 50 yetkili olabilir');
        if (!SOS.yetkiliYaz(a.gid, ver)) return hata('yazma', 'Yetki yazılamadı'); this.kaydet(c, a, ver ? 'yetki verildi' : 'yetki alındı', {}); const o = acik.get(a.gid); if (o) send(o, { t: 'yon', k: 'yetkili', a: ver ? 1 : 0 }); return ack(true, null, null, this.durum(a)); }
      case 'hediye': { const L = Array.isArray(m.L) ? [...new Set(m.L.slice(0, 400).filter(k => typeof k === 'string' && (HEDIYE.has(k) || k === 'ozel')))] : []; if (!L.length) return hata('esya', 'Gönderilecek eşya seçilmedi');
        const oz = L.includes('ozel') && !SOS.ozelMi(a.gid); if (oz && !SOS.ozelVer(a.gid)) return hata('yazma', 'Özel hesap yetkisi yazılamadı'); const E = L.filter(k => k !== 'ozel'), p = a.prof ||= {}, yeni = KDM.hakEkle(p, E), hk = p.hk; H.kirli.add(a); this.kaydet(c, a, 'hediye', { L, yeni: yeni.length + (oz ? 1 : 0) }); const o = acik.get(a.gid); if (o) send(o, { t: 'yon', k: 'hediye', L, hk, oz: SOS.ozelMi(a.gid) ? 1 : 0 }); return ack(true, null, null, { ...this.durum(a), yeni: yeni.length + (oz ? 1 : 0), bildirim: o ? 1 : 0 }); }
    } return hata('is', 'Bilinmeyen istek'); }
}
module.exports = { Yonetim, HEDIYE, GIYSI, SURE };
