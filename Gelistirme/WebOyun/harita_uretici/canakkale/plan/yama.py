#!/usr/bin/env python3
# Sürüm 52 – Çanakkale harita çekirdeğinin mevcut dosyalara kancaları. Kullanım:
#   python3 yama.py <site klasörü> <sunucu klasörü> [vps_build.sh]
# Oku → her çıpa tam bir kez bulunmalı → değiştir → en sonda yaz (bir çıpa tutmazsa hiçbir dosya yazılmaz). İkinci kez çalışırsa "zaten yamalı" der.
import sys, os, json, shutil, re
_a = [a for a in sys.argv[1:] if not a.startswith('--')]; W, V = _a[0].rstrip('/'), _a[1].rstrip('/'); BUILD = _a[2] if len(_a) > 2 else None
K = os.path.dirname(os.path.abspath(__file__)); VERI = K + '/veri/'
D = {}  # dosya → yeni içerik
def oku(p):
    if p not in D: D[p] = open(p, encoding='utf-8').read()
    return D[p]
def yama(p, *cift):
    t = oku(p)
    for a, b in cift:
        n = t.count(a)
        if n != 1: sys.exit(f'ÇIPA TUTMADI ({n} kez): {p}\n   {a[:160]}')
        t = t.replace(a, b)
    D[p] = t
if 'siper52.js' in open(W + '/arazi.js', encoding='utf-8').read(): sys.exit('zaten yamalı: ' + W)
J = json.load(open(VERI + 'canakkale.json', encoding='utf-8')); INIS = json.dumps(J['INIS'], separators=(',', ':'))

# ================================================================= istemci
yama(W + '/arazi.js',
 ("export const DIP = -1.3,", "import { siperAc } from './siper52.js'; // siper, yeraltı tüneli, krater, tel, kule (Çanakkale)\nexport const DIP = -1.3,"),
 ("  const suda = ", "  const suda = ") if False else ("  const egim = (x, z) => Math.hypot(al(x + B, z)", "  const SP = J.SIP ? siperAc(J, al) : null;\n  const egim = (x, z) => Math.hypot(al(x + B, z)"),
 ("  const yerY = (x, z, y) => { if (TN)", "  const yerY = SP ? SP.yerY : (x, z, y) => { if (TN)"),
 ("  const yer = (x, z) => { const h = zem(x, z), k = KOP.length", "  const yer = SP ? SP.yer : (x, z) => { const h = zem(x, z), k = KOP.length"),
 ("  const isin = (ox, oy, oz, dx, dy, dz, en) => { const fark", "  const isin = SP ? SP.isin : (ox, oy, oz, dx, dy, dz, en) => { const fark"),
 ("  const dogaKutu = (ci, cj, it) => doga(ci, cj, (t, x, z, yaw, s) => {", """  // Çanakkale: 64 m karedeki yapılar (çadır, sandık, top, tabya, direk…) ve gözetleme kuleleri
  const YAPI = new Map(); if (SP) { const kn = (x, z) => (kis((z + Y) / DOG | 0, 0, DN - 1)) * DN + kis((x + Y) / DOG | 0, 0, DN - 1), koy = (x, z, q) => { const k = kn(x, z); let L = YAPI.get(k); if (!L) YAPI.set(k, L = { E: [], K: [] }); L[q.length === 4 ? 'K' : 'E'].push(q); }; for (const e of J.ESYA || []) koy(e[1], e[2], e); for (const [tip, x, z, yaw, y] of J.ENKAZT || []) koy(x, z, ['TankEnkaz_' + 'ABC'[tip], x, z, yaw, y, 1]); for (const k of SP.KULE) koy(k[0], k[1], k); }
  const esyaAd = e => typeof e[0] === 'string' ? e[0] : J.ESAD[e[0]];
  const esyaKutu = (e, it) => { const [, x, z, yaw, y, s] = e, C = Math.cos(yaw), Sn = Math.sin(yaw); for (const [x0, x1, y0, y1, z0, z1, mat, dn, mx, mz] of J.ESYA_K[esyaAd(e)] || []) { if (dn != null) { /* kendi ekseninde dönük kutu (top tabyasının torba yayı) */ dikd([[0, 0, (x1 - x0) / 2 * s, (z1 - z0) / 2 * s]], x + (mx * C + mz * Sn) * s, z + (-mx * Sn + mz * C) * s, yaw + dn, y + y0 * s, y + y1 * s, mat || 'tahta', b => { b.nm = 1; it(b); }); continue; } const cx = (x0 + x1) / 2 * s, cz = (z0 + z1) / 2 * s; dikd([[cx, cz, (x1 - x0) / 2 * s, (z1 - z0) / 2 * s]], x, z, yaw, y + y0 * s, y + y1 * s, mat || 'tahta', b => { b.nm = 1; it(b); }); } };
  const yapiKat = (ci, cj, f) => { const L = YAPI.get(cj * DN + ci); if (!L) return; for (const k of L.K) SP.kuleKat(k, f); for (const e of L.E) if (esyaAd(e) === 'Iskele') { const X = Math.abs(Math.sin(e[3])) > .7; f(X ? { x0: e[1] - 3.05, x1: e[1] + 3.05, z0: e[2] - 1.25, z1: e[2] + 1.25, y: e[4] + .95 } : { x0: e[1] - 1.25, x1: e[1] + 1.25, z0: e[2] - 3.05, z1: e[2] + 3.05, y: e[4] + .95 }); } }; // iskele döşemesi (dönüşü hep 90° katı) // kule platformu ve merdiveni
  const dogaKutu = (ci, cj, it) => { const L = YAPI.get(cj * DN + ci); if (L) { for (const e of L.E) esyaKutu(e, it); for (const k of L.K) SP.kuleKutu(k, it); } return dogaKutu0(ci, cj, it); };
  // seyrek ot öbekleri (yalnız görünüş; istek 54): 64 m karede en çok ~40, örtü < %1; yola yakın olanı çizen eler
  const ot = (ci, cj, ver) => { if (!SP) return; const x0 = ci * DOG - Y, z0 = cj * DOG - Y; let h = Math.imul(ci + 7, 374761393) ^ Math.imul(cj + 3, 668265263); const r = () => { h = Math.imul(h ^ h >>> 15, 2246822519) + 0x6D2B79F5 | 0; return ((h ^ h >>> 13) >>> 0) / 4294967296; }; const n = 4 + (r() * r() * 38 | 0); for (let i = 0, kx = 0, kz = 0; i < n; i++) { if (i % 5 === 0) { kx = r() * DOG; kz = r() * DOG; } const x = x0 + (kx + r() * 13) % DOG, z = z0 + (kz + r() * 13) % DOG, s = .5 + r() * .8, yaw = r() * 6.283; if (al(x, z) < 2.6 || egim(x, z) > .7 || SP.yakin(x, z, 1.3)) continue; ver(x, z, yaw, s); } };
  const dogaKutu0 = (ci, cj, it) => doga(ci, cj, (t, x, z, yaw, s) => {"""),
 ("  return { J, TUN, tunBul,", "  return { J, SP, YAPI, yapiKat, esyaAd, ot, TUN, tunBul,"))

