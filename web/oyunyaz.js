// SON CEPHE – oyun içi mesaj: takım yazıları yalnız takım arkadaşlarına gider (sunucu dağıtır), arkadaştan gelen özel mesajı yalnız alıcısı görür.
// Gelen yazı solda 7 sn görünür; mesaj butonu pencereyi açar: Takım ve yazışılan arkadaşlar.
export function oyunYazKur(C) { // C: $, MC(), SOS(), FR, NET, RENK, esc, msg, play, state(), ad(gid), duzenle(), birak()
  const hud = document.getElementById('hud'), b = C.$('yazB'), L = document.createElement('div'), P = document.createElement('div'); L.id = 'yazL'; L.setAttribute('role', 'log'); L.setAttribute('aria-live', 'polite'); P.id = 'yazP'; P.setAttribute('role', 'dialog'); P.setAttribute('aria-label', 'Oyun içi mesaj'); hud.append(L); document.body.append(P);
  P.innerHTML = '<nav></nav><div class="yzL"></div><form><input maxlength="120" autocomplete="off" enterkeyhint="send" aria-label="Mesaj yaz"><button class="gold" aria-label="Gönder">GÖNDER</button></form>';
  const q = s => P.querySelector(s), S = { acik: false, kanal: 'takim', T: [], yeni: 0 }, oyunda = () => C.state() === 'game' || C.state() === 'spec', dm = () => C.SOS()?.dm || {};
  const satir = (html, oz) => { const p = document.createElement('p'); if (oz) p.className = 'oz'; p.innerHTML = html; L.append(p); while (L.childElementCount > 4) L.firstChild.remove(); setTimeout(() => p.remove(), 7000); };
  const isim = m => `<b style="--r:${C.RENK[m.no] || '#ffd777'}">${m.no ? m.no + ' · ' : ''}${C.esc(m.n)}:</b> ${C.esc(m.m)}`;
  function isaret() { const n = S.yeni + ozelYeni(); b.classList.toggle('yeni', n > 0); b.querySelector('em').textContent = Math.min(99, n); }
  const ozelYeni = () => Object.entries(dm()).reduce((t, [g, d]) => t + (C.FR.list[g] ? d.yeni || 0 : 0), 0);
  function ciz() { isaret(); if (!S.acik) return; const D = dm(), K = Object.keys(C.FR.list).filter(g => D[g]?.L?.length || g === S.kanal || C.NET.pres.has(g)).sort((a, z) => (D[z]?.L?.at(-1)?.t || 0) - (D[a]?.L?.at(-1)?.t || 0)).slice(0, 12); if (S.kanal !== 'takim' && !K.includes(S.kanal)) S.kanal = 'takim';
    q('nav').innerHTML = `<button data-kn="takim" class="${S.kanal === 'takim' ? 'sel' : ''}">Takım${S.yeni ? `<em>${S.yeni}</em>` : ''}</button>${K.map(g => `<button data-kn="${g}" class="${S.kanal === g ? 'sel' : ''}">${C.esc(C.ad(g))}${D[g]?.yeni ? `<em>${D[g].yeni}</em>` : ''}</button>`).join('')}<button class="yzX" aria-label="Kapat">✕</button>`;
    const e = q('.yzL'), T = S.kanal === 'takim', M = T ? S.T.map(isim) : (D[S.kanal]?.L || []).slice(-40).map(m => `<b>${m.f === C.NET.gid ? 'Sen' : C.esc(C.ad(S.kanal))}:</b> ${C.esc(m.m)}`); e.innerHTML = M.length ? M.map(m => `<p>${m}</p>`).join('') : `<small>${T ? 'Yazdığını yalnız takım arkadaşların görür' : 'Bu yazışmayı yalnız ikiniz görürsünüz'}</small>`; e.scrollTop = 1e6; q('input').placeholder = T ? 'Takımına yaz' : `${C.ad(S.kanal)} oyuncusuna özel yaz`; }
  const oku = () => { if (!S.acik) return; if (S.kanal === 'takim') S.yeni = 0; else C.SOS()?.okundu(S.kanal); };
  S.ac = k => { if (!oyunda() || C.duzenle()) return; if (k) S.kanal = k; S.acik = true; C.birak(); P.classList.add('on'); oku(); ciz(); q('input').focus({ preventScroll: true }); };
  S.kapat = () => { if (!S.acik) return; S.acik = false; P.classList.remove('on'); q('input').blur(); scrollTo(0, 0); isaret(); };
  // sunucudan takım yazısı: { i, no, n, m }
  S.gelen = m => { S.T.push(m); if (S.T.length > 50) S.T.shift(); if (m.i !== C.MC().B?.ben) { if (!(S.acik && S.kanal === 'takim')) S.yeni++; C.play('ui_onay', null, .4); } satir(isim(m)); ciz(); };
  // arkadaştan özel mesaj (sosyal.js haber verir): yalnız bu oyuncunun ekranında
  S.ozel = (g, m) => { if (!oyunda()) return; if (m.f !== C.NET.gid) { C.play('ui_onay', null, .4); satir(`<b>Özel · ${C.esc(C.ad(g))}:</b> ${C.esc(m.m)}`, true); } oku(); ciz(); };
  S.yenile = () => { oku(); ciz(); };
  S.basla = () => { S.T = []; S.yeni = 0; S.kanal = 'takim'; L.innerHTML = ''; S.kapat(); isaret(); };
  let son = 0; const tik = e => { e.preventDefault(); if (performance.now() - son < 250) return; son = performance.now(); S.acik ? S.kapat() : S.ac(); }; b.addEventListener('pointerup', tik); b.addEventListener('click', tik);
  P.addEventListener('click', e => { if (e.target.closest('.yzX')) return S.kapat(); const k = e.target.closest('[data-kn]'); if (k) { S.kanal = k.dataset.kn; oku(); ciz(); q('input').focus({ preventScroll: true }); } });
  for (const t of ['touchstart', 'touchmove', 'pointerdown', 'mousedown', 'wheel']) P.addEventListener(t, e => e.stopPropagation(), { passive: true }); for (const t of ['keydown', 'keyup']) P.addEventListener(t, e => { e.stopPropagation(); if (t === 'keydown' && e.code === 'Escape') S.kapat(); });
  P.querySelector('form').addEventListener('submit', async e => { e.preventDefault(); const i = q('input'), t = i.value.replace(/\s+/g, ' ').trim(); if (!t) return S.kapat(); if (S.kanal === 'takim') { if (!C.MC().acik || C.MC().B?.sey) return C.msg('Takım mesajı maçta çalışır', 1.8); i.value = ''; C.MC().m({ k: 'yaz', m: t }); } else { i.value = ''; if (await C.SOS().ozelYolla(S.kanal, t) === false && !i.value) i.value = t; } });
  addEventListener('keydown', e => { if (e.code !== 'Enter' || e.repeat || S.acik || !oyunda() || /INPUT|TEXTAREA|BUTTON/.test(document.activeElement?.tagName || '') || document.querySelector('.panel.on,.arayuzPen.on')) return; e.preventDefault(); document.exitPointerLock?.(); S.ac(); });
  return S; }
