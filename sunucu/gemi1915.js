// SON CEPHE – savaş gemileri (Çanakkale 1915): kıyılarda bağlı duran zırhlı ganbotlar. Dümen, iki döner kule (ikiz top) ve güvertede altı yer vardır.
// Geminin yürümesi, derinlik, çarpışma, koltuklar, kule dönüşü, dolum, mermi, hasar, yanıp batma ve geri gelme burada hesaplanır; telefon yalnız ister ve çizer.
// Yerler ve derinlik haritadan gelir (canakkale.json GEMI15; üreten: harita_uretici/canakkale1915/gemi1915.mjs). Ölçüler istemcideki gemiolcu15.js ile aynıdır. Mermi uçuşu: kurulu56.js.
'use strict';
const { Kurulu, say, sin, rnd, y1, y2, y3, aci } = require('./kurulu56.js');
const YD = require('./yerde145.js'), D2 = Math.PI / 180;
const AY = { can: 5200, hiz: 8.5, geri: 3, iv: .5, fren: .75, don: .105 /* rad/sn, tam yolda */, su: 6 /* derinlik basamağı: 3 m */, bin: 11, // m: bordadan bu kadar uzaktan binilir
  mermi: 60, dol: 8 /* sn */, v: 150, g: 12, r: 9, hasar: 170, kdon: 18 * D2 /* kule rad/sn */, yon: 135 * D2, az: -4 * D2, en: 18 * D2, sap: .3 * D2, bat: 45, geriSn: 240, bos: 240, tamir: 30 };
// gemi ekseni: x iskele (+) sancak (−), z pruva (+). [x, ayak y, z, tür 0 dümen / 1 top / 2 yolcu]
const KOL = [[0, 8.29, 7.95, 0], [0, 4.7, 18.1, 1], [0, 4.2, -20.6, 1], [3.9, 8.29, 7.4, 2], [-3.9, 8.29, 7.4, 2], [3.3, 5.71, 10.2, 2], [-3.3, 5.71, 10.2, 2], [1.6, 3.34, -26.4, 2], [-1.6, 3.34, -26.4, 2]];
const KULE = [{ y: 4.58, z: 18.5, w: 0 }, { y: 4.08, z: -21, w: Math.PI }], NAM = { z: 1.6, y: 1.15, L: 7.7, a: .85 }; // kulenin yeri ve ön yönü; muylu, namlu boyu, iki namlunun yarı arası
// gövde kutuları: [x0, x1, y0, y1, z0, z1] (mermi, patlama ve görüş bunlardan geçmez)
const KUTU = [[-6.1, 6.1, -2.7, 3.25, -23, 16], [-5.3, 5.3, -2.7, 3.8, 16, 23], [-3.5, 3.5, -2.7, 4.3, 23, 28.5], [-1.5, 1.5, -2.7, 4.7, 28.5, 33], [-4.6, 4.6, -1, 3.2, -28.5, -23], [-2.6, 2.6, .2, 3.5, -32.4, -28.5], [-4.1, 4.1, 3.2, 5.66, -13, 10.5], [-1.75, 1.75, 5.66, 7.95, 7.2, 10.6], [-2, 2, 5.66, 8.2, 3.3, 7.2], [-2.5, 2.5, 8.12, 8.27, 2.6, 10.9], [-5.3, 5.3, 8.12, 8.27, 6.2, 8.4], [-1.75, 1.75, 5.66, 7, -8.9, 1.5], [-1.2, 1.2, 7, 16.2, -2.5, -.1], [-1.2, 1.2, 7, 16.2, -7.8, -5.4], [-2.5, 2.5, 3.3, 6.6, 16, 21], [-2.5, 2.5, 3.2, 6.1, -23.6, -18.4]];
const SABIT = [[768, 142, .75], [1150, 420, 2.2], [1300, -350, .5], [1350, 250, 1.3], [1250, -700, .2], [1060, 1150, .9], [960, 1660, .25], [1500, 760, 1.8], [760, 1990, .1]]; // açıkta duran süs gemileri (istemci cnk1915.js GEMI): boyu 148 m, pruvası +x
const VUR = { obus: 650, havan: 320, fuze: 420, roket: 380, kirmizi: 300, jet: 300, patlama: 90 }; // patlama türüne göre gemiye en çok hasar
// su kesimi çevresindeki denetim noktaları (3 m arayla): yarım genişlik z'ye göre
const yari = z => z > 14 ? 6.2 * Math.pow(Math.max(0, 1 - Math.pow((z - 14) / 19.3, 2)), .8) : z < -22 ? 6.2 * Math.sqrt(Math.max(0, 1 - Math.pow((-22 - z) / 11, 2))) : 6.2, NOKTA = []; for (let z = -32; z <= 33; z += 3.25) { const w = yari(z); NOKTA.push([w, z]); if (w > .5) NOKTA.push([-w, z]); }

