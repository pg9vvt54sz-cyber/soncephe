// SON CEPHE – (104) Ali'nin mobil joystick'i. Eski joystick (joy, joystik100.js) ile bağı yoktur; yalnız yön ve itiş üretir, hareketi hareketMotoru.js yapar.
// Parmak takibi, merkez ve sınırlama hh-hang/three-player-controller 0.6.3 VirtualJoystick'ten uyarlandı (MIT, © 2026 屈航; tam metin hareketMotoru.js sonunda).
// Kaynaktan farkı: itiş analogdur, ölü bölgeden sonra hız sıfırdan sıçramaz. (115) Çubuk kendiliğinden depara geçmez ve kilitlenmez: hızlı koşma yalnız KOŞ düğmesiyledir; parmak kalkınca karakter hep durur.
export const CUBUK = Object.freeze({
  yaricap: .4,                      // topuzun yolu: dairenin genişliğine oranı
  yuru0: .2, yuru1: .4,             // ölü bölgenin hemen dışında ve yürüme sınırında hız (tam koşuya oran)
  yuruSon: .32, kosTam: .55,        // itiş: buraya kadar yürüme, buradan sonra tam koşu. (129) yarım itiş tam koşudur
  deparGeri: 1.8,                   // KOŞ açıkken geri çekilince normal koşuya iner, öne ve yanlara hızlı sürer
});
// itiş (0-1) → hız oranı. Kesintisizdir: yürüme ve koşma arasında sıçrama yok
export function tempo104(L, olu) {
  const C = CUBUK; if (L <= olu) return 0; if (L < C.yuruSon) return C.yuru0 + (C.yuru1 - C.yuru0) * (L - olu) / (C.yuruSon - olu);
  return Math.min(1, C.yuru1 + (1 - C.yuru1) * (L - C.yuruSon) / (C.kosTam - C.yuruSon));
}
// Saf durum: ekran bilmez, denenebilir. x sağ, y ileri; büyüklükleri hız oranıdır
export function cubukDurum() {
  const S = { x: 0, y: 0, L: 0, ax: 0, ay: 0, depar: false, kos: false, kilit: false }; // kos: KOŞ düğmesi açık · kilit: düğmeye çubuk boştayken basıldı, bakılan yöne kendiliğinden koşar
  S.sifirla = () => { S.x = S.y = S.L = S.ax = S.ay = 0; S.depar = S.kos = S.kilit = false; };
  // dx, dy: parmağın merkezden uzaklığı (px, y aşağı) · R: yarıçap (px)
  S.cek = (dx, dy, R, olu) => { const d = Math.hypot(dx, dy), L = d / R; S.kilit = false; S.L = L; const g = tempo104(Math.min(1, L), olu); S.depar = S.kos && g > 0 && Math.abs(Math.atan2(dx, -dy)) < CUBUK.deparGeri; const k = S.depar ? 1 : g; S.x = d ? dx / d * k : 0; S.y = d ? -dy / d * k : 0; const m = d ? Math.min(1, L) / d : 0; S.ax = dx * m; S.ay = dy * m; return S; };
  // KOŞ düğmesi. tutuk: parmak çubukta
  S.dugme = tutuk => { if (S.kos) { if (tutuk) S.kos = S.depar = false; else S.sifirla(); } else { S.kos = true; if (!tutuk) { S.kilit = S.depar = true; S.x = 0; S.y = 1; } } return S.kos; };
  return S;
}
const CSS = `body:not(.editing) #hud.ali103 #joy{visibility:hidden;background:none}
#cb104{position:absolute;inset:0;display:none;visibility:visible;border-radius:50%;touch-action:none;will-change:transform;background:radial-gradient(circle,#ffffff14 0 38%,#ffffff26 72%,#ffffff38);box-shadow:inset 0 0 0 1.5px #ffffffb8,inset 0 0 16px #ffffff2e,0 0 3px #0003} /* (115) açık, saydam görünüm */
#cb104>svg{filter:drop-shadow(0 0 1px #0007)}
body:not(.editing) #hud.ali103 #cb104{display:block}
#cb104 *{pointer-events:none}#cb104 svg{position:absolute;inset:0;width:100%;height:100%;overflow:visible}
#joy #cb104 i{position:absolute;left:29%;top:29%;width:42%;height:42%;border-radius:50%;will-change:transform;background:radial-gradient(circle at 38% 32%,#fffffff0,#dfe5ecd0 45%,#a9b4c0c0);box-shadow:0 2px 7px #0007,inset 0 0 0 1px #ffffffb0;opacity:.8}
#cb104.tut i{opacity:1}#cb104 .yn{opacity:0;transform-origin:50% 50%}#cb104.git .yn{opacity:1}
#cb104 u{position:absolute;left:50%;top:-37%;width:32%;height:32%;margin-left:-16%;border-radius:50%;display:grid;place-items:center;background:#0a0e1466;box-shadow:inset 0 0 0 1.5px #ffffff66;color:#fff;opacity:0;text-decoration:none}
#cb104.kilit u{opacity:1}#cb104.kilit u{pointer-events:auto}#cb104.depar u,#cb104.kilit u{background:#d08a1ed9;box-shadow:inset 0 0 0 1.5px #ffe2a8}#cb104 u svg{position:static;width:64%;height:64%}#cb104 .kl{display:none}#cb104.kilit .kl{display:block}#cb104.kilit .ko{display:none}
#cb104.depar .yn path,#cb104.kilit .yn path{stroke:#ffc35a}`;
// C: { kap: #joy, nok(dokunuş), kutu(el), acik() → Ali yayayken doğru, olu(), tur() → sabit|serbest|kayan, zemin(el) → boş alana mı basıldı, avuc(t), titre(), basla() }
export function cubuk104Kur(C) {
  const S = cubukDurum(), st = document.createElement('style'), e = document.createElement('div'); st.textContent = CSS; document.head.append(st); e.id = 'cb104'; e.setAttribute('aria-label', 'Hareket çubuğu');
  e.innerHTML = '<svg viewBox="0 0 100 100" fill="none" stroke-linecap="round" stroke-linejoin="round"><circle cx="50" cy="50" r="33" stroke="#fff" stroke-opacity=".22" stroke-width=".8"/><path d="M46 9.500 50 5.500 54 9.500M46 90.500 50 94.500 54 90.500M9.500 46 5.500 50 9.500 54M90.500 46 94.500 50 90.500 54" stroke="#fff" stroke-opacity=".6" stroke-width="1.600"/><g class="yn"><path d="M31.500 6.500A47.300 47.300 0 0 1 68.500 6.500" stroke="#fff" stroke-width="3.200"/></g></svg><u><svg class="ko" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="15" cy="4" r="1.800" fill="currentColor"/><path d="M7 9l4-2 3 1.500-2.500 5 3.500 2.500V21M11.500 13.500 9.500 17 5 18M14 8.500l2 2.500h3"/></svg><svg class="kl" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.200" stroke-linecap="round"><rect x="5.500" y="11" width="13" height="9" rx="2" fill="currentColor" stroke="none"/><path d="M8.500 11V8a3.500 3.500 0 0 1 7 0v3"/></svg></u><i></i>';
  C.kap.append(e); const K = e.querySelector('i'), Y = e.querySelector('.yn'); let cx = 0, cy = 0, R = 50, o = 1;
  const A = { S, id: null, get x() { return S.x; }, get y() { return S.y; }, get L() { return Math.hypot(S.x, S.y); }, get depar() { return S.depar; }, get kilit() { return S.kilit; } };
  const ciz = () => { const c = e.classList; c.toggle('tut', A.id !== null); c.toggle('git', !!(S.x || S.y)); c.toggle('depar', S.depar); c.toggle('kilit', S.kilit); C.kosUi?.(S.kos); K.style.transform = S.kilit ? `translate(0,${-R / o}px)` : S.ax || S.ay ? `translate(${S.ax * R / o}px,${S.ay * R / o}px)` : ''; if (S.x || S.y) Y.style.transform = `rotate(${Math.atan2(S.x, S.y)}rad)`; };
  let sonN = null; A.cek = N => { sonN = N; S.cek(N.x - cx, N.y - cy, R, C.olu()); ciz(); };
  A.kos = () => { S.dugme(A.id !== null); C.titre(); if (A.id !== null && sonN) A.cek(sonN); else ciz(); };
  A.birak = () => { if (A.id === null && !S.kilit) return; A.id = null; e.style.translate = ''; S.sifirla(); ciz(); };
  A.sifirla = () => { if (A.id !== null || S.kilit) A.birak(); };
  // sabit: yalnız daire · serbest: daireye basınca merkez yerinde, boş köşeye basınca parmağın altında · kayan: merkez hep parmağın altında
  A.tut = (t, N, r, alt) => { const w = r.width, mx = r.left + w / 2, my = r.top + w / 2, uz = Math.hypot(N.x - mx, N.y - my), tur = C.tur(), kay = alt || tur === 'kayan' || tur !== 'sabit' && uz > w * .675;
    o = w / (C.kap.offsetWidth || w) || 1; R = Math.max(32, w * CUBUK.yaricap); cx = kay ? N.x : mx; cy = kay ? N.y : my; e.style.translate = kay ? `${(cx - mx) / o}px ${(cy - my) / o}px` : ''; A.id = t.identifier; const k = S.kos; S.sifirla(); S.kos = k; /* KOŞ'a basıp çubuğa geçince hızlı koşu sürer */ C.basla(); A.cek(N); };
  const icinde = (N, r) => Math.hypot(N.x - r.left - r.width / 2, N.y - r.top - r.height / 2) < r.width * .675 || C.tur() !== 'sabit' && N.x < r.left + r.width * 1.3 && N.y > r.top - r.height * .35;
  addEventListener('touchstart', ev => { if (!C.acik()) return; if (A.id !== null && ![...ev.touches].some(t => t.identifier === A.id)) A.birak(); // bitişi duyulmamış parmak
    for (const t of ev.changedTouches) { const kl = S.kilit && t.target.closest?.('#cb104 u'); if (kl) { A.birak(); if (ev.cancelable) ev.preventDefault(); continue; } if (A.id !== null) continue; if (!e.contains(t.target) && (C.avuc(t) || !C.zemin(t.target))) continue; /* (115) dairenin üstüne basan geniş başparmak da tutar; avuç yalnız dairenin dışında sayılmaz */ const r = C.kutu(C.kap), N = C.nok(t); if (!(r.width > 0) || !e.contains(t.target) && !icinde(N, r)) continue; A.tut(t, N, r); if (ev.cancelable) ev.preventDefault(); } }, { capture: true, passive: false });
  // (115) sahipsiz parmak: joystick bölgesine değdiği hâlde tutamamış (geniş temas, o an kapalı joystick, düşüp kalkma) parmak kıpırdayınca joystiği alır; kaldırıp yeniden basmak gerekmez
  addEventListener('touchmove', ev => { if (A.id !== null || !C.acik()) return; for (const t of ev.changedTouches) { if (!e.contains(t.target) && !C.kap.contains(t.target)) continue; /* paraşütte tutulan joystick inişte de sürer */ const r = C.kutu(C.kap); if (r.width > 0) { A.tut(t, C.nok(t), r); return; } } }, { capture: true, passive: true });
  // (127) araç oklarında ya da yükleme ekranında kalan parmak: araçtan inince (ekran açılınca) aynı yerde duruyorsa joystiğe geçer, merkez parmağın altıdır
  addEventListener('touchmove', ev => { if (A.id !== null || !C.acik()) return; for (const t of ev.changedTouches) { if (!t.target.closest?.('#aSol,#aSag,#aIleri,#aGeri,#aFren,#aDir,#load')) continue; const r = C.kutu(C.kap), N = C.nok(t); if (!(r.width > 0) || !icinde(N, r)) continue; A.tut(t, N, r, true); return; } }, { capture: true, passive: true });
  addEventListener('touchmove', ev => { if (A.id === null) return; for (const t of ev.changedTouches) if (t.identifier === A.id) { A.cek(C.nok(t)); if (ev.cancelable) ev.preventDefault(); } }, { capture: true, passive: false });
  for (const ad of ['touchend', 'touchcancel']) addEventListener(ad, ev => { for (const t of ev.changedTouches) if (t.identifier === A.id) A.birak(); }, { capture: true, passive: true });
  return A;
}
