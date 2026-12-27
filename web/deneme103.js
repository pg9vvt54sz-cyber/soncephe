// SON CEPHE – (103) GEÇİCİ deneme girdisi: yeni hareket motorunu telefonda denemek için sekiz yön tuşu. Yalnız deneme sürümünde (window.SC_DENEME) görünür, canlı oyunda
// hiç kurulmaz. Joystick değildir; ikinci aşamada yeni joystick gelince bu dosya silinir.
const Y = [[-1, 1, '↖'], [0, 1, '↑'], [1, 1, '↗'], [-1, 0, '←'], null, [1, 0, '→'], [-1, -1, '↙'], [0, -1, '↓'], [1, -1, '↘']];
export function deneme103Kur(hud) {
  const D = { x: 0, y: 0, hizli: false, goster() {} }; if (!window.SC_DENEME || !hud) return D;
  const s = document.createElement('style'); s.textContent = '#dn103{position:absolute;left:calc(env(safe-area-inset-left) + 18px);bottom:26px;display:none;grid-template-columns:repeat(3,54px);gap:5px;z-index:6;touch-action:none;pointer-events:auto}#dn103.on{display:grid}#dn103 b{height:54px;display:grid;place-items:center;font:600 22px system-ui;color:#fff;background:#0b0f14a0;border:1px solid #ffffff50;border-radius:9px;user-select:none;-webkit-user-select:none}#dn103 b.on{background:#d99a2bcc}#dn103 b.h{font-size:12px}'; document.head.append(s);
  const k = document.createElement('div'); k.id = 'dn103'; k.setAttribute('aria-label', 'Geçici deneme yön tuşları'); const B = Y.map(q => { const b = document.createElement('b'); b.textContent = q ? q[2] : 'HIZLI'; if (!q) b.className = 'h'; k.append(b); return b; }); hud.append(k); let id = null;
  const bas = t => { const e = document.elementFromPoint(t.clientX, t.clientY), i = B.indexOf(e); if (i < 0) return; B.forEach((b, j) => Y[j] && b.classList.toggle('on', j === i)); D.x = Y[i] ? Y[i][0] : 0; D.y = Y[i] ? Y[i][1] : 0; }, birak = () => { id = null; D.x = D.y = 0; B.forEach((b, j) => Y[j] && b.classList.remove('on')); };
  k.addEventListener('touchstart', e => { for (const t of e.changedTouches) { if (t.target === B[4]) { D.hizli = !D.hizli; B[4].classList.toggle('on', D.hizli); } else if (id === null) { id = t.identifier; bas(t); } } e.preventDefault(); e.stopPropagation(); }, { passive: false });
  k.addEventListener('touchmove', e => { for (const t of e.changedTouches) if (t.identifier === id) bas(t); e.preventDefault(); e.stopPropagation(); }, { passive: false });
  for (const n of ['touchend', 'touchcancel']) k.addEventListener(n, e => { for (const t of e.changedTouches) if (t.identifier === id) birak(); });
  let v = false; D.goster = a => { if (a === v) return; v = a; k.classList.toggle('on', a); if (!a) birak(); }; return D;
}
