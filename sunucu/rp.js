// SON CEPHE – Royale Pass (RP): sezon saati, satın alma, görev ilerlemesi, seviye ödülleri ve sezon sonu. Tablolar rp_veri.js'te.
// Tek doğru kaynak burasıdır: seviye, puan, görev ve ödül sunucuda hesaplanır; telefondan yalnız "şunu almak istiyorum" isteği gelir. UC bakiyesi tek yerde durur (sans.js › a.sans.uc).
// Bütün işlemler await'sizdir: UC düşme ile RP açma aynı adımda biter ve aynı dosyaya birlikte yazılır; aynı anda gelen iki istek iki kez para çekemez.
// Sezonu yalnız sunucunun sahibi başlatır: node yetki.js rp baslat (veri/rp_sezon.json). Dosya yoksa RP kapalıdır.
// Hesap kaydı (a.rp): { no: sezon, p: toplam RP, pr: premium, pt: satın alma zamanı, pn: satın alma isteğinin numarası, au/ap: alınmış ücretsiz/premium seviyeler, i: {görev anahtarı: ilerleme}, gt: puanı alınmış görevler, gd: bugünün günü,
//   n: { gun: giriş günü sayısı, sg: son giriş günü, g: tamamlanan günlük, h: tamamlanan haftalık }, bl: verilmiş son gün uyarısı, sa: UC ile alınan seviye sayısı, su: bunlara harcanan UC, sn: son seviye alımlarının [istek numarası, adet] listesi }. Geçmiş sezonlar: a.rpg. Sezon sonunda teslim edilenler: a.rpt (oyuncu görünce silinir).
'use strict';
const fs = require('fs'), path = require('path'), KDM = require('./kademe.js'), { gunNo } = require('./sans.js'), { SEZONLAR } = require('./rp_veri.js');
const GUN = 86400000, TR = 3 * 3600000, UYARI = [1, 3, 7], sayi = v => Number.isFinite(v) && v > 0 ? v : 0, gunBasi = t => gunNo(t) * GUN - TR, SIFIR = 3 * 3600000; // Türkiye gününün 00.00'ı; sezon o günün 03.00'ünde döner (rütbe sezonu da aynı anda, rank.js)
const dosya = veri => path.join(veri, 'rp_sezon.json');
const oku = veri => { try { const s = JSON.parse(fs.readFileSync(dosya(veri), 'utf8')); return Number.isInteger(s?.no) && s.bas > 0 && s.bit > s.bas ? { ...s, bit: gunBasi(s.bit) === s.bit ? s.bit + SIFIR : s.bit } /* 149.0-2'den önce başlatılan sezon 00.00'da biterdi */ : null; } catch (e) { if (e.code !== 'ENOENT') console.error('rp_sezon.json okunamadı', e.message); return null; } };
// yeni sezon: hemen değilse bir sonraki gece 03.00'te (Türkiye) başlar, 'gun' gün sonra yine gece 03.00'te biter. Süren sezonun üstüne yazılmaz.
function baslat(veri, { hemen, now = Date.now(), no } = {}) { const s = oku(veri); if (s && now < s.bit) return { hata: `${s.no}. sezon sürüyor, bitmeden yenisi başlatılamaz` }; const n = no || (s ? s.no + 1 : 1), V = SEZONLAR[n]; if (!V) return { hata: `${n}. sezonun tablosu rp_veri.js'te yok` };
  const ilk = hemen || now < gunBasi(now) + SIFIR ? gunBasi(now) : gunBasi(now) + GUN, y = { no: n, bas: hemen ? now : ilk + SIFIR, ilk, bit: ilk + V.gun * GUN + SIFIR }, f = dosya(veri), t = f + '.tmp'; fs.writeFileSync(t, JSON.stringify(y), { mode: 0o640 }); fs.renameSync(t, f); return { s: y }; }

