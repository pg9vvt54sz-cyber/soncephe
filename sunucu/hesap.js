// SON CEPHE – oyuncu hesapları: kayıt, giriş, oturum, çıkış, kurtarma.
// Şifreler Argon2id ile saklanır (paket kurulamazsa bcrypt). Her hesap ayrı dosyadır: veri/hesap/<ID>.json
// Oturum: 15 dakikalık erişim anahtarı (imzalı) + her kullanımda ilerleyen yenileme anahtarı (sıra numaralı ve imzalı; sunucuda yalnız son kullanılan sıra durur).
// Yenileme anahtarı, telefon yenisini GERÇEKTEN kullanana kadar geçerli kalır: yanıt yolda kaybolursa, uygulama o anda güncellenir/kapanırsa ya da sunucu son kaydı
// yazamadan yeniden başlarsa oyuncu hesaptan düşmez. Çoktan bırakılmış bir anahtar gelirse (çalınmış demektir) oturum kapanır.
'use strict';
const fs = require('fs'), path = require('path'), crypto = require('crypto');
let argon = null, bcrypt = null; try { argon = require('@node-rs/argon2'); } catch { try { bcrypt = require('bcryptjs'); } catch {} }

const KAR55 = require('./kar55.js');
const KDM = require('./kademe.js'), RNK = require('./rank.js');
const AD_RE = /^[A-Za-z0-9_]{3,20}$/, ERISIM_SN = 900, OTURUM_MS = 180 * 86400000, OTURUM_SAY = 8, PROF_BOY = 32768;
const sha = s => crypto.createHash('sha256').update(s).digest('hex');
const rast = n => crypto.randomBytes(n).toString('hex');
const esit = (a, b) => { const x = Buffer.from(String(a)), y = Buffer.from(String(b)); return x.length === y.length && crypto.timingSafeEqual(x, y); };
// 9 haneli oyuncu ID'si uid'den türetilir; sunucu, ID'si boşta olan bir uid seçer (istemciler aynı hesabı yapıp taklidi yakalar)
function gidOf(uid) { let h = 2166136261 >>> 0; for (let i = 0; i < uid.length; i++) { h ^= uid.charCodeAt(i); h = Math.imul(h, 16777619) >>> 0; } return String(100000000 + h % 900000000); }
const uidOf = tok => sha('soncephe:' + tok).slice(0, 24); // v21 ve öncesi: kimlik cihaz anahtarından türerdi

// ---------------------------------------------------------------- istatistik denetimi
const SAYAC = ['matches', 'wins', 'kills', 'deaths', 'dmg', 'time', 'best', 'kp', 'kpEn', 'kn', 'enk']; // kp: kademe puanı, kpEn: ulaşılan en yüksek puan
const sayi = v => Number.isFinite(v) && v > 0 ? v : 0, topXp = p => { const l = Math.min(100, Math.max(1, Math.floor(sayi(p.level)) || 1)); return 400 * (l - 1) + 75 * (l - 1) * (l - 2) + sayi(p.xp); };
function xpYaz(p, t) { let l = 1; while (l < 100 && t >= 400 + (l - 1) * 150) { t -= 400 + (l - 1) * 150; l++; } p.level = l; p.xp = Math.round(t); }
// görünen ad başkalarına da gider: metin, denetim ve yön karakteri yok, en çok 16 harf
const adSade = v => typeof v === 'string' ? v.replace(/[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u202a-\u202e\u2066-\u2069]/g, '').trim().slice(0, 16) : '', adDuzelt = p => { if (p && Object.hasOwn(p, 'name') && p.name !== adSade(p.name)) { const n = adSade(p.name); if (n) p.name = n; else delete p.name; } return p; };
// Sayaçları yalnız maç sunucusu artırır; telefondan gelen profilde sayaçlar yok sayılır.
function profBirlestir(eski, yeni) { const e = eski || {}, y = { ...yeni }; for (const k of SAYAC) y[k] = sayi(e[k]); y.level = Math.max(1, sayi(e.level)); y.xp = sayi(e.xp); y.history = Array.isArray(e.history) ? e.history : []; y.cv = Array.isArray(e.cv) ? e.cv : []; y.hk = Array.isArray(e.hk) ? e.hk : []; return adDuzelt(y); } // hk: sandıktan çıkan ve yöneticinin gönderdiği eşyalar (sans.js, yonet.js)
// Eski sürümden gelen ilk kayıtta yerel ilerleme makul sınırlarla kabul edilir.
function profIlk(p) { const y = { ...p }, m = Math.min(sayi(y.matches), 2000); y.matches = m; y.kp = y.kpEn = y.kn = y.enk = 0; y.cv = []; y.hk = []; y.wins = Math.min(sayi(y.wins), m); y.deaths = Math.min(sayi(y.deaths), m); y.kills = Math.min(sayi(y.kills), m * 40); y.dmg = Math.min(sayi(y.dmg), m * 6000); y.time = Math.min(sayi(y.time), m * 1800); y.best = Math.min(sayi(y.best), 60, y.kills); xpYaz(y, Math.min(topXp(y), m * 4000)); y.history = Array.isArray(y.history) ? y.history.slice(0, 20) : []; return adDuzelt(y); }
const profGecer = p => p && typeof p === 'object' && !Array.isArray(p) && JSON.stringify(p).length <= PROF_BOY;