yama(W + '/buyuk.js',
 ("import { tunelKur, araziKes, tunelVar } from './tunel51.js';", "import { siperKesKur } from './siperag52.js'; import { siperCizKur } from './siperciz52.js'; import { zeminYukle, zeminKur } from './zemin52.js'; import { gokYukle, gokKur } from './gok52.js';\nimport { tunelKur, araziKes, tunelVar } from './tunel51.js';"),
 ("  const yikik = ad === 'sehir'; let D = null,", "  const cnk = ad === 'canakkale'; let SCZ = null, Z = null, ZT = null, GK = null, GT = null; const yari = new Map(); // cnk: siperli toprak harita (Çanakkale)\n  let KTM = null; const kitler = () => { KTM ??= ['SiperKit', 'TankEnkaz', 'KayaKit'].map(n => Promise.resolve(D.modelSade?.(n)).catch(e => { console.warn('model açılmadı', n, e?.message); return null; }).then(s => s || { scene: new THREE.Group() })); return { kit: KTM[0], ekler: KTM.slice(1) }; }; // yalnız bu haritada inen modeller\n  const yikik = ad === 'sehir'; let D = null,"),
 # yer bilgisi ve çarpışma
 ("  M.zeminTur = (x, z, y = 1e9) => {", """  // siper ve yeraltı tüneli: game.js kancaları (öbür haritalarda hiçbir şey yapmaz). arac: araç nesnesi (tank teli ezer)
  M.siperIt = (p, r, y, arac) => { const s = A?.SP; if (!s) return; if (arac?.T) { s.itArac(p, r, y); s.engelIt(p, r, y, arac.T.tip === 'tank' || /tank/i.test(arac.T.ad || arac.ad || '')); } else { s.it(p, r, y); s.engelIt(p, r, y); } };
  M.tavan = (x, z, y) => A?.SP ? A.SP.tavan(x, z, y) : Infinity; M.yeralti = (x, z, y) => !!A?.SP?.yeralti(x, z, y); M.siperde = (x, z, y) => !!A?.SP?.siperde(x, z, y); M.tunelKoyu = p => SCZ?.loslug ? SCZ.loslug(p.x, p.y - .2, p.z) : 0; M.siperTirman = (p, bos) => A?.SP?.tirman(p, bos) || null;
  // el bombası siper ve tünel duvarından seker: v.nx/v.nz = çarpılan yüz
  M.siperBomba = (p, v) => { const s = A?.SP; if (!s) return 0; const x = p.x, z = p.z, tv = s.tavan(x, z, p.y - .1); if (p.y > tv - .06) { p.y = tv - .06; v.y = -Math.abs(v.y) * .3; } if (!s.it(p, .06, p.y)) return 0; const a = p.x - x, b = p.z - z; if (a * a + b * b < 1e-6) return 0; const X = Math.abs(a) > Math.abs(b); v.nx = X ? Math.sign(a) : 0; v.nz = X ? 0 : Math.sign(b); return 2; };
  M.zeminTur = (x, z, y = 1e9) => { if (cnk) { if (!A) return 'toprak'; const s = A.SP; return s.kopru(x, z) > -90 && y > A.al(x, z) - .4 ? 'tahta' : A.al(x, z) < .06 ? 'su' : 'toprak'; }"""),
 ("if (e || !A) return e || ''; const h = A.al(x, z); return h < 0 ?", "if (e || !A) return e || ''; const h = A.al(x, z); if (cnk) return h < 0 ? 'DENİZ' : h < 2.6 ? 'KIYI' : A.SP.yakin(x, z, 30) ? 'SİPER HATTI' : h > 60 ? 'SIRTLAR' : 'KIRAÇ'; return h < 0 ?"),
 # zemin, deniz, uzak katman (zemin52.js) ve gökyüzü (gok52.js)
 ("await M.veri(); const al = async L =>", "await M.veri(); const zp = cnk ? Promise.all([zeminYukle(), gokYukle()]) : null; const al = async L =>"),
 ("T = t; Nn = n; T.gok.mapping", "if (zp) [ZT, GT] = await zp; T = t; Nn = n; T.gok.mapping"),
 ("Object.assign(MT, { arazi: araziMat(),", "if (cnk) Z = zeminKur({ A, T: ZT, hafif: D.TOUCH && uzakK < .9 ? 1 : 0, hav: HAVA }); Object.assign(MT, { arazi: Z ? Z.araziMat() : araziMat(),"),
 ("const su = new THREE.Mesh(new THREE.PlaneGeometry(A.W * 2.2, A.W * 2.2).rotateX(-PI / 2), MT.su); su.position.y = 0; suM = su; su.receiveShadow = true;", "const su = Z ? Z.deniz : new THREE.Mesh(new THREE.PlaneGeometry(A.W * 2.2, A.W * 2.2).rotateX(-PI / 2), MT.su); su.position.y = 0; suM = Z ? null : su; su.receiveShadow = !Z; if (Z) { G.add(Z.uzak); pusH.visible = false; GK = gokKur({ T: GT, yon: -2.2, zemin: (x, z) => A.zem(x, z) }); G.add(GK.grup); M.isik = GK.isik; }"),
 ("HAVA.doku.value = t; const me = HAVA.ag = new THREE.Mesh(araziBol(-A.Y, -A.Y, A.B * 4, A.W), MT.arazi);", "HAVA.doku.value = t; const me = HAVA.ag = new THREE.Mesh(Z ? new THREE.BufferGeometry() : araziBol(-A.Y, -A.Y, A.B * 4, A.W), MT.arazi); /* Çanakkale'de uzak arazi hep çizilir: yalnız havadan doku gerekir */"),
 # arazi parçası: siper kesimi karelere bölünür
 ("  function araziBol(x0, z0, adm, b) {", """  // siperli kare: ağ bir karede, kesim sonraki karelerde (en çok 3 ms). Bitmediyse null
  function araziAdim(x0, z0, adm, b) { if (!A.SP || adm > Math.max(4, A.B)) return araziBol(x0, z0, adm, b); const no = x0 + '|' + z0; let y = yari.get(no); if (!y) { const g = araziBol(x0, z0, adm, b); y = { g, k: siperKesKur(A.SP, x0, z0, b, g.attributes.position.array, g.attributes.normal.array, g.index.array, adm, D.TOUCH ? 1.6 : 1) }; if (yari.size > 12) yari.clear(); yari.set(no, y); return null; }
    if (!y.k.adim(M.hizli ? 30 : 2.4)) return null; yari.delete(no); const { V, N, I } = y.k.sonuc, g = y.g; g.setAttribute('position', new THREE.BufferAttribute(V, 3)); g.setAttribute('normal', new THREE.BufferAttribute(N, 3)); g.setIndex(new THREE.BufferAttribute(I, 1)); g.computeBoundingSphere(); return g; }
  function araziBol(x0, z0, adm, b) {"""),
 ("B = A.B, y0 = B < 6 ? 170 : 420;", "B = A.B, ince = B < 3, y0 = ince ? (D.TOUCH ? 34 : 70) : B < 6 ? 170 : 420; /* 2 m ızgara (Çanakkale) yalnız dibimizde; siper 4 m ızgarada da kesilir */"),
 ("L = dd < y1 ? B : dd < 900 ? B * 2 : B * 4;", "L = dd < y1 ? B : ince ? (dd < (D.TOUCH ? 200 : 230) ? 4 : /* siper 170 m'den sonra arazinin üstüne serilen şeritle çizilir */ dd < 1000 ? 8 : 16) : dd < 900 ? B * 2 : B * 4;"),
 ("is.push([b ? 400 + dd : dd * .3, () => { const e = bol.get(k), me = new THREE.Mesh(araziBol(x0, z0, L, 256), MT.arazi);", "is.push([b ? 400 + dd : dd * .3, () => { const ag = araziAdim(x0, z0, L, 256); if (!ag) return 1; const e = bol.get(k), me = new THREE.Mesh(ag, MT.arazi);"),
 # yol: toprak, kaldırımsız
 ("ekY(serit(L, y.g, y.g, .08), 'asf', L[0][0], L[0][1])", "ekY(serit(L, y.g, y.g, .08), cnk ? 'top' : 'asf', L[0][0], L[0][1])"),
 ("    M.kenar = kenarKur({", "    M.kenar = cnk ? null : kenarKur({"),
 # yeşillik yok: çimen ve yapraklı çalı kurulmaz (kuru ot ve ölü çalıyı siperciz52.js çizer: A.doga tür 3)
 ("  function cimKare(i, j) {", "  function cimKare(i, j) { if (cnk) return null;"),
 ("    const L = [], LB = []; for (const [x, z, yaw, s, t] of K) {", "    if (cnk) { g.clear(); } const L = [], LB = []; for (const [x, z, yaw, s, t] of K) {"),
 # kayalar: yosunlu doku yerine kuru kireçtaşı (Çanakkale'de yeşil yok)
 ("if (t === 5 && q.lv) { LB.push(", "if ((t === 5 || cnk) && q.lv) { LB.push("), ("} else if (t === 5) LB.push({ D: [kutuUv(w, x, z)] });", "} else if (t === 5 || cnk) LB.push({ D: [kutuUv(w, x, z)] });"),
 ("kayaB: LM({ map: T.kaya, color: new THREE.Color(1.12, 1.1, 1.06) }),", "kayaB: LM(cnk && ZT?.kir ? { map: ZT.kir, color: '#f0dfbd' } : { map: T.kaya, color: new THREE.Color(1.12, 1.1, 1.06) }),"),
 # yakın çevre: kule katları + siper çizimi
 ("const L = []; A.dogaKutu(i, j, b => L.push(b)); carK.set(k, { x0, z0, sil: L.length ? D.akis(L, []) : null });", "const L = [], KT = []; A.dogaKutu(i, j, b => L.push(b)); A.yapiKat(i, j, f => KT.push(f)); carK.set(k, { x0, z0, sil: L.length || KT.length ? D.akis(L, KT) : null });"),
 ("TNL = tunelKur({ A, MT, T, yikik, ASSETS: D.ASSETS, ekle: o => G.add(o) });", "TNL = tunelKur({ A, MT, T, yikik, ASSETS: D.ASSETS, ekle: o => G.add(o) }); if (cnk) { A.SP.telEz.fill(0); SCZ = siperCizKur({ A, J, SP: A.SP, MT, T, D, THREE, grup: G, uzak: () => uzakK, yolD, Z, ...kitler(), kesik: (i, j) => { const b = bol.get(i * 1000 + j); return !!b && b.userData.L <= Math.max(4, A.B); } }); }"),
 ("    TNL?.bak(cx, cy, cz, uz, hava);", "    TNL?.bak(cx, cy, cz, uz, hava); SCZ?.plan(cx, cy, cz, uz, hava, is);"),
 ("    if (Math.abs(p.z) > A.Y + 900) return;", "    if (Z) { const ic = M.yeralti(p.x, p.z, p.y); GK.guncelle(dt, cam, macSn, { ic, duzey: D.TOUCH && uzakK < .7 ? 0 : 1 }); Z.guncelle(dt, M.isik); } SCZ?.guncelle(dt, cam, t, isik); if (Math.abs(p.z) > A.Y + 900) return;"),
 ("TNL?.sil(); TNL = null; suM = null;", "TNL?.sil(); TNL = null; SCZ?.sil(); SCZ = null; if (KTM) { for (const q of KTM) q.then(s => (s.scene || s).traverse(o => { if (!o.isMesh) return; o.geometry.dispose(); for (const m of [].concat(o.material)) { for (const k in m) if (m[k]?.isTexture) m[k].dispose(); m.dispose(); } })); KTM = null; } yari.clear(); Z?.sil(); GK?.sil(); Z = ZT = GK = GT = null; suM = null;"),
 ("M.guncelle = (dt, cam, t, isik) => {", "M.guncelle = (dt, cam, t, isik, macSn = 0) => { /* macSn: maçın saniyesi (güneşin inişi) */"),
 # harita çizimi
 ("if (h < 2.2) { r = 218; gg = 204; b = 164; } r -= isk;", "if (cnk) { const kz = A.mac[m * 4] / 255, tn = kis((A.mac[m * 4 + 2] / 255 - .34) * 2.2, 0, 1), kl = kis(ta / 255 * .8 + yum(.3, .75, A.egim(x, z)) * .7, 0, 1); r = 150 + 26 * tn; gg = 120 + 22 * tn; b = 84 + 14 * tn; r -= r * kz * .16; gg -= gg * kz * .2; b -= b * kz * .24; r += (214 - r) * kl; gg += (200 - gg) * kl; b += (176 - b) * kl; } if (h < 2.2) { r = 218; gg = 204; b = 164; } r -= isk;"),
 ("for (const [w, r] of [[3, yikik ? '#d8d2c0' : '#a98f62'], [0, yikik ? '#565a60' : '#d2bd8c']])", "for (const [w, r] of cnk ? [[2, 'rgba(110,78,48,.75)'], [-1, '#e6d3a4']] : [[3, yikik ? '#d8d2c0' : '#a98f62'], [0, yikik ? '#565a60' : '#d2bd8c']])"),
 ("    if (cek && G) { g.save(); g.beginPath(); g.rect(X(-412), Z(-902)", "    if (A.SP) siperHarita(g, X, Z, k, en, gor);\n    if (cek && G) { g.save(); g.beginPath(); g.rect(X(-412), Z(-902)"),
 ("  // ------------------------------------------------------------ eski şehir modülüyle ortak arayüz", """  // siper hatları, yeraltı tünelleri (kesik çizgi), kuleler, kamplar; yakında tel, engel, krater ve köprüler
  function siperHarita(g, X, Z, k, en, gor) { const s = A.SP, cz = (P, w, r) => { g.lineWidth = w; g.strokeStyle = r; g.beginPath(); for (const p of P) { if (!gor(Math.min(p.ax, p.bx) - 4, Math.max(p.ax, p.bx) + 4, Math.min(p.az, p.bz) - 4, Math.max(p.az, p.bz) + 4)) continue; g.moveTo(X(p.ax), Z(p.az)); g.lineTo(X(p.bx), Z(p.bz)); } g.stroke(); };
    if (k > .5) { g.fillStyle = 'rgba(92,64,40,.5)'; for (const q of s.K) if (gor(q.x - 5, q.x + 5, q.z - 5, q.z + 5)) { g.beginPath(); g.arc(X(q.x), Z(q.z), q.r * k, 0, 7); g.fill(); } }
    const A0 = s.S.filter(p => p.tip === 0), A1 = s.S.filter(p => p.tip !== 0 && (k > .4 || p.tip !== 2)); cz(A1, Math.max(.9, 2 * k), 'rgba(92,60,38,.8)'); cz(A0, Math.max(1.5, 4 * k), 'rgba(238,220,176,.55)'); cz(A0, Math.max(1.1, 2.4 * k), '#5a3a26');
    g.save(); g.setLineDash([Math.max(2.5, 5 * k), Math.max(2, 3.5 * k)]); cz(s.T, Math.max(1.4, 2.6 * k), '#2f2620'); g.restore(); if (k > .8) { g.fillStyle = 'rgba(47,38,32,.55)'; for (const o of s.O) if (gor(o.x - 6, o.x + 6, o.z - 6, o.z + 6)) { g.save(); g.translate(X(o.x), Z(o.z)); g.rotate(Math.atan2(o.uz, o.ux)); g.fillRect(-o.l * k, -o.g * k, 2 * o.l * k, 2 * o.g * k); g.restore(); } }
    if (k > .35) { cz(s.E.filter(e => e.tel && !s.telEz[e.i]), Math.max(.7, .5 * k), 'rgba(70,66,62,.85)'); if (k > .7) { g.strokeStyle = '#6b3c24'; g.lineWidth = Math.max(1, .45 * k); g.beginPath(); for (const e of s.E) if (!e.tel && gor(e.ax - 2, e.ax + 2, e.az - 2, e.az + 2)) { const x = X(e.ax), z = Z(e.az), q = 1.1 * k; g.moveTo(x - q, z - q); g.lineTo(x + q, z + q); g.moveTo(x + q, z - q); g.lineTo(x - q, z + q); } g.stroke(); g.fillStyle = '#b98f5c'; for (const q of s.KOP) if (gor(q.x - 3, q.x + 3, q.z - 3, q.z + 3)) { g.save(); g.translate(X(q.x), Z(q.z)); g.rotate(Math.atan2(q.uz, q.ux)); g.fillRect(-1.6 * k, -.8 * k, 3.2 * k, 1.6 * k); g.restore(); } } }
    for (const q of s.KULE) if (gor(q[0] - 9, q[0] + 9, q[1] - 9, q[1] + 9)) { const w = Math.max(2.6, 4 * k), x = X(q[0]), z = Z(q[1]); g.fillStyle = '#2c241d'; g.fillRect(x - w / 2 - 1, z - w / 2 - 1, w + 2, w + 2); g.fillStyle = '#f0dfae'; g.fillRect(x - w / 2, z - w / 2, w, w); }
    if (k > .5) { const R = { Cadir: ['#eadfc4', 4.2, 5.2], KomutaSiginak: ['#6b4d33', 6.2, 5.2], TopTabya: ['#8a6a48', 9.2, 5.8], TasDuvar: ['#b9ac92', 3, .8], Iskele: ['#7a5636', 2.8, 16], KiyiKaya_A: ['#d9cdb0', 3.4, 3.2], KiyiKaya_B: ['#d9cdb0', 3, 2.6] }; for (const e of J.ESYA) { const r = R[J.ESAD[e[0]]]; if (!r || !gor(e[1] - 9, e[1] + 9, e[2] - 9, e[2] + 9)) continue; g.save(); g.translate(X(e[1]), Z(e[2])); g.rotate(-e[3]); g.fillStyle = r[0]; g.fillRect(-r[1] / 2 * k * e[5], -r[2] / 2 * k * e[5], r[1] * k * e[5], r[2] * k * e[5]); g.restore(); } } }
  // ------------------------------------------------------------ eski şehir modülüyle ortak arayüz"""))

