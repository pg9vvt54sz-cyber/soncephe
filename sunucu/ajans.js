// SON CEPHE – klanlar: kurma, arama, katılma isteği, davet, yetkiler, sohbet, istatistik, seviye ve sıralama.
// Bütün yetkiler HER istekte burada denetlenir; telefondaki düğmeler yalnız görünümdür. Puan yalnız maç sunucusunun yazdığı sonuçtan gelir.
// Roller: 2 sahip (tek kişi), 1 yönetici, 0 üye. Bir oyuncu aynı anda tek klanda olur. Veri: veri/ajans.json
'use strict';
const fs = require('fs'), path = require('path'), crypto = require('crypto'), KDM = require('./kademe.js');
const GID = /^\d{9}$/, NO = /^\d{6}$/, AD = /^[\p{L}\p{N}](?:[\p{L}\p{N} ._-]{1,18})[\p{L}\p{N}.]$/u, ETIKET = /^[A-ZÇĞİÖŞÜ0-9]{2,5}$/;
const TEMIZ = /[\u0000-\u001f\u007f-\u009f\u00ad\u200b-\u200f\u202a-\u202e\u2060-\u2069\ufeff]/g;
const SOHBET = 100, KAYIT = 40, ISTEK_AJANS = 60, ISTEK_KISI = 5, DAVET_KISI = 20, YONETICI = 5, SIMGE = 16, RENK = 12, GUN = 86400000, DAVET_OMUR = 14 * GUN, UST_SEVIYE = 20, TUR = ['acik', 'onay', 'kapali'];
const duz = (v, n) => [...String(v ?? '').normalize('NFC').replace(TEMIZ, ' ').replace(/\s+/g, ' ').trim()].slice(0, n).join('');
const kucuk = s => s.toLocaleLowerCase('tr'), esik = l => 1000 * l * (l - 1); // l. seviyeye başlamak için gereken toplam puan
const seviye = xp => { let l = 1; while (l < UST_SEVIYE && xp >= esik(l + 1)) l++; return l; }, sinir = a => 30 + seviye(a.xp) - 1; // üye sınırı: 30 → 49
const hafta = (t = Date.now()) => Math.floor((t + 3 * 3600000 - 4 * GUN) / (7 * GUN)); // Türkiye saatiyle pazartesi başlar
const tamsayi = (v, n) => Number.isInteger(v) && v >= 0 && v < n;

