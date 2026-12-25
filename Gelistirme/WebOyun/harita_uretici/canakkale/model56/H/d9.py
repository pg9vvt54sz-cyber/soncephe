exec(open('/tmp/claude-0/s/063057783081/scratchpad/v56/H/kanca56.py').read().split("y(W+'kale56.js'")[0])
y(W+'yesil56.js',[
("const obek = (i, j) => { const k = i * 100 + j; let L = OB.get(k); if (!L) {","let hak = 0; const BOS = [], obek = (i, j) => { const k = i * 100 + j; let L = OB.get(k); if (!L) { if (hak <= 0) { bek = 1; return BOS; } hak--;"),
("function sec(cx, cz, q) {","function sec(cx, cz, q) { hak = 10; let hakO = 50; bek = 0;"),
("if (!L) { if (OT.size > 4000) OT.clear();","if (!L) { if (hakO-- <= 0) { bek = 1; continue; } if (OT.size > 4000) OT.clear();"),
("> 6 || q !== eq) {","> 6 || q !== eq || bek) { /* yeni öbekler karelere bölünür */"),
("cali(7, 1.75)","cali(6, 1.8)")])
y(W+'kaleciz56.js',[
("R = 7; H.forEach","R = 6; H.forEach"),
("const blokA = new Ag(); let ti = 0;","const blokA = new Ag(), TL = []; let ti = 0;"),
("blokA.kutu(q.x0, q.x1, y0, q.h, q.z0, q.z1, 0,","blokA.kutu(q.x0 + .05, q.x1 - .05, y0, q.h - .05, q.z0 + .05, q.z1 - .05, 0,"),
(" let L = YR.get(ust); if (!L) YR.set(ust, L = []);"," const L = TL, ic_ = ust[0] === 'k' && ust !== 'k3' ? 1 : 0;"),
(".78 + .34 * r(3), r(4)]); } }",".78 + .34 * r(3), r(4), ic_]); } }"),
])
s=open(W+'kaleciz56.js').read()
i=s.index("  const torbalar = []; for (const [ad, L] of YR)"); j=s.index("  const mB = new THREE.Mesh(blokA.geo()")
s=s[:i]+"""  // tek tek torbalar yalnız kameranın yakınında; altlarındaki çuval dokulu blok hep durur
  const TK = D?.TOUCH ? 300 : 800, torbalar = [0, 1].map(i => { const m = new THREE.InstancedMesh(torbaG, i ? mTi : mT, TK); m.setColorAt(0, c3.set(1, 1, 1)); m.count = 0; m.frustumCulled = false; m.receiveShadow = !i; m.matrixAutoUpdate = false; m.instanceMatrix.setUsage(THREE.DynamicDrawUsage); m.name = 'kale_torba_' + (i ? 'ic' : 'dis'); G.add(m); return m; }); let tx = 1e9, ty = 0, tz = 0;
  function torbaSec(cx, cy, cz, r) { if (Math.hypot(cx - tx, cy - ty, cz - tz) < 1.5) return; tx = cx; ty = cy; tz = cz; const n = [0, 0], ici = KA.binada(cx, cz) && cy > F[0] - .5 && cy < F[3] + .6; for (let i = 0; i < TL.length; i++) { const q = TL[i], t = q[9]; if (t && !ici && Math.hypot(q[0] - cx, q[2] - cz) > 9 || n[t] >= TK || (q[0] - cx) ** 2 + (q[1] - cy) ** 2 * (t ? 9 : 1) + (q[2] - cz) ** 2 > r * r) continue; const k = n[t]++; m4.compose(v3.set(q[0], q[1], q[2]), qt.setFromEuler(e3.set((kar(i, 5, 7) - .5) * .12, q[3], (kar(i, 6, 7) - .5) * .1)), s3.set(q[4], q[5] * 1.04, q[6])); torbalar[t].setMatrixAt(k, m4); const a = q[7]; torbalar[t].setColorAt(k, c3.setRGB(a, a * (.96 + .05 * q[8]), a * (.88 + .1 * q[8]))); }
    torbalar.forEach((m, i) => { m.count = n[i]; m.visible = n[i] > 0; m.instanceMatrix.needsUpdate = m.instanceColor.needsUpdate = true; }); }
"""+s[j:]
a="const tb = u < 26 * q; for (const m of torbalar) { const ici = /k[012]$/.test(m.name); m.visible = ici ? ub < 14 : tb; } mB.visible = !tb;"
assert s.count(a)==1
s=s.replace(a,"if (u < 30) torbaSec(cx, cy, cz, 17 * Math.max(.75, q)); else { torbalar[0].visible = torbalar[1].visible = false; tx = 1e9; }")
a=", YR = new Map(), m4";assert s.count(a)==1;s=s.replace(a,", m4")
open(W+'kaleciz56.js','w').write(s)
