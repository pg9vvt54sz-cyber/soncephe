p='game.js'; s=open(p,encoding='utf-8').read()
def rep(a,b,cnt=1):
    global s
    n=s.count(a); assert n==cnt,(n,a[:90]); s=s.replace(a,b)
# --- ayarlar
a=s.index('const prof = Object.assign('); b=s.index('const saveProf =')
s=s[:a]+'''const prof = Object.assign({ name: 'AG SOBHET', id: String(100000000 + Math.floor(Math.random() * 899999999)), level: 1, xp: 0, char: 'Erkek', weapon: 'M416',
  matches: 0, kills: 0, wins: 0, dmg: 0, best: 0, time: 0, history: [], qday: '', quests: {} }, store.get('profil', {}));
if (prof.name === 'Asker') prof.name = 'AG SOBHET';
// hassasiyet yüzdeleri (tasarımdaki varsayılanlar): [dürbün modu, ateş]
const SENS_DEF = { tpp: 120, fpp: 90, tppOmuz: 120, fppOmuz: 91, demir: [70, 70], kirmizi: [70, 70], x2: [65, 65], x3: [70, 70], x4: [72, 72], x6: [75, 75], x8: [75, 75] };
const GYRO_DEF = { tpp: 120, fpp: 120, demir: 100, kirmizi: 100, x2: 90, x3: 80, x4: 70, x6: 60, x8: 50 };
const SCOPES = { demir: ['Demir nişangâh', 1.2, 'DN'], kirmizi: ['Kırmızı nokta', 1.35, 'KN'], x2: ['2x dürbün', 2, '2x'], x3: ['3x dürbün', 3, '3x'], x4: ['4x dürbün', 4, '4x'], x6: ['6x dürbün', 6, '6x'], x8: ['8x dürbün', 8, '8x'] };
const GFX = [[0.6, 0], [0.8, 512], [1, 1024], [1.3, 1024], [1.6, 2048], [2, 2048]], GFX_N = ['Süper Akıcı', 'Akıcı', 'Dengeli', 'HD', 'HDR', 'Ultra HD'];
const FPS_O = [[20, 'Güç Tasarrufu'], [25, 'Orta'], [30, 'Yüksek'], [40, 'Aşırı Yüksek'], [60, 'Aşırı'], [90, '90 FPS'], [120, '120 FPS']];
const GPREF = { grafik: ['Daha İyi Grafikler', 4, 30], dengeli: ['Dengeli', 2, 40], kare: ['Daha İyi Kare Hızı', 1, 60], ozel: ['Özelleştir'] };
const STIL = { klasik: ['Klasik', 'none'], renkli: ['Renkli', 'saturate(1.35) contrast(1.05)'], gercekci: ['Gerçekçi', 'saturate(.88) contrast(1.12) brightness(.97)'], yumusak: ['Yumuşak', 'contrast(.9) brightness(1.06) saturate(.92)'], sinematik: ['Sinematik', 'contrast(1.15) saturate(.8) sepia(.18) brightness(.95)'] };
const GFX_DEF = { gpref: 'dengeli', gfxS: TOUCH ? 2 : 3, gfxL: 3, fpsS: TOUCH ? 40 : 60, fpsL: 30, fpsMode: 'akilli', stil: 'klasik', bright: 1.15, fov: 72, viewDist: 1, shadows: true, aa: !TOUCH };
const _st = store.get('ayarlar', {});
const settings = Object.assign({ vertMul: 1, invert: false, gyroMode: 'kapali', gyroInvX: false, gyroInvY: false, gtab: 'savas', ...GFX_DEF,
  hideHelmet: false, autoPick: true, autoHelmet: true, vibrate: true, aimMode: 'dokun', startCam: 'tpp', rotMap: true,
  btnScale: 1, btnAlpha: 0.85, joySize: 1, vol: 0.8, sfxVol: 1, ambVol: 0.8, diff: 1, hud: { cur: 0, L: [null, null, null] } }, _st);
settings.sx = Object.assign(JSON.parse(JSON.stringify(SENS_DEF)), _st.sx || {});
settings.gx = Object.assign({}, GYRO_DEF, _st.gx || {});
for (const k of ['sens', 'aimSens', 'fireSens', 'scope2', 'scope4', 'gyroSens', 'gyroAimSens', 'quality', 'autoGfx', 'fps']) delete settings[k];
let gfxCtx = 'lobi'; // grafik ayarı bağlamı: 'lobi' | 'savas'
'''+s[b:]
rep("const renderer = new THREE.WebGLRenderer({ canvas, antialias: settings.aa, powerPreference: 'high-performance' });",
    "const renderer = new THREE.WebGLRenderer({ canvas, antialias: settings.aa, alpha: true, powerPreference: 'high-performance' });\nrenderer.setClearColor(0x000000, 0);")
a=s.index('function applyQuality() {'); b=s.index('\n}\n',a)+3
s=s[:a]+'''function applyQuality() {
  const lv = clamp(gfxCtx === 'lobi' ? settings.gfxL : settings.gfxS, 0, 5), [pr, sh] = GFX[lv];
  renderer.setPixelRatio(Math.min(devicePixelRatio, pr));
  renderer.shadowMap.enabled = sh > 0 && settings.shadows;
  if (sun) { sun.castShadow = sh > 0 && settings.shadows && gfxCtx === 'savas'; sun.shadow.mapSize.set(sh || 512, sh || 512); if (sun.shadow.map) { sun.shadow.map.dispose(); sun.shadow.map = null; } }
  const f = STIL[settings.stil]?.[1] || 'none'; canvas.style.filter = f === 'none' ? '' : f; const la = document.getElementById('lobiArka'); if (la) la.style.filter = canvas.style.filter;
  resize();
}
'''+s[b:]
rep("function resize() { const w = innerWidth, h = innerHeight; renderer.setSize(w, h, false); camera.aspect = w / h; camera.updateProjectionMatrix(); }",
    "function resize() { const w = innerWidth, h = innerHeight; renderer.setSize(w, h, false); camera.aspect = w / h; camera.updateProjectionMatrix(); if (gfxCtx === 'lobi' && lobby) lobbyCam(); }")
rep("const LOBBY_SET = ['Erkek', 'Askim', 'Kopek', 'M416', 'Kask', 'Harabe_Apt_1', 'Harabe_Apt_2', 'Ucak_Enkaz_1', 'Tank_Enkaz_1', 'PatlamisAraba'];",
    "const LOBBY_SET = ['Erkek', 'Askim', 'Kopek', 'M416', 'Kask'];")
rep("const GAME_SET = ['Tererist',","const GAME_SET = ['Harabe_Apt_1', 'Harabe_Apt_2', 'Ucak_Enkaz_1', 'Tank_Enkaz_1', 'PatlamisAraba', 'Tererist',")
open(p,'w',encoding='utf-8').write(s); print('ok1')
