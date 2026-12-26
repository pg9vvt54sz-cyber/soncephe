// (101) Joystik motoru: 360° serbest yön, 8 yönlü animasyon, her yönde (çaprazda da) aynı hız, dönüşte yavaşlamaz. Yeni yöne kare hızından bağımsız, yumuşak döner.
const sar = a => Math.atan2(Math.sin(a), Math.cos(a));
export const AYAR = { yuru: .45 /* bundan az itiş: yürüme */, kos: .62 /* tam koşu hızı */, gecis: 220 /* ms: parmak ortadan karşı tarafa geçerken itiş gücü korunur */, don: 28 /* yöne dönüş hızı (1/sn) */, enDon: 34 /* rad/sn */, hizlan: 18, dur: 14 };
export function joystikMotoru() {
  const M = { son: null };
  M.sifirla = () => { M.son = null; };
  // çubuk 360° serbesttir: yön olduğu gibi okunur (animasyon sekiz yönden birini anim62.js'te seçer). ms: şimdiki zaman, olu: ölü bölge
  M.oku = (x, y, ms, olu) => {
    let L = Math.min(1, Math.hypot(x, y)); const s = M.son;
    if (s && L < AYAR.yuru && s.L > .6 && ms - s.t < AYAR.gecis) { if (L < .12) { x = s.x; y = s.y; } L = s.L; } else M.son = { L, x, y, t: ms };
    if (L <= olu) return { x: 0, y: 0, L: 0 };
    const b = L / (Math.hypot(x, y) || 1); if (M.son.t === ms || L < .12) return { x: x * b, y: y * b, L }; M.son.x = x; M.son.y = y; return { x: x * b, y: y * b, L };
  };
  // itiş mesafesi → tempo: 0–.5 yürüme, .5–1 koşma. Depar buradan açılmaz, çubuk çentiğe çekilince açılır
  M.tempo = (L, olu) => L <= olu ? 0 : L < AYAR.yuru ? .5 * (L - olu) / (AYAR.yuru - olu) : Math.min(1, .5 + .5 * (L - AYAR.yuru) / (AYAR.kos - AYAR.yuru));
  // hız ve yön: yön açıyla döner, hız yönden bağımsızdır (ters yöne basınca da düşmez)
  M.yuru = (S, x, y, hedef, dt) => { const v0 = S.hiz || 0, l = Math.hypot(x, y); S.yon ||= { x: 0, y: 1 };
    if (l > 0 && hedef > 0) { const h = Math.atan2(x, y); if (v0 < .6 || !(S.yon.x || S.yon.y)) { S.yon.x = x / l; S.yon.y = y / l; } else { const y0 = Math.atan2(S.yon.x, S.yon.y), da = sar(h - y0), ad = Math.min(Math.abs(da), Math.max(Math.abs(da) * (1 - Math.exp(-dt * AYAR.don)), Math.min(dt * 1.5, Math.abs(da)))), n = y0 + Math.sign(da) * Math.min(ad, dt * AYAR.enDon); S.yon.x = Math.sin(n); S.yon.y = Math.cos(n); } }
    S.hiz = v0 + (hedef - v0) * (1 - Math.exp(-dt * (hedef > v0 ? AYAR.hizlan : AYAR.dur))); return S; };
  return M;
}
