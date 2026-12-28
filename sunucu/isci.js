// SON CEPHE – maç işçisi: maçlar bu iş parçacığında hesaplanır; ana işlem yalnız bağlantı, hesap ve sağlık yanıtı verir (yonetici.js).
'use strict';
const { parentPort: P, workerData: D } = globalThis.__isciIc || require('worker_threads'), { Maclar, hazir } = require('./mac.js');
const NABIZ = new Int32Array(D.nabiz), bag = new Map(), yetki = new Map(); let O = [], sonOzet = 0, durumNo = '', kirli = false, uyelik = new Map();
const iz = globalThis.__scIz = { is: '', mac: 0, m: null }; // donma kaydında "o anda ne yapılıyordu" bilgisi

// ana işlemdeki gerçek bağlantının bu taraftaki karşılığı: gönderilenler sırayla toplanır, tek pakette yollanır
class Bag { constructor(q) { this.cid = q.cid; this.gid = q.gid; this.gz = q.gz; this.kisi = q.kisi; this.hesap = { gid: q.gid }; this.mac = null; this.birim = null; this.son = ''; const b = this;
  this.ws = { readyState: 1, bufferedAmount: 0, send(v) { if (typeof v === 'string') { const s = O.at(-1); if (s && s[0] === 0 && s[2] === v) s[1].push(b.cid); else O.push([0, [b.cid], v]); } else O.push([1, b.cid, new Uint8Array(v)]); } }; bag.set(q.cid, this); yetki.set(q.gid, [q.ozel]); } }

const S = new Maclar({ gunluk: t => O.push([8, t]), sonucYaz: () => null, ozelYetki: g => yetki.get(g)?.[0], basladi: m => O.push([4, m.gercek.map(u => [u.gid, u.tk]), m.mod]), macBitti: m => O.push([5, m.id, m.takim.map(t => t.id)]) });
clearInterval(S.zar); S.enCok = 99; S.seyBitti = b => { if (bag.get(b.cid) === b) bag.delete(b.cid); O.push([11, b.cid, b.sNo]); };
// maç sonucu: hesap dosyası ana işlemdedir; istatistiği o yazar ve oyuncuya o gönderir
S.sonYolla = (m, u, s, ek) => O.push([2, u.gid, u.conn ? u.conn.cid : 0, { ...s }, ek]);
S.takimYolla = (A, L, tur) => O.push([12, A.map(c => c.cid), L, tur]); // takımın sayıları (sonuc57.js): rütbeleri ana işlem ekler

function durumBak() { // bağlantı → maç/takım ve "süren maçı var mı" bilgisi değiştiyse ana işleme bildir
  for (const b of bag.values()) { const s = b.mac ? b.mac.id + ':' + b.birim.tk : ''; if (s !== b.son) { b.son = s; O.push([3, b.cid, b.mac ? { id: b.mac.id, mod: b.mac.mod, hr: b.mac.hr, tk: b.birim.tk } : null]); if (!b.mac) bag.delete(b.cid); } }
  const y = new Map(); for (const m of S.L) if (!m.bitti) for (const u of m.gercek) if (!u.terk && !(u.sonuc && !u.al && m.takim[u.tk]?.bitti)) y.set(u.gid, m.id + ':' + m.faz + ':' + m.mod + ':' + m.hr);
  for (const [g, v] of y) if (uyelik.get(g) !== v) { const [id, faz, mod, hr] = v.split(':'); O.push([6, g, { id: +id, faz, mod, hr }]); } for (const g of uyelik.keys()) if (!y.has(g)) { O.push([6, g, null]); if (![...bag.values()].some(b => b.gid === g)) yetki.delete(g); } uyelik = y; }
function gonder() { if (O.length) { P.postMessage(O); O = []; } }

