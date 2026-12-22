// SON CEPHE – tarayıcı sürümü (three.js). Unity projesindeki modeller, animasyonlar ve seslerle.
import * as THREE from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import * as SkeletonUtils from 'three/addons/utils/SkeletonUtils.js';
import { RoomEnvironment } from 'three/addons/environments/RoomEnvironment.js';
import { mergeGeometries } from 'three/addons/utils/BufferGeometryUtils.js';
import { buildHouse, makeMaterials } from './evler.js';

const $ = id => document.getElementById(id);
const TOUCH = matchMedia('(pointer:coarse)').matches || 'ontouchstart' in window;
if (TOUCH) document.body.classList.add('touch');
const rand = (a, b) => a + Math.random() * (b - a);
const clamp = (v, a, b) => Math.max(a, Math.min(b, v));
const V3 = THREE.Vector3;

// ------------------------------------------------------------------ profil (cihazda saklanır)
const store = {
  get(k, d) { try { const v = localStorage.getItem('sc_' + k); return v ? JSON.parse(v) : d; } catch { return d; } },
  set(k, v) { try { localStorage.setItem('sc_' + k, JSON.stringify(v)); } catch {} }
};
const prof = Object.assign({ name: 'AG SOBHET', id: String(100000000 + Math.floor(Math.random() * 899999999)), level: 1, xp: 0, char: 'Erkek', weapon: 'M416',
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
  hideHelmet: false, aimAssist: true, autoPick: true, autoHelmet: true, vibrate: true, aimMode: 'dokun', startCam: 'tpp', rotMap: true,
  btnScale: 1, btnAlpha: 0.85, joySize: 1, vol: 0.8, sfxVol: 1, ambVol: 0.8, diff: 1, hud: { cur: 0, L: [null, null, null] } }, _st);
settings.sx = Object.assign(JSON.parse(JSON.stringify(SENS_DEF)), _st.sx || {});
settings.gx = Object.assign({}, GYRO_DEF, _st.gx || {});
for (const k of ['sens', 'aimSens', 'fireSens', 'scope2', 'scope4', 'gyroSens', 'gyroAimSens', 'quality', 'autoGfx', 'fps']) delete settings[k];
if ((settings.v || 0) < 11) { settings.v = 11; settings.startCam = 'fpp'; }
// grafik ayarları kaldırıldı: her zaman en yüksek kalite (keskin çözünürlük, gölgeler, kenar yumuşatma)
Object.assign(settings, { gpref: 'ozel', gfxS: 5, gfxL: 5, shadows: true, aa: true, fpsS: 60, fpsL: 60, fpsMode: 'manuel', viewDist: 1.25, stil: 'klasik', bright: 1.15 });
var editing = false, lobby = null;
let gfxCtx = 'lobi'; // grafik ayarı bağlamı: 'lobi' | 'savas'
let psT = null;
const saveProf = () => { prof.sv = Date.now(); store.set('profil', prof); if (window.SC_ACCT && window.SC_NET) { clearTimeout(psT); psT = setTimeout(() => window.SC_NET.psave(JSON.parse(JSON.stringify(prof))).catch(() => {}), 1500); } }, saveSet = () => store.set('ayarlar', settings);
// sunucudaki hesap profili daha yeniyse onu kullan (uygulama silinip yeniden kurulduğunda ilerleme geri gelir)
function onAcct(a) { if (!a) return; if (a.prof && typeof a.prof === 'object' && (a.prof.sv || 0) > (prof.sv || 0)) { Object.assign(prof, a.prof); store.set('profil', prof); try { refreshProfile(); } catch {} } else saveProf(); }
addEventListener('sc-acct', e => onAcct(e.detail)); if (window.SC_ACCT) setTimeout(() => onAcct(window.SC_ACCT), 0);
const xpFor = l => 400 + (l - 1) * 150;
function addXp(n) { prof.xp += n; while (prof.xp >= xpFor(prof.level) && prof.level < 100) { prof.xp -= xpFor(prof.level); prof.level++; } }
const QUESTS = [{ id: 'kill', t: '5 düşmanı etkisiz hale getir', n: 5, r: 150 }, { id: 'zombi', t: '3 zombi öldür', n: 3, r: 120 },
  { id: 'mac', t: '2 maç oyna', n: 2, r: 100 }, { id: 'hayat', t: 'Toplam 8 dakika hayatta kal', n: 480, r: 120 }, { id: 'arac', t: 'Bir araç kullan', n: 1, r: 80 }];
function ensureQuests() { const d = new Date(), day = d.getFullYear() + '-' + (d.getMonth() + 1) + '-' + d.getDate(); if (prof.qday !== day) { prof.qday = day; prof.quests = {}; } for (const q of QUESTS) prof.quests[q.id] ??= { p: 0, c: false }; }
function quest(id, n) { ensureQuests(); const q = prof.quests[id]; if (q && !q.c) q.p += n; }
ensureQuests();
window.claude?.hot?.snapshot?.(() => ({ prof, settings }));

// ------------------------------------------------------------------ çizim
const canvas = $('c');
const renderer = new THREE.WebGLRenderer({ canvas, antialias: settings.aa, alpha: true, powerPreference: 'high-performance' });
renderer.setClearColor(0x000000, 0);
renderer.outputColorSpace = THREE.SRGBColorSpace;
renderer.toneMapping = THREE.ACESFilmicToneMapping;
renderer.toneMappingExposure = 1.05;
renderer.shadowMap.enabled = true;
renderer.shadowMap.type = THREE.PCFSoftShadowMap;
function applyQuality() {
  const lv = clamp(gfxCtx === 'lobi' ? settings.gfxL : settings.gfxS, 0, 5), [pr, sh] = GFX[lv];
  renderer.setPixelRatio(Math.min(devicePixelRatio, pr));
  renderer.shadowMap.enabled = sh > 0 && settings.shadows;
  if (sun) { sun.castShadow = sh > 0 && settings.shadows && gfxCtx === 'savas'; sun.shadow.mapSize.set(sh || 512, sh || 512); if (sun.shadow.map) { sun.shadow.map.dispose(); sun.shadow.map = null; } }
  const f = typeof nvgOn !== 'undefined' && nvgOn ? 'grayscale(1) sepia(1) hue-rotate(62deg) saturate(4.2) brightness(1.12) contrast(1.28)' : STIL[settings.stil]?.[1] || 'none'; canvas.style.filter = f === 'none' ? '' : f; const la = document.getElementById('lobiArka'); if (la) la.style.filter = canvas.style.filter;
  resize();
}
const scene = new THREE.Scene();
const camera = new THREE.PerspectiveCamera(70, 1, 0.1, 700);
function resize() { const w = innerWidth, h = innerHeight; renderer.setSize(w, h, false); camera.aspect = w / h; camera.updateProjectionMatrix(); if (typeof vmCam !== 'undefined') { vmCam.aspect = w / h; vmCam.updateProjectionMatrix(); } if (gfxCtx === 'lobi' && lobby) lobbyCam(); }
addEventListener('resize', resize);

// gökyüzü: güneş yüksekliğine göre renk değiştiren küre
const skyU = { top: { value: new THREE.Color() }, mid: { value: new THREE.Color() }, bot: { value: new THREE.Color() }, sunDir: { value: new V3(0, 1, 0) }, sunCol: { value: new THREE.Color() }, stars: { value: 0 } };
const sky = new THREE.Mesh(new THREE.SphereGeometry(600, 32, 16), new THREE.ShaderMaterial({
  side: THREE.BackSide, depthWrite: false, fog: false, uniforms: skyU,
  vertexShader: 'varying vec3 vp;void main(){vp=normalize(position);gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);gl_Position.z=gl_Position.w;}',
  fragmentShader: `uniform vec3 top,mid,bot,sunDir,sunCol;uniform float stars;varying vec3 vp;
  float h(vec3 p){return fract(sin(dot(p,vec3(12.9898,78.233,45.164)))*43758.5453);}
  void main(){float y=vp.y;vec3 c=y>0.?mix(mid,top,pow(clamp(y,0.,1.),.6)):mix(mid,bot,clamp(-y*4.,0.,1.));
  float s=max(dot(vp,sunDir),0.);c+=sunCol*(pow(s,600.)*4.+pow(s,8.)*.35);
  vec3 q=floor(vp*260.);float st=step(.9975,h(q))*stars*clamp(y*3.,0.,1.);c+=vec3(st);
  gl_FragColor=vec4(c,1.);}`
}));
sky.renderOrder = -1; sky.frustumCulled = false;
scene.add(sky);
scene.fog = new THREE.Fog(0x8a6a50, 60, 330);
const pmrem = new THREE.PMREMGenerator(renderer); scene.environment = pmrem.fromScene(new RoomEnvironment(), 0.04).texture;
const hemi = new THREE.HemisphereLight(0xffd9b0, 0x3a3128, 0.8); scene.add(hemi);
var sun = new THREE.DirectionalLight(0xffc58a, 2.2);
sun.castShadow = true;
Object.assign(sun.shadow.camera, { left: -45, right: 45, top: 45, bottom: -45, near: 1, far: 260 });
sun.shadow.bias = -0.0006; sun.shadow.normalBias = 0.04;
scene.add(sun, sun.target);
applyQuality();

// ------------------------------------------------------------------ yükleme
const loader = new GLTFLoader();
const ASSETS = {}, PEND = {};
const LOBBY_SET = ['Erkek', 'AnimEk', 'AnimTabanca', 'Askim', 'Kopek', 'M416', 'Kask'];
const GAME_SET = ['Harabe_Apt_1', 'Harabe_Apt_2', 'Ucak_Enkaz_1', 'Tank_Enkaz_1', 'PatlamisAraba', 'Tererist', 'Zombi', 'AKM', 'M1911', 'Harabe_Apt_3', 'Harabe_Ev_1', 'Tugla_Bina_1', 'Depo_Tripo_1', 'Su_Kulesi_1', 'Kamyon_Enkaz_1', 'Otobus_Enkaz_1',
  'ZirhliArac', 'AskeriKamyon', 'NakliyeUcagi', 'Helikopter'];
const SIZE = { // metre: [ölçüt, değer]  (Tripo/araç ölçüleri Unity projesinden)
  Erkek: ['h', 1.8], Askim: ['h', 1.7], Tererist: ['h', 1.8], Zombi: ['h', 1.8], Kopek: ['h', 0.85], Kask: ['m', 0.3], M416: ['m', 0.92], AKM: ['m', 0.88], M1911: ['m', 0.239],
  Harabe_Apt_1: ['m', 30.85], Harabe_Apt_2: ['m', 26.95], Harabe_Apt_3: ['m', 19.5], Harabe_Ev_1: ['m', 10.06], Tugla_Bina_1: ['m', 20], Depo_Tripo_1: ['m', 30],
  Su_Kulesi_1: ['h', 18], Kamyon_Enkaz_1: ['m', 8], Otobus_Enkaz_1: ['m', 11], Tank_Enkaz_1: ['m', 9.5], Ucak_Enkaz_1: ['m', 34], PatlamisAraba: ['m', 4.6],
  ZirhliArac: ['m', 6.2], AskeriKamyon: ['m', 7], NakliyeUcagi: ['m', 36], Helikopter: ['m', 16]
};
const SOUNDS = ['ates_m416', 'ates_akm', 'ates_tabanca', 'sarjor_degistir', 'bos_tetik', 'patlama', 'bomba_sekme', 'helikopter_motor', 'ucak_motor', 'zirhli_motor', 'kamyon_motor', 'carpma',
  'zombi_1', 'zombi_2', 'zombi_3', 'zombi_saldiri', 'kopek_havla_1', 'kopek_havla_2', 'adim_1', 'adim_2', 'carpma_beton', 'carpma_metal', 'carpma_et', 'mermi_vizilti',
  'ruzgar', 'yagmur', 'uzak_savas', 'fuze_islik', 'uyari', 'esya_al', 'iyiles', 'parasut_ac', 'bicak'];
async function fetchBuf(url, onBytes) {
  const r = await fetch(url); if (!r.ok) throw new Error(url + ' ' + r.status);
  const rd = r.body?.getReader?.(); if (!rd) { const b = await r.arrayBuffer(); onBytes(b.byteLength); return b; }
  const parts = []; let n = 0;
  for (;;) { const { done, value } = await rd.read(); if (done) break; parts.push(value); n += value.length; onBytes(value.length); }
  const out = new Uint8Array(n); let o = 0; for (const p of parts) { out.set(p, o); o += p.length; } return out.buffer;
}
async function loadSet(names, label, onP) {
  let got = 0;
  const tick = b => { got += b; onP(got); };
  await Promise.all(names.map(n => ASSETS[n] ? null : (PEND[n] ??= (async () => {
    const txt = new TextDecoder().decode(await fetchBuf('mj/' + n + '.json', tick));
    const b64 = JSON.parse(txt).glb, bin = atob(b64), u8 = new Uint8Array(bin.length); for (let i = 0; i < bin.length; i++) u8[i] = bin.charCodeAt(i);
    const buf = u8.buffer;
    ASSETS[n] = await new Promise((res, rej) => loader.parse(buf, '', res, rej));
  })())));
}
function normalized(name, opts = {}) {
  const g = ASSETS[name]; const skinned = !!g.animations?.length || ['Askim', 'Tererist', 'Erkek', 'Zombi', 'Kopek'].includes(name);
  const src = skinned ? SkeletonUtils.clone(g.scene) : g.scene.clone();
  const holder = new THREE.Group(); holder.add(src);
  src.updateMatrixWorld(true);
  const box = new THREE.Box3().setFromObject(src), sz = box.getSize(new V3());
  const [m, v] = SIZE[name] || ['m', 1];
  const s = v / (m === 'h' ? sz.y : Math.max(sz.x, sz.y, sz.z));
  src.scale.multiplyScalar(s);
  src.updateMatrixWorld(true);
  const b2 = new THREE.Box3().setFromObject(src), c = b2.getCenter(new V3());
  src.position.x -= c.x; src.position.z -= c.z; src.position.y -= b2.min.y;
  holder.userData.size = b2.getSize(new V3());
  src.traverse(o => { if (o.isMesh) { o.castShadow = opts.shadow !== false; o.receiveShadow = true; if (o.material) { o.material.envMapIntensity = 0.6; if (o.material.metalness > 0.6) o.material.metalness = 0.4; } if (o.isSkinnedMesh) o.frustumCulled = false; } });
  return holder;
}

// ------------------------------------------------------------------ ses (Web Audio, 3B konumlu)
let AC = null, master = null; const BUF = {}; let soundsLoading = null;
function initAudio() {
  if (AC) { if (AC.state === 'suspended') AC.resume(); return; }
  try { AC = new (window.AudioContext || window.webkitAudioContext)(); } catch { return; }
  master = AC.createGain(); master.gain.value = settings.vol; master.connect(AC.destination);
  soundsLoading = Promise.all(SOUNDS.map(async n => { try { const b = await (await fetch('s/' + n + '.mp3')).arrayBuffer(); BUF[n] = await AC.decodeAudioData(b); } catch {} }));
}
function play(name, pos, vol = 1, rate = 1, maxD = 120) {
  if (!AC || !BUF[name]) return null;
  const s = AC.createBufferSource(); s.buffer = BUF[name]; s.playbackRate.value = rate;
  const g = AC.createGain(); g.gain.value = vol * settings.sfxVol; s.connect(g);
  if (pos) { const p = AC.createPanner(); p.panningModel = 'HRTF'; p.distanceModel = 'inverse'; p.refDistance = 4; p.maxDistance = maxD; p.rolloffFactor = 1.1;
    p.positionX.value = pos.x; p.positionY.value = pos.y; p.positionZ.value = pos.z; g.connect(p); p.connect(master); } else g.connect(master);
  s.start(); return { s, g };
}
function loop(name, vol) {
  if (!AC || !BUF[name]) return null;
  const s = AC.createBufferSource(); s.buffer = BUF[name]; s.loop = true; const g = AC.createGain(); g.gain.value = vol; s.connect(g);
  const p = AC.createPanner(); p.panningModel = 'equalpower'; p.refDistance = 8; p.rolloffFactor = 0.9; g.connect(p); p.connect(master); s.start();
  return { s, g, p, amb: false, set(pos, v, r) { if (pos) { p.positionX.value = pos.x; p.positionY.value = pos.y; p.positionZ.value = pos.z; } if (v != null) g.gain.value = v * (this.amb ? settings.ambVol : settings.sfxVol); if (r) s.playbackRate.value = r; }, stop() { try { s.stop(); } catch {} } };
}
function updateListener() {
  if (!AC) return; const l = AC.listener, p = camera.position, f = new V3(0, 0, -1).applyQuaternion(camera.quaternion);
  if (l.positionX) { l.positionX.value = p.x; l.positionY.value = p.y; l.positionZ.value = p.z; l.forwardX.value = f.x; l.forwardY.value = f.y; l.forwardZ.value = f.z; l.upX.value = 0; l.upY.value = 1; l.upZ.value = 0; }
  else { l.setPosition(p.x, p.y, p.z); l.setOrientation(f.x, f.y, f.z, 0, 1, 0); }
}

// ------------------------------------------------------------------ karakter (animasyonlu)
let CLIPS = {};
const HELMET_OFF = new V3(0, -0.07, 0.015); const HELMET = { yaw: Math.PI / 2, scale: 1.25 };
const LOCO = ['Run_F', 'Walk_F', 'Crouch_Walk_F', 'Prone_Crawl_F'], UPPER = /Spine|Chest|Neck|Head|Shoulder|Arm|Hand|Thumb|Index|Middle|Ring|Little|Pinky/;
function prepClips(name) { const A = ASSETS[name]; if (!A || A._prep) return; A._prep = true; const by = {}; for (const c of A.animations) by[c.name] = c;
  for (const n of LOCO) { const c = by[n]; const t = c?.tracks.find(t => t.name === 'Hips.position'); if (!t) continue; const v = t.values; c.userData = { natZ: Math.abs(v[v.length - 1] - v[2]) / c.duration }; for (let i = 0; i < v.length; i += 3) { v[i] = v[0]; v[i + 2] = v[2]; } }
  const run = by.Run_F, sp = by.Rifle_Sprint; if (run && sp) { const tr = run.tracks.filter(t => !UPPER.test(t.name)).map(t => t.clone()); for (const t of sp.tracks) if (UPPER.test(t.name)) tr.push(t.clone()); const nc = new THREE.AnimationClip('Rifle_Sprint', run.duration, tr); nc.userData = { natZ: run.userData?.natZ }; A.animations[A.animations.indexOf(sp)] = nc; } }
// Ortak animasyon kütüphanesi (mj/AnimEk): Quaternius CC0 + CMU mocap klipleri, Erkek iskeletine aktarılmış (Tools/Animasyon).
// Askım, Terörist ve rehineler aynı klipleri kullanır. Değerler: ayağın kaymadığı doğal hız (iskelet birimi / sn).
const LIB_SPEED = { Walk_F: 0.5112, Walk_B: 0.813, Walk_L: 0.4148, Walk_R: 0.7582, Run_F: 3.1308, Sprint_F: 4.5205, Crouch_Walk_F: 0.3722, Crouch_Walk_B: 0.2949, Crouch_Walk_L: 0.5188, Crouch_Walk_R: 0.688, Downed_Crawl: 0.0543, Walk_Wounded: 0.281, Swim_F: 1.1057 };
// aynı adlı eski (prosedürel) kliplerin yerine geçenler; Death_Forward eski kalır (kütüphanedeki dalış)
const LIB_OVERRIDE = new Set(['Idle', 'Walk_F', 'Run_F', 'Crouch_Idle', 'Crouch_Walk_F', 'Jump_Air', 'Vehicle_Driver', 'Grenade_Throw']);
// CMU çömelme yan/geri kayıtları yeterince çömelik değil (kalça 0,42-0,46; doğrusu 0,28): karakter ayağa kalkmış görünür, kullanılmaz
const LIB_SKIP = new Set(['Crouch_Walk_B', 'Crouch_Walk_L', 'Crouch_Walk_R']);
let LIBC = null;
function libClips() { if (LIBC) return LIBC; const A = ASSETS.AnimEk; if (!A) return null; LIBC = {};
  for (const c of [...A.animations, ...(ASSETS.AnimTabanca?.animations || [])]) { if (LIB_SKIP.has(c.name)) continue; c.tracks = c.tracks.filter(t => !t.name.startsWith('neutral_bone') && !t.name.endsWith('.scale') && (!t.name.endsWith('.position') || t.name.startsWith('Hips.'))); c.userData = { lib: 1, natZ: LIB_SPEED[c.name] || 0 }; LIBC[c.name] = c; }
  return LIBC; }
function clipsFrom(name) { prepClips(name); const o = {}; for (const c of ASSETS[name].animations) { c.tracks = c.tracks.filter(t => !t.name.startsWith('neutral_bone')); o[c.name] = c; }
  const L = name === 'Erkek' && libClips(); if (L) { for (const n in L) if (!o[n] || LIB_OVERRIDE.has(n)) o[n] = L[n]; if (L.Sprint_F) o.Rifle_Sprint = L.Sprint_F; }
  return o; }
// yön kliplerinden biri: hareket açısına (0 ileri, + sağ) göre F/B/L/R ve kalan açı (bacak yönü)
function dirClip(clips, base, a, fwdOnly) { const F = base + '_F'; if (!clips[base + '_L']) return [F, a];
  // koşarken yanlara gövde dönerek koşulur (PUBG gibi), geri geri yürüme klibiyle
  const fw = fwdOnly ? 1.62 : 0.8; if (Math.abs(a) <= fw) return [F, a]; if ((fwdOnly || Math.abs(a) >= 2.35) && clips[base + '_B']) return [base + '_B', a > 0 ? a - Math.PI : a + Math.PI];
  return a > 0 ? [base + '_R', a - Math.PI / 2] : [base + '_L', a + Math.PI / 2]; }
const RIMK = { value: 0 };
function rimify(name) { const A = ASSETS[name]; if (!A || A._rim) return; A._rim = true; const col = name === 'Tererist' ? 0xff5a36 : name === 'Zombi' ? 0x9cff6a : 0xfff1dc, st = name === 'Tererist' ? 0.7 : name === 'Zombi' ? 0.45 : 0.32;
  A.scene.traverse(o => { if (!o.isMesh) return; for (const m of Array.isArray(o.material) ? o.material : [o.material]) { if (!m || m._rim) continue; m._rim = 1;
    m.onBeforeCompile = sh => { sh.uniforms.rimC = { value: new THREE.Color(col) }; sh.uniforms.rimK = RIMK; sh.fragmentShader = 'uniform vec3 rimC; uniform float rimK;\n' + sh.fragmentShader.replace('#include <emissivemap_fragment>', `#include <emissivemap_fragment>
      { float rr = 1.0 - clamp(dot(normal, normalize(vViewPosition)), 0.0, 1.0); totalEmissiveRadiance += rimC * (rimK * ${st.toFixed(2)}) * pow(rr, 2.2); }`); };
    m.customProgramCacheKey = () => 'rim' + name; m.needsUpdate = true; } }); }
class Rig {
  constructor(name, clipSet) {
    rimify(name); this.root = normalized(name); this.model = this.root.children[0];
    this.mixer = new THREE.AnimationMixer(this.model); this.clips = clipSet; this.actions = {}; this.cur = null;
    this.bones = {}; this.model.traverse(o => { if (o.isBone) this.bones[o.name] = o; });
    this.legYaw = 0; this.carry = 'nisan'; this.holstered = false;
  }
  natSpeed(n) { const c = this.clips[n]; if (!c?.userData?.natZ) return 0; if (!this.hs) { this.root.updateMatrixWorld(true); this.hs = this.bones.Hips?.parent ? this.bones.Hips.parent.getWorldScale(new V3()).z : 1; } return c.userData.natZ * this.hs; }
  act(n) { if (!this.clips[n]) return null; return this.actions[n] ??= this.mixer.clipAction(this.clips[n]); }
  play(n, fade = 0.2, speed = 1, once = false) {
    const a = this.act(n); if (!a) return; a.timeScale = speed;
    if (this.cur === a) return;
    a.reset(); a.setLoop(once ? THREE.LoopOnce : THREE.LoopRepeat, Infinity); a.clampWhenFinished = once; a.enabled = true; a.setEffectiveWeight(1);
    if (this.cur) a.crossFadeFrom(this.cur, fade, false); a.play(); this.cur = a; this.curName = n;
  }
  attachWeapon(wName) {
    if (this.weapon) this.weapon.parent?.remove(this.weapon);
    const hand = this.bones.Right_Hand; if (!hand) return;
    const w = normalized(wName, {}); this.root.updateMatrixWorld(true); w.updateMatrixWorld(true);
    { const bb = new THREE.Box3().setFromObject(w).applyMatrix4(w.matrixWorld.clone().invert()), L = bb.max.z - bb.min.z, H = bb.max.y - bb.min.y;
      this.grip = new V3((bb.min.x + bb.max.x) / 2, bb.min.y + H * 0.3 + 0.005, bb.min.z + L * IK_GRIP); // sol el: el kundağı
      this.gripR = new V3((bb.min.x + bb.max.x) / 2, bb.min.y + H * 0.28, bb.min.z + L * 0.33); this.wLen = L; } // sağ el: kabza
    this.pistol = wName === 'M1911'; this.muz = this.pistol ? new V3(0, 0.152, 0.13) : new V3(0, 0.06, 0.5);
    if (this.pistol) { this.gripR.set(0, 0.07, -0.072); this.grip.set(0, 0.052, -0.12); } // iki elli tabanca tutuşu: sol el sağ elin üstünü sarar (yan kayma leftGrip'te)
    // el modu (şarjör değiştirme, bomba vb.): eski el bağlantısı
    const ws = hand.getWorldScale(new V3()).x || 1, piv = new THREE.Object3D(), wl = new THREE.Object3D();
    piv.scale.setScalar(1 / ws); piv.rotation.set(-Math.PI / 2, 0, Math.PI / 2); piv.position.set(0, 0.06 / ws, 0.02 / ws); piv.updateMatrix();
    wl.rotation.set(0, -Math.PI / 2, 0); wl.position.set(0.18, -0.02, 0); wl.updateMatrix(); this.handOff = piv.matrix.clone().multiply(wl.matrix); { const q = new THREE.Quaternion(); this.handOff.decompose(new V3(), q, new V3()); this.handOffQ = q.invert(); }
    w.matrixAutoUpdate = false; this.root.add(w); this.weapon = w; this.weaponModel = w; this.holdS = null;
    const R = this.bones.Right_Shoulder, Lf = this.bones.Left_Shoulder; if (R && Lf) { const a = this.root.worldToLocal(R.getWorldPosition(new V3())), b = this.root.worldToLocal(Lf.getWorldPosition(new V3())); this.side = Math.sign(a.x - b.x) || -1; } else this.side = -1;
    if (this.pistol) { this.grip.x = -this.side * 0.055; const q = rightPalmQ(this); // şarjör klibinde tabanca sağ elde durur: elin silaha göre pozunun tersi
      if (q) this.handOff = new THREE.Matrix4().compose(rightWrist(this, new V3()), q, new V3(ws, ws, ws)).invert(); }
    holdWeapon(this, 0);
  }
  attachHelmet() {
    if (!ASSETS.Kask || !this.bones.Head) return; if (this.helmetMesh) this.helmetMesh.parent?.remove(this.helmetMesh);
    const head = this.bones.Head, h = normalized('Kask'); this.root.updateMatrixWorld(true);
    const ws = head.getWorldScale(new V3()).x || 1, pivot = new THREE.Group(); pivot.add(h);
    const hq = head.getWorldQuaternion(new THREE.Quaternion()), rq = this.root.getWorldQuaternion(new THREE.Quaternion());
    pivot.quaternion.copy(hq.invert().multiply(rq)); pivot.scale.setScalar(1 / ws);
    pivot.position.copy(HELMET_OFF).applyQuaternion(pivot.quaternion).divideScalar(ws);
    h.rotation.y = HELMET.yaw; h.scale.multiplyScalar(HELMET.scale); head.add(pivot); this.helmetMesh = pivot; pivot.visible = !settings.hideHelmet;
  }
  muzzleWorld(out) { if (!this.weaponModel) return this.root.getWorldPosition(out).add(new V3(0, 1.4, 0)); return this.weaponModel.localToWorld(out.copy(this.muz)); }
}

// ------------------------------------------------------------------ gerçekçi silah tutuşu: sol el silahın el kundağında (iki kemikli IK)
var IK_GRIP = 0.6;
const IK_CLIPS = new Set(['Rifle_Hold', 'Fire_Rifle', 'Walk_F', 'Run_F', 'Crouch_Idle', 'Crouch_Walk_F', 'Prone_Idle', 'Prone_Crawl_F', 'Idle', 'Jump_Air', 'Rifle_Sprint']);
const _ka = new V3(), _kb = new V3(), _kc = new V3(), _kt = new V3(), _k1 = new V3(), _k2 = new V3(), _kx = new V3(), _kq = new THREE.Quaternion(), _kq2 = new THREE.Quaternion();
function boneRotWorld(bone, axisW, ang) { if (!(Math.abs(ang) > 1e-5)) return; bone.parent.getWorldQuaternion(_kq).invert(); _kx.copy(axisW).applyQuaternion(_kq).normalize(); bone.quaternion.premultiply(_kq2.setFromAxisAngle(_kx, ang)); bone.updateMatrixWorld(true); }
function armIK(rig, side, target) { // iki kemikli IK: omuz-dirsek-el, el hedefe
  const U = rig.bones[side + '_UpperArm'], F = rig.bones[side + '_LowerArm'], H = rig.bones[side + '_Hand']; if (!U || !F || !H) return;
  U.getWorldPosition(_ka); F.getWorldPosition(_kb); H.getWorldPosition(_kc); _kt.copy(target);
  const lab = _ka.distanceTo(_kb), lcb = _kb.distanceTo(_kc), dat = _ka.distanceTo(_kt); if (lab < 1e-4 || lcb < 1e-4 || dat > (lab + lcb) * 1.6) return;
  const lat = clamp(dat, Math.abs(lab - lcb) + 1e-3, (lab + lcb) * 0.999);
  const ba = _k1.subVectors(_ka, _kb).normalize(), bc = _k2.subVectors(_kc, _kb).normalize(); const babc0 = Math.acos(clamp(ba.dot(bc), -1, 1));
  const babc1 = Math.acos(clamp((lat * lat - lab * lab - lcb * lcb) / (-2 * lab * lcb), -1, 1));
  const axis0 = new V3().crossVectors(_kc.clone().sub(_ka), _kb.clone().sub(_ka)); if (axis0.lengthSq() < 1e-10) axis0.set(1, 0, 0);
  boneRotWorld(F, axis0.normalize(), babc1 - babc0);
  H.getWorldPosition(_kc); const ac = _k1.subVectors(_kc, _ka).normalize(), at = _k2.subVectors(_kt, _ka).normalize(); const ang = Math.acos(clamp(ac.dot(at), -1, 1)); const axis1 = new V3().crossVectors(ac, at);
  if (axis1.lengthSq() > 1e-12) boneRotWorld(U, axis1.normalize(), ang);
}
const HAND_CLIPS = new Set(['Reload_Rifle', 'Pistol_Reload', 'Grenade_Throw', 'Knife_Attack', 'Death_Forward', 'Vehicle_Driver', 'Freefall', 'Parachute', 'Death_Back', 'Hit_Knockback', 'Roll', 'Seat_Enter', 'Seat_Exit', 'Vehicle_Passenger', 'Get_Up_Prone', 'Get_Up_Back', 'Downed_Crawl']);
// silah sırta asılır: iki elin gerektiği hareketler (tırmanma, iyileştirme, kaldırma, eşya alma, yumruk, lobi hareketleri)
const SLING_CLIPS = new Set(['Climb_1m', 'Heal_Use', 'Revive_Kneel', 'Pickup', 'Loot_Open', 'Interact', 'Punch_Jab', 'Punch_Cross', 'Emote_Dance', 'Emote_Yes', 'Lobby_FoldArms', 'Swim_F', 'Swim_Idle']);
const _hm = new THREE.Matrix4(), _hm2 = new THREE.Matrix4(), _hq = new THREE.Quaternion(), _he = new THREE.Euler(), _hp = new V3(), _h1 = new V3(), _hs = new V3(1, 1, 1);
// silah gövdeye (göğüs) bağlı durur, iki el silahı tutar; eğilme/yatma/koşuda silah elde kalır
function holdWeapon(rig, pitch = 0) {
  const w = rig.weaponModel, C = rig.bones.UpperChest || rig.bones.Chest, H = rig.bones.Right_Hand; if (!w || !C || !H) return;
  rig.root.updateMatrixWorld(true); const n = rig.curName || 'Rifle_Hold';
  if (HAND_CLIPS.has(n)) { w.matrix.copy(_hm.copy(rig.root.matrixWorld).invert().multiply(H.matrixWorld).multiply(rig.handOff)); w.matrixWorldNeedsUpdate = true; w.updateMatrixWorld(true); return; }
  const prone = n.startsWith('Prone'), crouch = n.startsWith('Crouch'), ly = rig.legYaw || 0;
  const nisanda = !rig.holstered && !SLING_CLIPS.has(n) && !prone && rig.carry === 'nisan' && n !== 'Rifle_Sprint' && n !== 'Roll';
  if (nisanda) rifleStance(rig, ly, crouch, pitch); // tüfek duruşu: gövde nişana döner
  // bacaklar hareket yönüne döndüyse üst gövde nişan yönüne geri döner
  else if (Math.abs(ly) > 0.01) for (const bn of ['Spine', 'Chest', 'UpperChest']) if (rig.bones[bn]) boneRotWorld(rig.bones[bn], _yUp, ly / 3);
  const mode = (rig.holstered || SLING_CLIPS.has(n)) ? 'sirt' : (rig.carry === 'lobi' ? 'lobi' : (n === 'Rifle_Sprint' || rig.carry === 'depar') && !prone ? 'depar' : 'nisan');
  rig.root.worldToLocal(C.getWorldPosition(_hp));
  if (mode === 'sirt' && rig.pistol) { const U = rig.bones.Right_UpperLeg || rig.bones.Hips; rig.root.worldToLocal(U.getWorldPosition(_hp)); // tabanca sağ kalçada, namlu aşağı
    _hp.add(_h1.set(rig.side * 0.115, -0.03, 0).applyAxisAngle(_yUp, ly)); _hq.setFromEuler(_he.set(Math.PI / 2 - 0.12, ly, 0, 'YXZ'));
    _hm.compose(_hp, _hq, _hs).multiply(_hm2.makeTranslation(-rig.gripR.x, -rig.gripR.y, -rig.gripR.z)); w.matrix.copy(_hm); w.matrixWorldNeedsUpdate = true; w.updateMatrixWorld(true); rig.holdS = null; return; }
  if (mode === 'sirt') { // silah sırtta, çapraz
    _h1.set(0, 0.02, -0.2).applyAxisAngle(_yUp, ly); _hp.add(_h1);
    // namlu yukarı ve omza doğru, nişangâh sırttan dışarı bakar
    _pz.set(-rig.side * 0.5, 0.86, 0).normalize(); _py.set(0, 0, -1); _px.crossVectors(_py, _pz).normalize(); _py.crossVectors(_pz, _px);
    _hm.makeBasis(_px, _py, _pz); _hq.setFromRotationMatrix(_hm).premultiply(_kq.setFromAxisAngle(_yUp, ly));
    _hm.compose(_hp, _hq, _hs).multiply(_hm2.makeTranslation(-rig.gripR.x, -rig.gripR.y, -(rig.gripR.z + rig.wLen * 0.17))); w.matrix.copy(_hm); w.matrixWorldNeedsUpdate = true; w.updateMatrixWorld(true); rig.holdS = null; return; }
  const off = mode === 'lobi' ? _h1.set(rig.side * 0.13, -0.36, 0.2) : mode === 'depar' ? _h1.set(rig.side * 0.12, -0.2, 0.22) : _h1.set(rig.side * 0.14, prone ? 0.05 : crouch ? -0.12 : -0.15, prone ? 0.36 : 0.27);
  const pt = clamp(pitch, -0.9, 0.9);
  if (rig.pistol) { if (mode === 'depar') off.set(rig.side * 0.1, -0.16, 0.26); else if (mode === 'nisan') off.set(rig.side * 0.02, (prone ? 0.12 : crouch ? 0 : -0.01) + Math.sin(pt) * 0.4, 0.42 * Math.cos(pt)); } // kollar ileri uzanır, nişanla birlikte kalkar/iner
  _hp.add(off.applyAxisAngle(_yUp, ly));
  if (mode === 'lobi') _he.set(0.42, -rig.side * 0.82, -rig.side * 0.38, 'YXZ'); else if (mode === 'depar') _he.set(0.62, ly - rig.side * 0.55, -rig.side * 0.25, 'YXZ'); else _he.set(-pt, ly, 0, 'YXZ');
  if (rig.pistol && mode === 'depar') _he.set(0.75, ly - rig.side * 0.3, 0, 'YXZ');
  _hq.setFromEuler(_he);
  // yumuşak geçiş
  if (!rig.holdS) rig.holdS = { p: _hp.clone(), q: _hq.clone() }; else { rig.holdS.p.lerp(_hp, 0.35); rig.holdS.q.slerp(_hq, 0.3); }
  _hm.compose(rig.holdS.p, rig.holdS.q, _hs).multiply(_hm2.makeTranslation(-rig.gripR.x, -rig.gripR.y, -rig.gripR.z));
  w.matrix.copy(_hm); w.matrixWorldNeedsUpdate = true; w.updateMatrixWorld(true);
  if (w.visible === false) return;
  for (let k = 0; k < 2; k++) { armIK(rig, 'Right', w.localToWorld(rightWrist(rig, _h1))); armIK(rig, 'Left', w.localToWorld(_h1.copy(rig.grip))); }
  elbowPole(rig, 'Right'); elbowPole(rig, 'Left');
  // sağ el kabzayı kavrar: el yönü silahla aynı (eski el bağlantısının tersi)
  rightPalm(rig, w);
  leftPalm(rig, w);
}
// tüfek duruşu: sol omuz önde, gövde hafif öne eğik, baş nişan yönünde. Bacakların mocap hareketi değişmez.
const _rs1 = new V3(), _rs2 = new V3(), _rs3 = new V3(), _rsA = new V3(), _rsS = new V3(), _rsQ = new THREE.Quaternion(), _rsQ2 = new THREE.Quaternion(), _rsQ3 = new THREE.Quaternion();
function rifleStance(rig, ly, crouch, pitch) {
  const B = rig.bones, S = B.Spine, N = B.Neck, LU = B.Left_UpperArm, RU = B.Right_UpperArm; if (!S || !N || !LU || !RU) return;
  rig.root.getWorldQuaternion(_rsQ); _rsA.set(Math.sin(ly), 0, Math.cos(ly)).applyQuaternion(_rsQ); _rsA.y = 0; _rsA.normalize(); _rsS.set(rig.side * Math.cos(ly), 0, -rig.side * Math.sin(ly)).applyQuaternion(_rsQ); _rsS.y = 0; _rsS.normalize();
  // omuz hattı: sağ omuz ~28° geride
  LU.getWorldPosition(_rs1); RU.getWorldPosition(_rs2); _rs2.sub(_rs1); _rs2.y = 0; _rs3.copy(_rsS).multiplyScalar(rig.pistol ? 0.99 : 0.88).addScaledVector(_rsA, rig.pistol ? -0.1 : -0.47);
  let a = Math.atan2(_rs3.x, _rs3.z) - Math.atan2(_rs2.x, _rs2.z); a = Math.atan2(Math.sin(a), Math.cos(a)); for (const bn of ['Spine', 'Chest', 'UpperChest']) if (B[bn]) boneRotWorld(B[bn], _yUp, a / 3);
  // öne eğim
  S.getWorldPosition(_rs1); N.getWorldPosition(_rs2); _rs2.sub(_rs1).normalize(); const l = crouch ? 0.42 : 0.14; _rs3.copy(_yUp).multiplyScalar(Math.cos(l)).addScaledVector(_rsA, Math.sin(l));
  const g = Math.acos(clamp(_rs2.dot(_rs3), -1, 1)); _rs2.cross(_rs3); if (_rs2.lengthSq() > 1e-8) boneRotWorld(S, _rs2.normalize(), g * 0.8);
  // baş: bağlama pozundaki yönü nişana çevrilir
  const H = B.Head; if (!H) return; if (rig.headBind === undefined) { rig.headBind = null; rig.model.traverse(o => { if (!rig.headBind && o.isSkinnedMesh) { const i = o.skeleton.bones.indexOf(H); if (i >= 0) rig.headBind = new THREE.Quaternion().setFromRotationMatrix(new THREE.Matrix4().copy(o.skeleton.boneInverses[i]).invert()); } }); }
  if (!rig.headBind) return; _rsQ2.setFromEuler(_he.set(-clamp(pitch, -0.7, 0.7) * 0.8, ly, 0, 'YXZ')); _rsQ.multiply(_rsQ2).multiply(rig.headBind); H.parent.getWorldQuaternion(_rsQ3).invert(); H.quaternion.slerp(_rsQ3.multiply(_rsQ), 0.85); H.updateMatrixWorld(true);
}
// sol avuç kundağın altında, parmaklar çapraz sarar
const _lpM = new THREE.Matrix4(), _lpM2 = new THREE.Matrix4(), _lpF = new V3(), _lpI = new V3(), _lpP = new V3();
// parmaklar kavrar (mutlak poz: kare kare birikmez). Sağda işaret parmağı tetikte, daha düz durur.
function curlFingers(rig, side) { const B = rig.bones, key = 'curl' + side; if (!rig[key]) { const L = rig[key] = [], M = B[side + '_MiddleProximal'], I = B[side + '_IndexProximal'], K = B[side + '_PinkyProximal'] || B[side + '_RingProximal']; if (!M || !I || !K) return;
    const f = M.position.clone().normalize(), ax = new V3().subVectors(I.position, K.position); ax.addScaledVector(f, -ax.dot(f)).normalize(); if (side === 'Left') ax.negate();
    for (const n of ['Index', 'Middle', 'Ring', 'Pinky']) { let axis = ax.clone(); const A = side === 'Left' ? [0.75, 0.9, 0.5] : n === 'Index' ? [0.45, 0.7, 0.3] : [1.05, 1.25, 0.6];
      ['Proximal', 'Intermediate', 'Distal'].forEach((seg, q) => { const b = B[side + '_' + n + seg]; if (!b) return; const q0 = b.quaternion.clone(); L.push([b, new THREE.Quaternion().setFromAxisAngle(axis, A[q]).multiply(q0)]); axis = axis.clone().applyQuaternion(q0.clone().invert()); }); } }
  for (const [b, q] of rig[key]) b.quaternion.copy(q); }
