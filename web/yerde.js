// Yerdeki eşyalar: yaklaşınca görseli ve adıyla listelenir, dokununca (PC'de F: ilk satır) alınır. Kendiliğinden alınanlar kısa süre "alındı" diye görünür.
export function yerdeKur(C) { // C: $, ad(k), gorsel(k), renk(k), al(l), tekrar(n), dokunmatik
  const kok = C.$('pick'), alinan = []; let son = '', L = [];
  const satir = (l, ek) => { const k = l.kind, m = k.startsWith('m_'), [ad, tur] = C.ad(k).split(' · '), g = C.gorsel(k); return `<button class="yrS${ek || ''}" ${ek ? '' : `data-y="${l.id}"`} style="--yr:${C.renk(k)}">${g ? `<img src="${g}" alt="" draggable="false">` : ''}<span><b>${ad}</b>${tur || m ? `<small>${m ? '× ' + (l.n || 1) : tur}</small>` : ''}</span>${ek ? '<em>ALINDI</em>' : ''}</button>`; };
  function guncelle(Y) { const n = performance.now(); while (alinan.length && alinan[0].t < n) alinan.shift(); L = Y.length > 1 ? Y.sort((a, b) => a._d - b._d).slice(0, 5) : Y.slice(); const k = L.map(l => l.id + ':' + (l.n || 1)).join() + '|' + alinan.map(a => a.no).join(); if (k === son) return; son = k;
    if (!L.length && !alinan.length) { kok.style.display = 'none'; kok.textContent = ''; return; } kok.innerHTML = (C.dokunmatik ? '' : L.length ? '<i class="yrF">F: al</i>' : '') + L.map(l => satir(l)).join('') + alinan.map(a => satir(a, ' al')).join(''); kok.style.display = 'flex'; }
  let no = 0; const alindi = l => { alinan.push({ kind: l.kind, n: l.n, no: ++no, t: performance.now() + 1500 }); if (alinan.length > 3) alinan.shift(); };
  const bas = e => { const b = e.target.closest('[data-y]'); if (!b) return; e.preventDefault(); e.stopPropagation(); const l = L.find(q => String(q.id) === b.dataset.y); if (l) C.al(l); };
  kok.addEventListener('pointerdown', bas); kok.addEventListener('click', e => { e.preventDefault(); e.stopPropagation(); });
  return { guncelle, alindi, gizle() { if (son !== '') { son = ''; L = []; alinan.length = 0; kok.style.display = 'none'; kok.textContent = ''; } } };
}
