// SON CEPHE – vurulunca ya da yakına bomba düşünce gözlerin bulanıklaşması (sürüm 133). Oyun resmi kısa süre bulanıklaşır, kenarlar kararır, sonra yavaşça netleşir; düğmeler ve yazılar net kalır.
// Her karede iş yapılmaz: tarayıcının kendi canlandırması kullanılır, bittiğinde hiçbir yük kalmaz (telefonda ek doku ya da çizim yok).
export function bulanikKur(C) { // C: canvas, perde (kararan katman), etkin(), tel (telefon), fps() (son ölçülen kare hızı; 0 = bilinmiyor)
  // (137) tarayıcı bulanıklığı telefonda bütün ekranı her karede yeniden süzer; Çanakkale'de sık isabet ve bombada üst üste binip kasıyordu. Telefonda yalnız belirgin isabette, en çok 6 sn'de bir ve yarım saniye bulanıklaşır; arada ve kare hızı düşükken yalnız kenarlar kararır (yükü yok)
  const K = { say: 0, g: 0, son: null }; let a = null, b = null, bit = 0, sonB = -1e9;
  const kalan = () => { const k = (bit - performance.now()) / 1000; return (a || b) && k > 0 ? K.g * Math.min(1, k / (.5 + K.g * 1.6)) : 0; };
  // g: 0–1 şiddet. Süren bir bulanıklık varken daha zayıfı onu kesmez
  K.vur = (g, neden = '') => { if (!(g > .04) || !C.etkin() || !C.canvas.animate) return false; const k = kalan(); g = Math.min(1, Math.max(g, k + g * .35)); if (g < k + .03) return false; K.sil(); K.g = g; K.say++; K.son = neden; const h = C.tel, t0 = performance.now(), fp = C.fps?.() || 60, suz = !h || g >= .3 && t0 - sonB > 6000 && fp >= 40, s = h ? .35 + g * .3 : .5 + g * 1.6, px = (h ? 1.5 + g * 3.5 : 1.5 + g * 6.5) * Math.max(.7, Math.min(1.6, innerHeight / 420)), f = (p, z) => ({ filter: `blur(${p.toFixed(1)}px)`, transform: `scale(${z})` }); bit = t0 + s * 1000; if (suz) sonB = t0;
    a = !suz ? null : C.canvas.animate([{ ...f(px * .55, 1.01), offset: 0 }, { ...f(px, 1.03), offset: .07 }, { ...f(px * .5, 1.018), offset: .4 }, { ...f(px * .62, 1.022), offset: .52 }, { ...f(0, 1), offset: 1 }], { duration: s * 1000, easing: 'ease-out' }); if (a) a.onfinish = () => { a = null; };
    b = C.perde?.animate?.([{ opacity: 0 }, { opacity: .25 + g * .6, offset: .08 }, { opacity: 0 }], { duration: (h ? 1.6 : 1) * s * 1000 }) || null; return true; };
  K.patla = d => { if (d < 22) K.vur(Math.pow(1 - d / 22, .8), 'bomba'); }; // d: patlamaya uzaklık (m)
  K.isabet = n => K.vur(Math.min(1, .16 + n / 75), 'isabet'); // n: giden can
  K.sil = () => { a?.cancel(); b?.cancel(); a = b = null; }; K.kalan = kalan; return K; }
