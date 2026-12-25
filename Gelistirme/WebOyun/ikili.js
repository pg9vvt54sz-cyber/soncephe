// SON CEPHE – model dosyası biçimi. İki yol da desteklenir:
//  - mj/<ad>.json : {"glb":"<base64>"} özgün dosya (Claude sayfası yalnız bazı dosya türlerini sunabildiği için)
//  - mj/<ad>.glb  : gerçek ikili dosya; geometri Meshopt, dokular KTX2 (VPS / APK / IPA / Windows paketi, v28/boyut hattı üretir)
// KTX2 dokular ekran kartında da sıkışık kalır (RGBA'nın 1/4–1/8'i). Çözücüler yalnız gerektiğinde yüklenir, iş bitince işçileriyle birlikte bellekten çıkar.
import * as BY from './boyut.js';
export const UZANTI = BY.BICIM === 'glb' ? '.glb' : '.json';
export const modelYol = ad => 'mj/' + ad + UZANTI;
const ikiliMi = u => u[0] === 0x67 && u[1] === 0x6C && u[2] === 0x54 && u[3] === 0x46; // "glTF"
let mesh = null, ktx = null, acik = 0, z = 0;
const gerekli = u => { const n = u[12] | u[13] << 8 | u[14] << 16 | u[15] << 24, s = new TextDecoder().decode(u.subarray(20, 20 + n)); return [s.includes('EXT_meshopt_compression'), s.includes('KHR_texture_basisu')]; };
const birak = () => { clearTimeout(z); z = setTimeout(() => { if (acik || !ktx) return; const k = ktx; ktx = null; k.then(l => l.dispose(), () => {}); }, 6000); };
const ktxYukleyici = (renderer, telefon) => { if (!ktx) { ktx = import('three/addons/loaders/KTX2Loader.js').then(q => new q.KTX2Loader().setTranscoderPath(new URL('lib/x/libs/basis/', document.baseURI).href).setWorkerLimit(telefon ? 2 : 4).detectSupport(renderer)); ktx.catch(() => { ktx = null; }); } return ktx; };
// tek KTX2 resim (dokual56.js): ekran kartında RGBA'nın dörtte biri yer tutar; yüklenince işlemci kopyası bırakılır
export async function ktxAc(yol, renderer) { acik++; try { const t = await (await ktxYukleyici(renderer, true)).loadAsync(yol); t.onUpdate = () => { t.onUpdate = null; t.mipmaps = []; }; return t; } finally { acik--; birak(); } }
// buf: ArrayBuffer (dosyanın kendisi). coz: base64 açıcı (bellek.js glbAc). Dönen: GLTFLoader sonucu
export async function modelAc(buf, coz, loader, renderer, telefon) {
  if (!ikiliMi(new Uint8Array(buf, 0, 4))) buf = coz(buf);
  const [m, k] = gerekli(new Uint8Array(buf)); acik++;
  try {
    if (m && !mesh) { mesh = import('three/addons/libs/meshopt_decoder.module.js').then(async q => { await q.MeshoptDecoder.ready; return q.MeshoptDecoder; }); mesh.catch(() => { mesh = null; }); }
    if (k) ktxYukleyici(renderer, telefon).catch(() => {});
    if (m) loader.setMeshoptDecoder(await mesh); if (k) loader.setKTX2Loader(await ktx);
    return await new Promise((res, rej) => loader.parse(buf, '', res, rej));
  } finally { acik--; birak(); }
}
