// SON CEPHE – maç öncesi silah seçimi ekranı (Çanakkale). Sunucunun çektiği 6 silahtan ikisi seçilir; uçaktan onlarla atlanır (sunucu/silahsec52.js).
const TUFEK = ['M416', 'AKM', 'M16', 'AUG', 'Groza'], YAKIN = ['Uzi', 'UMP', 'R870'], UZAK = ['Kar98', 'M24', 'M249'];
const TUR = { Uzi: 'Hafif makineli', UMP: 'Hafif makineli', R870: 'Pompalı', M249: 'Makineli tüfek', Kar98: 'Keskin nişancı', M24: 'Keskin nişancı' };
const KIT = { med: 1, bandaj: 3, enerji: 1, nade: 2, sis: 1 }; // sunucudakiyle aynı
const kar = L => { for (let i = L.length - 1; i > 0; i--) { const j = Math.random() * (i + 1) | 0; [L[i], L[j]] = [L[j], L[i]]; } return L; };
const cek = () => { const t = kar([...TUFEK]), y = kar([...YAKIN]), u = kar([...UZAK]), L = [t[0], t[1], y[0], u[0]]; return kar([...L, ...kar([...TUFEK, ...YAKIN, ...UZAK].filter(g => !L.includes(g))).slice(0, 2)]); }; // yalnız sunucusuz denemede
export function silahSecKur(C) { // C: $, TOUCH, TUS, GUNS, ad(g), kart(g), cap(g), renk(cap), player(), state(), GIRIS(), MC(), acikMi(), play, msg
  const { $ } = C, S = { L: null, s: [], acik: false, bit: false }; let kok = null, sn = -1, yerel = false, oto = 0;
  const hazir = () => !!S.L && !S.bit && C.state() === 'game' && C.GIRIS().faz === 'bekle';
  const cub = (ad, v) => `<li><span>${ad}</span><i style="--v:${Math.round(Math.max(.08, Math.min(1, v)) * 100)}%"></i></li>`;
  function kart(g) { const G = C.GUNS[g], no = S.s.indexOf(g) + 1, cp = C.cap(g); return `<button type="button" data-g="${g}" class="${no ? 'sec' : ''}" aria-pressed="${!!no}"><em>${no || ''}</em><img src="${C.kart(g)}" alt="" draggable="false"><b>${C.ad(g)}</b><small>${TUR[g] || 'Tüfek'}<u style="--c:${C.renk(cp)}">${cp}</u></small><ul>${cub('Hasar', G.dmg * (G.sacma || 1) / 105)}${cub('Atış hızı', .05 / G.rate)}${cub('Menzil', G.range / 460)}</ul></button>`; }
  function kur() { if (kok) return; kok = document.createElement('div'); kok.id = 'ssK'; kok.innerHTML = `<button type="button" id="ssB" class="p tc"></button><section id="ssP" class="arayuzPen" role="dialog" aria-label="Silahlarını seç"></section>`; $('hud').append(kok);
    const b = $('ssB'); b.addEventListener('pointerdown', e => { e.preventDefault(); e.stopPropagation(); ac(!S.acik); });
    let bs = ''; const im = q => q ? q.dataset.g || 'x' : ''; $('ssP').addEventListener('pointerdown', e => { bs = im(e.target.closest('button')); }); // paneli açan dokunuşun devamı alttaki karta basmış sayılmaz
    $('ssP').addEventListener('click', e => { const q = e.target.closest('button'), b0 = bs; bs = ''; if (!q || e.detail && b0 !== im(q)) return; if (q.dataset.x) return ac(false); sec(q.dataset.g); });
    addEventListener('keydown', e => { if (!S.acik || e.repeat) return; if (e.code === 'Escape' || e.code === 'Enter') { e.preventDefault(); e.stopImmediatePropagation(); return ac(false); } const n = /^(?:Digit|Numpad)([1-6])$/.exec(e.code); if (n) { e.preventDefault(); e.stopImmediatePropagation(); sec(S.L[n[1] - 1]); } }, true); }
  // üçüncü silaha basınca ilk seçilen düşer: tekrar basıp bırakmak gerekmez
  function sec(g) { if (!hazir() || !S.L.includes(g)) return; const i = S.s.indexOf(g); if (i >= 0) S.s.splice(i, 1); else { if (S.s.length > 1) S.s.shift(); S.s.push(g); } C.play('ui_tik', null, .5); if (!yerel) C.MC().m({ k: 'sec', e: S.s }); ciz(); }
  function ciz() { if (!kok) return; const n = S.s.length, L = S.s.map(g => `<img src="${C.kart(g)}" alt="${C.ad(g)}">`).join(''); $('ssB').innerHTML = `<span>${n ? 'SİLAHLARIN' : 'SİLAH SEÇ'}</span>${L ? `<div>${L}</div>` : ''}`; if (!S.acik) return;
    $('ssP').innerHTML = `<header><h3>Silahlarını seç</h3><p>${n === 2 ? 'Hazırsın. Uçaktan bu iki silahla atlayacaksın.' : n ? 'Bir silah daha seç.' : 'Altı silahtan ikisini seç. Seçmezsen ilk ikisi verilir.'}</p><time></time></header><div class="ssG">${S.L.map(kart).join('')}</div><footer><span>Yanında: ${KIT.nade} el bombası, ${KIT.sis} sis bombası, ${KIT.bandaj} sargı bezi, ${KIT.med} ilk yardım, ${KIT.enerji} enerji içeceği</span><button type="button" data-x="1" class="${n === 2 ? 'tam' : ''}">${n === 2 ? 'Tamam' : 'Kapat'}</button></footer>`; sn = -1; saat(); }
  function saat() { const G = C.GIRIS(), k = Math.max(0, Math.ceil(G.bekle - G.sure)); if (k === sn) return; sn = k; const t = $('ssP').querySelector('time'); if (t) { t.textContent = `${k} sn`; t.className = k <= 10 ? 'az' : ''; } }
  function ac(v) { v = !!v && hazir(); if (v === S.acik) return; S.acik = v; if (v) { C.TUS.birak(); ciz(); } $('ssP').classList.toggle('on', v); document.body.classList.toggle('ssAc', v); if (!v && C.state() === 'game') C.TUS.kilitle(); }
  function goster() { kok?.classList.toggle('on', hazir()); }
  const D = { S,
    basla(sunuculu) { S.L = null; S.s = []; S.bit = false; oto = 0; yerel = !sunuculu; ac(false); if (yerel && C.acikMi()) { kur(); S.L = cek(); oto = performance.now() + 900; ciz(); } goster(); },
    EL: { sec(m) { kur(); const ilk = !S.L; S.L = m.L; S.s = m.s; S.bit = !!m.bit; if (S.bit) ac(false); else if (ilk) oto = performance.now() + 900; ciz(); goster(); } },
    kare() { if (!kok || !S.L) return; if (!hazir()) { if (S.acik) ac(false); if (kok.classList.contains('on')) goster(); return; } if (!kok.classList.contains('on')) goster(); if (oto && performance.now() > oto) { oto = 0; ac(true); } if (S.acik) saat(); },
    // uçağa binerken elde kalacaklar (game.js birak): { slots, ammo, esya }
    ver(B) { if (!S.L) return B; const s = [...S.s]; for (const g of S.L) if (s.length < 2 && !s.includes(g)) s.push(g); S.bit = true; ac(false); goster(); const a = {}; for (const g of s) { const G = C.GUNS[g]; a[g] = [G.mag, Math.min(G.yed, G.mag * 3)]; } return { slots: [s[0], s[1], null], ammo: JSON.stringify(a), esya: { ...B.esya, ...KIT } }; } };
  return D; }