class Rp {
  // C: H, SANS, acik (gid → bağlantı), send, gunluk(metin), saat() (yalnız testte değiştirilir)
  constructor(veri, C) { this.veri = veri; this.C = C; this.saat = C.saat || Date.now; this.s = null; this.mt = -1; this.gunSon = 0; this.goc(); this.bak(); this.z = setInterval(() => { try { this.bak(); } catch (e) { console.error('rp', e); } }, +process.env.RP_BAK_MS || 5000); this.z.unref?.(); }
  // açılışta bir kez: ödül tablosu sezon sürerken değiştiyse alınmış seviyelerin bugünkü eşyaları hesaba yazılır (UC yeniden verilmez). Oyundan kalkan saçın hakkı, yerine gelen Buz Perisi kıyafetine çevrilir
  goc() { for (const a of this.C.H.gid?.values?.() || []) { const p = a.prof, r = a.rp, O = SEZONLAR[r?.no]?.odul, L = []; if (Array.isArray(p?.hk) && p.hk.includes('y.sac.kelebek')) { p.hk = p.hk.filter(k => k !== 'y.sac.kelebek'); L.push('y.kostum.buzperisi'); this.C.H.kirli.add(a); } if (O && a.sfRp !== r.no /* eşyası sıfırlanan hesaba bu sezonun eski ödülleri geri yazılmaz (esyasifir.js) */) for (const [T, S] of [[O.U, r.au], [O.P, r.ap]]) for (const i of S || []) if (T[i] && !T[i].uc) L.push(...T[i].k); if (L.length && KDM.hakEkle(a.prof ||= {}, L).length) this.C.H.kirli.add(a); } }
  // düzenli bakım: sezon dosyası değiştiyse okunur, sezon bittiyse teslim yapılır, gün uyarıları ve gün değişimi çevrim içi oyunculara bildirilir
  bak(now = this.saat()) { let mt = 0; try { mt = fs.statSync(dosya(this.veri)).mtimeMs; } catch {} if (mt !== this.mt) { this.mt = mt; const e = this.s?.no, y = mt ? oku(this.veri) : null; this.s = y && SEZONLAR[y.no] ? { ...y, ilk: y.ilk || gunBasi(y.bas) } : null; if (this.s && this.s.no !== e) this.C.gunluk?.(`RP ${this.s.no}. sezon: ${new Date(this.s.bas).toISOString()} – ${new Date(this.s.bit).toISOString()}`); }
    const once = this.sonD, d = this.durum(now), acildi = d === 'acik' && !!once && once !== 'acik'; this.sonD = d; if (!this.s) return; // acildi: sezon sunucu çalışırken başladı, açık oyunlara haber verilir
    if (d === 'bitti' && this.bitirilen !== this.s.no) { this.bitirilen = this.s.no; this.sezonBitir(now); }
    const g = gunNo(now), yeniGun = this.gunSon && g !== this.gunSon; this.gunSon = g; if (d === 'acik') for (const c of this.C.acik.values()) if (c.hesap) { if (yeniGun || acildi) { this.girdi(c.hesap, now); this.C.send(c, { t: 'rp', k: 'gun' }); } this.uyar(c, now); } }
  durum(now = this.saat()) { return !this.s ? 'yok' : now < this.s.bas ? 'bekliyor' : now < this.s.bit ? 'acik' : 'bitti'; }
  get V() { return this.s && SEZONLAR[this.s.no]; }
  gunSira(now) { return Math.min(this.V.gun, gunNo(now) - gunNo(this.s.ilk) + 1); } // sezonun kaçıncı günü (1…30); son gece 00.00–03.00 arası son günden sayılır
  // rütbe sezonunun bağlanacağı bitiş (rank.js): sezon bekliyor ya da açıksa
  sezonBit(now = this.saat()) { const s = oku(this.veri); return s && SEZONLAR[s.no] && now < s.bit ? { bit: s.bit, gun: SEZONLAR[s.no].gun } : null; }

