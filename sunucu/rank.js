// SON CEPHE – rütbe (rank), sezon, sıralama ve profil çerçevesi defteri. Tek doğru kaynak burasıdır: istemciden gelen puan, rütbe ya da çerçeve değeri okunmaz.
// Hesap kaydı (a.rank): { v, sz: sezon no, en: ulaşılan en yüksek rütbe, sen: bu sezonun en yükseği, cv: ['altin.1'] sezon damgalı çerçeveler, gs: geçmiş sezonlar, m: { tekli, ikili, manga (3. şahıs), tekli1, ikili1, manga1 (1. şahıs) }, g: günlük denetim }
// Profildeki kp/kpEn/kn/enk/cv alanları yalnız gösterim içindir ve her yazımda buradan yeniden üretilir (yansit).
// Sezon ayarı: veri/sezon.json (no, bas, bit, gun, fatih) ya da SEZON_GUN / FATIH_SAY ortam değişkenleri. Varsayılan 60 gün, ilk 100. RP sezonu başlatılınca bitiş ona bağlanır: ikisi aynı gün gece 03.00'te (Türkiye) döner.
'use strict';
const KAR55 = require('./kar55.js');
const fs = require('fs'), path = require('path'), KDM = require('./kademe.js');
const { ESIK, FATIH, HAKIM, kademe, grup } = KDM, MOD3 = ['tekli', 'ikili', 'manga'], MODLAR = [...MOD3, 'tekli1', 'ikili1', 'manga1'] /* 1. ve 3. şahsın puanı, sırası ve Fatih'i ayrıdır */, GUN_MS = 86400000, UST = 100, GECMIS = 40;
const say = v => Number.isFinite(v) && v > 0 ? v : 0, modYeni = (kp = 0) => ({ kp, en: kp, mac: 0, win: 0, kill: 0, olum: 0, dmg: 0, sure: 0, t: 0 });
const yeni = sz => ({ v: 1, sz, en: 0, sen: 0, cv: [], gs: [], m: Object.fromEntries(MODLAR.map(m => [m, modYeni()])), g: null }), her = f => Object.fromEntries(MODLAR.map(m => [m, f()]));
const tam = R => { for (const m of MODLAR) R.m[m] ||= modYeni(); return R; }; // sürüm 55'ten önceki kayıtta 1. şahıs yoktur: 0 puandan başlar
// bir modun rütbesi: Fatih yalnız sıralamadan gelen işaretle ve As Hâkimi eşiğinin üstündeyken
const modKn = q => q.ft && q.kp >= HAKIM ? FATIH : kademe(q.kp);
const enIyi = R => { let ad = 'manga', k = -1; for (const m of ['manga', 'ikili', 'tekli', 'manga1', 'ikili1', 'tekli1']) { const n = modKn(R.m[m]); if (n > k || (n === k && R.m[m].kp > R.m[ad].kp)) { k = n; ad = m; } } return [ad, k]; };
// Sezon sonunda bütün modların puanı sıfırlanır (kullanıcı isteği 141); damgalı çerçeveler, geçmiş sezon özeti ve en yüksek rütbe kaydı kalır.
const ucte = t => Math.ceil(t / GUN_MS) * GUN_MS; // t'den sonraki ilk Türkiye 03.00'ü (= 00.00 UTC)

// Eski (tek puanlı, Gümüş'ten başlayan) kayıt → yeni kayıt. Aynı adlı rütbe ve aynı alt kademe; hiçbir oyuncu düşmez. Tek puan üç moda da verilir.
function goc(a, sz, yedek) {
  const p = a.prof, R = yeni(sz), e = say(p?.kp), b = Math.max(e, say(p?.kpEn)); if (yedek) yedek[a.gid] = { kp: e, kpEn: b, cr: p?.cr || '', h: (Array.isArray(p?.history) ? p.history : []).map(h => h.kp ?? null) };
  const kp = KDM.goc(e), kpEn = KDM.goc(b), fat = e >= KDM.ESKI_FATIH; for (const m of MOD3) { R.m[m] = modYeni(kp); if (fat) R.m[m].ft = 1; }
  R.en = b >= KDM.ESKI_FATIH ? FATIH : kademe(kpEn); R.sen = fat ? FATIH : kademe(kp);
  if (p) { p.kp = kp; p.kpEn = kpEn; if (Array.isArray(p.history)) p.history = p.history.map(h => h && Number.isFinite(h.kp) ? { ...h, kp: KDM.goc(h.kp), kn: h.kp >= KDM.ESKI_FATIH ? FATIH : kademe(KDM.goc(h.kp)) } : h); }
  a.rank = R; return R; }