// sağ el: bilek kabzanın arkasında, avuç kabzaya dayalı, parmaklar öne (silah uzayı: +Z namlu)
const RF = new V3(0, -0.28, 0.96).normalize(), RFP = new V3(0, -0.05, 1).normalize(); // RFP: tabancada bilek namluyla aynı hizada, gez-arpacığın altında kalır
function rightWrist(rig, out) { return out.copy(rig.gripR).addScaledVector(rig.pistol ? RFP : RF, -0.085).add(_rwO.set(rig.side * 0.022, 0.012, 0)); }
function rightPalmQ(rig) { const B = rig.bones; // sağ elin silah uzayındaki dönüşü
  if (rig.palmR === undefined) { const m = B.Right_MiddleProximal, i = B.Right_IndexProximal, l = B.Right_PinkyProximal || B.Right_RingProximal; rig.palmR = null;
    if (m && i && l) { _lpF.copy(m.position).normalize(); _lpI.subVectors(i.position, l.position); _lpI.addScaledVector(_lpF, -_lpI.dot(_lpF)).normalize(); _lpP.crossVectors(_lpF, _lpI); rig.palmR = new THREE.Quaternion().setFromRotationMatrix(_lpM.makeBasis(_lpF, _lpI, _lpP)).invert(); } }
  if (!rig.palmR) return null;
  _lpF.copy(rig.pistol ? RFP : RF); _lpI.set(0, 1, 0); _lpI.addScaledVector(_lpF, -_lpI.dot(_lpF)).normalize(); _lpP.crossVectors(_lpF, _lpI);
  return _rsQ.setFromRotationMatrix(_lpM2.makeBasis(_lpF, _lpI, _lpP)).multiply(rig.palmR); }
function rightPalm(rig, w) { const H = rig.bones.Right_Hand, q = H && rightPalmQ(rig); if (!q) return;
  w.getWorldQuaternion(_hq).multiply(q); H.parent.getWorldQuaternion(_kq).invert(); H.quaternion.copy(_kq.multiply(_hq)); curlFingers(rig, 'Right'); H.updateMatrixWorld(true); }
const _rwO = new V3();
function leftPalm(rig, w) { const B = rig.bones, H = B.Left_Hand; if (!H) return;
  if (rig.palmL === undefined) { const m = B.Left_MiddleProximal, i = B.Left_IndexProximal, l = B.Left_PinkyProximal || B.Left_RingProximal; rig.palmL = null;
    if (m && i && l) { _lpF.copy(m.position).normalize(); _lpI.subVectors(i.position, l.position); _lpI.addScaledVector(_lpF, -_lpI.dot(_lpF)).normalize(); _lpP.crossVectors(_lpF, _lpI); rig.palmL = new THREE.Quaternion().setFromRotationMatrix(_lpM.makeBasis(_lpF, _lpI, _lpP)).invert(); } }
  if (!rig.palmL) return; w.getWorldQuaternion(_hq);
  if (rig.pistol && !rig.magHand) { _lpF.set(rig.side * 0.28, -0.12, 0.95).normalize(); _lpP.set(rig.side, 0.1, 0); } else { _lpF.set(rig.side * 0.62, 0.22, 0.75).normalize(); _lpP.set(-rig.side * 0.1, 1, 0); }
  _lpP.addScaledVector(_lpF, -_lpP.dot(_lpF)).normalize(); _lpI.crossVectors(_lpP, _lpF); // parmak, avuç, işaret yönü (silah uzayı)
  _rsQ.setFromRotationMatrix(_lpM2.makeBasis(_lpF, _lpI, _lpP)).multiply(rig.palmL); _hq.multiply(_rsQ); H.parent.getWorldQuaternion(_kq).invert(); H.quaternion.copy(_kq.multiply(_hq));
  curlFingers(rig, 'Left');
  H.updateMatrixWorld(true); }
const _px = new V3(), _py = new V3(), _pz = new V3(), _yUp = new V3(0, 1, 0), _pe = new V3(), _ps = new V3(), _ph = new V3(), _pa = new V3(), _pd = new V3(), _pw = new V3();
function elbowPole(rig, side) { // dirsek aşağı ve dışarı baksın
  const U = rig.bones[side + '_UpperArm'], F = rig.bones[side + '_LowerArm'], H = rig.bones[side + '_Hand']; if (!U || !F || !H) return;
  U.getWorldPosition(_ps); F.getWorldPosition(_pe); H.getWorldPosition(_ph); _pa.subVectors(_ph, _ps); const L = _pa.length(); if (L < 1e-4) return; _pa.divideScalar(L);
  const sgn = side === 'Right' ? rig.side : -rig.side; _pw.set(sgn * 0.55, -1, -0.15).applyQuaternion(rig.root.getWorldQuaternion(_kq)); // istenen dirsek yönü
  _pd.subVectors(_pe, _ps); _pd.addScaledVector(_pa, -_pd.dot(_pa)); _pw.addScaledVector(_pa, -_pw.dot(_pa)); if (_pd.lengthSq() < 1e-8 || _pw.lengthSq() < 1e-8) return; _pd.normalize(); _pw.normalize();
  let ang = Math.acos(clamp(_pd.dot(_pw), -1, 1)); if (_pd.clone().cross(_pw).dot(_pa) < 0) ang = -ang; boneRotWorld(U, _pa, ang); }
function leftHandIK(rig, pitch) { holdWeapon(rig, pitch || 0); }

// ------------------------------------------------------------------ dünya
const WORLD = 920, HALF = WORLD / 2;
const boxes = []; // çarpışma kutuları {x0,x1,z0,z1,h,mat}
// hızlı çarpışma için ızgara (40 m hücre)
const BG = 40, bgrid = new Map(), NOBOX = [];
const fgrid = new Map();
function pushFloor(f) { for (let gx = Math.floor(f.x0 / BG); gx <= Math.floor(f.x1 / BG); gx++) for (let gz = Math.floor(f.z0 / BG); gz <= Math.floor(f.z1 / BG); gz++) { const k = gx * 1000 + gz; let a = fgrid.get(k); if (!a) fgrid.set(k, a = []); a.push(f); } }
function groundAt(x, z, y) { // ayağın altındaki en yüksek yüzey (0,45 m basamak)
  let g = 0; const a = fgrid.get(Math.floor(x / BG) * 1000 + Math.floor(z / BG)); if (!a) return 0;
  for (const f of a) { if (x < f.x0 || x > f.x1 || z < f.z0 || z > f.z1) continue; const top = f.axis ? f.y0 + (f.y1 - f.y0) * clamp(f.axis === 'x' ? (x - f.x0) / (f.x1 - f.x0) : (z - f.z0) / (f.z1 - f.z0), 0, 1) : f.y; if (top <= y + 0.45 && top > g) g = top; }
  return g; }
function pushBox(b) { boxes.push(b); for (let gx = Math.floor(b.x0 / BG); gx <= Math.floor(b.x1 / BG); gx++) for (let gz = Math.floor(b.z0 / BG); gz <= Math.floor(b.z1 / BG); gz++) { const k = gx * 1000 + gz; let a = bgrid.get(k); if (!a) bgrid.set(k, a = []); a.push(b); } }
function boxesNear(x, z, r) { const gx0 = Math.floor((x - r) / BG), gx1 = Math.floor((x + r) / BG), gz0 = Math.floor((z - r) / BG), gz1 = Math.floor((z + r) / BG); if (gx0 === gx1 && gz0 === gz1) return bgrid.get(gx0 * 1000 + gz0) || NOBOX; const out = []; for (let gx = gx0; gx <= gx1; gx++) for (let gz = gz0; gz <= gz1; gz++) { const a = bgrid.get(gx * 1000 + gz); if (a) for (const b of a) out.push(b); } return out; }
const worldGroup = new THREE.Group();
const lamps = [];
function canvasTex(w, h, draw, rep) { const c = document.createElement('canvas'); c.width = w; c.height = h; draw(c.getContext('2d'), w, h); const t = new THREE.CanvasTexture(c); t.colorSpace = THREE.SRGBColorSpace; t.wrapS = t.wrapT = THREE.RepeatWrapping; if (rep) t.repeat.set(rep, rep); t.anisotropy = 4; return t; }
function noiseFill(g, w, h, base, v, n) { g.fillStyle = base; g.fillRect(0, 0, w, h); for (let i = 0; i < n; i++) { const c = Math.random() * v - v / 2 | 0, s = Math.random() * 3 + 1; g.fillStyle = `rgba(${c > 0 ? 255 : 0},${c > 0 ? 255 : 0},${c > 0 ? 255 : 0},${Math.abs(c) / 255})`; g.fillRect(Math.random() * w, Math.random() * h, s, s); } }
const roadsX = [-400, -300, -200, -100, 0, 100, 200, 300, 400], roadsZ = [-400, -300, -200, -100, 0, 100, 200, 300, 400], NR = roadsX.length;
let worldBuilt = false;
function buildWorld() { mapCv = null;
  scene.add(worldGroup); if (worldBuilt) return; worldBuilt = true;
  const groundT = canvasTex(512, 512, (g, w, h) => { noiseFill(g, w, h, '#58663f', 60, 9000); for (let i = 0; i < 40; i++) { g.fillStyle = `rgba(${45 + Math.random() * 30},${70 + Math.random() * 35},35,0.4)`; g.beginPath(); g.ellipse(Math.random() * w, Math.random() * h, rand(10, 60), rand(10, 50), 0, 0, 7); g.fill(); } }, 86);
  const ground = new THREE.Mesh(new THREE.PlaneGeometry(WORLD + 400, WORLD + 400), new THREE.MeshStandardMaterial({ map: groundT, roughness: 0.95 }));
  ground.rotation.x = -Math.PI / 2; ground.receiveShadow = true; worldGroup.add(ground);
  const roadT = canvasTex(256, 512, (g, w, h) => { noiseFill(g, w, h, '#2f3134', 40, 7000); g.fillStyle = '#bfb39a'; for (let y = 0; y < h; y += 64) g.fillRect(w / 2 - 3, y, 6, 34); g.fillStyle = 'rgba(200,190,170,.5)'; g.fillRect(8, 0, 4, h); g.fillRect(w - 12, 0, 4, h);
    g.strokeStyle = 'rgba(10,10,10,.6)'; g.lineWidth = 2; for (let i = 0; i < 12; i++) { g.beginPath(); let x = Math.random() * w, y = Math.random() * h; g.moveTo(x, y); for (let k = 0; k < 6; k++) { x += rand(-20, 20); y += rand(-30, 30); g.lineTo(x, y); } g.stroke(); } });
  const roadM = new THREE.MeshStandardMaterial({ map: roadT, roughness: 0.55, metalness: 0.05 });
  const walkM = new THREE.MeshStandardMaterial({ map: canvasTex(128, 128, (g, w, h) => { noiseFill(g, w, h, '#77726a', 50, 2000); g.strokeStyle = 'rgba(40,40,40,.5)'; g.strokeRect(0, 0, w, h); }, 1), roughness: 0.9 });
  for (const x of roadsX) addRoad(x, 0, 14, WORLD, roadM, walkM, true);
  for (const z of roadsZ) addRoad(0, z, WORLD, 14, roadM, walkM, false);
  // sınır duvarı
  for (const [x, z, w, d] of [[0, -HALF - 2, WORLD + 8, 4], [0, HALF + 2, WORLD + 8, 4], [-HALF - 2, 0, 4, WORLD], [HALF + 2, 0, 4, WORLD]]) addBlock(x, z, w, 6, d, 0x3b3a37);
  // bina blokları
  const bTypes = ['Harabe_Apt_1', 'Harabe_Apt_2', 'Harabe_Apt_3', 'Harabe_Ev_1', 'Tugla_Bina_1', 'Depo_Tripo_1', 'Su_Kulesi_1'];
  const place = {}; const add = (n, x, z, yaw) => (place[n] ??= []).push([x, z, yaw]);
  const cells = []; for (let i = -4; i < 4; i++) for (let j = -4; j < 4; j++) cells.push([i * 100 + 50, j * 100 + 50]);
  for (const [cx, cz] of cells) {
    if (cx === 50 && cz === -50) { add('Ucak_Enkaz_1', cx, cz, 0.6); scorch(cx, cz); continue; } // düşmüş uçak meydanı
    if (cx === -250 && cz === -150) { add('Ucak_Enkaz_1', cx, cz, 2.3); scorch(cx, cz); continue; } // ikinci düşmüş uçak
    if (cx === 250 && cz === 250) { add('Helikopter', cx - 8, cz + 6, 0.9); scorch(cx, cz); rubble(cx + 18, cz - 16); continue; } // helikopter enkazı
    if ((cx === -50 && cz === 50) || (cx === 350 && cz === -350)) { park(cx, cz); continue; }
    const slots = [[-22, -22], [22, -22], [-22, 22], [22, 22]];
    for (const [ox, oz] of slots) { if (Math.random() < 0.1) { rubble(cx + ox, cz + oz); continue; } if (Math.random() < 0.62 && addHouse(cx + ox + rand(-3, 3), cz + oz + rand(-3, 3))) continue; const n = bTypes[Math.random() * bTypes.length | 0]; add(n, cx + ox + rand(-2, 2), cz + oz + rand(-2, 2), (Math.random() * 4 | 0) * Math.PI / 2); }
  }
  // yol üstü enkazlar
  const wrecks = ['Tank_Enkaz_1', 'Kamyon_Enkaz_1', 'Otobus_Enkaz_1', 'PatlamisAraba', 'PatlamisAraba', 'PatlamisAraba'];
  for (let i = 0; i < 90; i++) { const alongX = Math.random() < 0.5, r = (alongX ? roadsZ : roadsX)[Math.random() * NR | 0], t = rand(-HALF + 15, HALF - 15);
    const x = alongX ? t : r + rand(-4, 4), z = alongX ? r + rand(-4, 4) : t; if (Math.abs(x - 50) < 30 && Math.abs(z + 50) < 30) continue;
    add(wrecks[Math.random() * wrecks.length | 0], x, z, (alongX ? Math.PI / 2 : 0) + rand(-0.6, 0.6)); }
  add('Helikopter', -150, 150, 2.2); scorch(-150, 150);
  for (const n in place) instanced(n, place[n]);
  window.__evCagri = flushHouses();
  flushRubble();
  // beton bariyer ve kum torbaları (siper)
  const barM = new THREE.MeshStandardMaterial({ map: canvasTex(128, 128, (g, w, h) => noiseFill(g, w, h, '#8d8a82', 60, 2500), 1), roughness: 0.9 });
  const barL = []; for (let i = 0; i < 260; i++) { const x = rand(-HALF + 10, HALF - 10), z = rand(-HALF + 10, HALF - 10); if (blocked(x, z, 2)) continue; const rot = Math.random() < 0.5, w = rot ? 0.7 : 3, h = rand(0.9, 1.3), d = rot ? 3 : 0.7; barL.push([x, z, w, h, d]); pushBox({ x0: x - w / 2, x1: x + w / 2, z0: z - d / 2, z1: z + d / 2, h, mat: 'beton' }); }
  { const im = new THREE.InstancedMesh(new THREE.BoxGeometry(1, 1, 1), barM, barL.length), m4 = new THREE.Matrix4(); barL.forEach(([x, z, w, h, d], i) => im.setMatrixAt(i, m4.makeScale(w, h, d).setPosition(x, h / 2, z))); im.castShadow = im.receiveShadow = true; im.computeBoundingSphere(); worldGroup.add(im); }
  // sokak lambaları
  const poleM = new THREE.MeshStandardMaterial({ color: 0x2b2d30, metalness: 0.6, roughness: 0.5 });
  for (let i = 0; i < 63; i++) { const x = roadsX[i % NR] + 8.5, z = -HALF + 30 + (i / NR | 0) * 128 + (i % 2) * 40; const pole = new THREE.Mesh(new THREE.CylinderGeometry(0.08, 0.12, 7, 6), poleM); pole.position.set(x, 3.5, z); pole.rotation.z = Math.random() < 0.3 ? rand(-0.3, 0.3) : 0; pole.castShadow = true; worldGroup.add(pole);
    const bulb = new THREE.Mesh(new THREE.SphereGeometry(0.22, 8, 6), new THREE.MeshBasicMaterial({ color: 0x222222 })); bulb.position.set(x - 0.6, 6.9, z); worldGroup.add(bulb); lamps.push({ bulb, pos: new V3(x - 0.6, 6.7, z), broken: Math.random() < 0.35, ph: Math.random() * 10 }); }
  lampLights = [0, 1, 2, 3].map(() => { const l = new THREE.PointLight(0xffb066, 0, 26, 1.6); scene.add(l); return l; });
}
let lampLights = [];
function addRoad(x, z, w, d, m, walk, vertical) {
  const r = new THREE.Mesh(new THREE.PlaneGeometry(w, d), m); r.rotation.x = -Math.PI / 2; r.position.set(x, 0.02, z); r.receiveShadow = true;
  const t = m.map.clone(); t.needsUpdate = true; t.repeat.set(vertical ? 1 : w / 28, vertical ? d / 28 : 1); if (!vertical) { t.rotation = Math.PI / 2; t.repeat.set(1, w / 28); } r.material = m.clone(); r.material.map = t; worldGroup.add(r);
  for (const s of [-1, 1]) { const k = new THREE.Mesh(new THREE.BoxGeometry(vertical ? 3 : w, 0.18, vertical ? d : 3), walk); k.position.set(x + (vertical ? s * (w / 2 + 1.5) : 0), 0.09, z + (vertical ? 0 : s * (d / 2 + 1.5))); k.receiveShadow = true; worldGroup.add(k); }
}
function addBlock(x, z, w, h, d, color, mat) { const m = new THREE.Mesh(new THREE.BoxGeometry(w, h, d), mat || new THREE.MeshStandardMaterial({ color, roughness: 0.9 })); m.position.set(x, h / 2, z); m.castShadow = m.receiveShadow = true; worldGroup.add(m); pushBox({ x0: x - w / 2, x1: x + w / 2, z0: z - d / 2, z1: z + d / 2, h, mat: 'beton' }); }
function scorch(x, z) { const t = canvasTex(256, 256, (g, w, h) => { const gr = g.createRadialGradient(w / 2, h / 2, 10, w / 2, h / 2, w / 2); gr.addColorStop(0, 'rgba(10,8,6,.9)'); gr.addColorStop(1, 'rgba(10,8,6,0)'); g.fillStyle = gr; g.fillRect(0, 0, w, h); }); const m = new THREE.Mesh(new THREE.PlaneGeometry(46, 46), new THREE.MeshBasicMaterial({ map: t, transparent: true, depthWrite: false })); m.rotation.x = -Math.PI / 2; m.position.set(x, 0.05, z); worldGroup.add(m); }
const rubM = () => new THREE.MeshStandardMaterial({ color: 0x8a8278, roughness: 1, flatShading: true });
const rubL = [];
function flushRubble() { if (!rubL.length) return; const im = new THREE.InstancedMesh(new THREE.DodecahedronGeometry(1, 0), rubM(), rubL.length); rubL.forEach((m, i) => im.setMatrixAt(i, m)); im.castShadow = im.receiveShadow = true; im.computeBoundingSphere(); worldGroup.add(im); rubL.length = 0; }
function rubble(x, z) { for (let i = 0; i < 14; i++) { const s = rand(0.6, 2.6), r = new THREE.Object3D(); r.position.set(x + rand(-9, 9), s * 0.4, z + rand(-9, 9)); r.rotation.set(rand(0, 3), rand(0, 3), 0); r.scale.set(s, s * 0.6, s); r.updateMatrix(); rubL.push(r.matrix.clone()); if (s > 0.85) pushBox({ x0: r.position.x - s * 0.66, x1: r.position.x + s * 0.66, z0: r.position.z - s * 0.66, z1: r.position.z + s * 0.66, h: s * 0.9, mat: 'beton' }); } }
const PARKS = []; let mapCv = null;
function park(x, z) { PARKS.push([x, z]); const trunk = new THREE.MeshStandardMaterial({ color: 0x3b2a1e }), leaf = new THREE.MeshStandardMaterial({ color: 0x34452a, roughness: 1, flatShading: true });
  for (let i = 0; i < 26; i++) { const px = x + rand(-40, 40), pz = z + rand(-40, 40), h = rand(4, 8); const t = new THREE.Mesh(new THREE.CylinderGeometry(0.15, 0.3, h, 5), trunk); t.position.set(px, h / 2, pz); t.castShadow = true; worldGroup.add(t);
    const c = new THREE.Mesh(new THREE.IcosahedronGeometry(rand(1.8, 3), 0), leaf); c.position.set(px, h + 0.8, pz); c.castShadow = true; c.userData.sway = Math.random() * 6; worldGroup.add(c); trees.push(c); pushBox({ x0: px - 0.35, x1: px + 0.35, z0: pz - 0.35, z1: pz + 0.35, h, mat: 'agac' }); } }
const trees = [];
const FP = {};
function footprint(name, mesh, M) { // modelin 0,25–2 m yükseklikteki gerçek taban alanı → dikdörtgenler (0,5 m ızgara)
  if (FP[name]) return FP[name]; const C = 0.5, P = mesh.geometry.attributes.position, I = mesh.geometry.index, n = I ? I.count : P.count, a = new V3(), b = new V3(), c = new V3(), q = new V3();
  mesh.geometry.computeBoundingBox(); const bb = mesh.geometry.boundingBox.clone().applyMatrix4(M); const x0 = bb.min.x - C, z0 = bb.min.z - C, W = Math.ceil((bb.max.x - x0) / C) + 2, H = Math.ceil((bb.max.z - z0) / C) + 2;
  if (W * H > 400000) return FP[name] = [[(bb.min.x + bb.max.x) / 2, (bb.min.z + bb.max.z) / 2, (bb.max.x - bb.min.x) / 2 * 0.85, (bb.max.z - bb.min.z) / 2 * 0.85]];
  const occ = new Uint8Array(W * H); const mark = v => { if (v.y < 0.25 || v.y > 2.0) return; const i = Math.floor((v.x - x0) / C), j = Math.floor((v.z - z0) / C); if (i >= 0 && j >= 0 && i < W && j < H) occ[j * W + i] = 1; };
  for (let t = 0; t + 2 < n; t += 3) { a.fromBufferAttribute(P, I ? I.getX(t) : t).applyMatrix4(M); b.fromBufferAttribute(P, I ? I.getX(t + 1) : t + 1).applyMatrix4(M); c.fromBufferAttribute(P, I ? I.getX(t + 2) : t + 2).applyMatrix4(M);
    if (Math.max(a.y, b.y, c.y) < 0.25 || Math.min(a.y, b.y, c.y) > 2.0) continue; const m = Math.min(24, Math.ceil(Math.max(a.distanceTo(b), b.distanceTo(c), c.distanceTo(a)) / 0.35));
    for (let u = 0; u <= m; u++) for (let v = 0; u + v <= m; v++) { q.copy(a).multiplyScalar(1 - (u + v) / m).addScaledVector(b, u / m).addScaledVector(c, v / m); mark(q); } }
  const ext = new Uint8Array(W * H), st = []; for (let i = 0; i < W; i++) { st.push(i, (H - 1) * W + i); } for (let j = 0; j < H; j++) st.push(j * W, j * W + W - 1);
  while (st.length) { const k = st.pop(); if (ext[k] || occ[k]) continue; ext[k] = 1; const i = k % W, j = (k / W) | 0; if (i > 0) st.push(k - 1); if (i < W - 1) st.push(k + 1); if (j > 0) st.push(k - W); if (j < H - 1) st.push(k + W); }
  const used = new Uint8Array(W * H), out = []; const solid = k => !ext[k] && !used[k];
  for (let j = 0; j < H; j++) for (let i = 0; i < W; i++) { if (!solid(j * W + i)) continue; let w = 1; while (i + w < W && solid(j * W + i + w)) w++; let h = 1; for (;;) { if (j + h >= H) break; let ok = true; for (let t = 0; t < w; t++) if (!solid((j + h) * W + i + t)) { ok = false; break; } if (!ok) break; h++; }
    for (let jj = 0; jj < h; jj++) for (let t = 0; t < w; t++) used[(j + jj) * W + i + t] = 1; out.push([x0 + (i + w / 2) * C, z0 + (j + h / 2) * C, w * C / 2, h * C / 2]); }
  return FP[name] = out.length ? out : [[(bb.min.x + bb.max.x) / 2, (bb.min.z + bb.max.z) / 2, (bb.max.x - bb.min.x) / 2 * 0.85, (bb.max.z - bb.min.z) / 2 * 0.85]]; }
function placeRects(rects, x, z, yaw, h, mat) { const c = Math.cos(yaw), s = Math.sin(yaw), q90 = Math.abs(Math.sin(2 * yaw)) < 0.04;
  for (const [lx, lz, hx, hz] of rects) { // nesne yerelinden dünyaya: (x,z) + R(yaw)·(lx,lz)
    const nx = q90 ? 1 : Math.max(1, Math.ceil(hx * 2 / 1.0)), nz = q90 ? 1 : Math.max(1, Math.ceil(hz * 2 / 1.0)), px = hx / nx, pz = hz / nz;
    for (let i = 0; i < nx; i++) for (let j = 0; j < nz; j++) { const ux = lx - hx + px * (2 * i + 1), uz = lz - hz + pz * (2 * j + 1); const wx = x + ux * c + uz * s, wz = z - ux * s + uz * c;
      const ex = px * Math.abs(c) + pz * Math.abs(s), ez = px * Math.abs(s) + pz * Math.abs(c), sh = q90 ? 1 : 0.86; pushBox({ x0: wx - ex * sh, x1: wx + ex * sh, z0: wz - ez * sh, z1: wz + ez * sh, h, mat }); } } }
const HOUSES = [], HLOOT = [], HOBJ = []; let HMAT = null, hSeed = 1; const hParts = new Map();
function addHouse(x, z) {
  HMAT ??= makeMaterials(); const r = Math.random(), style = r < 0.5 ? 'ev' : r < 0.8 ? 'apartman' : 'dukkan';
  const floors = style === 'apartman' ? 2 + (Math.random() < 0.5 ? 1 : 0) : style === 'ev' ? 1 + (Math.random() < 0.55 ? 1 : 0) : 1;
  const w = Math.round(rand(9, 15)), d = Math.round(rand(9, 13)), yaw = (Math.random() * 4 | 0) * Math.PI / 2;
  let H; try { H = buildHouse({ x, z, yaw, w, d, floors, style, seed: hSeed++, damage: rand(0.15, 0.75), mats: HMAT }); } catch (e) { console.warn('ev', e); return false; }
  for (const b of H.boxes) pushBox(b);
  for (const f of H.floors) { pushFloor(f); if (f.y > 0.3) pushBox({ x0: f.x0, x1: f.x1, z0: f.z0, z1: f.z1, y0: f.y - 0.22, h: f.y, mat: 'beton', ray: 1 }); }
  for (const rp of H.ramps) pushFloor(rp);
  const half = yaw % Math.PI ? [d / 2, w / 2] : [w / 2, d / 2]; HOUSES.push([x - half[0], z - half[1], x + half[0], z + half[1], floors]);
  for (const sp of H.spawn || []) HLOOT.push(sp);
  if (location.hash === '#test') HOBJ.push({ x, z, yaw, w, d, floors, style, doors: H.doors, ramps: H.ramps, height: H.height, nav: H.nav });
  const key = Math.floor((x + HALF) / 230) * 100 + Math.floor((z + HALF) / 230); let ch = hParts.get(key); if (!ch) hParts.set(key, ch = new Map());
  H.group.updateMatrixWorld(true); H.group.traverse(o => { if (!o.isMesh) return; if (Array.isArray(o.material)) { const c = o.clone(); c.matrixAutoUpdate = false; c.matrix.copy(o.matrixWorld); worldGroup.add(c); return; }
    const g = o.geometry.clone().applyMatrix4(o.matrixWorld); let a = ch.get(o.material); if (!a) ch.set(o.material, a = []); a.push(g); });
  return true; }
function flushHouses() { let calls = 0;
  for (const ch of hParts.values()) for (const [m, list] of ch) { let geo = null; try { geo = list.length > 1 ? mergeGeometries(list, false) : list[0]; } catch {}
    const add = g => { const me = new THREE.Mesh(g, m); me.userData.ev = 1; me.castShadow = !m.transparent; me.receiveShadow = true; me.matrixAutoUpdate = false; worldGroup.add(me); calls++; };
    if (geo) { add(geo); if (list.length > 1) for (const g of list) g.dispose(); } else for (const g of list) add(g); }
  hParts.clear(); return calls; }
