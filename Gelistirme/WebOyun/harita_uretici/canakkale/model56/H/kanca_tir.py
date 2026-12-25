exec(open('/tmp/claude-0/s/063057783081/scratchpad/v56/H/kanca56.py').read().split("y(W+'kale56.js'")[0])
Vv='/home/user/SonCephe_VPS/sunucu/'
eski1="function tirman(p, bos) { const { x, y, z } = p.pos, m = merdiven(x, y, z, -Math.sin(p.yaw), -Math.cos(p.yaw), 1.1); if (!m) return siperde(x, z, y) || yeralti(x, z, y) ? { yok: 1 } : null; /* siperde ve tünelde kutuya tırmanılmaz */"
yeni1="""// sürüm 55: siper duvarının her yerinden tutunup çıkılır. (fx, fz) bakış yönü; önündeki duvar yüzü, torbanın üstü ve ardındaki boş yer bulunur
  const DUV = { uzak: 1.05, enaz: .55, encok: 2.8 };
  function duvarTir(p, bos, fx, fz) { const { x, y, z } = p.pos; if (yeralti(x, z, y) || !siperde(x, z, y)) return null; const r = p.radius || .38; let s = null, wx = 0, wz = 0;
    for (let d = .1; d <= r + DUV.uzak; d += .06) { wx = x + fx * d; wz = z + fz * d; yuz(wx, wz); if (R.tip !== 1) { s = R.s; break; } } if (!s) return null;
    const px = wx - s.ax, pz = wz - s.az, t0 = px * s.ux + pz * s.uz, t = t0 < 0 ? 0 : t0 > s.L ? s.L : t0, cx = s.ax + s.ux * t, cz = s.az + s.uz * t, dl0 = kok((wx - cx) * (wx - cx) + (wz - cz) * (wz - cz)) || 1, nx = (wx - cx) / dl0, nz = (wz - cz) / dl0; if (fx * nx + fz * nz < .55) return null;
    const bx = cx + nx * s.w, bz = cz + nz * s.w, a = (x - bx) * nx + (z - bz) * nz; if (a > .1 || a < -r - DUV.uzak) return null; if (yeralti(bx - nx * .3, bz - nz * .3, y) || kopru(bx, bz) > -90 || kopru(x, z) > y + 1) return null;
    const ust = yuz(bx + nx * .25, bz + nz * .25); if (R.tip === 1) return null; const h = ust - y; if (h < DUV.enaz || h > DUV.encok) return null; const N = (d, yy) => ({ x: bx + nx * d, y: yy, z: bz + nz * d });
    for (const dl of [.95, 1.2, 1.5, .75]) { const qx = bx + nx * dl, qz = bz + nz * dl, g = yuz(qx, qz); if (R.tip === 1 || g > ust + .4 || g < ust - 1.4 || !bos(qx, g, qz, r) || !bos(bx + nx * .3, ust, bz + nz * .3, .24)) continue; return { tip: 'tirman', sp: 1, duv: 1, h, s: ust, u: 0, d: [-r - .04, .08, dl], g, puan: 0, yaw: Math.atan2(-nx, -nz), P: [{ x, y, z }, N(-r - .04, y), N(.08, ust), N(dl, g)] }; } return null; }
  function tirman(p, bos, yalnizMer) { const { x, y, z } = p.pos, m = merdiven(x, y, z, -Math.sin(p.yaw), -Math.cos(p.yaw), 1.1); if (!m) return !yalnizMer && duvarTir(p, bos, -Math.sin(p.yaw), -Math.cos(p.yaw)) || (siperde(x, z, y) || yeralti(x, z, y) ? { yok: 1 } : null); /* siperde ve tünelde kutuya tırmanılmaz */"""
for f in (W+'siper52.js',Vv+'buyuk/siper52.mjs'):
    y(f,[(eski1,yeni1),("sürüm 54: siperden yalnız ahşap merdivenden (ya da rampadan) çıkılır. Merdiven","ahşap merdiven")])
y(Vv+'botkat51.js',[("H.SP.tirman(p, bos) : null","H.SP.tirman(p, bos, 1) : null")])
y(W+'game.js',[("/* siperden zıplayarak çıkılmaz: merdiven ya da rampa */","/* siperde duvara dönük zıplayan kenara tutunup çıkar (siper52.js duvarTir); düz zıplama siperden çıkarmaz */")])
