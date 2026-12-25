S='/tmp/claude-0/s/063057783081/scratchpad/'; Y=S+'v56/H/yedek/'; P=S+'v53/P/'
s=open(Y+'plan52.mjs').read()
def d(a,b,n=1):
    global s
    assert s.count(a)==n,(s.count(a),a[:90]); s=s.replace(a,b)
# ---- karargâh (sürüm 55): haritanın ortası düzlenir, siper hatları çevresinde kuşatma halkası olur
d("[[[-105, -30], [0, 5], [105, -15], [215, 20]], 1, 60, 1, 2], ","""// kuşatma siperleri: karargâhın kuzeyi, güneyi ve doğusu (iç hat karargâha bakar, dış hat 60 m geride). Son alan 1: iç hattın ateş basamağı karargâha dönük
  [[[-128, -62], [-84, -96], [-10, -103], [62, -98]], -1, 60, 0, 2, 1], [[[-128, 62], [-84, 97], [-8, 104], [58, 98]], 1, 60, 0, 2, 1], [[[112, -42], [116, 10], [112, 62]], -1, 58, 0, 1, 1],
  """)
d("export function planla() {","""// karargâh: merkez 0,0; avlu yarı kenarı 38 m; pist batı kapısından dışarı 180 m
export const KALE = { x: 0, z: 0, yari: 38, y: 0, pist: [-42, 0, -222, 0, 16] };
const kD = (x, z) => Math.max(Math.abs(x - KALE.x), Math.abs(z - KALE.z)) - KALE.yari, pD = (x, z) => { const [a, b, c, , en] = KALE.pist, dx = Math.max(c - x, 0, x - a), dz = Math.max(0, Math.abs(z - b) - en / 2); return Math.hypot(dx, dz); }; // avlu duvarına ve piste uzaklık
export function planla() {""")
d("P: [240, 660] };","P: [240, 660], d: [88, 2], e: [46, 2] };"); d("'CL', 'LG']","'CL', 'LG', 'de']")
d("let { yd } = yolOturt(A, YL, YG);","""let { yd } = yolOturt(A, YL, YG);
  // avlu ve pist: tek yükseklikte düz zemin, çevresi 30 m'de araziye bağlanır
  { let t = 0, n = 0; for (let z = -38; z <= 38; z += 4) for (let x = -38; x <= 38; x += 4) { t += al(x, z); n++; } KALE.y = Math.round(t / n * 64) / 64; }
  const duzle = R0 => { for (let j = 0; j < N; j++) for (let i = 0; i < N; i++) { const x = i * B - Y, z = j * B - Y, e = Math.min(kD(x, z) - 7, pD(x, z) - 4); if (e >= R0) continue; const k = j * N + i; H[k] = e <= 0 ? KALE.y : KALE.y + (H[k] - KALE.y) * yum(0, R0, e); } }; duzle(30);""")