yama(W + '/bolge.js',
 ("// kara(x, z): verilirse dairelerin ortası", "// Çanakkale (2×2 km, 100 kişi, 30 dk): ilk alan 7:00'de rastgele bir yerde belirir, son alan 30:00'da kapanır\nexport const ASAMA_CANAKKALE = [[420, 240, 620, 0.3], [740, 120, 410, 0.7], [950, 100, 265, 1.2], [1130, 90, 165, 2.2], [1300, 80, 95, 3.5], [1450, 65, 50, 5.5], [1590, 55, 22, 8.5], [1730, 70, 0.1, 12]], TAKVIM = { canakkale: ASAMA_CANAKKALE };\n// kara(x, z): verilirse dairelerin ortası"),
 ("export function bolgeKur(tohum, X, Z, kara) { const ASAMA_ = X > 2000", "export function bolgeKur(tohum, X, Z, kara, takvim) { const ASAMA_ = typeof takvim === 'string' && TAKVIM[takvim] || (X > 2000"),
 ("ASAMA_UZUN : ASAMA;\n", "ASAMA_UZUN : ASAMA);\n"))
yama(W + '/bolgeciz.js', ("B = ac ? bolgeKur(tohum, X, Z, kara) : null;", "B = ac ? bolgeKur(tohum, X, Z, kara, ac) : null;"))
yama(W + '/haritalar.js',
 ("const B0 = buyukHarita('sehir', M0), B1 = buyukHarita('vadi', null);", f"const B0 = buyukHarita('sehir', M0), B1 = buyukHarita('vadi', null), B2 = buyukHarita('canakkale', null); B2.INIS = {INIS}; // sunucuda aynı liste canakkale.json'dan okunur"),
 ("export const HARITALAR = {\n  sehir: { m: B0,", """export const HARITALAR = {
  canakkale: { m: B2, ad: 'Çanakkale', boy: '2 × 2 km', kisa: '100 oyuncu · yaklaşık 30 dakika · siperler, yeraltı tünelleri, tanklar', acik: '2 × 2 km · 100 oyuncu · yaklaşık 30 dakika', img: 'img/harita_canakkale.jpg', WORLD: 2000, HALFZ: 1000, sis: 1.25, gunduz: 1, bolge: 'canakkale' /* kendi 30 dakikalık takvimi */, temiz: 1, dis: 0, ucak: 58, yukle: 'Çanakkale',
    haric: [...new Set([...SEHIR_OZEL, 'Traktor', 'Uzak', 'Kum_Torbasi_Siper_1', ...['Agac', 'Askeri', 'Bitki', 'Esya', 'Mobilya', 'Sokak', 'Yikinti'].map(k => 'Kit_' + k)])] },
  sehir: { gizli: 1, /* yerini Çanakkale aldı: listelerde görünmez; eski sürümle kurulan maça girilebilsin diye durur */ m: B0,"""),
 ("let A = 'sehir';", "let A = 'canakkale';"),
 ("Object.hasOwn(HARITALAR, a) ? a : 'sehir';", "Object.hasOwn(HARITALAR, a) ? a : 'canakkale';\nexport const haritaSecili = a => { const h = haritaTemiz(a); return HARITALAR[h].gizli ? 'canakkale' : h; }; // ayarda kalan eski harita yenisine döner"))

