// SON CEPHE – büyük harita: açılınca bütün şehir ekrana sığar (uzun kenar yatay). İki parmak, tekerlek ya da + / − ile yakınlaşır;
// sürükleme yoktur. Dokununca takım numarasının renginde işaret konur, kendi işaretine dokununca ya da düğmeyle kaldırılır.
export const ACI = -Math.PI / 2; // kuzey solda, doğu yukarıda
export function haritaKur(C) {
  const { $, nok, kutu, HALF, HALFZ } = C, kok = $('fullmap'), cv = $('fm'), EN = 6; let zoom = 1, cx = 0, cz = 0, W = 1, H = 1, D = 1, acik = false;
  const s0 = () => Math.min(W / (2 * HALFZ), H / (2 * HALF)), ol = () => s0() * zoom;
  const olc = () => { D = Math.min(2, devicePixelRatio || 1); W = Math.max(1, cv.offsetWidth); H = Math.max(1, cv.offsetHeight); const w = Math.round(W * D), h = Math.round(H * D); if (cv.width !== w || cv.height !== h) { cv.width = w; cv.height = h; } };
  const sinirla = () => { const s = ol(), gz = Math.max(0, HALFZ - W / 2 / s), gx = Math.max(0, HALF - H / 2 / s); cz = Math.min(gz, Math.max(-gz, cz)); cx = Math.min(gx, Math.max(-gx, cx)); };
  const dunya = (X, Y) => ({ x: cx - (Y - H / 2) / ol(), z: cz + (X - W / 2) / ol() }), ekran = (x, z) => ({ X: W / 2 + (z - cz) * ol(), Y: H / 2 - (x - cx) * ol() });
  // (X, Y) ekran noktasındaki yer sabit kalarak yakınlaşır
  function yakin(z, X, Y, d = dunya(X, Y)) { zoom = Math.min(EN, Math.max(1, z)); cz = d.z - (X - W / 2) / ol(); cx = d.x + (Y - H / 2) / ol(); sinirla(); ciz(); }
  function ciz() { if (!acik) return; olc(); sinirla(); const g = cv.getContext('2d'), s = ol() * D; g.setTransform(1, 0, 0, 1, 0, 0); g.fillStyle = '#20241f'; g.fillRect(0, 0, cv.width, cv.height); g.save(); g.translate(cv.width / 2, cv.height / 2); g.rotate(ACI);
    const tx = x => (x - cx) * s, tz = z => (z - cz) * s; g.imageSmoothingEnabled = true; g.drawImage(C.taban(), tx(-HALF), tz(-HALFZ), 2 * HALF * s, 2 * HALFZ * s); C.icerik(g, tx, tz, ACI, D, Math.max(10, Math.min(17, 15 * s0() * zoom)) * D); g.restore(); kaldirUi(); }
  function kaldirUi() { $('fmSil').style.display = C.NET.mk ? '' : 'none'; }
  function isaretle(X, Y) { const d = dunya(X, Y); if (Math.abs(d.x) > HALF || Math.abs(d.z) > HALFZ) return; if (C.NET.mk) { const e = ekran(C.NET.mk[0], C.NET.mk[1]); if (Math.hypot(e.X - X, e.Y - 10 - Y) < 22) return kaldir(); } C.NET.mk = [Math.round(d.x), Math.round(d.z)]; C.degisti?.(); ciz(); }
  function kaldir() { C.NET.mk = null; C.degisti?.(); ciz(); }
  function ac(v = !acik) { acik = v; kok.classList.toggle('on', v); if (v) { zoom = 1; cx = cz = 0; P.clear(); kis = bas = null; ciz(); } }
  const dugme = k => { const p = C.player().pos, z = zoom * k; yakin(z, W / 2, H / 2, zoom <= 1.01 && Math.abs(p.z) < HALFZ ? { x: p.x, z: p.z } : undefined); };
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