d("al(x, z) > 3.6 && sipD(x, z) > pay;","al(x, z) > 3.6 && kD(x, z) > 45 && pD(x, z) > 16 && sipD(x, z) > pay;")
d("for (const [nokta, yon0, ara0, geri, tnl] of BOLGE)","for (const [nokta, yon0, ara0, geri, tnl, kus] of BOLGE)")
d("on.push(ekle({ t: 0, b: enYer(p), y, k: 3, P: p, on: 1, tm, TS }));","on.push(ekle({ t: 0, b: enYer(p), y: kus && tm === t0 ? -y : y, ty: y, kus: kus ? 1 : 0, k: 3, P: p, on: 1, tm, TS }));")
d("cep, tnl, cift: 1 });","cep, tnl, cift: 1, kus: kus ? 1 : 0, ic: kus && tm === t0 });")
d("agizSiper(o, i, o.y); if (!a ||","agizSiper(o, i, o.ty ?? o.y); if (!a ||"); d("agizSiper(k, q, k.y); if (!b ||","agizSiper(k, q, k.ty ?? k.y); if (!b ||")
d("if (P.some((p, i) => tunD(...p) < 7 ||","if (P.some((p, i) => kD(...p) < 30 || pD(...p) < 7 || tunD(...p) < 7 ||")
d("if (kd < 62 || al(x, z) < 6) continue;","if (kd < 62 || al(x, z) < 6 || kD(x, z) < 190 || pD(x, z) < 90) continue;")
d("if (kiyiD(x, z) < 34 || al(x, z) < 4 || yolD(x, z) < 20 ||","if (kD(x, z) < 62 || pD(x, z) < 24 || kiyiD(x, z) < 34 || al(x, z) < 4 || yolD(x, z) < 20 ||")
d("for (const [, x, z, , r] of CADIR) A.pad(x, z, r, 1); }","for (const [, x, z, , r] of CADIR) A.pad(x, z, r, 1); duzle(6); }")
# doluluk: avlu + pist
d("bos = (x, z, r) => { const i = Math.floor(x / 30),","bos = (x, z, r) => { if (kD(x, z) < r + 5 || pD(x, z) < r + 5) return false; const i = Math.floor(x / 30),")
# havan cepleri: siperin geri duvarında yuvarlak genişlik; merdivenler belli olunca
d("  // ---------------------------------------------------------------- yüzeydeki nesneler için doluluk","""  // ---------------------------------------------------------------- havan cepleri (sürüm 55): 16 yer. Siperin geri duvarında 3 m genişliğinde üstü açık yuva; geçiş açık kalır. [x, z, y, yaw]
  const HAVAN = []; { const R6 = rasgele(5656), CP = [], uy = (h, i, t, yan) => { const [ax, az] = h.P[i], [bx, bz] = h.P[i + 1], L = hyp(bx - ax, bz - az); if (L < 5) return null; const ux = (bx - ax) / L, uz = (bz - az) / L, x = ax + ux * L * t, z = az + uz * L * t, nx = -uz * yan, nz = ux * yan; const kn = s => s.h === h; if (!temiz(x, z, nx, nz, 3.4, 5.2, 1.2, s => s.h === h && s.i === i) || !temiz(x + ux * 1.6, z + uz * 1.6, nx, nz, 3, 4.4, .9, s => s.h === h && s.i === i) || !temiz(x - ux * 1.6, z - uz * 1.6, nx, nz, 3, 4.4, .9, s => s.h === h && s.i === i)) return null; if (MERD.some(m => hyp(m[0] - x, m[1] - z) < 4.6) || CIKIS.some(m => hyp(m[0] - x, m[1] - z) < 6) || SKOP.some(m => hyp(m[0] - x, m[1] - z) < 5) || SIP.some(o => o.t > 1 && hyp(o.P[0][0] - x, o.P[0][1] - z) < 5) || tunD(x + nx * 3, z + nz * 3) < 6 || egim(x, z, 5) > .3) return null; return { h, i, x, z, nx, nz }; };
    const sec = (HT, kac) => { let n = 0; const L = []; for (const o of HT.on) for (let i = 0; i < o.P.length - 1; i++) for (const t of [.5, .35, .65]) L.push([o, i, t, R6()]); L.sort((a, b) => a[3] - b[3]); for (const [o, i, t] of L) { if (n >= kac || HAVAN.length >= 16) break; const c = uy(o, i, t, -o.y); if (!c || HAVAN.some(q => hyp(q[0] - c.x, q[1] - c.z) < 34)) continue; ekle({ t: 0, b: o.b, y: 0, k: 3, cep: 1, P: [[y2(c.x + c.nx * .4), y2(c.z + c.nz * .4)], [y2(c.x + c.nx * 2.5), y2(c.z + c.nz * 2.5)]] }); const hx = y2(c.x + c.nx * 2.75), hz = y2(c.z + c.nz * 2.75), a = HT.kus ? Math.atan2(KALE.x - hx, KALE.z - hz) : Math.atan2(-c.nx, -c.nz); HAVAN.push([hx, hz, y2(al(hx, hz) - DER), Math.round(a * 1000) / 1000]); n++; } return n; };
    for (const h of HAT) if (h.kus) sec(h, h.ic ? 1 : 2); const kal = HAT.filter(h => !h.kus).sort((a, b) => a.cep - b.cep || a.y - b.y), cepL = [...new Set(kal.map(h => h.cep))].sort((a, b) => kal.filter(h => h.cep === b)[0].TS.at(-1) - kal.filter(h => h.cep === a)[0].TS.at(-1)); for (const c of cepL) for (const h of kal) if (h.cep === c && HAVAN.length < 16) sec(h, 1); for (let t = 0; t < 3; t++) for (const h of HAT) if (HAVAN.length < 16) sec(h, 1); }
  // ---------------------------------------------------------------- topçu mevzileri (istek 71): 6 obüs yeri, iki yanda 3'er; ateş siperinin gerisinde, düz sıkı toprak. [x, z, y, yaw]: namlu yönü (sin, cos)
  const OBUS = [], OBUS_KASA = []; { const RO = rasgele(7171), AT = SIP.filter(h => h.t === 0); for (const yan of [-1, 1]) for (let n = 0, i = 0; n < 3 && i < 60000; i++) { const a = RO() * PI, r = 190 + RO() * (i < 30000 ? 330 : 520), x = cos(a) * r, z = Math.sin(a) * r * yan, d = sipD(x, z), gev = i < 30000 ? 1 : .6; if (d < 17 || d > 75 / gev || kiyiD(x, z) < 45 || al(x, z) < 6 || kD(x, z) < 155 || pD(x, z) < 45 || tunD(x, z) < 26 || yolD(x, z) < 15 || egim(x, z, 8) > .17 * (2 - gev) || HAVAN.some(h => hyp(h[0] - x, h[1] - z) < 34) || CADIR.some(c => hyp(c[1] - x, c[2] - z) < c[4] + 26) || OBUS.some(o => hyp(o[0] - x, o[1] - z) < 210 * gev)) continue;
      const L = hyp(x, z), ux = -x / L, uz = -z / L; let on = false; for (let k = 14; k < 95 && !on; k += 1.5) on = sipD(x + ux * k, z + uz * k) < 1; if (!on) continue; A.pad(x, z, 7.5, 1); const yaw = Math.atan2(ux, uz); OBUS.push([x, z, 0, yaw]); n++; }
    for (const o of OBUS) { const [x, z, , yaw] = o, fx = Math.sin(yaw), fz = cos(yaw), sx = -fz, sz = fx; o[0] = y2(x); o[1] = y2(z); o[2] = Math.round(al(x, z) * 1000) / 1000; o[3] = Math.round(yaw * 1000) / 1000; const q = [x + sx * 3.3 - fx * .5, z + sz * 3.3 - fz * .5]; OBUS_KASA.push([y2(q[0]), y2(q[1]), Math.round(al(...q) * 1000) / 1000, Math.round(Math.atan2(-sx, -sz) * 1000) / 1000]); } }
  // ---------------------------------------------------------------- yüzeydeki nesneler için doluluk""")
