// SON CEPHE – büyük harita: ekranın ortasında kare pencere; açılınca bütün bölge içine sığar (uzun kenar yatay). İki parmak, tekerlek ya da + / − ile yakınlaşır;
// sürükleme yoktur. Dokununca takım numarasının renginde işaret konur, kendi işaretine dokununca ya da düğmeyle kaldırılır.
export const ACI = -Math.PI / 2; // uzun haritada kuzey solda, doğu yukarıda; kare haritada kuzey yukarıda (don)
export function haritaKur(C) {
  const { $, nok, kutu } = C, // sınırlar haritaya göre değişir: C.HALF, C.HALFZ
     kok = $('fullmap'), cv = $('fm'), EN = 6; let zoom = 1, cx = 0, cz = 0, W = 1, H = 1, D = 1, acik = false;
  const don = () => C.HALFZ > C.HALF * 1.1, s0 = () => don() ? Math.min(W / (2 * C.HALFZ), H / (2 * C.HALF)) : Math.min(W / (2 * C.HALF), H / (2 * C.HALFZ)), ol = () => s0() * zoom;
  const olc = () => { D = Math.min(2, devicePixelRatio || 1); W = Math.max(1, cv.offsetWidth); H = Math.max(1, cv.offsetHeight); const w = Math.round(W * D), h = Math.round(H * D); if (cv.width !== w || cv.height !== h) { cv.width = w; cv.height = h; } };
  const sinirla = () => { const s = ol(), y = don(), gz = Math.max(0, C.HALFZ - (y ? W : H) / 2 / s), gx = Math.max(0, C.HALF - (y ? H : W) / 2 / s); cz = Math.min(gz, Math.max(-gz, cz)); cx = Math.min(gx, Math.max(-gx, cx)); };
  const dunya = (X, Y) => don() ? { x: cx - (Y - H / 2) / ol(), z: cz + (X - W / 2) / ol() } : { x: cx + (X - W / 2) / ol(), z: cz + (Y - H / 2) / ol() }, ekran = (x, z) => don() ? { X: W / 2 + (z - cz) * ol(), Y: H / 2 - (x - cx) * ol() } : { X: W / 2 + (x - cx) * ol(), Y: H / 2 + (z - cz) * ol() };
  // (X, Y) ekran noktasındaki yer sabit kalarak yakınlaşır
  function yakin(z, X, Y, d = dunya(X, Y)) { zoom = Math.min(EN, Math.max(1, z)); const e = dunya(X, Y); cz += d.z - e.z; cx += d.x - e.x; sinirla(); ciz(); }
  function ciz() { if (!acik) return; olc(); sinirla(); const g = cv.getContext('2d'), s = ol() * D; g.setTransform(1, 0, 0, 1, 0, 0); g.fillStyle = '#232a22'; g.fillRect(0, 0, cv.width, cv.height); izgara(g, s); g.save(); g.translate(cv.width / 2, cv.height / 2); const aci = don() ? ACI : 0; g.rotate(aci);
    const tx = x => (x - cx) * s, tz = z => (z - cz) * s; g.imageSmoothingEnabled = true; g.drawImage(C.taban(), tx(-C.HALF), tz(-C.HALFZ), 2 * C.HALF * s, 2 * C.HALFZ * s); C.icerik(g, tx, tz, aci, D, Math.max(8, Math.min(16, 13 * s0() * zoom)) * D); g.restore(); kaldirUi(); }
  // 100 m'lik ince, 500 m'lik kalın ızgara: harita dışında kalan boşluk da harita gibi görünür
  function izgara(g, s) { const y0 = don(), X0 = cv.width / 2 - (y0 ? cz : cx) * s, Y0 = cv.height / 2 + (y0 ? cx : -cz) * s; for (const [m, r] of [[100, 'rgba(255,255,255,.05)'], [500, 'rgba(255,255,255,.12)']]) { if (m * s < 14) continue; g.strokeStyle = r; g.lineWidth = 1; g.beginPath(); for (let x = X0 % (m * s); x < cv.width; x += m * s) { g.moveTo(x, 0); g.lineTo(x, cv.height); } for (let y = Y0 % (m * s); y < cv.height; y += m * s) { g.moveTo(0, y); g.lineTo(cv.width, y); } g.stroke(); } }
  function kaldirUi() { $('fmSil').style.display = C.NET.mk ? '' : 'none'; }
  function isaretle(X, Y) { const d = dunya(X, Y); if (Math.abs(d.x) > C.HALF || Math.abs(d.z) > C.HALFZ) return; if (C.NET.mk) { const e = ekran(C.NET.mk[0], C.NET.mk[1]); if (Math.hypot(e.X - X, e.Y - 10 - Y) < 22) return kaldir(); } C.NET.mk = [Math.round(d.x), Math.round(d.z)]; C.degisti?.(); ciz(); }
  function kaldir() { C.NET.mk = null; C.degisti?.(); ciz(); }
  // pencere haritanın biçimindedir: kare harita kare, uzun harita yatay dikdörtgen; kenarda boş yer kalmaz
  function boyla() { kok.style.removeProperty('--hw'); kok.style.removeProperty('--hh'); if (!don()) return; const cs = getComputedStyle(kok), cen = k => parseFloat(cs.getPropertyValue(k)) || 0, w0 = kok.clientWidth - 2 * Math.max(75, 64 + Math.max(cen('--sal'), cen('--sar'))) /* kapat ve +/− düğmeleri çentiğin altında kalmasın */, h0 = cv.offsetHeight, o = C.HALFZ / C.HALF, w = Math.min(w0, h0 * o); kok.style.setProperty('--hw', w + 'px'); kok.style.setProperty('--hh', w / o + 'px'); }
  addEventListener('resize', () => { if (acik) setTimeout(() => { boyla(); ciz(); }, 80); });
  function ac(v = !acik) { acik = v; kok.classList.toggle('on', v); if (v) boyla(); if (v) { zoom = 1; cx = cz = 0; P.clear(); kis = bas = null; ciz(); } }
  const dugme = k => { const p = C.player().pos, z = zoom * k; yakin(z, W / 2, H / 2, zoom <= 1.01 && Math.abs(p.z) < C.HALFZ ? { x: p.x, z: p.z } : undefined); };
  // ---- dokunma
  const P = new Map(); let bas = null, kis = null; const yer = e => { const t = nok(e), r = kutu(cv); return { X: t.x - r.left, Y: t.y - r.top }; };
  cv.addEventListener('pointerdown', e => { e.preventDefault(); P.set(e.pointerId, yer(e)); try { cv.setPointerCapture(e.pointerId); } catch {} if (P.size === 1) bas = { ...yer(e) }; else if (P.size === 2) { bas = null; const [a, b] = [...P.values()], X = (a.X + b.X) / 2, Y = (a.Y + b.Y) / 2; kis = { u: Math.max(20, Math.hypot(a.X - b.X, a.Y - b.Y)), z: zoom, X, Y, d: dunya(X, Y) }; } });
  cv.addEventListener('pointermove', e => { if (!P.has(e.pointerId)) return; const y = yer(e); P.set(e.pointerId, y); if (kis && P.size >= 2) { const [a, b] = [...P.values()]; yakin(kis.z * Math.hypot(a.X - b.X, a.Y - b.Y) / kis.u, kis.X, kis.Y, kis.d); } else if (bas && Math.hypot(y.X - bas.X, y.Y - bas.Y) > 12) bas = null; });
  const birak = e => { const v = P.delete(e.pointerId); if (P.size < 2) kis = null; if (v && bas && e.type === 'pointerup' && !P.size) { const y = yer(e); isaretle(y.X, y.Y); } if (!P.size) bas = null; }; cv.addEventListener('pointerup', birak); cv.addEventListener('pointercancel', birak);
  cv.addEventListener('wheel', e => { e.preventDefault(); const y = yer(e); yakin(zoom * Math.exp(-e.deltaY * .0016), y.X, y.Y); }, { passive: false });
  $('fmKapat').addEventListener('click', e => { e.stopPropagation(); ac(false); }); // 'click': parmak kalkınca alttaki mini haritaya basılmış sayılmasın
  for (const [id, f] of [['fmArti', () => dugme(1.6)], ['fmEksi', () => dugme(1 / 1.6)], ['fmSil', kaldir]]) $(id).addEventListener('pointerdown', e => { e.preventDefault(); e.stopPropagation(); f(); });
  return { ac, ciz, kaldir, isaretle, dunya, ekran, yakin, get acik() { return acik; }, get zoom() { return zoom; }, get gorunen() { const a = dunya(0, 0), b = dunya(W, H); return { x: [b.x, a.x], z: [a.z, b.z] }; } };
}