class GemiTop extends Kurulu { constructor(M) { super(M, { kod: 'gm', tur: 'obus', r: AY.r, hasar: AY.hasar, us: 1.3, ses: 650, sesUzak: 420, govde: 1, araca: (a, k) => (a.t.can || 3000) * .6 * k, botEn: 0 }); } }

class Gemiler {
  constructor(M, G) { this.M = M; this.a = G.a; this.n = G.n; this.D = derinlik(G); this.top = new GemiTop(M); this.H0 = M.H; M.H = this.ort(M.H);
    this.L = G.L.map(([x, z, yaw], i) => ({ i, x0: x, z0: z, w0: yaw, x, z, yaw, v: 0, w: 0, g: 0, d: 0, can: AY.can, hal: 0 /* 0 yüzer, 1 batıyor, 2 yok */, bt: 0, kol: KOL.map(() => null), K: KULE.map(() => ({ a: 0, e: 4 * D2, n: AY.mermi, hz: 0, nT: 0, yay: 0 })), bosT: 0, sig: 0, kir: 1, vurT: -99, canY: -1, dolT: 0 })); }
  // ---- yer hesabı
  yerel(g, x, z) { const s = Math.sin(g.yaw), c = Math.cos(g.yaw); return [g.x + x * c + z * s, g.z - x * s + z * c]; }
  icten(g, x, z) { const s = Math.sin(g.yaw), c = Math.cos(g.yaw), a = x - g.x, b = z - g.z; return [a * c - b * s, a * s + b * c]; }
  // tekneye yatay uzaklık (içteyse 0)
  uzak(g, x, z) { const [a, b] = this.icten(g, x, z), k = sin(b, -32, 33), dz = b - k, dx = Math.max(0, Math.abs(a) - yari(k)); return Math.hypot(dx, dz); }
  basamak(x, z) { const i = Math.floor((x + 2000) / this.a), j = Math.floor((z + 2000) / this.a); return i < 0 || j < 0 || i >= this.n || j >= this.n ? 0 : this.D[j * this.n + i]; }
  // o duruşta teknenin takıldığı miktar: 0 serbest. Sığ su, iskele, süs gemileri, öteki gemiler ve harita sınırı
  takil(g, x, z, yaw) { const s = Math.sin(yaw), c = Math.cos(yaw), H = this.H0, X = H.X - 25, Z = H.Z - 25; let t = 0; const oteki = this.L.filter(o => o !== g && o.hal !== 2 && Math.hypot(o.x - x, o.z - z) < 75);
    for (const [a, b] of NOKTA) { const px = x + a * c + b * s, pz = z - a * s + b * c; if (Math.abs(px) > X || Math.abs(pz) > Z) { t += 9; continue; } const d = this.basamak(px, pz); if (d < AY.su) t += AY.su - d; else if (d < 9 && H.zemin(px, pz, 6) > .3) t += 6; /* iskele */ for (const o of oteki) { const [u, w] = this.icten(o, px, pz); if (w > -33 && w < 34) { const q = yari(w) + .8 - Math.abs(u); if (q > 0) t += q; } } }
    for (const [gx, gz, gw] of SABIT) { if (Math.hypot(gx - x, gz - z) > 125) continue; const ux = Math.cos(gw), uz = -Math.sin(gw); for (const [a, b] of NOKTA) { const px = x + a * c + b * s - gx, pz = z - a * s + b * c - gz, k = sin(px * ux + pz * uz, -66, 66), q = 16 - Math.hypot(px - ux * k, pz - uz * k); if (q > 0) t += q; } }
    for (const o of oteki) for (const [a, b] of NOKTA) { const [px, pz] = this.yerel(o, a, b), e = px - x, f = pz - z, u = e * c - f * s, w = e * s + f * c; if (w > -33 && w < 34) { const q = yari(w) + .8 - Math.abs(u); if (q > 0) t += q; } } return t; }
  // pruvanın (geri giderken kıçın) önünde kaç metre yol var (en çok 75)
  onu(g, yon) { const H = this.H0; for (let d = 4; d <= 75; d += 5) for (const a of [-4, 0, 4]) { const [x, z] = this.yerel(g, a, yon > 0 ? 33 + d : -32 - d); if (Math.abs(x) > H.X - 25 || Math.abs(z) > H.Z - 25 || this.basamak(x, z) < AY.su || this.basamak(x, z) < 9 && H.zemin(x, z, 6) > .3) return d - 4; } return 75; }

