// SON CEPHE – Çanakkale'nin maç kuralları. (158) Maç öteki haritalar gibi başlar: 30 sn bekleme alanı → askerî uçak → istenen yerde atlama. (sürüm 145–157: uçaksız, yerde doğma)
// Koruma kişi başınadır: uçakta, havada ve yere indikten sonraki KORU sn boyunca kimse yaralanmaz, o da kimseyi yaralayamaz. İkinci can (can55.js) yerde başlar ve aynı süre korunur.
// Sonradan katılma: ilk GEC sn içinde gelen parti, botların yerine geçer (toplam kişi değişmez) ya da "eksikleri tamamla" açık bir takıma girer. Uçak daha uzun süre havadaysa uçakta, değilse yerde başlar.
'use strict';
const C55 = require('./can55.js'), SS = require('./malzeme52.js');
const say = (v, y) => v != null && v !== '' && Number.isFinite(+v) ? +v : y, KORU = say(process.env.ATES_SN, 10), GEC = say(process.env.GEC_SN, 300), YUK = 150, UCPAY = 14, SESSIZ = 12; // YUK: yerden katılıp oyunu hiç açılmayan oyuncu en çok bu kadar korunur; UCPAY: uçağın bitmesine en az bu kadar varsa (oyun açılırken geçen süre) yeni gelen uçağa biner
const rnd = (a, b) => a + Math.random() * (b - a), y2 = v => Math.round(v * 100) / 100;
const acik = hr => hr === 'canakkale';

// ---- doğuş yeri
const silahSay = (M, x, z, r = 75) => { let n = 0; for (const l of M.ganimet.yakin(x, z, r)) if (l.kind[0] === 'w' && l.kind !== 'w_Fuzeatar' && Math.hypot(l.x - x, l.z - z) < r) n++; return n; };
// ayakta durulacak açık yer: kara, yürünür, üstü açık (evin içi, çadır, tünel değil)
function acikYer(M, x, z, r) { const H = M.H, p = H.yakinBos(x, z, r); if (!p || Math.abs(p.x) > H.X - 40 || Math.abs(p.z) > H.Z - 40 || H.suda(p.x, p.z) || H.sinir && H.sinir(p.x, p.z) > -12 /* haritanın sınırına yakın */) return null; const y = H.yer(p.x, p.z); return H.zemin(p.x, p.z, y + 60) - y < .5 && !H.yuksekSay(p.x, p.z, 1.4).size && !H.dolu(p.x, p.z, .4) ? { x: p.x, z: p.z, y } : null; }
// rasgele bölge: yakınında silah olan, öteki takımlara uzak bir yer. uzak: takımlar arası en az uzaklık (yer kalmazsa azalır). yakin: varsa uygunların buna en yakını (revirden çıkan). tk: uzaklığı aranmayan takım (kendi arkadaşları)
function bolge(M, uzak = 280, yakin = null, tk = -1) { const H = M.H, D = M.blD, b = D && D.var_ ? D : null, K = M.kale, N = H.evNokta, L = M.birim.filter(u => u.al && u.durum === 3 && u.tk !== tk), kb = M.kirmizi?.z; let en = null, ep = -1e9, sec = null, sd = 1e9, n = 0;
  for (let i = 0; i < 320; i++) { if (i && i % 45 === 0) uzak *= .8; const q = N[Math.random() * N.length | 0], p = acikYer(M, q[0] + rnd(-22, 22), q[2] + rnd(-22, 22), 12); if (!p) continue;
    if (b && (Math.hypot(p.x - b.hx, p.z - b.hz) > b.hr * .85 || Math.hypot(p.x - b.x, p.z - b.z) > b.r - 15) || K && Math.hypot(p.x - K.V.x, p.z - K.V.z) < K.R + 70 || kb && Math.hypot(p.x - kb.x, p.z - kb.z) < kb.r + 25) continue;
    let d = 1e9; for (const u of L) { const k = Math.hypot(u.x - p.x, u.z - p.z); if (k < d) d = k; } const s = silahSay(M, p.x, p.z), pu = Math.min(d, 300) + Math.min(s, 3) * 40; if (pu > ep) { ep = pu; en = p; } if (d < uzak || s < 2) continue; if (!yakin) return p; const k = Math.hypot(p.x - yakin.x, p.z - yakin.z); if (k < sd) { sd = k; sec = p; } if (++n >= 14) break; }
  return sec || en || (() => { const [x, z] = H.inis?.[Math.random() * H.inis.length | 0] || [0, 0], p = H.yakinBos(x, z, 20) || { x, z }; return { ...p, y: H.yer(p.x, p.z) }; })(); }
