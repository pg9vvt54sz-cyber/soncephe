// SON CEPHE – maçta karakter boyu (121): herkes kasksız 2,00 m çizilir (135; önce 1,90'dı); modeller kendi ölçüsünde (1,68–1,79 m) geldiği için oran karaktere göredir. İsabet de görünen gövdeye göre hesaplanır (isabet.js).
// Tutuş, nişan ve bacak hesabı gerçek ölçüde (1) yapılır, gövde silahıyla birlikte en son büyütülür: eller silahtan kaymaz.
// Araçta, havan ve obüs başında, bayrak töreninde boy yumuşakça 1'e iner: el ve koltuk yerleri o ölçüye göredir. Lobi, profil ve sonuç sayfası etkilenmez.
import { KARLAR } from './karakterler.js';
export const BOYU = 2, GOZ = [1.8, 1.2, .46]; // GOZ: ayakta, çömelik, yatarken kamera yüksekliği
const DOGAL = { Ali: 1.793, Can: 1.776, Elif: 1.683, Askim: 1.688, Ahu: 1.691, Aysun: 1.696, Kumru: 1.696 }; // modelin ayakta gerçek boyu (testler/v135/boy135.cjs ile ölçüldü)
export const boyOran = k => BOYU / (DOGAL[k] || KARLAR[k]?.boy || 1.8);
export function boyOnce(rig) { const s = rig.root.scale; if (s.x !== 1) s.set(1, 1, 1); }
export function boySon(rig, tek, dt) { const h = tek ? rig.arB || 1 : rig.hvW > 0 || rig.obW > 0 || rig.gc?.on ? 1 : rig.boyO ||= boyOran(rig.kar); let b = rig.boyS ?? h; b += (h - b) * (1 - Math.exp(-Math.min(dt, .2) * 7)); if (Math.abs(h - b) < .002) b = h; rig.boyS = b; rig.root.scale.set(b, b, b); }
export const boyu = rig => rig?.boyS || 1;
