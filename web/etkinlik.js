// SON CEPHE – etkinlik sayfası: Kızıl GT yarış yolu. Atışta mavi ile kırmızı arasında ışık döner; mavi 1 adım, kırmızı 2 adım ilerletir, yolun sonunda araba oyuncunun olur.
// Fiyat, çekiliş, adım ve UC sunucudan gelir (sunucu/etkinlik.js); burada yalnız gösterilir ve "at" isteği yollanır.
import { EK } from './yatay.js'; import { sim, ucKutu, KZ } from './tasarim152.js';
const sayi = n => Number(n || 0).toLocaleString('tr-TR'), W = ms => new Promise(r => setTimeout(r, ms)), UC = '<img class="ucI" src="img/uc/uc.webp" alt="UC">', top = (L, a, b) => L.slice(a, b).reduce((x, y) => x + y, 0);
export const ETK_ODUL = 'a.SporAraba';
// C: prof, toast, net(), git(sayfa, eşya), geldi(), SANS, ses(ad, düzey), az()
export function etkKur(C) {
  const D = { R: null, X: null, is: false, no: '', hata: '', son: 0, p: 0, atla: false, W0: 0 }, acik = () => D.X?.S.acik === 'etk', q = s => D.X.q(s), azHar = () => matchMedia('(prefers-reduced-motion: reduce)').matches;
  const yeniNo = () => [...crypto.getRandomValues(new Uint8Array(12))].map(b => b.toString(16).padStart(2, '0')).join('');
  function al(r) { D.R = r; C.SANS.bakiye(r.uc); if (Array.isArray(r.hk) && JSON.stringify(r.hk) !== JSON.stringify(C.prof.hk || [])) { C.prof.hk = r.hk; C.geldi(); } }
  async function cek() { try { if (!C.net()?.etk) throw { message: 'Etkinlik için oyun sunucusuna bağlı olmalısın' }; al(await C.net().etk({ is: 'al' })); D.p = D.R.p; D.hata = ''; } catch (e) { D.hata = e?.message || 'Etkinlik bilgisi alınamadı'; } if (acik() && !D.is) ciz(); }
  function sayfa(X) { if (X.S.acik !== 'etk') D.son = 0; D.X = X; ciz(); if (!D.is) cek(); }
  // yolun duraklarının yeri (tasarım: 1844 genişlikte START 262, 1–9, bayrak 1660), şeridin yüzdesi olarak
  const YER = [262, 356, 499, 641, 781, 926, 1066, 1208, 1354, 1496, 1660], yer = p => `${(YER[Math.max(0, Math.min(10, p))] - 22) / 17.98}%`;
  function ciz() { const X = D.X, R = D.R, u = Math.min(1.7, Math.max(.76, Math.min(EK.H / 414, EK.W / 760)));
    X.kabuk('etk', 'KIZIL GT YARIŞ YOLU', ucKutu(R ? sayi(R.uc) : '–', 'l', 'bol'), `<div class="mzQ"><img class="mzR" src="img/y/mz_gt.webp" alt="Kızıl GT" draggable="false"></div>${!R ? `<div class="mzBos">${D.hata ? `<p>${D.hata}</p><button data-yn>YENİDEN DENE</button>` : '<p>Yükleniyor…</p>'}</div>` : govde(R)}<div class="egF" aria-hidden="true"></div>`, 'mz');
    document.getElementById('sayfa').style.setProperty('--u', u + 'px'); D.W0 = EK.W + EK.H * 1e4; q('[data-ucac]').onclick = () => { if (!D.is) C.git('uc'); }; const y = q('[data-yn]'); if (y) y.onclick = () => { D.hata = ''; ciz(); cek(); }; const a = q('[data-at]'); if (a) a.onclick = at; const g = q('[data-gr]'); if (g) g.onclick = () => C.git('inv', ETK_ODUL); }
  function govde(R) { const F = R.fiyat, Y = R.yol, enAz = Math.ceil(Y / 2), kr = R.kirmizi, kl = Y - D.p;
    return `<div class="mzS"><div class="egL"><img src="img/y/mz_logo.webp" alt="KIZIL GT"><p>2 kişilik spor araba<i>•</i>Kalıcı</p></div>
      <section class="egS"><img class="egG" src="img/y/mz_sayac.webp" alt=""><div class="egN">${R.var ? '<b class="sn">SENİN</b><span>KIZIL GT</span>' : `<b>${kl}</b><span>ADIM KALDI</span>`}</div>
        <div class="egA mavi ${D.son === 1 ? 'yan' : ''}" data-z="1"><img src="img/y/mz_ok1.webp" alt=""><b>1 ADIM</b><small>%${100 - kr}</small></div><s class="egI"></s><div class="egA kir ${D.son === 2 ? 'yan' : ''}" data-z="2"><img src="img/y/mz_ok2.webp" alt=""><b>2 ADIM</b><small>%${kr}</small></div>
        <p class="egT"><i></i><span>${R.var ? R.n ? `${R.n} atışta kazandın` : 'Garajında' : `${R.n + 1}. atış`}</span><i></i></p>
        ${R.var ? `<button class="egB sen" data-gr>${KZ}<b>GARAJDA GÖR</b></button>` : `<button class="egB ${R.uc < R.f && !D.no ? 'az' : ''}" data-at>${KZ}<img src="img/y/mz_zar.webp" alt=""><s></s><b>${D.no ? 'YENİDEN DENE' : 'AT'}</b><span>${sayi(R.f)} UC</span></button>`}</section>
      <div class="egY" role="img" aria-label="${R.p}. adım, yol ${Y} adım"><i class="cz"></i><i class="cz ge" style="width:calc(${yer(D.p)} - ${yer(0)})"></i><img class="st" src="img/y/mz_start.webp" alt="">${Array.from({ length: Y - 1 }, (_, i) => `<span class="${i + 1 <= D.p ? 'gec' : ''}" style="left:${yer(i + 1)}">${i + 1}</span>`).join('')}<img class="bt" src="img/y/mz_bitis.webp" alt=""><img class="egO" style="left:${D.p ? yer(D.p) : '8.2%'}" src="img/y/mz_mini.webp" alt="" draggable="false"></div>
      <div class="egF2"><em>Atış fiyatı</em><s></s>${F.map((f, i) => `<b class="${i < R.n ? 'gec' : i === R.n && !R.var ? 'on' : ''}">${sayi(f)}</b>`).join('')}<s></s><small>En az ${enAz} atış (${sayi(top(F, 0, enAz))} UC)</small><s></s><small>En çok ${Y} atış (${sayi(top(F, 0, Y))} UC)</small></div></div>`; }

  // ---- atış: istek hemen gider, ışık dönerken yanıt beklenir. Yanıt gelmezse aynı numarayla yeniden sorulur; sunucu bir numaradan bir kez UC alır
  async function iste() { D.no ||= yeniNo(); for (let i = 0; ; i++) { try { const r = await C.net().etk({ is: 'at', no: D.no }); D.no = ''; return r; } catch (e) { if (['uc', 'is', 'var', 'hiz'].includes(e?.code)) { if (e.code !== 'hiz') D.no = ''; throw e; } if (i >= 3) throw { message: 'Bağlantı koptu. Yeniden bastığında aynı atış sürer, ikinci kez UC alınmaz.' }; await W(1200); } } }
  async function at() { const R = D.R; if (D.is || !R || R.var) return; if (!C.net()?.etk) return C.toast('Sunucuya bağlı değilsin'); if (R.uc < R.f && !D.no) { C.toast(`Yetersiz UC: ${sayi(R.uc)} / ${sayi(R.f)}`); return; }
    D.is = true; D.son = 0; let r = null, hata = null; iste().then(x => { r = x; }, e => { hata = e || {}; }); const az = azHar(), t0 = performance.now(); let z = 1; q('[data-at]').disabled = true; q('.egB').classList.add('don');
    // ışık: seçili renk hem okta hem ekranın kenarlarında yanar. Araba ışık durmadan kıpırdamaz; kırmızıda durursa 2, mavide durursa 1 adım gider
    const yak = (dur = '') => { if (!acik()) return; for (const k of D.X.qa('.egA')) k.classList.toggle('yan', +k.dataset.z === z); const f = q('.egF'); if (f) f.className = `egF ${z === 2 ? 'kir' : 'mavi'} ${dur}`; };
    while (!hata && !(r && performance.now() - t0 > (az ? 250 : 1100))) { z = 3 - z; yak(); if (!az) C.ses('ui_tik', .25); await W(az ? 220 : 110); }
    if (hata) { D.is = false; C.toast(hata.message || 'Atış yapılamadı'); return cek(); }
    if (!az && acik()) { const n = 6 + (z === r.s.z ? 0 : 1); for (let i = 1; i <= n; i++) { z = 3 - z; yak(); C.ses('ui_tik', .3); await W(120 + 330 * (i / n) ** 2.4); } }
    D.son = r.s.z; z = r.s.z; yak('dur'); q('.egA.yan')?.classList.add('dur'); C.ses('ui_tik', .6); await W(az ? 150 : 750);
    // araba adım adım ilerler
    for (let p = r.s.p0 + 1; p <= r.s.p; p++) { D.p = p; if (acik()) { q('.egO').style.left = yer(p); q('.egY>.ge').style.width = `calc(${yer(p)} - ${yer(0)})`; D.X.qa('.egY>span').forEach((s, i) => s.classList.toggle('gec', i + 1 <= p)); const n = q('.egN b'); if (n) n.textContent = R.yol - p; } await W(az ? 60 : 480); }
    D.p = r.s.p; D.is = false; al(r); if (acik()) { ciz(); if (r.s.bitti) kutla(r); } else if (r.s.bitti) C.toast('Kızıl GT garajına eklendi'); }
  function kutla(r) { C.ses('esya_al', .9); const e = document.createElement('div'); e.className = 'etkKu'; e.setAttribute('role', 'dialog'); e.innerHTML = `<h3>TEBRİKLER</h3><img src="img/etk/kizilgt.webp" alt=""><p><b>KIZIL GT</b> artık senin · ${r.n} atış, ${sayi(r.har)} UC</p><footer><button data-tm>TAMAM</button><button data-gg class="gold">GARAJDA GÖR</button></footer>`; D.X.S.el.append(e); e.querySelector('[data-tm]').onclick = () => e.remove(); e.querySelector('[data-gg]').onclick = () => C.git('inv', ETK_ODUL); }
  addEventListener('resize', () => setTimeout(() => { if (acik() && !D.is && D.W0 !== EK.W + EK.H * 1e4) ciz(); }, 120));
  return { sayfa, D, tazele: cek };
}
