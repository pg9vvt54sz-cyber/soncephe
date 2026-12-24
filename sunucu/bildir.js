// SON CEPHE – oyuncu bildirme (hile, küfür…) ve bildirimlere bakan ekip.
// Oyuncu yalnız aynı maçta bulunduğu gerçek bir oyuncuyu bildirebilir; maçta kimlerin olduğunu sunucu kendi kaydından bilir, telefona güvenilmez.
// Bakabilen: yönetici ve yetkili (yetki.json › 'yonetici', 'yetkili'). Bildirimi yalnız yönetici kapatır, banı yalnız yönetici verir (yonet.js). Her istek burada ayrı ayrı denetlenir.
// Kayıt: veri/bildirim.json, en çok 500 bildirim; geçici ada yazılıp tek adımda yerine konur.
'use strict';
const fs = require('fs'), path = require('path'), KDM = require('./kademe.js');
const GID = /^\d{9}$/, NEDEN = { hile: 'Hile', kufur: 'Küfür / hakaret', takim: 'Takım arkadaşına zarar', isim: 'Uygunsuz isim', diger: 'Diğer' };
const EN_COK = 500, DK = 3, SAAT = 20, SAKLA = 1800000 /* biten maçın oyuncu listesi bu kadar tutulur */, MAC_EN = 400;
const TEMIZ = /[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u2028-\u202e\u2060-\u206f\ufeff]/g, notTemiz = v => typeof v === 'string' ? [...v.slice(0, 1000).replace(TEMIZ, ' ').replace(/\s+/g, ' ').trim()].slice(0, 120).join('') : '';

class Bildir {
  // C: H, SOS, acik (gid → bağlantı), send, gunluk, mac(gid) → { id, mod, hr, faz } | null, uyeler() → [[gid, { id, mod, hr }]…]
  constructor(veri, C) { this.C = C; this.f = path.join(veri, 'bildirim.json'); this.no = 1; this.L = []; this.M = new Map(); /* maç no → { u: Set(gid), hr, mod, son } */ this.son = new Map(); /* gid → son maçları */
    try { const v = JSON.parse(fs.readFileSync(this.f, 'utf8')); if (Array.isArray(v?.L)) { this.L = v.L.filter(x => x && GID.test(x.kime) && GID.test(x.kim) && Object.hasOwn(NEDEN, x.nd)).slice(-EN_COK); this.no = Math.max(1, v.no | 0, ...this.L.map(x => (x.no | 0) + 1)); } } catch (e) { if (e.code !== 'ENOENT') { console.error('bildirim.json okunamadı, kopyası saklandı', e.message); try { fs.copyFileSync(this.f, this.f + '.bozuk'); } catch {} } } }
  yaz() { const t = this.f + '.tmp'; fs.writeFileSync(t, JSON.stringify({ no: this.no, L: this.L }), { mode: 0o600 }); fs.renameSync(t, this.f); }

  // ---- kim hangi maçtaydı: maç yöneticisi bir oyuncunun durumunu değiştirdikçe çağrılır
  gorundu(g, s = this.C.mac(g)) { const n = Date.now(); if (!s) { for (const id of this.son.get(g) || []) { const m = this.M.get(id); if (m) m.son = n; } return; }
    let m = this.M.get(s.id); if (!m) { this.temizle(n); this.M.set(s.id, m = { u: new Set(), hr: s.hr, mod: s.mod, son: n }); } m.son = n; if (m.u.has(g)) return; m.u.add(g); const L = (this.son.get(g) || []).filter(i => i !== s.id && this.M.has(i)); L.push(s.id); this.son.set(g, L.slice(-3)); }
  temizle(n) { const canli = new Set(this.C.uyeler().map(([, s]) => s.id)); for (const [id, m] of this.M) if (!canli.has(id) && (n - m.son > SAKLA || this.M.size > MAC_EN)) { this.M.delete(id); for (const g of m.u) { const L = (this.son.get(g) || []).filter(i => i !== id); if (L.length) this.son.set(g, L); else this.son.delete(g); } } }
  // ikisinin birlikte bulunduğu en yeni maç
  ortak(a, b) { for (const [g, s] of this.C.uyeler()) if (g === a || g === b) this.gorundu(g, s); const n = Date.now(), L = this.son.get(a) || []; for (let i = L.length - 1; i >= 0; i--) { const m = this.M.get(L[i]); if (m?.u.has(b) && n - m.son < SAKLA) return { id: L[i], hr: m.hr, mod: m.mod }; } return null; }

