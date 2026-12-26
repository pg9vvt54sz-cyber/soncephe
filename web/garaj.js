// SON CEPHE – garaj: envanterin ARAÇLAR bölümü. Her sınıf için bir görünüm seçilir (prof.eq.sedan, jip, spor, taksi, motor, zirh); maçta o sınıftan bir aracın
// şoför koltuğuna binince araca giydirilir, maçta da değiştirilebilir (aracsec.js). Kilitli araçlar şans sandığından çıkar; kilidi çevrim içinde sunucu da denetler (mac.js aracGor).
import { ARACLAR, SINIFLAR, SINIF, SECILI } from './arac.js';
const LISTE = ['sedan', 'jip', 'spor', 'taksi', 'motor', 'zirh'].flatMap(s => SINIFLAR[s]);
const NEREDE = { sedan: 'Sedana (Toros)', jip: 'UAZ’a', taksi: 'Taksiye', spor: '2 kişilik spor arabaya', motor: 'Motosiklete', zirh: 'Zırhlı araca' };
// C: prof, ozel(), kaydet(), aracGoster(ad|null) · sandik(anahtar): şans sandığı sayfası
export function garajKur(S, C, q, qa, sandik, efekt) {
  const acik = a => !ARACLAR[a].ozel || C.ozel() || !!C.prof.hk?.includes('a.' + a) || !window.SC_VPS, tak = a => SECILI(C.prof.eq, SINIF(a)) === a && acik(a);
  function izgara() { const L = S.yeniden(LISTE.filter(a => S.filtre === 'hepsi' || acik(a) === (S.filtre === 'sahip')), a => 'a.' + a); if (!L.includes(S.gr)) S.gr = L.find(tak) || L[0]; q('.izgara').innerHTML = L.length ? L.map(a => `<button class="esya arac ${acik(a) ? '' : 'kilit'} ${S.gr === a ? 'sec' : ''} ${tak(a) ? 'tak' : ''}" data-gr="${a}"><img src="img/esya/arac_${a}.webp" alt="" loading="lazy"><b>${ARACLAR[a].ad}</b>${acik(a) ? '<i>1/1</i>' : `<i class="sng" data-sg="a.${a}">Sandık</i>`}</button>`).join('') : '<p class="bos">Sahip olduğun araç yok.</p>';
    for (const b of qa('[data-gr]')) b.onclick = e => { if (e.target.closest?.('[data-sg]')) return sandik('a.' + b.dataset.gr); S.gr = b.dataset.gr; izgara(); }; alt(); }
  function alt() { const d = q('.esyaAlt'), a = S.gr; if (!a) { d.innerHTML = ''; C.aracGoster(null); efekt(''); return; } C.aracGoster(a); efekt('a.' + a); const T = ARACLAR[a], k = acik(a), t = tak(a), s = SINIF(a);
    d.innerHTML = `<span><b>${T.ad}</b><small>${!k ? 'Şans sandığından çıkar' : `${T.k.length} kişilik · ${NEREDE[s]} binince ${t ? 'araç buna dönüşür' : 'kullanılabilir'} · ezince bu efekt ve kutu çıkar`}</small></span><button data-gk class="${!t ? 'gold' : ''}">${!k ? 'SANDIĞA GİT' : t ? 'KALDIR' : 'KULLAN'}</button>`;
    const b = d.querySelector('[data-gk]'); if (b) b.onclick = () => { if (!acik(a)) return sandik('a.' + a); const kald = tak(a); if (SINIF(C.prof.eq.arac) === s) C.prof.eq.arac = ''; C.prof.eq[s] = kald ? '' : a; C.kaydet(); izgara(); }; }
  return { izgara, kapat() { C.aracGoster(null); } };
}
