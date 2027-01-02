// SON CEPHE – daralan güvenli bölge (Yeşil Vadi 15 dk, Yıkık Şehir 25 dk). Oyun ile maç sunucusu aynı dosyayı kullanır:
// bütün daireler maçın tohumundan ve maç saatinden (uçağa binildiğinden beri geçen saniye) çıkar, ayrıca mesaj gerekmez.
import { tohumla } from './ganimet.mjs';
// [daralma başlangıcı, daralma süresi, yeni yarıçap, dışarıda saniyede can]
export const ASAMA = [[150, 90, 300, 0.6], [330, 70, 190, 1], [470, 60, 115, 2], [590, 50, 65, 3.5], [690, 45, 32, 6], [775, 40, 14, 9], [850, 50, 0.1, 12]], SURE = 900;
// uzun harita (Yıkık Şehir, 1,8 km): aynı 7 aşama, yaklaşık 25 dk
export const ASAMA_UZUN = [[240, 150, 560, 0.5], [540, 120, 360, 0.8], [780, 100, 215, 1.5], [990, 80, 120, 3], [1170, 70, 60, 5], [1310, 60, 26, 8], [1430, 60, 0.1, 12]];
// 2×2 km (Yeşil Vadi, yaklaşık 16 dk) ve 8×8 km (Yıkık Şehir, 30 dk). İki haritada da ilk alan 7. dakikada haritada belirir ve daralmaya başlar (o ana kadar kimse yerini görmez)
export const ASAMA_ORTA = [[420, 130, 620, 0.5], [570, 70, 380, 1], [680, 60, 210, 2], [775, 50, 105, 3.5], [850, 45, 48, 6], [915, 35, 18, 9], [965, 40, 0.1, 12]];
export const ASAMA_DEV = [[420, 330, 2300, 0.3], [780, 150, 1250, 0.7], [1050, 110, 650, 1.2], [1280, 90, 330, 2.5], [1455, 70, 160, 4.5], [1585, 60, 70, 7], [1690, 50, 25, 10], [1765, 40, 0.1, 12]];
// Çanakkale (4×4 km, 100 kişi, ~33 dk): ilk alan 9:00'da rastgele bir yerde belirir, son alan 32:50'de kapanır (sürüm 55)
export const ASAMA_CANAKKALE = [[540, 260, 1050, 0.3], [880, 150, 620, 0.7], [1110, 110, 350, 1.2], [1290, 95, 190, 2.2], [1455, 85, 100, 3.5], [1605, 70, 50, 5.5], [1740, 60, 22, 8.5], [1890, 80, 0.1, 12]], // Karayel Adası (4×4 km, 100 kişi, 29 dk): ilk alan 7:00'de belirir
  ASAMA_ADA = [[420, 230, 1050, 0.3], [760, 150, 620, 0.7], [1000, 110, 350, 1.4], [1190, 90, 190, 2.6], [1350, 70, 95, 4.5], [1480, 60, 42, 7], [1595, 50, 16, 10], [1690, 50, 0.1, 12]], TAKVIM = { canakkale: ASAMA_CANAKKALE, ada: ASAMA_ADA };