yama(W + '/game.js',
 ("haritaTemiz, haritaBilgi, modelBirak } from './haritalar.js';", "haritaTemiz, haritaSecili, haritaBilgi, modelBirak } from './haritalar.js';"),
 ("sky.visible = !FI; } if (FI) dir.copy(FI.yon);", "sky.visible = !FI; } if (sky.visible !== !FI) sky.visible = !FI; /* Çanakkale'nin kubbesini harita çizer */ if (FI) dir.copy(FI.yon);"),
 ("SEHIR.guncelle(dt, camera, match.t, 1 - darkness() * 0.8)", "SEHIR.guncelle(dt, camera, match.t, 1 - darkness() * 0.8, macT())"),
 ("dunyaAd = 'sehir';", "dunyaAd = 'canakkale';"),
 ("SEHIR.kur({ grup: worldGroup, ASSETS,", "SEHIR.kur({ grup: worldGroup, ASSETS, modelSade: n => modelIndir(n, buf => modelAc(buf, glbAc, loader, renderer, TOUCH)) /* yalnız Çanakkale'nin modelleri */,"),
 ("hemi.groundColor.copy(FI.alt); } else if (hemi0)", "hemi.groundColor.copy(FI.alt); const tk = SEHIR.tunelKoyu?.(camera.position) || 0; if (tk > 0) { hemi.intensity *= 1 - .72 * tk; sun.intensity *= 1 - tk; } /* tünelin içi loş */ } else if (hemi0)"),
 ("const secHarita = () => haritaTemiz(settings.harita),", "settings.harita = haritaSecili(settings.harita); const secHarita = () => haritaTemiz(settings.harita),"),
 ("seyret(g, hr || 'sehir')", "seyret(g, hr || 'canakkale')"),
 # çarpışma: siper ve tünel duvarı, araç için hendek, tel, demir engel
 ("  if (p.z < BEK_Z) { p.x = clamp(p.x, -HALF + 1, HALF - 1);", "  if (buyukH && p.z < BEK_Z) SEHIR.siperIt?.(p, r, yMin, skip);\n  if (p.z < BEK_Z) { p.x = clamp(p.x, -HALF + 1, HALF - 1);"),
 ("const TIRMAN = tirmanKur({ Vec: V3, boxesNear, groundAt, boxTopAt, collide });", "const TIRMAN = tirmanKur({ Vec: V3, boxesNear, groundAt, boxTopAt, collide, siper: (p, bos) => buyukH ? SEHIR.siperTirman?.(p, bos) : null });"),
 ("p.vel.y -= 14 * dt; p.pos.y += p.vel.y * dt; if (p.pos.y <= gh", "p.vel.y -= 14 * dt; p.pos.y += p.vel.y * dt; if (p.vel.y > 0 && buyukH && SEHIR.tavan) { const tv = SEHIR.tavan(p.pos.x, p.pos.z, p.pos.y) - 1.82; if (p.pos.y > tv) { p.pos.y = Math.max(gh, tv); p.vel.y = 0; } } /* tünelde baş tavana değer */ if (p.pos.y <= gh"),
 ("kutular: (x, z) => boxesNear(x, z, .1) };", "kutular: (x, z) => boxesNear(x, z, .1), siper: (p, v) => buyukH && p.z < BEK_Z ? SEHIR.siperBomba?.(p, v) : 0 };"))

