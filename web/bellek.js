// SON CEPHE – telefon belleği. iPhone, sayfa belleği dolunca uygulamayı uyarısız kapatıp baştan açar; bu modül onu önler:
//  - model dosyaları metne çevrilmeden, sırayla açılır (aynı anda en çok 2)
//  - dokular cihaza uygun boya küçültülür, ekran kartına geçince işlemcideki kopyası bırakılır
//  - maçın ortasında kapanan sayfa bir sonraki açılışta daha küçük dokularla başlar
import * as THREE from './lib/three.module.js';
import { AZ } from './akis.js';

// düzey: 0 bilgisayar (tam), 1 telefon, 2 yüksek tasarruf. [yakındaki model renk, yardımcı; çevre modeli renk, yardımcı]
const SINIR = [null, [2048, 1024, 1024, 512], [1024, 512, 512, 256]];
const YAKIN = /^(Erkek|Can|Elif|Ali|Askim|Ahu|Aysun|Kumru|M416|AKM|Techizat|Kask|M1911|M16|R870|AUG|Groza|AWM|M249|Uzi|UMP|Kar98|M24|Bicak|Durbunler|SiperTanki|ZirhliPaletli)$/; // karakter, kıyafet, silah: tasarrufta bile renk dokusu 1024'ün altına inmez
export const Bellek = { duzey: 0, es: Infinity, ben: null };
// (133) oyuncunun kendi karakteri ve Ali dışındakiler maçta telefonda 1024 renk, 512 yardımcı doku ile durur (2048² = 22 MB); lobide seçilip bakılan karakter tam boy açılır
const DIGER = /^(Can|Elif|Askim|Ahu|Aysun|Kumru)$/, digeri = ad => Bellek.duzey === 1 && DIGER.test(ad) && Bellek.ben && Bellek.ben() !== ad && Bellek.secilen !== ad ? .5 : 1;
export function bellekKur(duzey, ultra) { Bellek.duzey = duzey; Bellek.ultra = !!ultra; Bellek.es = duzey ? 2 : 6; }

// ---- sıra: aynı anda en çok "es" model açılır
let acik = 0; const bekleyen = [];
// oneAl: oyuncunun o an baktığı model (envanter, garaj) arka plandaki yüklemelerin önüne geçer
export function oneAl(...L) { for (const ad of L) { const i = bekleyen.findIndex(r => r.ad === ad); if (i > 0) bekleyen.unshift(bekleyen.splice(i, 1)[0]); } }
export async function sirada(is, ad) { if (acik >= Bellek.es) await new Promise(r => { r.ad = ad; bekleyen.push(r); }); acik++; try { return await is(); } finally { acik--; bekleyen.shift()?.(); } }

// ---- {"glb": "<base64>"} -> ArrayBuffer; ara metin oluşturmaz
const B64 = new Uint8Array(256); 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/'.split('').forEach((c, i) => { B64[c.charCodeAt(0)] = i; });
export function glbAc(buf) {
  const u = new Uint8Array(buf); let a = u.indexOf(58) + 1; a = u.indexOf(34, a) + 1; let b = u.indexOf(34, a); while (u[b - 1] === 61) b--; // : " … "
  const n = b - a, out = new Uint8Array(Math.floor(n * 3 / 4)); let o = 0, i = a;
  for (const s = b - n % 4; i < s; i += 4) { const v = B64[u[i]] << 18 | B64[u[i + 1]] << 12 | B64[u[i + 2]] << 6 | B64[u[i + 3]]; out[o++] = v >> 16; out[o++] = v >> 8; out[o++] = v; }
  if (n % 4 > 1) { const v = B64[u[i]] << 18 | B64[u[i + 1]] << 12 | (n % 4 > 2 ? B64[u[i + 2]] << 6 : 0); out[o++] = v >> 16; if (n % 4 > 2) out[o++] = v >> 8; }
  return out.buffer;
}