class Rank {
  // C: H (hesaplar), bildir(gid, mesaj), gunluk(metin), engelli(a, b), acik (gid→bağlantı)
  constructor(veri, C = {}) { this.C = C; this.veri = veri; this.f = path.join(veri, 'sezon.json'); this.adays = her(() => new Set()); this.ust = her(() => []); this.siraP = her(() => []); this.kirli = true; this.taT = 0; this.taMs = 0;
    let s = null; try { s = JSON.parse(fs.readFileSync(this.f, 'utf8')); } catch (e) { if (e.code !== 'ENOENT') { console.error('sezon.json okunamadı', e.message); try { fs.copyFileSync(this.f, this.f + '.bozuk'); } catch {} } }
    const n = Date.now(), gun = +process.env.SEZON_GUN > 0 ? +process.env.SEZON_GUN : s?.gun > 0 ? s.gun : 60;
    if (!(s?.no >= 1) || !(s.bit > 0)) { let no = 1; if (C.H) for (const a of C.H.gid.values()) if (a.rank?.sz > no) no = a.rank.sz; s = { no, bas: n, bit: process.env.SEZON_GUN ? n + gun * GUN_MS : ucte(n + gun * GUN_MS), eski: {} }; } // dosya kaybolduysa hesaplardaki en yüksek sezondan sürer
    s.gun = gun; s.fatih = +process.env.FATIH_SAY > 0 ? Math.floor(+process.env.FATIH_SAY) : s.fatih > 0 ? s.fatih : 100; s.eski ||= {}; this.s = s; this.yazS();
    if (C.H) { this.goctur(); for (const a of C.H.gid.values()) if (a.rank) tam(a.rank); for (const a of C.H.gid.values()) { this.yansit(a); this.aday(a); } /* gösterim alanları açılışta defterle eşitlenir */ this.tara(true); this.z = setInterval(() => { try { this.bak(); } catch (e) { console.error('rank', e); } }, +process.env.RANK_BAK_MS || 5000); this.z.unref?.(); this.supur(); } }
  gunluk(t) { this.C.gunluk?.(t); }
  yazS() { const t = this.f + '.tmp'; fs.writeFileSync(t, JSON.stringify(this.s), { mode: 0o600 }); fs.renameSync(t, this.f); }

  // ---- taşıma: bir kez. rank alanı olmayan kayıt eskidir; önce geri dönüş yedeği yazılır, sonra hesaplar değişir.
  goctur() { const L = [...this.C.H.gid.values()].filter(a => !a.rank); if (!L.length) return; const Y = {}, once = new Map(); for (const a of L) { const p = a.prof; once.set(a, p ? structuredClone({ kp: p.kp, kpEn: p.kpEn, history: p.history }) : null); goc(a, this.s.no, Y); }
    const f = path.join(this.veri, `rank_yedek_${new Date().toISOString().slice(0, 19).replace(/[:T]/g, '-')}.json`); try { fs.writeFileSync(f, JSON.stringify({ bicim: 1, t: Date.now(), hesap: Y }), { mode: 0o600 }); } catch (e) { for (const [a, p] of once) { delete a.rank; if (p) Object.assign(a.prof, p); } throw new Error('rütbe yedeği yazılamadı, taşıma yapılmadı: ' + e.message); }
    for (const a of L) { this.yansit(a); this.C.H.kirli.add(a); } this.C.H.yaz(true); this.gunluk(`${L.length} hesap yeni rütbe düzenine taşındı (yedek: ${path.basename(f)})`); }