  // ---- oyuncunun kaydı. Önceki sezonun kaydı kapanmadan yenisi açılmaz
  al(a, now = this.saat()) { let r = a.rp; if (r && this.s && r.no !== this.s.no) { this.kapat(a, r); r = null; } if (!r) { if (this.durum(now) !== 'acik') return null; r = a.rp = { no: this.s.no, p: 0, au: [], ap: [], i: {}, gt: [], n: { gun: 0, sg: 0, g: 0, h: 0 } }; this.C.H.kirli.add(a); } if (this.durum(now) === 'acik') this.gunDon(a, r, now); return r; }
  yaz(a) { a.t = Date.now(); this.C.H.kirli.add(a); this.C.H.yazSimdi(a); }
  seviye(r) { return Math.min(this.Vno(r.no).enSv, Math.floor(sayi(r.p) / this.Vno(r.no).svRp)); }
  Vno(no) { return SEZONLAR[no]; }

  // ---- görevler: { k: anahtar, o: olay, h: hedef, ad, ac, rp }
  // günün beş görevi yalnız sezon numarasına ve gün sırasına bağlıdır: herkeste aynıdır, sunucu yeniden başlasa da değişmez
  gunun(no, gun) { const V = this.Vno(no), L = [], olay = new Set(); V.gunluk.forEach((K, j) => { const n = K.L.length; let i = ((gun - 1) + j * 3 + (no - 1) * 5) % n; for (let q = 0; q < n && olay.has(K.L[i][0]); q++) i = (i + 1) % n; const x = K.L[i]; olay.add(x[0]); L.push({ k: `g${gun}.${j}`, o: x[0], h: x[1], ad: x[2], ac: x[3], rp: K.rp }); }); return L; }
  hafta(no, h) { return this.Vno(no).haftalik[h].map((x, j) => ({ k: `h${h + 1}.${j}`, o: x[0], h: x[1], ad: x[2], ac: x[3], rp: x[4] })); }
  sezon(no) { return this.Vno(no).sezon.map((x, j) => ({ k: `s.${j}`, o: x[0], h: x[1], ad: x[2], ac: x[3], rp: x[4] })); }
  acikGorev(no, gun) { const V = this.Vno(no), L = gun >= 1 && gun <= V.gun ? this.gunun(no, gun) : []; V.haftaGun.forEach((g, h) => { if (gun >= g) L.push(...this.hafta(no, h)); }); return [...L, ...this.sezon(no)]; }
  deger(r, x) { if (x.o === 'gunGiris') return r.n.gun; if (x.o === 'gunluk') return r.n.g; if (x.o === 'haftalik') return r.n.h; const v = r.i[x.k]; return Array.isArray(v) ? v.length : sayi(v); }
  bitti(r, x) { return this.deger(r, x) >= x.h; }
  // yeni güne geçiş: dünün bitmiş ama alınmamış görevlerinin puanı kaybolmaz, kendiliğinden yazılır; sonra dünün ilerlemesi silinir
  gunDon(a, r, now) { const g = this.gunSira(now); if (r.gd === g) return; if (r.gd >= 1) { for (const x of this.gunun(r.no, r.gd)) if (this.bitti(r, x) && !r.gt.includes(x.k)) r.p += x.rp; const on = `g${r.gd}.`; for (const k of Object.keys(r.i)) if (k.startsWith(on)) delete r.i[k]; r.gt = r.gt.filter(k => !k.startsWith(on)); } r.gd = g; this.C.H.kirli.add(a); }
  // olay ekler. E: { olay: sayı ya da bölge adları }. Yeni biten görevleri döndürür
  isle(a, r, E, now) { const L = this.acikGorev(r.no, this.gunSira(now)), once = new Set(L.filter(x => this.bitti(r, x)).map(x => x.k)); for (const x of L) { const v = E[x.o]; if (!v || once.has(x.k)) continue; if (Array.isArray(v)) { const y = r.i[x.k] = Array.isArray(r.i[x.k]) ? r.i[x.k] : []; for (const b of v) if (y.length < x.h && !y.includes(b)) y.push(b); if (!y.length) delete r.i[x.k]; } else if (v > 0) r.i[x.k] = Math.min(x.h, sayi(r.i[x.k]) + v); }
    const yeni = [], say = on => { for (const x of L) if (x.k[0] === on && !once.has(x.k) && this.bitti(r, x)) { once.add(x.k); yeni.push(x); if (on === 'g') r.n.g++; else if (on === 'h') r.n.h++; } }; say('g'); say('h'); say('s'); this.C.H.kirli.add(a); return yeni; } // önce günlük ve haftalık sayılır: "50 günlük görev" sezon görevi aynı anda ilerler
  // oyuna giriş ve gün dönümünde: günde bir kez
  girdi(a, now = this.saat()) { const r = this.al(a, now); if (!r || this.durum(now) !== 'acik') return []; const g = gunNo(now); if (r.n.sg >= g) return []; r.n.sg = g; const L = this.acikGorev(r.no, this.gunSira(now)).filter(x => x.o === 'gunGiris' && !this.bitti(r, x)); r.n.gun++; return [...this.isle(a, r, { giris: 1 }, now), ...L.filter(x => this.bitti(r, x))]; }
  // maç sonucu (server.js › sonucYaz). s maç sunucusundan gelir; özel oda sayılmaz. Telefona yalnız biten görevlerin adı gider (s.rpB)
  mac(a, s, now = this.saat()) { const q = s.rp; delete s.rp; if (s.oda || this.durum(now) !== 'acik') return; const r = this.al(a, now); if (!r) return; const bir = b => b ? 1 : 0, tam = !s.terk && !s.puansiz && (sayi(s.surv) >= 60 || s.won), buyuk = tam && !s.arena, E = { mac: bir(tam), takimMac: bir(tam && s.boy > 1), ilk10: bir(buyuk && s.place <= 10 && s.takim > 10), ilk5: bir(buyuk && s.place <= 5 && s.takim > 5), galibiyet: bir(s.won && !s.puansiz), rakip: sayi(s.kills), hasar: sayi(s.dmg), kaldir: sayi(s.kal), sure: sayi(s.surv) };
    if (q) { E.kafa = sayi(q.kf); E.yaya = sayi(q.ya); E.kos = sayi(q.ko); E.arac = sayi(q.ar); E.esya = sayi(q.es); E.silah = sayi(q.si); E.saglik = sayi(q.sa); E.inis = sayi(q.in); E.bolge = Array.isArray(q.bl) ? q.bl.map(b => (s.hr || '') + ':' + b) : []; for (const g in q.sl) E['s:' + g] = sayi(q.sl[g]); }
    const y = this.isle(a, r, E, now); if (y.length) s.rpB = y.map(x => [x.ad, x.rp]); return y; }

