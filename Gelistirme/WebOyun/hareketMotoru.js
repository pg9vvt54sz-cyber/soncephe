// SON CEPHE – (103) Ali'nin hareket motoru. Animasyon, joystick, kemik ve IK bilgisi içermez: girdi olarak dünya yönü ve hedef hız alır, konum ve hız üretir.
// Yöntem hh-hang/three-player-controller 0.6.3'ten uyarlandı (MIT, © 2026 屈航; tam metin dosya sonunda): hedef hıza sabit ivmeyle yaklaşma, küçük adımlı kapsül
// itmesi, yere yapıştırma, merkez ışını boşa düşünce hacimli zemin yoklaması. Kaynaktaki üçgen ağı çarpışması yerine oyunun kendi dünya sorguları kullanılır.
export const MOTOR = Object.freeze({
  adim: 1 / 120, enDt: .1,              // iç adım (sn) ve bir karede işlenecek en uzun süre
  ivme: 36, donIvme: 58, fren: 42,      // m/sn²: kalkış, ters yöne dönüş, durma
  havaIvme: 5, havaSap: 1.6,            // (110) havada yön verme: ivme ve kalkış hızından en çok sapma (m/sn)
  havaDon: 3.2,                         // havada gövdenin dönüş hızı (rad/sn)
  g: 14, enDusus: 55, zipla: 5.2,       // yerçekimi, en yüksek düşüş hızı, kalkış hızı
  basamak: .45,                         // kendiliğinden çıkılan / inilen yükseklik
  egim: 50, kay: 9,                     // yürünebilen en dik yamaç (derece), dik yamaçta kayma ivmesi
  yokla: .4,                            // hacimli zemin yoklaması: yarıçapın oranı
  don: 32, enDon: 24,                   // gövde dönüşü: yaklaşma (1/sn) ve en yüksek hız (rad/sn)
  gor: 16,                              // basamakta gövdenin yumuşama hızı (1/sn)
});
const sar = a => Math.atan2(Math.sin(a), Math.cos(a)), KOS_EGIM = Math.cos(MOTOR.egim * Math.PI / 180);