// ---- doku küçültme + yüklenince işlemci kopyasını bırakma
const HAM = /^(SiperKit|TankEnkaz|KayaKit|Cadir55)$/; // siperciz52 kendi malzemesini kurar: dokunun kopyası bırakılmamalı, köşe rengi ve adlar kalmalı
export function modelHafiflet(ad, g, renderer) {
  g.parser = null; if (HAM.test(ad)) return g; const S = SINIR[Bellek.duzey];
  const kaynak = new Map(); // Source -> { renk, dokular }
  g.scene.traverse(o => { for (const m of o.material ? [].concat(o.material) : []) for (const k in m) { const t = m[k]; if (!t?.isTexture || !t.source?.data) continue; let e = kaynak.get(t.source); if (!e) kaynak.set(t.source, e = { renk: false, t: new Set() }); e.t.add(t); if (k === 'map' || k === 'emissiveMap') e.renk = true; } });
  for (const [src, e] of kaynak) {
    const im = src.data; if ([...e.t][0].isCompressedTexture) { sikisik(e.t, e.renk, YAKIN.test(ad) ? 0 : 2, renderer); continue; } const w = im.naturalWidth || im.width, h = im.naturalHeight || im.height; if (!w || !S) continue; // bilgisayarda JPG dokular olduğu gibi kalır
    const s = Math.min(1, S[(YAKIN.test(ad) ? 0 : 2) + (e.renk ? 0 : 1)] * digeri(ad) / Math.max(w, h)), c = document.createElement('canvas'); c.width = Math.max(1, Math.round(w * s)); c.height = Math.max(1, Math.round(h * s));
    const x = c.getContext('2d'); x.imageSmoothingQuality = 'high'; x.drawImage(im, 0, 0, c.width, c.height); im.close?.(); if (im.src) im.removeAttribute('src');
    src.data = c; src.needsUpdate = true; const kalan = new Set(e.t);
    for (const t of e.t) { if (e.renk) t.anisotropy = 8; t.needsUpdate = true; t.onUpdate = () => { kalan.delete(t); t.onUpdate = null; if (!kalan.size) c.width = c.height = 0; }; }
    for (const t of e.t) renderer.initTexture(t); // hemen ekran kartına geçer; bekleyen kopya birikmez
  }
  return g;
}

// KTX2: ekran kartında sıkışık durur (2048² = 2,8–5,6 MB, RGBA'da 22 MB). Yüksek tasarrufta en üst düzey(ler) hiç yüklenmez. Yüklenince işlemci kopyası bırakılır.
const kirpBoy = (m, enb) => { while (m.length > 3 && Math.max(m[0].width, m[0].height) > enb) m = m.slice(1); return m; };
// sıkışık doku 4–8 kat küçük: çevre dokuları telefonda eskisinin iki katı çözünürlükte, yine de yarı bellekte. Telefonda Ultra HD de aynı sınırdadır: renk dokuları zaten özgün boydadır, yalnız 2048'lik kabartmalar 1024 olur (≈21 MB).
const KSINIR = [null, [2048, 1024, 2048, 1024], [1024, 512, 1024, 512]], enbBoy = (renk, sira) => { const S = KSINIR[Bellek.duzey]; return S ? S[sira + (renk ? 0 : 1)] : Infinity; };
export const kirp = (t, k, ad) => kirpBoy(t.mipmaps, enbBoy(k === 'map' || k === 'emissiveMap', YAKIN.test(ad) ? 0 : 2)); // doku akışı (akis.js) aynı sınırı kullanır
function sikisik(T, renk, sira, renderer) { const enb = enbBoy(renk, sira);
  for (const t of T) { let m = kirpBoy(t.mipmaps, enb); if (sira && m[0].width > AZ) t.userData.az = kirpBoy(m, AZ).map(q => ({ ...q, data: q.data.slice() })); // uzaktayken kalacak küçük düzeyler (kendi kopyası: büyük dizi serbest kalır)
 if (m !== t.mipmaps) { t.mipmaps = m; t.image.width = m[0].width; t.image.height = m[0].height; } if (renk) t.anisotropy = 8; t.needsUpdate = true; t.onUpdate = () => { t.onUpdate = null; t.mipmaps = []; }; renderer.initTexture(t); } }