function instanced(name, list) {
  const h = normalized(name); let mesh = null; h.traverse(o => { if (o.isMesh && !mesh) mesh = o; }); if (!mesh) return;
  h.updateMatrixWorld(true); const local = mesh.matrixWorld.clone(), sz = h.userData.size;
  const m = new THREE.Matrix4(), q = new THREE.Quaternion(), CH = 230, groups = new Map();
  for (const it of list) { const k = Math.floor((it[0] + HALF) / CH) * 100 + Math.floor((it[1] + HALF) / CH); let a = groups.get(k); if (!a) groups.set(k, a = []); a.push(it); }
  for (const part of groups.values()) { const im = new THREE.InstancedMesh(mesh.geometry, mesh.material, part.length); im.userData.tripo = name; im.castShadow = im.receiveShadow = true;
  part.forEach(([x, z, yaw], i) => { m.compose(new V3(x, 0, z), q.setFromAxisAngle(new V3(0, 1, 0), yaw), new V3(1, 1, 1)).multiply(local); im.setMatrixAt(i, m); });
  im.computeBoundingSphere(); worldGroup.add(im); }
  const mat = /Enkaz|Araba|Helikopter|Ucak|Kamyon|Tank/.test(name) ? 'metal' : 'beton', rects = footprint(name, mesh, local);
  for (const [x, z, yaw] of list) placeRects(rects, x, z, yaw, sz.y, mat);
}
function blocked(x, z, r = 0.4) { for (const b of boxesNear(x, z, r)) if (x > b.x0 - r && x < b.x1 + r && z > b.z0 - r && z < b.z1 + r) return true; return false; }
function collide(p, r, yMin = 0, skip = null) { // dairesel itme
  for (const v of vehicles) { if (v === skip || !v.root.parent || !v.hx) continue; const dx = p.x - v.pos.x, dz = p.z - v.pos.z; if (dx * dx + dz * dz > (v.len * 0.6 + r + 1) ** 2 || yMin > v.hgt - 0.3) continue;
    const co = Math.cos(v.yaw), si = Math.sin(v.yaw); let lx = dx * co - dz * si, lz = dx * si + dz * co; const cx = clamp(lx, -v.hx, v.hx), cz = clamp(lz, -v.hz, v.hz), ex = lx - cx, ez = lz - cz, d2 = ex * ex + ez * ez; if (d2 >= r * r) continue;
    if (d2 > 1e-6) { const d = Math.sqrt(d2); lx = cx + ex / d * r; lz = cz + ez / d * r; } else { const pxx = v.hx - Math.abs(lx), pzz = v.hz - Math.abs(lz); if (pxx < pzz) lx = Math.sign(lx || 1) * (v.hx + r); else lz = Math.sign(lz || 1) * (v.hz + r); }
    p.x = v.pos.x + lx * co + lz * si; p.z = v.pos.z - lx * si + lz * co; }
  for (const b of boxesNear(p.x, p.z, r)) { if (b.ray || yMin > b.h - 0.3 || (b.y0 != null && yMin + 1.6 < b.y0)) continue; const cx = clamp(p.x, b.x0, b.x1), cz = clamp(p.z, b.z0, b.z1); const dx = p.x - cx, dz = p.z - cz, d2 = dx * dx + dz * dz;
    if (d2 < r * r) { if (d2 > 1e-6) { const d = Math.sqrt(d2); p.x = cx + dx / d * r; p.z = cz + dz / d * r; } else { const l = p.x - b.x0, rr = b.x1 - p.x, t = p.z - b.z0, bb = b.z1 - p.z, m = Math.min(l, rr, t, bb); if (m === l) p.x = b.x0 - r; else if (m === rr) p.x = b.x1 + r; else if (m === t) p.z = b.z0 - r; else p.z = b.z1 + r; } } }
  p.x = clamp(p.x, -HALF + 1, HALF - 1); p.z = clamp(p.z, -HALF + 1, HALF - 1);
}
let _rs = 0;
function rayBoxes(o, d, maxT) { // ilk engel mesafesi (ızgara hücreleri boyunca)
  let best = maxT, hitB = null; const st = ++_rs;
  let gx = Math.floor(o.x / BG), gz = Math.floor(o.z / BG); const sx = d.x > 0 ? 1 : -1, sz = d.z > 0 ? 1 : -1, adx = Math.abs(d.x), adz = Math.abs(d.z);
  const tdx = adx > 1e-9 ? BG / adx : Infinity, tdz = adz > 1e-9 ? BG / adz : Infinity; let tmx = adx > 1e-9 ? (sx > 0 ? (gx + 1) * BG - o.x : o.x - gx * BG) / adx : Infinity, tmz = adz > 1e-9 ? (sz > 0 ? (gz + 1) * BG - o.z : o.z - gz * BG) / adz : Infinity, tc = 0;
  for (let it = 0; it < 64 && tc <= best; it++) { const cell = bgrid.get(gx * 1000 + gz);
  if (cell) for (const b of cell) { if (b._rs === st) continue; b._rs = st; let t0 = 0, t1 = best;
    for (const [oo, dd, lo, hi] of [[o.x, d.x, b.x0, b.x1], [o.z, d.z, b.z0, b.z1], [o.y, d.y, b.y0 ?? -1, b.h]]) { if (Math.abs(dd) < 1e-8) { if (oo < lo || oo > hi) { t0 = 1; t1 = 0; break; } } else { let a = (lo - oo) / dd, c = (hi - oo) / dd; if (a > c) [a, c] = [c, a]; t0 = Math.max(t0, a); t1 = Math.min(t1, c); if (t0 > t1) break; } }
    if (t0 <= t1 && t0 < best) { best = t0; hitB = b; } }
  if (tmx < tmz) { tc = tmx; tmx += tdx; gx += sx; } else { tc = tmz; tmz += tdz; gz += sz; } }
  if (d.y < 0) { const tg = -o.y / d.y; if (tg < best) { best = tg; hitB = { mat: 'toprak' }; } }
  return { t: best, b: hitB };
}
function los(a, b) { const d = new V3().subVectors(b, a), L = d.length(); d.divideScalar(L); return rayBoxes(a, d, L).t >= L - 0.3; }

// ------------------------------------------------------------------ efektler
const fx = [];
const tracerM = new THREE.LineBasicMaterial({ color: 0xffe2a0, transparent: true, opacity: 0.9 });
function tracer(a, b) { const g = new THREE.BufferGeometry().setFromPoints([a.clone(), b.clone()]); const l = new THREE.Line(g, tracerM.clone()); scene.add(l); fx.push({ o: l, t: 0.07, kind: 'line' }); }
const flashTex = canvasTex(64, 64, (g, w, h) => { const gr = g.createRadialGradient(32, 32, 0, 32, 32, 32); gr.addColorStop(0, 'rgba(255,240,200,1)'); gr.addColorStop(0.3, 'rgba(255,170,60,.8)'); gr.addColorStop(1, 'rgba(255,120,0,0)'); g.fillStyle = gr; g.fillRect(0, 0, w, h); });
const smokeTex = canvasTex(64, 64, (g, w, h) => { const gr = g.createRadialGradient(32, 32, 0, 32, 32, 32); gr.addColorStop(0, 'rgba(120,115,110,.7)'); gr.addColorStop(1, 'rgba(120,115,110,0)'); g.fillStyle = gr; g.fillRect(0, 0, w, h); });
function sprite(tex, pos, size, life, opts = {}) { const s = new THREE.Sprite(new THREE.SpriteMaterial({ map: tex, transparent: true, depthWrite: false, blending: opts.add ? THREE.AdditiveBlending : THREE.NormalBlending, color: opts.color || 0xffffff, opacity: opts.op ?? 1 })); s.position.copy(pos); s.scale.setScalar(size); scene.add(s); fx.push({ o: s, t: life, life, kind: 'sprite', grow: opts.grow || 0, vy: opts.vy || 0, op: opts.op }); return s; }
const flashLight = new THREE.PointLight(0xffaa55, 0, 14, 2); scene.add(flashLight); let flashT = 0;
function muzzle(pos) { sprite(flashTex, pos, 0.55, 0.05, { add: true }); flashLight.position.copy(pos); flashLight.intensity = 6; flashT = 0.05; }
function impact(pos, mat) { const blood = mat === 'et'; for (let i = 0; i < (blood ? 3 : 2); i++) sprite(smokeTex, pos.clone().add(new V3(rand(-.1, .1), rand(0, .2), rand(-.1, .1))), blood ? 0.5 : 0.7, 0.5, { color: blood ? 0x8a0b0b : 0xb0a898, grow: 1.5, vy: 0.3 });
  play(blood ? 'carpma_et' : mat === 'metal' ? 'carpma_metal' : 'carpma_beton', pos, 0.5, rand(0.9, 1.15), 50); }
const shake = { t: 0, a: 0 };
function explosion(pos, radius, maxDmg, by) {
  play('patlama', pos, 1.3, rand(0.9, 1.05), 400);
  sprite(flashTex, pos.clone().add(new V3(0, 1, 0)), 9, 0.35, { add: true, grow: 6 });
  for (let i = 0; i < 10; i++) sprite(smokeTex, pos.clone().add(new V3(rand(-2, 2), rand(0.5, 2.5), rand(-2, 2))), rand(3, 5), rand(1.5, 3), { color: 0x4a4540, grow: 2, vy: 1.2 });
  flashLight.position.copy(pos).add(new V3(0, 2, 0)); flashLight.intensity = 40; flashLight.distance = 40; flashT = 0.25;
  const d = camera.position.distanceTo(pos); shake.t = 0.5; shake.a = Math.max(shake.a, clamp(1 - d / 60, 0, 1) * 0.5);
  const eye = pos.clone().add(new V3(0, 0.6, 0));
  for (const u of allUnits()) { if (!u.alive) continue; const up = u.pos.clone().add(new V3(0, 1, 0)), dist = up.distanceTo(eye); if (dist > radius) continue; if (!los(eye, up)) continue; u.damage(maxDmg * (1 - dist / radius) ** 1.2, by, eye, 'patlama'); }
  noise(pos, 200);
}
function updateFx(dt) {
  for (let i = fx.length - 1; i >= 0; i--) { const f = fx[i]; f.t -= dt;
    if (f.kind === 'sprite') { const k = f.t / f.life; f.o.material.opacity = clamp(k, 0, 1) * (f.op ?? 1); f.o.scale.multiplyScalar(1 + f.grow * dt); f.o.position.y += f.vy * dt; }
    if (f.t <= 0) { scene.remove(f.o); f.o.material?.dispose(); f.o.geometry?.dispose?.(); fx.splice(i, 1); } }
  if (flashT > 0) { flashT -= dt; if (flashT <= 0) { flashLight.intensity = 0; flashLight.distance = 14; } }
}

// ------------------------------------------------------------------ ses olayları (botlar duyar)
const noises = [];
function noise(pos, r) { noises.push({ pos: pos.clone(), r, t: performance.now() }); if (noises.length > 20) noises.shift(); }

// ------------------------------------------------------------------ birimler
const GUNS = { M416: { dmg: 24, rate: 0.085, mag: 30, spread: 0.012, snd: 'ates_m416', range: 220 }, AKM: { dmg: 31, rate: 0.1, mag: 30, spread: 0.018, snd: 'ates_akm', range: 200, kick: 1.35 },
  M1911: { dmg: 30, rate: 0.16, mag: 7, spread: 0.02, snd: 'ates_tabanca', range: 90, kick: 1.7, reload: 1.7, semi: true } }; // yarı otomatik tabanca: her dokunuşta bir mermi
const GUN_ID = ['M416', 'AKM', 'M1911']; // ağda silah numarası
const units = { bots: [], zombies: [] };
let player = null, dog = null;
function allUnits() { return [player, ...units.bots, ...units.zombies].filter(Boolean); }
class Unit {
  constructor(rig, team, hp) { this.rig = rig; this.pos = rig.root.position; this.team = team; this.hp = this.maxHp = hp; this.alive = true; this.yaw = 0; this.radius = 0.38; this.armor = 0; this.lastHit = 0; }
  damage(n, by, from, kind) {
    if (!this.alive) return 0;
    if (this.downed) { this.bleed -= n * 0.25; this.lastAttacker = by; return n; }
    if (this.armor > 0 && kind !== 'zombi') { const a = Math.min(this.armor, n * 0.5); this.armor -= a; n -= a; }
    this.hp -= n; this.lastHit = performance.now(); this.lastAttacker = by;
    if (this.onHit) this.onHit(n, by, from);
    if (this.hp <= 0) { this.hp = 0; this.alive = false; this.die(by, kind); }
    return n;
  }
  die(by, kind) { let c = this.deathClip || 'Death_Forward';
    // ölüm çeşitleri (kütüphane): patlamada geriye savrulma, kurşunda öne ya da arkaya düşme
    if (c === 'Death_Forward' && this.rig.clips.Death_Back) c = kind === 'patlama' || kind === 'bomba' ? 'Hit_Knockback' : Math.random() < 0.5 ? 'Death_Back' : 'Death_Forward';
    this.rig.play(c, 0.15, 1, true); }
}

// oyuncu
class Player extends Unit {
  constructor(rig) {
    super(rig, 'oyuncu', 100); this.vel = new V3(); this.pitch = -0.05; this.stance = 0; this.onGround = true; this.ammo = { M416: [30, 150], AKM: [30, 90], M1911: [7, 35] }; this.gun = 'M416';
    this.meds = 2; this.nades = 2; this.cool = 0; this.reload = 0; this.kills = 0; this.dmgDone = 0; this.zkills = 0; this.spawnT = performance.now(); this.fpp = false; this.state = 'air'; this.chute = false;
    this.deathClip = 'Death_Forward'; this.stepT = 0; this.vehicle = null; this.recoil = 0; this.helmet = { lvl: 1, dur: 100 }; rig.attachHelmet();
    this.scopes = ['demir', 'kirmizi']; this.scope = 'kirmizi'; this.auto = true; this.kick = 0; this.trigPrev = false; this.lean = 0; this.leanS = 0; this.knifeT = 0;
  }
  onHit(n, by, from) { $('vig').style.boxShadow = 'inset 0 0 140px rgba(200,20,20,.75)'; setTimeout(() => $('vig').style.boxShadow = 'inset 0 0 120px rgba(200,20,20,0)', 260);
    if (from) { const a = Math.atan2(from.x - this.pos.x, from.z - this.pos.z) - this.yaw; $('dmgDir').style.transform = `rotate(${-a + Math.PI}rad)`; $('dmgI').style.opacity = 1; clearTimeout(this._dt); this._dt = setTimeout(() => $('dmgI').style.opacity = 0, 500); }
    if (settings.vibrate && navigator.vibrate && n > 8) try { navigator.vibrate(40); } catch {} }
  die(by, kind) {
    // takımda ayakta bir arkadaş varsa önce yaralanır: 45 sn içinde kaldırılabilir
    if (!this.bledOut && NET.sq && [...NET.mates.values()].some(o => !o.dead && o.m?.g && !o.m.g.dn)) { this.alive = true; this.downed = true; this.hp = 0; this.bleed = 45; this.stance = 2; this.reload = 0; this.healT = 0; act = null; feed('Yaralandın! Takım arkadaşın seni kaldırabilir'); msg('YARALANDIN · arkadaşın seni kaldırsın', 3); updateHud(true); return; }
    this.downed = false; super.die(by, kind); setTimeout(() => endMatch(false), 2200); feed('Etkisiz hale getirildin'); }
}

// terörist botu
class Bot extends Unit {
  constructor(rig, diff) {
    super(rig, 'terorist', 100); this.diff = diff; this.state = 'devriye'; this.target = null; this.goal = null; this.ammo = 30; this.cool = rand(0, 1); this.think = 0; this.strafe = 0; this.burst = 0; this.missile = Math.random() < 0.15; this.missileT = rand(20, 40); this.seenT = 0; this.reloadT = 0; this.speedMul = rand(0.9, 1.1); this.react = 0; this.engT = 0; this.pref = rand(18, 34);
    rig.attachWeapon('AKM');
  }
  die(by, kind) { super.die(by, kind); this.rig.weapon && (this.rig.weapon.visible = false); if (by === player) { player.kills++; quest('kill', 1); feed(`${prof.name} → Terörist (${player.gun})`); hitMarker(true); }
    dropLoot(this.pos); setTimeout(() => { scene.remove(this.rig.root); }, 15000); checkWin(); }
  onHit(n, by, from) { const src = by && by.pos ? by.pos : from; if (by && by.alive) { if (this.state !== 'catisma') { this.react = rand(0.45, 0.9); this.engT = 0; } this.target = by; this.state = 'catisma'; this.seenT = 6; this.strafe = 0; } const hc = this.rig.clips.Hit_Front ? hitClip(this.pos, this.yaw, src) : 'Hit_React'; this.rig.play(hc, 0.08, 1.3, true); this.stagger = 0.35; }
}

// zombi
class Zombie extends Unit {
  constructor(rig, type) {
    const hp = type === 'guclu' ? 260 : type === 'kosan' ? 70 : 110; super(rig, 'zombi', hp); this.type = type; this.deathClip = 'Zombie_Death';
    this.speed = type === 'kosan' ? 4.6 : type === 'guclu' ? 1.6 : 1.1; this.atk = 0; this.groanT = rand(2, 8); this.target = null; this.think = 0;
    if (type === 'guclu') rig.root.scale.setScalar(1.18);
    rig.play('Zombie_Walk', 0.2, type === 'kosan' ? 2.1 : type === 'guclu' ? 0.9 : 0.8);
  }
  die(by) { super.die(); if (by === player) { player.zkills++; quest('zombi', 1); feed(`${prof.name} → Zombi`); hitMarker(true); } setTimeout(() => { scene.remove(this.rig.root); const i = units.zombies.indexOf(this); if (i >= 0) units.zombies.splice(i, 1); }, 6000); }
}

// ------------------------------------------------------------------ birinci şahıs nişan görünümü (silah + nişangâh modeli)
var vmScene = new THREE.Scene(), vmCam = new THREE.PerspectiveCamera(50, innerWidth / innerHeight, 0.01, 10); vmScene.environment = scene.environment;
vmScene.add(new THREE.HemisphereLight(0xfff0e0, 0x3a3530, 1.5)); { const l = new THREE.DirectionalLight(0xffe4c8, 2.2); l.position.set(1.5, 2, 1); vmScene.add(l); }
const VM = { on: false, root: new THREE.Group(), guns: {}, kick: 0, t: 0, flashT: 0 }; vmScene.add(VM.root);
const vmMat = new THREE.MeshStandardMaterial({ color: 0x1a1b1d, roughness: 0.5, metalness: 0.55 });
function rrect(path, x, y, w, h, r) { path.moveTo(x + r, y); path.lineTo(x + w - r, y); path.quadraticCurveTo(x + w, y, x + w, y + r); path.lineTo(x + w, y + h - r); path.quadraticCurveTo(x + w, y + h, x + w - r, y + h); path.lineTo(x + r, y + h); path.quadraticCurveTo(x, y + h, x, y + h - r); path.lineTo(x, y + r); path.quadraticCurveTo(x, y, x + r, y); return path; }
function makeRedDot() { const g = new THREE.Group(), sh = rrect(new THREE.Shape(), -0.032, -0.028, 0.064, 0.056, 0.014); sh.holes.push(rrect(new THREE.Path(), -0.026, -0.021, 0.052, 0.043, 0.009));
  const fr = new THREE.Mesh(new THREE.ExtrudeGeometry(sh, { depth: 0.014, bevelEnabled: true, bevelSize: 0.0015, bevelThickness: 0.0015, bevelSegments: 2 }), vmMat); fr.position.z = -0.007; g.add(fr);
  const base = new THREE.Mesh(new THREE.BoxGeometry(0.05, 0.014, 0.07), vmMat); base.position.set(0, -0.034, -0.02); g.add(base);
  const lens = new THREE.Mesh(new THREE.PlaneGeometry(0.052, 0.043), new THREE.MeshBasicMaterial({ color: 0x8fc8ff, transparent: true, opacity: 0.12, depthWrite: false })); g.add(lens);
  g.position.set(0, 0, -0.3); return g; }
function makeIron() { const g = new THREE.Group(); const rear = new THREE.Mesh(new THREE.TorusGeometry(0.0055, 0.0016, 8, 28), vmMat); rear.position.set(0, 0, -0.24); g.add(rear);
  const rb = new THREE.Mesh(new THREE.BoxGeometry(0.006, 0.014, 0.006), vmMat); rb.position.set(0, -0.0135, -0.24); g.add(rb);
  const post = new THREE.Mesh(new THREE.BoxGeometry(0.0022, 0.016, 0.003), vmMat); post.position.set(0, -0.008, -0.66); g.add(post);
  const hood = new THREE.Mesh(new THREE.TorusGeometry(0.012, 0.0018, 8, 24, Math.PI), vmMat); hood.position.set(0, -0.004, -0.66); g.add(hood);
  const fb = new THREE.Mesh(new THREE.BoxGeometry(0.008, 0.024, 0.008), vmMat); fb.position.set(0, -0.028, -0.66); g.add(fb); return g; }
function vmGun(name) { if (VM.guns[name]) return VM.guns[name]; const holder = new THREE.Group(), g = normalized(name, { shadow: false }); g.rotation.y = Math.PI; holder.add(g); g.updateMatrixWorld(true);
  const b = new THREE.Box3().setFromObject(g); g.position.set(-(b.min.x + b.max.x) / 2, -0.04 - b.max.y * 0.92, -0.1 - b.max.z);
  const pis = !!GUNS[name].semi; if (pis) { g.position.set(0, 0.001 - b.max.y, -0.37 - b.max.z); holder.userData.pis = { slide: [], mag: null }; // kendi gez-arpacığı ekran ortasına gelir
    g.traverse(o => { if (/^Pistol_(Slide|Slide4)$/.test(o.name)) holder.userData.pis.slide.push([o, o.position.x]); if (o.name.startsWith('Pistol_Magazine')) holder.userData.pis.mag = [o, o.position.clone()]; }); }
  g.traverse(o => { if (o.isMesh) { o.castShadow = o.receiveShadow = false; } });
  const fl = new THREE.Sprite(new THREE.SpriteMaterial({ map: flashTex, transparent: true, blending: THREE.AdditiveBlending, depthWrite: false })); fl.position.set(0, -0.045, -0.12 - (b.max.z - b.min.z)); fl.scale.setScalar(0.16); if (pis) { fl.position.set(0, -0.016, -0.39 - (b.max.z - b.min.z)); fl.scale.setScalar(0.12); } fl.visible = false; holder.add(fl);
  holder.userData.flash = fl; holder.userData.red = makeRedDot(); holder.userData.iron = makeIron(); holder.add(holder.userData.red, holder.userData.iron); VM.guns[name] = holder; return holder; }
function vmShot() { VM.slide = 1; VM.kick = Math.min(VM.kick + 0.016 * (GUNS[player.gun].semi ? 1.6 : 1), 0.045); VM.flashT = 0.05; }
function vmUpdate(dt) { const p = player, h = vmGun(p.gun); if (VM.gun !== h) { if (VM.gun) VM.root.remove(VM.gun); VM.root.add(h); VM.gun = h; }
  h.userData.red.visible = p.scope === 'kirmizi'; h.userData.iron.visible = p.scope === 'demir' && !h.userData.pis;
  VM.t += dt; VM.kick *= Math.exp(-dt * 13); VM.flashT -= dt; h.userData.flash.visible = VM.flashT > 0; if (VM.flashT > 0) h.userData.flash.material.rotation = Math.random() * 6;
  const mv = Math.hypot(joy.x + ((keys.KeyD ? 1 : 0) - (keys.KeyA ? 1 : 0)), joy.y + ((keys.KeyW ? 1 : 0) - (keys.KeyS ? 1 : 0))) > 0.1 ? 1 : 0;
  const hipW = adsOn() ? 0 : 1, spr = !adsOn() && !(p.reload > 0) && p.rig.curName === 'Rifle_Sprint' ? 1 : 0, run = !adsOn() && p.rig.curName === 'Run_F' ? 1 : 0; VM.run = (VM.run || 0) + (run - (VM.run || 0)) * (1 - Math.exp(-dt * 8)); VM.hip = VM.hip == null ? hipW : VM.hip + (hipW - VM.hip) * (1 - Math.exp(-dt * 12)); VM.spr = (VM.spr || 0) + (spr - (VM.spr || 0)) * (1 - Math.exp(-dt * 8)); const hp = VM.hip, sw = (hp * 2.2 + 1) * mv;
  if (hp > 0.5) { h.userData.red.visible = false; h.userData.iron.visible = false; }
  const hz = 7 + VM.run * 3 + VM.spr * 4, bx = 1 + VM.run * 2.5 + VM.spr * 5; VM.ph = (VM.ph || 0) + dt * hz;
  // şarjör: 0→1→0 eğri; silah yana yatar, sol el şarjöre gider, iner, geri gelir
  const rl = p.reload > 0 ? 1 - clamp(p.reload / (VM.rlT = Math.max(VM.rlT || 0, p.reload)), 0, 1) : (VM.rlT = 0); VM.rl = rl; const rk = p.reload > 0 ? Math.min(1, Math.sin(rl * Math.PI) * 1.8) : 0; VM.rk = (VM.rk || 0) + (rk - (VM.rk || 0)) * (1 - Math.exp(-dt * 14));
  _vq.setFromEuler(_ve.set(VM.kick * 1.1 - VM.spr * 0.3 - VM.run * 0.05 + VM.rk * 0.16, hp * 0.09 + VM.spr * 0.72 + VM.run * 0.08, VM.spr * 0.3 - VM.rk * 0.38, 'YXZ'));
  // dönüş kabzanın etrafında: silah koşarken ekrandan çıkmaz
  _vp.copy(VM_PIV).applyQuaternion(_vq).negate().add(VM_PIV);
  VM.root.position.set(Math.sin(VM.ph) * 0.0012 * sw * bx + hp * 0.105 - VM.spr * 0.03, Math.abs(Math.cos(VM.ph)) * -0.0014 * sw * bx - VM.kick * 0.25 - hp * 0.005 + VM.spr * 0.0, VM.kick - hp * 0.2 - VM.spr * 0.02).add(_vp);
  const pis = h.userData.pis; if (pis) { VM.root.position.x -= hp * 0.03; VM.root.position.y -= hp * 0.045; VM.root.position.z += hp * 0.08;
    // sürgü: her atışta geri gider; şarjör boşsa geride kilitli kalır
    const lock = p.ammo.M1911[0] <= 0 && !(p.reload > 0 && VM.rl > 0.8); VM.slide = lock ? 1 : (VM.slide || 0) * Math.exp(-dt * 22); for (const [o, x] of pis.slide) o.position.x = x - VM.slide * 0.036; }
  VM.root.quaternion.copy(_vq); vmArms(h); }
// birinci şahıs kolları: karakterin kendi modelinden yalnız kol/el üçgenleri, eller silahın kabza ve kundağında (iki kemikli IK)
const hpArm = () => VM.hip ?? 1;
const VM_PIV = new V3(0, -0.12, -0.38), _vq = new THREE.Quaternion(), _ve = new THREE.Euler(), _vp = new V3(), _vt = new V3();
function buildArms(ch) { const r = new Rig(ch, CLIPS); r.play('Rifle_Hold'); r.mixer.update(0.01);
  const keep = /^(Left|Right)_(LowerArm|Hand|Thumb|Index|Middle|Ring|Pinky)/;
  r.model.traverse(o => { if (!o.isSkinnedMesh) { if (o.isMesh) o.visible = false; return; } const g = o.geometry, si = g.attributes.skinIndex, sw = g.attributes.skinWeight, ok = o.skeleton.bones.map(b => keep.test(b.name)), n = si.count, v = new Uint8Array(n);
    for (let i = 0; i < n; i++) { let t = 0; for (let k = 0; k < 4; k++) if (ok[si.getComponent(i, k)]) t += sw.getComponent(i, k); v[i] = t > 0.5 ? 1 : 0; }
    const ix = g.index, m = ix ? ix.count : n, out = []; for (let i = 0; i < m; i += 3) { const a = ix ? ix.getX(i) : i, b = ix ? ix.getX(i + 1) : i + 1, c = ix ? ix.getX(i + 2) : i + 2; if (v[a] && v[b] && v[c]) out.push(a, b, c); }
    const ng = new THREE.BufferGeometry(); for (const k in g.attributes) ng.setAttribute(k, g.attributes[k]); ng.setIndex(out); o.geometry = ng; o.castShadow = o.receiveShadow = false; });
  r.mag = new THREE.Mesh(new THREE.BoxGeometry(0.026, 0.15, 0.06), vmMat); r.mag.rotation.x = 0.15; r.mag.visible = false;
  r.root.rotation.y = Math.PI - 0.5; r.pose0 = Object.values(r.bones).map(b => [b, b.quaternion.clone()]); return r; }
function vmArms(h) { const p = player, ch = p.rig === undefined ? 'Erkek' : (prof.char === 'Askim' ? 'Askim' : 'Erkek');
  if (VM.armsCh !== ch) { if (VM.arms) vmScene.remove(VM.arms.root); VM.arms = buildArms(ch); VM.armsCh = ch; vmScene.add(VM.arms.root); }
  const r = VM.arms, w = h.children[0], P = p.rig; if (!P.gripR) return; r.gripR = P.gripR; r.grip = P.grip; r.side = P.side; r.pistol = P.pistol;
  for (const [b, q] of r.pose0) b.quaternion.copy(q);
  VM.root.updateMatrixWorld(true); const C = r.bones.UpperChest || r.bones.Chest;
  // gövde silahla dönmez: göğüs kameranın altında durur, sol omuz önde; eller silahı izler
  _vt.set(hpArm() * 0.05 - 0.02, -0.43, 0.02 - hpArm() * 0.24); if (r.pistol) _vt.set(hpArm() * 0.04, -0.5, -0.1 - hpArm() * 0.06);
  r.root.position.set(0, 0, 0); r.root.updateMatrixWorld(true); C.getWorldPosition(_vp); r.root.position.subVectors(_vt, _vp); r.root.updateMatrixWorld(true);
  const m = VM.rk || 0, dn = m * Math.max(0, Math.sin((VM.rl || 0) * Math.PI * 2 - 0.6)) * 0.13; // şarjör çıkarma/takma
  const pis = h.userData.pis; r.magHand = m > 0.5;
  if (pis) { r.mag.visible = false; if (pis.mag) { const [o, o0] = pis.mag; o.position.set(o0.x - dn * 0.36, o0.y - dn, o0.z); } // tabancanın kendi şarjörü kabza ekseninde çıkar, sol elle yenisi takılır
    for (let k = 0; k < 2; k++) { armIK(r, 'Right', w.localToWorld(rightWrist(r, _h1))); _h1.copy(r.grip); _h1.lerp(_vt.set(-r.side * 0.035, -0.045 - dn, -0.15 - dn * 0.36), m); armIK(r, 'Left', w.localToWorld(_h1)); } }
  else for (let k = 0; k < 2; k++) { armIK(r, 'Right', w.localToWorld(rightWrist(r, _h1))); _h1.copy(r.grip); _h1.z += (r.gripR.z + 0.13 - r.grip.z) * m; _h1.y -= 0.07 * m + dn; if (k === 1) { const mg = r.mag; mg.visible = m > 0.5 && dn > 0.01; if (mg.parent !== w) w.add(mg); mg.position.set(_h1.x, _h1.y + 0.03, _h1.z); } armIK(r, 'Left', w.localToWorld(_h1)); }
  elbowPole(r, 'Right'); elbowPole(r, 'Left');
  rightPalm(r, w);
  leftPalm(r, w); }

// ------------------------------------------------------------------ silah
const _o = new V3(), _d = new V3(), _t = new V3();
function rayUnit(u, origin, dir, best) { // dikey silindir kesişimi
  const top = u.stance === 2 ? 0.5 : u.stance === 1 ? 1.2 : 1.75, oc = _t.subVectors(origin, u.pos);
  const a = dir.x * dir.x + dir.z * dir.z; if (a < 1e-8) return null; const b = 2 * (oc.x * dir.x + oc.z * dir.z), cc = oc.x * oc.x + oc.z * oc.z - (u.team === 'oyuncu' ? 0.16 : 0.27), disc = b * b - 4 * a * cc; if (disc < 0) return null;
  const t = (-b - Math.sqrt(disc)) / (2 * a); if (t < 0 || t > best) return null; const y = origin.y + dir.y * t - u.pos.y; if (y < 0 || y > top) return null; return { t, head: y > top - 0.28 }; }
// nişangâhın gösterdiği nokta (kamera ışını; duvarlar ve karakterler)
function crossPoint(maxT = 250) { const o = camera.position, d = camDir(), minT = o.distanceTo(player.pos) * 0.9; let best = rayBoxes(o, d, maxT).t;
  for (const u of allUnits()) { if (u === player || !u.alive) continue; const h = rayUnit(u, o, d, best); if (h && h.t > minT) best = h.t; }
  return o.clone().addScaledVector(d, Math.min(best, maxT)); }
function aimAssist(origin, dir) { if (settings.aimAssist === false) return dir; const lim = (TOUCH ? 0.045 : 0.025) * (adsOn() ? 0.6 : 1); let best = null, ba = lim;
  for (const u of allUnits()) { if (u === player || !u.alive || u.team === 'oyuncu') continue; const c = u.pos.clone().add(new V3(0, u.stance === 2 ? 0.3 : 1.15, 0)); const to = c.sub(origin); const L = to.length(); if (L > 160 || L < 1) continue; to.divideScalar(L);
    const a = Math.acos(clamp(to.dot(dir), -1, 1)); if (a < ba && los(origin, origin.clone().addScaledVector(to, L - 0.6))) { ba = a; best = to; } }
  return best ? dir.clone().lerp(best, 0.75).normalize() : dir; }
function spreadMul(p, moving) { const z = SCOPES[p.scope][1]; return (adsOn() ? (z >= 2 ? 0.14 : 0.3) : p.fpp ? 0.85 : 1) * (moving ? 1.6 : 1) * (p.stance ? 0.7 : 1) * (p.onGround ? 1 : 2.5) * (1 + p.recoil); }
function shoot(shooter, origin, dir, gun, spreadMul = 1, tracerFrom = null) {
  const g = GUNS[gun]; dir = dir.clone(); const sp = g.spread * spreadMul;
  dir.x += rand(-sp, sp); dir.y += rand(-sp, sp); dir.z += rand(-sp, sp); dir.normalize();
  const wb = rayBoxes(origin, dir, g.range); let best = wb.t, hitU = null, head = false;
  for (const u of allUnits()) { if (u === shooter || !u.alive || (shooter.team === u.team && u.team !== 'zombi')) continue; // takım içi hasar yok
    const h = rayUnit(u, origin, dir, best); if (h) { best = h.t; hitU = u; head = h.head; } }
  let helmetCut = 1;
  const end = origin.clone().addScaledVector(dir, best);
  if (shooter === player || origin.distanceTo(camera.position) < 170) tracer(tracerFrom || origin, end);
  if (hitU) { const dmg = g.dmg * (head ? 2.2 : 1) * (shooter.team === 'terorist' && hitU === player ? [0.15, 0.21, 0.3][settings.diff] : 1);
    let dd = dmg; if (head && hitU.helmet && hitU.helmet.dur > 0) { dd *= 1 - [0, 0.3, 0.4, 0.55][hitU.helmet.lvl]; hitU.helmet.dur = Math.max(0, hitU.helmet.dur - dmg * 0.6); if (hitU.helmet.dur <= 0 && hitU === player) msg('Kask kırıldı!', 1.5); }
    const done = hitU.damage(dd, shooter, origin, 'mermi'); impact(end, 'et'); if (shooter === player) { player.dmgDone += done; hitMarker(!hitU.alive); } }
  else if (best < g.range - 0.5) impact(end, wb.b?.mat === 'metal' ? 'metal' : 'beton');
  // mermi vızıltısı (oyuncunun yakınından geçerse)
  if (shooter !== player && player && player.alive) { const pc = player.pos.clone().add(new V3(0, 1.5, 0)); const t = clamp(_t.subVectors(pc, origin).dot(dir), 0, best); const cp = origin.clone().addScaledVector(dir, t); if (cp.distanceTo(pc) < 2.5 && !hitU) play('mermi_vizilti', cp, 0.6); }
  noise(origin, 150);
}
let hitTO = 0;
function hitMarker(kill) { const h = $('hit'); h.className = 'hit on' + (kill ? ' k' : ''); clearTimeout(hitTO); hitTO = setTimeout(() => h.className = 'hit', 140); }

