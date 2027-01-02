// SON CEPHE – profil salonu: beğeni, hediye (popülerlik), itibar, görünürlük ve vitrin.
// Bütün sayılar burada tutulur: hesap.sl alanı yalnız bu dosyada yazılır, telefondan gelen profil (psave) ona dokunamaz.
// a.sl = { bg: beğeni, pop: popülerlik, gel: [{ g, k, t }] son gelen hediyeler, gor: hediyelerin son görüldüğü an, gv: { i, v } görünürlük, vit: { r: [raf], a: [araç] }, gn: { n: gün, b: [bugün beğendiklerim], h: bugün yolladığım hediye }, oy: [[zaman, bildirim no]] onaylanan bildirimler }
'use strict';
const KDM = require('./kademe.js');
const GID = /^\d{9}$/, GUN = t => Math.floor((t + 10800000) / 86400000); // Türkiye saatiyle gün: gece 00.00'da değişir
const HEDIYE = { cicek: 10, kahve: 10, kupa: 10 }, HAK = 3 /* günde ücretsiz hediye */, BEGENI_GUN = 50, SAKLA = 30, RAF = 9, OY_MS = 180 * 86400000, OY_DUS = .4;
const ARAC = new Set(['Uaz', 'UazKabak', 'UazUzay', 'Toros', 'TorosAlev', 'TorosBuz', 'TorosAy', 'TorosGalaksi', 'UstuAcikBuz', 'Hatchback', 'HiperAraba', 'HiperAltin', 'HiperLav', 'HiperNeon', 'UstuAcikGun', 'SporAraba', 'Taksi', 'TaksiKlasik', 'TaksiSpor', 'TaksiLuks', 'Motosiklet', 'MotoSpor', 'MotoKafe', 'MotoKros', 'ZirhliArac', 'TankCol', 'TankKutup', 'TankKizil']); // telefondaki arac.js ile aynı liste
const ALET = new Set([...KDM.GUN, 'Bicak', 'Bomba', 'Sis']), say = v => Number.isFinite(v) && v > 0 ? Math.floor(v) : 0;
const aracGecer = (a, p, oz) => typeof a === 'string' && ARAC.has(a) && !KDM.ARAC[a]?.yok && (!KDM.ARAC[a]?.sn || !!oz || KDM.hak(p, 'a', a));
// raf: '<alet>|<desen>' – desen boşsa standart görünüm. Yalnız sahip olunan geçer
function rafGecer(r, p, oz) { if (typeof r !== 'string' || r.length > 40) return false; const [g, d, x] = r.split('|'); if (x !== undefined || d === undefined || !ALET.has(g)) return false; if (d === '') return true;
  if (d.startsWith(g + '.')) return KDM.ozelGecer(g, d, p, oz); /* kilitli desen (RP, Mağaza) yalnız sahibinde */ if (g === 'Bomba' || g === 'Sis' || !Object.hasOwn(KDM.DESEN, d) || KDM.DESEN[d][1].yok) return false; return !KDM.DESEN[d][1].sn || !!oz || KDM.hak(p, 'd', d); }