// son alanın yeri belli olan harita: { harita: [x, z] } ya da [[x, z, r]…]: her maç listeden biri, tohuma göre eşit olasılıkla seçilir.
// Çanakkale 1915: alan her maç başka bölgede biter (şehir, kaleler ve köşeler de sıraya girer; yoksa bitişlerin beşte dördü boş kıra düşüyordu)
export const BITIS = { canakkale: [[400, -235, 150], [-560, 310, 190], [-500, -310, 190], [620, -30, 120], [-60, 40, 110], [640, 500, 120], [90, -560, 210], [1150, -1275, 190], [1400, -1232, 90], [1745, -330, 110], [400, 1610, 140], [-1440, -230, 220], [-1280, 880, 130], [-480, 1240, 130], [-1150, -1270, 170]] };
// kara(x, z): verilirse dairelerin ortası hep karada kalır (deniz ve göl olan haritalar)
export function bolgeKur(tohum, X, Z, kara, takvim) { const ASAMA_ = typeof takvim === 'string' && TAKVIM[takvim] || (X > 2000 ? ASAMA_DEV : X > 700 ? ASAMA_ORTA : Z > X * 1.5 ? ASAMA_UZUN : ASAMA);
  const R = tohumla((tohum >>> 0) ^ 0x5bd1e995), C = [{ x: 0, z: 0, r: Math.hypot(X, Z) + 12 }], sin = (v, e) => Math.max(-e, Math.min(e, v)), ilk = (L, r) => Math.max(L * .4, L - r * .72); // ilk alan haritanın rastgele bir yerine düşer, büyük bölümü harita içinde kalır
  let S = typeof takvim === 'string' && BITIS[takvim] || null;
  if (S && Array.isArray(S[0])) { const q = S[Math.min(S.length - 1, Math.floor(R() * S.length))]; S = [q[0], q[1]]; for (let t = 0; t < 30; t++) { const a = R() * 6.283185, k = Math.sqrt(R()) * q[2] * .8, x = q[0] + Math.cos(a) * k, z = q[1] + Math.sin(a) * k; if (Math.abs(x) < X - 95 && Math.abs(z) < Z - 95 && (!kara || [0, 1, 2, 3, 4, 5, 6].every(i => i > 5 ? kara(x, z) : kara(x + Math.cos(i * 1.0472) * 45, z + Math.sin(i * 1.0472) * 45)) /* çevresi de kara olsun */)) { S = [x, z]; break; } } }
  if (S) ASAMA_.forEach(([, , r], i) => { const o = C[i], P = r * .7, D = i ? o.r - r : 0, ux = S[0] - o.x, uz = S[1] - o.z, L = Math.hypot(ux, uz) || 1; let n = null; if (r < 1) return void C.push({ x: S[0], z: S[1], r });
    for (let t = 0; t < 60 && !n; t++) { const a = R() * 6.283185, k = Math.sqrt(R()), q = i ? { x: o.x + Math.cos(a) * D * k, z: o.z + Math.sin(a) * D * k, r } : { x: S[0] + Math.cos(a) * P * k, z: S[1] + Math.sin(a) * P * k, r }; if (Math.hypot(q.x - S[0], q.z - S[1]) <= P && Math.abs(q.x) <= X - 95 && Math.abs(q.z) <= Z - 95 && (!kara || kara(q.x, q.z))) n = q; }
    const m = Math.min(L, D); C.push(n || { x: o.x + ux / L * m, z: o.z + uz / L * m, r }); });
  else ASAMA_.forEach(([, , r], i) => { const o = C[i]; let n; for (let t = 0; t < (kara ? 60 : 1); t++) { const a = R() * 6.283185, k = Math.sqrt(R()), d = (o.r - r) * 0.85 * k; n = !i ? { x: Math.cos(a) * k * ilk(X, r), z: Math.sin(a) * k * ilk(Z, r), r } : { x: sin(o.x + Math.cos(a) * d, X - 95), z: sin(o.z + Math.sin(a) * d, Z - 95), r }; if (!kara || kara(n.x, n.z)) break; } C.push(n); });
  // o andaki daire + sıradaki daire. kalan: bekliyorsa daralmaya, daralıyorsa daralmanın bitmesine kalan saniye
  function an(t, o = {}) { let i = 0; while (i < ASAMA_.length && t >= ASAMA_[i][0] + ASAMA_[i][1]) i++; const s = C[i], y = C[Math.min(i + 1, C.length - 1)], A = ASAMA_[i], k = A ? Math.max(0, Math.min(1, (t - A[0]) / A[1])) : 1; o.i = i; o.dar = !!A && t >= A[0]; o.x = s.x + (y.x - s.x) * k; o.z = s.z + (y.z - s.z) * k; o.r = s.r + (y.r - s.r) * k; o.hx = y.x; o.hz = y.z; o.hr = y.r; o.kalan = A ? Math.max(0, o.dar ? A[0] + A[1] - t : A[0] - t) : 0; o.hasar = i > 0 || o.dar ? ASAMA_[Math.min(i, ASAMA_.length - 1)][3] : 0; o.var_ = t >= ASAMA_[0][0]; o.bit = !A; return o; }
  return { an, C };
}