const TRGUN = t => Math.floor((t + 10800000) / 86400000); // Türkiye saatiyle (UTC+3) gün numarası: gece 00.00'da değişir
const klanla = m => m.replace(/^Ajans /, 'Klan ').replace(' ajans sahibi', ' klan lideri').replace(' ajanst', ' kland').replace(' ajans', ' klan');
class Ajans {
  // C: H (hesaplar), acik (gid→bağlantı), send, engelli(a, b), takimOda(c): davet edilecek takımın kodu, davetli(c, gid): atılanı affeder, gunluk
  constructor(veri, C) { this.C = C; this.f = path.join(veri, 'ajans.json'); this.A = new Map(); this.uye = new Map(); this.ad = new Map(); this.et = new Map(); this.no = 1; this.zar = null; this.yT = new Map();
    let v = null; try { v = JSON.parse(fs.readFileSync(this.f, 'utf8')); } catch (e) { if (e.code !== 'ENOENT') { console.error('ajans.json okunamadı', e.message); try { fs.copyFileSync(this.f, `${this.f}.bozuk-${Date.now()}`); } catch {} } }
    if (v) { this.no = v.no || 1; for (const a of v.A || []) if (NO.test(a?.id) && a.uye && a.ad && a.et) { this.onar(a); if (a.uye[a.sahip]) this.dizin(a); } } }
  onar(a) { a.ist ||= {}; a.dav ||= {}; a.msj ||= []; a.kay ||= []; for (const k of a.kay) if (typeof k?.m === 'string') k.m = klanla(k.m); /* 49 öncesi kayıtlarda eski ad yazıyordu */ a.xp = Math.max(0, +a.xp || 0); for (const g in a.uye) if (this.uye.has(g)) delete a.uye[g]; if (!a.uye[a.sahip]) { const s = this.varis(a); if (s) { a.sahip = s; a.uye[s].r = 2; } } }
  dizin(a) { this.A.set(a.id, a); this.ad.set(kucuk(a.ad), a); this.et.set(a.et, a); for (const g in a.uye) this.uye.set(g, a); }
  yaz(hemen) { const is = () => { this.zar = null; const s = JSON.stringify({ no: this.no, A: [...this.A.values()] }), t = this.f + '.tmp'; if (hemen) { fs.writeFileSync(t, s, { mode: 0o600 }); fs.renameSync(t, this.f); } else fs.writeFile(t, s, { mode: 0o600 }, e => { if (e) return console.error('klan yazılamadı', e.message); fs.rename(t, this.f, () => {}); }); };
    if (hemen) { if (this.zar) { clearTimeout(this.zar); is(); } return; } this.zar ||= setTimeout(is, 2000); }
  kisiAd(g) { const h = this.C.H.gid.get(g); return h?.prof?.name || h?.ad || 'Oyuncu'; }
  etiket(g) { return this.uye.get(g)?.et || ''; }
  // sahip giderse: en eski yönetici, yoksa en eski üye
  varis(a, haric) { return Object.keys(a.uye).filter(g => g !== haric).sort((x, y) => a.uye[y].r - a.uye[x].r || a.uye[x].t - a.uye[y].t)[0]; }
  olay(a, m) { a.kay.unshift({ t: Date.now(), m }); a.kay.length = Math.min(a.kay.length, KAYIT); }

  // ---- görünümler
  ozet(a, g) { const h = hafta(); return { id: a.id, ad: a.ad, et: a.et, lg: a.lg, ac: a.ac, tur: a.tur, sv: seviye(a.xp), xp: a.xp, hp: a.hf?.k === h ? a.hf.p : 0, n: Object.keys(a.uye).length, en: sinir(a), sahip: this.kisiAd(a.sahip), ist: g && a.ist[g] ? 1 : 0, dav: g && a.dav[g] ? 1 : 0 }; }
  uyeler(a) { const { H, acik } = this.C, h = hafta(); return Object.entries(a.uye).map(([g, u]) => { const p = H.gid.get(g)?.prof, o = acik.get(g); return { g, n: this.kisiAd(g), r: u.r, t: u.t, on: o ? (o.mac ? 2 : 1) : 0, lv: p?.level || 1, kd: KDM.rutbe(p), cr: KDM.cerGor(p), ul: H.gid.get(g)?.ulke || '', xp: u.xp || 0, hp: u.hk === h ? u.hp || 0 : 0, mac: u.mac || 0, kl: u.kl || 0, gal: u.gal || 0, son: o ? 0 : H.gid.get(g)?.t || 0 }; }).sort((x, y) => (y.on > 0) - (x.on > 0) || y.r - x.r || y.xp - x.xp); }
  gunSil(a) { const n = TRGUN(Date.now()), L = a.msj.filter(m => TRGUN(m.t) === n); if (L.length === a.msj.length) return false; a.msj = L; return true; } // klan sohbeti her gece 00.00'da (Türkiye) sıfırlanır
  gece() { let d = 0; for (const a of this.A.values()) if (this.gunSil(a)) { d++; this.degisti(a); } if (d) this.yaz(); return d; }
  tam(a, g) { this.gunSil(a); const u = a.uye[g], U = this.uyeler(a), s = seviye(a.xp), T = k => U.reduce((t, q) => t + q[k], 0); return { ...this.ozet(a), ben: u.r, dy: a.dy || '', t: a.t, uye: U, alt: esik(s), ust: s < UST_SEVIYE ? esik(s + 1) : 0, sira: this.sirasi(a), top: { mac: a.mac || 0, kl: a.kl || 0, gal: a.gal || 0, on: T('on') ? U.filter(q => q.on).length : 0 }, kay: a.kay.slice(0, 20), msj: a.msj, ok: u.ok || 0,
    ...(u.r > 0 ? { istek: Object.entries(a.ist).map(([k, t]) => { const h = this.C.H.gid.get(k), p = h?.prof; return { g: k, n: this.kisiAd(k), t, lv: p?.level || 1, kd: KDM.rutbe(p), cr: KDM.cerGor(p), ul: h?.ulke || '', mac: p?.matches || 0, kl: p?.kills || 0 }; }).sort((x, y) => x.t - y.t), davet: Object.entries(a.dav).map(([k, d]) => ({ g: k, n: this.kisiAd(k), t: d.t })) } : {}) }; }
  davetler(g) { const L = []; for (const a of this.A.values()) { const d = a.dav[g]; if (d && !this.C.engelli(g, d.k)) L.push({ ...this.ozet(a, g), kim: this.kisiAd(d.k) }); } return L.slice(0, DAVET_KISI); }
  durum(g) { const a = this.uye.get(g); return a ? { a: this.tam(a, g) } : { a: null, dav: this.davetler(g), ist: [...this.A.values()].filter(q => q.ist[g]).map(q => this.ozet(q, g)) }; }
  liste(tur) { const h = hafta(), P = a => tur === 'hafta' ? (a.hf?.k === h ? a.hf.p : 0) : a.xp; return [...this.A.values()].sort((x, y) => P(y) - P(x) || x.t - y.t); }
  sirasi(a) { let n = 1; for (const q of this.A.values()) if (q !== a && (q.xp > a.xp || q.xp === a.xp && q.t < a.t)) n++; return n; }