  // ---- hesabın güncel kaydı: sezon değiştiyse önce o hesabın sezonu kapatılır
  al(a) { const R = tam(a.rank ||= yeni(this.s.no)); while (R.sz < this.s.no) this.kapatSezon(a, R); return R; }
  kapatSezon(a, R) { const no = R.sz, E = this.s.eski[no], mac = MODLAR.reduce((t, m) => t + R.m[m].mac, 0), [, kn] = enIyi(R);
    if (mac) { const k = { no, en: R.sen, kn, bas: E?.bas, bit: E?.bit, m: {} }; for (const m of MODLAR) { const q = R.m[m]; if (!q.mac) continue; const i = E?.ust?.[m]?.findIndex(x => x[0] === a.gid) ?? -1; k.m[m] = { kp: q.kp, kn: modKn(q), en: q.en, mac: q.mac, win: q.win, kill: q.kill, olum: q.olum, ...(i >= 0 ? { sira: i + 1 } : {}) }; }
      R.gs = [k, ...R.gs].slice(0, GECMIS); const c = KDM.CER_GRUP[grup(R.sen)] + '.' + no; if (!R.cv.includes(c)) R.cv.push(c); }
    for (const m of MODLAR) R.m[m] = modYeni(); R.sz = no + 1; R.sen = enIyi(R)[1]; this.yansit(a); this.C.H?.kirli.add(a); if (this.C.H) this.aday(a); }
  // profildeki gösterim alanları
  yansit(a) { const p = a.prof; if (!p) return; const R = tam(a.rank ||= yeni(this.s.no)), [m, kn] = enIyi(R); R.en = Math.max(R.en, kn); p.kp = R.m[m].kp; p.kpEn = Math.max(say(p.kpEn), p.kp); p.kn = kn; p.enk = R.en; p.cv = KDM.cvGor(R.cv); }

  // ---- maç sonucu. s: sunucudaki maçın ölçtükleri (mac.js/arena.js). s.kp0/kp1/kpd/kn0/kn1/rm/kis doldurulur.
  // Kum Kale (arena) rütbeyi hiç etkilemez: puan, sezon istatistiği, günlük sayaçlar ve sıralama değişmez, sonuçta puan alanı bulunmaz.
  mac(a, s, now = Date.now()) { a.prof ||= {}; if (s.arena) { this.al(a); this.yansit(a); delete s.ol; delete s.gd; return s; } const R = this.al(a), m = ({ 1: 'tekli', 2: 'ikili', 4: 'manga' }[s.boy] || 'manga') + (s.fp ? '1' : ''), q = R.m[m], kis = []; let G = R.g; if (!G || now - G.t > GUN_MS || now < G.t) G = R.g = { t: now, kur: {}, poz: 0, terk: 0, ard: 0 };
    s.rm = m; s.kp0 = q.kp; s.kn0 = modKn(q); const enk0 = R.en;
    // aynı kişiyi tekrar tekrar etkisiz hale getirmek: günde ilk 2 tam, 3. yarım, sonrası 0
    let gk = Math.min(say(s.kills), say(s.gk)), gd = s.gd == null ? say(s.dmg) : Math.min(say(s.gd), say(s.dmg)); if (Array.isArray(s.ol)) { let e = 0, n = 0; for (const g of s.ol.slice(0, 100)) { const k = G.kur[g] = (G.kur[g] || 0) + 1; e += k <= 2 ? 1 : k === 3 ? .5 : 0; n++; } if (n && e < n) { kis.push('tekrar'); gd *= e / n; } gk = Math.min(gk, e); const L = Object.keys(G.kur); if (L.length > 400) for (const g of L.slice(0, L.length - 400)) delete G.kur[g]; }
    const bot = Math.max(0, say(s.kills) - Math.min(say(s.kills), say(s.gk))), o = { ...s, kills: gk + bot, gk, dmg: gd + (say(s.dmg) - (s.gd == null ? say(s.dmg) : Math.min(say(s.gd), say(s.dmg)))) * .5 }; let d = 0;
    if (!s.puansiz) { d = KDM.puan(o, q.kp); const g = grup(kademe(q.kp));
      if (d > 0) { const kisi = say(s.g) + say(s.b), r = Math.min(1, say(s.dusman) / 8); // gerçek rakip azsa üst rütbelerde kazanç küçülür: botlarla As'a kadar çıkılabilir ama yavaşlar
        if (kisi && kisi < 30) { d *= kisi / 30; kis.push('az'); } if (g >= 4 && s.dusman != null && r < 1) { d *= g >= 6 ? .35 + .65 * r : .6 + .4 * r; kis.push('bot'); } }
      const kt = KDM.killTaban(o.kills, q.kp); if (kt > d) { d = kt; for (const k of ['az', 'bot']) { const i = kis.indexOf(k); if (i >= 0) kis.splice(i, 1); } } // (158) çok etkisiz hale getiren rütbesine göre en az bu kadar kazanır
      if (d > 0) { if (s.won && s.surv < 180) { d = Math.min(d, 3); kis.push('kisa'); } else if (!s.won && s.surv < 60) { d = 0; kis.push('kisa'); } G.ard = s.surv < 300 ? G.ard + 1 : 0; if (G.ard >= 3) { d *= .25; kis.push('seri'); } }
      if (d > 0 && G.poz >= 400) { d *= G.poz >= 900 ? 0 : G.poz >= 600 ? .2 : .5; kis.push('gunluk'); }
      if (s.muaf) d = Math.max(d, 0); // bağlantısı maç başlamadan koptu ve dönmedi
      else if (s.terk) { G.terk++; d = Math.min(d, 0) - (3 + g * 2) * Math.min(2, 1 + (G.terk - 1) * .25); kis.push('terk'); }
      d = Math.max(-Math.round(q.kp), Math.round(d)); if (d > 0) G.poz += d; }
    q.kp = Math.max(0, q.kp + d); q.en = Math.max(q.en, q.kp); q.t = now; q.mac++; if (s.won) q.win++; else q.olum++; q.kill += say(s.kills); q.dmg += Math.round(say(s.dmg)); q.sure += Math.round(say(s.surv));
    if (q.kp < HAKIM) delete q.ft; s.kpd = d; s.kp1 = q.kp; s.kn1 = modKn(q); R.sen = Math.max(R.sen, s.kn1); this.yansit(a); if (kis.length && !s.puansiz) s.kis = kis; if (KDM.CER_AD[grup(R.en)] !== KDM.CER_AD[grup(enk0)] && grup(R.en) > grup(enk0)) s.cy = KDM.CER_AD[grup(R.en)]; // yeni açılan çerçeve
    delete s.ol; delete s.gd; if (this.C.H) this.aday(a); this.kirli = true; return s; }

