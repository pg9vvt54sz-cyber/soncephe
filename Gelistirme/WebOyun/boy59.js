// SON CEPHE – maçta karakter boyu (sürüm 59): herkes aynı oranda büyük çizilir; uzakta daha kolay seçilir. İsabet de görünen gövdeye göre hesaplanır (isabet.js).
// Tutuş, nişan ve bacak hesabı gerçek ölçüde (1) yapılır, gövde silahıyla birlikte en son büyütülür: eller silahtan kaymaz.
// Araçta, havan ve obüs başında, bayrak töreninde boy yumuşakça 1'e iner: el ve koltuk yerleri o ölçüye göredir. Lobi, profil ve sonuç sayfası etkilenmez.
export const BOY = 1.14, GOZ = [1.76, 1.33, .57]; // GOZ: ayakta, çömelik, yatarken kamera yüksekliği
export function boyOnce(rig) { const s = rig.root.scale; if (s.x !== 1) s.set(1, 1, 1); }
export function boySon(rig, tek, dt) { const h = tek ? rig.arB || 1 : rig.hvW > 0 || rig.obW > 0 || rig.gc?.on ? 1 : BOY; let b = rig.boyS ?? h; b += (h - b) * (1 - Math.exp(-Math.min(dt, .2) * 7)); if (Math.abs(h - b) < .002) b = h; rig.boyS = b; rig.root.scale.set(b, b, b); }
export const boyu = rig => rig?.boyS || 1;