  // ---- görev puanı alma
  gorevAl(a, k, now = this.saat()) { const r = this.al(a, now); if (this.durum(now) !== 'acik' || !r) return { hata: ['kapali', 'RP sezonu açık değil'] }; const L = this.acikGorev(r.no, this.gunSira(now)).filter(x => (k === '*' || x.k === k) && !r.gt.includes(x.k)); if (k !== '*' && !L.length) return { hata: ['alindi', 'Bu görevin ödülü alınmış ya da süresi dolmuş'] }; const B = L.filter(x => this.bitti(r, x)); if (!B.length) return { hata: ['bitmedi', k === '*' ? 'Alınacak görev ödülü yok' : 'Görev henüz tamamlanmadı'] };
    const once = this.seviye(r); let t = 0; for (const x of B) { r.gt.push(x.k); t += x.rp; } r.p += t; this.yaz(a); return { rp: t, sv0: once, sv: this.seviye(r) }; }

  // ---- satın alma: bakiye → sezon → daha önce alınmış mı → UC düş → premium aç; hepsi tek adım, tek dosya yazımı
  satin(a, no, now = this.saat()) { if (typeof no !== 'string' || !/^[\w-]{8,40}$/.test(no)) return { hata: ['is', 'Geçersiz satın alma isteği'] }; const r = this.al(a, now); if (this.durum(now) !== 'acik' || !r) return { hata: ['kapali', 'RP sezonu açık değil'] }; if (r.pr) return r.pn === no ? { ayni: 1 } : { hata: ['var', 'Bu sezonun RP’sini zaten aldın'] }; // aynı istek yeniden gelirse (yanıt yolda kaybolmuştur) para çekilmeden aynı sonuç döner
    const S = this.C.SANS.al(a), f = this.V.fiyat; if (S.uc < f) return { hata: ['uc', `Yetersiz UC. RP için ${f} UC gerekli, bakiyen ${S.uc} UC.`] }; S.uc -= f; r.pr = 1; r.pt = now; r.pn = no; r.pu = f; this.yaz(a); this.C.gunluk?.(`RP satın alındı: sezon ${r.no}, ${a.gid}, ${f} UC`); return { yeni: 1 }; }