// el bombası
const nades = [];
const nadeM = new THREE.MeshStandardMaterial({ color: 0x3b4a2c, roughness: 0.6 });
function throwNade(from, dir, by) { const m = new THREE.Mesh(new THREE.SphereGeometry(0.09, 8, 6), nadeM); m.position.copy(from); m.castShadow = true; scene.add(m); nades.push({ m, v: dir.clone().multiplyScalar(17).add(new V3(0, 5, 0)), t: 3.2, by }); }
function updateNades(dt) {
  for (let i = nades.length - 1; i >= 0; i--) { const n = nades[i]; n.v.y -= 9.8 * dt; const p = n.m.position, prev = p.clone(); p.addScaledVector(n.v, dt);
    if (p.y < 0.09) { p.y = 0.09; if (n.v.y < -1.5) play('bomba_sekme', p, 0.6); n.v.y *= -0.38; n.v.x *= 0.7; n.v.z *= 0.7; }
    for (const b of boxes) if (p.y < b.h && p.x > b.x0 && p.x < b.x1 && p.z > b.z0 && p.z < b.z1) { if (prev.x <= b.x0 || prev.x >= b.x1) n.v.x *= -0.45; else n.v.z *= -0.45; p.copy(prev); play('bomba_sekme', p, 0.6); break; }
    n.t -= dt; if (n.t <= 0) { scene.remove(n.m); nades.splice(i, 1); explosion(p.clone(), 8, 120, n.by); } }
}

// füze saldırısı (bazı botlar)
const missiles = [];
function missileStrike(at, by) {
  const ring = new THREE.Mesh(new THREE.RingGeometry(8.2, 9, 48), new THREE.MeshBasicMaterial({ color: 0xff2a1a, transparent: true, opacity: 0.8, side: THREE.DoubleSide, depthWrite: false }));
  ring.rotation.x = -Math.PI / 2; ring.position.set(at.x, 0.1, at.z); scene.add(ring);
  const disc = new THREE.Mesh(new THREE.CircleGeometry(8.2, 48), new THREE.MeshBasicMaterial({ color: 0xff2a1a, transparent: true, opacity: 0.18, depthWrite: false })); disc.rotation.x = -Math.PI / 2; disc.position.copy(ring.position); scene.add(disc);
  missiles.push({ ring, disc, t: 5, pos: new V3(at.x, 0, at.z), by, whistle: false });
}
function updateMissiles(dt) {
  let warn = false;
  for (let i = missiles.length - 1; i >= 0; i--) { const m = missiles[i]; m.t -= dt; m.ring.material.opacity = 0.5 + 0.5 * Math.sin(m.t * 12);
    if (player && player.pos.distanceTo(m.pos) < 11) warn = true;
    if (m.t < 1.4 && !m.whistle) { m.whistle = true; play('fuze_islik', m.pos.clone().add(new V3(0, 30, 0)), 1, 1, 300); }
    if (m.t <= 0) { scene.remove(m.ring, m.disc); missiles.splice(i, 1); explosion(m.pos, 9, 95, m.by); } }
  const w = $('warn'); if (warn && w.style.display !== 'block') play('uyari', null, 0.35); w.style.display = warn ? 'block' : 'none';
}

// yağma
const loot = [];
const LOOT_T = { med: ['İlk yardım çantası', 0xd23b3b], ammo: ['Mermi kutusu', 0xc9a33a], nade: ['El bombası', 0x4b6b2e], armor: ['Zırh (Sv.2)', 0x3d6fb3], helmet2: ['Kask Sv.2', 0x6b6f45], helmet3: ['Kask Sv.3', 0x2f3a2a], x2: ['2x dürbün', 0x1e2a33], x3: ['3x dürbün', 0x1e2a33], x4: ['4x dürbün', 0x1e2a33], x6: ['6x dürbün', 0x1e2a33], x8: ['8x dürbün', 0x1e2a33] };
function spawnLoot(kind, x, z, y = 0) { const m = new THREE.Mesh(new THREE.BoxGeometry(0.5, 0.32, 0.4), new THREE.MeshStandardMaterial({ color: LOOT_T[kind][1], emissive: LOOT_T[kind][1], emissiveIntensity: 0.25 })); m.position.set(x, y + 0.2, z); m.castShadow = true; scene.add(m); loot.push({ m, kind }); }
function dropLoot(p) { if (Math.random() < 0.7) spawnLoot(Math.random() < 0.5 ? 'ammo' : 'med', p.x + rand(-0.6, 0.6), p.z + rand(-0.6, 0.6), p.y || 0); }
function updateLoot(dt) {
  let near = null; for (const l of loot) { l.m.rotation.y += dt; if (player.alive && l.m.position.distanceTo(player.pos) < 2.2) near = l; }
  const pk = $('pick'); if (near) { pk.style.display = 'block'; pk.textContent = (settings.autoPick ? 'Alındı: ' : 'AL (F): ') + LOOT_T[near.kind][0]; if ((settings.autoPick && !(near.kind.startsWith('helmet') && !settings.autoHelmet)) || keys.KeyF) pickUp(near); } else pk.style.display = 'none';
}
function pickUp(l) { const p = player; if (l.kind === 'med') p.meds++; if (l.kind === 'ammo') { p.ammo.M416[1] += 60; p.ammo.AKM[1] += 45; p.ammo.M1911[1] += 14; } if (l.kind === 'nade') p.nades++; if (l.kind === 'armor') p.armor = 50;
  if (l.kind.startsWith('helmet')) { const lv = +l.kind.slice(-1); if (lv <= p.helmet.lvl && p.helmet.dur > 0) { if (!keys.KeyF) return; } p.helmet = { lvl: lv, dur: 100 }; msg('Kask Sv.' + lv + ' takıldı' + (settings.hideHelmet ? ' (gizli)' : ''), 1.6); }
  if (l.kind[0] === 'x') { if (p.scopes.includes(l.kind)) { if (!keys.KeyF) return; } else { p.scopes.push(l.kind); setScope(l.kind); msg(SCOPES[l.kind][0] + (GUNS[p.gun].semi ? ' alındı · tüfeğe takıldı' : ' takıldı · DÜRBÜN ile değiştir'), 2); } }
  scene.remove(l.m); loot.splice(loot.indexOf(l), 1); play('esya_al', null, 0.6); if (p.rig.clips.Pickup && p.state === 'ground' && !p.vehicle && !(p.animLock > 0) && p.curSpeed < 0.1) { p.rig.play('Pickup', 0.12, 1.6, true); p.animLock = 0.55; }; updateHud(true); }

// ------------------------------------------------------------------ araçlar
const vehicles = [];
class Vehicle {
  constructor(name, x, z, yaw) { this.root = normalized(name); this.root.position.set(x, 0, z); this.root.rotation.y = yaw; scene.add(this.root); this.name = name; this.speed = 0; this.yaw = yaw; this.hp = 600; this.snd = null;
    const s = this.root.userData.size; this.len = Math.max(s.x, s.z); this.wid = Math.min(s.x, s.z); this.engine = name === 'AskeriKamyon' ? 'kamyon_motor' : 'zirhli_motor'; this.max = name === 'AskeriKamyon' ? 19 : 23;
    this.lengthAxisZ = s.z >= s.x; this.hx = s.x / 2 * 0.92; this.hz = s.z / 2 * 0.92; this.hgt = s.y; }
  get pos() { return this.root.position; }
}
function updateVehicle(v, dt, inp) {
  const acc = inp.y * 9 - Math.sign(v.speed) * 2.2 - v.speed * 0.25; v.speed = clamp(v.speed + acc * dt, -6, v.max);
  if (inp.brake) v.speed *= 1 - 3 * dt;
  v.yaw -= inp.x * dt * clamp(Math.abs(v.speed) / 6, 0, 1) * 1.2 * Math.sign(v.speed || 1);
  const f = new V3(Math.sin(v.yaw), 0, Math.cos(v.yaw)); const np = v.pos.clone().addScaledVector(f, v.speed * dt);
  const test = np.clone(); collide(test, v.wid * 0.55, 0, v); if (test.distanceTo(np) > 0.05) { if (Math.abs(v.speed) > 7) { play('carpma', v.pos, Math.min(1, Math.abs(v.speed) / 20)); shake.t = 0.3; shake.a = 0.25; } v.speed *= -0.25; } else v.pos.copy(np);
  v.root.rotation.y = v.yaw + (v.lengthAxisZ ? 0 : Math.PI / 2);
  if (Math.abs(v.speed) > 6) for (const u of [...units.bots, ...units.zombies]) if (u.alive && u.pos.distanceTo(v.pos) < v.wid * 0.7 + 0.6) u.damage(200, player, v.pos, 'arac');
  if (!v.snd) v.snd = loop(v.engine, 0.5); v.snd?.set(v.pos, 0.35 + Math.abs(v.speed) / v.max * 0.45, 0.7 + Math.abs(v.speed) / v.max * 0.8);
}

// ------------------------------------------------------------------ giriş
const keys = {}; let mouseDown = false, aimHeld = false;
addEventListener('keydown', e => { keys[e.code] = true; if (state !== 'game' || editing) return;
  if (e.code === 'KeyR') reloadGun(); if (e.code === 'KeyC') setStance(player.stance === 1 ? 0 : 1); if (e.code === 'KeyZ') setStance(player.stance === 2 ? 0 : 2);
  if (e.code === 'Digit1') switchGun('M416'); if (e.code === 'Digit2') switchGun('AKM'); if (e.code === 'Digit3') switchGun('M1911'); if (e.code === 'KeyG') nade(); if (e.code === 'KeyH') useMed(); if (e.code === 'KeyF') { if (!startAct()) useVehicle(); } if (e.code === 'KeyX') holster(); if (e.code === 'KeyQ') leanTo(-1); if (e.code === 'KeyE') leanTo(1); if (e.code === 'KeyK') knife(); if (e.code === 'Tab') { e.preventDefault(); openBag(); }
  if (e.code === 'KeyV') player.fpp = !player.fpp; if (e.code === 'KeyL') toggleLight(); if (e.code === 'KeyN') toggleNvg(); if (e.code === 'Space') jump(); if (e.code === 'KeyM') toggleMap(); if (e.code === 'KeyB') cycleScope(); if (e.code === 'KeyT') toggleFireMode(); if (e.code === 'Escape') openPause(); });
addEventListener('keyup', e => keys[e.code] = false);
canvas.addEventListener('mousedown', e => { if (state !== 'game' || TOUCH) return; if (document.pointerLockElement !== canvas) { canvas.requestPointerLock?.()?.catch?.(() => {}); return; } if (e.button === 0) mouseDown = true; if (e.button === 2) aimHeld = true; });
addEventListener('mouseup', e => { if (e.button === 0) mouseDown = false; if (e.button === 2) aimHeld = false; });
addEventListener('contextmenu', e => e.preventDefault());
addEventListener('mousemove', e => { if (state === 'game' && document.pointerLockElement === canvas) look(e.movementX, e.movementY, 0.0022); });
function adsOn() { return !!(player && aimHeld && player.alive && player.state === 'ground' && !player.vehicle); }
function sensNow() { const sx = settings.sx, fp = player.fpp, firing = mouseDown || btnHeld.fire;
  if (adsOn()) { const v = sx[player.scope] || sx.kirmizi; return (firing ? v[1] : v[0]) / 100 * (camera.fov / settings.fov); }
  return (firing ? (fp ? sx.fppOmuz : sx.tppOmuz) : (fp ? sx.fpp : sx.tpp)) / 100; }
function look(dx, dy, k) { if (!player || editing) return; const s = sensNow() * k; player.yaw -= dx * s; player.pitch = clamp(player.pitch - dy * s * settings.vertMul * (settings.invert ? -1 : 1), -1.2, 1.0); }
// dokunmatik
const joy = { id: null, x: 0, y: 0, cx: 0, cy: 0, auto: false };
const lookT = { id: null, x: 0, y: 0 }, lookTs = new Map();
const btnHeld = {};
function bindTouch() {
  const J = $('joy'), K = $('joyK');
  for (const ev of ['gesturestart', 'gesturechange', 'gestureend']) document.addEventListener(ev, e => e.preventDefault(), { passive: false });
  J.addEventListener('touchstart', e => { if (joy.id != null) return; const t = e.changedTouches[0]; joy.id = t.identifier; const r = J.getBoundingClientRect(); joy.cx = r.left + r.width / 2; joy.cy = r.top + r.height / 2; e.preventDefault(); }, { passive: false });
  $('look').addEventListener('touchstart', e => { for (const t of e.changedTouches) lookTs.set(t.identifier, { x: t.clientX, y: t.clientY }); e.preventDefault(); }, { passive: false });
  addEventListener('touchmove', e => { for (const t of e.changedTouches) {
    if (t.identifier === joy.id) { let dx = t.clientX - joy.cx, dy = t.clientY - joy.cy; const L = Math.hypot(dx, dy), m = 55; if (L > m) { dx *= m / L; dy *= m / L; } joy.x = dx / m; joy.y = -dy / m; K.style.transform = `translate(${dx}px,${dy}px)`; if (joy.y > 0.95 && L > 50) joy.sprint = true; else joy.sprint = false; }
    else { const L = lookTs.get(t.identifier); if (L) { look(t.clientX - L.x, t.clientY - L.y, 0.0048); L.x = t.clientX; L.y = t.clientY; } } } if (!e.target.closest?.('#pbox, .box, input, textarea')) e.preventDefault(); }, { passive: false });
  const endT = e => { for (const t of e.changedTouches) { if (t.identifier === joy.id) { joy.id = null; joy.x = joy.y = 0; joy.sprint = false; K.style.transform = ''; } lookTs.delete(t.identifier); } };
  addEventListener('touchend', endT); addEventListener('touchcancel', endT);
  const hold = (id, key, alsoLook) => { const b = $(id); b.addEventListener('touchstart', e => { btnHeld[key] = true; b.classList.add('on'); if (alsoLook) for (const t of e.changedTouches) lookTs.set(t.identifier, { x: t.clientX, y: t.clientY }); e.preventDefault(); e.stopPropagation(); }, { passive: false });
    const up = e => { if (e.touches && [...e.touches].some(t => t.target === b || b.contains(t.target))) return; btnHeld[key] = false; b.classList.remove('on'); e.preventDefault(); }; b.addEventListener('touchend', up, { passive: false }); b.addEventListener('touchcancel', up, { passive: false }); };
  hold('bFire', 'fire', true); hold('bFire2', 'fire', false);
  const tap = (id, fn) => $(id).addEventListener('touchstart', e => { fn(); e.preventDefault(); e.stopPropagation(); }, { passive: false });
  const bA = $('bAim'); bA.addEventListener('touchstart', e => { if (settings.aimMode === 'tut') aimHeld = true; else aimHeld = !aimHeld; bA.classList.toggle('on', aimHeld); e.preventDefault(); e.stopPropagation(); }, { passive: false });
  bA.addEventListener('touchend', e => { if (settings.aimMode === 'tut') { aimHeld = false; bA.classList.remove('on'); } e.preventDefault(); }, { passive: false });
  tap('bJump', jump); tap('bCrouch', () => setStance(player.stance === 1 ? 0 : 1)); tap('bProne', () => setStance(player.stance === 2 ? 0 : 2)); tap('bReload', reloadGun);
  tap('bNade', nade); tap('bUse', useVehicle); tap('bHol', () => holster()); tap('bAct', startAct); tap('bCam', () => player.fpp = !player.fpp); tap('bLight', toggleLight); tap('bNvg', () => toggleNvg()); tap('bChute', openChute);
  tap('bAuto', () => { joy.auto = !joy.auto; $('bAuto').classList.toggle('on', joy.auto); }); tap('bScope', cycleScope); tap('bLeanL', () => leanTo(-1)); tap('bLeanR', () => leanTo(1)); tap('bKnife', knife); tap('bBag', openBag);
}
for (const [id, g] of [['s1', 'M416'], ['s2', 'AKM'], ['s3', 'M1911']]) { const fn = e => { if (!player) return; if (e.target.closest('.fm') && player.gun === g && !player.holstered) toggleFireMode(); else if (player.gun === g && !player.holstered) holster(true); else switchGun(g); };
  $(id).addEventListener('click', fn); $(id).addEventListener('touchstart', e => { fn(e); e.preventDefault(); }, { passive: false }); }
for (const [id, fn] of [['sMed', () => useMed()], ['sNade', () => nade()], ['bSpk', () => { settings.muted = !settings.muted; saveSet(); applySettings(); }], ['bMic', () => msg('Sesli sohbet çevrim içi sunucu gerektirir; mikrofon açılmadı.', 2.5)]]) { $(id).addEventListener('click', fn); $(id).addEventListener('touchstart', e => { fn(); e.preventDefault(); }, { passive: false }); }
$('mm').addEventListener('click', toggleMap); $('mm').addEventListener('touchstart', e => { toggleMap(); e.preventDefault(); }, { passive: false });
$('fullmap').addEventListener('click', toggleMap); $('fullmap').addEventListener('touchstart', e => { toggleMap(); e.preventDefault(); }, { passive: false });
$('pauseBtn').addEventListener('click', openPause); $('pauseBtn').addEventListener('touchstart', e => { openPause(); e.preventDefault(); }, { passive: false });

function setStance(s) { if (!player.alive || player.vehicle || player.state !== 'ground') return; if (player.downed) return; player.stance = s; $('bCrouch').classList.toggle('on', s === 1); $('bProne').classList.toggle('on', s === 2); }
function jump() { if (player.state === 'air' && !player.chute) return openChute(); if (!player.onGround || player.vehicle || !player.alive || player.climb) return; if (player.stance) return setStance(0); if (player.downed) return;
  if (tryClimb(player)) return; player.vel.y = 5.2; player.onGround = false; }
// ------------------------------------------------------------------ tırmanma / engel aşma (PUBG gibi: zıplama tuşu)
// önde 0,5–2,3 m yüksekliğinde, üstü düz ve boş bir engel varsa karakter tırmanır. Hareketi kod yapar, klip (Climb_1m) süreye eşlenir.
function boxTopAt(x, z, y) { let g = -1; for (const b of boxesNear(x, z, 0)) { if (b.ray || x < b.x0 || x > b.x1 || z < b.z0 || z > b.z1) continue; if (b.h <= y + 0.45 && b.h > g && (b.y0 == null || b.y0 < b.h - 0.05)) g = b.h; } return g; }
function playerGround(p) { return Math.max(groundAt(p.pos.x, p.pos.z, p.pos.y), boxTopAt(p.pos.x, p.pos.z, p.pos.y)); }
function climbSpot(p) {
  const f = new V3(-Math.sin(p.yaw), 0, -Math.cos(p.yaw)), y = p.pos.y;
  for (let d = 0.45; d <= 1.25; d += 0.2) { const x = p.pos.x + f.x * d, z = p.pos.z + f.z * d;
    for (const b of boxesNear(x, z, 0)) { if (b.ray || x < b.x0 || x > b.x1 || z < b.z0 || z > b.z1) continue; const h = b.h - y; if (h < 0.5 || h > 2.3 || (b.y0 != null && b.y0 > y + 0.3)) continue;
      // iniş noktası: kenardan 0,35 m içeri, kutunun üstünde; orada daha yüksek engel olmamalı
      const lx = x + f.x * 0.35, lz = z + f.z * 0.35; if (lx < b.x0 || lx > b.x1 || lz < b.z0 || lz > b.z1) continue;
      let clear = true; for (const o of boxesNear(lx, lz, 0.35)) { if (o === b || o.ray) continue; if (lx > o.x0 - 0.32 && lx < o.x1 + 0.32 && lz > o.z0 - 0.32 && lz < o.z1 + 0.32 && o.h > b.h + 0.3 && (o.y0 == null || o.y0 < b.h + 1.7)) { clear = false; break; } }
      if (clear) return { to: new V3(lx, b.h, lz), h }; } }
  return null; }
function tryClimb(p) { if (p.stance !== 0 || !p.onGround || p.vehicle || p.state !== 'ground') return false; const c = climbSpot(p); if (!c) return false;
  p.climb = { from: p.pos.clone(), to: c.to, t: 0, dur: 0.55 + 0.6 * clamp((c.h - 0.5) / 1.8, 0, 1) }; p.vel.y = 0; p.reload = 0; play('adim_2', p.pos, 0.7, 0.8); return true; }
function updateClimb(p, dt) { const c = p.climb, r = p.rig; c.t += dt / c.dur; const t = Math.min(1, c.t);
  const up = smooth(clamp(t / 0.7, 0, 1)), fw = smooth(clamp((t - 0.55) / 0.45, 0, 1));
  p.pos.set(c.from.x + (c.to.x - c.from.x) * fw, c.from.y + (c.to.y - c.from.y) * up, c.from.z + (c.to.z - c.from.z) * fw);
  r.legYaw = 0; r.root.rotation.y = p.yaw + Math.PI; r.root.rotation.z = 0; r.play('Climb_1m', 0.08, (r.clips.Climb_1m?.duration || 0.667) / c.dur, true);
  if (t >= 1) { p.climb = null; p.onGround = true; p.vel.y = 0; p.landT = 0; } }
function smooth(x) { return x * x * (3 - 2 * x); }
function reloadGun() { if (player.downed || player.holstered) return; const a = player.ammo[player.gun]; if (player.reload > 0 || a[0] >= GUNS[player.gun].mag || a[1] <= 0) return; player.reload = GUNS[player.gun].reload || 2.2; play('sarjor_degistir', player.pos, 0.8, 2.2 / player.reload); }
function holster(on) { const p = player; if (!p || !p.alive || p.vehicle || p.state !== 'ground' || p.downed) return; on = on ?? !p.holstered; if (on === p.holstered) return; p.holstered = p.rig.holstered = on; p.reload = 0; if (!on) p.drawT = 0.35; play('esya_al', p.pos, 0.5, on ? 0.8 : 1.1); $('bHol')?.classList.toggle('on', on); msg(on ? 'Silah sırtta · daha hızlı koşarsın' : 'Silah elde', 1.2); updateHud(true); }
function switchGun(g) { if (player.holstered) { holster(false); if (g === player.gun) return; } if (g === player.gun || player.vehicle) return; const sc = curScope(player); player.gun = g; player.reload = 0; player.shotT = 0; player.rig.attachWeapon(g); setScope(sc); play('sarjor_degistir', player.pos, 0.3, 1.6); updateHud(true); }
// dürbünler tüfeğe takılır; tabancada kendi gez-arpacığı kullanılır, tüfeğe dönünce seçili dürbün geri gelir
function curScope(p) { return GUNS[p.gun].semi ? p.rifleScope || 'kirmizi' : p.scope; }
function setScope(k) { const p = player; p.rifleScope = k; p.scope = GUNS[p.gun].semi ? 'demir' : k; scopeBtn(); }
function nade() { if (player.downed || player.nades <= 0 || !player.alive || player.vehicle || player.state !== 'ground') return; player.nades--; const d = camDir(); throwNade(player.pos.clone().add(new V3(0, 1.6, 0)).addScaledVector(d, 0.6), d, player); player.rig.play('Grenade_Throw', 0.1, 1.3, true); player.animLock = 0.7; updateHud(true); }
function useMed() { if (player.downed || player.meds <= 0 || player.hp >= 100 || !player.alive) return; player.meds--; player.healT = 3; play('iyiles', null, 0.6); msg('İyileşiyor…', 2.5); updateHud(true);
  if (!player.vehicle && player.state === 'ground' && player.rig.clips.Heal_Use) { player.rig.play('Heal_Use', 0.15, 1, true); player.animLock = 1.6; } }
let flashlight = null, lightOn = false; var nvgOn = false; const nvgLight = new THREE.HemisphereLight(0xd8ffd8, 0x203020, 0); scene.add(nvgLight);
function toggleNvg(force) { const on = force === undefined ? !nvgOn : force; if (on && state !== 'game') return; nvgOn = on; $('nvg').classList.toggle('on', on); $('bNvg').classList.toggle('on', on); applyQuality(); if (force === undefined) { play('esya_al', null, 0.5, 1.6); msg(on ? 'Gece görüşü açık (N)' : 'Gece görüşü kapalı', 1); } }
function toggleLight() { lightOn = !lightOn; flashlight.intensity = lightOn ? 60 : 0; $('bLight').classList.toggle('on', lightOn); }
function openChute() { if (player.state !== 'air' || player.chute) return; player.chute = true; player.vel.y = -5; play('parasut_ac', null, 0.8); $('bChute').style.display = 'none'; chuteMesh.visible = true; }
function useVehicle() { if (player?.downed) return;
  if (!player.alive) return;
  if (player.vehicle) { const v = player.vehicle; const side = new V3(Math.cos(v.yaw), 0, -Math.sin(v.yaw)).multiplyScalar(v.wid * 0.7 + 0.8); player.pos.copy(v.pos).add(side); collide(player.pos, 0.4); player.vehicle = null; player.rig.root.visible = true; v.speed = 0; v.snd?.set(null, 0.15, 0.6); $('bUseT').textContent = 'BİN'; return; }
  const v = vehicles.find(v => v.pos.distanceTo(player.pos) < v.len * 0.6 + 1.5); if (!v) return msg('Yakında araç yok', 1.2);
  player.vehicle = v; player.lean = 0; player.rig.root.visible = false; $('bUseT').textContent = 'İN'; quest('arac', 1); msg('Sürüş: joystick/WASD · Fren: Space', 2.5);
}
function cycleScope() { if (!player) return; if (GUNS[player.gun].semi) return msg('Tabancaya dürbün takılmaz', 1.2); const i = player.scopes.indexOf(player.scope); player.scope = player.scopes[(i + 1) % player.scopes.length]; msg(SCOPES[player.scope][0], 1); scopeBtn(); }
function scopeBtn() { if (player) $('bScopeT').textContent = SCOPES[player.scope][2]; }
function updateFm() { for (const f of document.querySelectorAll('.ws .fm')) f.innerHTML = (player?.auto === false ? 'Tek' : 'Oto') + ' <span>&#x21E2;</span>'; }
function toggleFireMode() { if (!player) return; if (GUNS[player.gun].semi) return msg('Tabanca yalnız tek atış yapar', 1.2); player.auto = !player.auto; updateFm(); msg(player.auto ? 'Atış modu: otomatik' : 'Atış modu: tek atış', 1); }
function leanTo(d) { if (!player || player.vehicle || player.state !== 'ground' || !player.alive) return; player.lean = player.lean === d ? 0 : d; $('bLeanL').classList.toggle('on', player.lean === -1); $('bLeanR').classList.toggle('on', player.lean === 1); }
function knife() { const p = player; if (!p || !p.alive || p.downed || p.vehicle || p.state !== 'ground' || p.knifeT > 0) return; p.knifeT = 0.8; p.rig.play('Knife_Attack', 0.08, 1.4, true); p.animLock = 0.6; play('bicak', p.pos, 0.8);
  const f = new V3(-Math.sin(p.yaw), 0, -Math.cos(p.yaw)); let hit = null, bd = 2.3;
  for (const u of allUnits()) { if (u === p || !u.alive) continue; const d = new V3().subVectors(u.pos, p.pos); d.y = 0; const L = d.length(); if (L < bd && d.normalize().dot(f) > 0.45) { bd = L; hit = u; } }
  if (hit) { const done = hit.damage(60, p, p.pos, 'bicak'); p.dmgDone += done; impact(hit.pos.clone().add(new V3(0, 1.2, 0)), 'et'); hitMarker(!hit.alive); } }
function openBag() { const p = player; if (!p || state !== 'game') return; const r = () => { panel(`<h2>ÇANTA <button class="x">KAPAT</button></h2>
  <div class="grid"><div class="tile ${p.gun === 'M416' ? 'sel' : ''}"><b>M416</b>${p.ammo.M416[0]} / ${p.ammo.M416[1]} mermi</div><div class="tile ${p.gun === 'AKM' ? 'sel' : ''}"><b>AKM</b>${p.ammo.AKM[0]} / ${p.ammo.AKM[1]} mermi</div><div class="tile ${p.gun === 'M1911' ? 'sel' : ''}"><b>M1911 (tabanca)</b>${p.ammo.M1911[0]} / ${p.ammo.M1911[1]} mermi</div>
  <div class="tile"><b>İlk yardım × ${p.meds}</b><button data-bag="med" ${p.meds && p.hp < 100 ? '' : 'disabled'} style="margin-top:6px">KULLAN</button></div><div class="tile"><b>El bombası × ${p.nades}</b>Bomba butonuyla at</div>
  <div class="tile"><b>Kask Sv.${p.helmet.lvl}</b>Dayanıklılık ${Math.round(p.helmet.dur)}%${settings.hideHelmet ? ' · gizli' : ''}</div><div class="tile"><b>Zırh</b>${Math.round(p.armor * 2)}%</div></div>
  <h3 style="margin:14px 0 6px">Dürbünler</h3><div class="row">${p.scopes.map(k => `<button data-sc="${k}" class="${curScope(p) === k ? 'gold' : ''}">${SCOPES[k][0]}</button>`).join('')}</div><p><small>Çanta açıkken oyun devam eder.</small></p>`);
  for (const b of $('pbox').querySelectorAll('[data-sc]')) b.onclick = () => { setScope(b.dataset.sc); r(); };
  $('pbox').querySelector('[data-bag]')?.addEventListener('click', () => { useMed(); r(); }); }; r(); }
function camDir() { return new V3(0, 0, -1).applyQuaternion(camera.quaternion); }

// ------------------------------------------------------------------ oyun durumu
let state = 'load', clockH = 17.5, dayLen = 20 * 60, match = null, chuteMesh = null, plane = null, planeSnd = null, amb = {};
const DIFF = ['Kolay', 'Orta', 'Zor'];
function msg(t, s = 2) { const m = $('msg'); m.textContent = t; clearTimeout(m._t); m._t = setTimeout(() => m.textContent = '', s * 1000); }
function feed(t) { const f = $('feed'); const d = document.createElement('div'); d.textContent = t; f.prepend(d); setTimeout(() => d.remove(), 6000); while (f.children.length > 5) f.lastChild.remove(); }

async function startMatch() {
  state = 'loading'; showScr('load'); $('loadTxt').textContent = 'Şehir yükleniyor…';
  const total = 28e6; await loadSet(GAME_SET, 'oyun', b => { $('loadBar').style.width = clamp(b / total * 100, 0, 100) + '%'; });
  if (soundsLoading) await soundsLoading;
  clearLobby(); applyQuality(); sky.visible = true; if (worldBuilt) scene.add(worldGroup);
  if (!worldBuilt) { buildWorld(); worldGroup.traverse(o => { if (o.material && o.material.envMapIntensity !== undefined) o.material.envMapIntensity = 0.28; }); }
  CLIPS = clipsFrom('Erkek'); const ZC = clipsFrom('Zombi');
  // oyuncu
  const prig = new Rig(prof.char === 'Askim' ? 'Askim' : 'Erkek', CLIPS); scene.add(prig.root); prig.attachWeapon('M416');
  player = new Player(prig); player.ZC = ZC; player.fpp = settings.startCam === 'fpp';
  const sp = NET.spawn, si = NET.sq ? sqMembers().map(m => m.gid).sort().indexOf(NET.gid) : 0; NET.spawn = null;
  const sx = sp ? sp.x + si * 3 : rand(-330, 330), sz = sp ? sp.z + si * 2 : rand(-330, 330); player.pos.set(sx, location.hash === '#test' ? 0.5 : 190, sz); player.yaw = sp ? sp.y : rand(0, 6.28);
  // paraşüt
  chuteMesh = new THREE.Mesh(new THREE.SphereGeometry(2.4, 16, 8, 0, Math.PI * 2, 0, Math.PI / 2.6), new THREE.MeshStandardMaterial({ color: 0x8a9a5e, emissive: 0x1d2210, side: THREE.DoubleSide, roughness: 0.9 }));
  chuteMesh.scale.y = 0.5; chuteMesh.position.y = 4.0; chuteMesh.visible = false; prig.root.add(chuteMesh); prig.root.userData.chute = chuteMesh;
  // köpek
  dog = { rig: new Rig('Kopek', clipsFrom('Kopek')), barkT: 3, mode: 'Dog_Idle' }; dog.pos = dog.rig.root.position; dog.pos.set(sx + 2, 0, sz + 2); scene.add(dog.rig.root); dog.rig.play('Dog_Idle');
  // botlar
  units.bots = []; units.zombies = [];
  const realN = NET.sq ? sqMembers().length : 1, nBots = Math.max(8, (TOUCH ? 18 : 26) - (realN - 1) * 4); if (realN > 1) feed(`Takımda ${realN} gerçek oyuncu · düşman sayısı ${nBots}`);
  for (let i = 0; i < nBots; i++) { let x, z; do { x = rand(-HALF + 20, HALF - 20); z = rand(-HALF + 20, HALF - 20); } while (blocked(x, z, 1) || Math.hypot(x - sx, z - sz) < 60);
    spawnBotAt(x, z); }
  spawnHostages(sx, sz);
  // araçlar
  vehicles.length = 0;
  for (const [n, x, z, y] of [['ZirhliArac', sx + 8, sz - 6, 0.3], ['ZirhliArac', -100 + 4, 60, 0], ['AskeriKamyon', 100 - 4, -150, Math.PI], ['AskeriKamyon', -200 + 4, -40, 0], ['ZirhliArac', 0 + 4, 180, Math.PI], ['ZirhliArac', 300 + 4, -260, 0], ['AskeriKamyon', -300 - 4, 280, Math.PI], ['ZirhliArac', 400 - 4, 120, 0], ['AskeriKamyon', -400 + 4, -330, 0], ['ZirhliArac', 200 + 4, 360, Math.PI]]) {
    const p = new V3(x, 0, z); let tries = 0; while (blocked(p.x, p.z, 3) && tries++ < 30) { p.x += rand(-6, 6); p.z += rand(-6, 6); } vehicles.push(new Vehicle(n, p.x, p.z, y)); }
  // yağma
  for (const l of loot) scene.remove(l.m); loot.length = 0;
  for (const sp of HLOOT) if (Math.random() < 0.55) spawnLoot(['med', 'ammo', 'ammo', 'nade', 'armor', 'helmet2', 'helmet3', 'x2', 'x4', 'x6'][Math.random() * 10 | 0], sp[0], sp[2], sp[1]);
  for (let i = 0; i < 210; i++) { const x = rand(-HALF + 10, HALF - 10), z = rand(-HALF + 10, HALF - 10); if (blocked(x, z, 0.8)) continue; spawnLoot(['med', 'ammo', 'ammo', 'nade', 'armor', 'helmet2', 'helmet3', 'med', 'x2', 'x3', 'x4', 'x6', 'x8', 'x2', 'x4'][Math.random() * 15 | 0], x, z); }
  // nakliye uçağı geçişi
  plane = normalized('NakliyeUcagi'); plane.position.set(sx - 300 * Math.sin(player.yaw), 215, sz - 300 * Math.cos(player.yaw)); plane.rotation.y = player.yaw; scene.add(plane); plane.userData.dir = new V3(Math.sin(player.yaw), 0, Math.cos(player.yaw));
  planeSnd = loop('ucak_motor', 1.0);
  // fener
  flashlight = new THREE.SpotLight(0xfff2d8, 0, 45, 0.45, 0.5, 1.4); scene.add(flashlight, flashlight.target);
  amb.wind = loop('ruzgar', 0.18); amb.war = loop('uzak_savas', 0.14); amb.rain = loop('yagmur', 0); for (const k in amb) if (amb[k]) amb[k].amb = true;
  clockH = 9.0; match = { t: 0, rain: false, rainT: Infinity, flyT: rand(25, 45) }; clearFlyers(); player.state = 'air'; player.chute = false; $('bChute').style.display = TOUCH ? 'block' : 'none';
  rainInit();
  state = 'game'; showScr('hud'); scopeBtn(); updateFm(); $('bLeanL').classList.remove('on'); $('bLeanR').classList.remove('on'); updateHud(true); msg(TOUCH ? 'PARAŞÜT butonuna bas · joystick ile yönlen' : 'Space: paraşüt · WASD: yönlen · fareyi kilitlemek için tıkla', 5);
  $('tName').textContent = prof.name; clearMates(); NET.shots = 0; pubNow();
  if (location.hash === '#test') window.__sc = { VM, get player() { return player; }, get bots() { return units.bots; }, get cam() { return camera; }, hostages, flyers, boxes, get clock() { return clockH; }, spawnFlyer, startAct, get act() { return act; }, get match() { return match; }, vehicles, rayBoxes, collide, get settings() { return settings; }, enableGyro, get gstate() { return state; }, get editing() { return editing; }, groundAt, HOUSES, get houseObjs() { return HOBJ; }, hide(k, v) { worldGroup.traverse(o => { if (o.userData[k]) o.visible = v; }); }, stat() { const st = {}; worldGroup.traverse(o => { if (!o.isMesh) return; const k = o.userData.tripo || (o.userData.ev ? 'ev' : 'diger'); const t = (o.geometry.index ? o.geometry.index.count : o.geometry.attributes.position.count) / 3 * (o.count || 1); st[k] = (st[k] || 0) + Math.round(t); }); return st; }, get rinfo() { const ar = renderer.info.autoReset; renderer.info.autoReset = false; renderer.info.reset(); renderer.render(scene, camera); const r = { calls: renderer.info.render.calls, tri: renderer.info.render.triangles }; renderer.info.autoReset = ar; return r; } }; // yalnız yerel test
}

