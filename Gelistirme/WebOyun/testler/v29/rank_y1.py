import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(V+'kademe.js') as g:
    g.r("// SON CEPHE – kademe (rank) puanı ve görünüm kilitleri. Tek doğru kaynak sunucudur; telefondaki kademe.js/desen.js yalnız gösterir.\n","// SON CEPHE – rütbe (rank) puanı ve görünüm kilitleri. Tek doğru kaynak sunucudur; telefondaki kademe.js/desen.js yalnız gösterir. Sezon, sıralama ve modlar rank.js'te.\n")
    g.x("// Sıra: Gümüş I…V","// Maç başarımı","""// Sıra: Bronz, Gümüş, Altın, Platin, Elmas, Taç (her biri I…V) → As, As Ustası (★1…★5) → As Hâkimi (★1…★50) → Fatih. Yeni hesap Bronz I (0 puan) ile başlar.
// Rütbe numarası k: 0-29 alt kademeler, 30-34 As, 35-39 As Ustası, 40-89 As Hâkimi, 100 Fatih. Fatih puanla değil, sezon sıralamasıyla verilir (rank.js).
'use strict';
const GRUP = [['Bronz', 80], ['Gümüş', 100], ['Altın', 120], ['Platin', 150], ['Elmas', 180], ['Taç', 200], ['As', 120], ['As Ustası', 140], ['As Hâkimi', 150], ['Fatih', 0]]; // [ad, bir alt kademenin ya da yıldızın puan genişliği]
const ESIK = []; let HAKIM = 0; for (const [, g] of GRUP.slice(0, 8)) for (let i = 0; i < 5; i++) { ESIK.push(HAKIM); HAKIM += g; } ESIK.push(HAKIM); // 41 eşik; sonuncusu As Hâkimi
const FATIH = 100, kademe = kp => { if (kp >= HAKIM) return 40 + Math.min(49, Math.floor((kp - HAKIM) / 150)); let i = 39; while (i > 0 && !(kp >= ESIK[i])) i--; return i; }, grup = k => k >= FATIH ? 9 : k >= 40 ? 8 : Math.max(0, Math.floor(k / 5) || 0);
const rutbe = p => p ? Number.isInteger(p.kn) ? p.kn : kademe(p.kp || 0) : 0; // oyuncunun gösterilen rütbesi (kn'yi rank.js yazar)

// ---- eski düzen (Gümüş, Altın, Platin, Taç, As I…V, Fatih): aynı ad, aynı alt kademe, alt kademe içinde aynı oran
const ESKI = [[1, 100], [2, 120], [3, 150], [5, 200], [6, 250]], ESKI_FATIH = 4100;
function goc(kp) { kp = Number.isFinite(kp) && kp > 0 ? kp : 0; if (kp >= ESKI_FATIH) return Math.round(HAKIM + kp - ESKI_FATIH); let t = 0; for (const [g, w] of ESKI) { if (kp < t + 5 * w) { const i = Math.floor((kp - t) / w); return ESIK[g * 5 + i] + Math.floor((kp - t - i * w) / w * GRUP[g][1]); } t += 5 * w; } }
// Görünüm kilitlerindeki kd numaraları değişmedi (0 Gümüş, 1 Altın, 2 Platin, 3 Taç, 4 As, 5 Fatih); yeni rütbe grubu → açtığı en yüksek kd
const KILIT = [0, 0, 1, 2, 2, 3, 4, 4, 4, 5], enGrup = p => Math.max(grup(p?.enk | 0), grup(kademe(Math.max(p?.kp || 0, p?.kpEn || 0))));

""")
    g.x("// Maç başarımı (0-100)","function basari","// Maç başarımı (0-100): takım sırası 46, etkisiz hale getirme 24 (gerçek oyuncu 5, bot 1,6), hasar 10, hayatta kalma 10, kaldırılan takım arkadaşı 4 (kişi başı 2), galibiyet 6.\n")
    g.r("return 50 * Math.pow(1 - p, 1.6)","return 46 * Math.pow(1 - p, 1.6)")
    g.r("+ (s.won ? 6 : 0); }","+ Math.min(4, (s.kal || 0) * 2) + (s.won ? 6 : 0); }")
    g.r("// Her kademenin beklediği","// Her rütbenin beklediği")
    g.r("const AYAR = [[16, .56, .30, 28, 6], [30, .50, .50, 24, 14], [42, .45, .68, 21, 20], [54, .40, .85, 18, 27], [63, .35, 1, 15, 33], [70, .30, 1.15, 12, 40]];","const AYAR = [[10, .60, .20, 30, 4], [16, .56, .30, 28, 6], [30, .50, .50, 24, 14], [42, .45, .68, 21, 20], [48, .42, .77, 20, 24], [54, .40, .85, 18, 27], [63, .35, 1, 15, 33], [67, .32, 1.08, 13, 37], [70, .30, 1.15, 12, 40]];")
    g.r("const g = grup(kademe(kp)), gk","const g = [0, 0, 1, 2, 2.5, 3, 4, 4.5, 5, 5][grup(kademe(kp))], gk")
    g.r("A = AYAR[g], B = AYAR[Math.min(5, g + 1)], u = g < 5 ? (k % 5) / 5 : 0","A = AYAR[Math.min(8, g)], B = AYAR[Math.min(8, g + 1)], u = g < 8 ? (k % 5) / 5 : 0")
    g.r("kd = gereken kademe grubu (0 Gümüş … 5 Fatih; bir kez ulaşmak yeter)","kd = gereken rütbe (0 Gümüş, 1 Altın, 2 Platin, 3 Taç, 4 As, 5 Fatih; bir kez ulaşmak yeter)")
    g.r("const CERCEVE = { tac: ['t', { kd: 3 }], as: ['s', { kd: 4 }], fatih: ['f', { kd: 5 }] };","const CER_AD = ['bronz', 'gumus', 'altin', 'platin', 'elmas', 'tac', 'as', 'asusta', 'ashakim', 'fatih'], CERCEVE = Object.fromEntries(['b', 'g', 'a', 'p', 'e', 't', 's', 'u', 'h', 'f'].map((k, g) => [CER_AD[g], [k, { g }]])); // profil çerçevesi: g = gereken rütbe grubu; 'altin.3' = 3. sezonun damgalı çerçevesi (yalnız p.cv listesindekiler)\nconst cerGecer = (c, p) => { if (typeof c !== 'string') return false; const [ad, s, x] = c.split('.'); return Object.hasOwn(CERCEVE, ad) && x === undefined && (s === undefined ? enGrup(p) >= CERCEVE[ad][1].g : Array.isArray(p?.cv) && p.cv.includes(c)); };")
    g.r("(kural.kd || 0) <= grup(kademe(Math.max(p?.kp || 0, p?.kpEn || 0))));","(kural.kd || 0) <= KILIT[enGrup(p)] && (kural.g || 0) <= enGrup(p));")
    g.r("if (!gecer(CERCEVE, p.cr, p, false)) p.cr = '';","if (!cerGecer(p.cr, p)) p.cr = '';")
    g.r("module.exports = { GRUP, ESIK, kademe, grup,","module.exports = { GRUP, ESIK, HAKIM, FATIH, ESKI_FATIH, KILIT, CER_AD, kademe, grup, rutbe, enGrup, goc, cerGecer,")
