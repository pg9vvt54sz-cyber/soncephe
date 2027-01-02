// SON CEPHE – garaj: envanterin ARAÇLAR bölümü. Her sınıf için bir görünüm seçilir (prof.eq.sedan, jip, spor, taksi, motor, zirh); maçta o sınıftan bir aracın
// şoför koltuğuna binince araca giydirilir, maçta da değiştirilebilir (aracsec.js). Kilitli araçlar Mağaza'da çıkmaz (sahip olanda açık kalır); kilidi çevrim içinde sunucu da denetler (mac.js aracGor).
import { ARACLAR, SINIFLAR, SINIF, SECILI } from './arac.js';
import { ETK_ODUL } from './etkinlik.js'; import { sim } from './tasarim152.js';
const GRUP = [['sedan', 'Toros'], ['jip', 'Uaz'], ['taksi', 'Taksi'], ['motor', 'Motosiklet'], ['zirh', 'ZirhliArac']]; // (121) önce araçlar ve desen sayıları, araca basınca o aracın bütün desenleri. 118'de kalkan 'spor' sınıfı burada kaldığı için araçlar bölümü hiç açılmıyordu
const NEREDE = { sedan: 'Sedana (Toros)', jip: 'UAZ’a', taksi: 'Taksiye', spor: '2 kişilik spor arabaya', motor: 'Motosiklete', zirh: 'Zırhlı araca' };
// C: prof, ozel(), kaydet(), aracGoster(ad|null) · sandik(anahtar): şans sandığı sayfası
export function garajKur(S, C, q, qa, sandik, efekt) {
  const acik = a => !ARACLAR[a].ozel || C.ozel() && !ARACLAR[a].rp || !!C.prof.hk?.includes('a.' + a) || !window.SC_VPS, tak = a => SECILI(C.prof.eq, SINIF(a)) === a && acik(a);
  const takili = s => SINIFLAR[s].find(tak) || SINIFLAR[s].find(acik) || SINIFLAR[s][0];
  // (152) her araç kendi düğmesindedir (sayfalar.js katListe); ızgarada yalnız seçilen aracın desenleri durur
  const aracAd = s => ARACLAR[GRUP.find(k => k[0] === s)[1]].ad, sinifIlk = () => { const s = S.gr && SINIF(S.gr); return GRUP.some(k => k[0] === s) ? s : (GRUP.find(([s]) => SINIFLAR[s].some(tak)) || GRUP[0])[0]; };
  function ac(s) { S.gs = SINIFLAR[s] ? s : sinifIlk(); if (SINIF(S.gr) !== S.gs) S.gr = takili(S.gs); }
  const liste = () => GRUP.map(([s]) => ({ s, ad: aracAd(s), im: `<img src="img/esya/arac_${takili(s)}.webp" alt="" loading="lazy">` }));
  function izgara() { if (!SINIFLAR[S.gs]) ac(''); desenler(); }
  function desenler() { const T = SINIFLAR[S.gs], L = S.yeniden(T.filter(a => acik(a) || S.gr === a && S.grK === a), a => 'a.' + a); if (!L.includes(S.gr)) S.gr = L.find(tak) || L[0]; // (159) yalnız sahip olunanlar görünür (düz araç herkeste standarttır); etkinlikten gelinen ödül aracı da önizlenir (grK)
    q('.sekme [data-bt="0"] span').textContent = aracAd(S.gs); q('.filtre b').textContent = T.filter((a, i) => i && acik(a)).length + ' desen';
    const G = q('.izgara'), kay = G.scrollTop; G.innerHTML = L.map(a => `<button class="esya arac ${acik(a) ? '' : 'kilit'} ${S.gr === a ? 'sec' : ''} ${tak(a) ? 'tak' : ''}" data-gr="${a}"><img src="img/esya/arac_${a}.webp" alt="" loading="lazy"><b>${ARACLAR[a].ad}</b>${acik(a) ? `<i>${a === T[0] ? 'Standart' : '1/1'}</i>` : `<i class="sng" data-sg="a.${a}">${sim('kilit')}${ARACLAR[a].rp ? 'RP ' + ARACLAR[a].rp : ETK_ODUL === 'a.' + a ? 'Etkinlik' : 'Kilitli'}</i>`}</button>`).join(''); G.scrollTop = kay;
    for (const b of qa('[data-gr]')) b.onclick = e => { if (e.target.closest?.('[data-sg]')) return sandik('a.' + b.dataset.gr); S.gr = b.dataset.gr; izgara(); }; alt(); }
  function alt() { const d = q('.esyaAlt'), a = S.gr; if (!a) { d.innerHTML = ''; C.aracGoster(null); efekt(''); return; } C.aracGoster(a); efekt('a.' + a); const T = ARACLAR[a], k = acik(a), t = tak(a), s = SINIF(a);
    d.innerHTML = `<span><b>${T.ad}</b><small>${!k ? (T.rp ? `RP Sezon 01 · ${T.rp}. seviye ödülü` : ETK_ODUL === 'a.' + a ? 'Kızıl GT etkinliğinde kazanılır' : 'Şu an mağazada yok') : `${T.k.length} kişilik · ${NEREDE[s]} binince ${t ? 'araç buna dönüşür' : 'kullanılabilir'} · ezince bu efekt ve kutu çıkar`}</small></span><button data-gk class="${!t ? 'gold' : ''}">${!k ? (T.rp ? 'RP’YE GİT' : ETK_ODUL === 'a.' + a ? 'ETKİNLİĞE GİT' : 'KİLİTLİ') : t ? 'KALDIR' : 'KULLAN'}</button>`;
    const b = d.querySelector('[data-gk]'); if (b) b.onclick = () => { if (!acik(a)) return sandik('a.' + a); const kald = tak(a); if (SINIF(C.prof.eq.arac) === s) C.prof.eq.arac = ''; C.prof.eq[s] = kald ? '' : a; if (!kald && ['sedan', 'jip', 'taksi', 'motor', 'zirh'].includes(s)) C.store.set('lobiArac', a); /* kullanılan araç lobide de durur */ C.kaydet(); izgara(); }; }
  return { izgara, liste, ac, kapat() { C.aracGoster(null); } };
}