  // ---- haritanın örtüsü: gemi gövdesi mermiyi, patlamayı ve görüşü keser, yürüyeni iter
  isin(ox, oy, oz, dx, dy, dz, en) { for (const g of this.L) { if (g.hal === 2 || g.hal === 1 && this.M.t - g.bt > 12) continue; const ex = g.x - ox, ez = g.z - oz, t = ex * dx + ez * dz, yt = dx * dx + dz * dz; if (ex * ex + ez * ez - (yt > 1e-9 ? t * t / yt : 0) > 1200 || t < -35 || t > en + 35) continue; const s = Math.sin(g.yaw), c = Math.cos(g.yaw), px = -ex * c + ez * s, pz = -ex * s - ez * c, vx = dx * c - dz * s, vz = dx * s + dz * c; for (const K of KUTU) en = kutuIsin(K, px, oy, pz, vx, dy, vz, en); } return en; }
  ort(H) { const O = Object.create(H), K = this, SI = { t: 0, i: -1, kb: null }; let vur = 0; O.duz = H.duz || H; Object.defineProperty(O, 'sonIsin', { get: () => vur ? SI : H.sonIsin });
    O.isin = (ox, oy, oz, dx, dy, dz, en) => { vur = 0; const t = H.isin(ox, oy, oz, dx, dy, dz, en), q = K.L ? K.isin(ox, oy, oz, dx, dy, dz, t) : t; if (q < t) { vur = 1; SI.t = q; SI.i = -3; } return q; };
    O.gorur = (ax, ay, az, bx, by, bz, pay = .3) => { if (!H.gorur(ax, ay, az, bx, by, bz, pay)) return false; if (!K.L) return true; const dx = bx - ax, dy = by - ay, dz = bz - az, L = Math.hypot(dx, dy, dz); return L < .01 || K.isin(ax, ay, az, dx / L, dy / L, dz / L, L) >= L - pay; };
    O.it = (p, r, y = 0) => { H.it(p, r, y); K.L && K.it(p, r, y); return p; }; return O; }
  it(p, r, y) { if (y > 4.5) return; for (const g of this.L) { if (g.hal === 2 || Math.abs(p.x - g.x) > 36 || Math.abs(p.z - g.z) > 36) continue; const [a, b] = this.icten(g, p.x, p.z); if (b < -33 || b > 34) continue; const w = yari(b) + r; if (Math.abs(a) < w) { const q = this.yerel(g, a < 0 ? -w : w, b); p.x = q[0]; p.z = q[1]; } } }

