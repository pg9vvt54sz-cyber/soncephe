// SON CEPHE – (113) Ali'nin hareket katmanları: alt gövde (bacak, kalça), üst gövde (omurga, omuz, kol), el IK ve ayak IK'nın önceliği ve ağırlığı tek yerde belirlenir.
// Öncelik: tırmanma > yatma ve sürünme > zıplama > yerdeki hareket. Tam gövde hareketi sürerken ayak IK'sı kapanır, bitince yumuşak açılır; hiçbir ağırlık bir karede atlamaz.
// Alt gövde: aliAnim / aliYat / aliZip / aliTir · üst gövde ve eller: aliSilah (omurgadan yukarısına yazar, kalça ve bacağa dokunmaz)
// det: 2 yakın (tam), 1 orta (ayak yalnız yüksekliğe uyar), 0 uzak (ayak IK yok, el IK tek geçiş)
export const HAL = { yer: 'yer', hava: 'hava', yat: 'yat', tir: 'tir', sabit: 'sabit' };
const HEDEF = { yer: [1, 1], hava: [0, 1], yat: [0, 1], tir: [0, 0], sabit: [0, 1] }; // [ayak IK, el IK]
const SURE = { ac: .10, kapa: .045 };
export function katman(rig, dt, o, tirman) { const A = rig.anim, K = A.KT ||= { hal: 'yer', ayak: 0, el: 1, det: 2 }; K.det = o.det ?? (o.ince === false ? 0 : 2);
  const h = K.hal = o.sabit ? 'sabit' : tirman ? 'tir' : o.yatik || A.Y?.hal ? 'yat' : o.yerde === false || A.Z?.hal === 2 ? 'hava' : 'yer', H = HEDEF[h];
  for (const [k, i] of [['ayak', 0], ['el', 1]]) { const t = k === 'ayak' && (!o.zemin || !K.det) ? 0 : H[i], v = K[k]; K[k] = t > v ? Math.min(t, v + dt / SURE.ac) : Math.max(t, v - dt / SURE.kapa); } return K; }
