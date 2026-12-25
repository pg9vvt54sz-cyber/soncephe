// SON CEPHE – maç içi hile denetimi (mac.js çağırır). Paylar gecikmeli telefon oyuncusuna göre geniştir: kuşkuda oyuncu haklı sayılır.
'use strict';
const BAS = [1.57, 1.05, .3]; // başın ortası (m): ayakta, çömelik, yatık
const goz = u => u.y + (u.durus === 2 ? .4 : u.durus === 1 ? 1.1 : 1.6);
// "Kafa vuruşu" bildirimi: mermi, hedefin son 1 sn'deki yerlerinden birinde baş hizasından geçmiş mi? Geçmediyse vuruş gövdeden sayılır (reddedilmez).
function kafaMi(h, m, a, b, c, now) {
  const P = [[now, h.x, h.y, h.z, h.durus], ...h.gec.filter(q => now - q[0] <= 1000).reverse()]; let alt = 9, ust = 0, yat = !!h.dn;
  for (const q of P) { const y = BAS[q[4] ?? h.durus] ?? BAS[0]; alt = Math.min(alt, y); ust = Math.max(ust, y); if (y < .5) yat = true; }
  if (h.bot) { alt -= .3; ust = Math.max(ust, BAS[0]); } // botun eski yerleri ve duruşları tutulmaz: pay geniş
  const yan = h.bot ? 1.65 : yat ? 1.25 : h.vh >= 0 ? 1.2 : .75, orta = (alt + ust) / 2;
  for (let i = 0; i < P.length; i++) { const p = P[i], q = P[i + 1] || p, N = q === p ? 1 : 4;
    for (let k = 0; k < N; k++) { const f = k / N, x = p[1] + (q[1] - p[1]) * f, y = p[2] + (q[2] - p[2]) * f, z = p[3] + (q[3] - p[3]) * f, t = (x - m.x) * a + (y + orta - m.y) * b + (z - m.zz) * c; if (t < 0) continue;
      const v = m.y + b * t - y; if (Math.hypot(m.x + a * t - x, m.zz + c * t - z) <= yan && v >= alt - .42 && v <= ust + .5) return true; } }
  return false; }
// Atışın (ya da bombanın) çıktığı nokta oyuncunun yanında mı, yoksa duvarın öbür yanında mı? Son yarım saniyedeki yerleri de geçerlidir.
function cikis(H, u, m, now) { if (u.vh >= 0) return true; const g = goz(u), d = g - u.y; if (Math.hypot(m.x - u.x, m.y - g, m.zz - u.z) < .6 || H.gorur(u.x, g, u.z, m.x, m.y, m.zz, .35)) return true;
  for (let i = u.gec.length - 1, n = 0; i >= 0 && n < 5 && now - u.gec[i][0] < 500; i -= 2, n++) { const q = u.gec[i]; if (H.gorur(q[1], q[2] + d, q[3], m.x, m.y, m.zz, .35)) return true; } return false; }
// Bıçak: arada duvar var mı? İki tarafın son yarım saniyedeki yerlerinden biri açıksa vuruş geçerli.
function bicak(H, u, h, now) { if (Math.hypot(h.x - u.x, h.z - u.z) < .9) return true; const a = u.durus === 2 ? .5 : 1.2, b = h.dn || h.durus === 2 ? .4 : 1.1, son = o => [[now, o.x, o.y, o.z], ...o.gec.filter(q => now - q[0] < 500).filter((q, i) => i % 3 === 0)];
  for (const p of son(u)) for (const q of son(h)) if (H.gorur(p[1], p[2] + a, p[3], q[1], q[2] + b, q[3], .5)) return true; return false; }
// Yükselme: zamanla dolan hak (zıplama, merdiven, yokuş, tırmanma sığar) + altında hiçbir zemin yokken yükselme sınırı + yerin altı. true: konum kabul edilmez
function dikey(H, u, x, y, z, yuk, gec, arac) {
  const hiz = u.durum === 2 ? 3 : arac ? 24 : 12, en = arac ? 24 : 12; /* dik yamaca hızla çıkan araca geniş pay */ u.yHak = Math.min(en, (u.yHak ?? en) + hiz * Math.max(0, gec)); if (yuk > u.yHak + .3) return true;
  if (y < H.zemin(x, z, y) - 5) return true; // köprü ve geçit altı için o yükseklikteki zemine bakılır
  if (u.durum !== 3) { if (yuk > 0) u.yHak -= yuk; return false; }
  if (yuk > 0 || u.hava) { const bos = y - H.zemin(x, z, y) > 6 && H.isin(x, y + .3, z, 0, -1, 0, 7) > 6; if (!bos) u.hava = 0; else if (yuk > 0) { if ((u.hava || 0) + yuk > (arac ? 14 : 4)) return true; u.hava = (u.hava || 0) + yuk; } }
  if (yuk > 0) u.yHak -= yuk; return false; }
// Siperden çıkış (sürüm 55): duvara tutunup tırmanmak 1,2 sn'den uzun sürer. Derin siper tabanından kenara, neredeyse yana gitmeden .16–.25 sn'den kısa sürede "ışınlanan" konum kabul edilmez. Rampa ve merdiven etkilenmez.
// Süre, kabul edilen son derin konumun geldiği andan sayılır (ağ ya da telefon takılınca iletiler gecikir); birikip aynı anda gelen iletilerde ara adımlar (en çok .8 m) kanıt sayılır. Yoksa dürüst oyuncu merdivenin ortasından geri çekilip düşüyordu.
function siperden(H, u, x, y, z, now) { const SP = H.SP; if (!SP) return false; const on = u.sipZ ?? now; u.sipZ = now; if (SP.siperde(u.x, u.z, u.y) && SP.R.h - u.y > 1.5) u.sipT = [Math.max(on, now - 1500), u.x, u.y, u.z, 0, y]; const s = u.sipT; if (!s) return false; if (Math.abs(y - (s[4] ? s[5] : s[2])) <= .8) s[4]++; else s[4] = -99; s[5] = y; if (now - s[0] > 1500) { u.sipT = null; return false; }
  const yk = y - s[2]; if (yk < 1.6 || SP.siperde(x, z, y) || Math.hypot(x - s[1], z - s[3]) > 2.6) return false; if (now - s[0] >= (yk < 2 ? 160 : 250) || s[4] >= 3) { u.sipT = null; return false; } return true; }
module.exports = { kafaMi, cikis, bicak, dikey, siperden };