// takımı p'nin çevresine yan yana koyar; gerçek oyuncu en yakın silaha bakar. L: konacak kişiler
function koy(M, L, p) { const T = M.takim[L[0].tk], D = T.uye.filter(q => !L.includes(q) && q.al && q.durum === 3).map(q => [q.x, q.z]), a0 = rnd(0, 6.283); L.forEach((u, i) => { let k = null; for (let j = 0; j < 160 && !k; j++) { const a = a0 + i * 1.571 + j * .7, r = j < 8 ? 2.3 : rnd(2, j < 40 ? 6 : 11), q = acikYer(M, p.x + Math.cos(a) * r, p.z + Math.sin(a) * r, 3); if (q && Math.abs(q.y - p.y) < (j < 40 ? 1.8 : 5) && !D.some(d => Math.hypot(d[0] - q.x, d[1] - q.z) < 1.3)) k = q; } k ||= D.some(d => Math.hypot(d[0] - p.x, d[1] - p.z) < .5) ? { x: p.x + Math.cos(i * 1.571) * .7, z: p.z + Math.sin(i * 1.571) * .7, y: M.H.yer(p.x + Math.cos(i * 1.571) * .7, p.z + Math.sin(i * 1.571) * .7) } : p; D.push([k.x, k.z]);
    u.x = u.ix = k.x; u.z = u.iz = k.z; u.y = k.y; u.durum = 3; u.hak = 40; u.gec.length = 0; if (u.bot) { u.tx = k.x; u.tz = k.z; return; } let s = null, e = 90; for (const l of M.ganimet.yakin(k.x, k.z, 90)) if (l.kind[0] === 'w') { const d = Math.hypot(l.x - k.x, l.z - k.z); if (d < e && d > 2) { e = d; s = l; } } u.yaw = s ? Math.atan2(k.x - s.x, k.z - s.z) : rnd(0, 6.28); }); }
// uçağa binerken: geldi 0 iken koruma süresizdir; iniş onu KORU sn'ye çevirir
const hazirla = (M, L) => { for (const u of L) { u.geldi = 0; u.kor = 1e9; } };
// botların inişi (gerçek oyuncununki ilk yer paketinde: geldi)
function inenler(M) { for (const b of M.birim) if (b.bot && !b.geldi && b.durum === 3) { b.geldi = 1; b.kor = M.t + KORU; } }

// telefonu arka planda kalan (bağlı ama konum yollamayan) oyuncu uçakta ya da paraşütte asılı kalmaz: uçuş bitince yere indirilir. Havadaki vurulamaz, alan da işlemez; böyle biri bütün maçı 1500 m'de bekleyip kazanabiliyordu
function sessizIndir(M, now) { if (M.faz !== 'savas' || M.t < M.OTO + SESSIZ) return; for (const u of M.gercek) { if (!u.al || u.durum > 2 || u.uc55 || u.rv55 || now - u.sonT < SESSIZ * 1000) continue; const H = M.H, h = M.blg ? { x: M.blD.hx, z: M.blD.hz } : { x: 0, z: 0 }; let p = null; for (let k = 0; k <= 1 && !p; k += .02) { const x = u.x + (h.x - u.x) * k, z = u.z + (h.z - u.z) * k; if (!H.suda?.(x, z)) p = H.yakinBos ? H.yakinBos(x, z, 14) : { x, z }; } if (!p) continue;
  u.x = p.x; u.z = p.z; u.y = H.yer(p.x, p.z); u.durum = 3; u.hak = 40; u.gec.length = 0; if (!u.geldi) u.kor = Math.min(u.kor || 0, M.t + YUK); M.yolla(u, { k: 'duz', x: y2(u.x), y: y2(u.y), z: y2(u.z) }); } }

// ---- koruma
const korumali = (M, u) => u.durum < 3 || M.t < (u.kor || 0);
// hasar işlenmeden sorulur: korunan yaralanmaz, korunan başkasını da yaralayamaz. Düşme ve bölge dışı hasarı sürer
function korur(M, u, by, tur) { if (tur === 'dusme' || tur === 'bolge' || tur === 'terk') return false; if (korumali(M, u)) { if (by && by !== u && !by.bot && by.conn && M.t - (by.atkT || -9) > 4 && !M.dost(by, u)) { by.atkT = M.t; M.yolla(by, { k: 'atk', r: korumali(M, by) ? 0 : 1 }); } return true; } if (by && by !== u && by.tk != null && korumali(M, by)) { if (!by.bot && M.t - (by.atkT || -9) > 4) { by.atkT = M.t; M.yolla(by, { k: 'atk', r: 0 }); } return true; } return false; }
const aracKorur = (M, a, by) => a.kol.some(u => u && korumali(M, u)) || !!by && by.tk != null && korumali(M, by);
const ates = (M, u) => { const s = (u.kor || 0) - M.t; M.yolla(u, { k: 'ats', s: s > 0 && u.al ? y2(s) : 0, g: 0 }); }; // s: kalan koruma (sn); g: eski sürümlerde herkes için ateşkes, artık hep 0
// oyuncunun yerdeki ilk konum paketi: indi (ya da yerden katıldı ve ekranı açıldı), koruma süresi buradan işler
function geldi(M, u) { u.geldi = 1; u.kor = M.t + KORU; ates(M, u); }

