// SON CEPHE – garaj: envanterin ARAÇLAR bölümü. Her sınıf için bir görünüm seçilir (prof.eq.sedan, jip, spor, taksi, motor, zirh); maçta o sınıftan bir aracın
// şoför koltuğuna binince araca giydirilir, maçta da değiştirilebilir (aracsec.js). Kilitli araçlar Mağaza'da çıkmaz (sahip olanda açık kalır); kilidi çevrim içinde sunucu da denetler (mac.js aracGor).
import { ARACLAR, SINIFLAR, SINIF, SECILI } from './arac.js';
import { ETK_ODUL } from './etkinlik.js';
const GRUP = [['sedan', 'Toros'], ['jip', 'Uaz'], ['taksi', 'Taksi'], ['motor', 'Motosiklet'], ['zirh', 'ZirhliArac']]; // (121) önce araçlar ve desen sayıları, araca basınca o aracın bütün desenleri. 118'de kalkan 'spor' sınıfı burada kaldığı için araçlar bölümü hiç açılmıyordu
const GERI = '<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M15 4l-8 8 8 8" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/></svg>';
const NEREDE = { sedan: 'Sedana (Toros)', jip: 'UAZ’a', taksi: 'Taksiye', spor: '2 kişilik spor arabaya', motor: 'Motosiklete', zirh: 'Zırhlı araca' };
// C: prof, ozel(), kaydet(), aracGoster(ad|null) · sandik(anahtar): şans sandığı sayfası
export function garajKur(S, C, q, qa, sandik, efekt) {
  const acik = a => !ARACLAR[a].ozel || C.ozel() && !ARACLAR[a].rp || !!C.prof.hk?.includes('a.' + a) || !window.SC_VPS, tak = a => SECILI(C.prof.eq, SINIF(a)) === a && acik(a);
  const takili = s => SINIFLAR[s].find(tak) || SINIFLAR[s].find(acik) || SINIFLAR[s][0];
  function izgara() { if (S.gs && !SINIFLAR[S.gs]) S.gs = ''; q('.invSag').classList.toggle('desli', !!S.gs); S.gs ? desenler() : araclar(); }
  function araclar() { q('.filtre b').textContent = 'Araçlar'; q('.izgara').innerHTML = GRUP.map(([s, a]) => `<button class="esya arac grp" data-gs="${s}" aria-label="${ARACLAR[a].ad}, ${SINIFLAR[s].length} desen"><img src="img/esya/arac_${takili(s)}.webp" alt="" loading="lazy"><b>${ARACLAR[a].ad}</b><i>${SINIFLAR[s].length} desen</i></button>`).join('');
    for (const b of qa('[data-gs]')) b.onclick = () => { S.gs = b.dataset.gs; S.gr = takili(S.gs); q('.izgara').scrollTop = 0; izgara(); }; const s = SINIF(S.gr), g = GRUP.find(k => k[0] === s) || GRUP[0]; C.aracGoster(takili(g[0])); efekt(''); q('.esyaAlt').innerHTML = `<span><b>Araçlar</b><small>Bir araca dokun: bütün desenleri açılır</small></span>`; }
  function desenler() { const T = SINIFLAR[S.gs], ad = ARACLAR[GRUP.find(k => k[0] === S.gs)[1]].ad, L = S.yeniden([...T], a => 'a.' + a); if (!L.includes(S.gr)) S.gr = L.find(tak) || L[0]; // kilitliler de görünür: dokununca önizlenir, Sandık yazısı sandığa götürür
    const h = q('.filtre b'); h.innerHTML = `<button class="dsGeri" aria-label="Araç listesine dön">${GERI}<span>${ad} · ${T.length} desen</span></button>`; h.firstChild.onclick = () => { S.gs = ''; q('.izgara').scrollTop = 0; izgara(); };
    const G = q('.izgara'), kay = G.scrollTop; G.innerHTML = L.map(a => `<button class="esya arac ${acik(a) ? '' : 'kilit'} ${S.gr === a ? 'sec' : ''} ${tak(a) ? 'tak' : ''}" data-gr="${a}"><img src="img/esya/arac_${a}.webp" alt="" loading="lazy"><b>${ARACLAR[a].ad}</b>${acik(a) ? '<i>1/1</i>' : `<i class="sng" data-sg="a.${a}">${ARACLAR[a].rp ? 'RP ' + ARACLAR[a].rp : ETK_ODUL === 'a.' + a ? 'Etkinlik' : 'Kilitli'}</i>`}</button>`).join(''); G.scrollTop = kay;
    for (const b of qa('[data-gr]')) b.onclick = e => { if (e.target.closest?.('[data-sg]')) return sandik('a.' + b.dataset.gr); S.gr = b.dataset.gr; izgara(); }; alt(); }
  function alt() { const d = q('.esyaAlt'), a = S.gr; if (!a) { d.innerHTML = ''; C.aracGoster(null); efekt(''); return; } C.aracGoster(a); efekt('a.' + a); const T = ARACLAR[a], k = acik(a), t = tak(a), s = SINIF(a);
    d.innerHTML = `<span><b>${T.ad}</b><small>${!k ? (T.rp ? `RP Sezon 01 · ${T.rp}. seviye ödülü` : ETK_ODUL === 'a.' + a ? 'Kızıl GT etkinliğinde kazanılır' : 'Şu an mağazada yok') : `${T.k.length} kişilik · ${NEREDE[s]} binince ${t ? 'araç buna dönüşür' : 'kullanılabilir'} · ezince bu efekt ve kutu çıkar`}</small></span><button data-gk class="${!t ? 'gold' : ''}">${!k ? (T.rp ? 'RP’YE GİT' : ETK_ODUL === 'a.' + a ? 'ETKİNLİĞE GİT' : 'KİLİTLİ') : t ? 'KALDIR' : 'KULLAN'}</button>`;
    const b = d.querySelector('[data-gk]'); if (b) b.onclick = () => { if (!acik(a)) return sandik('a.' + a); const kald = tak(a); if (SINIF(C.prof.eq.arac) === s) C.prof.eq.arac = ''; C.prof.eq[s] = kald ? '' : a; C.kaydet(); izgara(); }; }
  return { izgara, kapat() { C.aracGoster(null); } };
}