  bakar(g) { return this.C.SOS.yonetici(g) || this.C.SOS.yetkili(g); }
  kisi(g) { const { H, SOS, acik, mac } = this.C, a = H.gid.get(g), p = a?.prof || {}, s = mac(g), b = a && H.banBak(a); return { gid: g, ad: a?.ad || '', n: p.name || a?.ad || 'Silinmiş hesap', lv: p.level || 1, kd: KDM.rutbe(a?.prof), cr: KDM.cerGor(a?.prof), ul: a?.ulke || '', on: acik.has(g) ? s ? 2 : 1 : 0, mc: s ? { hr: s.hr, mod: s.mod, faz: s.faz } : null, yon: SOS.yonetici(g) ? 1 : 0, ban: b ? { bit: b.bit, neden: b.neden } : null }; }
  acikSay() { return new Set(this.L.filter(x => !x.d).map(x => x.kime)).size; }
  // açık bildirimler kişi kişi toplanır: en yeni bildirilen en üstte
  // yetkili kendisi hakkındaki bildirimleri göremez (kimin yazdığını öğrenmesin)
  liste(c) { const P = new Map(), T = new Map(), gizli = this.C.SOS.yonetici(c.gid) ? '' : c.gid; for (const x of this.L) { if (x.kime === gizli) continue; T.set(x.kime, (T.get(x.kime) || 0) + 1); if (x.d) continue; let k = P.get(x.kime); if (!k) P.set(x.kime, k = []); k.push(x); }
    return [...P].map(([g, L]) => { const nd = {}; for (const x of L) nd[x.nd] = (nd[x.nd] || 0) + 1; return { ...this.kisi(g), say: L.length, top: T.get(g), nd, t: L.at(-1).t, L: L.slice(-8).reverse().map(x => ({ no: x.no, t: x.t, kim: x.kim, kimAd: x.kimAd, ad: x.ad, nd: x.nd, not: x.not, hr: x.hr, mod: x.mod })) }; }).sort((a, b) => b.t - a.t).slice(0, 100); }
  banlilar() { const { H } = this.C, L = []; for (const a of H.gid.values()) { const b = a.ban && H.banBak(a); if (b) L.push({ gid: a.gid, ad: a.ad, n: a.prof?.name || a.ad, neden: b.neden, bit: b.bit, t: b.t, kim: H.gid.get(b.kim)?.ad || '' }); } return L.sort((a, b) => b.t - a.t).slice(0, 200); }
  yetkililer() { const { H, SOS } = this.C; return SOS.yetkililer().map(g => ({ gid: g, n: H.gid.get(g)?.prof?.name || H.gid.get(g)?.ad || '?', on: this.C.acik.has(g) ? 1 : 0 })); }
  cevap(c) { return { s: Date.now(), L: this.liste(c), B: this.banlilar(), yon: this.C.SOS.yonetici(c.gid) ? 1 : 0, ...(this.C.SOS.yonetici(c.gid) ? { Y: this.yetkililer() } : {}) }; }

  gonder(c, m, ack) { const { H, acik, send, gunluk } = this.C, hata = (k, t) => ack(false, k, t), g = m.gid; if (typeof g !== 'string' || !GID.test(g) || !H.gid.has(g)) return hata('yok', 'Oyuncu bulunamadı'); if (g === c.gid) return hata('kendin', 'Kendini bildiremezsin'); if (typeof m.nd !== 'string' || !Object.hasOwn(NEDEN, m.nd)) return hata('neden', 'Bir neden seç');
    if (H.dolu('blD' + c.gid, DK, 60000)) return hata('hiz', 'Az önce bildirim gönderdin, bir dakika bekle'); if (H.dolu('blS' + c.gid, SAAT, 3600000)) return hata('hiz', 'Çok fazla bildirim gönderdin, daha sonra dene'); H.art('blD' + c.gid, 60000);
    const o = this.ortak(c.gid, g); if (!o) return hata('mac', 'Yalnız aynı maçta oynadığın oyuncuyu bildirebilirsin'); if (this.L.some(x => x.kim === c.gid && x.kime === g && x.mac === o.id)) return hata('ayni', 'Bu oyuncuyu bu maçta zaten bildirdin'); H.art('blS' + c.gid, 3600000);
    const a = H.gid.get(g), x = { no: this.no++, t: Date.now(), kim: c.gid, kimAd: c.kisi?.n || c.hesap?.ad || '', kime: g, ad: a.prof?.name || a.ad, nd: m.nd, not: notTemiz(m.not), mac: o.id, hr: o.hr, mod: o.mod, d: 0 }; this.L.push(x);
    while (this.L.length > EN_COK) { const i = this.L.findIndex(y => y.d); this.L.splice(i < 0 ? 0 : i, 1); } // yer açmak için önce kapatılmış bildirimler silinir
    try { this.yaz(); } catch (e) { this.L.pop(); console.error('bildirim.json yazılamadı', e.message); return hata('yazma', 'Bildirim kaydedilemedi, tekrar dene'); } gunluk?.(`BİLDİRİM ${x.kimAd} (${x.kim}) → ${x.ad} (${g}): ${NEDEN[x.nd]}`);
    const s = this.acikSay(); for (const [q, k] of acik) if (q !== g && this.bakar(q)) send(k, { t: 'yon', k: 'bildirim', n: x.ad, nd: x.nd, s }); return ack(true); }

  mesaj(c, m, ack) { const { H, SOS } = this.C, hata = (k, t) => ack(false, k, t), yetkisiz = () => hata('yetki', 'Bu işlem için yetkin yok'); if (H.dolu('bil' + c.gid, 60, 60000)) return hata('hiz', 'Çok hızlı, biraz bekle'); H.art('bil' + c.gid, 60000);
    switch (m.is) {
      case 'gonder': return this.gonder(c, m, ack);
      case 'liste': return this.bakar(c.gid) ? ack(true, null, null, this.cevap(c)) : yetkisiz();
      case 'kapat': { if (!SOS.yonetici(c.gid)) return yetkisiz(); const g = m.gid, A = this.L.filter(x => x.kime === g && !x.d && !(x.no > (Number.isInteger(m.en) ? m.en : Infinity))); if (!A.length) return hata('yok', 'Açık bildirim bulunamadı'); const t = Date.now(); for (const x of A) { x.d = 1; x.dk = c.gid; x.dt = t; } // en: ekranda görülen son bildirim; sonradan gelen açık kalır
        try { this.yaz(); } catch (e) { for (const x of A) { x.d = 0; delete x.dk; delete x.dt; } console.error('bildirim.json yazılamadı', e.message); return hata('yazma', 'Kaydedilemedi, tekrar dene'); } const a = H.gid.get(g); if (a) this.C.kaydet(c, a, 'bildirim kapatıldı', { adet: A.length }); return ack(true, null, null, this.cevap(c)); }
    } return hata('is', 'Bilinmeyen istek'); }
}
module.exports = { Bildir, NEDEN };