  // ---- UC ile seviye atlama: her seviye svUc UC, puanı svRp kadar artırır; o anki yarım seviye puanı korunur. Görevler tamamlanmış sayılmaz, sonra yapılan görevin puanı yine eklenir.
  // RP açılmadan da alınır: yalnız ücretsiz sıranın ödülleri açılır, RP sonradan açılınca o seviyeye kadarki premium ödüller de alınabilir. Ödüller kendiliğinden değil, "al" isteğiyle verilir.
  // no: istek numarası. Yanıt yolda kaybolup aynı numara yeniden gelirse ikinci kez UC çekilmez
  seviyeSatin(a, n, no, now = this.saat()) { if (typeof no !== 'string' || !/^[\w-]{8,40}$/.test(no)) return { hata: ['is', 'Geçersiz satın alma isteği'] }; const r = this.al(a, now); if (this.durum(now) !== 'acik' || !r) return { hata: ['kapali', 'RP sezonu açık değil'] }; const e = (r.sn ||= []).find(x => x[0] === no), sv0 = this.seviye(r); if (e) return { ayni: 1, n: e[1], sv: sv0 };
    const V = this.V, kalan = V.enSv - sv0; if (!Number.isInteger(n) || n < 1) return { hata: ['adet', 'Kaç seviye alacağını seç'] }; if (!kalan) return { hata: ['son', `Zaten ${V.enSv}. seviyedesin`] }; if (n > kalan) return { hata: ['adet', `En çok ${kalan} seviye alabilirsin`] };
    const S = this.C.SANS.al(a), f = n * V.svUc; if (S.uc < f) return { hata: ['uc', `Yetersiz UC. ${n} seviye için ${f} UC gerekli, bakiyen ${S.uc} UC.`] }; S.uc -= f; r.p += n * V.svRp; r.sa = sayi(r.sa) + n; r.su = sayi(r.su) + f; r.sn = [...r.sn, [no, n]].slice(-8); this.yaz(a); this.C.gunluk?.(`RP seviye alındı: sezon ${r.no}, ${a.gid}, ${n} seviye, ${f} UC, ${sv0} → ${this.seviye(r)}`); return { yeni: 1, n, f, sv0, sv: this.seviye(r) }; }

