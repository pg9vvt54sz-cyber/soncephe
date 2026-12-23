// SON CEPHE – "Ambar" 4v4: küçük kapalı harita. Ölen 4 sn sonra üssünde yeniden doğar; 40 öldürmeye ulaşan ya da süre (8 dk) bitince önde olan takım kazanır.
// Silahlar ücretsizdir: üste durunca ya da doğduktan sonraki 10 sn içinde seçilir, sonraki doğuşlarda da elde kalır. Hasar, sayı ve doğuş yalnız burada hesaplanır.
'use strict';
const HIZ = Math.max(1, +process.env.ARENA_HIZ || 1), SN = { bekle: Math.min(12, +process.env.BEKLE_SN || 12), don: 6 / HIZ, oyna: +process.env.AMBAR_SURE || 480, ara: 5 / Math.min(HIZ, 2.5), son: 12 };
const HEDEF = +process.env.AMBAR_HEDEF || 40, DOGUM = 4, KORUMA = 2.5, SECIM = 10, SILAH = ['VZ61', 'R870', 'M16', 'AKM', 'M416', 'M60', 'KSR29'];
const YOL = [[[-20.6, -14], [-12, -14.6], [-1.4, -12.6]], [[-19.8, 0], [-15.2, -10.4], [-3.4, -8.6]], [[-19.8, 0], [-14.6, 1.5], [-6.4, 2.4]], [[-20.6, 14], [-16.6, 13.4], [-9, 8.9], [-1, -5.4]], [[-20.6, 14], [-12, 14.6], [-5.4, 15.4]]], sec = L => L[Math.random() * L.length | 0];
module.exports = ArenaMac => class AmbarMac extends ArenaMac {
  ayar() { return { SN, KISI: 4, SURE: SN.oyna, KAZAN: HEDEF, YOL, hr: 'ambar' }; }
  yerVar(n) { return !this.ozel && !this.bitti && this.afaz !== 'son' && this.afaz !== 'ara' && this.galip == null && Math.max(...this.skor) < HEDEF * .7 && this.macKalan > SN.oyna * .3 && this.takim.some(T => this.gerc(T).length + n <= this.KS); }
  // oyun sürerken gelen beklemez: hemen doğar
  kat(P, d, tk) { super.kat(P, d, tk); if (this.afaz === 'oyna') { this.kadro(); for (const c of P) if (c.birim && !c.birim.al) this.yeniden(c.birim); for (const T of this.takim) for (const u of T.uye) if (u.bot && !u.al) this.yeniden(u); } }
  // düşmandan en uzak doğuş yeri
  yerSec(u) { const D = this.H.dogus[u.tk], K = this.takim[1 - u.tk].uye.filter(q => q.al), T = this.takim[u.tk].uye; let en = D[0], ep = -1; for (const d of D) { if (T.some(q => q !== u && q.al && Math.hypot(q.x - d[0], q.z - d[1]) < 1)) continue; const p = K.reduce((a, q) => Math.min(a, Math.hypot(q.x - d[0], q.z - d[1])), 40) + Math.random() * 6; if (p > ep) { ep = p; en = d; } } return en; }
  taraf(tk) { return tk; }
  dogur(u) { super.dogur(u); u.zirh = u.bot ? 0 : 60; u.kask = { lvl: 1, dur: 100 }; u.esya.nade = 1; u.esya.sis = 0; u.korT = this.t + KORUMA; u.secT = this.t + SECIM; if (u.bot) u.rota = sec(YOL).map(([a, b]) => u.tk ? [-a, -b] : [a, b]); }
  botAlis(b) { b.uzun = Math.random() < .12 ? 'KSR29' : sec(['M416', 'AKM', 'M16', 'VZ61', 'R870', 'M416', 'AKM']); }
  sifirla(u) { super.sifirla(u); u.uzun = 'M416'; }
  // ölen yeniden doğar: ötekilerin telefonunda eski gövde kalkar (ard), kendisi üssünde açılır (arb)
  yeniden(u) { this.dogur(u); this.herkes({ k: 'ard', i: u.i, x: Math.round(u.x * 100) / 100, z: Math.round(u.z * 100) / 100 }); if (!u.bot) this.dogurYolla(u); this.kirli = true; this.durumYay(); }
  turBas() { super.turBas(); this.yari = false; }
  hedefSec(b) { if (b.rota?.length) return super.hedefSec(b); const H = this.H, D = this.takim[1 - b.tk].uye.filter(u => u.al), h = D.length && Math.random() < .85 ? sec(D) : null, g = h || sec(H.evNokta), p = H.yakinBos((h ? h.x : g[0]) + Math.random() * 6 - 3, (h ? h.z : g[2]) + Math.random() * 6 - 3, 6); return p && { x: p.x, z: p.z, tur: 'gez', kos: 1 }; }
  hasar(u, n, by, tur, kafa, s) { if (u.korT > this.t && by !== u) return 0; if (by) by.korT = 0; if (u.bot && by?.bot && tur === 'mermi') n *= 2; /* botlar kendi aralarında hızlı sonuçlansın; oyuncuya verdikleri hasar değişmez */ return super.hasar(u, n, by, tur, kafa, s); }
  ele(u, by, tur) { if (!u.al) return; const uz = u.uzun, kim = by && by !== u && by.tk !== u.tk ? by : null, oy = this.afaz === 'oyna'; if (kim && oy) this.skor[kim.tk]++; u.uzun = null; /* seçilen silah yere düşmez */ super.ele(u, by, tur); u.uzun = uz; u.dogT = this.t + DOGUM; u.turOl = u.turDmg = 0; if (oy && Math.max(...this.skor) >= HEDEF) this.sureDoldu(); }
  bak() {} // takımın hepsi ölse de oyun sürer
  sureDoldu() { if (this.galip != null) return; const [a, b] = this.skor, L = this.takim.flatMap(T => T.uye).filter(u => a === b || u.tk === (a > b ? 0 : 1)).sort((p, q) => q.kills - p.kills); this.galip = a === b ? -1 : a > b ? 0 : 1; this.herkes({ k: 'ars', kz: this.galip, n: this.galip < 0 ? 'amBer' : Math.max(a, b) >= HEDEF ? 'amHedef' : 'amSure', sk: this.skor, mvp: L[0]?.i ?? -1, mo: L[0]?.kills || 0, od: [0, 0], bit: 1, yari: 0 }); this.faza('ara', SN.ara); this.tabloYay(); }
  botlar(dt) { if (this.kalan <= 0) return this.sureDoldu(); for (const T of this.takim) for (const u of [...T.uye]) if (!u.al && !u.terk && (u.bot || u.conn) && this.t >= (u.dogT || 0)) this.yeniden(u); for (const T of this.takim) for (const b of T.uye) if (b.bot && b.bekT > .5) b.bekT = .5; if (this.tik % 25 === 0) this.kadroBak(); super.botlar(dt); }
  // ayrılan ya da kopanın yerine bot, dönenin yerinden bot çıkar
  kadroBak() { const g = this.takim.map(T => this.gerc(T).filter(u => u.conn).length).join(); if (g === this._kg) return; this._kg = g; this.kadro(); this.kirli = true; for (const u of this.gercek) if (u.conn) this.kartlar(u); }
  durumYay(u) { const o = { k: 'ar', am: HEDEF, f: this.afaz, kal: Math.round(this.kalan * 10) / 10, mk: Math.round(this.macKalan * 10) / 10, ms: SN.oyna, sk: this.skor, tur: this.tur, sav: 0, al: [this.sag(0), this.sag(1)] }; if (u) this.yolla(u, o); else this.herkes(o); }
  alis(u, k) { const yok = n => this.yolla(u, { k: 'aras', ok: 0, e: k, n, p: 0 }); if (!SILAH.includes(k)) return; if (!u.al) return yok('Doğunca seçebilirsin'); const us = u.tk ? u.x > 22.6 : u.x < -22.6; if (this.afaz !== 'don' && this.afaz !== 'bekle' && !(us && this.afaz === 'oyna') && this.t > u.secT) return yok('Silahı üssünde değiştirebilirsin'); if (u.uzun === k) return yok('Bu silah zaten sende'); u.uzun = k; u.mer[k] = { M1911: 35, VZ61: 120, R870: 32, M16: 120, AKM: 120, M416: 120, M60: 200, KSR29: 25 }[k]; this.yolla(u, { k: 'aras', ok: 1, e: k, p: 0, uz: k, nd: u.esya.nade, ss: u.esya.sis }); this.can(u); this.kirli = true; }
  dogurYolla(u) { u.para = 0; super.dogurYolla(u); }
  macSon() { this.faza('son', SN.son); for (const u of this.gercek) if (!u.sonuc && !u.terk) this.sonuc(u, 0, u.tk === this.galip); }
};