  // sunucu sahibinin verdiği seviye (yetki.js › seviye): L = { gid: [veriliş damgası, seviye] }. Her damga bir kez uygulanır; daha yüksek seviyeye dokunulmaz, oyuncu oradan ilerlemeye devam eder
  seviyeVer(L) { let n = 0; for (const [g, d] of Object.entries(L || {})) { const a = this.C.H.gid.get(g), [t, s] = Array.isArray(d) ? d : []; if (!a || !(t > 0) || !Number.isInteger(s) || s < 1 || s > 100 || a.svT === t) continue; a.svT = t; const p = a.prof ||= {}; if ((p.level || 1) < s) { p.level = s; p.xp = 0; } this.C.H.kirli.add(a); n++; this.gunluk(`${a.gid} hesabına ${s}. seviye verildi`); } return n; }
  // sunucu sahibinin verdiği Fatih (yetki.js › fatih): L = { gid: [veriliş damgası, mod] }. Her damga bir kez uygulanır; sonrası öbür oyuncularla aynıdır (puanı As Hâkimi eşiğinin altına düşerse ya da sezon biterse kaybeder)
  fatihVer(L) { let n = 0; for (const [g, d] of Object.entries(L || {})) { const a = this.C.H.gid.get(g), [t, m] = Array.isArray(d) ? d : []; if (!a || !(t > 0) || !MODLAR.includes(m)) continue; const R = this.al(a); if (R.fv?.[m] === t) continue; a.prof ||= {}; /* hiç oynamamış hesapta da rütbe görünür */ const q = R.m[m]; (R.fv ||= {})[m] = t; q.kp = Math.max(q.kp, HAKIM + 600); q.en = Math.max(q.en, q.kp); this.aday(a); this.yansit(a); this.C.H.kirli.add(a); n++; this.gunluk(`${a.gid} hesabına ${m} modunda Fatih puanı verildi`); } if (n) this.tara(true); return n; }

