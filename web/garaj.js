// SON CEPHE – garaj: envanterin ARAÇLAR bölümü. Seçilen görünüm (prof.eq.arac) maçta Toros ya da taksinin şoför koltuğuna
// binince araca giydirilir. Özel araçlar şans sandığından çıkar; kilidi çevrim içinde sunucu da denetler (mac.js aracGor).
import { ARACLAR } from './arac.js';
const LISTE = ['SporAraba', 'Hatchback', 'Toros', 'Taksi', 'Motosiklet'];
// C: prof, ozel(), kaydet(), aracGoster(ad|null) · sandik(anahtar): şans sandığı sayfası
export function garajKur(S, C, q, qa, sandik) {
  const acik = a => !ARACLAR[a].ozel || C.ozel() || !!C.prof.hk?.includes('a.' + a) || !window.SC_VPS, tak = a => a !== 'Motosiklet' && C.prof.eq.arac === a && acik(a);
  function izgara() { const L = LISTE.filter(a => S.filtre === 'hepsi' || acik(a) === (S.filtre === 'sahip')); if (!L.includes(S.gr)) S.gr = L.find(tak) || L[0]; q('.izgara').innerHTML = L.length ? L.map(a => `<button class="esya arac ${acik(a) ? '' : 'kilit'} ${S.gr === a ? 'sec' : ''} ${tak(a) ? 'tak' : ''}" data-gr="${a}"><img src="img/esya/arac_${a}.webp" alt="" loading="lazy"><b>${ARACLAR[a].ad}</b>${acik(a) ? `<i>${tak(a) ? '✓' : ''}</i>` : `<i class="sng" data-sg="a.${a}">Sandık</i>`}</button>`).join('') : '<p class="bos">Sahip olduğun araç yok.</p>';
    for (const b of qa('[data-gr]')) b.onclick = e => { if (e.target.closest?.('[data-sg]')) return sandik('a.' + b.dataset.gr); S.gr = b.dataset.gr; izgara(); }; alt(); }
  function alt() { const d = q('.esyaAlt'), a = S.gr; if (!a) { d.innerHTML = ''; C.aracGoster(null); return; } C.aracGoster(a); const T = ARACLAR[a], k = acik(a), t = tak(a), mo = a === 'Motosiklet';
    d.innerHTML = `<span><b>${T.ad}</b><small>${!k ? 'Şans sandığından çıkar' : mo ? '2 kişilik · haritada bulunca binersin' : `4 kişilik · Toros ya da taksinin şoför koltuğuna binince ${t ? 'araç buna dönüşür' : 'kullanılabilir'}`}</small></span>${mo ? '' : `<button data-gk class="${!t ? 'gold' : ''}">${!k ? 'SANDIĞA GİT' : t ? 'KALDIR' : 'KULLAN'}</button>`}`;
    const b = d.querySelector('[data-gk]'); if (b) b.onclick = () => { if (!acik(a)) return sandik('a.' + a); C.prof.eq.arac = tak(a) ? '' : a; C.kaydet(); izgara(); }; }
  return { izgara, kapat() { C.aracGoster(null); } };
}