// ---- kıyafet ve çanta resimleri: telefonda en çok 1024 (2048² = 22 MB), ekran kartına geçince işlemcideki kopya kapanır
export async function resimAc(b, yari, o = { premultiplyAlpha: 'none', colorSpaceConversion: 'none' }) { let im = await createImageBitmap(b, o); const s = Math.min(yari ? .5 : 1, Bellek.duzey ? 1024 / Math.max(im.width, im.height) : 1); if (s < 1) { const k = await createImageBitmap(b, { ...o, resizeWidth: Math.round(im.width * s), resizeHeight: Math.round(im.height * s), resizeQuality: 'high' }); im.close(); im = k; } return im; }
export function kopyaBirak(t) { if (Bellek.duzey) t.onUpdate = () => { t.onUpdate = null; const im = t.source.data; if (im?.close) im.close(); else if (im?.getContext) im.width = im.height = 0; }; return t; }

// (133) telefonda küçük bir resim olarak tutulacak doku (uçak deseni, marka kabartması): boyu en çok n, ekran kartına geçince kopyası kapanır
export function telKucult(t, n) { const im = t?.source?.data, w = im?.naturalWidth || im?.width, h = im?.naturalHeight || im?.height; if (!Bellek.duzey || !w || !im.src && !im.close || Math.max(w, h) <= n) return t; const s = n / Math.max(w, h), c = document.createElement('canvas'); c.width = Math.round(w * s); c.height = Math.round(h * s); const g = c.getContext('2d'); g.imageSmoothingQuality = 'high'; g.drawImage(im, 0, 0, c.width, c.height); t.source.data = c; t.needsUpdate = true; return kopyaBirak(t); }
// (133) değişmeyen ağın köşe verisi ekran kartına geçince ana bellekten silinir (sınırları önceden hesaplanır)
export function agBirak(g) { if (!Bellek.duzey || g.userData.bos) return g; g.userData.bos = 1; if (!g.boundingSphere) g.computeBoundingSphere(); if (!g.boundingBox) g.computeBoundingBox(); for (const a of [...Object.values(g.attributes), g.index]) if (a && !a.isInterleavedBufferAttribute) a.onUpload(function () { this.array = new this.array.constructor(0); }); return g; }

// ---- beklenmedik kapanma bekçisi
export class Bekci {
  constructor(store) {
    this.store = store; this.mac = this.kilit = false; const k = store.get('macta'); this.coktu = !!(k && Date.now() - k < 15 * 60000); store.set('macta', 0);
    addEventListener('pagehide', () => this.yaz(false)); // kullanıcının kapatması ya da başka uygulamaya geçmesi çökme sayılmaz
    document.addEventListener('visibilitychange', () => this.yaz(this.mac && !document.hidden));
    setInterval(() => this.yaz(this.mac && !document.hidden), 60000);
  }
  yaz(v) { if (!this.kilit) this.store.set('macta', v ? Date.now() : 0); }
  // (133) maç sırasında kapandıysa bir kereye mahsus “kendiliğinden maça dön” izni: 10 dakikada en çok 2 kez (sürekli kapanan telefonda sonsuz döngü olmasın)
  geriDon() { if (!this.coktu || this.dondu) return false; this.dondu = true; const n = Date.now(), L = (this.store.get('otoDon') || []).filter(t => n - t < 600000 && t <= n); if (L.length >= 2) return false; L.push(n); this.store.set('otoDon', L); return true; }
  ekranKoptu() { this.yaz(this.mac); this.kilit = true; }
  basladi() { this.mac = true; this.yaz(true); }
  bitti() { this.mac = false; this.yaz(false); }
}