  // ---- sıralama ve Fatih. Yalnız bu sezon maç yapanlar taranır; değişiklik yoksa hiç çalışmaz.
  aday(a) { const R = a.rank; if (!R) return; tam(R); for (const m of MODLAR) { const q = R.m[m]; if (R.sz === this.s.no && (q.mac > 0 || q.kp >= HAKIM)) this.adays[m].add(a); else this.adays[m].delete(a); } }
  tara(hepsi) { if (!this.kirli && !hepsi) return; const t0 = performance.now(); this.kirli = false; this.taT = Date.now(); const D = new Map(); for (const m of MODLAR) { const T = [], N = new Float64Array(this.adays[m].size); for (const a of this.adays[m]) if (a.rank.sz === this.s.no) { const q = a.rank.m[m]; N[T.length] = -(Math.round(q.kp) * 1e9 + Math.min(q.win, 999) * 1e6 - T.length); T.push(a); } const L = Array.from(N.subarray(0, T.length).sort(), v => T[((v % 1e6) + 1e6) % 1e6]); /* sayı olarak sıralanır: puan, sonra galibiyet, sonra önce gelen */ this.ust[m] = L.slice(0, UST); this.siraP[m] = Int32Array.from(L, a => a.rank.m[m].kp); // puan → sıra ikili aramayla
      let n = 0; for (const a of L) { const q = a.rank.m[m], f = n < this.s.fatih && q.kp >= HAKIM; n++; if (f !== !!q.ft) { if (!D.has(a)) D.set(a, [enIyi(a.rank)[1], a.rank.en]); if (f) { q.ft = 1; a.rank.sen = FATIH; } else delete q.ft; } if (!f && n > this.s.fatih && q.kp < HAKIM) break; } }
    for (const [a, [k0, en0]] of D) { this.yansit(a); this.C.H.kirli.add(a); const [m, k1] = enIyi(a.rank); if (k0 !== k1) this.C.bildir?.(a.gid, { t: 'rk', k: 'fatih', kn0: k0, kn1: k1, kp: a.rank.m[m].kp, kpEn: a.prof?.kpEn, enk: a.rank.en, rm: m, ...(grup(a.rank.en) > grup(en0) ? { cy: KDM.CER_AD[9] } : {}) }); }
    this.taMs = performance.now() - t0; }
  sira(m, a) { const q = a.rank?.m[m]; if (!q || !this.adays[m].has(a)) return 0; const i = this.ust[m].indexOf(a); if (i >= 0) return i + 1; const P = this.siraP[m]; let l = 0, h = P.length; while (l < h) { const o = (l + h) >> 1; if (P[o] > q.kp) l = o + 1; else h = o; } return l + 1; }
  // RP sezonu sürüyorsa (ya da başlayacaksa) rütbe sezonu onunla aynı anda biter. Yeni dönmüş sezon biten RP'ye geri bağlanmaz
  esitle() { let r = null; try { r = this.C.rpBit?.(); } catch (e) { console.error('rank rpBit', e.message); } const s = this.s; if (r?.bit > s.bas && (r.bit !== s.bit || r.gun !== s.gun) && Date.now() < s.bit) { s.bit = r.bit; s.gun = r.gun; this.yazS(); this.gunluk(`rütbe sezonu ${s.no} RP ile birlikte bitecek: ${new Date(s.bit).toISOString()}`); } }
  bak() { this.esitle(); const n = Date.now(); if (n >= this.s.bit) return this.don(n); if (this.kirli && n - this.taT > (+process.env.RANK_TARA_MS || 60000)) this.tara(); }