  // ---- bildirimler: yalnız klan ekranını bilen istemciler (aj isteği gönderenler) alır
  haber(g, o) { const c = this.C.acik.get(g); if (c?.ajV) this.C.send(c, { t: 'aj', ...o }); }
  // lobide ismin altındaki klan satırı: ad, yetki, logo
  kart(g) { const a = this.uye.get(g); return a ? { a: a.ad, r: a.uye[g].r, l: [a.lg?.s | 0, a.lg?.r | 0, a.lg?.z | 0] } : null; }
  degisti(a) { if (this.yT.has(a.id)) return; this.yT.set(a.id, setTimeout(() => { this.yT.delete(a.id); for (const g in a.uye) { this.haber(g, { k: 'degis' }); this.C.kartDegis?.(g); } }, 250)); }
  kaydet(a, m) { if (m) this.olay(a, m); this.yaz(); this.degisti(a); }
  // giriş/çıkış, maça girme: üyelerin çevrim içi listesi yenilensin
  gorundu(g) { const a = this.uye.get(g); if (a) this.degisti(a); }

  // ---- üyelik
  ekle(a, g) { a.uye[g] = { r: 0, t: Date.now(), ok: a.msj.at(-1)?.i || 0 }; this.uye.set(g, a); for (const q of this.A.values()) { if (q.ist[g]) { delete q.ist[g]; if (q !== a) this.degisti(q); } delete q.dav[g]; } this.kaydet(a, `${this.kisiAd(g)} klana katıldı`); }
  cikart(a, g) { delete a.uye[g]; this.uye.delete(g); this.C.kartDegis?.(g); }
  dagit(a) { this.A.delete(a.id); this.ad.delete(kucuk(a.ad)); this.et.delete(a.et); for (const g in a.uye) { this.uye.delete(g); this.haber(g, { k: 'bitti', ad: a.ad }); this.C.kartDegis?.(g); } for (const g of [...Object.keys(a.ist), ...Object.keys(a.dav)]) this.haber(g, { k: 'degis' }); clearTimeout(this.yT.get(a.id)); this.yT.delete(a.id); this.C.gunluk?.(`KLAN dağıtıldı: ${a.ad} (${a.id})`); this.yaz(); }
  yer(a) { return Object.keys(a.uye).length < sinir(a); }