function spawnBotAt(x, z) { const r = new Rig('Tererist', CLIPS); r.root.position.set(x, 0, z); scene.add(r.root); const b = new Bot(r, settings.diff); b.yaw = rand(0, 6.28); r.play('Rifle_Hold'); units.bots.push(b); return b; }
// rehineler: binaların yanında tutulur, her birini 2 terörist bekler
const hostages = [];
function spawnHostages(sx, sz) {
  for (const h of hostages) scene.remove(h.rig.root); hostages.length = 0; let tries = 0;
  while (hostages.length < 4 && tries++ < 300) { const x = rand(-HALF + 40, HALF - 40), z = rand(-HALF + 40, HALF - 40); if (blocked(x, z, 1.5) || Math.hypot(x - sx, z - sz) < 90 || hostages.some(h => h.pos.distanceTo(new V3(x, 0, z)) < 150)) continue;
    if (!boxesNear(x, z, 14).some(b => b.h > 4)) continue; // bir binanın dibinde
    const r = new Rig('Erkek', CLIPS); r.root.position.set(x, 0, z); r.root.rotation.y = rand(0, 6.28); scene.add(r.root); r.play('Crouch_Idle'); const tg = nameTag('REHİNE'); tg.position.y = 1.6; r.root.add(tg);
    hostages.push({ rig: r, pos: r.root.position, state: 'tutsak', t: 0, tag: tg });
    for (let k = 0; k < 2; k++) { let gx = x, gz = z, n = 0; do { gx = x + rand(-8, 8); gz = z + rand(-8, 8); } while (blocked(gx, gz, 1) && n++ < 20); const b = spawnBotAt(gx, gz); b.guard = new V3(x, 0, z); } }
}
function rescueHostage(h) { h.state = 'kurtuldu'; h.tag.visible = false; h.t = 0; h.dir = new V3(Math.sin(player.yaw), 0, Math.cos(player.yaw)); h.rig.play('Run_F', 0.2); player.rescued = (player.rescued || 0) + 1; updateHud(true); feed('Rehine kurtarıldı (+150 XP)'); msg('Rehine kurtarıldı! Güvenli bölgeye kaçıyor', 2.5); play('iyiles', null, 0.5); }
function updateHostages(dt) {
  for (const h of hostages) { if (h.state === 'gitti') continue; const d = h.pos.distanceTo(camera.position);
    if (h.state === 'kurtuldu') { h.t += dt; h.pos.addScaledVector(h.dir, 4.6 * dt); const bx = h.pos.x, bz = h.pos.z; collide(h.pos, 0.35); if (Math.hypot(h.pos.x - bx, h.pos.z - bz) > 0.02) h.dir.applyAxisAngle(new V3(0, 1, 0), 0.9); h.rig.root.rotation.y = Math.atan2(h.dir.x, h.dir.z); if (h.t > 9) { scene.remove(h.rig.root); h.state = 'gitti'; } }
    if (d < 120) h.rig.mixer.update(dt); }
}
// takım arkadaşını kaldırma / rehine kurtarma (yakındayken KALDIR / KURTAR butonu)
let act = null, actCand = null;
function findAct() { const p = player; if (!p || !p.alive || p.downed || p.vehicle || p.state !== 'ground') return null;
  for (const o of NET.mates.values()) { const g = o.m?.g; if (g && g.dn && g.al && o.rig.root.position.distanceTo(p.pos) < 2.6) return { kind: 'rv', o, ad: 'KALDIR', dur: 4 }; }
  for (const h of hostages) if (h.state === 'tutsak' && h.pos.distanceTo(p.pos) < 2.4) return { kind: 'rh', h, ad: 'KURTAR', dur: 3 };
  return null; }
function startAct() { if (act || !actCand) return false; act = { ...actCand, t: 0, from: player.pos.clone() }; if (act.kind === 'rv') NET.rv = act.o.m.gid; if (player.stance === 0) setStance(1); return true; }
function updateAct(dt) {
  actCand = findAct(); const b = $('bAct');
  if (b) { const show = !!(actCand || act); b.style.display = show && !editing ? 'block' : 'none'; if (show) b.textContent = act ? `${act.ad} %${Math.min(100, Math.round(act.t / act.dur * 100))}` : actCand.ad + (TOUCH ? '' : ' (F)'); }
  if (!act) return; const p = player, tp = act.kind === 'rv' ? act.o.rig.root.position : act.h.pos;
  if (!p.alive || p.downed || p.pos.distanceTo(act.from) > 1.2 || tp.distanceTo(p.pos) > 3 || (act.kind === 'rv' && !act.o.m?.g?.dn) || (act.kind === 'rh' && act.h.state !== 'tutsak')) { act = null; NET.rv = null; msg('İptal edildi', 1.2); return; }
  act.t += dt; if (act.t < act.dur) return;
  if (act.kind === 'rv') { NET.rd = act.o.m.gid; NET.rt = Date.now(); NET.rv = null; setTimeout(() => { NET.rd = null; }, 3000); feed(`${act.o.m.n} kaldırıldı`); p.revives = (p.revives || 0) + 1; }
  else rescueHostage(act.h);
  act = null; }
function revivePlayer(by) { player.downed = false; player.hp = 30; feed(`${by} seni kaldırdı`); msg('Kaldırıldın! Ayağa kalk', 2); updateHud(true); }
// gökyüzünden geçen uçaklar
const flyers = [];
function spawnFlyer() { const n = Math.random() < 0.35 ? 2 : 1, a = rand(0, 6.28), d = new V3(Math.sin(a), 0, Math.cos(a)), side = new V3(d.z, 0, -d.x), off = rand(-220, 220), y = rand(125, 170);
  for (let i = 0; i < n; i++) { const m = normalized('NakliyeUcagi'); m.position.copy(player.pos).addScaledVector(d, -780 - i * 45).addScaledVector(side, off + i * 50); m.position.y = y + i * 8; m.rotation.y = a; scene.add(m); flyers.push({ m, d, life: 1560 / 82 + i, snd: i === 0 ? loop('ucak_motor', 0) : null }); } }
function updateFlyers(dt) { match.flyT -= dt; if (match.flyT <= 0 && player.state === 'ground') { match.flyT = rand(55, 110); spawnFlyer(); }
  for (let i = flyers.length - 1; i >= 0; i--) { const f = flyers[i]; f.m.position.addScaledVector(f.d, 82 * dt); f.life -= dt; f.snd?.set(f.m.position, 1.7, 1); if (f.life <= 0) { scene.remove(f.m); f.snd?.stop(); flyers.splice(i, 1); } } }
function clearFlyers() { for (const f of flyers) { scene.remove(f.m); f.snd?.stop(); } flyers.length = 0; }
function checkWin() { const alive = units.bots.filter(b => b.alive).length; if (alive === 0 && player.alive) setTimeout(() => endMatch(true), 1500); }
function endMatch(won) {
  if (state !== 'game') return; state = 'end'; document.exitPointerLock?.();
  const surv = (performance.now() - player.spawnT) / 1000, alive = units.bots.filter(b => b.alive).length, place = won ? 1 : alive + 1;
  const xp = Math.round(60 + (player.rescued || 0) * 150 + (player.revives || 0) * 60 + player.kills * 40 + player.zkills * 20 + player.dmgDone * 0.15 + surv * 0.4 + (won ? 300 : 0));
  addXp(xp); prof.matches++; prof.kills += player.kills; prof.wins += won ? 1 : 0; prof.dmg += Math.round(player.dmgDone); prof.time += Math.round(surv); prof.best = Math.max(prof.best, player.kills);
  quest('mac', 1); quest('hayat', Math.round(surv));
  prof.history.unshift({ d: new Date().toLocaleString('tr-TR'), place, kills: player.kills, z: player.zkills, dmg: Math.round(player.dmgDone), surv: Math.round(surv), xp, won }); prof.history = prof.history.slice(0, 20); saveProf();
  const m = Math.floor(surv / 60), s = Math.round(surv % 60);
  $('ebox').innerHTML = `<h2>${won ? 'ZAFER! SON CEPHE SENİN' : 'ETKİSİZ HALE GETİRİLDİN'}</h2><div class="big">#${place}</div><p>${units.bots.length + 1} oyuncu arasında</p>
  <div class="stat"><div><b>${player.kills}</b>Terörist</div><div><b>${player.zkills}</b>Zombi</div><div><b>${Math.round(player.dmgDone)}</b>Hasar</div><div><b>${m}:${String(s).padStart(2, '0')}</b>Hayatta kalma</div><div><b>+${xp}</b>XP</div></div>
  <div class="row" style="justify-content:center;margin-top:16px">${won ? '' : '<button id="specBtn">BOTU İZLE</button>'}<button class="gold" id="lobbyBtn">LOBİYE DÖN</button></div>`;
  $('end').classList.add('on');
  $('lobbyBtn').onclick = () => { $('end').classList.remove('on'); toLobby(); };
  if ($('specBtn')) $('specBtn').onclick = () => { $('end').classList.remove('on'); spectate(); };
}
let specIdx = 0, specOn = false;
function spectate() { specOn = true; state = 'spec'; showScr('hud'); msg('İzleme modu · dokun/tıkla: sonraki · ESC: maç sonu', 4); canvas.onclick = () => specIdx++; addEventListener('touchstart', specTap); }
function specTap(e) { if (state === 'spec' && e.target === $('look')) specIdx++; }
function toLobby() {
  state = 'lobby'; specOn = false; canvas.onclick = null; clearMates(); NET.sqRoom?.presence({ g: null, go: null }).catch(() => {}); setTimeout(pubNow, 50);
  for (const u of allUnits()) scene.remove(u.rig.root); for (const v of vehicles) { scene.remove(v.root); v.snd?.stop(); } vehicles.length = 0;
  if (dog) scene.remove(dog.rig.root); if (plane) scene.remove(plane); planeSnd?.stop(); clearFlyers(); for (const h of hostages) scene.remove(h.rig.root); hostages.length = 0; act = null; for (const k in amb) amb[k]?.stop(); for (const l of loot) scene.remove(l.m); loot.length = 0;
  for (const m of missiles) scene.remove(m.ring, m.disc); missiles.length = 0; for (const n of nades) scene.remove(n.m); nades.length = 0;
  if (flashlight) { scene.remove(flashlight, flashlight.target); } lightOn = false; toggleNvg(false); units.bots = []; units.zombies = []; player = null; dog = null;
  scene.remove(worldGroup); if (rain) rain.visible = false;
  buildLobby(); showScr('lobby'); refreshProfile(); applyQuality();
}

// ------------------------------------------------------------------ güncelleme
const clock = new THREE.Clock();
let lastFrame = 0, perfAcc = 0, perfN = 0;
function frame(now = 0) {
  requestAnimationFrame(frame);
  const cap = gfxCtx === 'lobi' ? settings.fpsL : settings.fpsS; if (cap < displayHz - 5 && now - lastFrame < 1000 / cap - 2) return; lastFrame = now;
  const dt = Math.min(clock.getDelta(), 0.05);
  if (settings.fpsMode === 'akilli' && state === 'game' && !editing) { perfAcc += dt; perfN++; if (perfN >= 180) { const fps = perfN / perfAcc; if (fps < Math.min(cap, displayHz) * 0.7 && settings.gfxS > 0) { settings.gfxS--; settings.gpref = 'ozel'; saveSet(); applyQuality(); } perfAcc = 0; perfN = 0; } }
  if (state === 'lobby') updateLobby(dt);
  else if ((state === 'game' || state === 'spec' || state === 'end') && !editing) updateGame(dt);
  renderer.render(scene, camera);
  if (VM.on && state === 'game' && player?.alive) { vmUpdate(dt); renderer.autoClear = false; renderer.clearDepth(); renderer.render(vmScene, vmCam); renderer.autoClear = true; }
}
const camOff = new V3(), camTarget = new V3();
function updateGame(dt) {
  match.t += dt; { const night = clockH >= 18.5 || clockH < 6; clockH = (clockH + dt * (night ? 11.5 / 420 : 12.5 / 780)) % 24; } updateSky(); // gündüz 13 dk, gece 7 dk
  if (player.alive) updatePlayer(dt);
  // botlar & zombiler
  for (const b of units.bots) updateBot(b, dt);
  updateZombies(dt);
  updateDog(dt); netTick(dt);
  for (const v of vehicles) if (v !== player.vehicle) { if (Math.abs(v.speed) > 0.1) updateVehicle(v, dt, { x: 0, y: 0, brake: true }); else v.snd?.set(v.pos, v.snd ? 0.12 : 0, 0.6); }
  updateNades(dt); updateMissiles(dt); updateFx(dt); if (player.alive) updateLoot(dt); updateFlyers(dt); updateHostages(dt); updateAct(dt);
  // uçak
  if (plane) { plane.position.addScaledVector(plane.userData.dir, 62 * dt); planeSnd?.set(plane.position, 1.1, 1); if (plane.position.distanceTo(player.pos) > 900) { scene.remove(plane); planeSnd?.stop(); plane = null; } }
  // mikserler: yakın ve görünür olanlar her kare, uzaktakiler seyrek
  const camP = camera.position;
  for (const u of allUnits()) { const d = u.pos.distanceTo(camP); u._mt = (u._mt || 0) + dt; const step = d < 40 ? 0 : d < 90 ? 0.05 : 0.15; if (d < 180 && u._mt >= step) { u.rig.mixer.update(u._mt); u._mt = 0; if (d < 60 && u.alive) leftHandIK(u.rig, u === player ? player.pitch : u.aimP || 0); } }
  if (dog) dog.rig.mixer.update(dt);
  updateCamera(dt); if (window.__sc?.camHook) window.__sc.camHook(camera, player, dt); updateListener(); updateRain(dt); updateShotRing();
  if (shake.t > 0) { shake.t -= dt; camera.position.add(new V3(rand(-1, 1), rand(-1, 1), rand(-1, 1)).multiplyScalar(shake.a * shake.t)); } else shake.a = 0;
  // fener ve ışıklar
  if (flashlight && player) { flashlight.position.copy(camera.position); flashlight.target.position.copy(camera.position).addScaledVector(camDir(), 10); }
  updateLamps(dt); for (const t of trees) t.rotation.z = Math.sin(match.t * 1.3 + t.userData.sway) * 0.04 * (match.rain ? 2.5 : 1);
  nvgLight.intensity = nvgOn ? 0.5 + 3.4 * darkness() : 0;
  updateHud(false);
  if (state === 'game' && keys.Escape) {}
}
function updatePlayer(dt) {
  const p = player, r = p.rig;
  if (p.healT > 0) { p.healT -= dt; p.hp = Math.min(100, p.hp + 17 * dt); }
  // giriş
  let mx = (keys.KeyD ? 1 : 0) - (keys.KeyA ? 1 : 0) + joy.x, my = (keys.KeyW ? 1 : 0) - (keys.KeyS ? 1 : 0) + joy.y;
  if (joy.auto && Math.abs(my) < 0.2 && Math.abs(mx) < 0.2) my = 1;
  const L = Math.hypot(mx, my); if (L > 1) { mx /= L; my /= L; }
  const sprint = (keys.ShiftLeft || joy.sprint || joy.auto) && my > 0.5 && !mouseDown && !btnHeld.fire && p.stance === 0 && !aimHeld && !p.downed, walkT = !sprint && L > 0.05 && (L < 0.55 || keys.AltLeft || keys.ControlLeft);
  if (p.vehicle) { updateVehicle(p.vehicle, dt, { x: mx, y: my, brake: keys.Space }); p.pos.copy(p.vehicle.pos); return; }
  const fwd = new V3(-Math.sin(p.yaw), 0, -Math.cos(p.yaw)), right = new V3(Math.cos(p.yaw), 0, -Math.sin(p.yaw));
  const move = new V3().addScaledVector(fwd, my).addScaledVector(right, mx);
  if (p.state === 'air') { // serbest düşüş / paraşüt
    const hs = p.chute ? 6 : 14; p.pos.addScaledVector(move, hs * dt); p.vel.y = p.chute ? Math.max(p.vel.y - 4 * dt, -5.5) + (my < -0.5 ? -2 * dt : 0) : Math.max(p.vel.y - 9.8 * dt, my > 0.5 ? -60 : -45);
    p.pos.y += p.vel.y * dt; if (!p.chute && p.pos.y < 70) openChute();
    r.play(p.chute ? 'Parachute' : 'Freefall', 0.4); r.root.rotation.y = p.yaw + Math.PI;
    if (p.chute) chuteMesh.rotation.z = Math.sin(match.t * 1.5) * 0.05 - mx * 0.25;
    const lg = groundAt(p.pos.x, p.pos.z, p.pos.y); if (p.pos.y <= lg) { p.pos.y = lg; p.state = 'ground'; p.chute = false; chuteMesh.visible = false; $('bChute').style.display = 'none'; collide(p.pos, 0.6, lg); play('adim_1', p.pos, 1); msg('İniş başarılı. Bütün teröristleri etkisiz hale getir!', 3.5); }
    return;
  }
  if (p.climb) { updateClimb(p, dt); return; }
  const H = p.holstered, speed = p.stance === 2 ? 1.05 : p.stance === 1 ? (walkT ? 1.5 : 2.5) : sprint ? (H ? 7.0 : 6.3) : aimHeld ? 2.3 : walkT ? 1.9 : (H ? 5.2 : 4.7) * (my < -0.3 ? 0.66 : 1); p.curSpeed = L > 0.05 ? speed : 0;
  if (L > 0.05) move.normalize(); p.pos.addScaledVector(move, L > 0.05 ? speed * dt : 0);
  { const gh = playerGround(p); p.vel.y -= 14 * dt; p.pos.y += p.vel.y * dt; if (p.pos.y <= gh || (p.onGround && p.vel.y <= 0 && p.pos.y - gh < 0.45)) { const vy = p.vel.y; if (vy < -11) p.damage(Math.min(60, (-vy - 11) * 9), null);
      if (!p.onGround && vy < -4 && p.alive && !p.downed) { // iniş: sert düşüşte yuvarlanma, normalde iniş klibi
        if (vy < -9 && p.stance === 0 && r.clips.Roll) { r.play('Roll', 0.06, 1.25, true); p.animLock = 0.75; } else if (r.clips.Jump_Land) { r.play('Jump_Land', 0.06, 1.4, true); p.animLock = 0.22; } }
      p.pos.y = gh; p.vel.y = 0; p.onGround = true; } else p.onGround = false; }
  collide(p.pos, p.radius, p.pos.y);
  // ayak sesleri
  if (L > 0.1 && p.onGround) { p.stepT -= dt * (sprint ? 2.6 : 1.8) * (p.stance ? 0.6 : 1); if (p.stepT <= 0) { p.stepT = 1; play(Math.random() < 0.5 ? 'adim_1' : 'adim_2', p.pos, sprint ? 0.55 : 0.3, rand(0.9, 1.1), 30); } }
  // karakter yönü: kamerayla aynı; eğilme (Q/E)
  if (sprint && p.lean) leanTo(p.lean); p.knifeT -= dt; p.leanS += (p.lean - p.leanS) * Math.min(1, dt * 10);
  { // bacak yönü: hareket yönüne (en çok 80°), geri giderken animasyon tersine oynar
    // yön klipleri (ileri/geri/sol/sağ mocap) varsa bacaklar yalnız kalan açı kadar döner; yoksa eski yöntem (geri = ters oynatma)
    let a = 0; p.moveBack = false; p.dirClip = null;
    if (L > 0.08 && p.stance !== 2 && !sprint) { const ang = Math.atan2(mx, my), base = p.stance === 1 ? 'Crouch_Walk' : 'Walk';
      if (r.clips[base + '_L']) { const run = p.stance === 0 && !(walkT || (mouseDown || btnHeld.fire) || aimHeld); const [c, rest] = dirClip(r.clips, base, ang, run); p.dirClip = run && c === 'Walk_F' ? 'Run_F' : c; a = clamp(rest, -1.4, 1.4); }
      else { a = ang; if (my < -0.15) { p.moveBack = true; a = Math.atan2(-mx, -my); } a = clamp(a, -1.4, 1.4); } }
    r.legYaw += (a - r.legYaw) * Math.min(1, dt * 9); }
  r.root.rotation.y = p.yaw + Math.PI - r.legYaw; r.root.rotation.z = p.leanS * 0.28;
  // ateş
  p.cool -= dt; p.recoil = Math.max(0, p.recoil - dt * 3);
  if (p.reload > 0) { p.reload -= dt; if (p.reload <= 0) { const a = p.ammo[p.gun], need = GUNS[p.gun].mag - a[0], take = Math.min(need, a[1]); a[0] += take; a[1] -= take; updateHud(true); } }
  if (p.downed) { p.stance = 2; p.bleed -= dt; msg(`YARALI · kaldırılmazsan ${Math.max(0, Math.ceil(p.bleed))} sn`, 0.4); if (p.bleed <= 0) { p.downed = false; p.bledOut = true; p.alive = false; p.die(p.lastAttacker); return; } }
  if (p.drawT > 0) p.drawT -= dt;
  if ((mouseDown || btnHeld.fire) && p.holstered) holster(false); // ateşe basınca silah ele alınır
  const trig = (mouseDown || btnHeld.fire) && !p.downed && !p.holstered && !(p.drawT > 0), firing = trig && p.reload <= 0, semi = GUNS[p.gun].semi, fireNow = firing && ((p.auto && !semi) || !p.trigPrev); if (p.shotT > 0) p.shotT -= dt; p.trigPrev = trig;
  if (!trig && p.kick > 0) { const rr = Math.min(p.kick, dt * 0.3); p.pitch -= rr; p.kick -= rr; } // geri tepme toparlanır
  const sm = spreadMul(p, L > 0.2); xhGap(GUNS[p.gun].spread * sm);
  if (fireNow && p.cool <= 0) { const a = p.ammo[p.gun]; if (a[0] <= 0) { play('bos_tetik', p.pos, 0.5); p.cool = 0.3; reloadGun(); }
    else { a[0]--; p.cool = GUNS[p.gun].rate; const mz = r.muzzleWorld(new V3()); muzzle(mz); const cd = camDir();
      let origin, dir; if (adsOn() || p.fpp) { origin = camera.position.clone(); dir = cd; } // nişan/FPP: tam ekran ortasına
      else { const tgt = crossPoint(); origin = p.pos.clone().add(new V3(0, p.stance === 2 ? 0.35 : p.stance === 1 ? 1.05 : 1.45, 0)); dir = tgt.sub(origin).normalize(); }
      dir = aimAssist(origin, dir); shoot(p, origin, dir, p.gun, sm, mz); NET.shots++;
      const kick = 0.011 * (adsOn() ? 0.55 : 1) * (GUNS[p.gun].kick || 1) * (p.stance ? 0.7 : 1);
      if (VM.on) vmShot(); if (semi) { p.shotT = 0.45; if (r.curName === 'Pistol_Fire') r.cur.time = 0; }
      play(GUNS[p.gun].snd, null, 0.75, rand(0.95, 1.05)); p.pitch = Math.min(1, p.pitch + kick); p.kick += kick; p.yaw += rand(-0.004, 0.004) * (adsOn() ? 0.5 : 1); p.recoil = Math.min(1.5, p.recoil + 0.15); updateHud(true); } }
  // animasyon
  if (p.animLock > 0) { p.animLock -= dt; return; }
  let clip = H ? 'Idle' : 'Rifle_Hold', sp = 1; const mv = L > 0.08;
  if (!p.onGround) clip = 'Jump_Air';
  else if (p.downed) clip = mv && r.clips.Downed_Crawl ? 'Downed_Crawl' : 'Prone_Idle';
  else if (act && act.kind === 'rv' && !mv && r.clips.Revive_Kneel) clip = 'Revive_Kneel';
  else if (p.stance === 2) clip = mv ? 'Prone_Crawl_F' : 'Prone_Idle';
  else if (p.stance === 1) clip = mv ? (p.dirClip || 'Crouch_Walk_F') : 'Crouch_Idle';
  else if (p.reload > 0 && !mv) clip = 'Reload_Rifle';
  else if (mv) clip = sprint ? (H ? (r.clips.Sprint_F ? 'Sprint_F' : 'Run_F') : 'Rifle_Sprint') : p.dirClip || ((walkT || firing || aimHeld) ? 'Walk_F' : 'Run_F');
  else if (semi ? p.shotT > 0 : firing) clip = 'Fire_Rifle';
  if (semi && !H) { const pc = { Rifle_Hold: 'Pistol_Hold', Fire_Rifle: 'Pistol_Fire', Reload_Rifle: 'Pistol_Reload' }[clip]; if (pc && r.clips[pc]) { clip = pc; if (pc === 'Pistol_Reload') sp = r.clips[pc].duration / GUNS[p.gun].reload; } }
  if (mv && p.onGround) { const ns = r.natSpeed(clip); if (ns > 0) sp = clamp(p.curSpeed / ns, 0.55, clip.startsWith('Crouch') ? 3.0 : 2.6); if (p.moveBack) sp = -sp; }
  r.carry = sprint ? 'depar' : 'nisan';
  r.play(clip, 0.18, sp);
}
function updateCamera(dt) {
  let target = player; VM.on = false;
  if (state === 'spec') { const alive = units.bots.filter(b => b.alive); if (alive.length) target = alive[specIdx % alive.length]; }
  const p = target.pos;
  if (player.vehicle && target === player) { const v = player.vehicle; const back = new V3(-Math.sin(v.yaw), 0, -Math.cos(v.yaw)); const want = v.pos.clone().addScaledVector(back, v.len * 1.3 + 4).add(new V3(0, 4.2, 0)); camera.position.lerp(want, 1 - Math.exp(-dt * 6)); camera.lookAt(v.pos.clone().add(new V3(0, 1.5, 0))); camera.fov = 70; camera.updateProjectionMatrix(); return; }
  const yaw = target === player ? player.yaw : target.yaw + Math.PI, pitch = target === player ? player.pitch : -0.15;
  const ads = adsOn() && target === player, zoom = ads ? SCOPES[player.scope][1] : 1; const fovW = settings.fov / zoom; camera.fov += (fovW - camera.fov) * (1 - Math.exp(-dt * 14)); camera.updateProjectionMatrix();
  const eyeW = target.stance === 2 ? 0.55 : target.stance === 1 ? 1.25 : 1.6; target.eyeS = target.eyeS == null ? eyeW : target.eyeS + (eyeW - target.eyeS) * (1 - Math.exp(-dt * 9)); const eyeH = target.eyeS;
  const q = new THREE.Quaternion().setFromEuler(new THREE.Euler(pitch, yaw, 0, 'YXZ'));
  VM.on = target === player && player.state === 'ground' && !player.vehicle && player.alive && !player.holstered && ((ads && zoom < 2) || (player.fpp && !ads));
  if ((player.fpp || ads) && target === player && player.state === 'ground') { camera.position.copy(p).add(new V3(0, eyeH + 0.05, 0)); { const fw = new V3(0, 0, -1).applyQuaternion(q); const hz = fw.clone().setY(0); const room = hz.lengthSq() > 1e-4 ? rayBoxes(camera.position, hz.normalize(), 0.9).t : 0.9; camera.position.addScaledVector(fw, Math.max(0, Math.min(0.32, room - 0.2))); } camera.quaternion.copy(q); applyLean(q); player.rig.root.visible = false; return; }
  if (target === player && !player.vehicle) player.rig.root.visible = true;
  const dist = player.state === 'air' && target === player ? 7 : ads ? 1.4 : 2.2;
  camTarget.copy(p).add(new V3(0, eyeH, 0));
  camOff.set(ads ? 0.5 : 0.52, 0.18, dist).applyQuaternion(q);
  const dir = camOff.clone().normalize(), want = camOff.length(); const hit = rayBoxes(camTarget, dir, want).t; const d = Math.max(0.4, Math.min(want, hit - 0.25));
  camera.position.copy(camTarget).addScaledVector(dir, d); camera.quaternion.copy(q); applyLean(q);
}
function applyLean(q) { const l = player?.leanS || 0; if (Math.abs(l) < 0.01) return; const sd = new V3(Math.sign(l), 0, 0).applyQuaternion(q).setY(0).normalize(); camera.position.addScaledVector(sd, Math.max(0, Math.min(Math.abs(l) * 0.42, rayBoxes(camera.position, sd, 0.8).t - 0.2))); camera.quaternion.multiply(new THREE.Quaternion().setFromAxisAngle(new V3(0, 0, 1), -l * 0.13)); }
function updateBot(b, dt) {
  const r = b.rig; if (!b.alive) return;
  const dCam = b.pos.distanceTo(player.pos); b.think -= dt; const thinkRate = dCam < 70 ? 0.12 : dCam < 200 ? 0.4 : 1.2;
  if (b.think <= 0) { b.think = thinkRate;
    // hedef seç: oyuncu veya zombi (görüş hattı)
    const eye = b.pos.clone().add(new V3(0, 1.6, 0)); let best = null, bd = 1e9; const night = darkness() > 0.6, range = night ? (lightOn ? 70 : 38) : 95;
    for (const u of [player, ...units.zombies]) { if (!u || !u.alive || u.downed || (u === player && (player.state === 'air' && player.pos.y > 60))) continue; const d = u.pos.distanceTo(b.pos); if (d > range * (u.stance === 2 ? 0.55 : u.stance === 1 ? 0.8 : 1) || d > bd) continue;
      const toU = new V3().subVectors(u.pos, b.pos).normalize(); const facing = new V3(Math.sin(b.yaw), 0, Math.cos(b.yaw)); if (facing.dot(toU) < -0.2 && d > 12 && b.state !== 'catisma') continue;
      const ue = u.pos.clone().add(new V3(0, u === player && u.vehicle ? 1.6 : (u.stance === 2 ? 0.4 : 1.4), 0)); if (!los(eye, ue)) continue; best = u; bd = d; }
    if (best) { if (b.state !== 'catisma') { b.react = rand(0.7, 1.3) / [0.8, 1, 1.25][b.diff]; b.engT = 0; } b.target = best; b.state = 'catisma'; b.seenT = 5; }
    else if (b.state === 'catisma') { b.seenT -= thinkRate; if (b.seenT <= 0) { b.state = 'arama'; b.goal = b.target?.pos.clone(); } }
    if (b.state !== 'catisma') { for (const n of noises) if (performance.now() - n.t < 3000 && n.pos.distanceTo(b.pos) < n.r * 0.6) { b.state = 'arama'; b.goal = n.pos.clone(); } }
    if (b.state === 'devriye' && (!b.goal || b.goal.distanceTo(b.pos) < 2)) { if (b.guard) b.goal = b.guard.clone().add(new V3(rand(-9, 9), 0, rand(-9, 9))); else { const rx = roadsX[Math.random() * NR | 0], rz = rand(-HALF + 20, HALF - 20); b.goal = Math.random() < 0.5 ? new V3(rx + rand(-4, 4), 0, rz) : new V3(rz, 0, roadsZ[Math.random() * NR | 0] + rand(-4, 4)); } }
    if (b.state === 'arama' && b.goal && b.goal.distanceTo(b.pos) < 3) { b.state = 'devriye'; b.goal = null; }
    if (b.missile && b.state === 'catisma' && b.target === player && b.missileT <= 0 && player.state === 'ground') { b.missileT = rand(35, 55); missileStrike(player.pos, b); feed('Uyarı: düşman füze saldırısı istedi!'); }
  }
  b.missileT -= dt; b.cool -= dt;
  let moving = 0, clip = 'Rifle_Hold';
  if (b.stagger > 0) { b.stagger -= dt; r.root.rotation.y = b.yaw; return; } // vurulunca kısa sendeleme
  if (b.state === 'catisma' && b.target?.alive) {
    const t = b.target, d = t.pos.distanceTo(b.pos); b.yaw = Math.atan2(t.pos.x - b.pos.x, t.pos.z - b.pos.z); b.engT += dt; b.react -= dt;
    const sk = [0.6, 1, 1.4][b.diff], fwd = new V3(Math.sin(b.yaw), 0, Math.cos(b.yaw));
    if (b.reloadT > 0) { b.reloadT -= dt; clip = 'Reload_Rifle'; if (b.reloadT <= 0) b.ammo = 30;
      if (d < 25) { b.pos.addScaledVector(fwd, -1.2 * dt); collide(b.pos, b.radius); } } // şarjör değiştirirken geri çekil
    else if (d > 70 && t.team !== 'zombi') { moveBot(b, t.pos, 3.4, dt); moving = 2; } // uzaktaysa yaklaş (koşarken ateş etmez)
    else if (d > b.pref + 10 && t.team !== 'zombi') { moveBot(b, t.pos, 1.5, dt); moving = 1; } // yürüyerek yaklaş
    else { // tercih ettiği mesafede durur, yana adım atar; çok yakınsa geri çekilir (oyuncunun üstüne koşmaz)
      if (d < 9) { b.pos.addScaledVector(fwd, -1.6 * dt); collide(b.pos, b.radius); moving = 1; b.mdir = 'Walk_B'; b.mspd = 1.6; }
      b.strafe -= dt; if (b.strafe < -1.6) b.strafe = rand(0.5, 1.1) * (Math.random() < 0.5 ? 1 : -1) + 2;
      if (b.strafe > 0 && !moving) { const side = new V3(Math.cos(b.yaw), 0, -Math.sin(b.yaw)).multiplyScalar(Math.sign(b.strafe - 1) * 1.1 * dt); b.pos.add(side); collide(b.pos, b.radius); moving = 1; b.mdir = b.strafe > 1 ? 'Walk_L' : 'Walk_R'; b.mspd = 1.1; } }
    if (b.reloadT <= 0 && moving !== 2 && d < 75) { // ateş: dururken veya yürürken (yürürken daha isabetsiz)
      if (b.react <= 0 && b.cool <= 0 && b.ammo > 0) { if (b.burst <= 0) b.burst = 2 + (Math.random() * 3 | 0);
        b.burst--; b.ammo--; b.lastShot = performance.now(); b.cool = b.burst > 0 ? 0.13 : rand(0.9, 1.8) / sk; const o = b.pos.clone().add(new V3(0, 1.45, 0)); const aimP = t.pos.clone().add(new V3(0, t.stance === 2 ? 0.3 : t.stance === 1 ? 0.9 : 1.25, 0));
        const warm = b.engT < 2 ? 1.8 : 1, mv = (t === player && Math.hypot(joy.x, joy.y) > 0.3 ? 1.35 : 1) * (moving ? 1.5 : 1); // ilk saniyeler, hareketli hedef ve yürürken atış daha zor
        const dir = aimP.sub(o).normalize(); shoot(b, o, dir, 'AKM', (3.4 + d / 20) / sk * warm * mv * (darkness() > 0.6 ? 1.5 : 1)); muzzle(r.muzzleWorld(new V3())); play('ates_akm', o, 0.9, rand(0.92, 1.05), 260); if (!moving) clip = 'Fire_Rifle'; }
      else if (b.ammo <= 0) { b.reloadT = 2.4; play('sarjor_degistir', b.pos, 0.6); }
      if (!moving && clip === 'Rifle_Hold') clip = b.react > 0 ? 'Rifle_Hold' : 'Fire_Rifle'; }
  } else if (b.goal) { moveBot(b, b.goal, b.state === 'arama' ? 2.8 : 1.4, dt); moving = b.state === 'arama' ? 2 : 1; }
  if (moving === 2) clip = 'Run_F'; else if (moving === 1) clip = b.mdir && r.clips[b.mdir] ? b.mdir : 'Walk_F';
  // oynatma hızı gerçek hıza oranlı: ayaklar kaymaz (yan adım/geri çekilmede yön klipleri)
  let bsp = b.speedMul; if (moving) { const ns = r.natSpeed(clip), v = b.mspd || (moving === 2 ? (b.state === 'arama' ? 2.8 : 3.4) : 1.5); if (ns > 0) bsp = clamp(v / ns, 0.6, 2.6); }
  b.mdir = null; b.mspd = 0;
  r.play(clip, 0.25, bsp); r.root.rotation.y = b.yaw;
}
function moveBot(b, goal, speed, dt) {
  const to = new V3().subVectors(goal, b.pos); to.y = 0; const L = to.length(); if (L < 0.5) return; to.divideScalar(L);
  const before = b.pos.clone(); b.pos.addScaledVector(to, speed * b.speedMul * dt); collide(b.pos, b.radius);
  if (b.pos.distanceTo(before) < speed * dt * 0.3) { b.pos.add(new V3(-to.z, 0, to.x).multiplyScalar(speed * dt * (b.side ||= Math.random() < 0.5 ? 1 : -1))); collide(b.pos, b.radius); if (Math.random() < 0.01) b.side = -b.side; }
  if (b.state !== 'catisma') b.yaw = Math.atan2(to.x, to.z);
}
function darkness() { const e = sunElev(); return clamp(1 - (e + 0.08) / 0.25, 0, 1); }
function sunElev() { return Math.sin((clockH - 6) / 24 * Math.PI * 2); }
function updateZombies(dt) {
  const dark = darkness(); const maxZ = dark > 0.55 ? (TOUCH ? 9 : 14) : 0;
  const alive = units.zombies.filter(z => z.alive);
  if (alive.length < maxZ && Math.random() < dt * 0.8) { // oyuncunun görmediği yerde, sürü halinde
    const ang = rand(0, 6.28), dist = rand(45, 85); const cx = player.pos.x + Math.cos(ang) * dist, cz = player.pos.z + Math.sin(ang) * dist; const n = Math.min(maxZ - alive.length, 1 + (Math.random() * 3 | 0));
    for (let i = 0; i < n; i++) { const x = cx + rand(-4, 4), z = cz + rand(-4, 4); if (blocked(x, z, 0.6) || Math.abs(x) > HALF - 5 || Math.abs(z) > HALF - 5) continue;
      const type = Math.random() < 0.2 ? 'kosan' : Math.random() < 0.15 ? 'guclu' : 'yavas'; const r = new Rig('Zombi', player.ZC); r.root.position.set(x, 0, z); scene.add(r.root); units.zombies.push(new Zombie(r, type)); }
  }
  for (const z of units.zombies) { if (!z.alive) continue;
    if (dark < 0.3 && Math.random() < dt * 0.15) { z.damage(999, null, null, 'gunes'); continue; } // sabah azalır
    z.think -= dt; if (z.think <= 0) { z.think = 0.5; let best = null, bd = 60; for (const u of [player, ...units.bots]) { if (!u.alive || (u === player && player.state === 'air')) continue; const d = u.pos.distanceTo(z.pos); if (d < bd) { bd = d; best = u; } } z.target = best; }
    z.groanT -= dt; if (z.groanT <= 0) { z.groanT = rand(4, 10); play('zombi_' + (1 + (Math.random() * 3 | 0)), z.pos.clone().add(new V3(0, 1.6, 0)), 0.9, z.type === 'guclu' ? 0.8 : rand(0.9, 1.15), 70); }
    const t = z.target; if (!t) continue; const d = t.pos.distanceTo(z.pos);
    z.yaw = Math.atan2(t.pos.x - z.pos.x, t.pos.z - z.pos.z); z.rig.root.rotation.y = z.yaw;
    if (d > 1.3) { const to = new V3().subVectors(t.pos, z.pos).setY(0).normalize(); z.pos.addScaledVector(to, z.speed * dt); collide(z.pos, 0.35); }
    else { z.atk -= dt; if (z.atk <= 0) { z.atk = 1.6; t.damage((z.type === 'guclu' ? 16 : 7) * (t === player ? 1 : 1.6), z, z.pos, 'zombi'); play('zombi_saldiri', z.pos, 0.8); } }
    for (const o of units.zombies) if (o !== z && o.alive) { const dx = z.pos.x - o.pos.x, dz = z.pos.z - o.pos.z, dd = dx * dx + dz * dz; if (dd < 0.5 && dd > 1e-4) { z.pos.x += dx * 0.05; z.pos.z += dz * 0.05; } }
  }
}
function updateDog(dt) {
  if (!dog || !player) return; const r = dog.rig;
  if (player.state === 'air') { r.root.visible = false; dog.pos.set(player.pos.x + 2, 0, player.pos.z + 2); return; } r.root.visible = true;
  const want = player.vehicle ? player.vehicle.pos.clone().add(new V3(Math.cos(player.vehicle.yaw) * (player.vehicle.wid + 1), 0, -Math.sin(player.vehicle.yaw) * (player.vehicle.wid + 1)))
    : player.pos.clone().add(new V3(Math.cos(player.yaw) * 1.4 + Math.sin(player.yaw) * 1.2, 0, -Math.sin(player.yaw) * 1.4 + Math.cos(player.yaw) * 1.2));
  const to = new V3().subVectors(want, dog.pos); to.y = 0; const d = to.length();
  let clip = dog.sitT > 3 ? 'Dog_Sit' : 'Dog_Idle';
  if (d > 1.0) { const sp = d > 6 ? 8.5 : d > 2.5 ? 5 : 1.6; to.normalize(); dog.pos.addScaledVector(to, Math.min(sp * dt, d)); collide(dog.pos, 0.3); const ty = Math.atan2(to.x, to.z); r.root.rotation.y += Math.atan2(Math.sin(ty - r.root.rotation.y), Math.cos(ty - r.root.rotation.y)) * Math.min(1, dt * 8); clip = sp > 6 ? 'Dog_Run' : 'Dog_Walk'; dog.sitT = 0; }
  else dog.sitT = (dog.sitT || 0) + dt;
  if (d > 60) dog.pos.copy(want);
  dog.barkT -= dt; const enemy = [...units.bots, ...units.zombies].find(u => u.alive && u.pos.distanceTo(dog.pos) < 22);
  if (enemy && dog.barkT <= 0) { dog.barkT = rand(4, 8); play(Math.random() < 0.5 ? 'kopek_havla_1' : 'kopek_havla_2', dog.pos.clone().add(new V3(0, 0.6, 0)), 0.9, rand(0.95, 1.08), 80); r.play('Dog_Bark', 0.15, 1, true); dog.lock = 0.8; }
  if (dog.lock > 0) { dog.lock -= dt; return; } r.play(clip, 0.25, clip === 'Dog_Walk' ? 1.3 : 1);
  $('tDog').textContent = enemy ? 'havlıyor!' : d > 8 ? 'geliyor' : 'yanında';
}
function updateLamps(dt) {
  const dark = darkness(); const on = dark > 0.4;
  const near = lamps.filter(l => !l.broken || Math.random() < 0.6).map(l => [l, l.pos.distanceTo(camera.position)]).sort((a, b) => a[1] - b[1]).slice(0, lampLights.length);
  lampLights.forEach((L, i) => { const it = near[i]; if (!it || !on) { L.intensity = 0; return; } const l = it[0]; l.ph += dt; const flick = l.broken ? (Math.sin(l.ph * 23) > 0.2 && Math.random() > 0.08 ? 1 : 0.05) : 1; L.position.copy(l.pos); L.intensity = 18 * flick * dark; });
  for (const l of lamps) l.bulb.material.color.setHex(on && !l.broken ? 0xffc27a : 0x222222);
}
// gökyüzü ve ışık
const C = (h) => new THREE.Color(h);
function updateSky() {
  const e = sunElev(), ang = (clockH - 6) / 24 * Math.PI * 2; const dir = new V3(Math.cos(ang) * 0.8, Math.sin(ang), 0.45).normalize();
  const day = clamp((e + 0.05) / 0.35, 0, 1), dusk = clamp(1 - Math.abs(e - 0.05) / 0.22, 0, 1), night = darkness();
  skyU.top.value.copy(C(0x0a1020)).lerp(C(0x2d5fa8), day); skyU.mid.value.copy(C(0x141a28)).lerp(C(0x9fc0e0), day).lerp(C(0xff8a3c), dusk * 0.85);
  skyU.bot.value.copy(C(0x0d0f14)).lerp(C(0xa9b9c6), day); skyU.sunDir.value.copy(dir); skyU.sunCol.value.copy(C(0xffd9a0)).lerp(C(0xff6a20), dusk).multiplyScalar(clamp(e * 6 + 0.3, 0, 1)); skyU.stars.value = night;
  const p = player ? player.pos : new V3(); sky.position.copy(camera.position);
  if (e > -0.02) { sun.position.copy(p).addScaledVector(dir, 150); sun.color.copy(C(0xfff3e0)).lerp(C(0xff9a4a), dusk); sun.intensity = 2.6 * clamp(e * 5, 0, 1) + 0.0; }
  else { const md = new V3(-dir.x, -dir.y, dir.z); sun.position.copy(p).addScaledVector(md, 150); sun.color.set(0x8fa6d8); sun.intensity = 0.35; }
  sun.target.position.copy(p);
  hemi.intensity = 0.4 + 0.9 * day; hemi.color.copy(C(0x6c7fa8)).lerp(C(0xffe0c0), day);
  const fogC = C(0x0c0f16).lerp(C(0xb4c2cc), day).lerp(C(0xc98a5a), dusk * 0.5); if (match?.rain) fogC.lerp(C(0x5a5f66), 0.5);
  scene.fog.color.copy(fogC); scene.fog.far = (match?.rain ? 170 : 330) * (0.62 + 0.38 * day) * settings.viewDist; camera.far = scene.fog.far + 90; camera.updateProjectionMatrix(); scene.fog.near = match?.rain ? 20 : 50;
  baseExposure = 1.0 + 0.3 * day; renderer.toneMappingExposure = baseExposure * settings.bright;
  const hh = Math.floor(clockH), mm = Math.floor((clockH % 1) * 60); $('clock').textContent = `${String(hh).padStart(2, '0')}:${String(mm).padStart(2, '0')} ${night > 0.6 ? '· Gece' : ''}`;
}
// yağmur
let rain = null;
function rainInit() { if (rain) { rain.visible = false; return; } const n = TOUCH ? 1500 : 3500, g = new THREE.BufferGeometry(), a = new Float32Array(n * 6);
  for (let i = 0; i < n; i++) { const x = rand(-40, 40), y = rand(0, 30), z = rand(-40, 40); a.set([x, y, z, x + 0.05, y - 0.7, z], i * 6); } g.setAttribute('position', new THREE.BufferAttribute(a, 3));
  rain = new THREE.LineSegments(g, new THREE.LineBasicMaterial({ color: 0xaab4c0, transparent: true, opacity: 0.35 })); rain.visible = false; rain.frustumCulled = false; scene.add(rain); }
