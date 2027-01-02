// SON CEPHE – özel odalar: oda numarası (ve istenirse şifre) ile girilir, oyuncular takım yerini seçer, oda sahibi maçı başlatır.
// Oda maçına dışarıdan kimse giremez; rütbe, istatistik ve UC değişmez. Odalar bellektedir, sunucu yeniden başlayınca silinir.
// Oda tek maçlıktır: maç açılınca dağılır. Maçtan dönen herkes boş lobiye iner, yeni maç için oda sıfırdan kurulur (kimse "Odadan ayrıl"a basmak zorunda kalmaz).
'use strict';
const crypto = require('crypto');
const HR = { canakkale: 100, ada: 100, arena: 16, ambar: 8 }, IKI = { arena: 8, ambar: 4 }, MOD = { tekli: 1, ikili: 2, manga: 4, tekli1: 1, ikili1: 2, manga1: 4 }, ENCOK = 400, KOP_MS = +process.env.ODA_KOP_MS || 180000, SIFRE = /^[\p{L}\p{N}]{1,12}$/u;
class Odalar {
  // C: H (hız sınırı), acik (gid → bağlantı), send, M (Yonetici), engelli(a,b), kart(gid) → { kd }, gunluk
  constructor(C) { this.C = C; this.L = new Map(); this.uye = new Map(); }
  boy(r) { return IKI[r.hr] || MOD[r.mod]; }
  takim(r) { return IKI[r.hr] ? 2 : Math.floor(HR[r.hr] / this.boy(r)); }
  yeniNo() { for (;;) { const n = String(crypto.randomInt(100000, 1000000)); if (!this.L.has(n)) return n; } }
  dolu(r, tk, haric) { const s = new Set(); for (const [g, u] of r.u) if (g !== haric && u.tk === tk) s.add(u.s); return s; }
  // boş yer: iki takımlı haritada az kişili takım; ötekilerde tekli için boş takım, değilse ilk eksik takım
  bosYer(r) { const b = this.boy(r), n = this.takim(r), T = Array.from({ length: n }, (_, i) => i); if (IKI[r.hr]) T.sort((x, y) => this.dolu(r, x).size - this.dolu(r, y).size || x - y); for (const tk of T) { const D = this.dolu(r, tk); for (let s = 0; s < b; s++) if (!D.has(s)) return { tk, s }; } return null; }
  durum(r) { const o = { no: r.no, sahip: r.sahip, hr: r.hr, mod: r.mod, bot: r.bot, kilit: r.sifre ? 1 : 0, boy: this.boy(r), tk: this.takim(r), mac: r.mac ? 1 : 0, bas: r.bas ? 1 : 0, U: [...r.u].map(([g, u]) => { const c = this.C.acik.get(g); return { g, n: c?.kisi?.n || u.n, lv: c?.kisi?.lv || u.lv, tk: u.tk, s: u.s, on: c ? 1 : 0, mc: c?.mac ? 1 : 0, ...this.C.kart(g) }; }) }; return o; }
  yay(r) { if (r.z) return; r.z = setTimeout(() => { r.z = null; if (!this.L.has(r.no)) return; const o = this.durum(r); for (const g of r.u.keys()) { const c = this.C.acik.get(g); if (c) this.C.send(c, { t: 'oda', k: 'durum', o: g === r.sahip ? { ...o, sifre: r.sifre } : o }); } }, 60); }
  ekle(r, c) { const y = this.bosYer(r); if (!y) return false; r.u.set(c.gid, { ...y, n: c.kisi.n, lv: c.kisi.lv }); this.uye.set(c.gid, r.no); this.yay(r); return true; }
  oda(g) { return this.L.get(this.uye.get(g)) || null; }
  cikar(g, neden) { const r = this.oda(g); this.uye.delete(g); if (!r) return; const u = r.u.get(g); clearTimeout(u?.kopT); r.u.delete(g); const c = this.C.acik.get(g); if (c) this.C.send(c, { t: 'oda', k: 'cikti', neden }); if (!r.u.size) return this.L.delete(r.no); if (r.sahip === g) { r.sahip = [...r.u.keys()].find(q => this.C.acik.has(q)) || [...r.u.keys()][0]; const s = this.C.acik.get(r.sahip); if (s) this.C.send(s, { t: 'oda', k: 'sahip' }); } this.yay(r); }
  // takım düzeni değişince (harita ya da tür) sığanlar yeniden dizilir
  diz(r) { const G = [...r.u]; r.u.clear(); for (const [g, u] of G) { const y = this.bosYer(r); r.u.set(g, { ...u, ...y }); } }
  ayarOku(m, e = {}) { const hr = typeof m.hr === 'string' && Object.hasOwn(HR, m.hr) ? m.hr : e.hr || 'canakkale', mod = typeof m.mod === 'string' && Object.hasOwn(MOD, m.mod) ? m.mod : e.mod || 'manga'; let sifre = e.sifre || ''; if (typeof m.sifre === 'string') { const s = m.sifre.trim(); if (s && !SIFRE.test(s)) return null; sifre = s; } return { hr, mod, bot: m.bot === undefined ? e.bot ?? 1 : m.bot ? 1 : 0, sifre }; }
  mesaj(c, m, ack) { const g = c.gid, H = this.C.H, r = this.oda(g), yok = (k, t) => ack(false, k, t), sahip = () => r && r.sahip === g; if (!c.kisi) return;
    switch (m.is) {
      case 'kur': { if (r) return yok('var', 'Zaten bir odadasın'); if (c.mac) return yok('macta', 'Maçtayken oda kurulamaz'); if (this.L.size >= ENCOK) return yok('dolu', 'Şu an yeni oda açılamıyor'); if (H.dolu('odk' + g, 40, 3600000)) return yok('sinir', 'Çok fazla oda kurdun, biraz bekle'); const a = this.ayarOku(m); if (!a) return yok('sifre', 'Şifre yalnız harf ve rakam olabilir (en çok 12)'); H.art('odk' + g, 3600000); this.C.M.cik(c); const y = { no: this.yeniNo(), sahip: g, ...a, u: new Map(), davet: new Set(), atilan: new Set(), mac: 0, t: Date.now() }; this.L.set(y.no, y); this.ekle(y, c); return ack(true, null, null, { ...this.durum(y), sifre: y.sifre }); }
      case 'gir': { const no = String(m.no || '').replace(/\D/g, '').slice(0, 6), q = this.L.get(no); if (r) return r.no === no ? ack(true, null, null, this.durum(r)) : yok('var', 'Önce bulunduğun odadan ayrıl'); if (c.mac) return yok('macta', 'Maçtayken odaya girilemez'); if (H.dolu('odg' + g, 60, 3600000)) return yok('sinir', 'Çok fazla deneme yaptın, biraz bekle'); if (!q) { H.art('odg' + g, 3600000); return yok('yok', 'Bu numarada oda yok'); } if (q.atilan.has(g) && !q.davet.has(g)) return yok('atildi', 'Bu odadan çıkarıldın'); if (this.C.engelli(q.sahip, g)) return yok('yok', 'Bu odaya giremezsin');
        if (q.sifre && !q.davet.has(g) && String(m.sifre || '').trim() !== q.sifre) { if (m.sifre) H.art('odg' + g, 3600000); return yok('sifre', m.sifre ? 'Şifre yanlış' : 'Bu oda şifreli'); } this.C.M.cik(c); if (!this.ekle(q, c)) return yok('dolu', 'Oda dolu'); return ack(true, null, null, this.durum(q)); }
      case 'liste': return ack(true, null, null, [...this.L.values()].filter(q => !q.mac && this.C.acik.has(q.sahip) && !this.C.engelli(q.sahip, g)).sort((a, b) => b.u.size - a.u.size || b.t - a.t).slice(0, 30).map(q => ({ no: q.no, n: this.C.acik.get(q.sahip).kisi?.n || 'Oyuncu', hr: q.hr, mod: q.mod, k: q.u.size, en: this.boy(q) * this.takim(q), kilit: q.sifre ? 1 : 0 })));
      case 'durum': return ack(true, null, null, r ? { ...this.durum(r), ...(sahip() ? { sifre: r.sifre } : {}) } : null);
      case 'ayril': if (r) this.cikar(g, 'ayril'); return ack(true); }
    if (!r) return yok('yok', 'Bir odada değilsin');
    switch (m.is) {
      case 'yer': { const tk = m.tk | 0, u = r.u.get(g), D = this.dolu(r, tk, g); if (r.bas) return yok('bas', 'Maç başlıyor'); if (tk < 0 || tk >= this.takim(r)) return yok('yer', 'Geçersiz takım'); let s = m.s | 0; if (s < 0 || s >= this.boy(r) || D.has(s)) s = [...Array(this.boy(r)).keys()].find(q => !D.has(q)); if (s === undefined) return yok('dolu', 'Bu takım dolu'); u.tk = tk; u.s = s; this.yay(r); return ack(true); }
      case 'davet': { const o = this.C.acik.get(String(m.g || '')); if (!o || this.C.engelli(g, o.gid)) return yok('yok', 'Oyuncu çevrim içi değil'); if (r.u.has(o.gid)) return yok('var', 'Zaten odada'); if (H.dolu('odv' + g, 80, 3600000)) return yok('sinir', 'Çok fazla davet gönderdin'); H.art('odv' + g, 3600000); if (sahip() || !r.atilan.has(o.gid)) r.davet.add(o.gid); this.C.send(o, { t: 'oda', k: 'davet', no: r.no, g, n: c.kisi.n, hr: r.hr, mod: r.mod, x: r.u.size, en: this.boy(r) * this.takim(r) }); return ack(true); } }
    if (!sahip()) return yok('sahip', 'Bunu yalnız oda sahibi yapabilir'); if (r.bas) return yok('bas', 'Maç başlıyor');
    switch (m.is) {
      case 'ayar': { const a = this.ayarOku(m, r); if (!a) return yok('sifre', 'Şifre yalnız harf ve rakam olabilir (en çok 12)'); const en = IKI[a.hr] ? IKI[a.hr] * 2 : HR[a.hr]; if (r.u.size > en) return yok('kisi', `Odada ${r.u.size} kişi var: bu haritaya en çok ${en} kişi sığar`); const d = a.hr !== r.hr || a.mod !== r.mod; Object.assign(r, a); if (d) this.diz(r); this.yay(r); return ack(true); }
      case 'at': { const q = String(m.g || ''); if (q === g || !r.u.has(q)) return yok('yok', 'Oyuncu odada değil'); r.atilan.add(q); r.davet.delete(q); this.cikar(q, 'atildi'); return ack(true); }
      case 'devret': { const q = String(m.g || ''); if (!r.u.has(q) || !this.C.acik.has(q)) return yok('yok', 'Oyuncu çevrim içi değil'); r.sahip = q; this.C.send(this.C.acik.get(q), { t: 'oda', k: 'sahip' }); this.yay(r); return ack(true); }
      case 'basla': return this.basla(r, ack); } }
  async basla(r, ack) { if (r.mac) return ack(false, 'macta', 'Odanın maçı sürüyor'); const T = new Map(); for (const [g, u] of [...r.u].sort((a, b) => a[1].s - b[1].s)) { const c = this.C.acik.get(g); if (!c) continue; if (c.mac) return ack(false, 'macta', `${c.kisi.n} hâlâ maçta`); if (!T.has(u.tk)) T.set(u.tk, []); T.get(u.tk).push(c); } if (!r.bot && T.size < 2) return ack(false, 'takim', 'Botlar kapalıyken en az iki takımda oyuncu olmalı'); r.bas = 1; this.yay(r); let id = 0;
    try { await Promise.all([...T.values()].flat().map(c => this.C.M.terk(c.gid))); id = await this.C.M.odaAc([...T].sort((a, b) => a[0] - b[0]), IKI[r.hr] ? r.hr : r.mod, r.hr, { no: r.no, botsuz: r.bot ? 0 : 1 }); } finally { r.bas = 0; }
    if (id > 0) { this.C.gunluk(`oda ${r.no}: maç ${id}, ${r.hr}, ${[...T.values()].flat().length} oyuncu${r.bot ? '' : ', botsuz'}`); this.dagit(r, 'basladi'); } else this.yay(r); return id > 0 ? ack(true) : ack(false, 'sunucu', id < 0 ? 'Sunucu şu an dolu, biraz sonra yeniden dene' : 'Maç başlatılamadı, yeniden dene'); }
  dagit(r, neden) { this.L.delete(r.no); clearTimeout(r.z); r.z = null; for (const [g, u] of r.u) { clearTimeout(u.kopT); if (this.uye.get(g) === r.no) this.uye.delete(g); const c = this.C.acik.get(g); if (c) this.C.send(c, { t: 'oda', k: 'cikti', neden }); } r.u.clear(); }
  macBitti(id) { for (const r of [...this.L.values()]) if (r.mac === id) this.dagit(r, 'bitti'); } // yalnız eski sürümden devralınan, maçı süren odalar
  // bağlantısı kopan üyenin yeri 3 dakika (maçı sürerken maç boyunca) saklanır
  koptu(g) { const r = this.oda(g), u = r?.u.get(g); if (!u) return; this.yay(r); clearTimeout(u.kopT); const bak = () => { if (this.C.acik.has(g) || this.oda(g) !== r) return; if (this.C.M.bul(g)) { u.kopT = setTimeout(bak, KOP_MS); u.kopT.unref?.(); return; } this.cikar(g, 'kop'); }; u.kopT = setTimeout(bak, KOP_MS); u.kopT.unref?.(); }
  baglandi(c) { const r = this.oda(c.gid); if (!r) return; clearTimeout(r.u.get(c.gid).kopT); this.yay(r); }
  degisti(g) { const r = this.oda(g); if (r) this.yay(r); }
}
module.exports = { Odalar };