  // maç sonucu (yalnız maç sunucusundan): üyenin kazandığı XP klana da yazılır
  mac(g, s) { const a = this.uye.get(g); if (!a) return; const u = a.uye[g], h = hafta(), x = Math.max(0, Math.min(5000, Math.round(+s.xp || 0))), k = Math.max(0, +s.kills | 0), once = seviye(a.xp);
    a.xp += x; if (a.hf?.k !== h) a.hf = { k: h, p: 0 }; a.hf.p += x; a.mac = (a.mac || 0) + 1; a.kl = (a.kl || 0) + k; if (s.won) a.gal = (a.gal || 0) + 1; if (u.hk !== h) { u.hk = h; u.hp = 0; } u.hp += x; u.xp = (u.xp || 0) + x; u.mac = (u.mac || 0) + 1; u.kl = (u.kl || 0) + k; if (s.won) u.gal = (u.gal || 0) + 1; const y = seviye(a.xp); this.kaydet(a, y > once ? `Klan ${y}. seviyeye ulaştı` : null); }

  bicim(m, a) { const h = (k, t) => ({ h: [k, t] }), o = {};
    if (!a || m.ad !== undefined) { o.ad = duz(m.ad, 20); if (!AD.test(o.ad)) return h('ad', 'Klan adı 3-20 karakter olmalı: harf, rakam, boşluk, nokta, tire'); const v = this.ad.get(kucuk(o.ad)); if (v && v !== a) return h('ad', 'Bu klan adı alınmış'); }
    if (!a || m.et !== undefined) { o.et = duz(m.et, 5).toLocaleUpperCase('tr'); if (!ETIKET.test(o.et)) return h('et', 'Etiket 2-5 harf ya da rakam olmalı'); const v = this.et.get(o.et); if (v && v !== a) return h('et', 'Bu etiket alınmış'); }
    if (!a || m.ac !== undefined) o.ac = duz(m.ac, 140); if (a && m.dy !== undefined) o.dy = duz(m.dy, 200);
    if (!a || m.tur !== undefined) { if (!TUR.includes(m.tur)) return h('tur', 'Katılma biçimi geçersiz'); o.tur = m.tur; }
    if (!a || m.lg !== undefined) { const L = m.lg; if (!L || !tamsayi(L.s, SIMGE) || !tamsayi(L.r, RENK) || !tamsayi(L.z, RENK)) return h('lg', 'Logo geçersiz'); o.lg = { s: L.s, r: L.r, z: L.z }; } return o; }

