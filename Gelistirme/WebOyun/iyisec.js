// SON CEPHE – iyileştirme butonunun üstündeki küçük ok: sargı bezi, ilk yardım ya da enerji içeceği çanta açılmadan seçilir.
// Seçim hesap ayarlarında kalır; seçilen bitince elde kalan ilk türe geçilir.
const SIRA = ['bandaj', 'med', 'enerji'], RES = { bandaj: 'diger_Bandaj', med: 'diger_Ilkyardim_Kutu', enerji: 'diger_Enerji_Icecegi' };
export function iyiSecKur(C) { // C: $, ESYA, IYI, settings, saveSet, player(), msg, play, duzen()
  const kap = C.$('sMed'), ok = document.createElement('em'), L = document.createElement('div'), im = document.createElement('img'); ok.id = 'mTur'; ok.setAttribute('aria-label', 'İyileştirme malzemesini seç'); L.id = 'mList'; im.id = 'mImg'; im.alt = ''; im.draggable = false; kap.prepend(im); kap.append(ok, L);
  let acik = false, sonH = '', sonK = ''; const say = k => C.player()?.esya?.[k] || 0;
  const secili = () => { let k = SIRA.includes(C.settings.iyi) ? C.settings.iyi : 'bandaj'; if (!say(k)) { const y = SIRA.find(say); if (y) { k = C.settings.iyi = y; C.saveSet(); } } return k; };
  function ac(v) { acik = v; if (v) { const r = kap.getBoundingClientRect(); L.classList.toggle('alt', r.top < 170); } L.classList.toggle('on', v); ok.classList.toggle('on', v); yenile(); }
  function yenile() { const k = secili(); if (k !== sonK) { sonK = k; im.src = `img/esya/${RES[k]}.webp`; kap.setAttribute('aria-label', C.ESYA[k][0] + ' kullan'); } if (acik) { const h = SIRA.map(q => `<span data-iy="${q}" class="${q === k ? 'sec' : ''} ${say(q) ? '' : 'yok'}"><img src="img/esya/${RES[q]}.webp" alt="" draggable="false"><b>${C.ESYA[q][0]}</b><u>${say(q)}</u></span>`).join(''); if (h !== sonH) { sonH = h; L.innerHTML = h; } } return say(k); }
  addEventListener('pointerdown', e => { if (acik && !e.target.closest?.('#sMed') && !e.target.closest?.('#joy,#look')) ac(false); }, true);
  return { secili, yenile, ac, get acik() { return acik; },
    dokun(e) { if (C.duzen()) return; const s = e.target.closest('[data-iy]'); if (!s) return ac(!acik); const k = s.dataset.iy; if (!say(k)) return C.msg(C.ESYA[k][0] + ' yok', 1.2); C.settings.iyi = k; C.saveSet(); C.play('ui_tik', null, .5); ac(false); },
    sonraki() { const V = SIRA.filter(say); if (!V.length) return; C.settings.iyi = V[(V.indexOf(secili()) + 1) % V.length]; C.saveSet(); C.play('ui_tik', null, .5); C.msg(C.ESYA[C.settings.iyi][0] + ' seçildi', 1); yenile(); },
    neden(k) { const p = C.player(); if (!p?.alive || p.downed) return; if (!say(k)) return C.msg('İyileştirme malzemen yok', 1.2); if (p.state !== 'ground' || p.su) return; C.msg(k === 'enerji' ? 'Enerjin zaten dolu' : p.hp >= 100 ? 'Canın dolu' : `${C.ESYA[k][0]} en çok ${C.IYI[k][2]} cana kadar doldurur`, 1.4); } }; }
