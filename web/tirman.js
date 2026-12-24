// SON CEPHE – zıplama butonuyla pencereden geçme, engelin üstünden atlama ve üstüne tırmanma.
// Çarpışma kutuları (bütün haritalarda eksenlere paralel) duvarın yönüne göre kesit olarak okunur: eşik, tavan, kalınlık ve ardındaki boş yer ölçülür.
// Geçişin sonunda ayakta duracak boş yer yoksa hareket hiç başlamaz. Three.js bilmez; sayfada ve denemede aynı kod çalışır.
const clamp = (v, a, b) => v < a ? a : v > b ? b : v, ss = x => { x = clamp(x, 0, 1); return x * x * (3 - 2 * x); };
export const YUK = { az: .5, cok: 2.3, gecis: 1.06, ayakta: 1.62, kalin: .95, yari: .26 }; // engel yüksekliği sınırları, geçiş için gereken boşluk, en çok duvar kalınlığı, gövdenin yarı genişliği
export function tirmanKur(C) { // C: boxesNear(x,z,r), groundAt(x,z,y), boxTopAt(x,z,y), collide(p,r,y), Vec
  const _t = new C.Vec();
  const bos = (x, y, z, r) => { _t.set(x, y, z); C.collide(_t, r, y); return Math.hypot(_t.x - x, _t.z - z) < .03; };
  const zemin = (x, z, y) => Math.max(C.groundAt(x, z, y - .43), C.boxTopAt(x, z, y - .43)); // y'den yüksek olmayan en üst yüzey
  // n: duvara doğru birim eksen. Dönen: { tip, h, yol noktaları, puan }
  function eksen(p, yaw, n, erisim) { const y = p.pos.y, R = p.radius || .38, fx = -Math.sin(yaw), fz = -Math.cos(yaw), bak = fx * n[0] + fz * n[1]; if (bak < .5) return null; const lx = n[1] ? 1 : 0, lz = n[1] ? 0 : 1, yana = (fx * lx + fz * lz) / bak;
    const K = []; for (const b of C.boxesNear(p.pos.x + n[0] * 1.6, p.pos.z + n[1] * 1.6, 3.2)) { if (b.ray || b.kapi || b.h <= y + .3 || (b.y0 != null && b.y0 > y + YUK.cok + 2.2)) continue; const ax = b.x0 - p.pos.x, bx = b.x1 - p.pos.x, az = b.z0 - p.pos.z, bz = b.z1 - p.pos.z, d0 = n[0] ? (n[0] > 0 ? ax : -bx) : (n[1] > 0 ? az : -bz), d1 = n[0] ? (n[0] > 0 ? bx : -ax) : (n[1] > 0 ? bz : -az), u0 = lx ? ax : az, u1 = lx ? bx : bz; if (d1 < -.15 || d0 > 4 || u1 < -1.4 || u0 > 1.4) continue; K.push({ d0, d1, u0, u1, a: b.y0 ?? -99, h: b.h }); }
    if (!K.length) return null; const dx = (d, u) => p.pos.x + n[0] * d + lx * u, dz = (d, u) => p.pos.z + n[1] * d + lz * u;
    const dene = u => { const S = K.filter(k => k.u1 > u - YUK.yari && k.u0 < u + YUK.yari); let yuz = 1e9; for (const k of S) if (k.h > y + YUK.az - .02 && k.a < y + 1.3 && k.d1 > .1 && k.d0 < yuz) yuz = k.d0; if (yuz - R > erisim || yuz < -.2) return null;
      const es = [...new Set(S.filter(k => k.d0 < yuz + .3 && k.d1 > .1 && k.h >= y + YUK.az && k.h <= y + YUK.cok).map(k => k.h))].sort((a, b) => a - b);
      for (const s of es) { const engel = pay => { let d = 1e9; for (const k of S) if (k.h > s + .05 && k.a < s + pay && k.d1 > -.1 && k.d0 < d) d = k.d0; return d; }, Dg = engel(YUK.gecis); if (Dg <= yuz + .1) continue; // eşiğin üstü duvar
        let ilk = yuz; for (const k of S) if (k.d0 <= yuz + .06 && k.h >= s - .3 && k.h <= s + .05 && k.a < s - .3) ilk = Math.max(ilk, k.d1); let son = ilk, d = 1; while (d) { d = 0; for (const k of S) if (k.d0 <= son + .06 && k.d1 > son + .001 && k.h >= s - .3 && k.h <= s + .05) { son = k.d1; d = 1; } } const h = s - y, bas = Math.max(0, yuz - .3), yanBos = Math.abs(u) < .03 || bos(dx(bas, u), y, dz(bas, u), Math.min(R, Math.max(.2, yuz - bas - .02)));
        if (!yanBos) continue;
        const acik = engel(YUK.ayakta); for (const uc of son > ilk ? [ilk, son] : [son]) if (uc - yuz <= YUK.kalin) for (let j = 0; j < 6; j++) { const dl = uc + R + .07 + j * .13, x = dx(dl, u), z = dz(dl, u); if (Dg < dl + .22) break; const g = zemin(x, z, s); if (g > s - .22 && acik > dl + .1) continue; // üstü açık ve arkası aynı yükseklikte: üstüne çıkılır (pencerenin ardında masa varsa masaya geçilir)
            if (!bos(x, g, z, R)) continue; let ok = 1; for (let q = g + .7; q < s && ok; q += .7) ok = bos(x, q, z, R); if (!ok) continue; const dus = s - g > 1.45; return { tip: engel(1.55) > dl + .1 ? 'atla' : 'pencere', h, s, u, d: [bas, (yuz + uc) / 2, dl], uc, g, dus }; }
        // üstüne çık
        for (const ek of [.42, .6, .3]) { const dl = yuz + ek, x = dx(dl, u), z = dz(dl, u); if (engel(YUK.ayakta) < dl + .3) continue; const g = zemin(x, z, s + .3); if (Math.abs(g - s) > .3 || !bos(x, g, z, R)) continue; return { tip: 'tirman', h, s, u, d: [bas, yuz + .1, dl], g }; } }
      return null; };
    let en = null, ep = 1e9; const say = 10, ad = .075, SO = new Map(), al = i => { if (!SO.has(i)) SO.set(i, dene(i * ad)); return SO.get(i); };
    for (let i = -say; i <= say; i++) { const o = al(i); if (!o) continue; const hedef = clamp(yana * Math.max(.2, o.d[1]), -.6, .6), kenar = (al(i - 1) ? 0 : .12) + (al(i + 1) ? 0 : .12), q = Math.abs(o.u - hedef) + kenar + (1 - bak) * .8 + o.d[0] * .25; if (q < ep) { ep = q; en = o; } }
    if (!en) return null; const N = (d, u, yy) => ({ x: dx(d, u), y: yy, z: dz(d, u) }); en.puan = ep; en.yaw = Math.atan2(-n[0], -n[1]); en.P = [{ x: p.pos.x, y, z: p.pos.z }, N(en.d[0], en.u, y), N(en.d[1], en.u, en.s), N(en.d[2], en.u, en.g)]; return en; }
  // p: { pos, yaw, radius, hiz }. Önünde geçilecek yer yoksa null
  function bul(p) { const e = .72 + Math.min(.75, (p.hiz || 0) * .11), a = eksen(p, p.yaw, Math.abs(Math.sin(p.yaw)) > Math.abs(Math.cos(p.yaw)) ? [-Math.sign(Math.sin(p.yaw)), 0] : [0, -Math.sign(Math.cos(p.yaw))], e); if (a) return a; return eksen(p, p.yaw, Math.abs(Math.sin(p.yaw)) > Math.abs(Math.cos(p.yaw)) ? [0, -Math.sign(Math.cos(p.yaw))] : [-Math.sign(Math.sin(p.yaw)), 0], e); }
  // hareketin başlaması: süre engelin yüksekliğine ve gelinen hıza göre
  function basla(p) { const o = bul(p); if (!o) return null; const hz = clamp((p.hiz || 0) / 6.5, 0, 1); o.t = 0; o.dur = (o.tip === 'pencere' ? .98 : .74) + .42 * clamp((o.h - .95) / 1.3, 0, 1) - .2 * hz; o.bit = o.dus ? .74 : 1; o.klip = o.tip === 'pencere' ? 'Pencere_Gec' : 'Climb_1m';
    if (o.uc != null) { let e = ZT[o.tip][2]; while (e < .9 && o.d[1] + (o.d[2] - o.d[1]) * cik((e - ZT[o.tip][2]) / (1 - ZT[o.tip][2])) < o.uc + .02) e += .01; o.in = e; } return o; } // in: gövdenin duvarın öbür yüzüne çıktığı an; alçalma bundan önce başlamaz
  const cik = f => f * (1.35 - .35 * f);
  // yol: t 0..1 → kök yeri (ayak hizası), kameranın köke göre göz yüksekliği
  const ZT = { pencere: [0, .30, .54, 1], atla: [0, .24, .50, 1], tirman: [0, .30, .62, 1] };
  function yer(o, t, out) { const T = ZT[o.tip], [A, B, M, S] = o.P; let i = t < T[1] ? 0 : t < T[2] ? 1 : 2; const Q = [A, B, M, S], f = (t - T[i]) / (T[i + 1] - T[i]), k = i === 0 ? f * (.55 + .45 * f) : i === 2 && o.tip !== 'tirman' ? cik(f) : f; out.x = Q[i].x + (Q[i + 1].x - Q[i].x) * k; out.z = Q[i].z + (Q[i + 1].z - Q[i].z) * k;
    if (o.tip === 'tirman') { out.y = A.y + (S.y - A.y) * ss((t - .06) / .58); return 1.6 - .35 * Math.sin(Math.PI * clamp((t - .15) / .7, 0, 1)); }
    const cuk = o.tip === 'pencere' ? .38 : .46, tepe = Math.max(A.y + .1, o.s - cuk), alt = o.dus ? o.s - 1.05 : S.y, k1 = o.tip === 'pencere' ? [.08, .40, .60, .86] : [.04, .36, .56, .86]; if (o.in > k1[2]) { k1[2] = o.in; k1[3] = Math.max(.86, Math.min(.98, o.in + .2)); } out.y = t < k1[1] ? A.y + (tepe - A.y) * ss((t - k1[0]) / (k1[1] - k1[0])) : t < k1[2] ? tepe : tepe + (alt - tepe) * ss((t - k1[2]) / (k1[3] - k1[2])); const c = Math.sin(Math.PI * clamp((t - .1) / .78, 0, 1)); return 1.6 - (o.tip === 'pencere' ? .52 : .22) * Math.min(1, c * 1.5); }
  return { bul, basla, yer }; }