function updateRain(dt) {
  match.rainT -= dt; if (match.rainT <= 0) { match.rain = !match.rain; match.rainT = match.rain ? rand(50, 90) : rand(90, 160); if (match.rain) msg('Yağmur başladı', 2); }
  rain.visible = match.rain; amb.rain?.set(camera.position, match.rain ? 0.4 : 0); amb.wind?.set(camera.position, match.rain ? 0.32 : 0.16); amb.war?.set(camera.position.clone().add(new V3(120, 20, -80)), 0.16);
  if (match.rain) { rain.position.set(camera.position.x, camera.position.y - 10 + ((match.t * 22) % 0.7 * 0), camera.position.z); const pos = rain.geometry.attributes.position; for (let i = 0; i < pos.count; i += 2) { let y = pos.getY(i) - 24 * dt; if (y < 0) y += 30; pos.setY(i, y); pos.setY(i + 1, y - 0.7); } pos.needsUpdate = true; }
}

// ------------------------------------------------------------------ arayüz
let hudT = 0, baseExposure = 1.1;
const DIRS = ['K', 'KD', 'D', 'GD', 'G', 'GB', 'B', 'KB'];
function updateHud(force) {
  hudT -= 1 / 60; if (!force && hudT > 0) return; hudT = 0.1; if (!player) return;
  const p = player; $('hp').style.width = p.hp + '%'; $('hp').style.background = p.hp < 30 ? '#e5483b' : ''; $('tHp').style.width = p.hp + '%'; $('arm').style.width = p.armor * 2 + '%';
  $('tGear').textContent = `Kask Sv.${p.helmet.lvl} ${Math.round(p.helmet.dur)}%${settings.hideHelmet ? ' (gizli)' : ''} · Zırh ${Math.round(p.armor * 2)}%`;
  $('tState').textContent = p.alive ? (p.vehicle ? 'Araçta' : p.state === 'air' ? 'Havada' : 'Hayatta') : 'Etkisiz';
  $('a1').textContent = `${p.ammo.M416[0]} / ${p.ammo.M416[1]}`; $('a2').textContent = `${p.ammo.AKM[0]} / ${p.ammo.AKM[1]}`; $('aMed').textContent = p.meds; $('aNade').textContent = p.nades;
  $('a3').textContent = `${p.ammo.M1911[0]} / ${p.ammo.M1911[1]}`; $('s3').classList.toggle('sel', p.gun === 'M1911');
  $('s1').classList.toggle('sel', p.gun === 'M416'); $('s2').classList.toggle('sel', p.gun === 'AKM');
  const alive = units.bots.filter(b => b.alive).length + (p.alive ? 1 : 0); $('alive').textContent = `Kalan: ${alive}`; $('kills').textContent = `Etkisiz: ${p.kills} · Zombi: ${p.zkills}` + (hostages.length ? ` · Rehine: ${p.rescued || 0}/${hostages.length}` : '');
  const deg = ((-p.yaw * 180 / Math.PI) % 360 + 360) % 360; $('compass').textContent = `${DIRS[Math.round(deg / 45) % 8]}  ${Math.round(deg)}°${p.state === 'air' ? '   ' + Math.round(p.pos.y) + ' m' : ''}`;
  scopeUi();
  const near = !p.vehicle && vehicles.some(v => v.pos.distanceTo(p.pos) < v.len * 0.6 + 1.5); $('bUse').classList.toggle('ctxoff', !(near || p.vehicle)); if (!p.vehicle) $('bUseT').textContent = 'BİN';
  drawMap($('mm'), 70, settings.rotMap);
  if ($('fullmap').classList.contains('on')) drawMap($('fm'), HALF, false);
}
let lastScope = '', lastGap = -1;
function scopeUi() { const p = player, ads = adsOn(), k = ads ? (SCOPES[p.scope][1] >= 2 ? 'mag' : p.scope) : '';
  $('xh').style.display = !p || !p.alive || p.vehicle || p.state === 'air' || ads ? 'none' : 'block';
  if (k !== lastScope) { lastScope = k; $('scope').className = k ? 'on s-' + k : ''; $('scopeLbl').textContent = ads ? SCOPES[p.scope][0] : ''; } }
function xhGap(sp) { const g = Math.round(clamp(sp * (innerHeight / 2) / Math.tan(camera.fov * Math.PI / 360), 3, 60)); if (g !== lastGap) { lastGap = g; $('xh').style.setProperty('--g', g + 'px'); } scopeUi(); }
function drawMap(cv, range, rotate) {
  const g = cv.getContext('2d'), W = cv.width, s = W / 2 / range, p = player.pos;
  if (!mapCv) buildMapCanvas();
  g.save(); g.fillStyle = '#58744a'; g.fillRect(0, 0, W, W); g.translate(W / 2, W / 2); if (rotate) g.rotate(player.yaw);
  const tx = x => (x - (rotate ? p.x : 0)) * s, tz = z => (z - (rotate ? p.z : 0)) * s;
  g.imageSmoothingEnabled = true; g.drawImage(mapCv, tx(-HALF), tz(-HALF), WORLD * s, WORLD * s);
  if (false) {
  g.fillStyle = '#2c2d30'; for (const x of roadsX) g.fillRect(tx(x - 7), tz(-HALF), 14 * s, WORLD * s); for (const z of roadsZ) g.fillRect(tx(-HALF), tz(z - 7), WORLD * s, 14 * s);
  g.fillStyle = '#7d766a'; for (const b of boxes) if (b.h > 3 && (!rotate || (Math.abs(b.x0 - p.x) < range * 1.6 && Math.abs(b.z0 - p.z) < range * 1.6))) g.fillRect(tx(b.x0), tz(b.z0), (b.x1 - b.x0) * s, (b.z1 - b.z0) * s);
  }
  g.fillStyle = '#2f8bff'; g.strokeStyle = '#fff'; g.lineWidth = 1; for (const v of vehicles) { g.fillRect(tx(v.pos.x) - 3.5, tz(v.pos.z) - 3.5, 7, 7); g.strokeRect(tx(v.pos.x) - 3.5, tz(v.pos.z) - 3.5, 7, 7); }
  const now = performance.now(); for (const b of units.bots) { const age = now - (b.lastShot || -1e9); if (!b.alive || age > 2200) continue; const X = tx(b.pos.x), Z = tz(b.pos.z); g.fillStyle = '#ff2a1a'; g.strokeStyle = 'rgba(255,60,40,' + (1 - age / 2200) + ')'; g.lineWidth = 2; g.beginPath(); g.arc(X, Z, 4, 0, 7); g.fill(); g.beginPath(); g.arc(X, Z, 6 + age / 160, 0, 7); g.stroke(); }
  for (const n of noises) if (now - n.t < 1500 && n.pos.distanceTo(p) > 4) { g.fillStyle = 'rgba(255,200,80,.85)'; g.beginPath(); g.arc(tx(n.pos.x), tz(n.pos.z), 4, 0, 7); g.fill(); }
  for (const m of missiles) { g.strokeStyle = '#ff2a1a'; g.lineWidth = 2; g.beginPath(); g.arc(tx(m.pos.x), tz(m.pos.z), 9 * s, 0, 7); g.stroke(); }
  for (const o of NET.mates.values()) { const mp = o.rig.root.position; g.fillStyle = '#3aa8ff'; g.strokeStyle = '#fff'; g.lineWidth = 1.5; g.beginPath(); g.arc(tx(mp.x), tz(mp.z), 4.5, 0, 7); g.fill(); g.stroke(); }
  if (dog) { g.fillStyle = '#e8b23a'; g.beginPath(); g.arc(tx(dog.pos.x), tz(dog.pos.z), 3, 0, 7); g.fill(); }
  g.restore(); g.save(); g.translate(rotate ? W / 2 : W / 2 + p.x * s, rotate ? W / 2 : W / 2 + p.z * s); if (!rotate) g.rotate(-player.yaw); g.fillStyle = '#fff'; g.beginPath(); g.moveTo(0, -9); g.lineTo(6, 7); g.lineTo(0, 3); g.lineTo(-6, 7); g.closePath(); g.fill(); g.restore();
}
const SHOTR = []; function updateShotRing() { const el = $('shotRing'); if (!el || !player) return; if (!SHOTR.length) for (let i = 0; i < 6; i++) { const e = document.createElement('i'); el.append(e); SHOTR.push(e); }
  const now = performance.now(), p = player.pos, fx = -Math.sin(player.yaw), fz = -Math.cos(player.yaw), rx = Math.cos(player.yaw), rz = -Math.sin(player.yaw); let k = 0;
  if (state === 'game' && player.alive) for (const b of units.bots) { if (k >= 6) break; const age = now - (b.lastShot || -1e9); if (!b.alive || age > 1600) continue; const dx = b.pos.x - p.x, dz = b.pos.z - p.z, d = Math.hypot(dx, dz); if (d > 190 || d < 2) continue;
    const a = Math.atan2(dx * rx + dz * rz, dx * fx + dz * fz), e = SHOTR[k++]; e.style.transform = `rotate(${a}rad) translateY(-${d < 40 ? 92 : 110}px)`; e.style.opacity = (1 - age / 1600) * (d < 60 ? 1 : 0.75); e.className = d < 60 ? 'near' : ''; }
  for (; k < SHOTR.length; k++) SHOTR[k].style.opacity = 0; }
function buildMapCanvas() { // statik harita katmanı: bir kez çizilir
  const N = 1536, k = N / WORLD, c = document.createElement('canvas'); c.width = c.height = N; const g = c.getContext('2d'); const X = x => (x + HALF) * k;
  g.fillStyle = '#6b9350'; g.fillRect(0, 0, N, N); for (let i = 0; i < 2600; i++) { g.fillStyle = Math.random() < 0.5 ? 'rgba(40,80,30,.18)' : 'rgba(160,190,110,.14)'; const r = 2 + Math.random() * 9; g.beginPath(); g.arc(Math.random() * N, Math.random() * N, r, 0, 7); g.fill(); }
  g.fillStyle = '#3f8a3c'; for (const [x, z] of PARKS) { g.beginPath(); g.ellipse(X(x), X(z), 44 * k, 44 * k, 0, 0, 7); g.fill(); g.fillStyle = '#2f7230'; for (let i = 0; i < 26; i++) { g.beginPath(); g.arc(X(x + rand(-38, 38)), X(z + rand(-38, 38)), 2.6 * k, 0, 7); g.fill(); } g.fillStyle = '#3f8a3c'; }
  g.fillStyle = '#a7a59c'; for (const x of roadsX) g.fillRect(X(x - 10), 0, 20 * k, N); for (const z of roadsZ) g.fillRect(0, X(z - 10), N, 20 * k);
  g.fillStyle = '#34373c'; for (const x of roadsX) g.fillRect(X(x - 7), 0, 14 * k, N); for (const z of roadsZ) g.fillRect(0, X(z - 7), N, 14 * k);
  g.strokeStyle = '#f2c94c'; g.lineWidth = Math.max(1, 0.35 * k * 2); g.setLineDash([5 * k, 5 * k]); for (const x of roadsX) { g.beginPath(); g.moveTo(X(x), 0); g.lineTo(X(x), N); g.stroke(); } for (const z of roadsZ) { g.beginPath(); g.moveTo(0, X(z)); g.lineTo(N, X(z)); g.stroke(); } g.setLineDash([]);
  g.fillStyle = '#5a2a12'; for (const [a, b, c, d] of HOUSES) g.fillRect(X(a) - 1.5, X(b) - 1.5, (c - a) * k + 3, (d - b) * k + 3); g.fillStyle = '#f0a05a'; for (const [a, b, c, d] of HOUSES) g.fillRect(X(a), X(b), (c - a) * k, (d - b) * k);
  const big = boxes.filter(b => b.h > 3 && b.mat !== 'metal' && !b.ray && !b.hz), met = boxes.filter(b => b.mat === 'metal'), low = boxes.filter(b => b.h <= 3 && b.mat !== 'metal');
  g.fillStyle = '#5a2a12'; for (const b of big) g.fillRect(X(b.x0) - 1.5, X(b.z0) - 1.5, (b.x1 - b.x0) * k + 3, (b.z1 - b.z0) * k + 3);
  g.fillStyle = '#e0874a'; for (const b of big) g.fillRect(X(b.x0), X(b.z0), (b.x1 - b.x0) * k, (b.z1 - b.z0) * k);
  g.fillStyle = 'rgba(255,220,170,.35)'; for (const b of big) g.fillRect(X(b.x0), X(b.z0), (b.x1 - b.x0) * k, Math.min(2, (b.z1 - b.z0) * k));
  g.fillStyle = '#2b3036'; for (const b of met) g.fillRect(X(b.x0) - 1, X(b.z0) - 1, (b.x1 - b.x0) * k + 2, (b.z1 - b.z0) * k + 2); g.fillStyle = '#9fb0bf'; for (const b of met) g.fillRect(X(b.x0), X(b.z0), (b.x1 - b.x0) * k, (b.z1 - b.z0) * k);
  g.fillStyle = '#cfc8b6'; for (const b of low) g.fillRect(X(b.x0), X(b.z0), Math.max(1, (b.x1 - b.x0) * k), Math.max(1, (b.z1 - b.z0) * k));
  mapCv = c; }
function toggleMap() { if (state !== 'game') return; $('fullmap').classList.toggle('on'); updateHud(true); }
function showScr(id) { RIMK.value = id === 'hud' ? 1 : 0; for (const s of ['load', 'lobby', 'hud']) $(s).classList.toggle('on', s === id); document.body.classList.toggle('inLobby', id === 'lobby'); }

