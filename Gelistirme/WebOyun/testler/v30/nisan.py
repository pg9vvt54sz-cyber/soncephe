s=open('/tmp/claude-0/s/063057783081/scratchpad/v30/t/mesafe.cjs').read()
i=s.index("  for (const bk of BK.split(','))"); j=s.index("} catch (e) { console.log('HATA'")
y='''  for (const bk of BK.split(',')) for (const [ci, ad] of [[1,25],[2,50],[3,100],[5,300]]) { const o = await p.evaluate(async ([bk, ci]) => { const L = __scL, S = __sc, pl = L.player, C = L.camera, V = L.THREE.Vector3; const u = __k[ci]; u.alive = true; u.hp = 1e9; u.kukla = true;
      for (const [i, k] of __k.entries()) k.__gizli = i !== ci; pl.fpp = bk === 'fpp'; const nis = !['tpp', 'fpp'].includes(bk); L.aim = nis; pl.scope = nis ? bk : pl.scope; if (pl.weapon) pl.weapon.scope = bk;
      const eski = S.camHook; S.camHook = () => { eski(); const [x, y, z] = __q[ci]; }; const kare = () => new Promise(r => requestAnimationFrame(r)); for (let i = 0; i < 40; i++) await kare();
      const hed = new V(__q[ci][0], __q[ci][1] + 1.15, __q[ci][2]); let hata = 9; for (let i = 0; i < 90; i++) { C.updateMatrixWorld(); const n = hed.clone().project(C); hata = Math.hypot(n.x, n.y); const kx = Math.atan(n.x * Math.tan(C.fov * Math.PI / 360) * C.aspect), ky = Math.atan(n.y * Math.tan(C.fov * Math.PI / 360)); pl.yaw -= kx * .6; pl.pitch += ky * .6; await kare(); }
      let say = 0, vur = 0; const d0 = u.damage, bs = pl.damage; u.damage = function () { vur++; return 0; }; const sp = Math.random; Math.random = () => .5; pl.ammo && (pl.ammo[pl.gun] = [30, 90]); const a0 = pl.ammo?.[pl.gun]?.[0]; L.ates = true; for (let i = 0; i < 60; i++) { await kare(); if (pl.ammo?.[pl.gun]?.[0] < a0 && !say) { say = 1; } if (say) break; } L.ates = false; Math.random = sp; u.damage = d0; say = a0 - pl.ammo?.[pl.gun]?.[0]; S.camHook = eski;
      for (let i = 0; i < 30; i++) await kare(); return { say, vur, hata: +hata.toFixed(4), silah: pl.gun, fov: +C.fov.toFixed(1), el: pl.state }; }, [bk, ci]); console.log(bk.padEnd(8), ad + ' m', JSON.stringify(o), o.vur ? 'İSABET' : 'KAÇTI'); }
  console.log(sn());
'''
s=s[:i]+"  await p.evaluate(q => { window.__q = q; }, yer.q);\n"+y+s[j:]
open('/tmp/claude-0/s/063057783081/scratchpad/v30/t/nisan.cjs','w').write(s)
