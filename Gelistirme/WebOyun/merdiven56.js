// SON CEPHE – merdivende düşmeme (Çanakkale: karargâhın iç merdivenleri ve gözcü kuleleri). Zeminde `mer: 1` işaretli rampalar içindir; öteki haritalar etkilenmez.
// 1) kenar(): merdivenin yanından boşluğa adım atılmaz; korkuluk gibi yana kaymayı durdurur, ileri/geri yürüyüşe dokunmaz.
// 2) alti(): alçak basamakların altına yandan girilemez. Eskiden oyuncu merdiven boyunca 2–3 m ileri itiliyor, üst katlarda merdiven boşluğundan aşağı düşüyordu (istek 75).
// 3) asili(): dik siper merdiveninde çubuk bırakılınca tutunup beklenir, geri çekince inilir.
export const M56 = { pay: .3, alcak: .2, ust: 1.15 };
export function merdiven56Kur({ fgrid, BG, collide, zemin = null }) { const hucre = (x, z) => fgrid.get(Math.floor(x / BG) * 1000 + Math.floor(z / BG)), ic = (f, x, z) => x >= f.x0 && x <= f.x1 && z >= f.z0 && z <= f.z1, yuk = (f, x, z) => { const X = f.axis === 'x', u = X ? (x - f.x0) / (f.x1 - f.x0) : (z - f.z0) / (f.z1 - f.z0); return f.y0 + (f.y1 - f.y0) * u; };
  // yan: 1 işaretli merdivenin o yanında basılacak döşeme var mı (sahanlık, üst kat): varsa oradan çıkılır
  const acik = (f, a, o, y, s) => { const k = s < 0 ? f[a + '0'] : f[a + '1']; for (const d of [.1, .25]) { const q = k + s * d; if (zemin(a === 'x' ? q : o.x, a === 'z' ? q : o.z, y) > y - .45) return true; } return false; };
  // o: karenin başındaki yer. p: yeni yer (yerinde düzeltilir)
  function kenar(p, o, dt) { const L = hucre(o.x, o.z); if (!L) return false; for (const f of L) { if (!f.mer || !ic(f, o.x, o.z)) continue; const y = yuk(f, o.x, o.z); if (o.y < y - .35 || o.y > y + M56.ust || y - Math.min(f.y0, f.y1) < M56.alcak) continue; const a = f.axis === 'x' ? 'z' : 'x', v = o[a]; let e0 = f[a + '0'] + M56.pay, e1 = f[a + '1'] - M56.pay; if (f.yan && zemin) { if (acik(f, a, o, y, -1)) e0 = -1e9; if (acik(f, a, o, y, 1)) e1 = 1e9; }
      if (v < e0) p[a] = Math.min(e0, Math.max(p[a], v + 1.6 * dt)); else if (v > e1) p[a] = Math.max(e1, Math.min(p[a], v - 1.6 * dt)); else p[a] = p[a] < e0 ? e0 : p[a] > e1 ? e1 : p[a]; return true; } return false; }
  // baş basamaklara değiyor mu
  const yasak = (f, x, y, z, boy) => { if (!ic(f, x, z)) return false; const t = yuk(f, x, z); return y <= t - .5 && y + boy >= t - (f.yan ? .5 : .36) && y >= Math.min(f.y0, f.y1) - 1; };
  function alti(f, p, boy, o) { if (!yasak(f, p.x, p.y, p.z, boy)) return; if (o && !yasak(f, o.x, p.y, o.z, boy)) { if (!yasak(f, o.x, p.y, p.z, boy)) p.x = o.x; else if (!yasak(f, p.x, p.y, o.z, boy)) p.z = o.z; else { p.x = o.x; p.z = o.z; } return; }
    // zaten altındaysa (doğma, düzeltme) en yakın boş yana
    const a = f.axis === 'x' ? 'z' : 'x', d = [f[a + '0'] - .06, f[a + '1'] + .06].sort((m, n) => Math.abs(m - p[a]) - Math.abs(n - p[a])), x = p.x, z = p.z; for (const v of d) { p.x = x; p.z = z; p[a] = v; const q = p[a]; collide(p, .3, p.y); if (Math.abs(p[a] - q) < .35 && !yasak(f, p.x, p.y, p.z, boy)) return; } p.x = x; p.z = z; }
  // dik merdiven: dt'nin işareti ve büyüklüğü. my: çubuk ileri +, L: çubuğun itilmesi
  function asili(c, my, L, dt) { if (!c.mer || c.t >= .78) return dt; if (L > .12) c.oto = 0; else return c.oto ? dt : 0; return my > .25 ? dt : my < -.25 ? -dt * .9 : 0; }
  return { kenar, alti, asili }; }
