// SON CEPHE – fotoğraf tabanlı dokular (Poly Haven, CC0). Dosya yoksa çağıran taraf prosedürel yedeğini kullanır.
import * as THREE from './lib/three.module.js';

export const IMG = {};
const ADLAR = ['yol', 'kaldirim', 'zemin_cim', 'zemin_toprak', 'beton', 'siva', 'tugla', 'cati', 'ahsap_zemin', 'ic_duvar', 'fayans', 'moloz', 'yanik', 'metal_pas', 'kabuk',
  'yol_n', 'kaldirim_n', 'tugla_n', 'beton_n', 'zemin_cim_n'];
let bekleyen = null;
export function dokuYukle() { // maç yüklenirken bir kez
  return bekleyen ??= Promise.all(ADLAR.map(n => new Promise(res => { const im = new Image(); im.onload = () => { IMG[n] = im; res(); }; im.onerror = () => res(); im.src = 'img/d/' + n + '.jpg'; })));
}
export function dokuBirak() { for (const k in IMG) delete IMG[k]; bekleyen = null; } // maç bitti: fotoğraflar bellekten çıkar, sonraki maçta diskten yeniden okunur
function bitir(t, tekrar, renk) { t.wrapS = t.wrapT = THREE.RepeatWrapping; if (renk) t.colorSpace = THREE.SRGBColorSpace; t.anisotropy = 8; if (tekrar) t.repeat.set(tekrar, tekrar); return t; }
// fotoğraf (varsa) + üstüne çizim; yoksa yalnız çizim. ciz(g, n, fotoVar)
export function tuval(ad, n, ciz, tekrar) {
  const c = document.createElement('canvas'); c.width = c.height = n; const g = c.getContext('2d'), im = IMG[ad];
  if (im) g.drawImage(im, 0, 0, n, n);
  if (ciz) ciz(g, n, !!im);
  return bitir(new THREE.CanvasTexture(c), tekrar, true);
}
export function normalDoku(ad, tekrar) { const im = IMG[ad + '_n']; if (!im) return null; const t = new THREE.Texture(im); t.needsUpdate = true; return bitir(t, tekrar, false); }
// fotoğrafı bir renkle çarpar (sıva tonları için)
export function boya(g, n, renk, guc = 1) { g.globalCompositeOperation = 'multiply'; g.globalAlpha = guc; g.fillStyle = renk; g.fillRect(0, 0, n, n); g.globalAlpha = 1; g.globalCompositeOperation = 'source-over'; }