  // istemciden gelen istek; ack(ok, kod, mesaj, veri)
  mesaj(c, m, ack) { const { H, acik, send, engelli } = this.C, g = c.gid, hata = (k, t) => ack(false, k, t), tamam = v => ack(true, null, null, v ?? this.durum(g)); c.ajV = 1;
    if (H.dolu('aj' + g, 60, 20000)) return hata('hiz', 'Çok hızlı, biraz bekle'); H.art('aj' + g, 20000);
    const a = this.uye.get(g), r = a ? a.uye[g].r : -1, hedef = typeof m.gid === 'string' && GID.test(m.gid) && H.gid.has(m.gid) ? m.gid : null, b = typeof m.id_ === 'string' && NO.test(m.id_) ? this.A.get(m.id_) : null;
    const uyeli = () => a ? null : hata('uye', 'Bir klanda değilsin'), yetki = n => a && r >= n ? null : hata('yetki', a ? 'Bu işlem için yetkin yok' : 'Bir klanda değilsin');
    switch (m.is) {
      case 'al': return tamam();
      case 'kur': { if (a) return hata('var', 'Zaten bir klandasın'); if (H.dolu('ajk' + g, 3, GUN)) return hata('sinir', 'Bugün en çok 3 klan kurabilirsin'); const o = this.bicim(m); if (o.h) return hata(...o.h); H.art('ajk' + g, GUN);
        let id; do id = String(100000 + crypto.randomInt(900000)); while (this.A.has(id)); const y = { id, ...o, dy: '', t: Date.now(), sahip: g, xp: 0, uye: {}, ist: {}, dav: {}, msj: [], kay: [] }; this.dizin(y); this.ekle(y, g); y.uye[g].r = 2; y.kay = []; this.olay(y, `${this.kisiAd(g)} klanı kurdu`); this.C.gunluk?.(`KLAN kuruldu: ${y.ad} (${id}) · ${H.gid.get(g).ad}`); return tamam(); }
      case 'ara': { const q = duz(m.q, 20), k = kucuk(q); let L; if (NO.test(q)) L = [this.A.get(q)].filter(Boolean); else if (q) L = [...this.A.values()].filter(x => kucuk(x.ad).includes(k) || kucuk(x.et) === k).sort((x, y) => kucuk(y.ad).startsWith(k) - kucuk(x.ad).startsWith(k) || y.xp - x.xp); else L = this.liste('hafta').filter(x => x.tur !== 'kapali' && this.yer(x)); return ack(true, null, null, { L: L.slice(0, 30).map(x => this.ozet(x, g)) }); }
      case 'bak': { if (!b) return hata('yok', 'Klan bulunamadı'); return ack(true, null, null, { b: { ...this.ozet(b, g), sira: this.sirasi(b), top: { mac: b.mac || 0, kl: b.kl || 0, gal: b.gal || 0 }, uye: this.uyeler(b).map(({ g, n, r, lv, kd, cr, xp }) => ({ g, n, r, lv, kd, cr, xp })) } }); }
      case 'sira': { const t = m.tur === 'hafta' ? 'hafta' : 'toplam', L = this.liste(t), i = a ? L.indexOf(a) : -1; return ack(true, null, null, { L: L.slice(0, 50).map(x => this.ozet(x, g)), ben: i + 1 }); }
      // ---- katılma
      case 'katil': { if (a) return hata('var', 'Zaten bir klandasın. Önce ayrılmalısın.'); if (!b) return hata('yok', 'Klan bulunamadı'); if (!this.yer(b)) return hata('dolu', 'Bu klan dolu'); const dv = b.dav[g]; if (!dv && b.tur === 'kapali') return hata('kapali', 'Bu klana yalnız davetle girilir'); if (b.yas?.[g] > Date.now()) return hata('bekle', 'Bu klandan yeni çıkarıldın. 24 saat sonra tekrar dene.');
        if (dv || b.tur === 'acik') { this.ekle(b, g); return tamam(); } if (b.ist[g]) return hata('var', 'İsteğin zaten bekliyor'); let n = 0; for (const q of this.A.values()) if (q.ist[g]) n++; if (n >= ISTEK_KISI) return hata('sinir', `En çok ${ISTEK_KISI} klana istek gönderebilirsin`); if (Object.keys(b.ist).length >= ISTEK_AJANS) return hata('sinir', 'Bu klanın istek listesi dolu'); b.ist[g] = Date.now(); this.kaydet(b); for (const k in b.uye) if (b.uye[k].r > 0) this.haber(k, { k: 'istek', n: this.kisiAd(g) }); return tamam(); }
      case 'geri': { if (!b?.ist[g]) return hata('yok', 'Bekleyen isteğin yok'); delete b.ist[g]; this.kaydet(b); return tamam(); }
      case 'davetret': { if (!b?.dav[g]) return hata('yok', 'Davet bulunamadı'); delete b.dav[g]; this.kaydet(b); return tamam(); }
      case 'kabul': { if (yetki(1) !== null) return; const k = hedef; if (!k || !a.ist[k]) return hata('yok', 'İstek artık yok'); if (this.uye.has(k)) { delete a.ist[k]; this.kaydet(a); return hata('var', 'Oyuncu başka bir klana katılmış'); } if (!this.yer(a)) return hata('dolu', 'Klan dolu. Seviye arttıkça yer açılır.'); this.ekle(a, k); this.haber(k, { k: 'girdin', ad: a.ad }); return tamam(); }
      case 'ret': { if (yetki(1) !== null) return; if (!hedef || !a.ist[hedef]) return hata('yok', 'İstek artık yok'); delete a.ist[hedef]; this.kaydet(a); this.haber(hedef, { k: 'degis' }); return tamam(); }
      case 'davet': { if (yetki(1) !== null) return; const k = hedef || (() => { const q = H.ara(m.q); return q?.gid; })(); if (!k || k === g || engelli(g, k)) return hata('yok', 'Oyuncu bulunamadı'); const v = this.uye.get(k); if (v) return hata('var', v === a ? 'Oyuncu zaten klanında' : 'Oyuncu başka bir klanda'); if (!this.yer(a)) return hata('dolu', 'Klan dolu'); if (a.ist[k]) { this.ekle(a, k); this.haber(k, { k: 'girdin', ad: a.ad }); return tamam(); }
        if (H.dolu('ajd' + g, 20, 3600000)) return hata('sinir', 'Bir saatte en çok 20 davet gönderebilirsin'); const t = Date.now(); for (const x in a.dav) if (t - a.dav[x].t > DAVET_OMUR) delete a.dav[x]; if (a.dav[k]) return hata('var', 'Davet zaten bekliyor'); if (Object.keys(a.dav).length >= ISTEK_AJANS) return hata('sinir', 'Bekleyen davet çok fazla'); H.art('ajd' + g, 3600000); a.dav[k] = { k: g, t }; this.kaydet(a); this.haber(k, { k: 'davet', ad: a.ad, n: this.kisiAd(g) }); return tamam(); }
      case 'davetgeri': { if (yetki(1) !== null) return; if (!hedef || !a.dav[hedef]) return hata('yok', 'Davet bulunamadı'); delete a.dav[hedef]; this.kaydet(a); this.haber(hedef, { k: 'degis' }); return tamam(); }
      // ---- ayrılma, çıkarma, yetkiler
      case 'ayril': { if (uyeli() !== null) return; const n = this.kisiAd(g); if (Object.keys(a.uye).length === 1) { this.dagit(a); return tamam(); } if (r === 2) { const s = this.varis(a, g); a.sahip = s; a.uye[s].r = 2; this.olay(a, `${this.kisiAd(s)} yeni klan lideri`); this.haber(s, { k: 'sahip', ad: a.ad }); } this.cikart(a, g); this.kaydet(a, `${n} klandan ayrıldı`); return tamam(); }
      case 'cikar': { if (yetki(1) !== null) return; const u = hedef && Object.hasOwn(a.uye, hedef) ? a.uye[hedef] : null; if (!u || hedef === g) return hata('yok', 'Oyuncu klanında değil'); if (u.r >= r) return hata('yetki', 'Bu üyeyi çıkarma yetkin yok'); const n = this.kisiAd(hedef); this.cikart(a, hedef); const t = Date.now(); a.yas = Object.fromEntries(Object.entries(a.yas || {}).filter(([, x]) => x > t)); a.yas[hedef] = t + GUN; this.kaydet(a, `${n} klandan çıkarıldı (${this.kisiAd(g)})`); this.haber(hedef, { k: 'atildi', ad: a.ad }); return tamam(); }
      case 'rol': { if (yetki(2) !== null) return; const u = hedef && Object.hasOwn(a.uye, hedef) ? a.uye[hedef] : null; if (!u || hedef === g) return hata('yok', 'Oyuncu klanında değil'); if (m.r !== 0 && m.r !== 1) return hata('rol', 'Yetki geçersiz'); if (u.r === m.r) return tamam(); if (m.r === 1 && Object.values(a.uye).filter(x => x.r === 1).length >= YONETICI) return hata('sinir', `En çok ${YONETICI} yönetici olabilir`); u.r = m.r; this.kaydet(a, `${this.kisiAd(hedef)} ${m.r ? 'yönetici oldu' : 'artık yönetici değil'}`); return tamam(); }
      case 'devret': { if (yetki(2) !== null) return; const u = hedef && Object.hasOwn(a.uye, hedef) ? a.uye[hedef] : null; if (!u || hedef === g) return hata('yok', 'Oyuncu klanında değil'); u.r = 2; a.uye[g].r = 1; a.sahip = hedef; const Y = Object.entries(a.uye).filter(([, x]) => x.r === 1); if (Y.length > YONETICI) a.uye[g].r = 0; this.kaydet(a, `${this.kisiAd(hedef)} yeni klan lideri`); this.haber(hedef, { k: 'sahip', ad: a.ad }); return tamam(); }
      case 'sil': { if (yetki(2) !== null) return; if (kucuk(duz(m.ad, 20)) !== kucuk(a.ad)) return hata('ad', 'Onaylamak için klan adını aynen yaz'); this.dagit(a); return tamam(); }
      case 'duzen': { if (yetki(1) !== null) return; if (r < 2 && (m.ad !== undefined || m.et !== undefined)) return hata('yetki', 'Adı ve etiketi yalnız klan lideri değiştirebilir'); const o = this.bicim(m, a); if (o.h) return hata(...o.h); if (o.ad) this.ad.delete(kucuk(a.ad)); if (o.et) this.et.delete(a.et); const dy = o.dy !== undefined && o.dy !== a.dy; Object.assign(a, o); this.ad.set(kucuk(a.ad), a); this.et.set(a.et, a); this.kaydet(a, dy ? `${this.kisiAd(g)} duyuruyu değiştirdi` : `${this.kisiAd(g)} klan bilgilerini değiştirdi`); return tamam(); }
      // ---- sohbet ve takım
      case 'yaz': { if (uyeli() !== null) return; const s = duz(m.m, 160); if (!s) return hata('bos', 'Mesaj boş'); if (H.dolu('ajy' + g, 8, 20000)) return hata('hiz', 'Çok hızlı yazıyorsun, biraz bekle'); H.art('ajy' + g, 20000); const q = { i: this.no++, f: g, n: this.kisiAd(g), m: s, t: Date.now() }; this.gunSil(a); a.msj.push(q); if (a.msj.length > SOHBET) a.msj.shift(); a.uye[g].ok = q.i; for (const k in a.uye) if (k === g || !engelli(k, g)) this.haber(k, { k: 'msj', q }); this.yaz(); return ack(true); }
      case 'okundu': { if (uyeli() !== null) return; const i = Math.min(a.msj.at(-1)?.i || 0, +m.i || 0); if (i > (a.uye[g].ok || 0)) { a.uye[g].ok = i; this.yaz(); } return ack(true); }
      case 'takim': { if (uyeli() !== null) return; if (!hedef || hedef === g || !Object.hasOwn(a.uye, hedef) || engelli(g, hedef)) return hata('yok', 'Oyuncu klanında değil'); const o = acik.get(hedef); if (!o) return hata('yok', 'Oyuncu şu an çevrim içi değil'); if (o.mac) return hata('macta', 'Oyuncu şu an maçta'); const oda = this.C.takimOda(c); if (!oda) return hata('takim', 'Önce takım kurulmalı'); if (H.dolu('dv' + g + hedef, 3, 60000) || H.dolu('dv' + g, 12, 60000)) return hata('hiz', 'Az önce davet gönderdin, biraz bekle'); H.art('dv' + g + hedef, 60000); H.art('dv' + g, 60000); this.C.davetli(c, hedef); send(o, { t: 'yz', k: 'davet', g, n: c.kisi?.n || this.kisiAd(g), sq: oda }); return ack(true); }
    } return hata('is', 'Bilinmeyen istek'); }
}
module.exports = { Ajans, seviye, esik, hafta };
