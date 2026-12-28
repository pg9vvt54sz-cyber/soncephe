// SON CEPHE – otomatik toplama kuralları (yalnız kendiliğinden toplamada; listeden ya da F ile seçilen her zaman alınır) ve dürbün seçme penceresi.
import { EK_YUVA, YUVALAR, CAP, yuk } from './canta.js'; import { ANA, durbunMu } from './durbun.js'; import { ikizMi } from './ikiz.js';
export const SINIR = { med: 3, enerji: 3, nade: 2, sis: 2, bandaj: 3 }, YEDEK = { AWM: 30, R870: 30, Fuzeatar: 10 }; // öbür kalibrelerde yedek 130
export const yedekSinir = g => YEDEK[g] || 130;
// elle alınan fazlalık çantayı doldurmuş sayılmaz: kendiliğinden toplama eskisi gibi sürer
export const otoYuk = p => yuk(p, (k, m) => m ? yedekSinir(k) : SINIR[k] ?? Infinity);
const mermiSilahi = (p, k) => p.slots.find(g => g && CAP[g] === CAP[k.slice(2)]);
// bu eşya kendiliğinden toplansın mı
export function otoAlinir(p, k, uyar) {
  if ((p.elle?.[EK_YUVA[k] || k] || 0) > performance.now()) return false; // oyuncu az önce elle bıraktı
  if (k in SINIR) return (p.esya[k] || 0) < SINIR[k];
  if (k.startsWith('m_')) { const g = mermiSilahi(p, k); return !!g && p.ammo[g][1] < yedekSinir(g); }
  if (EK_YUVA[k]) { const y = EK_YUVA[k]; return p.slots.some(g => g && YUVALAR[g].includes(y) && !p.ekler[g]?.[y]) || (ikizMi(p) && YUVALAR[p.slots[0]].includes(y) && !p.ikz?.ek[y]); } // boş yuva yoksa fazladan alınmaz
  if (durbunMu(k)) return k !== 'kirmizi' && !p.scopes.includes(k) && !p.slots.some(g => g && (k === 'yan' ? p.tk?.[g]?.y : p.tk?.[g]?.a === k) && !(ikizMi(p) && !p.ikz?.tk?.[k === 'yan' ? 'y' : 'a'])) && p.slots.some(g => g && uyar(g, k));
  return true; }
// elle almada sınır yoktur; yalnız kötüye kullanıma karşı yüksek tavan (sunucuda mac.js TAVAN ile aynı)
export const TAVAN = 99, MTAVAN = 999;
const mermiSayisi = (p, k) => { const g = Object.keys(p.ammo).find(g => CAP[g] === CAP[k.slice(2)]); return g ? p.ammo[g][1] : 0; };
export const elleDolu = (p, k) => k === 'm_Fuzeatar' ? mermiSayisi(p, k) + (p.ammo.Fuzeatar?.[0] || 0) >= 10 : k.startsWith('m_') ? mermiSayisi(p, k) >= MTAVAN : /^(med|bandaj|enerji|nade|sis)$/.test(k) && (p.esya[k] || 0) >= TAVAN;
// kendiliğinden toplanan mermi sınırı aşarsa fazlası alınmaz; elle alınan (el) kırpılmaz ve önceden elle alınmış fazlalık (once) azaltılmaz
export function mermiKirp(p, k, el = 0, once = 0) { const g = mermiSilahi(p, k), s = el ? MTAVAN : g ? Math.max(once, yedekSinir(g)) : Infinity, q = g || Object.keys(p.ammo).find(q => CAP[q] === CAP[k.slice(2)]); if (q && p.ammo[q][1] > s) p.ammo[q][1] = s; }
export const mermiDolu = (p, k) => { const g = mermiSilahi(p, k); return !!g && p.ammo[g][1] >= yedekSinir(g); };
// silah ele geçince çantadaki uyan parçalar kendiliğinden takılır
export function donat(p, g, DB, ekDegisti) { let n = 0; for (const y of YUVALAR[g] || []) { if (p.ekler[g]?.[y]) continue; const k = Object.keys(EK_YUVA).find(k => EK_YUVA[k] === y && p.esya[k] > 0); if (k) { p.esya[k]--; (p.ekler[g] ||= {})[y] = k; n++; } } if (n) ekDegisti(g);
  if (!p.tk?.[g]?.a) { const k = [...ANA].reverse().find(k => p.scopes.includes(k) && DB.uyar(g, k)); if (k) { DB.tak(g, k, false); n++; } } return n; }

