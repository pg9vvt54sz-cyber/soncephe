// SON CEPHE – Windows uygulamasında ekran ayarları: tam ekran / pencere, çözünürlük, oyundan çıkış. Tarayıcıda ve telefonda hiçbir şey göstermez.
// Tam ekranda çözünürlük oyunun 3B çizim çözünürlüğüdür (yazılar hep keskin kalır); pencerede pencerenin boyudur.
export function pencereKur(C) { // C: uygula() çözünürlük değişince, macta(), onayla(baslik, evet, is)
  const P = window.SC_KABUK?.pencere; if (!P) return { html: () => '', cikisHtml: () => '', bagla() {} };
  let S = { tam: true, coz: 0, w: 1280, h: 720, ekran: { w: screen.width, h: screen.height }, boylar: [] };
  const hesap = () => { const k = innerHeight * devicePixelRatio, o = S.tam && S.coz && k ? Math.min(1, S.coz / k) : 1, d = Math.abs(o - (window.SC_COZ || 1)) > .004; window.SC_COZ = o; if (d) C.uygula(); };
  const al = q => { if (q) { S = q; hesap(); } return S; }; P.durum().then(al, () => {}); addEventListener('resize', hesap);
  let m0 = null; setInterval(() => { const m = !!C.macta(); if (m !== m0) P.macta(m0 = m); }, 1500); // maçta arka planda kısma kapanır, ekran kararmaz
  const degis = async o => al(await P.ayarla(o)), COZ = () => [[0, `Ekranın kendisi (${S.ekran.w}×${S.ekran.h})`], ...[2160, 1440, 1080, 900, 720, 576].filter(h => h < S.ekran.h).map(h => [h, `${Math.round(h * S.ekran.w / S.ekran.h / 2) * 2}×${h}`])];
  return {
    html: () => `<div class="shead">Ekran</div><div class="opts"><button data-ptam="1" class="${S.tam ? 'gold' : ''}">Tam ekran</button><button data-ptam="0" class="${S.tam ? '' : 'gold'}">Pencere</button></div>
      <div class="shead">Çözünürlük</div><div class="opts">${S.tam ? COZ().map(([h, a]) => `<button data-pcoz="${h}" class="${S.coz === h ? 'gold' : ''}">${a}</button>`).join('') : S.boylar.map(([w, h]) => `<button data-pboy="${w}x${h}" class="${S.w === w && S.h === h ? 'gold' : ''}">${w}×${h}</button>`).join('')}</div>
      <small style="opacity:.7">F11 ya da Alt + Enter tam ekranla pencere arasında geçer. Düşük çözünürlük ekran kartını rahatlatır.</small>`,
    cikisHtml: () => '<div class="row"><button data-pcik="1">OYUNDAN ÇIK</button></div>',
    bagla(b, rerender) {
      const is = (s, f) => { for (const t of b.querySelectorAll(`[${s}]`)) t.onclick = () => Promise.resolve(f(t.getAttribute(s))).then(rerender, () => {}); };
      is('data-ptam', v => degis({ tam: v === '1' })); is('data-pcoz', v => degis({ coz: +v })); is('data-pboy', v => { const [w, h] = v.split('x').map(Number); return degis({ w, h }); });
      for (const t of b.querySelectorAll('[data-pcik]')) t.onclick = () => C.onayla(C.macta() ? 'Maç sürüyor. Oyundan çıkmak istediğine emin misin?' : 'Oyundan çıkmak istediğine emin misin?', 'Çık', async () => { window.__sorma = 1; P.cik(); }); } };
}
