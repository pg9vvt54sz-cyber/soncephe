// SON CEPHE – "Ambar" 4v4: küçük kapalı harita. Ölen 4 sn sonra üssünde yeniden doğar (her ölümde, maç bitene kadar); 30 öldürmeye ilk ulaşan takım kazanır, maç o anda biter.
// Silah seçme penceresi ve para yoktur: silah, yelek, kask, mermi, dürbün ve bombalar iki üsteki masalardadır (ambar.json: masa) ve alındıkça bitmez. AWM ortadaki konteynerde tektir, alındıktan 30 sn sonra yeniden gelir.
// Can azalınca kendiliğinden yenilenir: son hasardan 4 sn sonra başlar. Hasar, sayı ve doğuş yalnız burada hesaplanır.
'use strict';
const HIZ = Math.max(1, +process.env.ARENA_HIZ || 1), SN = { bekle: Math.min(12, +process.env.BEKLE_SN || 12), don: 6 / HIZ, oyna: +process.env.AMBAR_SURE || 900, ara: 5 / Math.min(HIZ, 2.5), son: 12 };
const HEDEF = +process.env.AMBAR_HEDEF || 30, DOGUM = 4, KORUMA = 2.5, YENILE = 4 /* sn: hasar almadan geçen süre */, CAN_HIZ = 25 /* can / sn */;
const KAP = { M1911: 70, Uzi: 165, UMP: 162, R870: 40, M16: 162, AKM: 162, M416: 172, AUG: 162, Groza: 162, M249: 240, Kar98: 42, M24: 42, AWM: 15 }, TURDES = { M416: ['M416', 'M16', 'AUG', 'M249'], AKM: ['AKM', 'Groza', 'Kar98', 'M24'], UMP: ['UMP', 'M1911'] }; // masadaki mermi kutusu o çapı kullanan bütün silahları doldurur
const YOL = [[[-20.6, -14], [-12, -14.6], [-1.4, -12.6]], [[-19.8, 0], [-15.2, -10.4], [-3.4, -8.6]], [[-19.8, 0], [-14.6, 1.5], [-6.4, 2.4]], [[-20.6, 14], [-16.6, 13.4], [-9, 8.9], [-1, -5.4]], [[-20.6, 14], [-12, 14.6], [-5.4, 15.4]]], sec = L => L[Math.random() * L.length | 0];
module.exports = ArenaMac => class AmbarMac extends ArenaMac {
  ayar() { return { SN, KISI: 4, SURE: SN.oyna, YOL, hr: 'ambar' }; }
  yerVar(n) { return !this.ozel && !this.bitti && this.afaz !== 'son' && this.afaz !== 'ara' && this.galip == null && Math.max(...this.skor) < HEDEF * .7 && this.macKalan > SN.oyna * .3 && this.takim.some(T => this.gerc(T).length + n <= this.KS); }
  // oyun sürerken gelen beklemez: hemen doğar
  kat(P, d, tk) { super.kat(P, d, tk); if (this.afaz === 'oyna') { this.kadro(); for (const c of P) if (c.birim && !c.birim.al) this.yeniden(c.birim); for (const T of this.takim) for (const u of T.uye) if (u.bot && !u.al) this.yeniden(u); } }
  // düşmandan en uzak doğuş yeri
  yerSec(u) { const D = this.H.dogus[u.tk], K = this.takim[1 - u.tk].uye.filter(q => q.al), T = this.takim[u.tk].uye; let en = D[0], ep = -1; for (const d of D) { if (T.some(q => q !== u && q.al && Math.hypot(q.x - d[0], q.z - d[1]) < 1)) continue; const p = K.reduce((a, q) => Math.min(a, Math.hypot(q.x - d[0], q.z - d[1])), 40) + Math.random() * 6; if (p > ep) { ep = p; en = d; } } return en; }
  taraf(tk) { return tk; }
  dogur(u) { super.dogur(u); u.zirh = u.bot ? 0 : 50; u.kask = { lvl: 1, dur: 100 }; u.esya.nade = 1; u.esya.sis = 0; u.korT = this.t + KORUMA; u.vurT = -99; if (u.bot) u.rota = sec(YOL).map(([a, b]) => u.tk ? [-a, -b] : [a, b]); }
  sifirla(u) { super.sifirla(u); if (!u.bot) u.uzun = null; } // ilk silah masadan alınır; sonraki doğuşlarda en son taşınan elde olur
  birakEski(u, g, n) { if (g === 'AWM') this.yereBirak(u, g, n); } // masadan alınan silah yere inmez, masada zaten vardır
  // masadan alma: eşya masada kalır, yalnız isteyen oyuncuya verilir
  masadan(u, id, yv) { const M = this.H.masa?.[+id.slice(1)]; if (!M || !u.al || this.afaz === 'son' || Math.hypot(M[1] - u.x, M[3] - u.z) > 6) return; const e = M[0], t = this.t; if (t - (u.masT ?? -9) < .12) return; u.masT = t; let n = 1;
    if (e[0] === 'w') { const g = e.slice(2); this.silahVer(u, g, yv, KAP[g]); u.son1 = g; } else if (e[0] === 'm' && e[1] === '_') { for (const g of TURDES[e.slice(2)] || [e.slice(2)]) u.mer[g] = KAP[g]; } else if (e === 'armor3') u.zirh = 100; else if (e.startsWith('helmet')) u.kask = { lvl: +e.slice(-1), dur: 100 }; else if (e === 'nade' || e === 'sis') { if (u.esya[e] >= 2) return; n = ++u.esya[e]; }
    u.srj = null; this.yolla(u, { k: 'masa', id, e, n }); this.can(u); }
  mesaj(u, m, now) { if (m.k === 'at' && !u.seyir) return this.cantadan(u, m); return super.mesaj(u, m, now); }
  // çantadan atma: masada bitmeyen eşya yere düşmez, yalnız eksilir; AWM tektir, yere düşer
  cantadan(u, m) { const e = m.e, k = typeof e === 'string' && u.al ? e : ''; if (k.startsWith('w_')) { const g = k.slice(2), y = u.uzun === g ? 'uzun' : u.uz2 === g ? 'uz2' : null; if (!y) return; const n = u.mer[g] ?? 0; u[y] = null; if (g === 'AWM') this.yereBirak(u, g, n); this.kirli = true; } else if (k === 'nade' || k === 'sis') { u.esya[k] = Math.max(0, u.esya[k] - Math.max(1, Math.min(9, m.n | 0))); this.can(u); } }
  yerdenAl(u, id, yv) { return /^t\d+$/.test(id) ? this.masadan(u, id, yv) : super.yerdenAl(u, id, yv); }
  // ölen yeniden doğar: ötekilerin telefonunda eski gövde kalkar (ard), kendisi üssünde açılır (arb)
  yeniden(u) { this.dogur(u); this.herkes({ k: 'ard', i: u.i, x: Math.round(u.x * 100) / 100, z: Math.round(u.z * 100) / 100 }); if (!u.bot) this.dogurYolla(u); this.kirli = true; this.durumYay(); }
  turBas() { super.turBas(); this.yari = false; }
  hedefSec(b) { if (b.rota?.length) return super.hedefSec(b); const H = this.H, D = this.takim[1 - b.tk].uye.filter(u => u.al), h = D.length && Math.random() < .85 ? sec(D) : null, g = h || sec(H.evNokta), p = H.yakinBos((h ? h.x : g[0]) + Math.random() * 6 - 3, (h ? h.z : g[2]) + Math.random() * 6 - 3, 6); return p && { x: p.x, z: p.z, tur: 'gez', kos: 1 }; }
  hasar(u, n, by, tur, kafa, s) { if (u.korT > this.t && by !== u) return 0; if (by) by.korT = 0; if (u.bot && by?.bot && tur === 'mermi') n *= 2; u.vurT = this.t; /* botlar kendi aralarında hızlı sonuçlansın; oyuncuya verdikleri hasar değişmez */ return super.hasar(u, n, by, tur, kafa, s); }
  ele(u, by, tur) { if (!u.al) return; const [uz, uz2] = [u.uzun, u.uz2].filter(g => g && g !== 'AWM'), awm = u.uzun === 'AWM' || u.uz2 === 'AWM', kim = by && by !== u && by.tk !== u.tk ? by : null, oy = this.afaz === 'oyna'; if (kim && oy) this.skor[kim.tk]++; u.uzun = u.uz2 = null; if (awm && tur !== 'terk') this.yereBirak(u, 'AWM', u.mer.AWM); /* yalnız AWM yere düşer */ super.ele(u, by, tur); u.uzun = uz || null; u.uz2 = uz2 || null; u.dogT = this.t + DOGUM; u.turOl = u.turDmg = 0; if (oy && Math.max(...this.skor) >= HEDEF) this.sureDoldu(); }
  bak() {} // takımın hepsi ölse de oyun sürer
  sureDoldu() { if (this.galip != null) return; const [a, b] = this.skor, L = this.takim.flatMap(T => T.uye).filter(u => a === b || u.tk === (a > b ? 0 : 1)).sort((p, q) => q.kills - p.kills); this.galip = a === b ? -1 : a > b ? 0 : 1; this.herkes({ k: 'ars', kz: this.galip, n: this.galip < 0 ? 'amBer' : Math.max(a, b) >= HEDEF ? 'amHedef' : 'amSure', sk: this.skor, mvp: L[0]?.i ?? -1, mo: L[0]?.kills || 0, bit: 1, yari: 0 }); this.faza('ara', SN.ara); this.tabloYay(); }
  botlar(dt) { if (this.kalan <= 0) return this.sureDoldu(); if (this.awmT && this.t >= this.awmT) this.awmKoy(); this.yenile(dt); for (const T of this.takim) for (const u of [...T.uye]) if (!u.al && !u.terk && (u.bot || u.conn) && this.t >= (u.dogT || 0)) this.yeniden(u); for (const T of this.takim) for (const b of T.uye) if (b.bot && b.bekT > .5) b.bekT = .5; if (this.tik % 25 === 0) this.kadroBak(); super.botlar(dt); }
  // can yenileme: 4 sn hasar almayan oyuncunun canı dolar
  yenile(dt) { for (const u of this.gercek) if (u.al && u.conn && u.hp < 100 && this.t - (u.vurT ?? -99) >= YENILE) { const e = u.hp; u.hp = Math.min(100, u.hp + CAN_HIZ * dt); if (u.hp === 100 || Math.floor(u.hp / 5) !== Math.floor(e / 5)) this.can(u); } }
  // ayrılan ya da kopanın yerine bot, dönenin yerinden bot çıkar
  kadroBak() { const g = this.takim.map(T => this.gerc(T).filter(u => u.conn).length).join(); if (g === this._kg) return; this._kg = g; this.kadro(); this.kirli = true; for (const u of this.alici) if (u.conn) this.kartlar(u); }
  durumYay(u) { const o = { k: 'ar', am: HEDEF, f: this.afaz, kal: Math.round(this.kalan * 10) / 10, mk: Math.round(this.macKalan * 10) / 10, ms: SN.oyna, sk: this.skor, tur: this.tur, sav: 0, al: [this.sag(0), this.sag(1)] }; if (u) this.yolla(u, o); else this.herkes(o); }
  alis() {} // silah seçme penceresi yoktur
  macSon() { this.faza('son', SN.son); for (const u of this.gercek) if (!u.sonuc && !u.terk) this.sonuc(u, 0, u.tk === this.galip); }
};
