// SON CEPHE – ekran yönü. Oyun ilk andan itibaren yatay çizilir.
// Telefon dikey tutuluyorsa (ör. iPhone'da dönüş kilidi açıkken) bütün arayüz 90° döndürülür; dokunma ve ölçüler de çevrilir.
export const EK = { W: innerWidth, H: innerHeight, don: false };
const kaba = matchMedia('(pointer:coarse)').matches || 'ontouchstart' in window;
export function ekranOlc() {
  const a = document.activeElement; if (EK.hazir && a && /^(INPUT|TEXTAREA)$/.test(a.tagName) && a.type !== 'range') return false; // klavye açıkken yön değiştirme
  const w = innerWidth, h = innerHeight; EK.hazir = true; EK.don = kaba && h > w * 1.05; EK.W = EK.don ? h : w; EK.H = EK.don ? w : h;
  const r = document.documentElement.style; r.setProperty('--vw', EK.W / 100 + 'px'); r.setProperty('--vh', EK.H / 100 + 'px'); r.setProperty('--ew', w + 'px');
  const c = document.body.classList; c.toggle('don', EK.don); c.toggle('kisa', EK.H <= 450); c.toggle('dar', EK.H <= 450 || EK.W <= 700); return true;
}
// ekran noktası → oyun (yatay) koordinatı
export const nok = e => EK.don ? { x: e.clientY, y: innerWidth - e.clientX } : { x: e.clientX, y: e.clientY };
export function kutu(el) { const r = el.getBoundingClientRect(); return EK.don ? { left: r.top, top: innerWidth - r.right, width: r.height, height: r.width } : r; }
// Android tarayıcıda ilk dokunuşta tam ekran + yatay kilit (iPhone desteklemez; orada döndürme devrededir)
let cerceve = false; try { cerceve = window.top !== window; } catch { cerceve = true; }
if (kaba && !cerceve && !window.Capacitor && !window.SC_KABUK && document.documentElement.requestFullscreen && !matchMedia('(display-mode: standalone),(display-mode: fullscreen)').matches)
  addEventListener('click', () => { document.documentElement.requestFullscreen({ navigationUI: 'hide' }).then(() => screen.orientation?.lock?.('landscape')).catch(() => {}); }, { once: true, capture: true });
else if (kaba) { try { screen.orientation?.lock?.('landscape')?.catch?.(() => {}); } catch {} }
ekranOlc();