  // ---- bilgi ve yayın
  // [x, z, yön, hız, dönüş, gaz, dümen, can %, hal, batma süresi, koltuklar, kuleler [yön, yükseliş, mermi]]
  bilgi() { return this.L.map(g => [...this.konum(g), Math.ceil(g.can / AY.can * 100), g.hal, g.hal ? y1(this.M.t - g.bt) : 0, g.kol.map(u => u ? u.i : -1), g.K.map(k => [y3(k.a), y3(k.e), k.n])]); }
  konum(g) { return [y2(g.x), y2(g.z), y3(aci(g.yaw)), y2(g.v), y3(g.w), y2(g.g), y2(g.d)]; }
  yay(g) { this.M.yayin3({ k: 'gmS', i: g.i, p: this.konum(g), c: Math.ceil(g.can / AY.can * 100), h: g.hal, s: g.sig, b: g.hal ? y1(this.M.t - g.bt) : undefined }, g.x, g.z, 3200); }
  koltuk(g) { this.M.herkes({ k: 'gmK', i: g.i, K: g.kol.map(u => u ? u.i : -1) }); }
  muh(g, t, u) { const k = g.K[t]; for (const q of u ? [u] : g.kol) if (q && !q.bot) this.M.yolla(q, { k: 'gmM', i: g.i, ku: t, n: k.n, d: y2(Math.max(0, k.hz - this.M.t)) }); }

