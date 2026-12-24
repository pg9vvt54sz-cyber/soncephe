// SON CEPHE – omuzdan atılan güdümlü füze (sürüm 52, Çanakkale yardım sandığı). Uçuş, güdüm, patlama ve hasar burada hesaplanır; telefon yalnız çizer.
// Kilit: oyuncu hedefi bildirir (fzK), görüş hattı ile menzil kilit süresince burada izlenir. Kilit yoksa ya da bozulduysa füze düz gider.
'use strict';
const FZ = { hiz: 90, don: 1.9, omur: 6.2, menzil: 400, kilit: 1.2, ara: 3500, R: 7, hasar: 130, arac: 1400, heli: 1400, en: 10, koni: .62 }; // don: güdümün en çok dönüşü (radyan/sn), en: kişinin taşıyabileceği füze, koni: kilit açısı
const say = v => typeof v === 'number' && Number.isFinite(v), sin = (v, a, b) => v < a ? a : v > b ? b : v, y2 = v => Math.round(v * 100) / 100, y3 = v => Math.round(v * 1000) / 1000;
const heli = M => { const h = (M.hc || M.hucum)?.heli; return h && h.can > 0 ? h : null; };
// hedefin orta noktası; yoksa ya da artık vurulamazsa null
function yer(M, h) { if (h === 'heli') { const q = heli(M); return q && { x: q.x, y: q.y, z: q.z }; } const a = Number.isInteger(h) ? M.arac[h] : null; return a && a.can > 0 && !a.patladi ? { x: a.x, y: a.y + 1.2, z: a.z, a } : null; }
const goz = u => ({ x: u.x, y: u.y + (u.durus === 2 ? .4 : u.durus === 1 ? 1.05 : 1.55), z: u.z });
const elde = (M, u) => u.silah === 'Fuzeatar' && u.al && !u.dn && u.durum === 3 && u.vh < 0 && M.faz === 'savas';
// kilitlenebilir mi: dolu ve düşman hedef, menzil, bakış açısı, arada duvar ve tepe olmaması
function uygun(M, u, h, koni = FZ.koni) { const t = yer(M, h); if (!t || t.a && (!t.a.kol.some(Boolean) || t.a.kol.some(q => q && q.tk === u.tk))) return null; const g = goz(u), dx = t.x - g.x, dy = t.y - g.y, dz = t.z - g.z, L = Math.hypot(dx, dy, dz); if (L > FZ.menzil || L < 6) return null; const c = Math.cos(u.pitch || 0); if ((dx * -Math.sin(u.yaw) * c + dy * Math.sin(u.pitch || 0) + dz * -Math.cos(u.yaw) * c) / L < Math.cos(koni)) return null; return M.H.gorur(g.x, g.y, g.z, t.x, t.y + (t.a ? .3 : 0), t.z, 3) ? t : null; }
// hedef aracın içindekilere uyarı: 1 kilitlendi, 2 füze geliyor, 0 bitti
function uyar(M, h, s) { const a = Number.isInteger(h) ? M.arac[h] : null; if (a) for (const q of a.kol) if (q && !q.bot) M.yolla(q, { k: 'fzU', s }); }
function coz(M, u) { const k = u.fzK; u.fzK = null; if (k?.ok) uyar(M, k.h, 0); }
const sayi = (M, u) => M.yolla(u, { k: 'fzM', n: u.esya.fuze | 0 });
// yerden füze: kişi en çok 10 taşır, artanı yerde kalır. Dönen: alınan sayı
function al(M, u, l) { const v = u.esya.fuze | 0, n = Math.min(l.n || 1, FZ.en - v), kal = (l.n || 1) - n; u.esya.fuze = v + n; if (kal > 0) { const id = 'd' + (++M.dno), q = { id, kind: 'fuze', n: kal, x: l.x, y: l.y, z: l.z }; M.ganimet.set(id, q); M.herkes({ k: 'dr', ...q, i: u.i }); } return n; }
function kilit(M, u, m, now) { if (now - (u.fzkT || 0) < 80) return; u.fzkT = now; const h = m.h === 'heli' || Number.isInteger(m.h) ? m.h : null; if (u.fzK && u.fzK.h === h) return; coz(M, u); if (h === null || !elde(M, u) || !(u.esya.fuze > 0) || !uygun(M, u, h)) return; u.fzK = { h, t: now, son: now, ok: 0, yok: 0 }; (M.fzL ||= new Set()).add(u); }
function at(M, u, m, now) { if (!elde(M, u) || ![m.a, m.b, m.c].every(say) || !(u.esya.fuze > 0) || now - (u.fzT || 0) < FZ.ara * .95) return sayi(M, u); const L = Math.hypot(m.a, m.b, m.c); if (!(L > .5 && L < 2)) return; let dx = m.a / L, dy = m.b / L, dz = m.c / L; const bx = -Math.sin(u.yaw), bz = -Math.cos(u.yaw), yt = Math.hypot(dx, dz) || 1e-6; if ((dx * bx + dz * bz) / yt < .55 && Math.abs(dy) < .95) return sayi(M, u); // baktığı yönden çok ayrı atılamaz
  u.fzT = now; u.esya.fuze--; const k = u.fzK, h = k && m.h === k.h && now - k.t >= FZ.kilit * 1000 - 150 && uygun(M, u, k.h) ? k.h : null; if (h == null) coz(M, u); else { u.fzK = null; uyar(M, h, 2); }
  const g = goz(u), e = Math.max(0, Math.min(.9, M.H.isin(g.x, g.y, g.z, dx, dy, dz, 1.2) - .3)), s = { n: M.fzN = (M.fzN || 0) + 1, x: g.x + dx * e, y: g.y + dy * e, z: g.z + dz * e, dx, dy, dz, t: 0, by: u, h }; (M.fuzeler ||= []).push(s); M.ses(u.x, u.z, 260, u.tk); u.atT = M.t; sayi(M, u);
  M.yayin3({ k: 'fzA', n: s.n, i: u.i, x: y2(s.x), y: y2(s.y), z: y2(s.z), a: y3(dx), b: y3(dy), c: y3(dz), ...(h == null ? {} : { h }) }, u.x, u.z, 700); }
