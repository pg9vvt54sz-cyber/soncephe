// SON CEPHE – (115) Ali silahsızken üst gövde: bakışa uyan baş ve omurga, eğilme, vurulma. Bomba, kaldırma ve alma hareketleri aliEk.js'tedir.
import { ISK, ustEk } from './aliSilah.js';
// silah elde değilken her kare. o: { sabit, kapali } · döner: iskelete dokundu mu
export function bosKare(rig, dt, o) { const A = rig.anim, X = A.X; if (!X?.var || o.sabit) return false; ISK.oku(A); ustEk(A, X); ISK.yaz(A); return true; }
