// SON CEPHE – lobi yazışması (Global ve arkadaşa özel), engelleme, son oynananlar ve takım liderliğinin devri.
// Bütün denetimler burada: özel mesaj yalnız karşılıklı arkadaşlara gider, engellenen kişi ne mesaj ne davet ne istek ulaştırabilir.
'use strict';
const fs = require('fs'), path = require('path');
const GID = /^\d{9}$/, UZUN = 160, GENEL = 60, OZEL = 60, SON = 10, KISI_OZEL = 80;
const TEMIZ = /[\u0000-\u001f\u007f-\u009f\u200b-\u200c\u200e-\u200f\u202a-\u202e\u2066-\u2069\ufeff]/g; // u200d (emoji birleştirici) kalır
const metin = v => { const s = String(v ?? '').replace(TEMIZ, ' ').replace(/\s+/g, ' ').trim(); return [...s].slice(0, UZUN).join(''); };
const GUN = t => Math.floor((t + 10800000) / 86400000); // Türkiye saatiyle (UTC+3) gün numarası: gece 00.00'da değişir
const cift = (a, b) => a < b ? a + '_' + b : b + '_' + a;

const KDM = require('./kademe.js');
// liderin yeniden davet ettiği kişi, atıldığı takıma geri dönebilir
const r_atilan = (r, g, d) => { if (r && r.lider === g) r.atilan?.delete(d); };
class Sosyal {
  // C: H (hesaplar), acik (gid→bağlantı), send, arkadas(a,b), yeniden(gid)
  constructor(veri, C) { this.C = C; this.f = path.join(veri, 'sosyal.json'); this.yf = path.join(veri, 'yetki.json'); this.gm = []; this.dm = new Map(); this.k = new Map(); this.no = 1; this.zar = null; this.gor = new Set(); this.gorT = 0; this.metn = new WeakMap(); this.kisiDm = new Map(); this.yolda = false;
    let v = null; try { v = JSON.parse(fs.readFileSync(this.f, 'utf8')); } catch (e) { if (e.code !== 'ENOENT') { console.error('sosyal.json okunamadı', e.message); try { fs.copyFileSync(this.f, this.f + '.bozuk'); } catch {} } }
    if (v) { this.no = v.no || 1; this.gm = Array.isArray(v.gm) ? v.gm.slice(-GENEL) : []; for (const k in v.dm || {}) { this.dm.set(k, v.dm[k]); this.dizin(k, 1); } for (const g in v.k || {}) this.k.set(g, v.k[g]); } }
  kisi(g) { let k = this.k.get(g); if (!k) this.k.set(g, k = { eng: [], son: [], ok: {} }); return k; }
  // kimin hangi özel yazışmaları var: liste isteğinde bütün yazışmalar taranmaz
  dizin(k, ekle) { for (const g of k.split('_')) { let s = this.kisiDm.get(g); if (ekle) { if (!s) this.kisiDm.set(g, s = new Set()); s.add(k); } else if (s) { s.delete(k); if (!s.size) this.kisiDm.delete(g); } } }
  // kayıt metni parça parça hazırlanır: yalnız değişen yazışma/kişi yeniden yazıya dökülür (kayıt büyüdükçe ana işlem takılmasın). degisti(o): önbelleği siler
  degisti(o) { this.metn.delete(o); return o; }
  dok(M) { const p = []; for (const [k, o] of M) { let s = this.metn.get(o); if (s === undefined) this.metn.set(o, s = JSON.stringify(o)); p.push(JSON.stringify(k) + ':' + s); } return '{' + p.join(',') + '}'; }
  yaz(hemen) { const is = () => { this.zar = null; const s = `{"no":${this.no},"gm":${JSON.stringify(this.gm)},"dm":${this.dok(this.dm)},"k":${this.dok(this.k)}}`, t = this.f + (hemen ? '.simdi' : '.tmp'); if (hemen) { fs.writeFileSync(t, s, { mode: 0o600 }); fs.renameSync(t, this.f); } else { this.yolda = true; fs.writeFile(t, s, { mode: 0o600 }, e => { if (e) { this.yolda = false; console.error('sosyal.json yazılamadı', e.message); } else fs.rename(t, this.f, () => { this.yolda = false; }); }); } }; if (hemen) { if (this.zar || this.yolda) { clearTimeout(this.zar); is(); } return; } this.zar ||= setTimeout(is, 4000); }
  engelli(a, b) { return !!this.k.get(a)?.eng.includes(b) || !!this.k.get(b)?.eng.includes(a); } // iki yönden biri yeter
  ad(g) { const a = this.C.H.gid.get(g); return a?.prof?.name || a?.ad || 'Oyuncu'; }

