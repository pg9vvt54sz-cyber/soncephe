// SON CEPHE 152 – yeni tasarımın sayfa parçaları (uygulamadaki TasarimEkrani): üst şerit, altın çerçeveli pano, turuncu düğme, anahtar, seçenek, kaydırma çubuğu. Ölçüler stil152s.css'te tasarım pikselidir.
import { sim } from './simge152.js';
export { sim };
/** Altın çerçeveli koyu yeşil panonun zemini; içine konduğu kutu .pn olur. ciz=false: köşe çizgileri olmadan. */
export const PANO = (ciz = true) => `<i class="pnZ kes">${ciz ? '<u></u><u></u><u></u><u></u>' : ''}</i>`;
/** Üst şerit: geri, marka, ortada başlık, sağda sayfanın kendi bilgisi. */
export const serit = (baslik, sag = '', geri = 'class="sfGeri"') => `<header class="ust2"><button ${geri} aria-label="Geri">${sim('so_sol')}</button><i class="u2d"></i><img src="img/y/lobi_logo.webp" alt=""><b class="u2m">SON CEPHE</b><h2><span>${baslik}</span><i class="altC"></i></h2><div class="sfSag">${sag}</div></header>`;
/** Yan yana seçenekler; seçili olan sarıdır. L: [[değer, ad]], ek: düğmenin data- adı */
export const secim = (L, sec, ek, cls = '', kapali = '') => `<div class="y2s ${cls}" role="radiogroup">${L.map(([v, a]) => `<button role="radio" aria-checked="${v === sec}" class="${v === sec ? 'on' : ''}" data-${ek}="${v}" ${kapali}>${a}</button>`).join('')}</div>`;
export const anahtar = (on, ek = '', ad = '') => `<button class="y2a ${on ? 'on' : ''}" role="switch" aria-checked="${!!on}" ${ek} ${ad ? `aria-label="${ad}"` : ''}><i></i></button>`;
export const anaDugme = (yazi, simge, ek = '') => `<button class="anaD kes" ${ek}>${simge ? sim(simge) : ''}<span>${yazi}</span></button>`;
/** Kaydırılan kutunun yanındaki altın çubuk: telefonda yerel çubuk görünmez. kap: kutuyu saran, konumlu öğe */
export function cubuk(kutu, kap = kutu?.parentElement) { if (!kutu || !kap) return; const c = document.createElement('i'); c.className = 'y2c'; c.innerHTML = '<u></u>'; kap.append(c); const u = c.firstChild, f = () => { if (!c.isConnected) return; const H = kutu.clientHeight, S = kutu.scrollHeight; c.style.display = S > H + 1 ? 'block' : 'none'; if (S <= H + 1) return; c.style.top = kutu.offsetTop + 'px'; c.style.height = H + 'px'; const b = Math.max(18, H * H / S); u.style.height = b + 'px'; u.style.transform = `translateY(${(H - b) * Math.min(1, Math.max(0, kutu.scrollTop / (S - H)))}px)`; }; kutu.addEventListener('scroll', f, { passive: true }); requestAnimationFrame(f); setTimeout(f, 400); return f; }
/** Mağaza sayfalarının (mağaza, yarış yolu, RP, UC) sağ üstündeki UC kutusu. tur: 'c' sikke, 'l' levha; cls: çerçevenin biçimi, id: bakiyenin yazıldığı öğe */
export const SIKKE = '<svg class="sgUc" viewBox="0 0 24 24" aria-hidden="true"><circle cx="12" cy="12" r="11.300" fill="#a8690c"/><circle cx="12" cy="12" r="10" fill="#ffd24d"/><circle cx="12" cy="12" r="7.800" fill="#f2a81d"/><path d="M12 5.600l1.900 4.100 4.500.5-3.300 3 .9 4.400-4-2.200-4 2.200.9-4.400-3.300-3 4.500-.5z" fill="#5a3206"/></svg>', LEVHA = '<img class="ucI" src="img/uc/uc.webp" alt="UC">';
export const ucKutu = (deger, tur = 'l', cls = '', id = '') => `<button class="mzU ${cls}" data-ucac aria-label="UC al">${cls === 'acik' ? '' : '<i class="odZ kes"></i>'}${tur === 'c' ? SIKKE + '<u>UC</u>' : LEVHA}<b ${id ? `id="${id}"` : ''}>${deger}</b><em>+</em></button>`;
/** Mağaza sayfalarının kesik köşeli düğme zemini */
/** UC levhası simgesi */
export const UCL = LEVHA;
export const KZ = '<i class="odZ kes"></i>';