yama(W + '/bombaat.js',
 ("const o = p.clone(); v.y -= FIZ.g * dt; p.addScaledVector(v, dt); const y = D.zemin(", "const o = p.clone(); v.y -= FIZ.g * dt; p.addScaledVector(v, dt); if (D.siper?.(p, v)) return 2; const y = D.zemin("))
yama(W + '/tirman.js',
 ("  function basla(p) { const o = bul(p); if (!o) return null;", "  // C.siper: önünde kutu yoksa siperin kenarı (siper52.js) denenir; dönen yol aynı biçimdedir\n  function basla(p) { const o = bul(p) || C.siper?.(p, bos); if (!o) return null;"))
yama(W + '/haritasayfa.js', ("L = Object.entries(C.HARITALAR).filter(([k]) => grup(k) === S.tab)", "L = Object.entries(C.HARITALAR).filter(([k, B]) => !B.gizli && grup(k) === S.tab)"))
yama(W + '/odaui.js', ("S = { hr: 'sehir',", "S = { hr: 'canakkale',"), ("KISI = { sehir: 100,", "KISI = { canakkale: 100, sehir: 100,"), ("${Object.entries(C.HARITALAR).map(([k, B]) =>", "${Object.entries(C.HARITALAR).filter(([, B]) => !B.gizli).map(([k, B]) =>"))
yama(W + '/sayfalar.js', ("const HAD = { sehir: 'Yıkık Şehir',", "const HAD = { canakkale: 'Çanakkale', sehir: 'Yıkık Şehir',"))
yama(W + '/paketler.js', ("export const PAKET = {\n", "export const PAKET = {\n  canakkale: ['Çanakkale', 'Harita', k => ortakHar(k) || k.startsWith('harita/canakkale.') || k.startsWith('harita/cnk/'), 'img/harita_canakkale.jpg'],\n"))