  // ---- sezon dönüşü: son sıralama saklanır, sezon numarası artar, hesaplar arka planda (ya da ilk kullanımda) kapatılır
  // genel sıralama: her oyuncunun o bakıştaki (1. ya da 3. şahıs) en yüksek puanlı modu sayılır
  genel(a, fp) { const MODLAR = fp ? MOD3.map(m => m + '1') : MOD3; const E = new Map(), iyi = o => { let e = null; for (const m of MODLAR) { const q = o.rank?.m[m]; if (q && this.adays[m].has(o) && (!e || q.kp > o.rank.m[e].kp)) e = m; } return e; }; for (const m of MODLAR) for (const o of this.ust[m]) if (!E.has(o)) E.set(o, iyi(o) || m); const L = [...E].sort((x, y) => y[0].rank.m[y[1]].kp - x[0].rank.m[x[1]].kp || y[0].rank.m[y[1]].win - x[0].rank.m[x[1]].win), tum = new Set(); for (const m of MODLAR) for (const o of this.adays[m]) tum.add(o); const i = L.findIndex(x => x[0] === a), b = iyi(a) || MODLAR[0];
    return { mod: fp ? 'genel1' : 'genel', sz: this.s.no, t: this.taT, L: L.slice(0, UST).map(([o, m], k) => ({ ...this.satir(o, m, k, a), md: m })), top: tum.size, ben: { ...this.satir(a, b, 0), md: b, s: i >= 0 && i < UST ? i + 1 : 0 } }; }
  don(n = Date.now()) { this.kirli = true; this.tara(true); const s = this.s, no = s.no; s.eski[no] = { bas: s.bas, bit: s.bit, ust: Object.fromEntries(MODLAR.map(m => [m, this.ust[m].filter(a => a.rank.m[m].mac > 0).map(a => [a.gid, a.rank.m[m].kp, modKn(a.rank.m[m])])])) }; s.no++; s.bas = n; s.bit = process.env.SEZON_GUN ? n + s.gun * GUN_MS : ucte(n + s.gun * GUN_MS - 3600000) /* 03.00'te dönen sezon yine 03.00'te biter */; this.yazS(); // önce sezon dosyası: yarıda kesilirse hesaplar açılışta kaldığı yerden kapanır
    for (const m of MODLAR) { this.adays[m].clear(); this.ust[m] = []; this.siraP[m] = []; } this.kirli = true; this.gunluk(`sezon ${no} bitti, sezon ${s.no} başladı`); this.supur(); this.C.sezonBitti?.(no); }
  supur() { if (this.sz) return; const L = [...this.C.H.gid.values()].filter(a => a.rank && a.rank.sz < this.s.no); if (!L.length) return; const is = () => { for (const a of L.splice(0, 200)) if (a.rank.sz < this.s.no) { this.al(a); } if (L.length) this.sz = setTimeout(is, 40); else { this.sz = 0; this.kirli = true; this.supur(); } }; this.sz = setTimeout(is, 0); }

