exec(open('/tmp/claude-0/s/063057783081/scratchpad/v56/H/kanca56.py').read().split("y(W+'kale56.js'")[0])
# botlar: karargâh binası ev gibi (katlar, iki merdiven, çatı)
y(V+'botkat51.js',[
("  VERI.set(H.ad, v); return v; }","  VERI.set(H.ad, v); return v; }\n// Çanakkale karargâhı (kale56): ev listesine tek bina olarak eklenir. İki merdiveni vardır (MER, MERB): bot yakın olanı kullanır\nconst kaleEv = H => { const e = H.SP?.KALE?.ev; return e ? [{ ...e }] : []; }, merT = e => e.MERB ? e.MER.concat(e.MERB) : e.MER, merSec = (e, k, x, z, u) => { const a = e.MER[k], b = e.MERB?.[k]; if (!b) return a; const p = u ? a.ust : a.alt, q = u ? b.ust : b.alt; return Math.hypot(p[0] - x, p[1] - z) <= Math.hypot(q[0] - x, q[1] - z) ? a : b; };"),
("...H.evTarif().map(t => ({ ...t, y: t.y + .05 }))]).E, izg","...H.evTarif().map(t => ({ ...t, y: t.y + .05 }))]).E.concat(kaleEv(H)), izg"),
("function merdiven(e, x, z, y) { for (const m of e.MER)","function merdiven(e, x, z, y) { for (const m of merT(e))"),
("  for (const m of e.MER) if (m.kat === k || m.kat === k - 1) boya(","  for (const m of merT(e)) if (m.kat === k || m.kat === k - 1) boya("),
("const m = e.MER[k], q = icYol(","const m = merSec(e, k, cx, cz, 0), q = icYol("),
("const m = e.MER[k - 1], q = icYol(","const m = merSec(e, k - 1, cx, cz, 1), q = icYol("),
("  if (be !== te) { x = be.dis[0]; z = be.dis[1]; hk = 0; }","  if (be.DIS) { let en = 1e9; const dx = be === te ? b.x : x, dz = be === te ? b.z : z; for (const q of be.DIS) { const u = Math.hypot(q[0] - dx, q[1] - dz); if (u < en) { en = u; be.dis = q; } } } /* karargâhın dört kapısından en yakını */ if (be !== te) { x = be.dis[0]; z = be.dis[1]; hk = 0; }"),
])
for f in (V+'siperyol52.js',):
    y(f,[("  const inebilir = b => b.y <= al(b.x, b.z) + .9 ||","  const inebilir = b => b.y <= al(b.x, b.z) + .9 || !SP.KALE?.binada(b.x, b.z, 1) &&")])
