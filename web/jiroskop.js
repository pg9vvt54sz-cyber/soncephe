// SON CEPHE – jiroskop matematiği (oyundan bağımsız, test edilebilir).
// W3C DeviceMotion: rotationRate.alpha = X, beta = Y, gamma = Z ekseni (derece/sn). Cihaz eksenleri dikey tutuşa göredir: +X sağ, +Y yukarı, +Z ekrandan dışarı.
// Bazı eski tarayıcılar alpha=Z, beta=X, gamma=Y verir: yerçekimi vektörünün değişimiyle hangisinin doğru olduğu ölçülür (dg/dt = -w × g; işaretten bağımsız).
export class Jiroskop {
  constructor() { this.h = [0, 0]; this.n = 0; this.duzen = 0; this.sifirla(); }
  sifirla() { this.f = [0, 0]; this.g = null; this.son = 0; this.isin = 0.12; } // açılınca ilk 0,12 sn yok sayılır: ani sıçrama olmaz
  static eksen(rr, d) { const a = rr.alpha || 0, b = rr.beta || 0, c = rr.gamma || 0; return d ? [b, c, a] : [a, b, c]; }
  // (135) iki ölçüm arasındaki gerçek süre (sn). Oyun bir an takılınca tarayıcı ara ölçümleri atar; sensörün bildirdiği sabit aralık kullanılırsa kamera telefondan geri kalır. zaman: olayın zamanı (ms), aralik: e.interval (Chrome ms, eski iOS saniye)
  sure(zaman, aralik) { const iv = aralik || 16, a = Math.min(.05, iv > 1 ? iv / 1000 : iv), d = (zaman - this.son) / 1000; const ilk = !this.son; this.son = zaman; return ilk || !(d >= 0) || d > .3 ? a : d; }
  // (135) bazı uygulama pencereleri telefon yatayken de ekran açısını 0 bildirir: o zaman sağa dönüş yukarı bakış olurdu. Yerçekiminden hangi yana yatırıldığı bulunur. ters: iPhone yerçekimini ters işaretle verir
  static ekran(aci, gr, yatay, dikTelefon, ters) { return (aci === 0 || aci === 180) && yatay && dikTelefon && gr && Math.abs(gr.x) > 5 && Math.abs(gr.x) > Math.abs(gr.y) * 1.8 ? (gr.x > 0) !== !!ters ? 90 : 270 : aci; }
  // aci: ekran açısı (0/90/180/270), g: accelerationIncludingGravity. Dönen: {yaw, pitch} derece/sn; yaw + = sola, pitch + = yukarı
  adim(rr, gr, aci, dt) {
    const g = gr && [gr.x, gr.y, gr.z].every(Number.isFinite) && Math.hypot(gr.x, gr.y, gr.z) > 4 ? [gr.x, gr.y, gr.z] : null;
    if (g && this.g && dt > .004) for (let d = 0; d < 2; d++) { const w = Jiroskop.eksen(rr, d).map(v => v * Math.PI / 180), G = this.g; if (Math.hypot(...w) < 0.5) break;
      const cx = w[1] * G[2] - w[2] * G[1], cy = w[2] * G[0] - w[0] * G[2], cz = w[0] * G[1] - w[1] * G[0]; const e = Math.hypot((g[0] - G[0]) / dt + cx, (g[1] - G[1]) / dt + cy, (g[2] - G[2]) / dt + cz); this.h[d] = this.h[d] * 0.985 + e; if (d) this.n++; }
    if (this.n > 40) { if (this.h[1] < this.h[0] * 0.55) this.duzen = 1; else if (this.h[0] < this.h[1] * 0.55) this.duzen = 0; }
    this.g = g;
    const w = Jiroskop.eksen(rr, this.duzen);
    // ekranın sağ ve yukarı yönleri, cihaz eksenlerinde
    const [sx, sy, ux, uy] = aci === 90 ? [0, -1, 1, 0] : aci === 270 ? [0, 1, -1, 0] : aci === 180 ? [-1, 0, 0, -1] : [1, 0, 0, 1];
    const wu = w[0] * ux + w[1] * uy, wo = w[2]; let pitch = w[0] * sx + w[1] * sy, yaw = wu;
    // telefon yatık tutuluyorsa sağa sola dönüş ekran normalinde de görünür: gerçek düşey eksene izdüşür
    if (g) { let a = g[0] * ux + g[1] * uy, b = g[2]; const L = Math.hypot(a, b); if (L > 3) { a /= L; b /= L; const s = Math.abs(a) > 0.35 ? Math.sign(a) : Math.sign(b) || 1; a *= s; b *= s; yaw = wu * a + wo * b; } }
    if (this.isin > 0) { this.isin -= dt; return { yaw: 0, pitch: 0 }; }
    const olu = v => { const m = Math.abs(v); return m < 0.35 ? 0 : m < 1.2 ? v * (m - 0.35) / 0.85 : v; };
    this.f[0] += (olu(yaw) - this.f[0]) * 0.65; this.f[1] += (olu(pitch) - this.f[1]) * 0.65; return { yaw: this.f[0], pitch: this.f[1] };
  }
}
