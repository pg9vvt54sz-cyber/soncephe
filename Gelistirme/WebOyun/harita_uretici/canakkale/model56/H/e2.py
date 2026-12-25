exec(open('/tmp/claude-0/s/063057783081/scratchpad/v56/H/kanca56.py').read().split("y(W+'kale56.js'")[0])
y(V+'siperyol52.js',[
("const q = temel(x0, z0, hk.ayak[0], hk.ayak[1]); return q && q.tam && !q.kaba ? { yol: [...q.yol, hk.ayak, hk.alt, hk.ust, son], tam: true } : q; }",
 "const q = temel(x0, z0, hk.ayak[0], hk.ayak[1]) || yakinDuz(x0, z0, hk.ayak); return q && q.tam && !q.kaba ? { yol: [...q.yol, hk.ayak, hk.alt, hk.ust, son], tam: true } : q; }"),
("  const uz = (a, x, z) => Math.hypot(a[0] - x, a[1] - z);\n","""  const uz = (a, x, z) => Math.hypot(a[0] - x, a[1] - z);
  // siperin kenarında duran bot: ızgarada hücresi kapalı sayılır, yol bulunamaz. Kule merdiveni yakınsa ve arada siper, tel yoksa dümdüz gidilir
  function yakinDuz(x, z, a) { const L = uz(a, x, z); if (L > 14) return null; const n = Math.ceil(L / .4), dx = (a[0] - x) / n, dz = (a[1] - z) / n; for (let i = 0; i <= n; i++) { const px = x + dx * i, pz = z + dz * i, y = SP.yuz(px, pz), t = SP.R.tip; if (t === 1 || y < al(px, pz) - .8) return null; const p = { x: px, z: pz }; if (SP.engelIt(p, .3, y)) return null; } return { yol: [[x, z], a], tam: true }; }
""")])
y(V+'kale56.js',[
("    if (b.no % 3 === 1) {" if False else "if (b.no % 3 === 1) { const p = this.ic(0);","if (b.no % 3 === 2 && V.kuleM?.length) { const p = V.kuleM[Math.random() * V.kuleM.length | 0]; return { x: p[0], y: p[1], z: p[2], yaw: p[3], tur: 'nobet' }; } /* gözcü kuleleri */ if (b.no % 3 === 1) { const p = this.ic(0);"),
("if (!V.mevzi) { try { V.mevzi = mevziler(M.H, M.H.SP?.KALE); }","if (!V.mevzi) { try { V.mevzi = mevziler(M.H, M.H.SP?.KALE); const D = M.H.SP?.KALE; V.kuleM = D?.KULE ? V.mevzi.filter(q => D.KULE.some(t => Math.abs(q[0] - t.x) < 2 && Math.abs(q[2] - t.z) < 2 && q[1] > t.y - .5)) : []; }"),
])
