// Mağaza sonucu, RP seviye alma ve UC talebi pencereleri: kullanıcının tasarımları (1844 × 853). Pencere resimleri img/y/mz_pn_*, arkası mz_pa_*.
import { sim } from './simge152.js';
const KUTU = { s1: [430, 0, 984, 853], s10: [176, 0, 1492, 853], sv: [340, 0, 1164, 853], tl: [270, 30, 1304, 776] }, c = n => `calc(var(--p)*${+n.toFixed(2)})`;
/** Tasarımdaki yer: x, y, en, boy (1844 × 853 ölçüsünde) → stil. */
export const yer = (t, x, y, w, h) => `left:${c(x - KUTU[t][0])};top:${c(y - KUTU[t][1])};width:${c(w)};height:${c(h)}`;
const MARKA = geri => `<div class="pnM">${geri ? `<button data-gr aria-label="Geri">${sim('so_sol')}</button><i></i>` : ''}<img src="img/y/tas_oda_logo.webp" alt=""><b>SON CEPHE</b></div>`;
/** Pencerenin bütünü: arka plan, marka, pencere ve içindekiler. */
export const tas = (t, ic, { geri = false, ust = '' } = {}) => `<img class="pnA" src="img/y/mz_pa_${t === 's10' ? 's1' : t}.webp" alt="" draggable="false">${MARKA(geri)}${ust}<div class="pnP ${t}" role="dialog" aria-modal="true" style="--w:${KUTU[t][2]};width:${c(KUTU[t][2])};height:${c(KUTU[t][3])}"><img class="pnR" src="img/y/mz_pn_${t}.webp" alt="" draggable="false">${ic}</div>`;
export const im = (ad, w, h) => `<img src="img/y/mz_${ad}.webp" alt="" draggable="false" style="width:${c(w)};height:${h ? c(h) : 'auto'}">`;
/** Kesilmiş resmi olan eşyalar: anahtar → [resim, kart rengi]. Ötekiler nadirlik renginde kartta küçük resmiyle durur. */
export const KESIK = { 'o.M416.1': ['buzdiyari', 2], 'o.M416.5': ['maskara', 5], 'y.canta.turk': ['turk', 4], 'y.kostum.atesperisi': ['atesperisi', 4], 'y.kostum.gecekralicesi': ['gecekralicesi', 3], 'y.kostum.zumrutfiravun': ['zumrutfiravun', 6], 'y.kostum.buzkuzgunu': ['buzkuzgunu', 2], 'e.fatih': ['fatih', 3], 'y.pantolon.bordo': ['bordo', 2] };