// ------------------------------------------------------------------ paneller
function panel(html, cls = '') { $('pbox').dataset.k = ''; $('pbox').className = 'box ' + cls; $('pbox').innerHTML = html; $('panel').classList.add('on'); $('pbox').querySelector('.x')?.addEventListener('click', closePanel); }
function closePanel() { $('panel').classList.remove('on'); }
$('panel').addEventListener('click', e => { if (e.target === $('panel')) closePanel(); });
const esc = s => String(s).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
function openPause() { if (state !== 'game' && state !== 'spec') return; document.exitPointerLock?.(); openSettings(); }
// ------------------------------------------------------------------ ayarlar ekranı (sekmeli, tasarımdaki düzen)
let setTab = 'oynanis', displayHz = 60, installEvt = null;
addEventListener('beforeinstallprompt', e => { e.preventDefault(); installEvt = e; });
const SLD = (k, label, min, max, step, fmt = v => (+v).toFixed(2)) => `<label>${label}: <b data-o="${k}">${fmt(settings[k])}</b></label><input type="range" data-k="${k}" min="${min}" max="${max}" step="${step}" value="${settings[k]}">`;
const TGL = (k, label, note = '') => `<div class="q"><div><b>${label}</b>${note ? `<small style="display:block;opacity:.7">${note}</small>` : ''}</div><button data-b="${k}" class="${settings[k] ? 'gold' : ''}">${settings[k] ? 'AÇIK' : 'KAPALI'}</button></div>`;
const SEG = (k, label, opts) => `<label>${label}</label><div class="row seg">${opts.map(([v, n, dis]) => `<button data-s="${k}" data-v="${v}" class="${String(settings[k]) === String(v) ? 'gold' : ''}" ${dis ? 'disabled' : ''}>${n}</button>`).join('')}</div>`;
const pct = v => Math.round(v * 100) + '%';
const getP = path => path.split('.').reduce((o, k) => o[k], settings);
function setP(path, v) { const ks = path.split('.'), last = ks.pop(); ks.reduce((o, k) => o[k], settings)[last] = v; }
// tasarımdaki satır: ad, değer, − kaydırıcı +
const SROW = (path, label, max = 300) => { const v = getP(path); return `<div class="srow"><div class="sl"><span>${label}</span><b data-o2="${path}">${v}%</b></div><div class="sc"><button class="pm" data-pm="${path}" data-d="-1" aria-label="azalt">−</button><input type="range" min="1" max="${max}" step="1" value="${v}" data-p="${path}" data-max="${max}"><button class="pm" data-pm="${path}" data-d="1" aria-label="artır">+</button></div></div>`; };
const TABS = [['hesap', 'HESAP'], ['oynanis', 'OYNANIŞ'], ['jiroskop', 'JİROSKOP'], ['kontrol', 'KONTROLLER'], ['ses', 'SES'], ['app', 'ANA EKRAN']];
const SC_KEYS = ['demir', 'kirmizi', 'x2', 'x3', 'x4', 'x6', 'x8'];
function settingsHtml() {
  const tabs = `<div class="row tabs">${TABS.map(([k, n]) => `<button data-tab="${k}" class="${setTab === k ? 'gold' : ''}">${n}</button>`).join('')}</div>`;
  const ctx = settings.gtab, lvK = ctx === 'lobi' ? 'gfxL' : 'gfxS', fpK = ctx === 'lobi' ? 'fpsL' : 'fpsS';
  const standalone = navigator.standalone || matchMedia('(display-mode: standalone)').matches || matchMedia('(display-mode: fullscreen)').matches;
  let framed = false; try { framed = window.top !== window; } catch { framed = true; }
  const body = {
    hesap: hesapHtml(),
    hassasiyet: `<div class="shead">KAMERA HASSASİYETİ</div><div class="scol">${SROW('sx.tpp', 'TPP Kamera · GENEL')}${SROW('sx.fpp', 'FPP Kamera · GENEL')}${SROW('sx.tppOmuz', 'TPP Omuz Kamerası · ateş ederken')}${SROW('sx.fppOmuz', 'FPP Omuz Kamerası · ateş ederken')}</div>
      <div class="shead">NİŞANGÂH VE DÜRBÜN HASSASİYETİ<span class="cols"><i>DÜRBÜN MODU</i><i>ATEŞ</i></span></div>
      ${SC_KEYS.map(k => `<div class="sname">${SCOPES[k][0]}</div><div class="scol">${SROW(`sx.${k}.0`, 'Dürbün modu')}${SROW(`sx.${k}.1`, 'ATEŞ')}</div>`).join('')}
      <div class="shead">DİĞER</div>${SLD('vertMul', 'Dikey hassasiyet çarpanı', 0.5, 1.5, 0.05)}${TGL('invert', 'Dikey ekseni ters çevir')}
      <div class="row"><button data-def="sx">VARSAYILANA DÖN</button></div>`,
    jiroskop: `${SEG('gyroMode', 'Jiroskop', [['kapali', 'KAPALI'], ['nisan', 'NİŞAN ALIRKEN AÇIK'], ['her', 'HER ZAMAN AÇIK']])}
      <div class="shead">JİROSKOP HASSASİYETİ</div><div class="scol">${SROW('gx.tpp', 'TPP · dürbünsüz', 400)}${SROW('gx.fpp', 'FPP · dürbünsüz', 400)}${SC_KEYS.map(k => SROW('gx.' + k, SCOPES[k][0], 400)).join('')}</div>
      ${TGL('gyroInvX', 'Yatay jiroskobu ters çevir')}${TGL('gyroInvY', 'Dikey jiroskobu ters çevir')}<div class="row"><button data-def="gx">VARSAYILANA DÖN</button></div>
      <p id="gyroInfo" style="font-size:14px;opacity:.8">${gyroInfo}</p><p style="font-size:14px">${performance.now() - gyroLast < 1500 ? '<b style="color:#6fdc7a">● Sensör çalışıyor</b>' : settings.gyroMode === 'kapali' ? '' : '<b style="color:#ffb347">● Sensörden veri gelmiyor: maçta telefonu oynat; gelmezse Safari ayarlarında Hareket ve Yön erişimini aç.</b>'}</p>`,
    grafik: `<div class="row gsub">${[['savas', 'Savaş'], ['lobi', 'Lobi']].map(([k, n]) => `<button data-gtab="${k}" class="${ctx === k ? 'gold' : ''}">${n}</button>`).join('')}</div>
      <div class="shead">Grafik Tercihleri</div><div class="gcards">${Object.entries(GPREF).map(([k, v]) => `<button data-gp="${k}" class="gcard ${settings.gpref === k ? 'sel' : ''}"><b>${v[0]}</b>${v[1] != null ? `<small>${GFX_N[v[1]]} · ${v[2]} FPS</small>` : '<small>kendin seç</small>'}</button>`).join('')}</div>
      <div class="shead">Grafikler</div><div class="opts">${GFX_N.map((n, i) => `<button data-gl="${i}" class="${settings[lvK] === i ? 'gold' : ''}">${n}${i === 0 ? ' <sup>BETA</sup>' : ''}</button>`).join('')}</div>
      <div class="shead">Kare Hızı <small style="opacity:.7;font-weight:500">(yalnız ekranın desteklediği seçenekler açık · ekran ~${displayHz} Hz)</small></div><div class="opts">${FPS_O.map(([f, n]) => `<button data-fr="${f}" class="${settings[fpK] === f ? 'gold' : ''}" ${f > displayHz + 5 ? 'disabled' : ''}>${n}</button>`).join('')}</div>
      <div class="shead">Kare Hızı Ayarlama</div><div class="opts">${[['manuel', 'Manuel Ayarla'], ['akilli', 'Akıllı Ayarla']].map(([v, n]) => `<button data-s="fpsMode" data-v="${v}" class="${settings.fpsMode === v ? 'gold' : ''}">${n}</button>`).join('')}</div>
      <small style="opacity:.7">Akıllı: kare hızı düşerse grafik seviyesi kendiliğinden düşürülür.</small>
      <div class="shead">Stil</div><div class="stils">${Object.entries(STIL).map(([k, [n, f]]) => `<button data-stil="${k}" class="stil ${settings.stil === k ? 'sel' : ''}"><img src="img/stil.jpg" alt="" style="filter:${f}"><span>${n}</span></button>`).join('')}</div>
      <div class="shead">Özelleştir</div>${SLD('bright', 'Parlaklık', 0.6, 1.8, 0.05, pct)}${SLD('fov', 'Görüş açısı (FOV)', 60, 95, 1, v => Math.round(v) + '°')}${SLD('viewDist', 'Görüş mesafesi', 0.5, 1.5, 0.05, pct)}
      ${TGL('shadows', 'Gölgeler')}${TGL('aa', 'Kenar yumuşatma', 'Değişiklik sayfa yeniden açılınca uygulanır')}
      <div class="row" style="justify-content:center"><button data-greset="1">GRAFİKLERİ SIFIRLA</button></div>`,
    oynanis: `${TGL('hideHelmet', 'Kaskı gizle', 'Kask kafada görünmez, koruması devam eder')}${TGL('aimAssist', 'Nişan yardımı', 'Nişangâha çok yakın düşmana mermiyi hafifçe yönlendirir')}${TGL('autoPick', 'Otomatik eşya toplama')}${TGL('autoHelmet', 'Daha iyi kaskı otomatik tak')}
      ${TGL('vibrate', 'Titreşim', 'Hasar alınca (destekleyen cihazlarda; iPhone Safari titreşimi desteklemez)')}${SEG('aimMode', 'Nişan alma', [['dokun', 'DOKUN (aç/kapa)'], ['tut', 'BASILI TUT']])}${SEG('startCam', 'Başlangıç kamerası', [['tpp', '3. ŞAHIS'], ['fpp', '1. ŞAHIS']])}
      ${TGL('rotMap', 'Mini harita oyuncuyla dönsün')}`,
    kontrol: `<div class="row"><button class="gold" id="openEd" style="flex:1;min-height:52px">HUD DÜZENLE (butonları taşı, boyut, şeffaflık)</button></div>
      <label>Kullanılan düzen</label><div class="row seg">${[0, 1, 2].map(i => `<button data-hl="${i}" class="${settings.hud.cur === i ? 'gold' : ''}">Düzen ${i + 1}${settings.hud.L[i] ? '' : ' (varsayılan)'}</button>`).join('')}</div>
      ${SLD('btnScale', 'Buton boyutu (varsayılan düzen)', 0.7, 1.4, 0.05, pct)}${SLD('btnAlpha', 'Buton şeffaflığı (varsayılan düzen)', 0.3, 1, 0.05, pct)}${SLD('joySize', 'Joystick boyutu', 0.7, 1.4, 0.05, pct)}
      <p style="font-size:14px;opacity:.8">Klavye: WASD hareket · Fare bakış · Sol tık ateş · Sağ tık nişan · B dürbün · X atış modu · R şarjör · C eğil · Z yat · Space zıpla/paraşüt · Q/E sola/sağa eğil · K bıçak · Tab çanta · G bomba · H sağlık · F araca bin · V kamera · L fener · M harita · 1/2 silah</p>`,
    ses: `${SLD('vol', 'Genel ses', 0, 1, 0.05, pct)}${SLD('sfxVol', 'Efektler (silah, patlama, araç)', 0, 1, 0.05, pct)}${SLD('ambVol', 'Ortam (rüzgâr, yağmur, uzak çatışma)', 0, 1, 0.05, pct)}
      <div class="q"><div><b>Mikrofon / sesli sohbet</b><small style="display:block;opacity:.7">Çevrim içi sunucu gerekir; bu sürümde yok. Mikrofon hiçbir zaman izinsiz açılmaz.</small></div><button disabled>YOK</button></div>`,
    app: standalone ? `<p><b>Oyun şu an ana ekrandan, uygulama olarak açık.</b> Tam ekran çalışıyor.</p>`
      : `${framed ? `<div class="q" style="display:block"><b>Şu an oyun Claude sayfasının içinde açık.</b><small style="display:block;opacity:.8;margin-top:4px">Bu bağlantıyı ana ekrana eklersen Claude sayfası açılır, tam ekran oyun değil. Tam ekran uygulama için ZIP'teki <b>Web</b> klasörünü bir web adresinde (ör. ücretsiz GitHub Pages) yayınla, o adresi Safari'de aç ve aşağıdaki adımları uygula.</small></div>` : ''}
      <div class="shead">iPhone / iPad (Safari)</div><ol class="steps"><li>Oyunu <b>Safari</b>'de aç.</li><li>Alttaki <b>Paylaş</b> düğmesine dokun (kare ve yukarı ok).</li><li><b>Ana Ekrana Ekle</b> → <b>Ekle</b>.</li><li>Ana ekrandaki <b>Son Cephe</b> simgesiyle aç: adres çubuğu olmadan tam ekran açılır.</li></ol>
      <div class="shead">Android (Chrome)</div><ol class="steps"><li>Sağ üstteki <b>⋮</b> menü → <b>Ana ekrana ekle</b> / <b>Uygulamayı yükle</b>.</li></ol>
      ${installEvt ? '<div class="row"><button class="gold" id="instBtn">UYGULAMA OLARAK YÜKLE</button></div>' : ''}`,
  }[setTab];
  return tabs + `<div class="setbody">${body}</div><p><small>Ayarlar bu cihazda saklanır.</small></p>`;
}
function hesapHtml() {
  if (!window.SC_VPS) return `<div class="shead">HESAP</div><p>${window.claude ? 'Claude hesabınla oynuyorsun: oyuncu ID\'n ve arkadaş listen Claude hesabına bağlı.' : 'Çevrimdışı mod.'}</p><p class="mut">Seviye, istatistik ve görev ilerlemen bu tarayıcıda saklanır. Kullanıcı adı ve şifreyle kayıt, oyun kendi sunucundan (uygulama veya site) açıldığında çalışır.</p>`;
  if (window.SC_ACCT) return `<div class="shead">HESAP</div><p>Giriş yapıldı: <b>${esc(window.SC_ACCT.ad)}</b></p><p class="mut">İlerlemen sunucuda saklanıyor. Uygulamayı silsen ya da güncellesen de aynı kullanıcı adı ve şifreyle giriş yapınca seviyen, istatistiklerin, ID'n ve arkadaşların geri gelir.</p>
    <div class="srch"><input id="hsSifre" type="password" placeholder="Yeni şifre (en az 6)" autocomplete="new-password" maxlength="72"><button id="hsSifreB">ŞİFREYİ DEĞİŞTİR</button></div><div class="row"><button id="hsCikis">ÇIKIŞ YAP</button></div><p id="hsMsg" class="mut"></p>`;
  return `<div class="shead">HESAP</div><p class="mut">Kayıt ol: seviyen, istatistiklerin, ID'n ve arkadaşların sunucuda saklanır. Uygulamayı silsen ya da güncellesen de giriş yapınca geri gelir.</p>
    <div class="srch"><input id="hsAd" placeholder="Kullanıcı adı" autocomplete="username" autocapitalize="off" spellcheck="false" maxlength="20"><input id="hsPw" type="password" placeholder="Şifre (en az 6)" autocomplete="current-password" maxlength="72"></div>
    <div class="row"><button id="hsKayit" class="gold">KAYIT OL</button><button id="hsGiris">GİRİŞ YAP</button></div><p id="hsMsg" class="mut">${NET.st !== 'bagli' ? 'Sunucuya bağlı değilsin; kayıt ve giriş için bağlantı gerekir.' : ''}</p>`;
}
function bindHesap(rerender) {
  const m = t => { const e = $('hsMsg'); if (e) e.textContent = t; }, er = e => m(e && e.message ? e.message : 'Bağlantı hatası'), N = window.SC_NET; if (!N) return;
  const ad = () => ($('hsAd')?.value || '').trim(), pw = () => $('hsPw')?.value || '';
  if ($('hsKayit')) $('hsKayit').onclick = () => { if (!/^[A-Za-z0-9_]{3,20}$/.test(ad())) return m('Kullanıcı adı 3-20 karakter olmalı: harf, rakam, _'); if (pw().length < 6) return m('Şifre en az 6 karakter olmalı'); m('Kaydediliyor…'); prof.sv = Date.now(); store.set('profil', prof); N.kayit(ad(), pw(), JSON.parse(JSON.stringify(prof))).then(() => { toast('Kayıt tamamlandı'); rerender(); }, er); };
  if ($('hsGiris')) $('hsGiris').onclick = () => { if (!ad() || !pw()) return m('Kullanıcı adı ve şifre gir'); m('Giriş yapılıyor…'); N.giris(ad(), pw()).then(() => { m('Giriş başarılı, yükleniyor…'); setTimeout(() => location.reload(), 300); }, er); };
  if ($('hsCikis')) $('hsCikis').onclick = () => { if (!confirm('Çıkış yapılsın mı? İlerlemen sunucuda kalır.')) return; N.psave(JSON.parse(JSON.stringify(prof))).catch(() => {}).then(() => { N.cikis(); location.reload(); }); };
  if ($('hsSifreB')) $('hsSifreB').onclick = () => { const v = $('hsSifre').value; if (v.length < 6) return m('Şifre en az 6 karakter olmalı'); N.sifre(v).then(() => { m('Şifre değiştirildi'); $('hsSifre').value = ''; }, er); };
}
function bindSettings(rerender) {
  const b = $('pbox');
  for (const t of b.querySelectorAll('[data-tab]')) t.onclick = () => { setTab = t.dataset.tab; rerender(); };
  if (setTab === 'hesap') bindHesap(rerender);
  for (const i of b.querySelectorAll('[data-k]')) i.oninput = () => { const k = i.dataset.k; settings[k] = +i.value; rerenderLabel(k); saveSet(); applySettings(); };
  const setPct = (path, v, max) => { v = clamp(Math.round(v), 1, max); setP(path, v); const o = b.querySelector(`[data-o2="${path}"]`); if (o) o.textContent = v + '%'; const r = b.querySelector(`[data-p="${path}"]`); if (r) r.value = v; saveSet(); };
  for (const i of b.querySelectorAll('[data-p]')) i.oninput = () => setPct(i.dataset.p, +i.value, +i.dataset.max);
  for (const t of b.querySelectorAll('[data-pm]')) t.onclick = () => { const path = t.dataset.pm, r = b.querySelector(`[data-p="${path}"]`); setPct(path, getP(path) + +t.dataset.d, +r.dataset.max); };
  for (const t of b.querySelectorAll('[data-def]')) t.onclick = () => { const k = t.dataset.def; settings[k] = JSON.parse(JSON.stringify(k === 'sx' ? SENS_DEF : GYRO_DEF)); saveSet(); rerender(); };
  for (const t of b.querySelectorAll('[data-b]')) t.onclick = () => { const k = t.dataset.b; settings[k] = !settings[k]; saveSet(); applySettings(); rerender(); };
  for (const t of b.querySelectorAll('[data-s]')) t.onclick = async () => { const k = t.dataset.s; const v = t.dataset.v; settings[k] = isNaN(+v) ? v : +v; if (k === 'gyroMode' && v !== 'kapali') await enableGyro(); saveSet(); applySettings(); rerender(); };
  const ctxK = (a, b2) => settings.gtab === 'lobi' ? a : b2;
  for (const t of b.querySelectorAll('[data-gtab]')) t.onclick = () => { settings.gtab = t.dataset.gtab; saveSet(); rerender(); };
  for (const t of b.querySelectorAll('[data-gp]')) t.onclick = () => { const k = t.dataset.gp, v = GPREF[k]; settings.gpref = k; if (v[1] != null) { settings[ctxK('gfxL', 'gfxS')] = v[1]; settings[ctxK('fpsL', 'fpsS')] = Math.min(v[2], FPS_O.filter(f => f[0] <= displayHz + 5).pop()[0]); } saveSet(); applySettings(); rerender(); };
  for (const t of b.querySelectorAll('[data-gl]')) t.onclick = () => { settings[ctxK('gfxL', 'gfxS')] = +t.dataset.gl; settings.gpref = 'ozel'; saveSet(); applySettings(); rerender(); };
  for (const t of b.querySelectorAll('[data-fr]')) t.onclick = () => { settings[ctxK('fpsL', 'fpsS')] = +t.dataset.fr; settings.gpref = 'ozel'; saveSet(); rerender(); };
  for (const t of b.querySelectorAll('[data-stil]')) t.onclick = () => { settings.stil = t.dataset.stil; saveSet(); applySettings(); rerender(); };
  for (const t of b.querySelectorAll('[data-greset]')) t.onclick = () => { Object.assign(settings, GFX_DEF); saveSet(); applySettings(); rerender(); };
  for (const t of b.querySelectorAll('[data-hl]')) t.onclick = () => { settings.hud.cur = +t.dataset.hl; saveSet(); applyHud(settings.hud.L[settings.hud.cur]); rerender(); };
  $('openEd')?.addEventListener('click', openEditor);
  $('instBtn')?.addEventListener('click', async () => { try { installEvt.prompt(); await installEvt.userChoice; } catch {} installEvt = null; rerender(); });
}
function rerenderLabel(k) { const o = $('pbox').querySelector(`[data-o="${k}"]`); if (!o) return; const v = settings[k];
  o.textContent = ['bright', 'viewDist', 'vol', 'sfxVol', 'ambVol', 'btnScale', 'btnAlpha', 'joySize'].includes(k) ? pct(v) : k === 'fov' ? Math.round(v) + '°' : (+v).toFixed(2); }
function openSettings() { const r = () => { const sc = $('pbox').scrollTop; panel(`<h2>AYARLAR <button class="x">KAPAT</button></h2>${settingsHtml()}${state === 'game' || state === 'spec' ? '<div class="row" style="margin-top:14px"><button id="giveUp">MAÇTAN ÇIK (LOBİ)</button></div>' : ''}`, 'wide'); $('pbox').scrollTop = sc; bindSettings(r);
  $('giveUp')?.addEventListener('click', () => { closePanel(); if (state === 'spec') toLobby(); else { player.alive = false; endMatch(false); } }); }; r(); }
function applySettings() {
  applyQuality();
  if (master) master.gain.value = settings.muted ? 0 : settings.vol; $('bSpk')?.classList.toggle('off', !!settings.muted);
  renderer.toneMappingExposure = baseExposure * settings.bright;
  document.documentElement.style.setProperty('--bs', settings.btnScale); document.documentElement.style.setProperty('--ba', settings.btnAlpha); document.documentElement.style.setProperty('--js', settings.joySize);
  if (player?.helmetMesh) player.helmetMesh.visible = !settings.hideHelmet;
  if (lobby?.rig?.helmetMesh) lobby.rig.helmetMesh.visible = !settings.hideHelmet;
}
// ------------------------------------------------------------------ HUD düzenleyici (sürükle, boyut, şeffaflık; 3 düzen)
const ED_IDS = ['bHol', 'joy', 'bAuto', 'bFire2', 'bFire', 'bAim', 'bLeanL', 'bLeanR', 'bJump', 'bCrouch', 'bProne', 'bReload', 'bKnife', 'bNade', 'bUse', 'bCam', 'bLight', 'bScope', 'bBag', 'bNvg', 'teamBox', 'mm'];
const ED_N = { bHol: 'Silahı indir', joy: 'Joystick', bAuto: 'Otomatik koşu', bFire2: 'Sol ateş', bFire: 'Ateş', bAim: 'Nişan', bJump: 'Zıpla', bCrouch: 'Eğil', bProne: 'Yat', bReload: 'Şarjör', bNade: 'Bomba', bUse: 'Bin / İn', bCam: 'Kamera', bLight: 'Fener', bScope: 'Dürbün', bLeanL: 'Sola eğil', bLeanR: 'Sağa eğil', bKnife: 'Bıçak', bBag: 'Çanta', bNvg: 'Gece görüşü', teamBox: 'Takım paneli', mm: 'Mini harita' };
for (const id of ED_IDS) { const el = $(id); el.dataset.ed = id; el.dataset.def = el.getAttribute('style') || ''; }
function applyHud(L) { for (const id of ED_IDS) { const el = $(id), c = L?.[id]; el.setAttribute('style', el.dataset.def); if (!c) continue;
  Object.assign(el.style, { left: c.x * 100 + '%', top: c.y * 100 + '%', right: 'auto', bottom: 'auto', transform: `translate(-50%,-50%) scale(${c.s})`, opacity: c.a }); } }
let edWork = null, edSel = null, edDrag = null, edPrevScr = 'lobby';
function edCapture() { const o = {}; for (const id of ED_IDS) { const r = $(id).getBoundingClientRect(); o[id] = { x: (r.left + r.width / 2) / innerWidth, y: (r.top + r.height / 2) / innerHeight, s: 1, a: settings.btnAlpha }; } return o; }
function edLoad(i) { settings.hud.cur = i; applyHud(null); edWork = settings.hud.L[i] ? JSON.parse(JSON.stringify(settings.hud.L[i])) : edCapture(); applyHud(edWork); edSelect(null);
  for (const b of document.querySelectorAll('[data-lay]')) b.classList.toggle('gold', +b.dataset.lay === i); }
function edSelect(id) { edSel = id; for (const x of ED_IDS) $(x).classList.toggle('sel', x === id); const c = id && edWork[id];
  $('edName').textContent = id ? ED_N[id] : 'Bir butona dokun, sürükleyerek taşı.'; $('edSize').disabled = $('edAlpha').disabled = !id;
  if (c) { $('edSize').value = c.s; $('edAlpha').value = c.a; $('edSizeV').textContent = pct(c.s); $('edAlphaV').textContent = pct(c.a); } }
function openEditor() { closePanel(); edPrevScr = state === 'lobby' ? 'lobby' : 'hud'; editing = true; document.body.classList.add('editing'); if (!TOUCH) document.body.classList.add('touch'); document.exitPointerLock?.(); edLoad(settings.hud.cur); }
function closeEditor() { editing = false; edDrag = null; document.body.classList.remove('editing'); if (!TOUCH) document.body.classList.remove('touch'); for (const x of ED_IDS) $(x).classList.remove('sel');
  applyHud(settings.hud.L[settings.hud.cur]); openSettings(); }
for (const b of document.querySelectorAll('[data-lay]')) b.onclick = () => edLoad(+b.dataset.lay);
$('edReset').onclick = () => { applyHud(null); edWork = edCapture(); applyHud(edWork); edSelect(null); $('edName').textContent = 'Varsayılan konumlar yüklendi (kaydetmek için KAYDET).'; };
$('edSave').onclick = () => { settings.hud.L[settings.hud.cur] = JSON.parse(JSON.stringify(edWork)); saveSet(); $('edName').textContent = `Düzen ${settings.hud.cur + 1} kaydedildi.`; };
$('edExit').onclick = closeEditor; $('edMove').onclick = () => $('hudEd').classList.toggle('bot');
$('edSize').oninput = e => { if (!edSel) return; edWork[edSel].s = +e.target.value; $('edSizeV').textContent = pct(+e.target.value); applyHud(edWork); };
$('edAlpha').oninput = e => { if (!edSel) return; edWork[edSel].a = +e.target.value; $('edAlphaV').textContent = pct(+e.target.value); applyHud(edWork); };
const edIn = e => editing && !e.target.closest?.('#hudEd');
addEventListener('pointerdown', e => { if (!edIn(e)) return; e.preventDefault(); e.stopPropagation(); const el = e.target.closest('[data-ed]'); if (!el) return edSelect(null);
  const id = el.dataset.ed, c = edWork[id]; edSelect(id); edDrag = { id, pid: e.pointerId, dx: e.clientX - c.x * innerWidth, dy: e.clientY - c.y * innerHeight }; }, { capture: true });
addEventListener('pointermove', e => { if (!editing || !edDrag || e.pointerId !== edDrag.pid) return; const c = edWork[edDrag.id];
  c.x = clamp((e.clientX - edDrag.dx) / innerWidth, 0.02, 0.98); c.y = clamp((e.clientY - edDrag.dy) / innerHeight, 0.08, 0.98); applyHud(edWork); e.preventDefault(); }, { capture: true });
addEventListener('pointerup', e => { if (edDrag && e.pointerId === edDrag.pid) edDrag = null; }, { capture: true });
for (const ev of ['touchstart', 'touchend', 'click', 'mousedown']) addEventListener(ev, e => { if (edIn(e)) { e.stopPropagation(); if (ev !== 'touchend') e.preventDefault(); } }, { capture: true, passive: false });
// jiroskop (devicemotion). iOS'ta izin bir dokunuşla istenir; Claude görüntüleyicisi hareket sensörüne izin vermez.
let gyroOk = false, gyroInfo = 'Jiroskop kapalı.';
async function enableGyro() {
  try {
    if (typeof DeviceMotionEvent !== 'undefined' && typeof DeviceMotionEvent.requestPermission === 'function') { const r = await DeviceMotionEvent.requestPermission(); if (r !== 'granted') throw new Error('izin verilmedi'); }
    if (typeof DeviceMotionEvent === 'undefined') throw new Error('desteklenmiyor');
    if (!gyroOk) addEventListener('devicemotion', onMotion); gyroOk = true;
    gyroInfo = 'Jiroskop hazır. Hareket algılanmazsa: bu sayfa hareket sensörüne erişemiyor (Claude görüntüleyicisi izin vermez; oyunu kendi sunucunda veya GitHub Pages\'te açınca çalışır).';
  } catch (e) { gyroInfo = 'Jiroskop açılamadı (' + e.message + '). Claude görüntüleyicisi hareket sensörüne izin vermez; Web klasörünü kendi sunucunda açınca çalışır.'; }
}
let gyroLast = 0; const gyroS = { y: 0, p: 0 };
// iOS izni yalnız bir dokunuşla verilir: jiroskop açıksa ilk dokunuşta iste
for (const ev of ['touchend', 'click']) addEventListener(ev, () => { if (settings.gyroMode !== 'kapali' && !gyroOk) enableGyro(); }, { passive: true, capture: true });
function onMotion(e) {
  const rr = e.rotationRate; if (!rr || state !== 'game' || !player || player.vehicle || editing) return; gyroLast = performance.now();
  const on = settings.gyroMode === 'her' || (settings.gyroMode === 'nisan' && (aimHeld || adsOn())); if (!on) return;
  let ang = (screen.orientation && typeof screen.orientation.angle === 'number') ? screen.orientation.angle : (+window.orientation || 0); if (ang < 0) ang += 360;
  const iv = e.interval || 16, dt = iv > 1 ? iv / 1000 : iv; // Chrome ms, eski iOS saniye verir
  let yawR, pitR; if (ang === 90) { yawR = rr.beta; pitR = -rr.gamma; } else if (ang === 270) { yawR = -rr.beta; pitR = rr.gamma; } else { yawR = rr.gamma; pitR = rr.beta; }
  const dz = v => Math.abs(v || 0) < 0.9 ? 0 : v; gyroS.y = gyroS.y * 0.45 + dz(yawR) * 0.55; gyroS.p = gyroS.p * 0.45 + dz(pitR) * 0.55; yawR = gyroS.y; pitR = gyroS.p;
  const k = (settings.gx[adsOn() ? player.scope : player.fpp ? 'fpp' : 'tpp'] || 100) / 100 * Math.PI / 180 * Math.min(dt, 0.05);
  player.yaw += (yawR || 0) * k * (settings.gyroInvX ? -1 : 1); player.pitch = clamp(player.pitch + (pitR || 0) * k * (settings.gyroInvY ? -1 : 1), -1.2, 1.0);
}
// ekran yenileme hızını ölç (FPS seçenekleri yalnız desteklenenler)
// en az 60 Hz kabul edilir (yükleme sırasında ölçüm düşük çıkabilir); 90/120 Hz ekranlar ölçülerek açılır
function measureHz() { let n = 0, t0 = 0; const f = t => { if (!t0) t0 = t; if (++n < 90) requestAnimationFrame(f); else { const hz = 1000 * 89 / (t - t0); displayHz = Math.max(displayHz, hz > 105 ? 120 : hz > 80 ? 90 : 60); } }; requestAnimationFrame(f); }
measureHz();

const PANELS = {
  msg: () => `<h2>MESAJLAR <button class="x">KAPAT</button></h2><p>Mesajlaşma çevrim içi sunucu gerektirir; bu web sürümünde yok.</p><div class="q"><div><b>Sistem</b><small style="display:block">Son Cephe'ye hoş geldin! Görevlerini her gün kontrol etmeyi unutma.</small></div></div>`,
  inv: () => `<h2>ENVANTER <button class="x">KAPAT</button></h2><p>Lobide elindeki silahı seç. Maçta iki silah, sağlık çantası ve el bombası taşırsın; yerdeki eşyalar otomatik toplanır.</p>
    <div class="grid">${['M416', 'AKM'].map(w => `<div class="tile ${prof.weapon === w ? 'sel' : ''}" data-w="${w}"><b>${w}</b>${w === 'M416' ? '5.56 mm · hızlı atış · az tepme' : '7.62 mm · yüksek hasar · sert tepme'}</div>`).join('')}
    <div class="tile"><b>Kask Sv.2</b>Maçta zırhla birlikte</div><div class="tile"><b>Sırt çantası</b>Sağlık ve bomba taşır</div></div>`,
  char: () => `<h2>KARAKTER <button class="x">KAPAT</button></h2><div class="grid">${[['Erkek', 'Ali'], ['Askim', 'Esma']].map(([k, n]) => `<div class="tile ${prof.char === k ? 'sel' : ''}" data-c="${k}"><b>${n}</b>${k === 'Erkek' ? 'Erkek asker' : 'Kadın asker'}</div>`).join('')}</div>
    <label>Oyuncu adı</label><input type="text" id="nameIn" maxlength="16" value="${esc(prof.name)}">`,
  quest: () => { ensureQuests(); return `<h2>GÜNLÜK GÖREVLER <button class="x">KAPAT</button></h2>${QUESTS.map(q => { const s = prof.quests[q.id], done = s.p >= q.n; return `<div class="q"><div style="flex:1"><b>${q.t}</b><small> · +${q.r} XP</small><div class="pb"><i style="width:${Math.min(100, s.p / q.n * 100)}%"></i></div><small>${Math.min(s.p, q.n)} / ${q.n}</small></div><button data-q2="${q.id}" ${!done || s.c ? 'disabled' : ''} class="${done && !s.c ? 'gold' : ''}">${s.c ? 'ALINDI' : 'ÖDÜLÜ AL'}</button></div>`; }).join('')}<small>Görevler her gün sıfırlanır.</small>`; },
  prof: () => `<h2>PROFİL <button class="x">KAPAT</button></h2><div class="pfhead"><div class="av big">${esc(prof.name.slice(0, 1).toUpperCase())}</div><div style="flex:1"><label>Oyuncu adı</label><div class="srch"><input type="text" id="pfName" maxlength="16" value="${esc(prof.name)}" autocomplete="off"><button id="pfSave" class="gold">KAYDET</button></div>
    <small>ID ${esc(prof.id)} · Seviye ${prof.level} · ${prof.xp}/${xpFor(prof.level)} XP</small><div class="pb"><i style="width:${Math.min(100, prof.xp / xpFor(prof.level) * 100)}%"></i></div></div></div>
    <label>Karakter</label><div class="grid">${[['Erkek', 'Ali'], ['Askim', 'Esma']].map(([k, n]) => `<div class="tile ${prof.char === k ? 'sel' : ''}" data-c="${k}"><b>${n}</b>${k === 'Erkek' ? 'Erkek asker' : 'Kadın asker'}</div>`).join('')}</div>
    ${PANELS.stats().replace(/<h2>.*?<\/h2>/, '<h3 style="margin:14px 0 6px">İSTATİSTİKLER</h3>')}`,
  stats: () => `<h2>İSTATİSTİKLER <button class="x">KAPAT</button></h2><div class="stat"><div><b>${prof.matches}</b>Maç</div><div><b>${prof.wins}</b>Zafer</div><div><b>${prof.kills}</b>Etkisiz</div><div><b>${prof.best}</b>En çok (tek maç)</div><div><b>${prof.dmg}</b>Toplam hasar</div><div><b>${Math.round(prof.time / 60)} dk</b>Hayatta kalma</div></div>
    <h3 style="margin:16px 0 6px">Maç geçmişi</h3>${prof.history.length ? prof.history.map(h => `<div class="q"><span>${esc(h.d)}</span><span><b>#${h.place}</b> · ${h.kills} etkisiz · ${h.z || 0} zombi · ${h.dmg} hasar · +${h.xp} XP</span></div>`).join('') : '<p>Henüz maç yok.</p>'}`,
};
function openPanel(k) { if (k === 'set') return openSettings(); panel(PANELS[k]()); const b = $('pbox');
  for (const t of b.querySelectorAll('[data-w]')) t.onclick = () => { prof.weapon = t.dataset.w; saveProf(); lobby?.rig.attachWeapon(prof.weapon); openPanel('inv'); };
  for (const t of b.querySelectorAll('[data-c]')) t.onclick = () => { prof.char = t.dataset.c; saveProf(); setLobbyChar(); openPanel(k); };
  if ($('pfSave')) { const sv = () => { const v = cleanName($('pfName').value); if (!v || v.length < 2) { toast('Ad en az 2 karakter olmalı'); return; } prof.name = v; saveProf(); refreshProfile(); try { pubNow(); } catch {} toast('Ad kaydedildi: ' + v); openPanel('prof'); }; $('pfSave').onclick = sv; $('pfName').addEventListener('keydown', e => { if (e.key === 'Enter') sv(); }); }
  $('nameIn')?.addEventListener('input', e => { prof.name = e.target.value.trim().slice(0, 16) || 'Asker'; saveProf(); refreshProfile(); });
  for (const t of b.querySelectorAll('[data-q2]')) t.onclick = () => { const q = QUESTS.find(q => q.id === t.dataset.q2); prof.quests[q.id].c = true; addXp(q.r); saveProf(); refreshProfile(); openPanel('quest'); }; }
for (const b of document.querySelectorAll('.menu button')) b.onclick = () => openPanel(b.dataset.p);
$('profBtn').onclick = () => openPanel('prof'); $('gearBtn').onclick = openSettings;
for (const b of document.querySelectorAll('.fslot')) b.onclick = () => { const g = b.dataset.g; if (g && NET.pres.has(g)) { inviteFr(g); setTimeout(slotsUi, 300); } else openFriends(); };
$('addFr').onclick = openFriends;
$('diffCard').onclick = () => { settings.diff = (settings.diff + 1) % 3; saveSet(); $('diffName').textContent = DIFF[settings.diff]; };
$('mapCard').onclick = () => panel(`<h2>HARİTA SEÇİMİ <button class="x">KAPAT</button></h2><div class="grid"><div class="tile sel"><img src="img/harita.jpg" alt="" style="width:100%;border-radius:6px"><b>Yıkık Şehir</b>520 m · gün batımı, gece zombileri</div></div><p><small>Bu web sürümünde tek harita var. Unity sürümündeki 2 km harita mobil derlemede.</small></p>`);
$('modeCard').onclick = () => panel(`<h2>OYUN MODU <button class="x">KAPAT</button></h2><div class="grid"><div class="tile ${NET.sq ? '' : 'sel'}"><b>Tek kişilik</b>Teröristlere ve gece zombilerine karşı</div><div class="tile ${NET.sq ? 'sel' : ''}"><b>Takım (en fazla 4)</b>ARKADAŞLAR'dan arkadaşını davet et; lider başlatınca birlikte aynı noktaya inersiniz</div></div><p><small>Takım kurmak için sol alttaki ARKADAŞLAR bölümünü kullan.</small></p><div class="row"><button class="gold" id="goFr">ARKADAŞLAR</button></div>`) || ($('goFr').onclick = openFriends);
$('startBtn').onclick = (auto) => { initAudio(); if (state !== 'lobby') return;
  if (NET.sq && auto !== true) { if (!isLeader()) { toast('Maçı takım lideri başlatır. Hazırsın.'); return; } const yaw = rand(0, 6.28), x = rand(-150, 150), z = rand(-150, 150); NET.spawn = { x, z, y: yaw }; sqPres({ go: { t: Date.now(), x, z, y: yaw } }); }
  startMatch().catch(e => { console.error(e); $('loadTxt').textContent = 'Yükleme hatası: ' + e.message; }); };
function refreshProfile() { $('pName').textContent = prof.name; $('pId').textContent = 'ID ' + prof.id; $('pLv').textContent = `Sv. ${prof.level}`; $('profBtn').title = `${prof.xp}/${xpFor(prof.level)} XP`; $('pXp').style.width = prof.xp / xpFor(prof.level) * 100 + '%'; $('diffName').textContent = DIFF[settings.diff]; }

// ------------------------------------------------------------------ lobi sahnesi
// Lobi.PNG arka planı (karakter ve arayüz çıkarılmış) + üstünde gerçek zamanlı 3B asker ve köpek
const LB = { w: 1846, h: 852, cx: 0.478, head: 0.04, feet: 0.893 };
function imgPx(u, v) { const W = innerWidth, H = innerHeight, s = Math.max(W / LB.w, H / LB.h); return [(W - LB.w * s) / 2 + u * LB.w * s, (H - LB.h * s) / 2 + v * LB.h * s]; }
function lobbyCam() { // karakteri resimdeki askerin yerine ve boyuna oturt
  const W = innerWidth, H = innerHeight, [px, pyH] = imgPx(LB.cx, LB.head), pyF = imgPx(LB.cx, LB.feet)[1];
  const nx = px / W * 2 - 1, nh = 1 - pyH / H * 2, nf = 1 - pyF / H * 2; camera.fov = 30; camera.aspect = W / H; camera.updateProjectionMatrix();
  const t = Math.tan(Math.PI / 12), D = (lobby?.h || 1.8) / (t * (nh - nf)); camera.position.set(-nx * D * t * camera.aspect, -nf * D * t, D); camera.rotation.set(0, 0, 0); camera.updateMatrixWorld(); }