  // ---- görme yetkisi: yalnız sunucudaki yetki.json (node yetki.js ver <kullanıcı adı>)
  yetkiOku() { const n = Date.now(); if (n - this.gorT > 1000) { this.gorT = n; let y = {}; try { y = JSON.parse(fs.readFileSync(this.yf, 'utf8')) || {}; } catch {} const k = a => new Set((Array.isArray(a) ? a : []).filter(x => GID.test(x))); this.gor = k(y.gor); this.oz = k(y.ozel); this.yon = k(y.yonetici); } }
  gorur(g) { this.yetkiOku(); return this.gor.has(g); }
  yonetici(g) { this.yetkiOku(); return !!this.yon?.has(g); } // ban ve eşya gönderme (yonet.js)
  ozelVer(g) { try { let v = {}; try { v = JSON.parse(fs.readFileSync(this.yf, 'utf8')) || {}; } catch (e) { if (e.code !== 'ENOENT') throw e; } if (!Array.isArray(v.ozel)) { v.ozel = []; v.ozelIlk ||= []; } if (!v.ozel.includes(g)) v.ozel.push(g); const t = this.yf + '.tmp'; fs.writeFileSync(t, JSON.stringify(v), { mode: 0o640 }); fs.renameSync(t, this.yf); this.gorT = 0; return true; } catch (e) { console.error('yetki.json yazılamadı', e.message); return false; } }
  ozelMi(g) { this.yetkiOku(); return !!this.oz?.has(g); } // özel araç, silah ve sandık desenleri açık olan hesaplar

  // ---- maç başlayınca gerçek oyuncular birbirinin "son oynananlar" listesine girer
  oynadi(L, mod) { const t = Date.now(); for (const [g, tk] of L) { const k = this.degisti(this.kisi(g)), E = L.filter(q => q[0] !== g).sort((a, b) => (b[1] === tk) - (a[1] === tk)).slice(0, 12); if (!E.length) continue; const yeni = new Set(E.map(q => q[0])); k.son = [...E.map(q => ({ g: q[0], t, k: q[1] === tk ? 1 : 0, m: mod })), ...k.son.filter(s => !yeni.has(s.g) && GUN(s.t) === GUN(t))].slice(0, SON); } this.yaz(); }

  gunSil() { const n = GUN(Date.now()); let d = 0; for (const k of this.k.values()) { const L = k.son.filter(s => GUN(s.t) === n); if (L.length !== k.son.length) { k.son = L; this.degisti(k); d++; } } if (d) this.yaz(); for (const c of this.C.acik.values()) if (!c.mac) this.C.send(c, { t: 'yz', k: 'gun' }); return d; }
  ozel(g) { const o = {}, ok = this.kisi(g).ok; for (const k of this.kisiDm.get(g) || []) { const L = this.dm.get(k), [a, b] = k.split('_'), d = a === g ? b : a; if (this.kisi(g).eng.includes(d)) continue; o[d] = { n: this.ad(d), L, yeni: L.filter(m => m.f === d && m.i > (ok[d] || 0)).length }; } return o; }
  liste(g) { const k = this.kisi(g), acik = this.C.acik; return { son: k.son.filter(s => GUN(s.t) === GUN(Date.now()) && !this.engelli(g, s.g) && this.C.H.gid.has(s.g)).map(s => { const o = acik.get(s.g), a = this.C.H.gid.get(s.g); return { ...s, n: this.ad(s.g), lv: a.prof?.level || 1, kd: KDM.rutbe(a.prof), cr: KDM.cerGor(a.prof), on: o ? (o.mac ? 2 : 1) : 0, od: (o && !o.mac && this.C.oda(o)?.size) || 0 }; }).slice(0, SON), eng: k.eng.map(e => ({ g: e, n: this.ad(e) })) }; }

