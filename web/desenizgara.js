// SON CEPHE – envanterde desen ızgaraları: silah desenleri, bıçak modelleri + desenleri, eldivenler. Sandık desenleri gibi dört sütun, aşağı kayar.
// S.des: { ad: 'M416' | 'Bicak' } açıkken sağ panelin tamamı o silahın desenleridir; başlıktaki okla silah listesine dönülür.
import * as KD from './kademe.js';
import * as DS from './desen.js';
const KIL = '<svg class="kil" viewBox="0 0 24 24" aria-hidden="true"><path d="M6 11V8a6 6 0 0 1 12 0v3h2v11H4V11zm3 0h6V8a3 3 0 0 0-6 0z" fill="currentColor"/></svg>', OK = '<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M15 4l-8 8 8 8" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/></svg>';
export function desenIzgaraKur(S, C, q, qa, X) { const { prof, esc } = C, acik = s => DS.acikMi(s, prof, C.ozel()), kilY = s => s.oz ? 'Özel' : s.kd ? KD.GRAD[s.kd] : s.sv ? 'Sv.' + s.sv : '';
  const takili = ad => { const d = prof.sd?.[ad]; return DS.DESEN[d] && acik(DS.DESEN[d].sart) ? d : ''; }, bicak = () => DS.BICAK[prof.bm] && acik(DS.BICAK[prof.bm].sart) ? prof.bm : 'komando', eldiven = () => DS.ELDIVEN[prof.ed] && acik(DS.ELDIVEN[prof.ed].sart) ? prof.ed : '';
  const kart = (id, x, resim, tak, sec, ek = '') => { const a = acik(x.sart); return `<button class="esya dsn ${a ? '' : 'kilit'} ${sec === id ? 'sec' : ''} ${tak === id ? 'tak' : ''}" data-d="${id}" style="--a:${x.c?.[0] || '#8d959b'}">${resim}${ek}<b>${esc(x.ad)}</b>${tak === id ? '<i>✓</i>' : a ? '' : `<i class="kl">${KIL}${kilY(x.sart)}</i>`}</button>`; };
  const suz = L => { const a = S.ara.toLocaleLowerCase('tr'); return L.filter(([, x]) => (S.filtre === 'hepsi' || acik(x.sart) === (S.filtre === 'sahip')) && (!a || x.ad.toLocaleLowerCase('tr').includes(a))); };
  const yaz = (h, f) => { const g = q('.izgara'), k = g.scrollTop; g.innerHTML = h || '<p class="bos">Bu filtrede desen yok.</p>'; g.scrollTop = k; for (const b of g.querySelectorAll('[data-d]')) b.onclick = () => f(b.dataset.d); };
  const baslik = (ad, geri) => { const b = q('.filtre b'); b.innerHTML = geri ? `<button class="dsGeri" aria-label="Silah listesine dön">${OK}<span>${esc(ad)}</span></button>` : esc(ad); if (geri) b.firstChild.onclick = geri; };
  const altYaz = (ad, aciklama, dugme) => { q('.esyaAlt').innerHTML = `<span><b>${esc(ad)}</b><small>${esc(aciklama)}</small></span>${dugme}`; };
  const kilitY = s => DS.sartYazi(s) + (s.oz ? ' · yalnız özel hesaplarda' : ' gerekli');
  const kapa = () => { S.des = null; S.ds = null; q('.izgara').scrollTop = 0; C.desenGoster(); X.izgara(); X.alt(); };
  // seçilen desenin efekti: adı ve küçük canlı görüntüsü

  // ---- bir silahın desenleri
  function desenler() { const { ad } = S.des, bc = ad === 'Bicak', t = takili(ad), sec = S.ds ?? t, L = [['', { ad: 'Standart', sart: {} }], ...Object.entries(DS.DESEN)], tur = bc ? S.des.tur || bicak() : '', isim = bc ? DS.BICAK[tur].ad : S.sec?.ad || ad;
    baslik(`${isim} · ${L.filter(([, x]) => acik(x.sart)).length}/${L.length}`, kapa); yaz(suz(L).map(([id, x]) => kart(id, x, DS.desenResim(bc ? 'b_' + tur : ad, id), t, sec)).join(''), id => { S.ds = id; C.desenGoster(ad, id); desenler(); });
    const x = L.find(([id]) => id === sec)[1], a = acik(x.sart), var_ = sec === t, uz = !bc && ['tufek', 'keskin', 'diger'].includes(S.sec?.kat), bk = bc && !acik(DS.BICAK[tur].sart), bTak = bc && bicak() === tur;
    let b = `<button data-ku class="${a && !var_ ? 'gold' : ''}" ${a && !var_ ? '' : 'disabled'}>${!a ? 'KİLİTLİ' : var_ ? 'TAKILI' : 'KULLAN'}</button>`; if (uz) b += `<button data-y="1" class="dsY ${prof.weapon === S.sec.id ? 'on' : ''}" aria-label="1. silah yap">1</button><button data-y="2" class="dsY ${prof.weapon2 === S.sec.id ? 'on' : ''}" aria-label="2. silah yap">2</button>`; if (bc && !bTak) b += `<button data-bm class="${bk ? '' : 'gold'}" ${bk ? 'disabled' : ''}>${bk ? kilY(DS.BICAK[tur].sart) : 'KUŞAN'}</button>`;
    altYaz(x.ad, !a ? kilitY(x.sart) : bk ? isim + ': ' + kilitY(DS.BICAK[tur].sart) : uz ? `${isim} · 1 ve 2: hangi silah olarak taşınacağı` : isim + ' · herkes görür', b); const d = q('.esyaAlt');
    d.querySelector('[data-ku]').onclick = () => { if (sec) (prof.sd ||= {})[ad] = sec; else delete prof.sd?.[ad]; S.ds = null; C.kaydet(); C.desenGoster(ad, sec); desenler(); }; const m = d.querySelector('[data-bm]'); if (m) m.onclick = () => { prof.bm = tur; C.kaydet(); desenler(); };
    for (const y of d.querySelectorAll('[data-y]')) y.onclick = () => { X.kusan(S.sec, y.dataset.y); desenler(); }; }
  // ---- bıçak modelleri
  function bicaklar() { const t = bicak(); baslik('Bıçaklar'); yaz(suz(Object.entries(DS.BICAK)).map(([id, x]) => kart(id, x, DS.desenResim('b_' + id, takili('Bicak')), t, S.bs ?? t, `<u class="dsO">${Object.keys(DS.DESEN).length + 1} desen</u>`)).join(''), id => { S.bs = id; S.ds = null; S.des = { ad: 'Bicak', tur: id }; C.bicakGoster(id); q('.izgara').scrollTop = 0; desenler(); }); altYaz(DS.BICAK[t].ad, DS.BICAK[t].acik, '<button disabled>KUŞANILI</button>'); }
  // ---- eldivenler
  function eldivenler() { const t = eldiven(), sec = S.oz ?? t, L = [['', { ad: 'Kıyafetin eldiveni', sart: {} }], ...Object.entries(DS.ELDIVEN)]; baslik('Eldivenler'); yaz(suz(L).map(([id, x]) => kart(id, { ...x, c: DS.DESEN[x.d]?.c }, DS.eldivenResim(id), t, sec)).join(''), id => { S.oz = id; C.desenGoster('eldiven', id); eldivenler(); }); const x = L.find(([id]) => id === sec)[1], a = acik(x.sart), v = sec === t;
    altYaz(x.ad, a ? 'Birinci ve üçüncü şahısta elinde görünür · herkes görür' : kilitY(x.sart), `<button data-ku class="${a && !v ? 'gold' : ''}" ${a && !v ? '' : 'disabled'}>${!a ? 'KİLİTLİ' : v ? 'TAKILI' : 'KULLAN'}</button>`); q('[data-ku]').onclick = () => { prof.ed = sec; C.kaydet(); C.desenGoster(); eldivenler(); }; }
  return { takili, ciz() { if (S.des) desenler(); else if (S.kat === 'bicak') bicaklar(); else if (S.kat === 'eldd') eldivenler(); else return false; return true; } }; }