# ================================================================= sunucu
yama(V + '/buyukharita.js',
 ("const AYAR = {\n", "const AYAR = {\n  canakkale: { hiz: 58, tempo: [[0, 1], [300, .88], [600, .74], [900, .57], [1200, .39], [1500, .2], [1680, .08], [1800, .02]] }, // tempo: maçın hangi saniyesinde kişilerin ne kadarı kalmalı; iniş yerleri canakkale.json'dan (INIS)\n"),
 ("EV = ac(ad + '_ev.json.gz'),", "SP = A.SP || null, EV = fs.existsSync(path.join(YER, ad + '_ev.json.gz')) ? ac(ad + '_ev.json.gz') : { kutu: [], kat: [], mat: [] },"),
 ("const F = izgara(KAT.length,", "if (SP) for (let j = 0; j < A.DN; j++) for (let i = 0; i < A.DN; i++) A.yapiKat(i, j, f => KAT.push(f)); // kule platformları ve merdivenleri\nconst F = izgara(KAT.length,"),
 ("const dolu = (x, z, r = .4) => yakinda(", "const dolu = (x, z, r = .4) => !!SP && SP.yakin(x, z, r) || yakinda("),
 ("  p.x = sin(p.x, -X + 1, X - 1); p.z = sin(p.z, -Z + 1, Z - 1); return p; }", "  if (SP) { SP.it(p, r, y); SP.engelIt(p, r, y); } p.x = sin(p.x, -X + 1, X - 1); p.z = sin(p.z, -Z + 1, Z - 1); return p; }"),
 ("  KAT.forEach((f, i) => { if (!f.axis", "  const SY = SP ? require('./siperyol52.js').kur({ A, SP, J, X, S, KS, KN: 128, KW }) : null, MAL = SY ? SY.kabaBoya(kaba) : null; // Çanakkale: siper, tünel ve kule yolu\n  KAT.forEach((f, i) => { if (!f.axis") if False else ("function kopruOrta(x, z) {", "const SY = SP ? require('./siperyol52.js').kur({ A, SP, J, X, S, KS, KN: 128, KW }) : null, MAL = SY ? SY.kabaBoya(kaba) : null; // Çanakkale: siper, tünel ve kule yolu (MAL: kaba ızgarada geçiş bedeli)\nfunction kopruOrta(x, z) {"),
 ("  kare.set(no, k); if (kare.size > KARE_COK)", "  if (SY) SY.boya(k, x0, z0); kare.set(no, k); if (kare.size > KARE_COK)"),
 ("const engelMi = i => { const j = i * 6; if (RAY[i]) return false;", "const engelMi = i => { const j = i * 6; if (RAY[i]) return false; if (SP) { let t = 1e9; for (const x of [B[j] - .3, B[j + 1] + .3]) for (const z of [B[j + 2] - .3, B[j + 3] + .3]) t = Math.min(t, A.al(x, z)); return B[j + 5] >= t + .3 && B[j + 4] <= t + 1.65; } /* yamaçta: kutunun aşağı yanından da geçilemez (it ile aynı eşik) */"),
 ("const yurunur = (x, z) => SN(x) && SN(z) && !kapali(", "const yurunur = (x, z, y) => SN(x) && SN(z) && (SP !== null && y !== undefined && y < A.al(x, z) - .45 && SP.yeralti(x, z, y) && !SP.blokta(x, z, .3) || !kapali("),
 ("Math.floor((x + X) / S), Math.floor((z + Z) / S));\n// A*:", "Math.floor((x + X) / S), Math.floor((z + Z) / S)));\n// A*:"),
 ("  return { W, yer: yerP, ara: (a, b, sinir) => {", "  const bedel = new Uint8Array(n); let bd = false; // yalnız Çanakkale'de: siperden geçmenin bedeli\n  return { W, yer: yerP, bedel, bedelli: v => { bd = v; }, ara: (a, b, sinir) => {"),
 ("const c = g[v] + (k > 3 ? 1.414 : 1); if (dm[w] !== st", "const c = g[v] + (k > 3 ? 1.414 : 1) + (bd ? bedel[w] : 0); if (dm[w] !== st"),
 ("function yol(x0, z0, x1, z1) { if (!SN(x0)", """function yol(x0, z0, x1, z1, y0, y1) { if (SY !== null) { const q = SY.yol(yol0, x0, z0, x1, z1, y0, y1); if (q !== undefined) return q; } return yol0(x0, z0, x1, z1); }
function yol0(x0, z0, x1, z1) { if (!SN(x0)"""),
 ("KP.yer.set(kaba.subarray(pz * KW + ox + u, pz * KW + ox + v), s + u); }", "KP.yer.set(kaba.subarray(pz * KW + ox + u, pz * KW + ox + v), s + u); if (MAL) KP.bedel.set(MAL.subarray(pz * KW + ox + u, pz * KW + ox + v), s + u); } KP.bedelli(!!MAL);"),
 # gezi noktaları: tünel ve kule noktaları da (yükseklikleriyle)
 ("const EH = 64, evIz = new Map(); for (const g of evNokta) {", "const EH = 64, evIz = new Map(); for (const g of SP ? ganimet : evNokta) {"),
 ("yurunur, yakinBos, yuksekSay, B, N, yakinda, RAY,", "yurunur, yakinBos, yuksekSay, B, N, yakinda, RAY, SP, SY, bombaSiper: SP ? bombaSiper : null,"),
 ("hiz: AY.hiz, dropSon: AY.dropSon, dogus: null, inis: AY.inis,", "hiz: AY.hiz, tempo: AY.tempo || null, dropSon: AY.dropSon, dogus: null, inis: AY.inis || J.INIS,"),
 ("const arac = [...(C ? C.arac : []), ...J.ARAC];", """const arac = [...(C ? C.arac : []), ...J.ARAC];
// el bombası: siper ve tünel duvarından, tünel tavanından seker (oyundaki siperBomba ile aynı)
function bombaSiper(n) { const x = n.x, z = n.z, tv = SP.tavan(x, z, n.y - .1); if (n.y > tv - .06) { n.y = tv - .06; n.vy = -Math.abs(n.vy) * .3; } if (!SP.it(n, .06, n.y)) return; const a = Math.abs(n.x - x), b = Math.abs(n.z - z); if (a > b) n.vx *= -.45; else if (b > 0) n.vz *= -.45; }"""))
yama(V + '/harita.js',
 ("const HARITA = ['sehir',", "const HARITA = ['canakkale', 'sehir',"),
 ("if (!HARITA.includes(ad)) ad = 'sehir';", "if (!HARITA.includes(ad)) ad = 'canakkale';"))