class Salon {
  // C: H, acik (gid → bağlantı), send, engelli(a, b), arkadas(a, b), ozelMi(g), ekip(g): yönetici ya da yetkili
  constructor(C) { this.C = C; }
  al(a) { const s = a.sl && typeof a.sl === 'object' ? a.sl : a.sl = {}, n = GUN(Date.now()); s.bg = say(s.bg); s.pop = say(s.pop); if (!Array.isArray(s.gel)) s.gel = []; if (!s.gv || typeof s.gv !== 'object') s.gv = { i: 0, v: 0 }; if (s.gn?.n !== n) s.gn = { n, b: [], h: 0 }; return s; }
  itibar(a) { const t = Date.now(), n = (Array.isArray(a.sl?.oy) ? a.sl.oy : []).filter(o => t - o[0] < OY_MS).length; return { p: Math.max(1, Math.round((5 - n * OY_DUS) * 10) / 10), n }; }
  // yönetici ban verince o oyuncunun açık bildirimleri onaylanmış sayılır (yonet.js › ban); aynı bildirim ikinci kez sayılmaz
  onay(a, L = [], t = Date.now()) { const s = this.al(a), O = s.oy = (Array.isArray(s.oy) ? s.oy : []).filter(o => t - o[0] < OY_MS), var_ = new Set(O.map(o => o[1])), kim = new Set(), N = []; for (const x of L) if (!var_.has(x.no) && !kim.has(x.kim)) { kim.add(x.kim); N.push(x.no); } if (!N.length && !L.length) N.push(0); for (const no of N.slice(0, 5)) O.push([t, no]); while (O.length > 12) O.shift(); this.C.H.kirli.add(a); }
  onayGeri(a, t) { const s = a.sl; if (!Array.isArray(s?.oy)) return; s.oy = s.oy.filter(o => o[0] !== t); this.C.H.kirli.add(a); } // ban kaldırılınca o bandın düşürdüğü itibar geri gelir
  // o'nun k alanını (i: istatistik, v: vitrin) a görebilir mi? Yönetim ekibi, bildirimlere bakabilsin diye her zaman görür
  gorur(o, a, k) { if (o === a) return true; const d = o.sl?.gv?.[k] | 0; return !d || this.C.ekip(a.gid) || d === 1 && this.C.arkadas(o.gid, a.gid); }
  vit(a) { const v = a.sl?.vit, oz = this.C.ozelMi(a.gid); if (!v || typeof v !== 'object') return null; return { r: (Array.isArray(v.r) ? v.r : []).map(x => { const [g, d] = String(x).split('|'); return KDM.ORTAK.has(d) && !rafGecer(x, a.prof, oz) ? g + '|' + KDM.ortakYeni(g) : x; /* ortak desen kalktı: o silahın kendi deseni */ }).filter(x => rafGecer(x, a.prof, oz)).slice(0, RAF), a: (Array.isArray(v.a) ? v.a : []).slice(0, 3).map(x => aracGecer(x, a.prof, oz) ? x : '') }; }
  kim(g) { const o = this.C.H.gid.get(g); return o ? { g, n: o.prof?.name || 'Oyuncu', lv: o.prof?.level || 1, cr: KDM.cerGor(o.prof), ul: o.ulke || '' } : { g: '', n: 'Silinmiş hesap', lv: 1, cr: '', ul: '' }; }
  mesaj(c, m, ack) { const { H, acik, send, engelli } = this.C, a = c.hesap, hata = (k, t) => ack(false, k, t); if (H.dolu('sl' + c.gid, 40, 10000)) return hata('hiz', 'Çok hızlı istek gönderdin, biraz bekle'); H.art('sl' + c.gid, 10000);
    const s = this.al(a), hedef = () => { const o = typeof m.gid === 'string' && GID.test(m.gid) ? H.gid.get(m.gid) : null; return o && !engelli(o.gid, a.gid) ? o : null; };
    switch (m.is) {
      case 'al': { const i = this.itibar(a), gor = say(s.gor); return ack(true, null, null, { bg: s.bg, pop: s.pop, it: i.p, itN: i.n, gel: s.gel.map(x => ({ ...this.kim(x.g), k: x.k, t: x.t, p: HEDIYE[x.k] || 0 })), yeni: s.gel.filter(x => x.t > gor).length, gv: { i: s.gv.i | 0, v: s.gv.v | 0 }, vit: this.vit(a), hak: HAK - s.gn.h }); }
      case 'profil': { const o = hedef(); if (!o) return hata('yok', 'Oyuncu bulunamadı'); const q = o.sl || {}, v = this.gorur(o, a, 'v'); return ack(true, null, null, { bg: say(q.bg), pop: say(q.pop), it: this.itibar(o).p, vit: v ? this.vit(o) : null, vg: v ? 0 : 1, ig: this.gorur(o, a, 'i') ? 0 : 1, bn: s.gn.b.includes(o.gid) ? 1 : 0, hak: HAK - s.gn.h }); }
      case 'begen': { const o = hedef(); if (!o) return hata('yok', 'Oyuncu bulunamadı'); if (o === a) return hata('kendin', 'Kendi profilini beğenemezsin'); if (s.gn.b.includes(o.gid)) return hata('bugun', 'Bu oyuncuyu bugün beğendin, yarın yine beğenebilirsin'); if (s.gn.b.length >= BEGENI_GUN) return hata('sinir', 'Bugünkü beğeni sınırına ulaştın');
        const q = this.al(o); s.gn.b.push(o.gid); q.bg++; H.kirli.add(a); H.kirli.add(o); const k = acik.get(o.gid); if (k) send(k, { t: 'sl', k: 'begeni', n: a.prof?.name || 'Oyuncu', bg: q.bg }); return ack(true, null, null, { bg: q.bg }); }
      case 'hediye': { const o = hedef(); if (!o) return hata('yok', 'Oyuncu bulunamadı'); if (o === a) return hata('kendin', 'Kendine hediye gönderemezsin'); if (typeof m.k !== 'string' || !Object.hasOwn(HEDIYE, m.k)) return hata('tur', 'Geçersiz hediye'); if (s.gn.h >= HAK) return hata('hak', 'Bugünkü ücretsiz hediyelerin bitti, gece yarısı yenilenir');
        const q = this.al(o), t = Date.now(); s.gn.h++; q.pop += HEDIYE[m.k]; q.gel.unshift({ g: a.gid, k: m.k, t }); if (q.gel.length > SAKLA) q.gel.length = SAKLA; H.kirli.add(a); H.kirli.add(o); const k = acik.get(o.gid); if (k) send(k, { t: 'sl', k: 'hediye', n: a.prof?.name || 'Oyuncu', h: m.k, pop: q.pop }); return ack(true, null, null, { pop: q.pop, hak: HAK - s.gn.h }); }
      case 'gordum': { s.gor = Date.now(); H.kirli.add(a); return ack(true); }
      case 'gorunur': { const d = v => v === 0 || v === 1 || v === 2; if (!d(m.i) || !d(m.v)) return hata('deger', 'Geçersiz seçim'); s.gv = { i: m.i, v: m.v }; H.kirli.add(a); return ack(true, null, null, { gv: s.gv }); }
      case 'vitrin': { const oz = this.C.ozelMi(a.gid), R = m.r, A = m.a; if (!Array.isArray(R) || R.length > RAF || !Array.isArray(A) || A.length > 3) return hata('deger', 'Geçersiz vitrin'); if (R.some(r => !rafGecer(r, a.prof, oz))) return hata('kilitli', 'Vitrine yalnız sahip olduğun eşyaları koyabilirsin'); if (A.some(x => x !== '' && !aracGecer(x, a.prof, oz))) return hata('kilitli', 'Yalnız sahip olduğun araçları sergileyebilirsin'); const T = A.filter(Boolean); if (new Set(R).size !== R.length || new Set(T).size !== T.length) return hata('ayni', 'Aynı eşya iki kez seçilemez');
        s.vit = { r: [...R], a: [...A] }; H.kirli.add(a); return ack(true, null, null, { vit: this.vit(a) }); }
    } return hata('is', 'Bilinmeyen istek'); }
}
module.exports = { Salon, HEDIYE, HAK, ARAC, rafGecer, aracGecer };