  // ---- seviye ödülleri. sat: 'u' ücretsiz, 'p' premium
  bekleyen(r) { const O = this.Vno(r.no).odul, sv = this.seviye(r), L = []; for (let i = 1; i <= sv; i++) { if (O.U[i] && !r.au.includes(i)) L.push(['u', i]); if (r.pr && !r.ap.includes(i)) L.push(['p', i]); } return L; }
  verOdul(a, r, L) { const O = this.Vno(r.no).odul, p = a.prof ||= {}; let uc = 0; for (const [s, i] of L) { const o = (s === 'u' ? O.U : O.P)[i]; (s === 'u' ? r.au : r.ap).push(i); if (o.uc) uc += o.uc; else KDM.hakEkle(p, o.k); } if (uc) { this.C.SANS.ekle(a, uc); this.C.gunluk?.(`RP ödülü: sezon ${r.no}, ${a.gid}, +${uc} UC`); } this.C.H.kirli.add(a); }
  odulAl(a, sat, sv, now = this.saat()) { const r = this.al(a, now); if (!r || r.no !== this.s?.no || this.durum(now) !== 'acik') return { hata: ['kapali', 'RP sezonu açık değil'] }; const B = this.bekleyen(r); if (sat === '*') { if (!B.length) return { hata: ['yok', 'Alınacak ödül yok'] }; this.verOdul(a, r, B); this.yaz(a); return { L: B }; }
    if ((sat !== 'u' && sat !== 'p') || !Number.isInteger(sv) || !(sat === 'u' ? this.V.odul.U : this.V.odul.P)[sv]) return { hata: ['yok', 'Ödül bulunamadı'] }; if (!B.some(x => x[0] === sat && x[1] === sv)) return { hata: (sat === 'u' ? r.au : r.ap).includes(sv) ? ['alindi', 'Bu ödülü zaten aldın'] : sat === 'p' && !r.pr ? ['premium', 'Premium ödül için RP’yi açmalısın'] : ['seviye', `Bu ödül RP ${sv} seviyesinde açılır`] };
    this.verOdul(a, r, [[sat, sv]]); this.yaz(a); return { L: [[sat, sv]] }; }

  // ---- sezon sonu: bitmiş görevlerin puanı yazılır, hak edilmiş ödüller teslim edilir, sezon geçmişe geçer; kozmetikler hesapta kalır, satın alma sonraki sezona taşınmaz
  kapat(a, r) { const V = this.Vno(r.no); if (V) { for (const x of this.acikGorev(r.no, V.gun)) if ((x.k[0] !== 'g' || r.gd === V.gun) && !r.gt.includes(x.k) && this.bitti(r, x)) r.p += x.rp; if (r.gd >= 1 && r.gd < V.gun) for (const x of this.gunun(r.no, r.gd)) if (!r.gt.includes(x.k) && this.bitti(r, x)) r.p += x.rp; const B = this.bekleyen(r); this.verOdul(a, r, B); a.rpg = [{ no: r.no, ad: V.ad, p: r.p, sv: this.seviye(r), pr: r.pr ? 1 : 0, pt: r.pt, g: r.n.g, h: r.n.h, sa: r.sa }, ...(Array.isArray(a.rpg) ? a.rpg : [])].slice(0, 40); if (r.p > 0 || r.pr) a.rpt = { no: r.no, ad: V.ad, sv: this.seviye(r), L: B }; } delete a.rp; this.C.H.kirli.add(a); }
  sezonBitir(now) { let n = 0; for (const a of this.C.H.gid.values()) if (a.rp && a.rp.no <= this.s.no) { this.kapat(a, a.rp); this.C.H.yazSimdi(a); n++; } if (n) this.C.gunluk?.(`RP ${this.s.no}. sezon bitti: ${n} hesap kapatıldı`); for (const c of this.C.acik.values()) this.C.send(c, { t: 'rp', k: 'bitti' }); return n; }
  // 7, 3 ve 1 gün kala bir kez
  kalan(now) { const k = Math.ceil((this.s.bit - SIFIR - now) / GUN); return UYARI.find(g => k <= g) || 0; }
  uyar(c, now = this.saat()) { if (this.durum(now) !== 'acik') return 0; const u = this.kalan(now); if (!u) return 0; const r = this.al(c.hesap, now); if (r.bl && r.bl <= u) return 0; r.bl = u; this.C.H.kirli.add(c.hesap); this.C.send(c, { t: 'rp', k: 'kalan', g: u, n: this.bekleyen(r).length }); return u; }
  // bağlanınca: giriş görevi ve lobide gösterilecek kısa bilgi
  giris(a, now = this.saat()) { this.girdi(a, now); return this.kisa(a, now); }
  kisa(a, now = this.saat()) { const d = this.durum(now), r = d === 'acik' ? this.al(a, now) : null; return { d, no: this.s?.no, ad: this.V?.ad, bit: this.s?.bit, bas: this.s?.bas, simdi: now, sv: r ? this.seviye(r) : 0, p: r ? r.p : 0, pr: r?.pr ? 1 : 0, b: r ? this.bekleyen(r).length + this.gorevBek(r, now) : 0, t: a.rpt ? 1 : undefined }; }
  gorevBek(r, now) { return this.acikGorev(r.no, this.gunSira(now)).filter(x => !r.gt.includes(x.k) && this.bitti(r, x)).length; }