d("CIKIS) koyD(p[0], p[1], 2.2, 'cikis');","CIKIS) koyD(p[0], p[1], 2.2, 'cikis'); for (const h of HAVAN) koyD(h[0], h[1], 3.4, 'havan'); for (const o of OBUS) koyD(o[0], o[1], 9.5, 'obus');")
# avlunun iki köşe kulesi: merdivenleri duvar boyunca içeri
d("const PI = Math.PI, T = TOHUM","""import { KULE56 } from '/home/user/SonCephe_VPS/sunucu/buyuk/kale56.mjs'; // gözcü kulelerinin yeri
const PI = Math.PI, T = TOHUM""")
d("  let kuleEn = 30; // kule:","  let kuleEn = 42; for (const [x, z, q] of KULE56) { KULE.push([x, z, q, KALE.y]); } // kule:")
# karargâhın çevresinde daha çok mermi çukuru
d("  for (const [x, z] of SAK) krater(x, z, 1.75);\n","  for (const [x, z] of SAK) krater(x, z, 1.75);\n  { const R7 = rasgele(717); for (let i = 0; i < 420; i++) { const a = R7() * 2 * PI, r = 46 + R7() * 62, x = cos(a) * r, z = sin(a) * r; krater(x, z, R7() < .7 ? 1.4 + R7() * 1.2 : 2.6 + R7() * 1.8); } for (let i = 0, n = 0; i < 2600 && n < 260; i++) if (krater(R7() * 1800 - 900, R7() * 1800 - 900, 1.4 + R7() * R7() * 3)) n++; }\n")
d("return { A, YL,","""// ---------------------------------------------------------------- sürüm 55: açık arazide ek siper yerleri (torbalı köşe, taş yığını, duvar parçası) ve birkaç bodur ağaç. Kendi sayı üreteciyle, en sonda: öteki yerler değişmez
  // obüs mevzisinin torba halkası: yarıçap 5 m, arkası (namlunun tersi) 4,6 m açık; sağ arkada cephane sandıkları
  for (const [x, z, , yaw] of OBUS) { const n = 24, ac = 2; for (let i = 0; i < n; i++) { const t = i / n * 2 * PI; if (Math.abs(Math.atan2(Math.sin(t - PI), cos(t - PI))) < (ac - .1) / n * 2 * PI) continue; const a = yaw + t, r = 5 + (i % 2 ? .04 : -.04), X = x + Math.sin(a) * r, Z = z + cos(a) * r; esya(i % 3 === 1 ? 'TunelTorba_B' : 'TunelTorba_A', X, Z, a, .62, .5, .35, -.17, 1.25); } for (const [t, r] of [[PI - .62, 6.1], [PI + .62, 6.1]]) esya('TunelTorba_B', x + Math.sin(yaw + t) * r, z + cos(yaw + t) * r, yaw + t + PI / 2, .62, .5, .35, -.17, 1.25); }
  const AGAC = [], EKSIPER = []; { const RY = rasgele(5757), ra = (a, b) => a + RY() * (b - a); for (let i = 0; i < 5200 && EKSIPER.length < 230; i++) { const x = ra(-930, 930), z = ra(-930, 930); if (kiyiD(x, z) < 40 || al(x, z) < 3 || kD(x, z) < 52 || pD(x, z) < 26 || EKSIPER.some(q => hyp(q[0] - x, q[1] - z) < 46)) continue; const a = RY() * 6.283, t = RY(); let ok = false;
      if (t < .52) ok = yerOk(x, z, 5, .5, 3) && torba(x, z, a, 3 + (RY() * 3 | 0), (RY() < .5 ? -1 : 1) * (1 + (RY() * 2 | 0))); else if (t < .86) { let n = 0; if (!yerOk(x, z, 6, .5, 3)) continue; for (let k = 0; k < 4; k++) { const s = ra(.62, .95), b = a + (k - 1.5) * .62, X = x + Math.sin(b) * 3.4, Z = z + Math.cos(b) * 3.4; if (al(X, Z) > 2) { esya(RY() < .6 ? 'KiyiKaya_A' : 'KiyiKaya_B', X, Z, RY() * 6.28, 1.1 * s, .7, .7, -.24 * s, s * .82); n++; } } ok = n > 0; } else if (yerOk(x, z, 5.5, .35, 3)) { esya('TasDuvar', x, z, a, 1.9, 1.5, .5, -.1, ra(.85, 1.15)); torba(x + Math.cos(a) * 3.1, z - Math.sin(a) * 3.1, a, 2); ok = true; } if (ok) EKSIPER.push([x, z]); }
    for (let i = 0; i < 9000 && AGAC.length < 120; i++) { const x = ra(-930, 930), z = ra(-930, 930), h = al(x, z), k = fbm(x / 120, z / 120, T + 757, 2); if (h < 4 || k < .06 && RY() < .85 || kiyiD(x, z) < 24 || kD(x, z) < 60 || pD(x, z) < 60 || sipD(x, z) < 6 || yolD(x, z) < 8 || !yerOk(x, z, 2.6, .5, 3) || AGAC.some(q => hyp(q[0] - x, q[1] - z) < 9)) continue; const cam = RY() < (h > 34 ? .8 : .35); AGAC.push([y2(x), y2(z), cam ? 0 : 1, cam ? ra(.27, .46) : ra(.36, .58), RY() * 32 | 0]); koyD(x, z, 1.4, 'agac'); } }
  return { AGAC, EKSIPER, OBUS, OBUS_KASA, HAVAN, KALE, kD, pD, A, YL,""")