yama(V + '/oda.js',
 ("const HR = { sehir: 100,", "const HR = { canakkale: 100, sehir: 100,"),
 ("m.hr : e.hr || 'sehir',", "m.hr : e.hr || 'canakkale',"))
yama(V + '/server.js',
 ("m.hr === 'vadi' || m.hr === 'arena' || m.hr === 'ambar' ? m.hr : 'sehir')", "m.hr === 'canakkale' || m.hr === 'vadi' || m.hr === 'arena' || m.hr === 'ambar' ? m.hr : 'sehir' /* eski sürüm yalnız bunu bilir */)"))
yama(V + '/mac.js',
 ("BLG.bolgeKur(this.tohum, H.X, H.Z, H.kara || null)", "BLG.bolgeKur(this.tohum, H.X, H.Z, H.kara || null, H.ad)"),
 ("  sayim(u) { const T =", "  // yavaş tempo (Çanakkale): 30 dakikalık maçta beklenenden az kişi kaldıysa oyuncudan uzaktaki botlar birbiriyle dövüşmeyi bırakır (bot.js dusun). Oyuncuya davranışları değişmez\n  tempo() { const L = this.H.tempo; if (!L) return; let i = 0; while (i < L.length - 2 && this.t > L[i + 1][0]) i++; const [a, p] = L[i], [b, q] = L[i + 1], k = Math.min(1, (this.t - a) / (b - a)); let n = 0; for (const u of this.birim) if (u.al) n++; this.sakin = n < this.birim.length * (p + (q - p) * k); }\n  sayim(u) { if (!u) this.tempo(); const T ="),
 ("else { n.x += n.vx * q; n.y += n.vy * q; n.z += n.vz * q; } const yr =", "else { n.x += n.vx * q; n.y += n.vy * q; n.z += n.vz * q; } this.H.bombaSiper?.(n); const yr ="))
yama(V + '/bot.js',
 ("d = Math.hypot(dx, dz); if (d > menzil * (u.durus", "d = Math.hypot(dx, dz); if (u.bot && M.sakin && b.yakin > 130) continue; if (d > menzil * (u.durus"),
 ("function dusun(M, b) { const H = M.H;", "function dusun(M, b) { const H = M.H; if (M.sakin && b.hedef?.bot && b.yakin > 130) { b.hedef = b.sonG = b.git = b.yol = null; b.hal = 'devriye'; b.durus = 0; } /* tempo: oyuncudan uzakta botlar birbirini bırakır (mac.js) */"),
 ("function yolIste(M, b, x, z) {", "function yolIste(M, b, x, z, y) {"),
 ("const q = H.yol(b.x, b.z, x, z); b.yt = M.t;", "const q = H.yol(b.x, b.z, x, z, b.y, y); b.yt = M.t;"),
 ("if (!acikMi(H, b.x, b.z, n[0], n[1])) { const f", "if (!acikMi(H, b.x, b.z, n[0], n[1], b.y)) { const f"),
 ("const acikMi = (H, a, b, c, d) => {", "const acikMi = (H, a, b, c, d, y) => {"),
 ("if (!H.yurunur(a + (c - a) * i * .5 / L, b + (d - b) * i * .5 / L)) return false;", "if (!H.yurunur(a + (c - a) * i * .5 / L, b + (d - b) * i * .5 / L, y)) return false;"),
 ("const onuAcik = (H, a, b, c, d) => {", "const onuAcik = (H, a, b, c, d, y) => {"),
 ("if (!H.yurunur(a + (c - a) * i * .25 / L, b + (d - b) * i * .25 / L)) return false;", "if (!H.yurunur(a + (c - a) * i * .25 / L, b + (d - b) * i * .25 / L, y)) return false;"),
 ("!onuAcik(H, b.x, b.z, n[0], n[1])) break;", "!onuAcik(H, b.x, b.z, n[0], n[1], b.y)) break;"),
 ("if (yolIste(M, b, x, z)) { b.yhx = x;", "if (yolIste(M, b, x, z, y)) { b.yhx = x;"),
 ("function takilma(M, b, ux, uz, ic) { const H = M.H;", "function takilma(M, b, ux, uz, ic) { const H = M.H; if (M.t - (b.spT ?? -99) > 14) b.spN = 0; if (H.SP && (b.spN || 0) < 3 && H.SP.siperde(b.x, b.z, b.y)) { b.spN = (b.spN || 0) + 1; b.spT = M.t; const q = H.SY.kopruAlti(b.x, b.z, b.y); if (q) { b.yanX = q[0]; b.yanZ = q[1]; b.yanT = M.t + .8; b.kopA = [ux, uz, M.t + 2]; b.yol = null; return; } if (KT.atla(M, b, Math.atan2(ux, uz), 1.5)) return; } /* siperden kenara tırmanır; köprünün altındaysa önce yana çekilir */"),
 ("if (b.dn) { b.leg = 0;", "if (b.dn) { if (M.H.SP) { const g = M.H.zemin(b.x, b.z, b.y); b.atl = null; b.y = b.y > g ? Math.max(g, b.y - 9 * dt) : g; } /* inerken ya da tırmanırken bayılan havada kalmaz, yere iner */ b.leg = 0;"),
 ("b.takil += dt * 2; } else b.y = ny; return kal; }", "b.takil += dt * 2; } else b.y = H.SP && b.y - ny > .4 ? Math.max(ny, b.y - 7 * dt) : ny; /* sipere atlayan bir anda değil düşerek iner */ return kal; }"),
 ("let dx = hx - b.x, dz = hz - b.z; if (b.yanT > M.t) {", "if (b.kopA && M.t > b.yanT) { const a = b.kopA; b.kopA = null; if (M.t < a[2] && H.SP.siperde(b.x, b.z, b.y) && KT.atla(M, b, Math.atan2(a[0], a[1]), 1.5)) return kal; } /* köprü altından çekildi: tırmanır */ let dx = hx - b.x, dz = hz - b.z; if (b.yanT > M.t) {"),
 ("if (H.evYakin) { if (Math.random() < .5) {", "if (H.SY && Math.random() < .34) { const m = H.SY.mevziYakin(b.x, b.z, b.yakin < 300 ? 110 : 70); if (m) return { x: m.x, z: m.z, y: m.y, yaw: m.yaw, tur: 'nobet', kos: Math.random() < .6 }; } /* ateş basamağı ya da kule: oradan gözler */\n  if (H.evYakin) { if (Math.random() < .5) {"),
 ("if (g) return { x: g[0], z: g[2], tur: 'yagma' }; }", "if (g) return { x: g[0], z: g[2], ...(H.SP ? { y: g[1] } : {}), tur: 'yagma' }; }"),
 ("y: b.yakin < 260 ? l.y : undefined, tur: 'silah'", "y: b.yakin < 260 || H.SP ? l.y : undefined, tur: 'silah'"))
