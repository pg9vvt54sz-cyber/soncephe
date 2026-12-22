# v18: yeni şehir (sehir.js), kitler, fotoğraf dokuları. game_v17.js -> site/game.js
import re
s = open('game_v17.js', encoding='utf-8').read()
def R(a, b, n=1):
    global s
    assert s.count(a) == n, (s.count(a), a[:80]); s = s.replace(a, b)
def ARA(a, b, yeni):  # a ile b arasını (a dahil, b hariç) değiştirir
    global s
    i = s.index(a); j = s.index(b, i); assert s.count(a) == 1, a[:60]; s = s[:i] + yeni + s[j:]

R("import * as KV from './kavrama.js';", "import * as KV from './kavrama.js';\nimport * as SEHIR from './sehir.js';\nimport { KITLER } from './kitveri.js';\nimport { dokuYukle } from './doku.js';")
R("  'ZirhliArac', 'AskeriKamyon', 'NakliyeUcagi', 'Helikopter'];", "  'ZirhliArac', 'AskeriKamyon', 'NakliyeUcagi', 'Helikopter', 'Helikopter_Enkaz_1', 'Kum_Torbasi_Siper_1', 'Ucak_Parca_1', 'Uzak', ...KITLER.map(k => 'Kit_' + k)];")
R("ZirhliArac: ['m', 6.2], AskeriKamyon: ['m', 7], NakliyeUcagi: ['m', 36], Helikopter: ['m', 16]", "ZirhliArac: ['m', 6.2], AskeriKamyon: ['m', 7], NakliyeUcagi: ['m', 36], Helikopter: ['m', 16], Helikopter_Enkaz_1: ['m', 17], Kum_Torbasi_Siper_1: ['m', 4.2], Ucak_Parca_1: ['m', 13]")
# yollar artık şehir planından
R("const roadsX = [-400, -300, -200, -100, 0, 100, 200, 300, 400], roadsZ = [-400, -300, -200, -100, 0, 100, 200, 300, 400], NR = roadsX.length;", "const roadsX = SEHIR.ANA_X, roadsZ = SEHIR.ANA_Z, NR = roadsX.length;")
# dünya kurulumu
ARA("  const groundT = canvasTex(512, 512,", "  lampLights = [0, 1, 2, 3].map(",
"""  // sınır duvarı
  for (const [x, z, w, d] of [[0, -HALF - 2, WORLD + 8, 4], [0, HALF + 2, WORLD + 8, 4], [-HALF - 2, 0, 4, WORLD], [HALF + 2, 0, 4, WORLD]]) addBlock(x, z, w, 6, d, 0x3b3a37);
  // şehir: plan, bölgeler, modeller, çarpışma (ayrıntısı sehir.js)
  const MOB = [];
  const ozet = SEHIR.kur({ grup: worldGroup, ASSETS, normalized, footprint, pushBox, pushFloor, lamps, HALF, WORLD, TOUCH, mobilya: MOB,
    addHouse: (x, z, o) => addHouse(x, z, { ...o, mobilya: MOB }), evleriBitir: () => { window.__evCagri = flushHouses(); } });
  if (location.hash === '#test') window.__sehir = ozet;
""")
R("""function addHouse(x, z) {
  HMAT ??= makeMaterials(); const r = Math.random(), style = r < 0.5 ? 'ev' : r < 0.8 ? 'apartman' : 'dukkan';
  const floors = style === 'apartman' ? 2 + (Math.random() < 0.5 ? 1 : 0) : style === 'ev' ? 1 + (Math.random() < 0.55 ? 1 : 0) : 1;
  const w = Math.round(rand(9, 15)), d = Math.round(rand(9, 13)), yaw = (Math.random() * 4 | 0) * Math.PI / 2;
  let H; try { H = buildHouse({ x, z, yaw, w, d, floors, style, seed: hSeed++, damage: rand(0.15, 0.75), mats: HMAT }); } catch (e) { console.warn('ev', e); return false; }""",
"""function addHouse(x, z, o = {}) { // yer, yön ve tür şehir planından gelir (herkeste aynı şehir)
  HMAT ??= makeMaterials(); const style = o.style || 'ev', floors = o.floors || 1, w = o.w || 10, d = o.d || 10, yaw = o.yaw || 0;
  let H; try { H = buildHouse({ x, z, yaw, w, d, floors, style, seed: hSeed++, damage: o.damage ?? 0.4, mats: HMAT, mobilya: o.mobilya }); } catch (e) { console.warn('ev', e); return false; }""")
