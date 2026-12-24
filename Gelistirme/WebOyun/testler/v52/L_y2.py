import re
R='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
p=R+'tunel51.js'; s=open(p).read()
def d(a,b,n=1):
    global s
    assert s.count(a)==n,(s.count(a),a[:100]); s=s.replace(a,b)
d("cz = (v0, y0, v1, y1, n) =>","kc = (v0, y0, v1, y1, n) =>")
i=s.index("    // yönler: normal"); j=s.index("    const V = [], N = [], U = [], R = [], I = [], sN"); s=s[:i]+s[i:j].replace("cz(","kc(")+s[j:]
d("N.push(0, -ny, -nv); U.push(s / 3.2, c / 3.2); const q = IS.renk(s, y, v, 0, -ny, -nv)","N.push(0, ny, nv); U.push(s / 3.2, c / 3.2); const q = IS.renk(s, y, v, 0, ny, nv)")
d("const a = bas + i * 2; I.push(a, a + 1, a + 2, a + 1, a + 3, a + 2);","const a = bas + i * 2; I.push(a, a + 2, a + 1, a + 1, a + 2, a + 3);")
d("bevelEnabled: false }).toNonIndexed(), q","bevelEnabled: false }), q")
d("mergeGeometries(D.map(q => q.index ? q : q))","mergeGeometries(D)")
d("vv = t.yx ? v : -v, yw = t.yx ? yaw : yaw, m = new THREE.Matrix4().makeRotationY(yw)","vv = t.yx ? v : -v, m = new THREE.Matrix4().makeRotationY(yaw)")
open(p,'w').write(s)
# arazi.js: yarma duvarı 14 parça, ortalama yükseklik
p=R+'arazi.js'; s=open(p).read()
d("const n = 7, v = t.c + yan * (t.g + TDV)","const n = 14, v = t.c + yan * (t.g + TDV)")
d("Math.max(t.y + .5, al2(s0), al2(s1), (al2(s0) + al2(s1)) / 2) + .35]","Math.max(t.y + .5, al2((s0 + s1) / 2) + .35)]")
open(p,'w').write(s)
# buyuk.js kancaları
p=R+'buyuk.js'; s=open(p).read()
d("import { buildHouse, makeMaterials, temizMalzeme } from './evler.js';","import { buildHouse, makeMaterials, temizMalzeme } from './evler.js';\nimport { tunelKur, araziKes, tunelVar } from './tunel51.js';")
# yer türü ve bölge
d("if (!A) return 'cimen'; if (A.al(x, z) < .06","if (!A) return 'cimen'; { const t = A.tunBul(x, z); if (t && (A.tunAcik(t, x, z) || y < t.m)) return 'asfalt'; } if (A.al(x, z) < .06")
d("M.zeminTur = (x, z) => {","M.zeminTur = (x, z, y = 1e9) => {")
# yarmada çimen yok
d("    M.ARAC_YER.length = 0; if (!cek) M.ARAC_YER.push(...J.ARAC);","    for (const t of A.TUN) for (const [s0, s1] of [[t.a, t.a + t.p], [t.b - t.p, t.b]]) ekleR(t.yx ? [s0, s1, t.z0, t.z1, 'tunel'] : [t.x0, t.x1, s0, s1, 'tunel']);\n    M.ARAC_YER.length = 0; if (!cek) M.ARAC_YER.push(...J.ARAC);")
d("M.ETIKET.push(...J.YER.map(y => [y[0], y[1], y[2]]));","M.ETIKET.push(...J.YER.map(y => [y[0], y[1], y[2]]), ...A.TUN.map(t => [t.ad, (t.x0 + t.x1) / 2, (t.z0 + t.z1) / 2]));")
# arazi ağı kesimi
d("I[q++] = a + w + 1; } const g = new THREE.BufferGeometry();","I[q++] = a + w + 1; } if (adm <= A.B * 4 && b < A.W && tunelVar(A, x0, z0, b)) { const Vk = Array.from(V), Nk = Array.from(N), Ik = araziKes(A, Vk, Nk, I); V = new Float32Array(Vk); N = new Float32Array(Nk); I = new (Vk.length / 3 > 65535 ? Uint32Array : Uint16Array)(Ik); } const g = new THREE.BufferGeometry();")
d("const n = b / adm, w = n + 3, V = new Float32Array(w * w * 3), N = new Float32Array(w * w * 3), I = new (w * w > 65535 ? Uint32Array : Uint16Array)((w - 1) * (w - 1) * 6), e = adm; let q = 0;","const n = b / adm, w = n + 3, e = adm; let q = 0, V = new Float32Array(w * w * 3), N = new Float32Array(w * w * 3), I = new (w * w > 65535 ? Uint32Array : Uint16Array)((w - 1) * (w - 1) * 6);")
# ağızdaki arazi parçası daha uzağa kadar tam ayrıntılı
d("const k = i * 1000 + j, L = dd < y1 ? B : dd < 900 ? B * 2 : B * 4;","const k = i * 1000 + j, y1 = y0 < 420 && tunelVar(A, x0, z0, 256) ? 420 : y0, L = dd < y1 ? B : dd < 900 ? B * 2 : B * 4;")
d("B = A.B, y1 = B < 6 ? 170 : 420;","B = A.B, y0 = B < 6 ? 170 : 420;")
# çarpışma
d("for (const k of A.KOP) A.kopruKutu(k, it);\n","for (const k of A.KOP) A.kopruKutu(k, it); for (const t of A.TUN) A.tunelKutu(t, it);\n")
d("sil = siluetKur(); const su =","sil = siluetKur(); TNL = tunelKur({ A, MT, T, yikik, ASSETS: D.ASSETS, ekle: o => G.add(o) }); const su =")
d("let HR = null, suM = null;","let HR = null, suM = null, TNL = null;")
d("    sil.visible = far > 620;","    TNL?.bak(cx, cy, cz, uz, hava); sil.visible = far > 620;")
d("M.sifirla = koru => { if (!G) return; havadanSil();","M.sifirla = koru => { if (!G) return; havadanSil(); TNL?.sil(); TNL = null;")
# harita çizimi: tünel kesik çizgili, üstü tepe renginde
d("    for (const [e, c, a, b, w, t] of J.SOKAK) { const r =","""    for (const t of A.TUN) { const w = t.g * k * en, c = t.yx ? Z(t.c) : X(t.c), s0 = t.yx ? X(t.a + t.p) : Z(t.a + t.p), s1 = t.yx ? X(t.b - t.p) : Z(t.b - t.p), cz = (p, q, r, s) => { g.beginPath(); t.yx ? (g.moveTo(p, q), g.lineTo(r, s)) : (g.moveTo(q, p), g.lineTo(s, r)); g.stroke(); }; g.lineCap = 'butt'; g.lineWidth = 2 * w + 3 * k * en; g.strokeStyle = yikik ? '#a9ab7c' : '#8fae6a'; cz(s0, c, s1, c); g.lineWidth = Math.max(1, w * .28); g.strokeStyle = yikik ? '#3f4348' : '#6d5a38'; g.setLineDash([Math.max(2, 5 * k * en), Math.max(1.5, 3.5 * k * en)]); for (const y of [-w * .86, w * .86]) cz(s0, c + y, s1, c + y); g.setLineDash([]); g.lineWidth = Math.max(1.4, w * .5); g.strokeStyle = '#2f3236'; for (const s of [s0, s1]) cz(s, c - w * 1.5, s, c + w * 1.5); g.lineCap = 'round'; }
    for (const [e, c, a, b, w, t] of J.SOKAK) { const r =""")
open(p,'w').write(s)
p=R+'game.js'; s=open(p).read()
d("return binaIci(x, z, y) ? 'beton' : SEHIR.zeminTur(x, z); }","return binaIci(x, z, y) ? 'beton' : SEHIR.zeminTur(x, z, y); }")
open(p,'w').write(s)
