// SON CEPHE – garaj: envanterin ARAÇLAR bölümü. Seçilen görünüm (prof.eq.arac) maçta Toros ya da taksinin şoför koltuğuna
// binince araca giydirilir; özel araçların kilidini çevrim içinde sunucu da denetler (mac.js aracGor).
import { ARACLAR } from './arac.js';
const LISTE = ['SporAraba', 'Hatchback', 'Toros', 'Taksi', 'Motosiklet'], KIL = '<svg class="kldt" viewBox="0 0 24 24" aria-hidden="true"><path d="M6 11V8a6 6 0 0 1 12 0v3h2v11H4V11zm3 0h6V8a3 3 0 0 0-6 0z" fill="currentColor"/></svg>';
// C: prof, ozel(), kaydet(), aracGoster(ad|null)
export function garajKur(S, C, q, qa) {
  const acik = a => !ARACLAR[a].ozel || C.ozel() || !!C.prof.hk?.includes('a.' + a), tak = a => a !== 'Motosiklet' && C.prof.eq.arac === a && acik(a);
  function izgara() { const L = LISTE.filter(a => S.filtre === 'hepsi' || acik(a) === (S.filtre === 'sahip')); if (!L.includes(S.gr)) S.gr = L.find(tak) || L[0]; q('.izgara').innerHTML = L.length ? L.map(a => `<button class="esya arac ${acik(a) ? '' : 'kilit'} ${S.gr === a ? 'sec' : ''} ${tak(a) ? 'tak' : ''}" data-gr="${a}"><img src="img/esya/arac_${a}.webp" alt="" loading="lazy"><b>${ARACLAR[a].ad}</b>${acik(a) ? `<i>${tak(a) ? '✓' : ''}</i>` : KIL}</button>`).join('') : '<p class="bos">Bu filtrede araç yok.</p>';
    for (const b of qa('[data-gr]')) b.onclick = () => { S.gr = b.dataset.gr; izgara(); }; alt(); }
  function alt() { const d = q('.esyaAlt'), a = S.gr; if (!a) { d.innerHTML = ''; C.aracGoster(null); return; } C.aracGoster(a); const T = ARACLAR[a], k = acik(a), t = tak(a), mo = a === 'Motosiklet';
    d.innerHTML = `<span><b>${T.ad}</b><small>${!k ? 'Kilitli · yalnız özel hesaplarda açılır' : mo ? '2 kişilik · haritada bulunca binersin' : `4 kişilik · Toros ya da taksinin şoför koltuğuna binince ${t ? 'araç buna dönüşür' : 'kullanılabilir'}`}</small></span>${mo ? '' : `<button data-gk class="${k && !t ? 'gold' : ''}" ${k ? '' : 'disabled'}>${!k ? 'KİLİTLİ' : t ? 'KALDIR' : 'KULLAN'}</button>`}`;
    const b = d.querySelector('[data-gk]'); if (b) b.onclick = () => { if (!acik(a)) return; C.prof.eq.arac = tak(a) ? '' : a; C.kaydet(); izgara(); }; }
  return { izgara, kapat() { C.aracGoster(null); } };
}