  // ---- istemciye giden görünüm (gizli alan yok: kullanıcı adı, oturum, şifre özeti asla girmez)
  ad(a) { return a.prof?.name || 'Oyuncu'; }
  sezon() { const s = this.s; return { no: s.no, bas: s.bas, bit: s.bit, simdi: Date.now(), fatih: s.fatih }; }
  mod(a, m) { const q = a.rank.m[m]; return { kp: q.kp, kn: modKn(q), en: q.en, mac: q.mac, win: q.win, kill: q.kill, olum: q.olum, dmg: q.dmg, sira: this.sira(m, a) }; }
  ozet(a) { const R = this.al(a), [m, kn] = enIyi(R); return { sezon: this.sezon(), kn, en: R.en, sen: R.sen, ana: m, m: Object.fromEntries(MODLAR.map(m => [m, this.mod(a, m)])), cv: KDM.cvGor(R.cv), cr: a.prof?.cr && KDM.cerGecer(a.prof.cr, a.prof) ? a.prof.cr : '', gs: R.gs }; }
  // bk: listeyi isteyen hesap. İstatistiğini gizleyen oyuncunun maç sayıları ona gitmez (salon.js › gorur); sıra, puan ve rütbe sıralamanın kendisidir
  satir(a, m, i, bk) { const q = a.rank.m[m], p = a.prof || {}, giz = bk && bk !== a && this.C.gorur && !this.C.gorur(a, bk, 'i'); return { s: i + 1, g: a.gid, n: this.ad(a), lv: p.level || 1, kp: q.kp, kn: modKn(q), cr: KDM.cerGor(p), ul: a.ulke || '', ...(giz ? {} : { mac: q.mac, win: q.win, kd: Math.round(q.kill / Math.max(1, q.olum) * 100) / 100 }) }; }
  // liste dakikada bir taranır, puanlar ise anlıktır: gönderirken yeniden dizilir ki sıra numarası ile puan birbirini tutsun
  canli(a, m) { const L = this.ust[m].filter(o => o.rank?.m[m]).sort((x, y) => y.rank.m[m].kp - x.rank.m[m].kp || y.rank.m[m].win - x.rank.m[m].win), i = L.indexOf(a); return { L: L.map((o, k) => this.satir(o, m, k, a)), ben: { ...this.satir(a, m, 0), s: i >= 0 ? i + 1 : this.sira(m, a) } }; }
  mesaj(c, m, ack) { const { H } = this.C, a = c.hesap; if (H.dolu('rk' + c.gid, 40, 10000)) return ack(false, 'hiz', 'Çok hızlı istek gönderdin, biraz bekle'); H.art('rk' + c.gid, 10000);
    switch (m.is) {
      case 'al': return ack(true, null, null, this.ozet(a));
      case 'sira': { if (m.mod === 'genel' || m.mod === 'genel1') { this.al(a); return ack(true, null, null, this.genel(a, m.mod === 'genel1')); } if (!MODLAR.includes(m.mod)) return ack(false, 'mod', 'Geçersiz mod'); this.al(a); const no = m.sz == null ? this.s.no : m.sz; if (no !== this.s.no) { const E = Number.isInteger(no) && Object.hasOwn(this.s.eski, no) ? this.s.eski[no] : null; if (!E) return ack(false, 'yok', 'Bu sezonun kaydı yok'); return ack(true, null, null, { mod: m.mod, sz: no, L: (E.ust[m.mod] || []).map(([g, kp, kn], i) => { const o = H.gid.get(g); return { s: i + 1, g, n: o ? this.ad(o) : 'Oyuncu', lv: o?.prof?.level || 1, kp, kn, cr: KDM.cerGor(o?.prof) }; }) }); }
        return ack(true, null, null, { mod: m.mod, sz: no, t: this.taT, ...this.canli(a, m.mod), top: this.siraP[m.mod].length }); }
      case 'cer': { const v = typeof m.c === 'string' ? m.c : null; this.al(a); if (v == null || !KDM.cerGecer(v, a.prof)) return ack(false, 'kilitli', 'Bu çerçeve henüz açılmadı'); a.prof ||= {}; a.prof.cr = v; a.t = Date.now(); H.kirli.add(a); this.C.cerDegisti?.(c); return ack(true, null, null, { cr: v }); }
      case 'kart': { const o = typeof m.gid === 'string' ? H.gid.get(m.gid) : null; if (!o || (o !== a && this.C.engelli?.(o.gid, a.gid))) return ack(false, 'yok', 'Oyuncu bulunamadı'); const R = this.al(o), giz = this.C.gorur && !this.C.gorur(o, a, 'i'), p = giz ? { ...o.prof, matches: 0, wins: 0, kills: 0, deaths: 0 } : o.prof || {}, z = R.gs.find(k => k.en > 0); return ack(true, null, null, { ...(giz ? { gz: 1 } : {}), g: o.gid, n: this.ad(o), lv: p.level || 1, kn: enIyi(R)[1], en: R.en, cr: KDM.cerGor(p), ul: o.ulke || '', mac: say(p.matches), win: say(p.wins), kill: say(p.kills), kd: Math.round(say(p.kills) / Math.max(1, say(p.deaths)) * 100) / 100, m: Object.fromEntries(MODLAR.map(m => [m, (({ kp, kn, mac, win, sira }) => ({ kp, kn, ...(giz ? { mac: 0, win: 0 } : { mac, win }), sira }))(this.mod(o, m))])), gs: z ? { no: z.no, en: z.en } : null }); }
      // başka oyuncunun tam profil sayfası: yalnız aşağıda tek tek yazılan alanlar gider (kullanıcı adı, şifre özeti, oturum, IP, ayarlar, arkadaş listesi asla)
      case 'profil': { const o = typeof m.gid === 'string' ? H.gid.get(m.gid) : null; if (!o || (o !== a && this.C.engelli?.(o.gid, a.gid))) return ack(false, 'yok', 'Oyuncu bulunamadı'); const R = this.al(o), p = o.prof || {}, [ana, kn] = enIyi(R), z = R.gs.find(k => k.en > 0), c2 = this.C.acik?.get(o.gid), giz = !!this.C.gorur && !this.C.gorur(o, a, 'i'), kisa = (v, d = '') => typeof v === 'string' && /^[\w-]{1,24}$/.test(v) ? v : d;
        const eq = {}, sd = {}; let n = 0; for (const [k, v] of Object.entries(p.eq && typeof p.eq === 'object' ? p.eq : {})) if (/^\w{1,16}$/.test(k) && (v === '' || v === 0 || v === 1 || v === true || v === false || kisa(v)) && n++ < 30) eq[k] = v; for (const g of [...KDM.GUN, 'Bicak', 'Bomba', 'Sis']) if (typeof p.sd?.[g] === 'string' && /^[\w.-]{1,24}$/.test(p.sd[g])) sd[g] = p.sd[g];
        const S1 = ['place', 'kills', 'dmg', 'surv', 'xp', 'uc', 'boy', 'takim', 'kisi', 'kal', 'g', 'b', 'kp', 'kpd', 'kn'], hist = (!giz && Array.isArray(p.history) ? p.history : []).slice(0, 20).map(h => { const x = { d: String(h?.d ?? '').slice(0, 32), won: !!h?.won, hr: kisa(h?.hr), rm: kisa(h?.rm) }; for (const k of S1) if (Number.isFinite(h?.[k])) x[k] = h[k]; return x; });
        return ack(true, null, null, { id: o.gid, name: this.ad(o), ul: o.ulke || '', level: p.level || 1, xp: say(p.xp), foto: typeof p.foto === 'string' && /^img\/[\w\/-]+\.(webp|jpg|png)$/.test(p.foto) ? KAR55.fotoTemiz(p.foto) : '', char: KAR55.karTemiz(c2?.kisi?.ch || p.char, o.gid), weapon: kisa(p.weapon, 'M416'), weapon2: kisa(p.weapon2), eq, sd, sk: kisa(p.sk), bm: kisa(p.bm), ed: kisa(p.ed), cr: KDM.cerGor(p), pa: kisa(p.pa), un: kisa(p.un), ...Object.fromEntries(['matches', 'wins', 'kills', 'deaths', 'dmg', 'time', 'best'].map(k => [k, giz ? 0 : say(p[k])])), ...(giz ? { gz: 1 } : {}), kp: R.m[ana].kp, kn, enk: R.en, ana, m: Object.fromEntries(MODLAR.map(m => [m, (({ kp, kn, mac, win, kill, olum, sira }) => ({ kp, kn, ...(giz ? { mac: 0, win: 0, kill: 0, olum: 0 } : { mac, win, kill, olum }), sira }))(this.mod(o, m))])), gs: z ? { no: z.no, en: z.en } : null, history: hist, on: c2 ? (c2.mac ? 2 : 1) : 0, pc: c2?.kisi?.pc || 0 }); }
    } return ack(false, 'is', 'Bilinmeyen istek'); }
  kapat() { clearInterval(this.z); clearTimeout(this.sz); this.sz = 1; }
}
// yalnız hesaplama (H olmadan): birim denemeleri ve H'ye defter bağlanmadan önceki çağrılar için
const YALIN = { s: { no: 1, eski: {} }, C: {}, kirli: false }; Object.setPrototypeOf(YALIN, Rank.prototype);

