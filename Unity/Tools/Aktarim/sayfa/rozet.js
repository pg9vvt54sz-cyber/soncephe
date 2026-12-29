// SON CEPHE – aktarım: rütbe rozetlerinin 3B modelleri (rozet3b.js, img/rutbe/rozet3b.bin). Model ortalanır, büyük kenarı 2 birim olur; kanat parçası ölçeklenmez.
import { duzle, yolla } from './silah.js';
import { GLTFLoader } from '/lib/x/loaders/GLTFLoader.js';
import { modelAc } from '/ikili.js';
const T = __scL.THREE; let B = null;
const al = async ad => { B ??= await (await fetch('/img/rutbe/rozet3b.bin')).arrayBuffer(); const D = new DataView(B); if (D.getUint32(0, true) !== 0x00315a52) throw Error('rozet dosyası bozuk'); const n = D.getUint32(4, true), I = JSON.parse(new TextDecoder().decode(new Uint8Array(B, 8, n)))[ad], b = 8 + n + I[0]; return (await modelAc(B.slice(b, b + I[1]), null, new GLTFLoader(), __scL.renderer, true)).scene; };
export async function rozet(ad, D) {
  const s = await al(ad), G0 = new T.Group(); if (ad !== 'kanat') { const b = new T.Box3().setFromObject(s), c = b.getCenter(new T.Vector3()), y = b.getSize(new T.Vector3()); s.position.sub(c); const g = new T.Group(); g.add(s); g.scale.setScalar((ad === 'ashakim' ? 1.8 : 2) / Math.max(y.x, y.y)); G0.add(g); }
  else { s.traverse(q => { if (q.isMesh) { q.material.color.setRGB(.46, .50, .57, T.SRGBColorSpace); q.material.side = 2; } }); G0.add(s); }
  let i = 0; const G = duzle(G0, () => 'Rozet' + (i++ || '')); G.name = 'Rozet_' + ad; return yolla('Esya/' + G.name, G, D, { ad: G.name, sc: { rozet: 1 } }); }