R("  for (const l of lamps) l.bulb.material.color.setHex(on && !l.broken ? 0xffc27a : 0x222222);", "  SEHIR.lambaRenk(on);")
R("  updateLamps(dt); for (const t of trees) t.rotation.z = Math.sin(match.t * 1.3 + t.userData.sway) * 0.04 * (match.rain ? 2.5 : 1);", "  updateLamps(dt); SEHIR.guncelle(dt, camera, match.t, 1 - darkness() * 0.8);")
# maç başlangıcı
R("  if (soundsLoading) await soundsLoading;\n  clearLobby();", "  if (soundsLoading) await soundsLoading;\n  await dokuYukle();\n  clearLobby();")
ARA("  for (const [n, x, z, y] of [['ZirhliArac', sx + 8, sz - 6, 0.3], ['ZirhliArac', -100 + 4, 60, 0],", "    const p = new V3(x, 0, z); let tries = 0;", "  for (const [n, x, z, y] of [['ZirhliArac', sx + 8, sz - 6, 0.3], ...SEHIR.ARAC_YER]) {\n")
# harita
ARA("  g.fillStyle = '#6b9350'; g.fillRect(0, 0, N, N); for (let i = 0; i < 2600; i++)", "  g.fillStyle = '#5a2a12'; for (const [a, b, c, d] of HOUSES)", "  SEHIR.haritaCiz(g, X, k, N);\n")
R("const big = boxes.filter(b => b.h > 3 && b.mat !== 'metal' && !b.ray && !b.hz), met = boxes.filter(b => b.mat === 'metal'), low = boxes.filter(b => b.h <= 3 && b.mat !== 'metal');", "const big = boxes.filter(b => b.h > 3 && b.mat !== 'metal' && !b.ray && !b.hz && !b.nm), met = boxes.filter(b => b.mat === 'metal' && !b.nm), low = boxes.filter(b => b.h <= 3 && b.mat !== 'metal' && !b.nm && !b.y0);")
R("  g.fillStyle = '#cfc8b6'; for (const b of low) g.fillRect(X(b.x0), X(b.z0), Math.max(1, (b.x1 - b.x0) * k), Math.max(1, (b.z1 - b.z0) * k));\n  mapCv = c; }", "  g.fillStyle = '#cfc8b6'; for (const b of low) g.fillRect(X(b.x0), X(b.z0), Math.max(1, (b.x1 - b.x0) * k), Math.max(1, (b.z1 - b.z0) * k));\n  SEHIR.haritaYazi(g, X, k);\n  mapCv = c; }")
# evler: 115 m'lik parçalar, iç/dış/uzak ayrımı; görünürlüğü şehir modülü yönetir
R("const key = Math.floor((x + HALF) / 230) * 100 + Math.floor((z + HALF) / 230); let ch = hParts.get(key); if (!ch) hParts.set(key, ch = new Map());",
  "const key = Math.floor((x + HALF) / 115) * 100 + Math.floor((z + HALF) / 115); let ch = hParts.get(key); if (!ch) hParts.set(key, ch = new Map());\n  H.group.updateMatrixWorld(true); if (H.uzak) { let u = hUzak.get(key); if (!u) hUzak.set(key, u = []); u.push(H.uzak.applyMatrix4(H.group.matrixWorld)); }")
