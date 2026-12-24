// SON CEPHE – sağlık ve bomba butonlarının üstündeki küçük ok: yukarı doğru açılan ince, yazısız görsel sütunu.
// Sağlık: sargı bezi, ilk yardım, enerji içeceği (seçim hesap ayarlarında kalır). Bomba: el bombası, sis. Seçilen bitince elde kalan ilk türe geçilir.
const SIRA = ['bandaj', 'med', 'enerji'], RES = { bandaj: 'diger_Bandaj', med: 'diger_Ilkyardim_Kutu', enerji: 'diger_Enerji_Icecegi', nade: 'bomba_ElBombasi', sis: 'bomba_Sis' };
// ortak sütun. O: kap, onek ('m' | 'n'), sira, secili(), say(k), sec(k), oku (okun sesli okuyucu adı)
function sutunKur(C, O) {
  const kap = C.$(O.kap), ok = document.createElement('em'), L = document.createElement('div'), im = document.createElement('img'); ok.id = O.onek + 'Tur'; ok.className = 'scOk'; ok.setAttribute('aria-label', O.oku); L.id = O.onek + 'List'; L.className = 'scSut'; im.id = O.onek + 'Img'; im.className = 'scImg'; im.alt = ''; im.draggable = false; kap.classList.add('scKap'); kap.prepend(im); kap.append(ok, L);
  let acik = false, sonH = '', sonK = '', sure = 0;
  function ac(v) { acik = v; if (v) { const r = kap.getBoundingClientRect(); L.classList.toggle('alt', r.top < 40 + 46 * O.sira.length); } L.classList.toggle('on', v); ok.classList.toggle('on', v); kap.classList.toggle('acik', v); clearTimeout(sure); if (v) sure = setTimeout(() => ac(false), 5000); yenile(); }
  function yenile() { const k = O.secili(); if (k !== sonK) { sonK = k; im.src = `img/esya/${RES[k]}.webp`; kap.setAttribute('aria-label', C.ESYA[k][0]); } if (acik) { const h = O.sira.map(q => `<span data-iy="${q}" aria-label="${C.ESYA[q][0]}" class="${q === k ? 'sec' : ''} ${O.say(q) ? '' : 'yok'}"><img src="img/esya/${RES[q]}.webp" alt="" draggable="false"><u>${O.say(q)}</u></span>`).join(''); if (h !== sonH) { sonH = h; L.innerHTML = h; } } return O.say(k); }
  addEventListener('pointerdown', e => { if (acik && !e.target.closest?.('#' + O.kap) && !e.target.closest?.('#joy,#look')) ac(false); }, true);
  return { ac, yenile, get acik() { return acik; }, dokun(e) { if (C.duzen()) return; const s = e.target.closest('[data-iy]'); if (!s) return ac(!acik); const k = s.dataset.iy; if (!O.say(k)) return C.msg(C.ESYA[k][0] + ' yok', 1.2); C.play('ui_tik', null, .5); ac(false); O.sec(k); yenile(); } }; }
export function iyiSecKur(C) { // C: $, ESYA, IYI, settings, saveSet, player(), msg, play, duzen()
  const say = k => C.player()?.esya?.[k] || 0, secili = () => { let k = SIRA.includes(C.settings.iyi) ? C.settings.iyi : 'bandaj'; if (!say(k)) { const y = SIRA.find(say); if (y) { k = C.settings.iyi = y; C.saveSet(); } } return k; }, koy = k => { C.settings.iyi = k; C.saveSet(); };
  const T = sutunKur(C, { kap: 'sMed', onek: 'm', sira: SIRA, secili, say, sec: koy, oku: 'İyileştirme malzemesini seç' });
  return { secili, yenile: T.yenile, ac: T.ac, dokun: T.dokun, get acik() { return T.acik; },
    sonraki() { const V = SIRA.filter(say); if (!V.length) return; koy(V[(V.indexOf(secili()) + 1) % V.length]); C.play('ui_tik', null, .5); C.msg(C.ESYA[C.settings.iyi][0] + ' seçildi', 1); T.yenile(); },
    neden(k) { const p = C.player(); if (!p?.alive || p.downed) return; if (!say(k)) return C.msg('İyileştirme malzemen yok', 1.2); if (p.state !== 'ground' || p.su) return; C.msg(k === 'enerji' ? 'Enerjin zaten dolu' : p.hp >= 100 ? 'Canın dolu' : `${C.ESYA[k][0]} en çok ${C.IYI[k][2]} cana kadar doldurur`, 1.4); } }; }
// bomba: görsele basınca o tür ele alınır
export function bombaSecKur(C) { return sutunKur(C, { kap: 'sNade', onek: 'n', sira: ['nade', 'sis'], secili: () => C.player()?.bombaTur || 'nade', say: k => C.player()?.esya?.[k] || 0, sec: C.sec, oku: 'Bomba türünü seç' }); }