d("[0, 330, 180, 'siper'],","[0, 330, 180, 'siper'],") if "[0, 330, 180, 'siper']," in s else None
d("export const YER = [","export const YER = [['KARARGÂH', 0, 0, 78, 'kale'], ")
open(P+'plan52.mjs','w').write(s)
s=open(Y+'pisir52.mjs').read()
d("cadir: P.CADIR };","cadir: P.CADIR, HAVAN: P.HAVAN, OBUS: P.OBUS, OBUS_KASA: P.OBUS_KASA, kale: KALEJ };")
d("const duz = (P, d) =>","""const KALEJ = (() => { const y = P.KALE.y, by = y2(y) === y ? y : y, bx = 6, kat = [.15, 3.75, 7.35, 10.95].map(v => y + v), a = (ad, x, z, yaw, h = y) => ({ ad, x, y: h, z, yaw: Math.round(yaw * 10000) / 10000 }), PI = Math.PI;
  return { x: 0, z: 0, y, r: 62, yari: 38, bina: { x: bx, z: 0, yaw: 0, gx: 28, gz: 20, kat }, bayrak: [bx + 13.2, kat[3], -9.2], ele: [bx, 0, 13.6, 9.6], kapi: [[2, -38, PI], [38, 2, PI / 2], [2, 38, 0], [-38, 0, -PI / 2]].map(k => k.map(v => Math.round(v * 10000) / 10000)), // yaw: dışarı yönü (sin, cos)
    arac: [a('Helikopter', bx, 0, -PI / 2, kat[3]), a('AskeriKamyon', 2, -23, PI), a('AskeriKamyon', 2, 23, 0), a('SiperTanki', 28.5, 2, PI / 2), a('SiperTankiMG', 28.5, -14, PI / 2), a('SavasUcagi', -22, 0, -PI / 2)], pist: P.KALE.pist }; })();
for (const [x, z, y] of [[-3, -7.4, 1], [2, 5.6, 1], [14, 2.6, 1], [-3.4, 6.6, 1], [15, -3, 0], [-3, 2, 0], [1, -3, 2], [14, 5.5, 2], [-3.2, 6, 2], [9, -5, 2], [6, 7.6, 3], [17, 7, 3]]) GAN.push([x, y2(KALEJ.bina.kat[y] + .02), z]);
const duz = (P, d) =>""")
d("say[cj * DN + ci] = c; }","for (const [x, z, t, s, yw] of P.AGAC) if (x >= x0 && x < x0 + 64 && z >= z0 && z < z0 + 64) { A[0].push(kis(Math.round((x - x0) * 4), 0, 255)); A[1].push(kis(Math.round((z - z0) * 4), 0, 255)); A[2].push(t | yw << 3); A[3].push(kis(Math.round(s * 64), 1, 255)); c++; } say[cj * DN + ci] = c; }")
d("// doğa: yalnız kuru/ölü çalı (3), kaya (4), siper kayası (5). Ağaç yok","// doğa: kuru/ölü çalı (3), kaya (4), siper kayası (5) ve sürüm 55'ten beri birkaç bodur çam (0) ile zeytinimsi ağaç (1)")
d("cadir: P.CADIR.length, torba","agac: P.AGAC.length, ekSiper: P.EKSIPER.length, havan: P.HAVAN.length, havan400: P.HAVAN.filter(h => Math.hypot(h[0], h[1]) < 400).length, cadir: P.CADIR.length, torba")
open(P+'pisir52.mjs','w').write(s)
