// (100) Joystik motoru: 8 yön, her yönde aynı hız, dönüşte yavaşlamaz. Parmağın titremesi yönü değiştirmez; yeni yöne kare hızından bağımsız, yumuşak döner.
const D45 = Math.PI / 4, sar = a => Math.atan2(Math.sin(a), Math.cos(a));
export const AYAR = { pay: .11 /* yön sınırında geri tepmeyi önleyen pay (rad, ~6°) */, gecis: 220 /* ms: parmak ortadan karşı tarafa geçerken itiş gücü korunur */, don: 20 /* yöne dönüş hızı (1/sn) */, enDon: 26 /* rad/sn */, hizlan: 14, dur: 14 };
export function joystikMotoru() {
  const M = { yon: -1, son: null };
  M.sifirla = () => { M.yon = -1; M.son = null; };
  // çubuk → sekiz yönden biri ve aynı itiş gücü. ms: şimdiki zaman, olu: ölü bölge
  M.oku = (x, y, ms, olu) => {
    let L = Math.min(1, Math.hypot(x, y)); const s = M.son;
    if (s && L < s.L * .9 && ms - s.t < AYAR.gecis) { if (L < .12) { x = s.x; y = s.y; } L = s.L; } else M.son = { L, x, y, t: ms };
    if (L <= olu) { M.yon = -1; return { x: 0, y: 0, L: 0 }; }
    const a = Math.atan2(x, y); if (M.yon < 0 || Math.abs(sar(a - M.yon * D45)) > D45 / 2 + AYAR.pay) M.yon = (Math.round(a / D45) + 8) % 8;
    if (M.son && M.son.t === ms) { M.son.x = x; M.son.y = y; } const h = M.yon * D45; return { x: Math.sin(h) * L, y: Math.cos(h) * L, L };
  };
  // hız ve yön: yön açıyla döner, hız yönden bağımsızdır (ters yöne basınca da düşmez)
  M.yuru = (S, x, y, hedef, dt) => { const v0 = S.hiz || 0, l = Math.hypot(x, y); S.yon ||= { x: 0, y: 1 };
    if (l > 0 && hedef > 0) { const h = Math.atan2(x, y); if (v0 < .6 || !(S.yon.x || S.yon.y)) { S.yon.x = x / l; S.yon.y = y / l; } else { const y0 = Math.atan2(S.yon.x, S.yon.y), da = sar(h - y0), ad = Math.min(Math.abs(da), Math.max(Math.abs(da) * (1 - Math.exp(-dt * AYAR.don)), Math.min(dt * 1.5, Math.abs(da)))), n = y0 + Math.sign(da) * Math.min(ad, dt * AYAR.enDon); S.yon.x = Math.sin(n); S.yon.y = Math.cos(n); } }
    S.hiz = v0 + (hedef - v0) * (1 - Math.exp(-dt * (hedef > v0 ? AYAR.hizlan : AYAR.dur))); return S; };
  return M;
}