with F(V+'hesap.js') as g:
    g.r("'best', 'kp', 'kpEn'];","'best', 'kp', 'kpEn', 'kn', 'enk'];")
    g.r("const KDM = require('./kademe.js');\n","const KDM = require('./kademe.js'), RNK = require('./rank.js');\n")
    g.r("y.history = Array.isArray(e.history) ? e.history : []; return y; }","y.history = Array.isArray(e.history) ? e.history : []; y.cv = Array.isArray(e.cv) ? e.cv : []; return y; }")
    g.r("y.kp = y.kpEn = 0;","y.kp = y.kpEn = y.kn = y.enk = 0; y.cv = [];")
    g.r("prof, t: Date.now(), kt: Date.now(), oturum: [] }; this.dizin(a);\n    try","prof, t: Date.now(), kt: Date.now(), oturum: [], rank: RNK.yeni(this.rk?.s.no || 1) }; this.dizin(a);\n    try")
    g.r("a.prof = KDM.temizle(profBirlestir(a.prof, p), this.ozelMi?.(a.gid));","a.prof = profBirlestir(a.prof, p); (this.rk || RNK.YALIN).yansit(a); KDM.temizle(a.prof, this.ozelMi?.(a.gid));")
    g.r("s.kp0 = p.kp; s.kpd = s.puansiz ? 0 : KDM.puan(s, p.kp); p.kp = s.kp1 = Math.max(0, p.kp + s.kpd); p.kpEn = Math.max(p.kpEn, p.kp);","(this.rk || RNK.YALIN).mac(a, s);")
    g.r("kp: s.kp1, kpd: s.kpd, hr: s.hr }","kp: s.kp1, kpd: s.kpd, kn: s.kn1, rm: s.rm, hr: s.hr }")
    g.r("kd: KDM.kademe(a.prof?.kp || 0), cr: a.prof?.cr || '' } : null; }","kd: KDM.rutbe(a.prof), cr: a.prof?.cr || '' } : null; }")
    g.r("ozet(a) { return { ad: a.ad,","ozet(a) { this.rk?.al(a); return { ad: a.ad,")