// Komut satırı: node rank.js geri <yedek dosyası>  → sunucu KAPALIYKEN taşımayı geri alır (kp, kpEn, geçmişteki puanlar ve çerçeve eski değerine döner)
function geri(veri, dosya) { const Y = JSON.parse(fs.readFileSync(dosya, 'utf8')).hesap; let n = 0; for (const g in Y) { const f = path.join(veri, 'hesap', g + '.json'); let a; try { a = JSON.parse(fs.readFileSync(f, 'utf8')); } catch { continue; } if (!a.rank) continue; const y = Y[g], p = a.prof; fs.writeFileSync(f + '.rank', JSON.stringify(a.rank), { mode: 0o600 }); delete a.rank; if (p) { const h = Array.isArray(p.history) ? p.history : [], yeniSay = Math.max(0, h.length - y.h.length); p.kp = y.kp; p.kpEn = y.kpEn; p.cr = y.cr; p.history = h.slice(yeniSay).map((x, i) => { const { kn, rm, ...o } = x; return y.h[i] == null ? o : { ...o, kp: y.h[i] }; }); delete p.kn; delete p.enk; delete p.cv; } const t = f + '.tmp'; fs.writeFileSync(t, JSON.stringify(a), { mode: 0o600 }); fs.renameSync(t, f); n++; } return n; }
module.exports = { Rank, YALIN, MODLAR, yeni, goc, ucte, enIyi, modKn, geri };
if (require.main === module) { const [, , is, f] = process.argv, V = path.resolve(process.env.DATA_DIR || path.join(__dirname, 'veri')); if (is !== 'geri' || !f) { console.error('Kullanım (sunucu kapalıyken): node rank.js geri <rank_yedek_….json>'); process.exit(1); } console.log(geri(V, path.resolve(f)) + ' hesap eski kademe düzenine döndü'); }