// patlama: duvar ve siper korur (patla ile gorur). Doğrudan değen araç tam hasar alır; tank iki, öbür araçlar bir füzede kullanılamaz olur
function patlat(M, s, v, hv) { const { x, y, z, by } = s; M.patla(x, y, z, FZ.R, FZ.hasar, by, 'fuze'); M.yayin3({ k: 'fzP', n: s.n, x: y2(x), y: y2(y), z: y2(z), r: FZ.R }, x, z, 700); if (s.h != null) uyar(M, s.h, 0);
  for (const a of [...M.arac]) { if (!(a.can > 0)) continue; const tam = a.t.yuk ? FZ.arac : Math.max(FZ.arac, a.t.can); if (a === v) { if (a.t.siper && (a.fzS = (a.fzS || 0) + 1) >= 2) a.can = Math.min(a.can, 1); /* ikinci füzede kesin patlar */ M.aracHasar(a, tam, by, 'fuze'); continue; } const r = FZ.R + (a.t.r || 2.4) * .5, d = Math.hypot(a.x - x, a.y + 1.2 - y, a.z - z); if (d < r && M.H.gorur(x, y + .4, z, a.x, a.y + 1.4, a.z, 2.6)) M.aracHasar(a, FZ.arac * (a.t.siper ? .25 : .6) * (1 - d / r), by, 'fuze'); }
  if (hv) (M.hc || M.hucum).heliVur?.(FZ.heli, by); }
function ucus(M, dt) { const L = M.fuzeler; for (let i = L.length - 1; i >= 0; i--) { const s = L[i]; let bit = false, v = null, hv = false; const q = dt / 3;
    for (let k = 0; k < 3 && !bit; k++) { const t = s.h != null ? yer(M, s.h) : null; if (t) { // güdüm: hedefin yönüne sınırlı hızla döner
        const ex = t.x - s.x, ey = t.y - s.y, ez = t.z - s.z, E = Math.hypot(ex, ey, ez) || 1, c = sin((ex * s.dx + ey * s.dy + ez * s.dz) / E, -1, 1), ac = Math.acos(c); if (ac > 1e-4) { const f = Math.min(1, FZ.don * q / ac), A = Math.sin((1 - f) * ac) / Math.sin(ac), B = Math.sin(f * ac) / Math.sin(ac); if (Number.isFinite(A) && Math.sin(ac) > 1e-4) { s.dx = s.dx * A + ex / E * B; s.dy = s.dy * A + ey / E * B; s.dz = s.dz * A + ez / E * B; const n = Math.hypot(s.dx, s.dy, s.dz) || 1; s.dx /= n; s.dy /= n; s.dz /= n; } } }
      let en = FZ.hiz * q; const r = M.H.isin(s.x, s.y, s.z, s.dx, s.dy, s.dz, en); if (r < en) { en = Math.max(0, r - .3); bit = true; }
      const yk = (x, y, z, R) => { const e = (x - s.x) * s.dx + (y - s.y) * s.dy + (z - s.z) * s.dz; if (e < -.5 || e > en + R) return -1; const c = sin(e, 0, en); return Math.hypot(s.x + s.dx * c - x, s.y + s.dy * c - y, s.z + s.dz * c - z) < R ? Math.max(0, c - R * .5) : -1; };
      if (s.t > .05) for (const a of M.arac) { if (a.patladi) continue; const e = yk(a.x, a.y + 1.2, a.z, (a.t.r || 2.4) * .8); if (e >= 0 && e <= en) { en = e; v = a; bit = true; } }
      for (const u of M.birim) { if (!u.al || u.durum < 2 || u === s.by || u.tk === s.by.tk || u.vh >= 0) continue; const e = yk(u.x, u.y + (u.durus === 2 ? .3 : .95), u.z, .7); if (e >= 0 && e <= en) { en = e; v = null; bit = true; } }
      const h = heli(M); if (h) { const e = yk(h.x, h.y, h.z, 4.5); if (e >= 0 && e <= en) { en = e; v = null; hv = bit = true; } }
      s.x += s.dx * en; s.y += s.dy * en; s.z += s.dz * en; s.t += q; }
    if (bit || s.t > FZ.omur || Math.abs(s.x) > M.H.X + 200 || Math.abs(s.z) > M.H.Z + 200) { L.splice(i, 1); patlat(M, s, v, hv); } } }
function adim(M, dt) { if (M.fuzeler?.length) ucus(M, dt); if (!M.fzL?.size) return; const now = Date.now(); for (const u of M.fzL) { const k = u.fzK; if (!k) { M.fzL.delete(u); continue; } if (now - k.son < 240) continue; k.son = now; if (!elde(M, u) || !uygun(M, u, k.h, FZ.koni + .1)) { if (++k.yok > 1) { coz(M, u); M.yolla(u, { k: 'fzK', h: null }); } continue; } k.yok = 0; if (!k.ok && now - k.t >= FZ.kilit * 1000) { k.ok = 1; k.uy = now; uyar(M, k.h, 1); } else if (k.ok && now - k.uy > 2500) { k.uy = now; uyar(M, k.h, 1); } } }
module.exports = { FZ, al, kilit, at, adim, uygun };