// ---- DÜRBÜN düğmesi: küçük pencerede eldeki dürbünler, büyütmesi yazılı; dokununca takılır
export function secmeKur({ $, oyuncu, SCOPES, DB, msg, play, EK }) {
  const el = document.createElement('div'); el.id = 'durSec'; el.setAttribute('role', 'listbox'); el.setAttribute('aria-label', 'Dürbün seç'); document.body.append(el); let z = 0;
  const kapat = () => { el.classList.remove('on'); clearTimeout(z); };
  function liste() { const p = oyuncu(), g = p?.gun, t = p?.tk?.[g]; if (!g || g === 'YOK') return []; return ['kirmizi', ...ANA.filter(k => k !== 'kirmizi' && (t?.a === k || p.scopes.includes(k) || DB.oburde(k)) && DB.uyar(g, k)), ...(t?.y ? ['yan'] : [])]; } // (118) yan nişangâhın düğmesi kalktı, listeden seçilir
  function ciz() { const p = oyuncu(), su = p.scope === 'yan' ? 'yan' : p.tk?.[p.gun]?.a || 'kirmizi', L = liste(); el.innerHTML = L.map(k => `<button type="button" role="option" aria-selected="${k === su}" class="${k === su ? 'on' : ''}" data-k="${k}">${k !== su && !p.scopes.includes(k) && DB.oburde(k) ? '<i>Öbür silahta</i>' : ''}<img src="img/esya/ek_${k}.webp" alt="" draggable="false"><b>${SCOPES[k][2]}</b></button>`).join(''); }
  function ac() { if (el.classList.contains('on')) return kapat(); const p = oyuncu(); if (!p || p.gun === 'YOK') return msg('Önce bir silah bul', 1.2); ciz(); el.classList.add('on'); const r = EK.kutu($('bDur')?.offsetWidth ? $('bDur') : document.querySelector('.ws.sel .drb') || $('s1')), w = el.offsetWidth, h = el.offsetHeight; el.style.left = Math.max(8, Math.min(EK.W - w - 8, r.left + r.width / 2 - w / 2)) + 'px'; el.style.top = (r.top - h - 8 > 6 ? r.top - h - 8 : Math.min(EK.H - h - 6, r.bottom + 8)) + 'px'; if (liste().length < 2) msg('Bu silaha uyan başka dürbün bulmadın', 1.4); clearTimeout(z); z = setTimeout(kapat, 2000); /* (129) 2 sn sonra ya da boş yere basınca kapanır */ }
  function sec(k) { const p = oyuncu(), g = p?.gun, t = p?.tk?.[g]; kapat(); if (g && g !== 'YOK' && (p.scope === 'yan') !== (k === 'yan')) DB.yan(); if (k === 'yan' || !g || g === 'YOK' || (t?.a || 'kirmizi') === k) return; if (k === 'kirmizi') DB.cikar(g); else if (!p.scopes.includes(k) && DB.oburde(k)) { if (!DB.aktar(k)) return; } else if (!DB.tak(g, k, false)) return; play('silah_cek', null, .4, 1.3); msg(SCOPES[k][0], 1); }
  addEventListener('pointerdown', e => { if (el.classList.contains('on') && !el.contains(e.target) && !e.target.closest?.('.drb,#bDur')) kapat(); }, true);
  el.addEventListener('pointerdown', e => e.stopPropagation()); el.addEventListener('click', e => { const b = e.target.closest('[data-k]'); if (b) sec(b.dataset.k); });
  return { ac, kapat, sec, liste, get acik() { return el.classList.contains('on'); }, el }; }
