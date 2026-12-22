// SON CEPHE – ağdan gelen konumların akıcı oynatılması. Paketler gönderenin saatiyle damgalanır; alıcı küçük bir gecikmeyle iki paketin arasını doldurur.
// Gecikme hattın dalgalanmasına göre 90–320 ms arasında kendini ayarlar; paket gecikirse en çok 150 ms ileri sürülür, sonra durur (ışınlanma yok).
export class Ara {
  constructor() { this.L = []; this.of = null; this.ge = 140; this.dal = 20; this.ar = 100; this.o = { x: 0, y: 0, z: 0, r: 0 }; }
  ekle(t, x, y, z, r, simdi) { const L = this.L, s = L.at(-1); if (s && t <= s.t) { if (s.t - t < 4000) return; L.length = 0; this.of = null; } // gönderen yeniden başladı
    const f = simdi - t; if (this.of === null || Math.abs(f - this.of) > 3000) this.of = f; else { this.dal += (Math.abs(f - this.of) - this.dal) * 0.1; this.of += (f - this.of) * (f < this.of ? 0.3 : 0.03); }
    if (s) { if (Math.hypot(x - s.x, z - s.z) > 25) L.length = 0; else this.ar += (Math.min(400, t - s.t) - this.ar) * 0.15; } L.push({ t, x, y, z, r }); if (L.length > 24) L.shift(); }
  oku(simdi, dt) { const L = this.L, o = this.o; if (!L.length) return null; const h = Math.max(90, Math.min(320, this.ar * 1.15 + this.dal * 2)); this.ge += (h - this.ge) * Math.min(1, dt * 1.5); const t = simdi - this.of - this.ge;
    let i = L.length - 1; while (i > 0 && L[i].t > t) i--; const a = L[i], b = L[i + 1]; if (i > 2) { L.splice(0, i - 2); i = 2; }
    if (!b) { const q = L[L.length - 2], g = Math.max(0, Math.min(150, t - a.t)); let k = 0; if (q && a.t > q.t && a.t - q.t < 400) k = g / (a.t - q.t); o.x = a.x + (q ? (a.x - q.x) * k : 0); o.y = a.y; o.z = a.z + (q ? (a.z - q.z) * k : 0); o.r = a.r; return o; }
    const k = Math.max(0, Math.min(1, (t - a.t) / (b.t - a.t))), T = b.t - a.t, p = i > 0 ? L[i - 1] : null, n = L[i + 2];
    if (T > 60 && (p || n)) { // seyrek paketlerde (uzaktaki kişi) komşu paketlerin hızıyla eğri geçiş: köşeli, kesik hareket yok; duran kişi ileri taşmaz
      const d = Math.hypot(b.x - a.x, b.z - a.z), k2 = k * k, k3 = k2 * k, h1 = k3 - 2 * k2 + k, h2 = k3 - k2, h3 = 3 * k2 - 2 * k3, kes = (q, r, e) => q && r && r.t - q.t < 900 ? (r[e] - q[e]) / (r.t - q.t) : null, sn = v => { const m = d * 1.6; return v > m ? m : v < -m ? -m : v; };
      if (!a.v) { a.v = [kes(p, b, 'x') ?? (b.x - a.x) / T, kes(p, b, 'z') ?? (b.z - a.z) / T]; } // paketin hızı bir kez belirlenir: yeni paket gelince eğri ortasında değişip zıplamaz
      if (!b.v) { b.v = [kes(a, n, 'x') ?? (b.x - a.x) / T, kes(a, n, 'z') ?? (b.z - a.z) / T]; }
      for (const [e, i] of [['x', 0], ['z', 1]]) { const df = b[e] - a[e], va = d < .01 ? 0 : sn(a.v[i] * T), vb = d < .01 ? 0 : sn(b.v[i] * T); o[e] = a[e] + df * h3 + va * h1 + vb * h2; } } else { o.x = a.x + (b.x - a.x) * k; o.z = a.z + (b.z - a.z) * k; }
    o.y = a.y + (b.y - a.y) * k; o.r = a.r + Math.atan2(Math.sin(b.r - a.r), Math.cos(b.r - a.r)) * k; return o; }
}