with F(V+'sosyal.js') as g: g.r("kd: KDM.kademe(a.prof?.kp || 0)","kd: KDM.rutbe(a.prof)")
with F(V+'server.js') as g:
    g.r("KDM = require('./kademe.js');\n","KDM = require('./kademe.js'), { Rank } = require('./rank.js');\n")
    g.r("return { kd: KDM.kademe(p?.kp || 0), cr: p?.cr || '' }; };","return { kd: KDM.rutbe(p), cr: p?.cr || '' }; };")
    g.r("kd: KDM.kademe(c.hesap?.prof?.kp || 0), pc: m.pc","kd: KDM.rutbe(c.hesap?.prof), pc: m.pc")
    g.r("if (u) D.push({ id: u, data: players[u] });","if (u) D.push({ id: u, data: Object.assign(players[u], kadCer(g)) });")
    g.r("const parti = c =>","""const RK = H.rk = new Rank(DATA, { H, acik, gunluk: t => console.log(new Date().toISOString().slice(0, 19), t), engelli: (a, b) => SOS.engelli(a, b), bildir: (g, m) => { const c = acik.get(g); if (!c) return; if (c.kisi) c.kisi.kd = m.kn1; send(c, m); tazele(c); }, sezonBitti: () => { for (const c of acik.values()) send(c, { t: 'rk', k: 'sezon' }); }, // rütbe, sezon, sıralama, çerçeve
  cerDegisti: c => { if (c.kisi) c.kisi.ds = KDM.kodTemiz(c.kisi.ds.slice(0, 9) + (KDM.CERCEVE[c.hesap.prof.cr.split('.')[0]]?.[0] || '-') + c.kisi.ds.slice(10), c.hesap.prof, SOS.ozelMi(c.gid)); for (const g of ilgililer(c)) tazele(acik.get(g)); tazele(c); } });
const parti = c =>""")
    g.r("      case 'kisi': { kisiTemiz(m, c); return; }","      case 'rk': return RK.mesaj(c, m, ack); // rütbe, sezon, sıralama, çerçeve seçimi → rank.js\n      case 'kisi': { kisiTemiz(m, c); return; }")
with F(V+'yonetici.js') as g: g.r("kp: p.kp, kpEn: p.kpEn, level: p.level","kp: p.kp, kpEn: p.kpEn, kn: p.kn, enk: p.enk, cv: p.cv, level: p.level")
with F(V+'mac.js') as g:
    g.r("if (by && !by.bot && by.dmg != null) by.dmg += n;","if (by && !by.bot && by.dmg != null) { by.dmg += n; if (!u.bot) by.gd = (by.gd || 0) + n; }")
    g.r("kim.kills++; if (!u.bot) kim.gk = (kim.gk || 0) + 1; }","kim.kills++; if (!u.bot) { kim.gk = (kim.gk || 0) + 1; (kim.ol ||= []).push(u.gid); } }")
    g.r("kills: u.kills, gk: u.gk || 0, z: u.zk,","kills: u.kills, gk: u.gk || 0, gd: Math.round(u.gd || 0), ol: u.ol || [], dusman: this.gercek.filter(b => b.tk !== u.tk).length, terk: u.erken || undefined, z: u.zk,")
    g.r("else { u.terk = 1; if (u.al) this.ele(u, null, 'terk');","else { u.terk = 1; if (u.al) { u.erken = 1; this.ele(u, null, 'terk'); }")
    g.r("u.dmg = u.kills = u.zk = 0; u.sinT","u.dmg = u.kills = u.zk = u.gk = u.gd = 0; u.ol = []; u.sinT")
    g.r("kp: p.kp, kpEn: p.kpEn, level: p.level","kp: p.kp, kpEn: p.kpEn, kn: p.kn, enk: p.enk, cv: p.cv, level: p.level")
with F(V+'arena.js') as g:
    g.r("if (!u.bot && !kim.bot) kim.gk = (kim.gk || 0) + 1;","if (!u.bot && !kim.bot) { kim.gk = (kim.gk || 0) + 1; (kim.ol ||= []).push(u.gid); }")
    g.r("kills: u.kills, gk: u.gk || 0, dusman:","kills: u.kills, gk: u.gk || 0, gd: Math.round(u.gd || 0), ol: u.ol || [], dusman:")
