// SON CEPHE – menülerin kenar payı. iPhone yatayda çentik payını iki yana da verir, oysa çentik tek yandadır:
// boş yanda menüler ekranın kenarına yaklaşır, çentikli yanda yalnız çentiği geçecek kadar pay kalır. Maç ekranı ve Android değişmez.
export function kenarKur({ ios, don }) {
  const s = document.createElement('div'); s.style.cssText = 'position:fixed;visibility:hidden;pointer-events:none;width:0;height:0;padding-left:env(safe-area-inset-left);padding-right:env(safe-area-inset-right);padding-top:env(safe-area-inset-top)'; document.body.append(s);
  function olc() { const c = getComputedStyle(s), sol = parseFloat(c.paddingLeft) || 0, sag = parseFloat(c.paddingRight) || 0, ust = parseFloat(c.paddingTop) || 0, d = don(), B = document.body.classList;
    // window.orientation: 90 → telefonun üstü (çentik) solda, -90 → sağda; başka değer → hangi yanda olduğu bilinmiyor, iki yana da çentik payı
    const a = d ? 90 : +window.orientation || 0, var_ = ios && (d ? ust > 40 : sol > 40 && sag > 40), solda = var_ && a !== -90, sagda = var_ && !d && a !== 90;
    B.toggle('cenSol', solda); B.toggle('cenSag', sagda); B.toggle('bosSol', var_ && !solda); B.toggle('bosSag', var_ && !d && !sagda); }
  olc(); addEventListener('resize', olc); addEventListener('orientationchange', () => { olc(); setTimeout(olc, 300); }); document.addEventListener('visibilitychange', olc); return { olc };
}