const ISLE = {
  gir([rid, L, mod, doldur, hr, id, yeniId, kat]) { if (L.some(q => bag.get(q.cid)?.mac)) return O.push([9, rid, 0]); let m = id ? S.L.find(q => q.id === id) : null; if (id ? !m?.yerVar(L.length) : false) return O.push([9, rid, 0]); if (!m) { S.bekKat = kat > 1 && kat <= 2 ? kat : 1; m = S.ac(mod, hr, yeniId); } m.kat(L.map(q => new Bag(q)), doldur); m.hemen?.(); O.push([9, rid, m.id]); },
  // oda maçı (oda.js): takımlar hazır gelir, dışarıdan kimse giremez. G: [[takım no, [oyuncu…]]…]
  oda([rid, G, mod, hr, id, ayar]) { if (G.some(([, L]) => L.some(q => bag.get(q.cid)?.mac))) return O.push([9, rid, 0]); const m = S.ac(mod, hr, id, ayar); for (const [tk, L] of G) m.kat(L.map(q => new Bag(q)), false, tk); m.hemen?.(); O.push([9, rid, m.id]); },
  bagla([rid, q, birak]) { const s = S.bul(q.gid); if (!s) return O.push([9, rid, 0]); if (s.u.conn) { const e = s.u.conn; if (e.cid !== q.cid) { bag.delete(e.cid); O.push([3, e.cid, null]); } } const b = new Bag(q); S.bagla(b, s); if (birak) s.m.ayril(s.u); else s.m.basla(s.u, 1); O.push([9, rid, s.m.id]); },
  // lobiden arkadaşının maçını izleme
  seyret([rid, q, gid, sNo]) { const s = S.bul(gid); if (!s || bag.get(q.cid)?.mac) return O.push([9, rid, 0]); const e = bag.get(q.cid); if (e?.sey) e.seyMac.seyBirak(e.sey); if (s.m.faz === 'bekle') return O.push([9, rid, 2]); const b = new Bag(q); b.sNo = sNo; if (!s.m.seyret(b, s.u)) { bag.delete(q.cid); return O.push([9, rid, 0]); } O.push([9, rid, 1]); },
  terk([rid, gid]) { const s = S.bul(gid); if (s) s.m.ayril(s.u); O.push([9, rid, 1]); },
  m([cid, m, now, y]) { const b = bag.get(cid); if (b?.sey) return b.seyMac.mesaj(b.sey, m, now); if (!b?.mac) return; if (y) yetki.set(b.gid, y); iz.m = m; iz.mac = b.mac.id; b.mac.mesaj(b.birim, m, now); iz.m = null; },
  b([cid, v, now]) { const b = bag.get(cid); if (b?.mac) { iz.mac = b.mac.id; b.mac.durumAl(b.birim, Buffer.from(v.buffer, v.byteOffset, v.byteLength), now); } },
  kopan([cid, yumusak]) { const b = bag.get(cid); if (!b) return; b.ws.readyState = 3; b.yumusak = yumusak; if (b.sey) b.seyMac.seyBirak(b.sey); if (b.mac) S.kopan(b); bag.delete(cid); },
  tampon([cid, n]) { const b = bag.get(cid); if (b) b.ws.bufferedAmount = n; },
  takil([ms]) { if (!D.deneme) return; const t = Date.now(); iz.m = 'deneme'; while (Date.now() - t < ms); }, // yalnız donma denemesi (DONMA_DENEME=1)
};
let hataT = 0, hataN = 0;
P.on('message', L => { NABIZ[0]++; let durum = false; for (const q of L) { const k = q.shift(); iz.is = k; if (k !== 'b' && k !== 'tampon') durum = true; try { ISLE[k](q); } catch (e) { const s = Date.now(); if (s - hataT > 60000) { hataT = s; hataN = 0; } if (++hataN <= 10) console.error('maç işçisi', k, e?.stack || e); /* dakikada en çok 10 kayıt: bozuk istemci günlüğü dolduramasın */ if (k === 'gir' || k === 'oda' || k === 'bagla' || k === 'terk' || k === 'seyret') O.push([9, q[0], 0]); } } iz.is = ''; if (durum) durumBak(); gonder(); NABIZ[0]++; });

// maç adımı. Bekçi takılan bir adımı kestiyse "isliyor" dolu kalır: o maç onarılır, üst üste olursa puansız kapatılır.
let isliyor = null, tur = 0;
function adim() { NABIZ[0]++; const a = performance.now(); if (isliyor) { const m = isliyor; isliyor = null; if (!m.bitti) { m.hata = (m.hata || 0) + 6; const n = m.onar(true); S.gunluk(`maç ${m.id}: takılan adım kesildi, maç sürüyor (onarılan ${n})`); if (m.hata > 20) m.kapat('hata'); } }
  tur++; for (const m of [...S.L]) { isliyor = m; iz.is = 'adim'; iz.mac = m.id; try { if (tur % 25 === 0) { const n = m.onar(); if (n) S.gunluk(`maç ${m.id}: geçersiz konum onarıldı (${n})`); } m.adim(Date.now()); } catch (e) { console.error('maç hatası', m.id, e); if ((m.hata = (m.hata || 0) + 1) > 20) m.kapat('hata'); } } isliyor = null; iz.is = '';
  const s = performance.now() - a; S.sure = s; S.yukO += (s / 80 - S.yukO) * .02; S.enUzun = Math.max(S.enUzun * .999, s); durumBak(); const n = Date.now(); if (n - sonOzet > 1000) { sonOzet = n; O.push([7, { ...S.ozet(), giden: S.giden, bellekMB: Math.round(process.memoryUsage().heapUsed / 1e6) }]); } gonder(); NABIZ[0]++; setTimeout(ara, 40); }
function ara() { if (isliyor) return; NABIZ[0]++; iz.is = 'ara'; S.hizli(); iz.is = ''; gonder(); }
hazir.then(() => { setInterval(adim, 80); P.postMessage([[10]]); });