R("let HMAT = null, hSeed = 1; const hParts = new Map();", "let HMAT = null, hSeed = 1; const hParts = new Map(), hUzak = new Map();")
ARA("function flushHouses() { let calls = 0;", "function instanced(name, list) {",
"""function flushHouses() { const out = [], dis = m => m === HMAT.ext || m === HMAT.conc || m === HMAT.metal;
  const mesh = (g, m, key, ek) => { const me = new THREE.Mesh(g, m); me.userData.ev = 1; me.receiveShadow = true; me.matrixAutoUpdate = false; out.push({ o: me, i: Math.floor(key / 100), j: key % 100, ...ek }); };
  for (const [key, ch] of hParts) for (const [m, list] of ch) { let geo = null; try { geo = list.length > 1 ? mergeGeometries(list, false) : list[0]; } catch {}
    if (geo) { mesh(geo, m, key, { ic: !dis(m) }); if (list.length > 1) for (const g of list) g.dispose(); } else for (const g of list) mesh(g, m, key, { ic: !dis(m) }); }
  for (const [key, list] of hUzak) { const g = list.length > 1 ? mergeGeometries(list, false) : list[0]; mesh(g, HMAT.ext, key, { uz: true }); if (list.length > 1) for (const q of list) q.dispose(); }
  hParts.clear(); hUzak.clear(); return out; }
""")
R("evleriBitir: () => { window.__evCagri = flushHouses(); } });", "evleriBitir: () => { const e = flushHouses(); window.__evCagri = e.length; return e; } });")
R("groundAt, HOUSES, get houseObjs()", "groundAt, HOUSES, SEHIR, blocked, wg: worldGroup, get houseObjs()")
# ganimet: uzaktakiler çizilmez (çağrı sayısının çoğu buradan geliyordu)
R("for (const l of loot) { const w = l.kind.startsWith('w_'); if (!w) l.m.rotation.y += dt;", "const lg2 = (TOUCH ? 55 : 75) ** 2; for (const l of loot) { const w = l.kind.startsWith('w_'), ldx = l.m.position.x - player.pos.x, ldz = l.m.position.z - player.pos.z, lg = ldx * ldx + ldz * ldz < lg2; if (l.m.visible !== lg) { l.m.visible = lg; if (l.m.userData.halka) l.m.userData.halka.visible = lg; } if (!w) l.m.rotation.y += dt;")
# addHouse kapı önü noktasını döndürür (şehir modülü orayı boş bırakır)
R("a.push(g); });\n  return true; }", "a.push(g); });\n  return H.nav?.out ? [H.nav.out[0], H.nav.out[1]] : []; }")
# uyarlamalı kalite (kalite.js): kare hızı düşerse çözünürlük ve gölge sıklığı kendiliğinden kısılır
R("import * as SEHIR from './sehir.js';", "import * as SEHIR from './sehir.js';\nimport { Kalite } from './kalite.js';")
R("  renderer.setPixelRatio(Math.min(devicePixelRatio, pr));", "  renderer.setPixelRatio(Math.min(devicePixelRatio, pr) * (gfxCtx === 'savas' ? kaliteB.olcek : 1)); golgeSay = 0;")
R("function applyQuality() {", "let kaliteB = { olcek: 1, golge: 1 }, golgeSay = 0;\nconst kalite = new Kalite(b => { kaliteB = b; const [pr] = GFX[clamp(settings.gfxS, 0, 5)]; if (gfxCtx === 'savas') renderer.setPixelRatio(Math.min(devicePixelRatio, pr) * b.olcek); });\nrenderer.shadowMap.autoUpdate = false;\nfunction applyQuality() {")
R("now - lastFrame < 1000 / cap - 2) return; lastFrame = now;", "now - lastFrame < 1000 / cap - 2) return; const hamDt = (now - lastFrame) / 1000; lastFrame = now; if (state === 'game' && !editing) kalite.kare(hamDt, Math.min(cap, displayHz));\n  if (gfxCtx !== 'savas' || golgeSay++ % kaliteB.golge === 0) renderer.shadowMap.needsUpdate = true;")
R("groundAt, HOUSES, SEHIR,", "groundAt, HOUSES, SEHIR, kalite, renderer,")
# lisans metni ve yükleme çubuğu toplamı
R("Animasyonlar: Quaternius (CC0) ve CMU Mocap. Ayrıntı: LISANSLAR.md", "Animasyonlar: Quaternius (CC0) ve CMU Mocap. Harita: Poly Haven modelleri ve dokuları (CC0), OpenGameArt: Fleurman, Yughues (Nobiax), rubberduck, Mixazzz (CC0). Ayrıntı: LISANSLAR.md")
import re as _re, os as _os
_ad = _re.findall(r"'([A-Za-z0-9_]+)'", _re.search(r"const GAME_SET = \[(.*?)\];", s, _re.S).group(1)) + ['Kit_' + x for x in _re.findall(r'"(\w+)"', _re.search(r"KITLER = \[(.*?)\]", open('site/kitveri.js', encoding='utf-8').read()).group(1))]
_top = sum(_os.path.getsize('site/mj/' + n + '.json') for n in _ad if _os.path.exists('site/mj/' + n + '.json'))
R("const total = 28e6;", "const total = %d;" % _top); print('oyun seti', len(_ad), 'dosya', round(_top / 1e6, 1), 'MB')
open('site/game.js', 'w', encoding='utf-8').write(s); print('tamam', len(s))