  // ---- binme, koltuk, inme
  bin(u, i, s) { const M = this.M, g = Number.isInteger(i) ? this.L[i] : null, yok = n => { if (!u.bot) M.yolla(u, { k: 'gmR', n }); return false; }; if (!g || u.gm) return false; if (g.hal) return yok('batik'); if (!u.al || u.dn || u.durum !== 3 || u.vh >= 0 || u.obs || u.hvn || u.rkt || u.kaldiran || M.faz !== 'savas' || u.y > 9 || this.uzak(g, u.x, u.z) > AY.bin) return yok('uzak'); if (g.kol.some(q => q && !M.dost(q, u))) return yok('dolu');
    let k = -1; if (s >= 0 && Number.isInteger(s) && s < KOL.length && !g.kol[s]) k = s; else k = g.kol.findIndex(q => !q); if (k < 0) return yok('dolu'); g.kol[k] = u; u.gm = { g, k }; g.bosT = 0; if (k === 1 || k === 2) g.K[k - 1].nT = Date.now(); this.otur(u); this.koltuk(g); for (const t of [0, 1]) this.muh(g, t, u); return true; }
  kolDegis(u, s) { const q = u.gm; if (!q || u.dn || q.g.hal || !(Number.isInteger(s) && s >= -1 && s < KOL.length)) return; const g = q.g; if (s < 0) for (let i = 1; i <= KOL.length; i++) { const t = (q.k + i) % KOL.length; if (!g.kol[t]) { s = t; break; } } if (s < 0 || g.kol[s]) return; g.kol[q.k] = null; g.kol[s] = u; q.k = s; if (s === 1 || s === 2) g.K[s - 1].nT = Date.now(); if (!g.kol[0]) { g.g = 0; g.d = 0; } this.otur(u); this.koltuk(g); }
  otur(u) { const { g, k } = u.gm, K = KOL[k], [x, z] = this.yerel(g, K[0], K[2]); u.x = x; u.z = z; u.y = K[1] - this.cokme(g); u.hak = 40; u.hx = Math.sin(g.yaw) * g.v; u.hz = Math.cos(g.yaw) * g.v; u.yHak = 12; u.hava = 0; u.sipT = null; }
  cokme(g) { return g.hal === 1 ? Math.min(7, Math.pow(Math.max(0, this.M.t - g.bt - 4) / 41, 1.6) * 16) : 0; }
  // inen iskeleye ya da rıhtıma adım atabiliyorsa oraya, yoksa bordanın dibinden suya iner
  in(u, neden) { const q = u.gm; if (!q) return; const { g, k } = q, M = this.M, H = this.H0; u.gm = null; if (g.kol[k] === u) g.kol[k] = null; if (!k) { g.g = 0; g.d = 0; } let en = null; if (neden !== 'bat') for (const z of [-13, -17, -20, -8, 0, 8, 14, -25]) for (const s of [1, -1]) for (const d of [1, 2.5, 4, 5.5, 7]) { const [x, y] = this.yerel(g, s * (yari(z) + d), z), t = H.zemin(x, y, 4); if (t > .2 && t < 3.6 && !H.engel(x, y, .4, t) && !this.L.some(o => o !== g && o.hal !== 2 && this.uzak(o, x, y) < .6)) { const p = d + Math.abs(z + 15) * .05; if (!en || p < en[3]) en = [x, t, y, p]; } }
    if (!en) { const s = KOL[k][0] < 0 ? -1 : KOL[k][0] > 0 ? 1 : Math.random() < .5 ? 1 : -1, z = sin(KOL[k][2], -22, 14), [x, y] = this.yerel(g, s * (yari(z) + 1.4), z); en = [x, -1.2, y]; } u.x = en[0]; u.y = en[1]; u.z = en[2]; u.hak = 40; u.yHak = 12; u.sipT = null; u.gec.length = 0; if (u.al && !u.bot) M.yolla(u, { k: 'gmI', i: g.i, x: y2(u.x), y: y2(u.y), z: y2(u.z), n: neden }); this.koltuk(g); }
  // bayılan güverteye taşınır (arkadaşı kaldırabilsin), ölen gemiden düşer: mac.js aracIn çağırır
  dustu(u) { const q = u.gm; if (!q) return; if (u.al && u.dn && !q.g.hal) { if (KOL[q.k][3] === 2) return; const s = q.g.kol.findIndex((o, i) => !o && KOL[i][3] === 2); if (s >= 0) { q.g.kol[q.k] = null; q.g.kol[s] = u; if (!q.k) { q.g.g = 0; q.g.d = 0; } q.k = s; this.otur(u); this.koltuk(q.g); return; } } this.in(u, u.al ? 'dustu' : 'bat'); }
  korur(u, tur) { return !!u.gm && KOL[u.gm.k][3] === 1 && tur !== 'bolge' && !u.gm.g.hal; } // kulenin içindeki zırhın ardındadır; gemi batarsa o da yaralanır
  sus(u, m) { return !!u.gm && (m.k === 'bin' || m.k === 'obs' || m.k === 'hvn' || m.k === 'rkt' || m.k === 'al' || m.k === 'dus' || m.k === 'kale'); } // gemideyken yapılamayanlar