// ---------------------------------------------------------------- parola özeti
async function parolaYaz(pw) { if (argon) return argon.hash(pw, { algorithm: 2, memoryCost: 19456, timeCost: 2, parallelism: 1 }); if (bcrypt) return bcrypt.hash(pw, 11); throw new Error('parola modülü yok'); }
const scryptP = (pw, salt) => new Promise((res, rej) => crypto.scrypt(pw, salt, 32, { N: 16384, r: 8, p: 1 }, (e, k) => e ? rej(e) : res(k.toString('hex'))));
async function parolaBak(a, pw) {
  if (!a.hash) return false;
  if (a.hash.startsWith('$argon2')) return argon ? argon.verify(a.hash, pw) : false;
  if (a.hash.startsWith('$2')) return (bcrypt ||= require('bcryptjs')).compare(pw, a.hash);
  if (!a.salt) return false; if (!esit(await scryptP(pw, a.salt), a.hash)) return false;
  a.hash = await parolaYaz(pw); delete a.salt; return true; // v21 özeti: doğru girişte Argon2id'ye yükselir
}

class Hesaplar {
  constructor(veri, sec = {}) {
    this.dir = path.join(veri, 'hesap'); fs.mkdirSync(this.dir, { recursive: true, mode: 0o700 }); this.sec = { kayitSaat: 8, ...sec };
    this.ad = new Map(); this.gid = new Map(); this.uid = new Map(); this.eski = new Map(); this.kirli = new Set(); this.yolda = new Set(); this.sayac = new Map(); this.kapandi = () => {}; // kapandi(sid): oturum bitti, soketler kapansın
    const af = path.join(veri, 'anahtar'); try { this.anahtar = fs.readFileSync(af, 'utf8').trim(); } catch {} if (!/^[0-9a-f]{64}$/.test(this.anahtar || '')) { this.anahtar = rast(32); fs.writeFileSync(af, this.anahtar, { mode: 0o600 }); }
    for (const f of fs.readdirSync(this.dir)) if (/^\d{9}\.json$/.test(f)) try { this.dizin(JSON.parse(fs.readFileSync(path.join(this.dir, f), 'utf8'))); } catch (e) { console.error('hesap okunamadı', f, e.message); }
    this.tasi(path.join(veri, 'hesaplar.json')); this.zar = setInterval(() => this.yaz(), 1000); this.zar.unref?.();
    this.sahte = null; parolaYaz(rast(8)).then(h => { this.sahte = h; }, () => {}); // var olmayan hesapta da aynı süre harcansın
  }
  dizin(a) { if (a.prof) {
      const secim = KAR55.karTemiz(a.prof.char, a.gid);
      if (a.prof.char !== secim) { a.prof.char = secim; this.kirli.add(a); }
      adDuzelt(a.prof); a.prof.kp = sayi(a.prof.kp); a.prof.kpEn = Math.max(sayi(a.prof.kpEn), a.prof.kp); } /* kademeden önceki kayıtlar 0 puandan başlar */ this.ad.set(a.ad.toLowerCase(), a); this.gid.set(a.gid, a); this.uid.set(a.uid, a); if (a.eskiTok) this.eski.set(a.eskiTok, a); a.oturum ||= []; }
  // v21 hesaplar.json → hesap başına dosya. Eski dosya yedek olarak kalır.
  tasi(f) { let e; try { e = JSON.parse(fs.readFileSync(f, 'utf8')); } catch { return; } let n = 0;
    for (const k in e) { const v = e[k]; if (!v || !v.tok || this.ad.has(k)) continue; let uid = uidOf(v.tok), g = gidOf(uid); if (this.gid.has(g)) { uid = this.bosUid(); g = gidOf(uid); }
      const a = { ad: v.ad, uid, gid: g, hash: v.hash, salt: v.salt, eskiTok: sha(v.tok), prof: v.prof || null, t: v.t || Date.now(), kt: v.t || Date.now(), oturum: [] }; this.dizin(a); this.kirli.add(a); n++; }
    this.yaz(true); fs.renameSync(f, f + '.v21'); if (n) console.log(`${n} hesap yeni biçime taşındı`); }
  bosUid() { for (;;) { const u = rast(12); if (!this.gid.has(gidOf(u))) return u; } }
  yolu(a) { return path.join(this.dir, a.gid + '.json'); }
  yazSimdi(a) { try { const f = this.yolu(a), tmp = f + '.simdi'; fs.writeFileSync(tmp, JSON.stringify(a), { mode: 0o600 }); fs.renameSync(tmp, f); if (a._y) this.kirli.add(a); else this.kirli.delete(a); } catch (e) { console.error('hesap yazılamadı', e.message); this.kirli.add(a); } } // oturum değişince beklemeden yazılır: süreç o anda ölse bile oyuncu hesaptan düşmez
  yaz(hemen) {
    if (hemen) { const Y = [...this.yolda]; for (const a of new Set([...this.kirli, ...Y])) this.yazSimdi(a); if (Y.length) { Atomics.wait(new Int32Array(new SharedArrayBuffer(4)), 0, 0, 25); for (const a of Y) this.yazSimdi(a); } return; } // kapanırken yazımı sürenler de baştan ve tam yazılır
    for (const a of this.kirli) { if (a._y) continue; this.kirli.delete(a); const f = this.yolu(a), s = JSON.stringify(a), tmp = f + '.tmp'; Object.defineProperty(a, '_y', { value: true, writable: true, configurable: true, enumerable: false }); this.yolda.add(a);
      fs.promises.writeFile(tmp, s, { mode: 0o600 }).then(() => fs.promises.rename(tmp, f)).catch(e => { console.error('hesap yazılamadı', e.message); this.kirli.add(a); }).finally(() => { a._y = false; this.yolda.delete(a); }); } }
  // ---- deneme sınırı: anahtar başına pencere içinde en çok n
  dolu(k, n, ms) { const s = this.sayac.get(k); if (!s) return false; if (Date.now() - s.t > ms) { this.sayac.delete(k); return false; } return s.n >= n; }
  art(k, ms) { const s = this.sayac.get(k); if (!s || Date.now() - s.t > ms) this.sayac.set(k, { n: 1, t: Date.now() }); else s.n++; if (this.sayac.size > 50000) for (const [q, v] of this.sayac) if (Date.now() - v.t > 3600000) this.sayac.delete(q); }
  gerial(k) { const s = this.sayac.get(k); if (s && --s.n <= 0) this.sayac.delete(k); } // deneme, sonucu beklenirken baştan sayılır (aynı anda gelen yüzlerce istek sınırı aşamasın); doğru çıkarsa geri alınır
  // ---- anahtarlar
  imza(g) { return crypto.createHmac('sha256', this.anahtar).update(g).digest('base64url'); }
  erisim(a, sid) { const g = Buffer.from(JSON.stringify({ g: a.gid, s: sid, x: Math.floor(Date.now() / 1000) + (this.sec.erisimSn || ERISIM_SN) })).toString('base64url'); return g + '.' + this.imza(g); }
  bak(et) { if (typeof et !== 'string' || et.length > 400) return null; const [g, i] = et.split('.'); if (!i || !esit(i, this.imza(g))) return null; let v; try { v = JSON.parse(Buffer.from(g, 'base64url')); } catch { return null; } if (!(v.x > Date.now() / 1000)) return null;
    const a = this.gid.get(v.g), o = a?.oturum.find(o => o.s === v.s); return o && !this.banBak(a) ? { a, sid: v.s } : null; }
  // ---- süreli kapatma (yonet.js yazar): süre dolunca hesap kendiliğinden açılır
  banBak(a) { const b = a?.ban; if (!b) return null; if (b.bit > Date.now()) return b; delete a.ban; this.kirli.add(a); return null; }
  banYanit(a, kod) { const b = this.banBak(a); return b ? [kod, { hata: 'ban', bit: b.bit, neden: b.neden, msj: `Hesabın ${new Date(b.bit).toLocaleString('tr-TR', { timeZone: 'Europe/Istanbul', dateStyle: 'long', timeStyle: 'short' })} tarihine kadar kapatıldı. Neden: ${b.neden}` }] : null; }
  // yenileme anahtarı: 8 hane sıra + 56 hane imza
  yenAnahtar(g, s, n) { return n.toString(16).padStart(8, '0') + crypto.createHmac('sha256', this.anahtar).update(`yt:${g}.${s}.${n}`).digest('hex').slice(0, 56); }
  yenSira(g, s, y) { const n = parseInt(y.slice(0, 8), 16); return n > 0 && esit(y, this.yenAnahtar(g, s, n)) ? n : 0; }
  oturumAc(a, cihaz) { const s = rast(8), n = Date.now(); a.oturum = a.oturum.filter(o => n - o.t < OTURUM_MS); while (a.oturum.length >= OTURUM_SAY) { const e = a.oturum.reduce((x, o) => o.t < x.t ? o : x); a.oturum = a.oturum.filter(o => o !== e); this.kapandi(e.s); } // yer kalmadıysa en uzun süredir kullanılmayan cihaz çıkar
    a.oturum.push({ s, k: 0, t: n, ilk: n, c: String(cihaz || '').replace(/[^\w .,()-]/g, '').slice(0, 40) }); if (a.hash) this.yazSimdi(a); else this.kirli.add(a); return { et: this.erisim(a, s), yt: a.gid + '.' + s + '.' + this.yenAnahtar(a.gid, s, 1) }; }
  oturumBul(yt) { if (typeof yt !== 'string' || !/^\d{9}\.[0-9a-f]{16}\.[0-9a-f]{64}$/.test(yt)) return null; const [g, s, y] = yt.split('.'), a = this.gid.get(g), o = a?.oturum.find(o => o.s === s); return o ? { a, o, h: sha(y), n: this.yenSira(g, s, y) } : null; }
  yenGecer({ o, h, n }) { return n ? n >= (o.k || 0) || n === o.k - 1 && Date.now() - o.dt < 60000 : !!o.h && (esit(h, o.h) || !!o.oh && esit(h, o.oh)); } // n = 0: v30 ve öncesinin anahtarı; yenisi kullanılana kadar geçer
  oturumSil(a, sid) { a.oturum = a.oturum.filter(o => o.s !== sid); this.yazSimdi(a); this.kapandi(sid); }
  ozet(a) { this.rk?.al(a); if (KDM.ortakGoc(a.prof, this.ozelMi?.(a.gid))) this.kirli.add(a); return { ad: a.ad, id: a.gid, ozelKar: KAR55.ozelKar(a.gid), prof: a.prof || null, kurtarma: !!a.kurtar }; }
  // ---- HTTP uçları: { kod, gövde }
  async kayit(b, ip) { const ad = String(b.ad || ''), pw = String(b.sifre || '');
    if (!AD_RE.test(ad)) return [400, { hata: 'ad', msj: 'Kullanıcı adı 3-20 karakter olmalı: harf, rakam ve _' }]; if (/^\d+$/.test(ad)) return [400, { hata: 'ad', msj: 'Kullanıcı adında en az bir harf olmalı' }];
    if (pw.length < 6 || pw.length > 72) return [400, { hata: 'sifre', msj: 'Şifre 6-72 karakter olmalı' }]; if (pw.toLowerCase() === ad.toLowerCase()) return [400, { hata: 'sifre', msj: 'Şifre kullanıcı adınla aynı olamaz' }]; if (b.sifre2 !== undefined && b.sifre2 !== pw) return [400, { hata: 'sifre2', msj: 'Şifreler birbiriyle aynı değil' }]; if (!b.kosul) return [400, { hata: 'kosul', msj: 'Kullanım koşullarını onaylamalısın' }];
    const k = ad.toLowerCase(); if (this.ad.has(k)) return [409, { hata: 'ad', msj: 'Bu kullanıcı adı alınmış' }]; if (this.dolu('k' + ip, this.sec.kayitSaat, 3600000)) return [429, { hata: 'sinir', msj: 'Bu bağlantıdan çok fazla kayıt yapıldı. Bir saat sonra tekrar dene.' }]; if (this.ad.size >= 200000) return [503, { hata: 'sinir', msj: 'Sunucu şu an yeni kayıt almıyor' }];
    let uid = null, prof = null; if (typeof b.eski === 'string' && /^[0-9a-f]{48}$/.test(b.eski)) { const u = uidOf(b.eski); if (this.eskiVar?.(u) && !this.uid.has(u) && !this.gid.has(gidOf(u))) { uid = u; if (profGecer(b.prof)) prof = profIlk(b.prof); } } // v21'de hesapsız oynayan: ID ve ilerleme korunur
    if (!prof && b.prof?.ay && profGecer(b.prof.ay)) prof = { ay: b.prof.ay }; uid ||= this.bosUid(); if (prof) KDM.temizle(prof, false); // (159) yeni üye sıfır eşyayla başlar: seviye ya da rütbeyle eşya verilmez (hkg, hko)
    const a = { ad, uid, gid: gidOf(uid), hash: '', prof, t: Date.now(), kt: Date.now(), oturum: [], rank: RNK.yeni(this.rk?.s.no || 1), hkg: 1, hko: 1 }; this.dizin(a); this.art('k' + ip, 3600000);
    try { a.hash = await parolaYaz(pw); } catch (e) { this.gerial('k' + ip); this.ad.delete(k); this.gid.delete(a.gid); this.uid.delete(uid); throw e; }
    const o = this.oturumAc(a, b.cihaz); this.yaz(); return [200, { ...o, hesap: this.ozet(a), yeni: true }]; }
  async giris(b, ip) { let k = String(b.ad || '').trim().toLowerCase(); const pw = String(b.sifre || ''), a = this.ad.get(k) || (/^\d{9}$/.test(k) ? this.gid.get(k) : null), h = 'g' + (a?.gid || k.slice(0, 20));
    if (this.dolu(h + ip, 6, 600000) || this.dolu('i' + ip, 40, 600000) || this.dolu(h, 30, 600000)) return [429, { hata: 'sinir', msj: 'Çok fazla hatalı deneme. 10 dakika sonra tekrar dene.' }];
    this.art(h + ip, 600000); this.art('i' + ip, 600000); this.art(h, 600000); const eskiSalt = a?.salt, ok = pw.length <= 72 && (a ? await parolaBak(a, pw) : (this.sahte && await parolaBak({ hash: this.sahte }, pw), false));
    if (!ok) { return [401, { hata: 'giris', msj: 'Kullanıcı adı veya şifre hatalı' }]; }
    this.sayac.delete(h + ip); this.gerial('i' + ip); this.gerial(h); if (eskiSalt) this.kirli.add(a); const ban = this.banYanit(a, 403); if (ban) return ban; return [200, { ...this.oturumAc(a, b.cihaz), hesap: this.ozet(a) }]; }
  yenile(yt) { const q = this.oturumBul(yt); if (!q) return [401, { hata: 'oturum', msj: 'Oturumun sona erdi. Yeniden giriş yap.' }]; const { a, o, n } = q, t = Date.now();
    if (t - o.t > OTURUM_MS) { this.oturumSil(a, o.s); return [401, { hata: 'oturum', msj: 'Oturumun süresi doldu. Yeniden giriş yap.' }]; }
    if (!this.yenGecer(q)) { this.oturumSil(a, o.s); return [401, { hata: 'oturum', msj: 'Oturumun sona erdi. Yeniden giriş yap.' }]; }
    o.t = t; if (n > (o.k || 0)) { o.k = n; o.dt = t; delete o.h; delete o.oh; this.yazSimdi(a); } else this.kirli.add(a); // aynı anahtar yeniden gelirse aynı yanıt verilir
    const ban = this.banYanit(a, 401); if (ban) return ban; // 401: eski uygulamalar da giriş ekranını bu yazıyla açar. Oturum silinmez, süre bitince kaldığı yerden girilir
    return [200, { et: this.erisim(a, o.s), yt: a.gid + '.' + o.s + '.' + this.yenAnahtar(a.gid, o.s, (o.k || 0) + 1), hesap: this.ozet(a) }]; }
  cikis(b, yt) { const q = this.bak(b.et), r = this.oturumBul(yt || b.yt); if (q) this.oturumSil(q.a, q.sid); if (r && this.yenGecer(r)) this.oturumSil(r.a, r.o.s); return [200, { ok: true }]; }
  gecis(b) { const a = typeof b.eski === 'string' && /^[0-9a-f]{48}$/.test(b.eski) ? this.eski.get(sha(b.eski)) : null; if (!a) return [401, { hata: 'oturum', msj: 'Giriş yapman gerekiyor' }]; const ban = this.banYanit(a, 401); if (ban) return ban; this.eski.delete(a.eskiTok); delete a.eskiTok; this.kirli.add(a); return [200, { ...this.oturumAc(a, b.cihaz), hesap: this.ozet(a) }]; } // v21'de girişi açık kalan cihaz bir kez yeni oturuma geçer
  async sifre(b, ip) { const q = this.bak(b.et); if (!q) return [401, { hata: 'oturum', msj: 'Oturumun sona erdi' }]; const pw = String(b.yeni || ''), h = 's' + q.a.gid; if (this.dolu(h, 8, 600000)) return [429, { hata: 'sinir', msj: 'Çok fazla deneme. 10 dakika sonra tekrar dene.' }];
    if (pw.length < 6 || pw.length > 72) return [400, { hata: 'sifre', msj: 'Yeni şifre 6-72 karakter olmalı' }]; this.art(h, 600000); if (!await parolaBak(q.a, String(b.sifre || '').slice(0, 72))) return [401, { hata: 'sifre', msj: 'Şu anki şifren hatalı' }]; this.gerial(h);
    q.a.hash = await parolaYaz(pw); delete q.a.salt; for (const o of [...q.a.oturum]) if (o.s !== q.sid) this.oturumSil(q.a, o.s); this.kirli.add(q.a); return [200, { ok: true }]; }
  // kurtarma kodu: şifre unutulursa tek yol. Kod yalnız bir kez gösterilir, sunucuda özeti durur.
  async kod(b) { const q = this.bak(b.et); if (!q) return [401, { hata: 'oturum', msj: 'Oturumun sona erdi' }]; const h = 's' + q.a.gid; if (this.dolu(h, 8, 600000)) return [429, { hata: 'sinir', msj: 'Çok fazla deneme. 10 dakika sonra tekrar dene.' }]; this.art(h, 600000); if (!await parolaBak(q.a, String(b.sifre || '').slice(0, 72))) return [401, { hata: 'sifre', msj: 'Şifren hatalı' }]; this.gerial(h);
    const A = 'ABCDEFGHJKLMNPQRSTUVWXYZ23456789', r = crypto.randomBytes(16); let k = ''; for (let i = 0; i < 16; i++) k += (i && i % 4 === 0 ? '-' : '') + A[r[i] % 32]; q.a.kurtar = sha('kurtar:' + q.a.gid + ':' + k.replace(/-/g, '')); this.kirli.add(q.a); return [200, { ok: true, kod: k }]; }
  async kurtar(b, ip) { const k = String(b.ad || '').trim().toLowerCase(), a = this.ad.get(k) || this.gid.get(k), pw = String(b.yeni || ''), kod = String(b.kod || '').toUpperCase().replace(/[^A-Z0-9]/g, ''), h = 'r' + (a?.gid || k.slice(0, 20)); if (this.dolu(h, 6, 3600000) || this.dolu('r' + ip, 12, 3600000)) return [429, { hata: 'sinir', msj: 'Çok fazla deneme. Bir saat sonra tekrar dene.' }];
    if (pw.length < 6 || pw.length > 72) return [400, { hata: 'sifre', msj: 'Yeni şifre 6-72 karakter olmalı' }]; if (!a?.kurtar || !esit(sha('kurtar:' + a.gid + ':' + kod), a.kurtar)) { this.art(h, 3600000); this.art('r' + ip, 3600000); return [401, { hata: 'kod', msj: 'Kullanıcı adı veya kurtarma kodu hatalı' }]; }
    const ban = this.banYanit(a, 403); if (ban) return ban; a.kurtar = null; a.hash = await parolaYaz(pw); delete a.salt; for (const o of [...a.oturum]) this.oturumSil(a, o.s); return [200, { ...this.oturumAc(a, b.cihaz), hesap: this.ozet(a) }]; }
  // ---- oyun içi
  profYaz(a, p) { if (!profGecer(p)) return false; a.prof = profBirlestir(a.prof, p); a.prof.char = KAR55.karTemiz(a.prof.char, a.gid); (this.rk || RNK.YALIN).yansit(a); KDM.temizle(a.prof, this.ozelMi?.(a.gid)); // kilitli desen, sandık ya da çerçeve yazılamaz
    a.t = Date.now(); this.kirli.add(a); return true; }
  // maç sonucu: tek doğru kaynak maç sunucusu
  macYaz(a, s) { const p = a.prof ||= {}; if (s.oda) { /* özel oda: istatistik, deneyim ve rütbe değişmez; yalnız geçmişe yazılır */ s.xp = 0; delete s.ol; delete s.gd; p.history = [{ d: s.d, place: s.place, kills: s.kills, z: 0, dmg: Math.round(s.dmg), surv: Math.round(s.surv), xp: 0, won: s.won, ber: s.ber, boy: s.boy, takim: s.takim, kisi: s.kisi, kal: s.kal, g: s.g, b: s.b, hr: s.hr, oda: 1 }, ...(Array.isArray(p.history) ? p.history : [])].slice(0, 20); a.t = Date.now(); this.kirli.add(a); return p; } for (const k of SAYAC) p[k] = sayi(p[k]); p.matches++; if (s.won) p.wins++; else if (!s.ber) p.deaths++; p.kills += s.kills; p.dmg += Math.round(s.dmg); p.time += Math.round(s.surv); p.best = Math.max(p.best, s.kills); xpYaz(p, topXp(p) + s.xp); (this.rk || RNK.YALIN).mac(a, s); p.history = [{ d: s.d, place: s.place, kills: s.kills, z: s.z, dmg: Math.round(s.dmg), surv: Math.round(s.surv), xp: s.xp, won: s.won, ber: s.ber, boy: s.boy, takim: s.takim, kisi: s.kisi, kal: s.kal, g: s.g, b: s.b, kp: s.kp1, kpd: s.kpd, kn: s.kn1, rm: s.rm, hr: s.hr }, ...(Array.isArray(p.history) ? p.history : [])].slice(0, 20); p.sv = Date.now(); a.t = Date.now(); this.kirli.add(a); return p; }
  ara(q) { q = (typeof q === 'string' || typeof q === 'number' ? String(q) : '').trim().toLowerCase(); const a = this.gid.get(q) || this.ad.get(q); return a ? { gid: a.gid, ad: a.ad, n: a.prof?.name || a.ad, lv: a.prof?.level || 1, kd: KDM.rutbe(a.prof), cr: KDM.cerGor(a.prof), ul: a.ulke || '' } : null; }
}
module.exports = { Hesaplar, gidOf, uidOf, topXp, xpYaz };