  // istemciden gelen istek; ack(ok, kod, mesaj, veri)
  mesaj(c, m, ack) { const { H, acik, send } = this.C, g = c.gid, k = this.kisi(g), hata = (a, b) => ack(false, a, b);
    if (m.is === 'al' || m.is === 'liste') { if (H.dolu('ya' + g, 20, 10000)) return hata('hiz', 'Çok hızlı istek gönderdin, biraz bekle'); H.art('ya' + g, 10000); }
    switch (m.is) {
      case 'al': return ack(true, null, null, { gm: this.gm.filter(q => !k.eng.includes(q.f)), gmOk: k.ok.global, dm: this.ozel(g), ...this.liste(g) });
      case 'liste': return ack(true, null, null, this.liste(g));
      case 'gonder': { const s = metin(m.m); if (!s) return hata('bos', 'Mesaj boş');
        if (m.kime === 'global') { if (H.dolu('yg' + g, 6, 30000)) return hata('hiz', 'Çok hızlı yazıyorsun, biraz bekle'); const e = this.gm.at(-1); if (e && e.f === g && e.m === s) return hata('ayni', 'Aynı mesajı üst üste gönderemezsin'); H.art('yg' + g, 30000); const q = { i: this.no++, f: g, n: c.kisi?.n || this.ad(g), m: s, t: Date.now() }; this.gm.push(q); if (this.gm.length > GENEL) this.gm.shift(); for (const o of acik.values()) if (!o.mac && !this.k.get(o.gid)?.eng.includes(g)) send(o, { t: 'yz', k: 'msg', kime: 'global', q }); this.yaz(); return ack(true); }
        const d = String(m.kime || ''); if (!GID.test(d) || d === g || !H.gid.has(d)) return hata('yok', 'Oyuncu bulunamadı'); if (this.engelli(g, d) || !this.C.arkadas(g, d)) return hata('arkadas', 'Yalnız arkadaşlarına mesaj gönderebilirsin'); if (H.dolu('yo' + g, 20, 20000)) return hata('hiz', 'Çok hızlı yazıyorsun, biraz bekle'); H.art('yo' + g, 20000);
        const ck = cift(g, d); let L = this.dm.get(ck); if (!L) { this.dm.set(ck, L = []); this.dizin(ck, 1); const B = [...this.kisiDm.get(g)].map(x => [x, this.dm.get(x)]); if (B.length > KISI_OZEL) { B.sort((a, b) => (a[1].at(-1)?.t || 0) - (b[1].at(-1)?.t || 0)); for (const [x, l] of B) if (l.length) { this.dm.delete(x); this.dizin(x, 0); break; } } }
        const q = { i: this.no++, f: g, m: s, t: Date.now() }; this.degisti(L).push(q); if (L.length > OZEL) L.shift(); const hedef = acik.get(d); if (hedef) send(hedef, { t: 'yz', k: 'msg', kime: g, ad: c.kisi?.n || this.ad(g), q }); send(c, { t: 'yz', k: 'msg', kime: d, ad: this.ad(d), q }); this.yaz(); return ack(true); }
      // okundu bilgisi hesapta durur (cihaz değişse de geçerli) ve yalnız ileri gider. i: istemcinin gördüğü son mesaj; yoksa kanalın son mesajı
      case 'okundu': { const gl = m.kim === 'global', d = gl ? 'global' : String(m.kim || ''), L = gl ? this.gm : GID.test(d) && this.dm.get(cift(g, d)), son = L?.length ? L.at(-1).i : 0; if (son) { const i = Number.isInteger(m.i) ? Math.min(son, m.i) : son; if (i > (k.ok[d] || 0)) { this.degisti(k).ok[d] = i; this.yaz(); } } return ack(true); }
      case 'engel': { const d = String(m.gid || ''); if (!GID.test(d) || d === g || !H.gid.has(d)) return hata('yok', 'Oyuncu bulunamadı'); this.degisti(k); k.eng = k.eng.filter(e => e !== d); if (m.ac) { if (k.eng.length >= 100) return hata('sinir', 'Engel listen dolu'); k.eng.unshift(d); } this.yaz(); this.C.yeniden(g); this.C.yeniden(d); return ack(true, null, null, this.liste(g)); }
      // son oynanan birine takım daveti (arkadaş davetleri kartlar üzerinden gider)
      case 'davet': { const d = String(m.gid || ''), o = GID.test(d) && acik.get(d); if (!o || this.engelli(g, d)) return hata('yok', 'Oyuncu şu an çevrim içi değil'); if (o.mac) return hata('macta', 'Oyuncu şu an maçta'); if (!k.son.some(s => s.g === d) && !this.C.arkadas(g, d)) return hata('yok', 'Bu oyuncuya davet gönderilemez'); const oda = [...c.rooms][0]; if (!oda) return hata('takim', 'Önce takım kurulmalı'); if (H.dolu('dv' + g + d, 3, 60000) || H.dolu('dv' + g, 12, 60000)) return hata('hiz', 'Az önce davet gönderdin, biraz bekle'); H.art('dv' + g + d, 60000); H.art('dv' + g, 60000); r_atilan(this.C.oda(c), g, d); send(o, { t: 'yz', k: 'davet', g, n: c.kisi?.n || this.ad(g), sq: oda.slice(6) }); return ack(true); }
      // başkasının takımına katılma isteği: takım liderine sorulur, takım kodu yalnız lider kabul edince gider
      case 'istek': { const d = String(m.gid || ''), o = GID.test(d) && d !== g && acik.get(d); if (!o || this.engelli(g, d)) return hata('yok', 'Oyuncu şu an çevrim içi değil'); if (o.mac) return hata('macta', 'Oyuncu şu an maçta'); if (!k.son.some(s => s.g === d) && !this.C.arkadas(g, d)) return hata('yok', 'Bu oyuncuya istek gönderilemez'); const r = this.C.oda(o); if (!r) return hata('takim', 'Oyuncu şu an bir takımda değil'); if (r.has(c)) return hata('var', 'Zaten aynı takımdasınız'); if (r.size >= 4) return hata('dolu', 'Takım dolu (4 kişi)'); const L = [...r].find(q => q.gid === r.lider); if (!L || this.engelli(g, L.gid)) return hata('yok', 'Bu takıma istek gönderilemez'); if (H.dolu('ik' + g + r.lider, 2, 60000) || H.dolu('ik' + g, 10, 60000)) return hata('hiz', 'Az önce istek gönderdin, biraz bekle'); H.art('ik' + g + r.lider, 60000); H.art('ik' + g, 60000); (r.istek ||= new Map()).set(g, Date.now()); send(L, { t: 'yz', k: 'istek', g, n: c.kisi?.n || this.ad(g) }); return ack(true); }
      case 'istekY': { const d = String(m.gid || ''), r = this.C.oda(c), t = r?.lider === g && r.istek?.get(d); if (!t) return hata('yok', 'İsteğin süresi doldu'); r.istek.delete(d); const o = acik.get(d); if (Date.now() - t > 60000 || !o || o.mac) return hata('yok', 'İsteğin süresi doldu'); const n = c.kisi?.n || this.ad(g); if (!m.ok) { send(o, { t: 'yz', k: 'istekRed', n }); return ack(true); } if (r.size >= 4) return hata('dolu', 'Takım dolu (4 kişi)'); r.atilan?.delete(d); send(o, { t: 'yz', k: 'istekOk', g, n, sq: [...c.rooms][0].slice(6) }); return ack(true); }
      case 'devret': { const r = this.C.oda(c); if (!r || r.lider !== g) return hata('lider', 'Liderliği yalnız takım lideri devredebilir'); const o = [...r].find(q => q.gid === m.gid && q !== c); if (!o) return hata('yok', 'Bu oyuncu takımda değil'); r.lider = o.gid; r.donus = null; for (const q of r) send(q, { t: 'yz', k: 'lider', g: o.gid }); return ack(true); }
      // odadan atma: yalnız takım lideri. Atılan kişi lider yeniden davet edene kadar aynı takıma giremez.
      case 'at': { const r = this.C.oda(c); if (!r || r.lider !== g) return hata('lider', 'Odadan yalnız takım lideri çıkarabilir'); const o = [...r].find(q => q.gid === m.gid && q !== c); if (!o && r.kopuk?.delete(m.gid)) { (r.atilan ||= new Set()).add(m.gid); for (const q of r) send(q, { t: 'yz', k: 'cikti', g: m.gid, n: this.ad(m.gid) }); return ack(true); } /* çevrim dışı üye */ if (!o) return hata('yok', 'Bu oyuncu takımda değil'); if (o.mac) return hata('macta', 'Oyuncu şu an maçta; maç bitince çıkarabilirsin'); this.C.odadanAt(o, r); const n = c.kisi?.n || this.ad(g), on = o.kisi?.n || this.ad(o.gid); send(o, { t: 'yz', k: 'atildi', g, n }); for (const q of r) send(q, { t: 'yz', k: 'cikti', g: o.gid, n: on }); return ack(true); }
    } return hata('is', 'Bilinmeyen istek'); }
}
module.exports = { Sosyal, metin };
