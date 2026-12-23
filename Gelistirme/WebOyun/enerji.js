// SON CEPHE – enerji içeceği: 0–100 enerji barı, kademeye göre yavaş iyileşme ve küçük hız desteği, kullanma halkası.
// Çevrim içi maçta can ve enerji sunucuda işler ('can' iletisindeki h ve en); buradaki azalma yalnız iki ileti arasını doldurur. Kademeler sunucudaki mac.js ile aynıdır.
export const EN_AZAL = 1; // saniyede azalan enerji: dolu bar 100 sn sürer
export const enIyi = e => e >= 90 ? .7 : e >= 60 ? .55 : e >= 20 ? .4 : e > 0 ? .25 : 0; // can/sn
export const enHiz = e => e >= 60 ? 1.06 : e >= 20 ? 1.03 : 1;
export function enAdim(p, dt, sunucu) { if (!p.alive || p.downed) { p.en = 0; return; } if (!(p.en > 0)) return; if (!sunucu) p.hp = Math.min(100, p.hp + enIyi(p.en) * dt); p.en = Math.max(0, p.en - EN_AZAL * dt); }
export function enerjiKur({ $ }) { const kap = document.querySelector('.canB'), bar = document.createElement('div'); bar.className = 'enb'; bar.id = 'enB'; bar.setAttribute('aria-label', 'Enerji'); bar.innerHTML = '<div><i id="enI"></i><u style="left:20%"></u><u style="left:60%"></u><u style="left:90%"></u></div><b id="enS"></b>'; kap?.append(bar);
  const h = document.createElement('div'); h.id = 'iyiH'; h.setAttribute('role', 'status'); h.innerHTML = '<svg viewBox="0 0 64 64" aria-hidden="true"><circle cx="32" cy="32" r="27"/><circle class="d" cx="32" cy="32" r="27" pathLength="100"/></svg><b></b><small></small>'; $('hud').append(h); const d = h.querySelector('.d'), sn = h.querySelector('b'), ad = h.querySelector('small'); let a = 0, on = '', e0 = -1;
  return { // her karede; değişmeyen değer yazılmaz
    halka(H) { if (!H) { if (a) { a = 0; h.classList.remove('on'); } return; } if (!a) { a = 1; h.classList.add('on'); ad.textContent = H.ad + ' · vazgeçmek için tekrar bas'; } d.style.strokeDashoffset = 100 - Math.min(100, H.t / H.sure * 100); const s = Math.max(0, H.sure - H.t).toFixed(1); if (s !== on) sn.textContent = on = s; },
    bar(p) { const e = Math.ceil(p.en || 0); if (e === e0) return; e0 = e; bar.classList.toggle('on', e > 0); $('enI').style.width = e + '%'; $('enS').textContent = e > 0 ? e / EN_AZAL + ' sn' : ''; } }; }
