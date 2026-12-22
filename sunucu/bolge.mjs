// SON CEPHE – daralan güvenli bölge (Yeşil Vadi, 15 dk). Oyun ile maç sunucusu aynı dosyayı kullanır:
// bütün daireler maçın tohumundan ve maç saatinden (uçağa binildiğinden beri geçen saniye) çıkar, ayrıca mesaj gerekmez.
import { tohumla } from './ganimet.mjs';
// [daralma başlangıcı, daralma süresi, yeni yarıçap, dışarıda saniyede can]
export const ASAMA = [[150, 90, 300, 0.6], [330, 70, 190, 1], [470, 60, 115, 2], [590, 50, 65, 3.5], [690, 45, 32, 6], [775, 40, 14, 9], [850, 50, 0.1, 12]], SURE = 900;
export function bolgeKur(tohum, X, Z) {
  const R = tohumla((tohum >>> 0) ^ 0x5bd1e995), C = [{ x: 0, z: 0, r: Math.hypot(X, Z) + 12 }], sin = (v, e) => Math.max(-e, Math.min(e, v));
  ASAMA.forEach(([, , r], i) => { const o = C[i], a = R() * 6.283185, k = Math.sqrt(R()); if (!i) return void C.push({ x: Math.cos(a) * k * X * 0.4, z: Math.sin(a) * k * Z * 0.4, r }); const d = (o.r - r) * 0.85 * k; C.push({ x: sin(o.x + Math.cos(a) * d, X - 95), z: sin(o.z + Math.sin(a) * d, Z - 95), r }); });
  // o andaki daire + sıradaki daire. kalan: bekliyorsa daralmaya, daralıyorsa daralmanın bitmesine kalan saniye
  function an(t, o = {}) { let i = 0; while (i < ASAMA.length && t >= ASAMA[i][0] + ASAMA[i][1]) i++; const s = C[i], y = C[Math.min(i + 1, C.length - 1)], A = ASAMA[i], k = A ? Math.max(0, Math.min(1, (t - A[0]) / A[1])) : 1; o.i = i; o.dar = !!A && t >= A[0]; o.x = s.x + (y.x - s.x) * k; o.z = s.z + (y.z - s.z) * k; o.r = s.r + (y.r - s.r) * k; o.hx = y.x; o.hz = y.z; o.hr = y.r; o.kalan = A ? Math.max(0, o.dar ? A[0] + A[1] - t : A[0] - t) : 0; o.hasar = i > 0 || o.dar ? ASAMA[Math.min(i, ASAMA.length - 1)][3] : 0; o.var_ = t >= 60; return o; }
  return { an, C };
}