  // ---- kule: telefondan gelen açı, geçen süreye göre dönebileceği kadar kabul edilir
  nisan(u, a, e, now) { const q = u.gm; if (!q || KOL[q.k][3] !== 1 || q.g.hal || !say(a) || !say(e) || Math.abs(a) > AY.yon + .01 || e < AY.az - .01 || e > AY.en + .01) return null; const k = q.g.K[q.k - 1], en = AY.kdon * 1.15 * (sin((now - k.nT) / 1000, 0, .6) + .015); k.nT = now; k.a = sin(k.a + sin(a - k.a, -en, en), -AY.yon, AY.yon); k.e = sin(k.e + sin(e - k.e, -en, en), AY.az, AY.en); return k; }
  at(u, a, e, now) { const M = this.M, q = u.gm; if (!q || M.faz !== 'savas' || M.bitti || !u.al || u.dn) return false; const g = q.g, t = q.k - 1, k = this.nisan(u, a, e, now); if (!k) return false; if (k.n <= 0 || M.t < k.hz) { this.muh(g, t, u); return false; }
    const T = KULE[t], A = []; k.hz = M.t + AY.dol; for (const s of [1, -1]) { if (k.n <= 0) break; k.n--; const w = g.yaw + T.w + k.a + rnd(-AY.sap, AY.sap), el = k.e + rnd(-AY.sap, AY.sap) * .7, ce = Math.cos(el), dx = Math.sin(w) * ce, dy = Math.sin(el), dz = Math.cos(w) * ce, w0 = g.yaw + T.w + k.a, s0 = Math.sin(w0), c0 = Math.cos(w0), [kx, kz] = this.yerel(g, 0, T.z), x = kx + s0 * NAM.z + c0 * NAM.a * s + dx * NAM.L, z = kz + c0 * NAM.z - s0 * NAM.a * s + dz * NAM.L;
      const f = this.top.firlat({ i: g.i, by: u, t: s > 0 ? 0 : -.22, T: 30, g: AY.g, x0: x, y0: T.y + NAM.y + dy * NAM.L, z0: z, vx: dx * AY.v + Math.sin(g.yaw) * g.v, vy: dy * AY.v, vz: dz * AY.v + Math.cos(g.yaw) * g.v }); A.push([f.id, y2(f.x0), y2(f.y0), y2(f.z0), y2(f.vx), y2(f.vy), y2(f.vz)]); }
    u.atT = M.t; M.herkes({ k: 'gmA', i: g.i, ku: t, b: u.i, a: y3(k.a), e: y3(k.e), A, n: k.n }); this.muh(g, t); return true; }

  // ---- hasar
  // patlama noktası gövdeye yakınsa gemi yaralanır. Ateşkeste, korunan oyuncudan ve kendi arkadaşından hasar almaz
  patla(x, y, z, r, by, tur) { const M = this.M, n = VUR[tur]; if (!n || M.faz !== 'savas' || M.t < (M.ates || 0) || by && by.tk != null && YD.korumali(M, by)) return; for (const g of this.L) { if (g.hal || Math.abs(x - g.x) > 60 || Math.abs(z - g.z) > 60) continue; const R = Math.min(7, r * .8), d = this.uzak(g, x, z), h = y > 9 ? y - 9 : 0, q = Math.hypot(d, h); if (q > R || by && g.kol.some(u => u && (u === by || M.dost(u, by)))) continue; this.yara(g, n * (1 - q / R * .75), by); } }
  yara(g, n, by) { const M = this.M; g.can = Math.max(0, g.can - n); g.vurT = M.t; if (by && !by.bot) { M.yolla(by, { k: 'gmV', i: g.i, n: Math.round(n), c: Math.ceil(g.can / AY.can * 100) }); } if (g.can > 0) return; g.hal = 1; g.bt = M.t; g.g = g.d = 0; M.herkes({ k: 'gmB', i: g.i, b: by?.i ?? -1 }); M.ses(g.x, g.z, 700, -1);
    for (const u of [...g.kol]) if (u) { const dn = u.dn; this.in(u, 'bat'); if (u.al && !dn) M.hasar(u, 45, by && !M.dost(u, by) ? by : null, 'obus'); } this.yay(g); }