// ---- süren maça katılma
// uçak havadayken uçaktaki botlar, sonra yerdeki uzak botlar yerini verir; inmekte olan bota dokunulmaz
const ucakta = M => M.t < M.OTO - UCPAY;
const yakinMi = (M, b) => M.gercek.some(u => u.al && Math.hypot(u.x - b.x, u.z - b.z) < 230);
const uzakBot = M => M.birim.filter(b => b.bot && b.al && !b.dn && !b.bos && b.vh < 0 && (ucakta(M) ? b.durum === 1 : b.durum === 3 && !yakinMi(M, b)) && !M.kale?.taraf.has(b.tk));
const takimBul = (M, n) => M.takim.find(t => t.doldur && !t.bitti && t.uye.length + n <= M.boy && t.uye.some(u => !u.bot && u.al && !u.dn && u.conn));
const yerVar = (M, n) => !M.ozel && !M.bitti && !M.kazT && M.t < GEC && M.gercek.length + n <= M.KISI && M.takim.length < 200 && uzakBot(M).length >= n + 4;
// botun yerini boşaltır; numarası yeni oyuncuya geçer. Takımında kimse kalmazsa o takım sessizce kapanır
function botAl(M, n) { const S = uzakBot(M).sort((a, b) => M.takim[a.tk].uye.length - M.takim[b.tk].uye.length || a.tk - b.tk).slice(0, n); for (const b of S) { b.al = 0; b.bos = 1; b.hedef = b.git = b.yol = null; const T = M.takim[b.tk]; T.uye = T.uye.filter(q => q !== b); if (!T.uye.length) T.bitti = true; else for (const q of T.uye) if (q.lider === b) q.lider = T.uye[0]; for (const q of M.birim) if (q.hedef === b) { q.hedef = null; q.hal = 'devriye'; } if (M.silahSahip) for (const [k, v] of M.silahSahip) if (v === b) M.silahSahip.delete(k); } return S.map(b => b.i); }
function katil(M, P, doldur) { let T = doldur && P.length < M.boy ? takimBul(M, P.length) : null; const eski = T ? T.uye.filter(u => u.al && !u.bot) : [], no = botAl(M, P.length); if (!T) { T = { id: M.takim.length, uye: [], doldur: false, bitti: false }; M.takim.push(T); } T.doldur = !!doldur;
  const L = P.map((c, j) => M.oyuncu(c, T, no[j])); const hv = ucakta(M); for (const u of L) { M.donat(u); u.yl = hv ? 2 : 1; u.geldi = 0; u.kor = hv ? 1e9 : M.t + YUK; u.katT = Math.max(M.t, 6); for (const q of M.alici) q.bes.delete(u.i); } M.gercekBas = M.gercek.length; const h = eski.find(u => !u.dn && u.durum === 3 && u.vh < 0) || eski[0]; SS.verKisi(M, L); C55.katil(M, T, L); if (hv) { const p = M.ucak(M.t); for (const u of L) { u.x = p.x; u.y = p.y; u.z = p.z; } } else koy(M, L, h && acikYer(M, h.x, h.z, 12) || bolge(M, 200));
  for (const u of L) M.basla(u); const K = L.map(u => M.kart(u)); for (const u of M.alici) if (!L.includes(u) && u.conn) M.yolla(u, { k: 'kisi', L: K, c55: C55.roller(T), uye: u.tk === T.id ? M.uyeler(T) : undefined }); M.S.C.basladi?.(M); M.sayim(); M.takimBilgi(); M.S.gunluk(`maç ${M.id} sürerken ${L.length} oyuncu katıldı (${Math.round(M.t)}. sn), takım ${T.id}`); }
module.exports = { KORU, GEC, acik, bolge, koy, acikYer, silahSay, hazirla, inenler, sessizIndir, korumali, korur, aracKorur, ates, geldi, yerVar, takimBul, katil };
