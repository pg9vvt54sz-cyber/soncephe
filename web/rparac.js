// SON CEPHE – Pembe Kraliçe Cabrio (RP Sezon 01, 75. seviye): model dosyalarını araç sisteminin beklediği sahneye çevirir (Govde + 4 teker + cam + direksiyon).
// Üretim: Unity/Tools/RP1/cabrio.py. Sürüş, koltuk, çarpışma ve yakıt öteki arabalarla aynıdır (arac.js); burada yalnız görünüm vardır.
import * as THREE from './lib/three.module.js';
import { coz, geoKur, rpMalzeme } from './rpmodel.js';
const oku = async ad => { const r = await fetch('img/rp/' + ad + '.bin'); if (!r.ok) throw Error('model ' + ad); return geoKur(coz(await r.arrayBuffer())); };
const doku = async ad => { const t = await new THREE.TextureLoader().loadAsync('img/rp/' + ad + '.webp'); t.colorSpace = THREE.SRGBColorSpace; t.flipY = false; t.anisotropy = 4; return t; };
const TEKER = { OS: [.81, 1.32], OG: [-.81, 1.32], AS: [.81, -1.32], AG: [-.81, -1.32] };
export async function rpAracYukle() {
  const [gv, tk, di, cm, gd, td] = await Promise.all([oku('cabrio_govde'), oku('cabrio_teker'), oku('cabrio_direksiyon'), oku('cabrio_cam'), doku('cabrio_govde'), doku('cabrio_teker')]);
  const scene = new THREE.Group(), M = (tur, d) => rpMalzeme(tur, { taze: 1, ...(d ? { dokuT: d, map: d } : {}) }), ek = (g, m, ad) => { const o = new THREE.Mesh(g, m); o.name = ad; scene.add(o); return o; };
  const gm = M('arac', gd); gm.name = 'govde'; ek(gv, gm, 'Govde');
  const cam = new THREE.MeshStandardMaterial({ color: 0x2a1236, transparent: true, opacity: .36, roughness: .06, metalness: .1, side: THREE.DoubleSide, depthWrite: false }); cam.name = 'cam'; ek(cm, cam, 'Govde_Cam').renderOrder = 6;
  const tm = M('', td); tm.name = 'teker'; for (const k in TEKER) { const g = new THREE.Group(); g.name = 'Teker_' + k; g.position.set(TEKER[k][0], .36, TEKER[k][1]); const t = new THREE.Mesh(tk, tm); if (TEKER[k][0] < 0) t.rotation.y = Math.PI; g.add(t); scene.add(g); }
  const dm = M(''); dm.name = 'direksiyon'; const d = ek(di, dm, 'Direksiyon'); d.position.set(.33, .875, .32); d.rotation.x = .30;
  return { scene, animations: [], _rim: 1, dokular: [gd, td] };
}
// far ve fren lambası: gövde malzemesi bütün cabriolarda ortaktır, değer çizimden hemen önce o aracınkiyle yazılır
export function rpLamba(v, o) { const m = o.material, U = m.userData.U; if (!U?.uLa) return; o.onBeforeRender = (r, s, c, g, mat) => { if (mat !== m) return; const f = v.frenL = (v.frenL || 0) + (((v.dolu || v.snd) && (v.ivm || 0) < -.9 || v.speed < -.3 ? 1 : 0) - (v.frenL || 0)) * .25, y = v.dolu || v.snd ? 1 : 0; if (U.uLa.value.x === y && Math.abs(U.uLa.value.y - f) < .01) return; U.uLa.value.set(y, f); m.uniformsNeedUpdate = true; }; }
