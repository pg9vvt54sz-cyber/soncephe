// SON CEPHE – maçta karakter boyu (121): herkes kasksız 1,90 m çizilir (121'de 1,80'di); modeller kendi ölçüsünde (1,7–1,8 m) geldiği için oran karaktere göredir. İsabet de görünen gövdeye göre hesaplanır (isabet.js).
// Tutuş, nişan ve bacak hesabı gerçek ölçüde (1) yapılır, gövde silahıyla birlikte en son büyütülür: eller silahtan kaymaz.
// Araçta, havan ve obüs başında, bayrak töreninde boy yumuşakça 1'e iner: el ve koltuk yerleri o ölçüye göredir. Lobi, profil ve sonuç sayfası etkilenmez.
import { KARLAR } from './karakterler.js';
export const BOYU = 1.9, GOZ = [1.71, 1.14, .44]; // GOZ: ayakta, çömelik, yatarken kamera yüksekliği
export const boyOran = k => BOYU / (k === 'Ali' ? 1.791 /* ölçülen */ : KARLAR[k]?.boy || 1.8);
export function boyOnce(rig) { const s = rig.root.scale; if (s.x !== 1) s.set(1, 1, 1); }
export function boySon(rig, tek, dt) { const h = tek ? rig.arB || 1 : rig.hvW > 0 || rig.obW > 0 || rig.gc?.on ? 1 : rig.boyO ||= boyOran(rig.kar); let b = rig.boyS ?? h; b += (h - b) * (1 - Math.exp(-Math.min(dt, .2) * 7)); if (Math.abs(h - b) < .002) b = h; rig.boyS = b; rig.root.scale.set(b, b, b); }
export const boyu = rig => rig?.boyS || 1;