function imgToWorld(u, v, z) { const [px, py] = imgPx(u, v); const p = new V3(px / innerWidth * 2 - 1, 1 - py / innerHeight * 2, 0.5).unproject(camera), d = p.sub(camera.position).normalize(); return camera.position.clone().addScaledVector(d, (z - camera.position.z) / d.z); }
function buildLobby() {
  gfxCtx = 'lobi'; const g = new THREE.Group(); scene.add(g); sky.visible = false; scene.fog.near = 500; scene.fog.far = 3000;
  const shadowG = new THREE.Mesh(new THREE.PlaneGeometry(30, 30), new THREE.ShadowMaterial({ opacity: 0.55 })); shadowG.rotation.x = -Math.PI / 2; shadowG.receiveShadow = true; g.add(shadowG);
  // ışık: arkada gün batımı (gölgeyi öne düşürür), önden sıcak ana ışık, yerden yansıma
  const rim = new THREE.DirectionalLight(0xff9a48, 4.2); rim.position.set(1.4, 4.5, -8); rim.castShadow = true; rim.shadow.mapSize.set(1024, 1024); Object.assign(rim.shadow.camera, { left: -3, right: 3, top: 3, bottom: -3, near: 1, far: 22 }); rim.shadow.bias = -0.0005;
  const key = new THREE.DirectionalLight(0xffe0bc, 2.6); key.position.set(-3, 4.5, 7); const fill = new THREE.PointLight(0xffb070, 5, 8, 1.5); fill.position.set(1.2, 0.5, 2.4);
  g.add(rim, rim.target, key, key.target, fill); key.target.position.set(0, 0.9, 0); rim.target.position.set(0, 0.5, 0);
  lobby = { group: g, t: 0, rot: 0, drag: null, idle: 0, stage: new THREE.Group(), smokeT: 0, h: 1.8 }; g.add(lobby.stage);
  const d = new Rig('Kopek', clipsFrom('Kopek')); d.root.position.set(0.82, 0, 0.42); d.root.rotation.y = -0.45; g.add(d.root); d.play('Dog_Sit'); lobby.dog = d;
  setLobbyChar(); lobbyMates();
  hemi.intensity = 1.25; hemi.color.set(0xffd2a8); hemi.groundColor.set(0x4a3a2c); sun.intensity = 0; sun.castShadow = false;
  baseExposure = 1.15; renderer.toneMappingExposure = baseExposure * settings.bright;
  applyQuality(); lobbyCam();
  const down = (x) => { lobby.drag = x; lobby.dragSum = 0; lobby.idle = 0; }, move = (x) => { if (lobby?.drag != null) { lobby.rot += (x - lobby.drag) * 0.012; lobby.dragSum += Math.abs(x - lobby.drag); lobby.drag = x; } }, up = () => { if (lobby && lobby.drag != null && lobby.dragSum < 6 && !(lobby.emoteT > 0)) { const pool = lobby.rig.clips.Emote_Yes ? ['Reload_Rifle', 'Emote_Yes', 'Fire_Rifle', 'Lobby_FoldArms', 'Emote_Dance'] : ['Reload_Rifle', 'Idle', 'Fire_Rifle']; const e = pool[Math.random() * pool.length | 0];
    lobby.rig.play(e, 0.25, 1, !/Idle|FoldArms|Dance/.test(e)); lobby.emoteT = e === 'Fire_Rifle' ? 1.2 : e === 'Emote_Dance' ? 4 : e === 'Lobby_FoldArms' ? 3.5 : 2.6; } if (lobby) lobby.drag = null; };
  canvas.onpointerdown = e => state === 'lobby' && !editing && down(e.clientX);
  if (!buildLobby.bound) { buildLobby.bound = true; addEventListener('pointermove', e => state === 'lobby' && move(e.clientX)); addEventListener('pointerup', up); }
}
function setLobbyChar() {
  if (!lobby) return; if (lobby.rig) lobby.stage.remove(lobby.rig.root);
  const r = new Rig(prof.char === 'Askim' ? 'Askim' : 'Erkek', clipsFrom('Erkek')); r.attachWeapon(prof.weapon); r.attachHelmet(); r.play('Idle'); lobby.stage.add(r.root); lobby.rig = r;
  lobby.h = r.root.userData.size?.y || 1.8; if (state === 'lobby') lobbyCam();
}
function updateLobby(dt) {
  const l = lobby; if (!l || editing) return; l.t += dt; l.idle += dt;
  if (l.drag == null && l.idle > 3) l.rot += (0 - l.rot) * Math.min(1, dt * 1.5);
  l.stage.rotation.y = l.rot; const still = r => { r.carry = 'lobi'; if (r._pn !== r.curName) { r._pn = r.curName; r._pt = 0; } if ((r._pt = (r._pt || 0) + dt) < 0.7 || r.curName !== 'Idle') r.mixer.update(dt); leftHandIK(r); }; still(l.rig); l.dog.mixer.update(dt); if (l.mates) for (const o of l.mates.values()) still(o.rig);
  if (l.emoteT > 0) { l.emoteT -= dt; if (l.emoteT <= 0) { l.rig.play('Idle', 0.4); l.t = 1.5; } }
  // bekleme çeşitliliği: arada bir etrafa bakma
  if (!(l.emoteT > 0) && l.rig.curName !== 'Idle') l.rig.play('Idle', 0.3);
  // arka plandaki yangınlardan yükselen hareketli duman
  l.smokeT -= dt; if (l.smokeT <= 0) { l.smokeT = 0.45; for (const [u, v, s] of [[0.578, 0.43, 3.5], [0.735, 0.3, 6], [0.205, 0.55, 3]]) sprite(smokeTex, imgToWorld(u + rand(-0.006, 0.006), v, -70), rand(s, s * 1.6), 8, { color: 0x2e2a27, grow: 0.3, vy: 2.2, op: 0.55 }); }
  updateFx(dt);
}
// ------------------------------------------------------------------ çevrim içi: arkadaşlar ve takım
// Gerçek bağlantı: Claude artifact altyapısı. room = oyunu şu an açık olan oyuncular (anlık), db = kalıcı oyuncu kayıtları.
// Sahte oyuncu yok: listede yalnızca bu oyunu gerçekten açmış kişiler görünür.
const GID_RE = /^\d{9}$/, SQ_RE = /^[a-z0-9]{8}$/;
function gidOf(uid) { let h = 2166136261 >>> 0; for (let i = 0; i < uid.length; i++) { h ^= uid.charCodeAt(i); h = Math.imul(h, 16777619) >>> 0; } return String(100000000 + h % 900000000); }
const FR = Object.assign({ list: {}, out: {}, red: {} }, store.get('arkadas', {})); // gid -> { n: ad }
const saveFr = () => store.set('arkadas', FR);
const NET = { st: 'bekle', conn: false, uid: null, gid: null, room: null, db: null, pres: new Map(), docs: new Map(), sq: null, sqRoom: null, sqPeers: [], inv: new Set(), ignInv: new Set(), dbOk: true, dbBusy: false, lastDb: '', mates: new Map(), seenGo: 0, spawn: null, goSent: null, shots: 0, tickT: 0, toastFor: '' };
const cleanName = v => String(v ?? '').replace(/[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u202a-\u202e\u2066-\u2069]/g, '').trim().slice(0, 16) || 'Oyuncu';
const gids = (a, n) => Array.isArray(a) ? a.filter(x => typeof x === 'string' && GID_RE.test(x)).slice(0, n) : [];
function cleanPub(o, uid) { // başkasından gelen veri: doğrula, sadeleştir (güvenilmez)
  if (!o || typeof o !== 'object' || !GID_RE.test(o.gid || '')) return null; if (uid && gidOf(uid) !== o.gid) return null; // ID kimliğe bağlı: taklit edilemez
  return { gid: o.gid, n: cleanName(o.n), lv: clamp(Math.floor(+o.lv) || 1, 1, 999), fr: gids(o.fr, 60), rd: gids(o.rd, 60), inv: gids(o.inv, 8), sq: SQ_RE.test(o.sq || '') ? o.sq : null, st: o.st === 'mac' ? 'mac' : 'lobi', ok: !!uid }; }
function known(g) { return NET.pres.get(g) || NET.docs.get(g) || null; }
function allKnown() { const m = new Map(NET.docs); for (const [g, v] of NET.pres) m.set(g, v); return [...m.values()]; }
function myPub() { return { gid: NET.gid, n: cleanName(prof.name), lv: prof.level, fr: Object.keys(FR.list).concat(Object.keys(FR.out)).slice(0, 60), rd: Object.keys(FR.red).slice(-60), inv: [...NET.inv].slice(0, 8), sq: NET.sq?.code || null, st: state === 'game' ? 'mac' : 'lobi' }; }
async function pubNow() {
  if (NET.st !== 'bagli') return; const p = myPub(); NET.room.presence({ sc: p }).catch(() => {});
  if (!NET.db || !NET.dbOk || NET.dbBusy) return; const { st, ...keep } = p; const k = JSON.stringify(keep); if (k === NET.lastDb) return;
  NET.dbBusy = true; NET.lastDb = k;
  try { await NET.db.doc('oyuncular/' + NET.uid).set({ ...keep, t: Date.now() }); } catch (e) { if (e?.code === 'invalid_argument' || e?.code === 'not_granted' || e?.code === 'revoked') NET.dbOk = false; }
  NET.dbBusy = false; const { st: _s, ...k2 } = myPub(); if (JSON.stringify(k2) !== NET.lastDb) pubNow(); }
async function netInit() {
  if (!window.claude?.use) { NET.st = 'yok'; netUi(); return; }
  NET.st = 'baglaniyor'; netUi();
  const tm = setTimeout(() => { if (NET.st === 'baglaniyor') { NET.st = 'yavas'; netUi(); } }, 12000);
  const [user, room, db] = await Promise.all(['user', 'room', 'db'].map(n => window.claude.use(n).catch(() => null)));
  clearTimeout(tm); NET.room = room; NET.db = db;
  const uid = user ? await user.id().catch(() => null) : null;
  if (!uid || !room) { NET.st = 'yok'; netUi(); return; }
  NET.uid = uid; NET.gid = gidOf(uid); prof.id = NET.gid; saveProf(); refreshProfile(); NET.st = 'bagli';
  room.onConnection(c => { NET.conn = c; netUi(); });
  room.onPeers(ch => readPeers(ch.peers), () => { NET.st = 'yok'; NET.pres.clear(); netUi(); });
  if (db) { let first = true; const lt = setTimeout(() => { if (first) netUi(); }, 10000);
    try { db.collection('oyuncular').limit(500).onSnapshot(s => { first = false; clearTimeout(lt); NET.docs.clear(); for (const d of s.docs) { const v = cleanPub(d.data(), d.id); if (v && v.gid !== NET.gid) NET.docs.set(v.gid, v); } netChanged(); }, () => { clearTimeout(lt); }); } catch {} }
  pubNow(); netUi();
}
function readPeers(peers) { NET.pres = new Map(); NET.online = 0;
  setTimeout(() => { try { slotsUi(); } catch {} }, 0);
  for (const p of peers) { if (p.kind !== 'viewer') continue; NET.online++; if (p.isMe) continue; const v = cleanPub(p.presence?.sc, p.by); if (v && v.gid !== NET.gid) NET.pres.set(v.gid, { ...v, online: true }); }
  netChanged(); }
function netChanged() {
  let dirty = false; const me = NET.gid;
  for (const v of allKnown()) { const g = v.gid;
    if (FR.out[g] && v.fr.includes(me)) { FR.list[g] = { n: v.n }; delete FR.out[g]; dirty = true; toast(`${v.n} arkadaşlık isteğini kabul etti`); }
    else if (FR.out[g] && v.rd.includes(me)) { delete FR.out[g]; dirty = true; toast(`${v.n} arkadaşlık isteğini reddetti`); }
    if (FR.list[g] && FR.list[g].n !== v.n) { FR.list[g].n = v.n; dirty = true; } }
  if (dirty) { saveFr(); pubNow(); }
  checkInvite(); netUi(); }
function incoming() { const me = NET.gid; return allKnown().filter(v => v.fr.includes(me) && !FR.list[v.gid] && !FR.red[v.gid] && !FR.out[v.gid]); }
function sendReq(g) { const v = known(g); if (!v || g === NET.gid) return; if (v.fr.includes(NET.gid)) { FR.list[g] = { n: v.n }; toast(`${v.n} artık arkadaşın`); } else { FR.out[g] = { n: v.n }; toast(`İstek gönderildi: ${v.n}`); } delete FR.red[g]; saveFr(); pubNow(); netUi(); }
function acceptReq(g) { const v = known(g); FR.list[g] = { n: v ? v.n : 'Oyuncu' }; delete FR.red[g]; saveFr(); pubNow(); toast(`${FR.list[g].n} arkadaş listene eklendi`); netUi(); }
function rejectReq(g) { FR.red[g] = { n: known(g)?.n || '' }; saveFr(); pubNow(); netUi(); }
function removeFr(g) { delete FR.list[g]; delete FR.out[g]; NET.inv.delete(g); saveFr(); pubNow(); netUi(); }
// takım (kombi): davet, katılma, ortak maç başlatma
function makeCode() { const a = 'abcdefghijkmnpqrstuvwxyz23456789', r = crypto.getRandomValues(new Uint8Array(8)); let s = ''; for (const x of r) s += a[x % a.length]; return s; }
async function inviteFr(g) { if (NET.st !== 'bagli') return; const v = NET.pres.get(g); if (!v) { toast('Arkadaşın şu an çevrim içi değil'); return; }
  if (!NET.sq) await joinSquad(makeCode(), NET.gid); if (sqMembers().length >= 4) { toast('Takım dolu (4 kişi)'); return; }
  NET.inv.add(g); pubNow(); toast(`Davet gönderildi: ${v.n}`); netUi(); }
function checkInvite() { const me = NET.gid; let inv = null;
  for (const v of NET.pres.values()) if (FR.list[v.gid] && v.inv.includes(me) && v.sq && v.sq !== NET.sq?.code && !NET.ignInv.has(v.gid + ':' + v.sq)) { inv = v; break; }
  const t = $('invToast'), key = inv ? inv.gid + ':' + inv.sq : '';
  if (key === NET.toastFor) return; NET.toastFor = key;
  if (!inv) { t.classList.remove('on'); return; }
  t.querySelector('b').textContent = inv.n; t.classList.add('on'); play('esya_al', null, 0.6);
  $('invYes').onclick = () => { t.classList.remove('on'); NET.toastFor = ''; joinSquad(inv.sq, inv.gid); };
  $('invNo').onclick = () => { NET.ignInv.add(key); t.classList.remove('on'); NET.toastFor = ''; }; }
async function joinSquad(code, leader) {
  if (NET.sq?.code === code) return; await leaveSquad(true);
  NET.sq = { code, leader }; NET.seenGo = Date.now();
  try { const r = await NET.room.join('takim-' + code); if (NET.sq?.code !== code) { r.leave(); return; } NET.sqRoom = r;
    r.onPeers(ch => sqRead(ch.peers), () => { leaveSquad(); toast('Takım bağlantısı koptu'); }); sqPres(); if (leader !== NET.gid) toast('Takıma katıldın'); }
  catch (e) { NET.sq = null; toast('Takıma katılınamadı'); }
  pubNow(); netUi(); lobbyMates(); }
async function leaveSquad(silent) { const r = NET.sqRoom; NET.sqRoom = null; NET.sq = null; NET.inv.clear(); NET.sqPeers = []; clearMates(); if (r) { try { await r.leave(); } catch {} }
  if (!silent) { pubNow(); netUi(); lobbyMates(); } }
function sqPres(extra = {}) { if (!NET.sqRoom) return; NET.sqRoom.presence({ u: { gid: NET.gid, n: cleanName(prof.name), lv: prof.level, ch: prof.char === 'Askim' ? 'Askim' : 'Erkek', w: prof.weapon === 'AKM' ? 'AKM' : 'M416' }, ...extra }).catch(() => {}); }
function sqRead(peers) { const out = [];
  for (const p of peers) { if (p.kind !== 'viewer' || p.isMe) continue; const u = p.presence?.u; if (!u || !GID_RE.test(u.gid || '') || (p.by && gidOf(p.by) !== u.gid) || u.gid === NET.gid) continue;
    const go = p.presence.go, g = p.presence.g;
    out.push({ peer: p.peer, gid: u.gid, n: cleanName(u.n), lv: clamp(Math.floor(+u.lv) || 1, 1, 999), ch: u.ch === 'Askim' ? 'Askim' : 'Erkek', w: u.w === 'AKM' ? 'AKM' : 'M416',
      go: go && Number.isFinite(go.t) && Number.isFinite(go.x) && Number.isFinite(go.z) && Number.isFinite(go.y) ? { t: go.t, x: clamp(go.x, -HALF, HALF), z: clamp(go.z, -HALF, HALF), y: go.y } : null,
      g: g && [g.x, g.y, g.z, g.r, g.p, g.h, g.s].every(Number.isFinite) ? { ...g, dn: g.dn ? 1 : 0, u: g.u ? 1 : 0, rv: GID_RE.test(g.rv || '') ? g.rv : null, rd: GID_RE.test(g.rd || '') ? g.rd : null, rt: Number.isFinite(g.rt) ? g.rt : 0 } : null }); }
  NET.sqPeers = out.slice(0, 3);
  // lider ayrıldıysa liderlik en küçük ID'ye geçer
  if (NET.sq && out.some(m => m.gid === NET.sq.leader)) NET.sq.seenL = true; // lider bir kez görüldükten sonra ayrılırsa liderlik devredilir
  if (NET.sq && NET.sq.seenL && NET.sq.leader !== NET.gid && !out.some(m => m.gid === NET.sq.leader)) { NET.sq.leader = [NET.gid, ...out.map(m => m.gid)].sort()[0]; NET.sq.seenL = false; }
  const L = out.find(m => m.gid === NET.sq?.leader);
  if (L?.go && L.go.t > NET.seenGo && state === 'lobby' && Date.now() - L.go.t < 30000) { NET.seenGo = L.go.t; NET.spawn = L.go; toast('Lider maçı başlattı'); $('startBtn').onclick(true); }
  netUi(); lobbyMates(); }
function sqMembers() { return NET.sq ? [{ gid: NET.gid, n: cleanName(prof.name), lv: prof.level, me: true }, ...NET.sqPeers] : []; }
const isLeader = () => !NET.sq || NET.sq.leader === NET.gid;
// maç içi: konum yayını ve takım arkadaşlarının çizimi
// hasar tepkisi: kurşunun geldiği yöne göre (modelde ileri +Z, sol +X)
function hitClip(pos, yaw, src) { if (!src) return 'Hit_Front'; const dx = src.x - pos.x, dz = src.z - pos.z, f = dx * Math.sin(yaw) + dz * Math.cos(yaw), l = dx * Math.cos(yaw) - dz * Math.sin(yaw);
  return Math.abs(f) >= Math.abs(l) ? (f >= 0 ? 'Hit_Front' : 'Hit_Back') : (l > 0 ? 'Hit_Left' : 'Hit_Right'); }
const MATE_ANIM = new Set(['Rifle_Hold', 'Fire_Rifle', 'Run_F', 'Walk_F', 'Rifle_Sprint', 'Crouch_Idle', 'Crouch_Walk_F', 'Prone_Idle', 'Prone_Crawl_F', 'Reload_Rifle', 'Freefall', 'Parachute', 'Jump_Air', 'Death_Forward', 'Knife_Attack', 'Grenade_Throw', 'Vehicle_Driver', 'Idle',
  // kütüphane klipleri (eski sürümlerin sıra numaraları bozulmasın diye sona eklendi)
  'Walk_B', 'Walk_L', 'Walk_R', 'Sprint_F', 'Crouch_Walk_B', 'Crouch_Walk_L', 'Crouch_Walk_R', 'Climb_1m', 'Roll', 'Jump_Land', 'Death_Back', 'Hit_Knockback',
  'Heal_Use', 'Revive_Kneel', 'Pickup', 'Downed_Crawl', 'Hit_Chest', 'Hit_Head', 'Hit_Front', 'Hit_Back', 'Hit_Left', 'Hit_Right', 'Pistol_Hold', 'Pistol_Fire', 'Pistol_Reload']);
const ANIM_ID = [...MATE_ANIM];
function netTick(dt) { if (!NET.sqRoom || !player) return; NET.tickT -= dt;
  if (NET.tickT <= 0) { NET.tickT = 0.1; const p = player, r2 = v => Math.round(v * 100) / 100;
    NET.sqRoom.presence({ g: { x: r2(p.pos.x), y: r2(p.pos.y), z: r2(p.pos.z), r: r2(p.yaw), p: r2(p.pitch), h: Math.round(p.hp), s: NET.shots, a: Math.max(0, ANIM_ID.indexOf(p.rig.curName)), k: p.kills, gn: Math.max(0, GUN_ID.indexOf(p.gun)), al: p.alive ? 1 : 0, dn: p.downed ? 1 : 0, u: p.holstered ? 1 : 0, rv: NET.rv || null, rd: NET.rd || null, rt: NET.rt || 0 } }).catch(() => {}); }
  const seen = new Set();
  for (const m of NET.sqPeers) { if (!m.g) continue; seen.add(m.peer); let o = NET.mates.get(m.peer);
    if (!o) { const rig = new Rig(m.ch, CLIPS); rig.attachWeapon(m.w); scene.add(rig.root); rig.root.position.set(m.g.x, m.g.y, m.g.z); o = { rig, s: m.g.s, tag: nameTag(m.n), dnTag: nameTag('YARALI'), dead: false, rtSeen: m.g.rt }; o.dnTag.position.y = 1.1; o.dnTag.visible = false; rig.root.add(o.tag, o.dnTag); NET.mates.set(m.peer, o); }
    o.m = m; const rp = o.rig.root.position; rp.lerp(new V3(m.g.x, m.g.y, m.g.z), Math.min(1, dt * 10)); o.rig.root.rotation.y = m.g.r + Math.PI;
    const an = ANIM_ID[clamp(m.g.a | 0, 0, ANIM_ID.length - 1)];
    if (!m.g.al) { if (!o.dead) { o.dead = true; o.rig.play('Death_Forward', 0.15, 1, true); feed(`${m.n} etkisiz hale getirildi`); } }
    else if (m.g.dn) { o.dead = false; o.rig.play('Prone_Idle', 0.2); }
    else { o.dead = false; o.rig.play(an, 0.2); }
    { const w = GUN_ID[m.g.gn | 0] || 'M416'; if (o.w !== w && ASSETS[w]) { o.w = w; o.rig.attachWeapon(w); } } // arkadaş silah değiştirince elindeki model de değişir
    o.dnTag.visible = !!m.g.dn && !!m.g.al; o.rig.holstered = !!m.g.u;
    if (m.g.rd === NET.gid && m.g.rt && m.g.rt !== o.rtSeen) { o.rtSeen = m.g.rt; if (player.downed) revivePlayer(m.n); }
    if (m.g.rv === NET.gid && player.downed) msg(`${m.n} seni kaldırıyor…`, 0.6);
    if (m.g.s !== o.s) { o.s = m.g.s; const mz = o.rig.muzzleWorld(new V3()); muzzle(mz); const d = new V3(Math.sin(m.g.r) * Math.cos(m.g.p), Math.sin(m.g.p), Math.cos(m.g.r) * Math.cos(m.g.p)).normalize(); tracer(mz, mz.clone().addScaledVector(d, 70)); play(GUNS[GUN_ID[m.g.gn | 0] || 'M416'].snd, mz, 0.8, rand(0.95, 1.05), 260); }
    o.rig.mixer.update(dt); if (!o.dead) leftHandIK(o.rig, m.g.p); }
  for (const [k, o] of NET.mates) if (!seen.has(k)) { scene.remove(o.rig.root); NET.mates.delete(k); }
  mateRows(); }
function clearMates() { for (const o of NET.mates.values()) scene.remove(o.rig.root); NET.mates.clear(); mateRows(); }
function nameTag(text) { const c = document.createElement('canvas'); c.width = 256; c.height = 64; const g = c.getContext('2d'); g.font = '700 30px Oswald, sans-serif'; g.textAlign = 'center'; g.lineWidth = 6; g.strokeStyle = 'rgba(0,0,0,.75)'; g.strokeText(text, 128, 42); g.fillStyle = '#8fd0ff'; g.fillText(text, 128, 42);
  const s = new THREE.Sprite(new THREE.SpriteMaterial({ map: new THREE.CanvasTexture(c), depthTest: false, transparent: true })); s.scale.set(1.6, 0.4, 1); s.position.y = 2.25; s.renderOrder = 10; return s; }
function mateRows() { const box = $('mates'); if (!box) return; const list = [...NET.mates.values()].map(o => o.m).filter(Boolean);
  if (box.childElementCount !== list.length) { box.textContent = ''; list.forEach((m, i) => { const r = document.createElement('div'); r.className = 'trow'; r.innerHTML = `<i class="tn">${i + 2}</i><b></b><span></span><div class="thb"><i></i></div>`; box.append(r); }); }
  list.forEach((m, i) => { const r = box.children[i]; r.querySelector('b').textContent = m.n; r.querySelector('span').textContent = m.g.al ? 'Hayatta' : 'Etkisiz'; r.querySelector('.thb i').style.width = clamp(m.g.h, 0, 100) + '%'; }); }
// lobi: takım arkadaşları yuvalarda ve 3B olarak karakterin yanında
const MATE_SPOT = [[-1.3, -1.3, 0.3], [1.95, -1.6, -0.3], [-2.4, -2.1, 0.45]];
function lobbyMates() { slotsUi(); if (!lobby) return; lobby.mates ||= new Map(); const want = new Map(NET.sqPeers.map(m => [m.peer, m]));
  for (const [k, o] of lobby.mates) if (!want.has(k)) { lobby.group.remove(o.root); lobby.mates.delete(k); }
  let i = 0; for (const [k, m] of want) { let o = lobby.mates.get(k); if (!o) { const r = new Rig(m.ch, clipsFrom('Erkek')); r.attachWeapon(m.w); r.attachHelmet(); r.play('Idle'); const tg = nameTag(m.n); tg.position.y = 2.0; r.root.add(tg); lobby.group.add(r.root); o = { root: r.root, rig: r }; lobby.mates.set(k, o); }
    const [x, z, ry] = MATE_SPOT[i++ % 3]; o.root.position.set(x, 0, z); o.root.rotation.y = ry; } }
function slotsUi() { const s = document.querySelectorAll('.fslot'), mem = NET.sqPeers;
  const onl = Object.keys(FR.list).filter(g => NET.pres.has(g) && !mem.some(m => m.gid === g)).map(g => NET.pres.get(g)); let k = 0;
  s.forEach((b, i) => { const m = mem[i], f = m ? null : onl[k++]; b.classList.toggle('full', !!m); b.classList.toggle('onf', !!f); b.dataset.g = f ? f.gid : ''; b.querySelector('.fn')?.remove();
    if (m || f) { const d = document.createElement('div'); d.className = 'fn'; d.innerHTML = '<i></i><b></b><small></small>'; const v = m || f; d.querySelector('i').textContent = (v.n || '?').slice(0, 1).toUpperCase(); d.querySelector('b').textContent = v.n;
      d.querySelector('small').textContent = m ? (m.gid === NET.sq?.leader ? '★ Lider · ' : '') + 'Sv.' + m.lv : (NET.inv.has(f.gid) ? 'Davet edildi' : '● Çevrim içi'); b.append(d); } });
  const n = incoming().length + (NET.toastFor ? 1 : 0); $('frBadge').textContent = n || ''; $('frBadge').style.display = n ? 'grid' : 'none';
  $('onl').textContent = NET.st === 'bagli' ? `ÇEVRİM İÇİ · ${Math.max(1, NET.online || 1)}` : NET.st === 'baglaniyor' || NET.st === 'yavas' ? 'BAĞLANIYOR…' : 'ÇEVRİMDIŞI MOD'; $('onl').classList.toggle('off', NET.st !== 'bagli');
  if (NET.sq) { $('modeName').textContent = `Takım (${sqMembers().length}/4)`; $('startBtn').firstChild.textContent = isLeader() ? 'BAŞLAT ' : 'HAZIR '; } else { $('modeName').textContent = 'Tek kişilik'; $('startBtn').firstChild.textContent = 'BAŞLAT '; } }
let toastT = 0;
function toast(t) { const e = $('toast'); e.textContent = t; e.classList.add('on'); clearTimeout(toastT); toastT = setTimeout(() => e.classList.remove('on'), 2800); }
// ARKADAŞLAR paneli
function frStatus(g) { const v = NET.pres.get(g); return v ? (v.st === 'mac' ? ['Maçta', 'mac'] : ['Lobide', 'on']) : ['Çevrim dışı', 'off']; }
function netUi() { if (state === 'lobby' || state === 'load') slotsUi(); if ($('pbox').dataset.k === 'fr' && $('panel').classList.contains('on')) { frLists(); if ($('frRes').childElementCount && GID_RE.test($('frIn').value)) frSearch(); } }
function openFriends() {
  panel(`<h2>ARKADAŞLAR <button class="x">KAPAT</button></h2>
  <div class="myid"><div><small>OYUNCU ID'N</small><b id="myGid"></b></div><button id="cpId">KOPYALA</button><span id="netSt"></span></div>
  <div class="srch"><input id="frIn" inputmode="numeric" maxlength="9" placeholder="Arkadaşının 9 haneli oyuncu ID'si" autocomplete="off"><button id="frGo" class="gold">ARA</button></div>
  <div id="frRes"></div><div id="frLists"></div>`, 'wide fr'); $('pbox').dataset.k = 'fr';
  $('frIn').addEventListener('input', e => { e.target.value = e.target.value.replace(/\D/g, '').slice(0, 9); });
  $('frIn').addEventListener('keydown', e => { if (e.key === 'Enter') frSearch(); }); $('frGo').onclick = frSearch;
  $('cpId').onclick = () => { navigator.clipboard?.writeText(prof.id).then(() => toast('ID kopyalandı'), () => toast('Kopyalanamadı: ' + prof.id)); };
  frLists(); }
function frSearch() { const id = $('frIn').value.trim(), out = $('frRes'); out.textContent = '';
  if (!GID_RE.test(id)) { out.innerHTML = '<p class="warn2">9 haneli bir oyuncu ID\'si gir.</p>'; return; }
  if (id === NET.gid || id === prof.id) { out.innerHTML = '<p class="warn2">Bu senin ID\'n.</p>'; return; }
  if (NET.st !== 'bagli') { out.innerHTML = '<p class="warn2">Arama için çevrim içi bağlantı gerekiyor. Bu görünümde bağlantı yok.</p>'; return; }
  const v = known(id); if (!v) { out.innerHTML = '<p class="warn2">Bu ID ile oyuncu bulunamadı. Arkadaşının oyunu açmış olması gerekir.</p>'; return; }
  out.innerHTML = frCard(v, 'srch'); bindFr(out); }
function frCard(v, kind) { const [st, cls] = frStatus(v.gid), g = v.gid; let btn = '';
  if (kind === 'in') btn = `<button class="gold" data-ac="${g}">KABUL ET</button><button data-rj="${g}">REDDET</button>`;
  else if (kind === 'out') btn = `<span class="mut">İstek gönderildi</span><button data-rm="${g}">İPTAL</button>`;
  else if (kind === 'fr') btn = (NET.sqPeers.some(m => m.gid === g) ? '<span class="mut">Takımda</span>' : cls === 'on' ? `<button class="gold" data-iv="${g}">${NET.inv.has(g) ? 'DAVET EDİLDİ' : 'TAKIMA DAVET ET'}</button>` : '') + `<button data-rm="${g}" title="Arkadaşlıktan çıkar">SİL</button>`;
  else btn = FR.list[g] ? '<span class="mut">Arkadaşın</span>' : FR.out[g] ? '<span class="mut">İstek gönderildi</span>' : `<button class="gold" data-rq="${g}">ARKADAŞ EKLE</button>`;
  return `<div class="frc"><div class="av">${esc(v.n.slice(0, 1).toUpperCase())}</div><div class="fi"><b>${esc(v.n)}</b><small>ID ${g} · Sv.${v.lv} · <em class="${cls}">● ${st}</em></small></div><div class="fb">${btn}</div></div>`; }
function bindFr(root) {
  for (const b of root.querySelectorAll('[data-rq]')) b.onclick = () => { sendReq(b.dataset.rq); frSearch(); };
  for (const b of root.querySelectorAll('[data-ac]')) b.onclick = () => acceptReq(b.dataset.ac);
  for (const b of root.querySelectorAll('[data-rj]')) b.onclick = () => rejectReq(b.dataset.rj);
  for (const b of root.querySelectorAll('[data-rm]')) b.onclick = () => removeFr(b.dataset.rm);
  for (const b of root.querySelectorAll('[data-iv]')) b.onclick = () => inviteFr(b.dataset.iv);
  root.querySelector('#sqLeave')?.addEventListener('click', () => leaveSquad()); }
function frLists() { const L = $('frLists'); if (!L) return; $('myGid').textContent = prof.id;
  $('netSt').textContent = NET.st === 'bagli' ? (NET.conn ? '● Bağlı' : '● Yeniden bağlanıyor…') : NET.st === 'baglaniyor' ? 'Bağlanıyor…' : NET.st === 'yavas' ? 'Bağlantı gecikiyor…' : '● Çevrimdışı'; $('netSt').className = NET.st === 'bagli' ? 'ok' : 'no';
  const sec = (t, a) => `<h3>${t}</h3>${a || '<p class="mut">—</p>'}`;
  const inc = incoming(), frs = Object.keys(FR.list).map(g => known(g) || { gid: g, n: cleanName(FR.list[g].n), lv: 1 }).sort((a, b) => (NET.pres.has(b.gid) - NET.pres.has(a.gid))), outs = Object.keys(FR.out).map(g => known(g) || { gid: g, n: cleanName(FR.out[g].n), lv: 1 });
  let h = '';
  if (NET.sq) h += `<h3>TAKIM (${sqMembers().length}/4) <button id="sqLeave">TAKIMDAN AYRIL</button></h3><div class="sqm">${sqMembers().map(m => `<span class="${m.me ? 'me' : ''}">${m.gid === NET.sq.leader ? '★ ' : ''}${esc(m.n)}${m.me ? ' (sen)' : ''}</span>`).join('')}</div><p class="mut">${isLeader() ? 'Lider sensin: BAŞLAT\'a basınca bütün takım aynı noktadan maça girer.' : 'Maçı takım lideri başlatır.'}</p>`;
  if (inc.length) h += sec(`GELEN İSTEKLER (${inc.length})`, inc.map(v => frCard(v, 'in')).join(''));
  h += sec(`ARKADAŞLARIM (${frs.length})`, frs.map(v => frCard(v, 'fr')).join(''));
  if (outs.length) h += sec('GÖNDERİLEN İSTEKLER', outs.map(v => frCard(v, 'out')).join(''));
  h += `<p class="note">${NET.st === 'bagli' ? (window.SC_VPS ? 'Arkadaşın oyunu aynı adresten açtığında ID\'si ile bulunur. Oyun adresini ona gönder.' : 'Arkadaşın bu oyunu açtığında ID\'si ile bulunur. Oyunu ona Claude\'daki <b>Paylaş</b> menüsünden göndermen gerekir. İstekler ve davetler ikiniz de oyundayken anında görünür.') : (window.SC_APP && !window.SC_SERVER ? 'Arkadaş ekleme ve takım için aşağıya oyun sunucunun adresini yaz.' : window.SC_VPS ? 'Oyun sunucusuna bağlanılamadı. Sunucu açıkken arkadaş ekleme ve takım çalışır.' : 'Çevrim içi özellikler bu görünümde kullanılamıyor (oturum açık değil veya bağlantı izni yok). Arkadaş ekleme ve takım, oyun Claude içinde açıldığında çalışır.')}${NET.sq ? ' Takımda düşmanlar ve zombiler her cihazda ayrı hesaplanır; takım arkadaşlarının konumu, canı ve atışları canlı paylaşılır.' : ''}</p>`;
  if (window.SC_APP) h += `<h3>OYUN SUNUCUSU</h3><div class="srch"><input id="srvIn" placeholder="wss://oyun.alanadin.com/ws" autocomplete="off" autocapitalize="off" spellcheck="false" value="${esc(window.SC_SERVER || '')}"><button id="srvGo" class="gold">KAYDET</button></div><p class="mut" id="srvMsg">Kendi sunucunun adresi. Alan adın varsa wss://alanadin/ws, yoksa ws://SUNUCU_IP:8080/ws yaz.</p>`;
  L.innerHTML = h; bindFr(L);
  const sg = $('srvGo'); if (sg) sg.onclick = () => { const v = $('srvIn').value.trim(); if (v && !/^wss?:\/\/[A-Za-z0-9.:-]+(\/[A-Za-z0-9._\/-]*)?$/.test(v)) { $('srvMsg').textContent = 'Adres wss://alan.adi/ws veya ws://IP:8080/ws biçiminde olmalı.'; return; } try { if (v) localStorage.setItem('sc_sunucu', v); else localStorage.removeItem('sc_sunucu'); } catch {} location.reload(); }; }

// lobi kıvılcımları (yangından yükselen közler)
{ const e = $('embers'); for (let i = 0; i < (TOUCH ? 16 : 26); i++) { const k = document.createElement('i'); const big = Math.random() < 0.25; k.style.cssText = `left:${(Math.random() * 100).toFixed(1)}%;animation-duration:${(6 + Math.random() * 7).toFixed(1)}s;animation-delay:${(-Math.random() * 12).toFixed(1)}s;--dx:${(Math.random() * 160 - 60).toFixed(0)}px;${big ? 'width:4px;height:4px;' : ''}`; e.append(k); } }
function clearLobby() { if (lobby) { scene.remove(lobby.group); lobby = null; } sky.visible = true; for (const f of fx) scene.remove(f.o); fx.length = 0; gfxCtx = 'savas'; }

// ------------------------------------------------------------------ başlangıç
async function boot() {
  resize(); bindTouch(); refreshProfile(); applySettings(); netInit().catch(() => { NET.st = 'yok'; netUi(); });
  if (settings.gyroMode !== 'kapali') enableGyro();
  const total = 25e6;
  try { await loadSet(LOBBY_SET, 'lobi', b => { $('loadBar').style.width = clamp(b / total * 100, 0, 100) + '%'; $('loadTxt').textContent = `Modeller yükleniyor… ${(b / 1e6).toFixed(1)} / ${(total / 1e6).toFixed(0)} MB`; }); }
  catch (e) { $('loadTxt').textContent = 'Yükleme hatası: ' + e.message; return; }
  state = 'lobby'; buildLobby(); showScr('lobby'); applyHud(settings.hud.L[settings.hud.cur]);
  frame();
  setTimeout(measureHz, 1500);
  // oyun dosyalarını arka planda önceden indir
  loadSet(GAME_SET, 'oyun', () => {}).catch(() => {});
}
try { if ('serviceWorker' in navigator && window.top === window && (!window.claude || window.SC_VPS) && !window.Capacitor && location.protocol === 'https:') navigator.serviceWorker.register('sw.js').catch(() => {}); } catch {}
if (location.hash === '#test') window.__scL = { NET, FR, slotsUi };
window.claude?.hot?.ready ? window.claude.hot.ready(() => boot()) : boot();
