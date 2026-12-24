// Yakındaki eşyalar: mini haritanın solunda "Yakında" listesi. İşe yarayanlar sarı, ötekiler açık renk karttır; dokununca (PC'de F: ilk satır) alınır.
// ✕ listeyi, yeni bir eşyaya yaklaşana kadar gizler. Alınan her şey üstte kısa süre "… aldın" diye yazar.
export function yerdeKur(C) { // C: $, ad(k), gorsel(k), renk(k), alt(k), oner(l), al(l), dokunmatik
  const kok = C.$('pick'), ust = C.$('aldin'), alinan = []; let son = '', L = [], kap = null, sonU = '';
  const satir = l => { const k = l.kind, m = k.startsWith('m_'), [ad] = C.ad(k).split(' · '), g = C.gorsel(k), a = C.alt(k), n = m ? l.n || 1 : 0; return `<button class="yrS${l._o ? ' on' : ''}" data-y="${l.id}" style="--yr:${C.renk(k)}">${g ? `<img src="${g}" alt="" draggable="false">` : '<img alt="">'}<span><b>${ad}</b>${a ? `<small>${a}</small>` : ''}</span>${n ? `<em>${n}</em>` : ''}</button>`; };
  // Satırlar kimliğiyle saklanır: liste değişince yalnız eklenen, çıkan ya da sayısı/rengi değişen satıra dokunulur (yürürken bütün liste ve resimler yeniden kurulup küçük donma yapıyordu).
  const SAT = new Map(), kalip = document.createElement('template'); let liste = null;
  const imzaS = l => l.kind + '|' + (l.n || 1) + '|' + C.renk(l.kind) + '|' + (C.alt(l.kind) || '');
  function diz() { if (!liste || liste.parentNode !== kok) { kok.innerHTML = `<div class="yrB"><u>Yakında:${C.dokunmatik ? '' : ' <i>F ile al</i>'}</u><button class="yrX" aria-label="Kapat">✕</button></div><div class="yrL"></div>`; liste = kok.querySelector('.yrL'); SAT.clear(); }
    const kal = new Set(L.map(l => l.id)); for (const [id, s] of SAT) if (!kal.has(id)) { s.el.remove(); SAT.delete(id); }
    let on = liste.firstChild; for (const l of L) { let s = SAT.get(l.id); const im = imzaS(l); if (!s || s.im !== im) { kalip.innerHTML = satir(l); const el = kalip.content.firstChild; if (s) { if (on === s.el) on = el; s.el.replaceWith(el); } SAT.set(l.id, s = { el, im, o: l._o }); } else if (s.o !== l._o) { s.o = l._o; s.el.classList.toggle('on', !!l._o); }
      if (on === s.el) on = on.nextSibling; else liste.insertBefore(s.el, on); } }
  function yaz() { const n = performance.now(); while (alinan.length && alinan[0].t < n) alinan.shift(); const k = alinan.map(a => a.no).join(); if (k === sonU) return; sonU = k; ust.innerHTML = alinan.map(a => `<i><b>${a.ad}</b>${a.n > 1 ? ' ×' + a.n : ''} aldın</i>`).join(''); }
  const sakla = () => { if (son !== '') { son = ''; kok.style.display = 'none'; kok.textContent = ''; liste = null; SAT.clear(); } };
  function guncelle(Y) { yaz(); if (!Y.length) { L = []; kap = null; return sakla(); } if (kap) { if (Y.every(l => kap.has(l.id))) { L = []; return sakla(); } kap = null; }
    for (const l of Y) l._o = C.oner(l) ? 1 : 0; Y.sort((a, b) => a._d - b._d); /* oyunda ilk satır en yakındaki eşya sayılır */ L = Y.slice(0, 12).sort((a, b) => b._o - a._o || a._d - b._d); if (Y.length > 1 && son && L.length === (son.match(/;/g) || []).length) { /* sıra titremesin: küme aynıysa eski sıra korunur */ const e = son.split(';').map(s => s.split(':')[0]), y = new Set(e); if (L.every(l => y.has(String(l.id)))) L.sort((a, b) => b._o - a._o || e.indexOf(String(a.id)) - e.indexOf(String(b.id))); }
    const k = L.map(l => l.id + ':' + (l.n || 1) + ':' + l._o + ';').join(''); if (k === son) return; const kay = kok.querySelector('.yrL')?.scrollTop || 0; son = k; diz(); if (kok.style.display !== 'flex') kok.style.display = 'flex'; if (kay && liste.scrollTop !== kay) liste.scrollTop = kay; }
  let no = 0; const alindi = l => { const ad = C.ad(l.kind).split(' · ')[0], n = l.kind.startsWith('m_') ? l.n || 1 : 1, s = alinan.at(-1); if (s && s.ad === ad && s.t - performance.now() > 1200) { s.n += n; s.no = ++no; s.t = performance.now() + 1600; } else alinan.push({ ad, n, no: ++no, t: performance.now() + 1600 }); if (alinan.length > 2) alinan.shift(); yaz(); };
  const al = b => { const l = L.find(q => String(q.id) === b.dataset.y); if (l) C.al(l); }; let tut = null;
  // liste kaymıyorsa basar basmaz alınır; uzun listede parmak kaydırabilsin diye bırakınca alınır
  kok.addEventListener('pointerdown', e => { const x = e.target.closest('.yrX'), b = e.target.closest('[data-y]'); if (!x && !b) return; e.preventDefault(); e.stopPropagation(); if (x) { kap = new Set(L.map(l => l.id)); for (const l of L) kap.add(l.id); L = []; return sakla(); } const li = kok.querySelector('.yrL'); if (e.pointerType === 'mouse' || li.scrollHeight <= li.clientHeight + 2) return al(b); tut = { id: e.pointerId, y: e.clientY, x: e.clientX, s: li.scrollTop, li, b, git: 0 }; });
  const oy = C.nokta || (e => ({ x: e.clientX, y: e.clientY })); let y0 = 0; kok.addEventListener('pointerdown', e => { if (tut) y0 = oy(e).y; });
  addEventListener('pointermove', e => { if (!tut || e.pointerId !== tut.id) return; const d = oy(e).y - y0; if (Math.abs(d) > 8) tut.git = 1; if (tut.git) tut.li.scrollTop = tut.s - d; });
  for (const o of ['pointerup', 'pointercancel']) addEventListener(o, e => { if (!tut || e.pointerId !== tut.id) return; const t = tut; tut = null; if (o === 'pointerup' && !t.git) al(t.b); });
  kok.addEventListener('click', e => { e.preventDefault(); e.stopPropagation(); });
  return { guncelle, alindi, liste: () => L, gizle() { kap = null; L = []; alinan.length = 0; yaz(); sakla(); } };
}