  // ---- yürüyüş
  yuru(g, dt) { const M = this.M, kpt = g.kol[0], can = g.can / AY.can, enH = AY.hiz * (can < .35 ? .6 : 1); let he = g.hal ? 0 : g.g >= 0 ? g.g * enH : g.g * AY.geri; if (Math.abs(g.v) < .02 && !he && Math.abs(g.w) < .002) { g.v = 0; g.w = 0; g.sig = this.sigMi(g, 0); return false; }
    const yon = he < 0 || !he && g.v < 0 ? -1 : 1, yol = Math.abs(he) > .1 || Math.abs(g.v) > .3 ? this.onu(g, yon) : 75, sinir = Math.sqrt(2 * AY.fren * .8 * Math.max(0, yol - 1.5)) + .15; g.sig = this.sigMi(g, yol); if (Math.abs(he) > sinir) he = sinir * yon; const fk = he - g.v, iv = Math.abs(he) < Math.abs(g.v) || he * g.v < 0 ? AY.fren * (Math.abs(g.v) > sinir ? 1.6 : 1) * (kpt || g.g ? 1 : .5) : AY.iv * (1 - Math.abs(g.v) / (AY.hiz * 1.25)); g.v += sin(fk, -iv * dt, iv * dt);
    const hw = -g.d * AY.don * sin(g.v / 4.2, -1, 1); g.w += (hw - g.w) * Math.min(1, dt * .7); if (g.w || g.v) { const w = g.yaw + g.w * dt, x = g.x + Math.sin(w) * g.v * dt, z = g.z + Math.cos(w) * g.v * dt, e = this.takil(g, g.x, g.z, g.yaw);
      if (this.izin(g, e, x, z, w)) { g.x = x; g.z = z; g.yaw = w; } else if (this.izin(g, e, x, z, g.yaw)) { g.x = x; g.z = z; g.w *= -.1; } else { if (Math.abs(g.v) > 3.5) this.carpti(g); g.v *= Math.abs(g.v) > .6 ? -.12 : 0; if (this.izin(g, e, g.x, g.z, w)) g.yaw = w; else g.w = 0; } } return true; }
  izin(g, e, x, z, w) { const t = this.takil(g, x, z, w); return t <= 0 || t < e - 1e-4; }
  sigMi(g, yol) { return g.kol[0] && yol && yol < 40 ? 1 : 0; }
  carpti(g) { if (this.M.t - (g.crT || -9) < 2) return; g.crT = this.M.t; this.M.yayin3({ k: 'gmC', i: g.i }, g.x, g.z, 500); if (!g.hal && this.M.t > (this.M.ates || 0)) { g.can = Math.max(1, g.can - 120); g.canY = -1; } }

  adim(dt) { const M = this.M, t = M.t, tik = M.tik; if (this.top.uc.length) this.top.ucus(dt); for (const g of this.L) {
      if (g.hal === 1) { g.v *= Math.exp(-dt * .25); this.yuru(g, dt); if (t - g.bt > AY.bat) { g.hal = 2; this.yay(g); } else if (tik % 6 === 0) this.yay(g); continue; }
      if (g.hal === 2) { if (t - g.bt > AY.geriSn && tik % 12 === 0 && this.yerBos(g)) this.sifirla(g); continue; }
      let dolu = 0; for (const u of [...g.kol]) { if (!u) continue; if (!u.al || u.terk || u.gm?.g !== g || M.faz !== 'savas') { if (u.gm?.g === g) this.in(u, 'bat'); else g.kol[g.kol.indexOf(u)] = null; continue; } if (!u.conn && !u.bot && Date.now() - (u.kopT || Date.now()) > 25000) { this.in(u); continue; } dolu = 1; }
      if (dolu) g.bosT = t; const yurudu = this.yuru(g, dt); for (const u of g.kol) if (u) this.otur(u);
      const yuva = Math.hypot(g.x - g.x0, g.z - g.z0) < 50 && Math.abs(g.v) < .5; if (yuva && tik % 12 === 0) { if (t - g.vurT > 20 && g.can < AY.can) g.can = Math.min(AY.can, g.can + AY.tamir); if (t - g.dolT > 5) { g.dolT = t; g.K.forEach((k, i) => { if (k.n < AY.mermi) { k.n = Math.min(AY.mermi, k.n + 2); this.muh(g, i); } }); } } // bağlama yerinde cephane alır, onarılır
      if (!dolu && !yuva && t - g.bosT > AY.bos && tik % 12 === 0 && this.yerBos(g) && !M.gercek.some(u => u.al && Math.hypot(u.x - g.x, u.z - g.z) < 120)) { this.sifirla(g); continue; }
      const c = Math.ceil(g.can / AY.can * 100); if (yurudu ? tik % 3 === 0 : c !== g.canY && tik % 3 === 0 || g.sonYur || tik % 75 === g.i) this.yay(g); g.canY = c; g.sonYur = yurudu;
      if (tik % 3 === 0) g.K.forEach((k, i) => { const q = Math.round(k.a * 300) * 1000 + Math.round(k.e * 300); if (q !== k.yay) { k.yay = q; M.yayin3({ k: 'gmN', i: g.i, ku: i, a: y3(k.a), e: y3(k.e) }, g.x, g.z, 900); } }); } }
  yerBos(g) { return !this.L.some(o => o !== g && o.hal !== 2 && Math.hypot(o.x - g.x0, o.z - g.z0) < 70) && !this.M.birim.some(u => u.al && !u.gm && Math.hypot(u.x - g.x0, u.z - g.z0) < 40 && u.y < 1 && this.H0.suda(u.x, u.z)); }
  sifirla(g) { Object.assign(g, { x: g.x0, z: g.z0, yaw: g.w0, v: 0, w: 0, g: 0, d: 0, can: AY.can, hal: 0, bt: 0, sig: 0, bosT: this.M.t }); for (const k of g.K) Object.assign(k, { a: 0, e: 4 * D2, n: AY.mermi, hz: 0 }); this.M.herkes({ k: 'gmG', i: g.i, p: this.konum(g) }); }