// D: { zemin(x, z, y) → y+basamak'tan yüksek olmayan en üst yüzey, it(p, r, y) → p'yi engelden çıkarır, siper?(p, r, y) → siper ve tünel duvarı, tavan?(x, z, y) → baş üstündeki yüzey, son?(p, önce, dt) → haritaya özel sınır }
export function hareketMotoru(D) {
  const S = { vx: 0, vy: 0, vz: 0, yerde: true, hiz: 0, bak: null, yon8: -1, egim: 0, dik: false, gorY: 0, inis: 0, yol: 0, kx: 0, kz: 0, hizliDon: false }, once = { x: 0, y: 0, z: 0 }, D0 = { x: 0, y: 0, z: 0 }, N = { x: 0, y: 1, z: 0, basamak: false }; let nx = NaN, ny = 0, nz = 0; // N'nin ölçüldüğü yer: duran karakterde yeniden ölçülmez

  S.sifirla = () => { S.kx = S.kz = 0; S.vx = S.vy = S.vz = S.hiz = S.gorY = S.inis = S.egim = 0; S.yerde = true; S.dik = false; S.bak = null; S.yon8 = -1; };

  // Yüzey normali. İki ayrı aralıkta aynı eğim okunuyorsa yamaçtır; okunmuyorsa basamak kenarıdır ve yamaç sayılmaz.
  function normal(p, y) {
    const a = .12, h = (x, z) => D.zemin(p.x + x, p.z + z, y);
    const e = (x, z) => { const i1 = h(x * a, z * a) - y, i2 = h(x * 2 * a, z * 2 * a) - y, g1 = y - h(-x * a, -z * a), g2 = y - h(-x * 2 * a, -z * 2 * a), u = i1 / a, v = i2 / (2 * a), s = g1 / a, t = g2 / (2 * a), pay = .25 + .25 * Math.abs(u);
      const i = Math.abs(u - v) < pay, g = Math.abs(s - t) < .25 + .25 * Math.abs(s); if (!i || !g || Math.abs(u - s) > .6 + .3 * Math.abs(u)) N.basamak = true; return i && g ? (u + s) / 2 : i ? u : g ? s : 0; };
    N.basamak = false; const gx = e(1, 0), gz = e(0, 1), l = Math.hypot(gx, 1, gz); N.x = -gx / l; N.y = 1 / l; N.z = -gz / l; return N;
  }
  // Merkez ışını yakın yer bulamazsa (dar aralık, kenar) çevrede dört nokta yoklanır: karakter iki tahta arasından düşmez; yürürken boşluğun öbür yanı bir basamak yüksekse ona basar.
  function yer(p, r) {
    let g = D.zemin(p.x, p.z, p.y); if (p.y - g <= MOTOR.basamak) return g; const k = r * MOTOR.yokla;
    for (let i = 0; i < 4; i++) { const h = D.zemin(p.x + (i === 0 ? k : i === 1 ? -k : 0), p.z + (i === 2 ? k : i === 3 ? -k : 0), p.y); if (h > g && h <= p.y + (S.yerde ? MOTOR.basamak : .05)) g = h; } return g;
  }

  // G: { x, z: dünya yönü (0-1), hiz: hedef hız m/sn, zipla }
  function adim(p, G, r, h) {
    const L = Math.hypot(G.x, G.z), ileri = L > 1e-3 && G.hiz > 0, tx = ileri ? G.x / L * G.hiz : 0, tz = ileri ? G.z / L * G.hiz : 0;
    const v0x = S.vx, v0z = S.vz, dx = tx - S.vx, dz = tz - S.vz, d = Math.hypot(dx, dz);
    if (d > 0 && !S.dik) { const ters = ileri && S.vx * tx + S.vz * tz < 0; let a = S.yerde ? ileri ? ters ? MOTOR.donIvme : MOTOR.ivme : MOTOR.fren : ileri ? MOTOR.havaIvme : 0; const k = Math.min(1, a * h / d); S.vx += dx * k; S.vz += dz * k; if (!S.yerde) { const a = S.vx - S.kx, b = S.vz - S.kz, m = Math.hypot(a, b); if (m > MOTOR.havaSap) { S.vx = S.kx + a / m * MOTOR.havaSap; S.vz = S.kz + b / m * MOTOR.havaSap; } } }
    if (G.zipla && S.yerde && !S.dik) { S.vy = G.zipla === true ? MOTOR.zipla : G.zipla; S.yerde = false; G.zipla = 0; S.kalkti = true; if (G.it) { S.vx = G.it.x; S.vz = G.it.z; G.it = null; } S.kx = S.vx; S.kz = S.vz; }
    if (S.dik) { const n = N; S.vx += n.x * MOTOR.kay * h; S.vz += n.z * MOTOR.kay * h; const v = Math.hypot(S.vx, S.vz); if (v > 7) { S.vx *= 7 / v; S.vz *= 7 / v; } }
    once.x = p.x; once.y = p.y; once.z = p.z;
    // yatay yol: iki uç hızın ortalaması (kare hızından bağımsız). Yokuşta yüzey boyunca gidilir; yukarı da aşağı da yatay hız eğimin kosinüsüyle kısalır
    let mx = (v0x + S.vx) / 2 * h, mz = (v0z + S.vz) / 2 * h; const m = Math.hypot(mx, mz);
    if (m > 0 && S.yerde && !N.basamak) { const g = -(N.x * mx + N.z * mz) / m / N.y, c = 1 / Math.hypot(1, g); mx *= c; mz *= c; }
    const parca = Math.min(6, Math.max(1, Math.ceil(m / (r * .5))));
    for (let i = 0; i < parca; i++) {
      const x0 = p.x, z0 = p.z; p.x += mx / parca; p.z += mz / parca;
      // dik yamaca tırmanılmaz: yokuş yukarı bileşen silinir, yamaç boyunca kayarak gidilir
      if (S.yerde && m > 0) { const y1 = D.zemin(p.x, p.z, p.y), cik = y1 - p.y, dl = Math.hypot(p.x - x0, p.z - z0); if (dl > 1e-5 && cik > dl * 1.19 && cik < .12) { const n = normal(p, y1); if (!n.basamak && n.y < KOS_EGIM) { const l = Math.hypot(n.x, n.z) || 1, ux = n.x / l, uz = n.z / l, q = (p.x - x0) * ux + (p.z - z0) * uz; if (q < 0) { p.x -= ux * q; p.z -= uz * q; const w = S.vx * ux + S.vz * uz; if (w < 0) { S.vx -= ux * w; S.vz -= uz * w; } } } } }
      const hx = p.x, hz = p.z; D.it(p, r, p.y);
      // engel basamak mı: bir basamak yukarıdan bakınca yol açıksa ve gidilen yönde basılacak yüzey varsa geçilir (kaldırım, dar ve kutudan merdiven)
      const it = Math.hypot(p.x - hx, p.z - hz); if (S.yerde && m > 0 && it > 1e-4) { const ux = mx / m, uz = mz / m; let c = 0; for (let j = 1; j <= 2; j++) { const q = D.zemin(hx + ux * r * j * .55, hz + uz * r * j * .55, p.y) - p.y; if (q > c && q <= MOTOR.basamak) c = q; }
        // iten şeyin üstü, aradaki basamaktan bir basamaktan fazla yüksekse (fıçı, sandık, alçak duvar) basamak değildir: içinden geçilmez
        if (c > .02) { const k = (r + .02) / it, t = D.zemin(p.x + (hx - p.x) * k, p.z + (hz - p.z) * k, p.y + .3) - p.y; if (t <= c + MOTOR.basamak) { D0.x = hx; D0.y = p.y; D0.z = hz; D.it(D0, r, p.y + MOTOR.basamak); D.siper?.(D0, r, p.y); /* siper ve tünel duvarı basamak değildir: yukarıdan bakınca yok sayılmaz */ if (Math.hypot(D0.x - hx, D0.z - hz) < it - 1e-4) { p.x = D0.x; p.z = D0.z; } } } }
      // dik toprak (uçurum, krater yarı): bir adımda basamaktan çok yükseliyorsa duvardır, içine girilip tepesine ışınlanılmaz; kenarı boyunca kayılır
      if (m > 0) { const ust = (x, z) => D.zemin(x, z, p.y) - p.y > MOTOR.basamak; if (ust(p.x, p.z) && !ust(x0, z0)) { if (!ust(p.x, z0)) p.z = z0; else if (!ust(x0, p.z)) p.x = x0; else { p.x = x0; p.z = z0; } } }
      // itilme yönündeki hız silinir: duvara sürtünerek gidilir, duvarda hız birikmez
      const ix = p.x - hx, iz = p.z - hz, il = Math.hypot(ix, iz); if (il > 1e-6) { const ux = ix / il, uz = iz / il, w = S.vx * ux + S.vz * uz; if (w < 0) { S.vx -= ux * w; S.vz -= uz * w; } if (!S.yerde) { const q = S.kx * ux + S.kz * uz; if (q < 0) { S.kx -= ux * q; S.kz -= uz * q; } } }
    }
    // düşey
    const g0 = yer(p, r);
    if (!S.yerde) {
      const vy0 = S.vy; S.vy = Math.max(-MOTOR.enDusus, S.vy - MOTOR.g * h); p.y += (vy0 + S.vy) / 2 * h;
      if (S.vy > 0 && D.tavan) { const t = D.tavan(p.x, p.z, p.y); if (p.y > t) { p.y = Math.max(g0, t); S.vy = 0; } }
      const g1 = Math.max(g0, yer(p, r)); if (S.vy <= 0 && p.y <= g1) { S.inis = Math.max(S.inis, -S.vy); { const b = g1 - p.y + S.vy * h; if (b > .03) S.gorY -= b; } /* basamak payıyla üste çıktı: görüntü ve kamera sıçramaz */ p.y = g1; S.vy = 0; S.yerde = true; }
      else if (S.vy > 0 && p.y < g1) { const b = g1 - p.y, v = S.vy * S.vy - 2 * MOTOR.g * b; S.gorY -= b; p.y = g1; if (v > 0) S.vy = Math.sqrt(v); else { S.vy = 0; S.yerde = true; } } // yokuş yukarı zıplayan toprağa gömülmez; çıkabileceği yükseklik artmaz
    } else if (p.y - g0 > MOTOR.basamak) { S.yerde = false; S.vy = 0; S.kx = S.vx; S.kz = S.vz; } // kenardan çıktı
    else { S.gorY += p.y - g0; p.y = g0; }                               // basamak ve yamaç: yere yapışık
    S.dik = false; S.egim = 0;
    if (S.yerde) { if (p.x !== nx || p.y !== ny || p.z !== nz) { normal(p, p.y); nx = p.x; ny = p.y; nz = p.z; } S.egim = N.basamak ? 0 : Math.acos(Math.min(1, N.y)); if (!N.basamak && N.y < KOS_EGIM) S.dik = true; } else { nx = NaN; N.x = N.z = 0; N.y = 1; N.basamak = false; }
    D.son?.(p, once, h);
    if (S.yerde) S.yol += Math.hypot(p.x - once.x, p.z - once.z);
  }

  // bakis: gövdenin döneceği yön (radyan, 0 = +z). Dönüş: aynı nesne
  S.kare = (p, G, dt, r, bakis) => {
    dt = Math.min(MOTOR.enDt, Math.max(0, dt)); S.kalkti = false; S.inis = 0; if (!(dt > 0)) return S;
    const n = Math.max(1, Math.ceil(dt / MOTOR.adim - 1e-6)), h = dt / n; for (let i = 0; i < n; i++) adim(p, G, r, h); G.zipla = 0;
    S.hiz = Math.hypot(S.vx, S.vz); if (S.hiz < .02 && !(G.hiz > 0 && (G.x || G.z))) S.vx = S.vz = S.hiz = 0;
    if (S.bak === null) S.bak = bakis; { const f = sar(bakis - S.bak), a = Math.abs(f), k = Math.min(a, a * (1 - Math.exp(-dt * MOTOR.don)), (S.yerde || S.hizliDon ? MOTOR.enDon : MOTOR.havaDon) * dt); S.bak = sar(S.bak + Math.sign(f) * (a < .002 ? a : k)); }
    // sekiz yön (0 ileri, saat yönünde): sınırda gidip gelmesin diye 4° pay
    if (S.hiz < .15) S.yon8 = -1; else { const a = sar(S.bak - Math.atan2(S.vx, S.vz)); if (S.yon8 < 0 || Math.abs(sar(a - S.yon8 * Math.PI / 4)) > Math.PI / 8 + .07) S.yon8 = (Math.round(a * 4 / Math.PI) + 8) % 8; }
    S.gorY = Math.abs(S.gorY) > .6 ? 0 : S.gorY * Math.exp(-dt * MOTOR.gor); return S;
  };
  // sunucu düzeltmesi, ışınlanma ve doğuş: konum dışarıdan yazılınca eski hız taşınmaz
  S.tasindi = p => { S.sifirla(); p.y = Math.max(p.y, D.zemin(p.x, p.z, p.y)); };
  return S;
}
/*
three-player-controller — MIT License
Copyright (c) 2026 屈航
Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:
The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.
THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
THE SOFTWARE.
*/
