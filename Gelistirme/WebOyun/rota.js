// SON CEPHE – uçağın geçeceği yol: mini haritada ve büyük haritada kalın beyaz çizgi, yön okları ve uçağın o anki yeri.
// Çizgi bekleme alanında, uçakta ve havada görünür; indikten 40 sn sonra kalkar.
export function rotaKur(C) { // C: GIRIS, player(), X, Z (yarı boylar), arena()
  let yerT = 0; const G = C.GIRIS;
  const acik = () => { const p = C.player(); if (!p || C.arena() || !G.r) return false; if (G.faz !== 'savas' || p.state === 'air' || p.state === 'ucak') { yerT = performance.now(); return true; } return performance.now() - yerT < 40000; };
  return { acik,
    // mini haritanın yarı genişliği (m); 0: haritanın tamamı. Havadayken yükseldikçe daha geniş alan görünür.
    menzil() { const p = C.player(); if (G.faz === 'bekle' || p.state === 'ucak') return 0; return p.state === 'air' ? Math.min(460, 95 + Math.max(0, p.pos.y) * 1.1) : 85; },
    harita(g, tx, tz, b, mm) { if (!acik()) return; const [x, z, y, L] = G.r, sx = Math.sin(y), sz = Math.cos(y), k = mm ? 1 : b * .7, X = d => tx(x + sx * d), Z = d => tz(z + sz * d), a = Math.atan2(Z(L) - Z(0), X(L) - X(0)), U = Math.hypot(X(L) - X(0), Z(L) - Z(0));
      g.save(); g.lineCap = 'round'; g.lineJoin = 'round'; const cizgi = () => { g.beginPath(); g.moveTo(X(0), Z(0)); g.lineTo(X(L), Z(L)); g.stroke(); };
      g.strokeStyle = 'rgba(8,12,16,.8)'; g.lineWidth = 9 * k; cizgi(); g.strokeStyle = '#fff'; g.lineWidth = 5 * k; cizgi();
      const ok = (px, pz, r) => { g.save(); g.translate(px, pz); g.rotate(a); g.beginPath(); g.moveTo(r, 0); g.lineTo(-r * .8, -r * .9); g.lineTo(-r * .35, 0); g.lineTo(-r * .8, r * .9); g.closePath(); g.lineWidth = 3 * k; g.strokeStyle = 'rgba(8,12,16,.85)'; g.stroke(); g.fillStyle = '#fff'; g.fill(); g.restore(); };
      const n = Math.max(2, Math.min(9, Math.round(U / (90 * k)))); for (let i = 1; i <= n; i++) ok(X(L * i / (n + .35)), Z(L * i / (n + .35)), 10 * k);
      g.fillStyle = '#fff'; g.beginPath(); g.arc(X(0), Z(0), 7 * k, 0, 7); g.fill(); g.lineWidth = 2 * k; g.strokeStyle = '#10151a'; g.stroke(); // başlangıç ucu
      if (G.faz === 'ucak' && G.uc) { const P = G.uc.position; g.translate(tx(P.x), tz(P.z)); g.rotate(a + Math.PI / 2); const q = 1.5 * k; g.scale(q, q); g.beginPath(); g.moveTo(0, -13); g.quadraticCurveTo(2.4, -10, 2.4, -4); g.lineTo(14, 3); g.lineTo(14, 6); g.lineTo(2.4, 3); g.lineTo(1.8, 9); g.lineTo(6, 12); g.lineTo(6, 14); g.lineTo(0, 12.6); g.lineTo(-6, 14); g.lineTo(-6, 12); g.lineTo(-1.8, 9); g.lineTo(-2.4, 3); g.lineTo(-14, 6); g.lineTo(-14, 3); g.lineTo(-2.4, -4); g.quadraticCurveTo(-2.4, -10, 0, -13); g.closePath(); g.lineWidth = 3; g.strokeStyle = '#10151a'; g.stroke(); g.fillStyle = '#ffd36b'; g.fill(); }
      g.restore(); } }; }