  // {k:'gm', is}: bin (i, s), in, kol (s), sur (g gaz, d dümen), nis (y, u), at (y, u)
  mesaj(u, m, now) { if (m.is === 'bin') { if (now - (u.gmB || 0) < 300) return; u.gmB = now; return this.bin(u, m.i, m.s); } const q = u.gm; if (!q) return; if (m.is === 'in') { if (!u.dn) this.in(u); } else if (m.is === 'kol') { if (now - (u.gmB || 0) < 250) return; u.gmB = now; this.kolDegis(u, m.s); }
    else if (m.is === 'sur') { if (q.k || q.g.hal || u.dn || !say(m.g) || !say(m.d)) return; q.g.g = sin(m.g, -1, 1); q.g.d = sin(m.d, -1, 1); } else if (m.is === 'nis') { if (now - (u.gmN || 0) < 60) return; u.gmN = now; this.nisan(u, m.y, m.u, now); } else if (m.is === 'at') this.at(u, m.y, m.u, now); }
}
function kutuIsin(K, ox, oy, oz, dx, dy, dz, en) { let t0 = 0, t1 = en; for (const [o, d, a, b] of [[ox, dx, K[0], K[1]], [oy, dy, K[2], K[3]], [oz, dz, K[4], K[5]]]) { if (Math.abs(d) < 1e-8) { if (o < a || o > b) return en; continue; } let u = (a - o) / d, v = (b - o) / d; if (u > v) { const w = u; u = v; v = w; } if (u > t0) t0 = u; if (v < t1) t1 = v; if (t0 > t1) return en; } return t0; }
// "basamak×adet" dizisini açar (basamak 0–9 yarım metre; adet 36 tabanında, yoksa 1)
function derinlik(G) { if (G._d) return G._d; const d = new Uint8Array(G.n * G.n); let i = 0; for (const q of G.D.split(',')) { const n = q.length > 1 ? parseInt(q.slice(1), 36) : 1; d.fill(+q[0], i, i + n); i += n; } Object.defineProperty(G, '_d', { value: d, enumerable: false }); return d; }
// yalnız Çanakkale maçı (arenada yok); haritada yer yoksa gemi de yoktur
function kur(M) { M.gemi = null; if (M.hr !== 'canakkale' || M.AY) return; const G = M.H.GEMI15; if (G?.L?.length && G.D) M.gemi = new Gemiler(M, G); }
module.exports = { AY, KOL, KULE, NAM, KUTU, VUR, kur, Gemiler, derinlik, yari };
