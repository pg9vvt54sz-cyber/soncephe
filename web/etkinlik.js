// SON CEPHE – etkinlik sayfası: Kızıl GT yarış yolu. Atışta mavi ile kırmızı arasında ışık döner; mavi 1 adım, kırmızı 2 adım ilerletir, yolun sonunda araba oyuncunun olur.
// Fiyat, çekiliş, adım ve UC sunucudan gelir (sunucu/etkinlik.js); burada yalnız gösterilir ve "at" isteği yollanır.
import { EK } from './yatay.js';
const sayi = n => Number(n || 0).toLocaleString('tr-TR'), W = ms => new Promise(r => setTimeout(r, ms)), UC = '<img class="ucI" src="img/uc/uc.webp" alt="UC">', top = (L, a, b) => L.slice(a, b).reduce((x, y) => x + y, 0);
export const ETK_ODUL = 'a.SporAraba';
// C: prof, toast, net(), git(sayfa, eşya), geldi(), SANS, ses(ad, düzey), az()
export function etkKur(C) {
  const D = { R: null, X: null, is: false, no: '', hata: '', son: 0, p: 0, atla: false, W0: 0 }, acik = () => D.X?.S.acik === 'etk', q = s => D.X.q(s), azHar = () => C.az() || matchMedia('(prefers-reduced-motion: reduce)').matches;
  const yeniNo = () => [...crypto.getRandomValues(new Uint8Array(12))].map(b => b.toString(16).padStart(2, '0')).join('');
  function al(r) { D.R = r; C.SANS.bakiye(r.uc); if (Array.isArray(r.hk) && JSON.stringify(r.hk) !== JSON.stringify(C.prof.hk || [])) { C.prof.hk = r.hk; C.geldi(); } }
  async function cek() { try { if (!C.net()?.etk) throw { message: 'Etkinlik için oyun sunucusuna bağlı olmalısın' }; al(await C.net().etk({ is: 'al' })); D.p = D.R.p; D.hata = ''; } catch (e) { D.hata = e?.message || 'Etkinlik bilgisi alınamadı'; } if (acik() && !D.is) ciz(); }
  function sayfa(X) { if (X.S.acik !== 'etk') D.son = 0; D.X = X; ciz(); if (!D.is) cek(); }
  const yer = (p, yol) => `${p / yol * 100}%`;
  function ciz() { const X = D.X, R = D.R, u = Math.min(1.7, Math.max(.76, Math.min(EK.H / 414, EK.W / 760)));
    X.kabuk('etk', 'KIZIL GT YARIŞ YOLU', `<button class="etkUc" aria-label="UC al">${UC}<b>${R ? sayi(R.uc) : '–'}</b></button>`, !R ? `<div class="etkBos">${D.hata ? `<p>${D.hata}</p><button data-yn>YENİDEN DENE</button>` : '<p>Yükleniyor…</p>'}</div>` : govde(R));
    document.getElementById('sayfa').style.setProperty('--u', u + 'px'); D.W0 = EK.W + EK.H * 1e4; q('.etkUc').onclick = () => { if (!D.is) C.git('uc'); }; const y = q('[data-yn]'); if (y) y.onclick = () => { D.hata = ''; ciz(); cek(); }; const a = q('[data-at]'); if (a) a.onclick = at; const g = q('[data-gr]'); if (g) g.onclick = () => C.git('inv', ETK_ODUL); }
  function govde(R) { const F = R.fiyat, Y = R.yol, enAz = Math.ceil(Y / 2), kr = R.kirmizi;
    return `<div class="etkUst"><div class="etkAr"><img src="img/etk/kizilgt.webp" alt="Kızıl GT" draggable="false"><div><h3>KIZIL GT</h3><p>2 kişilik spor araba · kalıcı</p></div></div>
      <div class="etkSag"><div class="etkSe"><div class="etkK mavi ${D.son === 1 ? 'yan' : ''}" data-z="1"><b>1</b><span>ADIM</span><small>%${100 - kr}</small></div><div class="etkK kir ${D.son === 2 ? 'yan' : ''}" data-z="2"><b>2</b><span>ADIM</span><small>%${kr}</small></div></div>
      ${R.var ? '<button class="etkAt sen" data-gr><b>KIZIL GT SENİN</b><i>GARAJDA GÖR</i></button>' : `<button class="etkAt ${R.uc < R.f ? 'az' : ''}" data-at><b>${D.no ? 'YENİDEN DENE' : 'AT'}</b><i>${UC}${sayi(R.f)}</i></button>`}
      <p class="etkBi">${R.var ? `${R.n ? `${R.n} atışta kazandın · ` : ''}Garajdan kullanabilirsin` : `${R.n + 1}. atış · araba için ${Y - R.p} adım kaldı`}</p></div></div>
      <div class="etkYol" role="img" aria-label="${R.p}. adım, yol ${Y} adım"><div class="etkCi"><i style="width:${yer(D.p, Y)}"></i>${Array.from({ length: Y + 1 }, (_, i) => `<span class="${i <= D.p ? 'gec' : ''} ${i === Y ? 'bit' : ''}" style="left:${yer(i, Y)}">${i === Y ? '' : i || 'START'}</span>`).join('')}<img class="etkOt" style="left:${yer(D.p, Y)}" src="img/etk/kizilgt_yan.webp" alt="" draggable="false"></div></div>
      <div class="etkFi"><span>Atış fiyatı</span>${F.map((f, i) => `<b class="${i < R.n ? 'gec' : i === R.n && !R.var ? 'on' : ''}">${sayi(f)}</b>`).join('')}<small>En az ${enAz} atış (${sayi(top(F, 0, enAz))} UC), en çok ${Y} atış (${sayi(top(F, 0, Y))} UC)</small></div>`; }

  // ---- atış: istek hemen gider, ışık dönerken yanıt beklenir. Yanıt gelmezse aynı numarayla yeniden sorulur; sunucu bir numaradan bir kez UC alır
  async function iste() { D.no ||= yeniNo(); for (let i = 0; ; i++) { try { const r = await C.net().etk({ is: 'at', no: D.no }); D.no = ''; return r; } catch (e) { if (['uc', 'is', 'var', 'hiz'].includes(e?.code)) { if (e.code !== 'hiz') D.no = ''; throw e; } if (i >= 3) throw { message: 'Bağlantı koptu. Yeniden bastığında aynı atış sürer, ikinci kez UC alınmaz.' }; await W(1200); } } }
  async function at() { const R = D.R; if (D.is || !R || R.var) return; if (!C.net()?.etk) return C.toast('Sunucuya bağlı değilsin'); if (R.uc < R.f && !D.no) { C.toast(`Yetersiz UC: ${sayi(R.uc)} / ${sayi(R.f)}`); return; }
    D.is = true; D.son = 0; let r = null, hata = null; iste().then(x => { r = x; }, e => { hata = e || {}; }); const az = azHar(), t0 = performance.now(); let z = 1; q('[data-at]').disabled = true; q('.etkAt').classList.add('don'); const yak = () => { if (acik()) for (const k of D.X.qa('.etkK')) k.classList.toggle('yan', +k.dataset.z === z); };
    while (!hata && !(r && performance.now() - t0 > (az ? 250 : 1100))) { z = 3 - z; yak(); if (!az) C.ses('ui_tik', .25); await W(az ? 200 : 85); }
    if (hata) { D.is = false; C.toast(hata.message || 'Atış yapılamadı'); return cek(); }
    if (!az && acik()) { const n = 6 + (z === r.s.z ? 0 : 1); for (let i = 1; i <= n; i++) { z = 3 - z; yak(); C.ses('ui_tik', .3); await W(90 + 330 * (i / n) ** 2.4); } }
    D.son = r.s.z; z = r.s.z; yak(); q('.etkK.yan')?.classList.add('dur'); C.ses('ui_tik', .6); await W(az ? 100 : 450);
    // araba adım adım ilerler
    for (let p = r.s.p0 + 1; p <= r.s.p; p++) { D.p = p; if (acik()) { q('.etkOt').style.left = q('.etkCi>i').style.width = yer(p, R.yol); D.X.qa('.etkCi>span').forEach((s, i) => s.classList.toggle('gec', i <= p)); } await W(az ? 60 : 420); }
    D.p = r.s.p; D.is = false; al(r); if (acik()) { ciz(); if (r.s.bitti) kutla(r); } else if (r.s.bitti) C.toast('Kızıl GT garajına eklendi'); }
  function kutla(r) { C.ses('esya_al', .9); const e = document.createElement('div'); e.className = 'etkKu'; e.setAttribute('role', 'dialog'); e.innerHTML = `<h3>TEBRİKLER</h3><img src="img/etk/kizilgt.webp" alt=""><p><b>KIZIL GT</b> artık senin · ${r.n} atış, ${sayi(r.har)} UC</p><footer><button data-tm>TAMAM</button><button data-gg class="gold">GARAJDA GÖR</button></footer>`; D.X.S.el.append(e); e.querySelector('[data-tm]').onclick = () => e.remove(); e.querySelector('[data-gg]').onclick = () => C.git('inv', ETK_ODUL); }
  addEventListener('resize', () => setTimeout(() => { if (acik() && !D.is && D.W0 !== EK.W + EK.H * 1e4) ciz(); }, 120));
  return { sayfa, D, tazele: cek };
}
