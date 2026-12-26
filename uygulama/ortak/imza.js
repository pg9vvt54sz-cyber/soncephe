// SON CEPHE – güncelleme listesinin imzası (ECDSA P-256 + SHA-256). Liste sunucudaki özel anahtarla imzalanır (sunucu/imza.js); uygulamada yalnız açık anahtar durur.
// Doğrulama burada, tarayıcının şifreleme arayüzüne bağlı olmadan yapılır: eski WebView'de de aynı çalışır. Gizli bilgi işlemez, yalnız imza doğrular.
const P = 2n ** 256n - 2n ** 224n + 2n ** 192n + 2n ** 96n - 1n, N = 0xffffffff00000000ffffffffffffffffbce6faada7179e84f3b9cac2fc632551n, B = 0x5ac635d8aa3a93e7b3ebbd55769886bc651d06b0cc53b0f63bce3c3e27d2604bn;
const G = [0x6b17d1f2e12c4247f8bce6e563a440f277037d812deb33a0f4a13945d898c296n, 0x4fe342e2fe1a7f9b8ee7eb4a7c0f9e162bce33576b315ececbb6406837bf51f5n, 1n];
const m = (a, n = P) => { const r = a % n; return r < 0n ? r + n : r; }, ters = (a, n) => { let [x, y, u, v] = [m(a, n), n, 1n, 0n]; while (x > 1n) { const q = y / x; [y, x, v, u] = [x, y - q * x, u, v - q * u]; } return m(u, n); };
// Jacobian koordinatlar: her adımda bölme gerekmez
const kat = ([x, y, z]) => { if (!y || !z) return [0n, 1n, 0n]; const d = m(z * z), g = m(y * y), b = m(x * g), a = m(3n * (x - d) * (x + d)), X = m(a * a - 8n * b); return [X, m(a * (4n * b - X) - 8n * g * g), m((y + z) ** 2n - g - d)]; };
const topla = (p, q) => { if (!p[2]) return q; if (!q[2]) return p; const a = m(p[2] * p[2]), b = m(q[2] * q[2]), u = m(p[0] * b), v = m(q[0] * a), s = m(p[1] * q[2] * b), t = m(q[1] * p[2] * a); if (u === v) return s === t ? kat(p) : [0n, 1n, 0n]; const h = v - u, r = t - s, h2 = m(h * h), h3 = m(h * h2), w = m(u * h2), X = m(r * r - h3 - 2n * w); return [X, m(r * (w - X) - s * h3), m(h * p[2] * q[2])]; };
const sayi = u => { let s = '0x0'; for (const b of u) s += b.toString(16).padStart(2, '0'); return BigInt(s); }, b64 = t => { const s = atob(String(t).replace(/-/g, '+').replace(/_/g, '/')), u = new Uint8Array(s.length); for (let i = 0; i < s.length; i++) u[i] = s.charCodeAt(i); return u; };

// anahtar: 65 baytlık açık anahtarın base64'ü · ozet: iletinin SHA-256 özeti (hex) · imza: r||s, 64 bayt, base64
export function imzaDogru(anahtar, ozet, imza) {
  let K, I; try { K = b64(anahtar); I = b64(imza); } catch { return false; } if (K.length !== 65 || K[0] !== 4 || I.length !== 64 || !/^[0-9a-f]{64}$/.test(ozet)) return false;
  const x = sayi(K.subarray(1, 33)), y = sayi(K.subarray(33)), r = sayi(I.subarray(0, 32)), s = sayi(I.subarray(32)); if (x >= P || y >= P || m(y * y - x * x * x + 3n * x - B)) return false; if (!r || r >= N || !s || s >= N) return false;
  const w = ters(s, N), a = m(BigInt('0x' + ozet) * w, N), b = m(r * w, N), Q = [x, y, 1n], GQ = topla(G, Q); let R = [0n, 1n, 0n];
  for (let i = 255n; i >= 0n; i--) { R = kat(R); const p = (a >> i) & 1n, q = (b >> i) & 1n; if (p || q) R = topla(R, p && q ? GQ : p ? G : Q); }
  if (!R[2]) return false; const z = ters(R[2], P); return m(m(R[0] * z * z), N) === r;
}
// İmzalanan yazı: sunucu adresleri, sürüm adı, kabuk, isteğe bağlı paketler ve her dosyanın yolu, boyutu, özeti. sunucu/imza.js ile harfi harfine aynı olmalı.
export function imzaYazisi(o) {
  const d = o.dosyalar, i = o.istege && typeof o.istege === 'object' ? o.istege : {};
  return ['SC-GUNCELLEME-1', String(o.ad || ''), String(o.kabuk), (Array.isArray(o.sunucular) ? o.sunucular : []).join(' '), ...Object.keys(i).sort().map(p => `+${p} ${i[p].join(' ')}`), ...Object.keys(d).sort().map(y => `${y} ${d[y][0]} ${d[y][1]}`)].join('\n') + '\n';
}