yama(V + '/botkat51.js',
 ("const duser = (H, b, y) => b.y - y > .9", "const duser = (H, b, y) => !(H.SY && H.SY.inebilir(b)) && b.y - y > .9"),
 ("boxTopAt, collide }), bul2: null }; }", "boxTopAt, collide, siper: H.SP ? (p, bos) => H.SP.tirman(p, bos) : null }), bul2: null }; }"),
 ("if (!o || o.tip === 'tirman' || o.dus || o.h > 1.45) return null;", "if (!o || !o.sp && (o.tip === 'tirman' || o.dus || o.h > 1.45)) return null;"),
 ("  o.dur = o.tip === 'pencere' ? .95 : .82;", "  o.dur = o.sp ? .7 + o.h * .4 : o.tip === 'pencere' ? .95 : .82;"))
for f, n in (('mac.js', "gir(P, mod, doldur, hr = 'sehir')"), ('yonetici.js', "gir(P, mod, doldur, hr = 'sehir')")): yama(V + '/' + f, (n, n.replace('sehir', 'canakkale')))

if BUILD:
    yama(BUILD,
     ('cp "$S/arazi.js" /home/user/SonCephe_VPS/sunucu/buyuk/arazi.mjs; for h in sehir vadi; do', '''sed "s#'./siper52.js'#'./siper52.mjs'#" "$S/arazi.js" > /home/user/SonCephe_VPS/sunucu/buyuk/arazi.mjs; cp "$S/siper52.js" /home/user/SonCephe_VPS/sunucu/buyuk/siper52.mjs; for h in canakkale sehir vadi; do'''))

for p, t in D.items():
    open(p + '.yeni52', 'w', encoding='utf-8').write(t)
for p in D: os.replace(p + '.yeni52', p)
# yeni dosyalar
for f in ('siper52.js', 'siperag52.js'): shutil.copy(K + '/' + f, W + '/' + f)
if os.path.exists(os.path.dirname(K) + '/R/siperciz52.js') and '--sade' not in sys.argv: shutil.copy(os.path.dirname(K) + '/R/siperciz52.js', W + '/siperciz52.js')
elif '--sade' in sys.argv or not os.path.exists(W + '/siperciz52.js'): shutil.copy(K + '/siperciz52_sade.js', W + '/siperciz52.js')  # gerçek çizim gelene dek
SC = os.path.dirname(os.path.dirname(K))
def koy(ad, *aday):  # başka yardımcının dosyası: ilk bulunan alınır, hedefte varsa ona dokunulmaz
    if os.path.exists(W + '/' + ad) and '--ustune' not in sys.argv: return
    for a in aday:
        if os.path.exists(W + '/' + ad) and os.path.exists(SC + a) and os.path.samefile(SC + a, W + '/' + ad): return
        if os.path.exists(SC + a): os.makedirs(os.path.dirname(W + '/' + ad), exist_ok=True); shutil.copy(SC + a, W + '/' + ad); return
    print('EKSİK:', ad)
koy('zemin52.js', '/v53/zemin/kod/zemin52.js'); koy('gok52.js', '/web/site/gok52.js')
for f in ('z52_toprak', 'z52_okra', 'z52_kaya', 'z52_kirec', 'z52_dalga'): koy('img/zemin/' + f + '.webp', '/v53/zemin/cikti/' + f + '.webp')
for f in ('gok52_gun', 'gok52_aksam'): koy('img/gok/' + f + '.webp', '/web/site/img/gok/' + f + '.webp')
for f in ('canakkale.json', 'canakkale.bin'): shutil.copy(VERI + f, W + '/harita/' + f)
if '--model' in sys.argv:  # SiperKit, TankEnkaz, KayaKit → mj/<ad>.json (site biçimi) + boyut.js
    import base64, json
    assert not os.path.islink(W + '/mj'), 'mj klasörü bağlantı: asıl siteye yazılmasın'
    b = open(W + '/boyut.js', encoding='utf-8').read()
    for n in ('SiperKit', 'TankEnkaz', 'KayaKit'):
        j = json.dumps({'glb': base64.b64encode(open(SC + '/v53/O/cikti/' + n + '.glb', 'rb').read()).decode()}); y = W + '/mj/' + n + '.json'
        if os.path.islink(y): os.unlink(y)
        open(y, 'w').write(j)
        b = re.sub('"' + n + '":\\d+,', '', b).replace('BOYUT = {', 'BOYUT = {"%s":%d,' % (n, len(j)), 1)
    open(W + '/boyut.js', 'w', encoding='utf-8').write(b)
if os.path.exists(K + '/harita_canakkale.jpg'): shutil.copy(K + '/harita_canakkale.jpg', W + '/img/harita_canakkale.jpg')
shutil.copy(K + '/siperyol52.js', V + '/siperyol52.js'); shutil.copy(K + '/siper52.js', V + '/buyuk/siper52.mjs')
open(V + '/buyuk/arazi.mjs', 'w', encoding='utf-8').write(D[W + '/arazi.js'].replace("'./siper52.js'", "'./siper52.mjs'"))
open(V + '/bolge.mjs', 'w', encoding='utf-8').write(re.sub(r"(['\"])\./ganimet\.js\1", "'./ganimet.mjs'", D[W + '/bolge.js']))
open(V + '/tirman.mjs', 'w', encoding='utf-8').write(D[W + '/tirman.js'])
for f in ('canakkale.json', 'canakkale.bin'): shutil.copy(VERI + f, V + '/buyuk/' + f)
print('yamalandı:', len(D), 'dosya')