  // ---- telefonun gördüğü durum. tablo: ödül tablosu yalnız istenince (sayfa ilk açılışta) gider
  ozet(a, tablo, now = this.saat()) { const d = this.durum(now), V = this.V, r = d === 'acik' ? this.al(a, now) : null, uc = this.C.SANS.al(a).uc, o = { d, simdi: now, uc, hk: a.prof?.hk || [], gs: (a.rpg || []).map(x => ({ no: x.no, ad: x.ad, sv: x.sv, pr: x.pr, p: x.p })), son: a.rpt }; if (!V) return o;
    Object.assign(o, { no: V.no, ad: V.ad, set: V.set, bas: this.s.bas, bit: this.s.bit, gun: V.gun, fiyat: V.fiyat, enSv: V.enSv, svRp: V.svRp, svUc: V.svUc }); if (tablo) o.odul = { P: V.odul.P, U: V.odul.U }; if (!r) return o; const g = this.gunSira(now), G = x => [x.k, x.ad, x.ac, Math.floor(Math.min(x.h, this.deger(r, x))), x.h, x.rp, r.gt.includes(x.k) ? 2 : this.bitti(r, x) ? 1 : 0, x.o === 'sure' ? 1 : 0];
    return Object.assign(o, { p: r.p, sv: this.seviye(r), pr: r.pr ? 1 : 0, sa: sayi(r.sa), au: r.au, ap: r.ap, gs1: g, gunBit: g >= V.gun ? this.s.bit : gunBasi(now) + GUN, gunluk: this.gunun(r.no, g).map(G), haftalik: V.haftaGun.map((b, h) => g >= b ? { a: 1, L: this.hafta(r.no, h).map(G) } : { a: 0, t: this.s.ilk + (b - 1) * GUN }), sezon: this.sezon(r.no).map(G) }); }
  mesaj(c, m, ack) { const { H } = this.C, a = c.hesap, now = this.saat(); if (H.dolu('rp' + c.gid, 60, 20000)) return ack(false, 'hiz', 'Çok hızlı, biraz bekle'); H.art('rp' + c.gid, 20000); const son = ek => ack(true, null, null, { ...this.ozet(a, m.tb === 1, now), ...ek }), cevap = x => x.hata ? ack(false, ...x.hata, { d: this.durum(now) }) : son({ s: x });
    switch (m.is) { case 'al': return son(); case 'satin': return cevap(this.satin(a, m.no, now)); case 'seviye': return cevap(this.seviyeSatin(a, m.n, m.no, now)); case 'gorev': return cevap(this.gorevAl(a, String(m.k || ''), now)); case 'odul': return cevap(this.odulAl(a, m.s, m.sv, now)); case 'gordum': { if (a.rpt) { delete a.rpt; H.kirli.add(a); } return son(); } }
    return ack(false, 'is', 'Bilinmeyen istek'); }
}
module.exports = { Rp, baslat, oku, gunBasi };
