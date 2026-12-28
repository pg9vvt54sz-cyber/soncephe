// SON CEPHE – Çanakkale'de asker sesleri (sürüm 138). Bütün sesler oyunun sahibinin verdiği kendi kayıtlarıdır (s/SES_LISANS_EK.md); yapay ses kullanılmaz.
// Aynı anda tek ses çıkar. Önemli olan (yardım, vuruldum, bomba, hava saldırısı) ötekini keser; ötekiler sırasını bekler ya da atlanır. Oyunun olaylarını saniyede 4 kez okur, oyuna karışmaz.
import { sesV } from './sesler.js';
// tür: [ses dosyaları, ekrandaki söz, önem, aynı tür için en az bekleme sn, yanındaki askerden mi gelir]
export const SOZ138 = {
  kazamiz: [['hk_kazamiz'], 'Kazamız mübarek olsun kardaşlarım!', 10, 60, 0], // maç başında bir kez (uçaklı haritada uçağa binince)
  yardim: [['hk_yardim'], 'Yardım et, yardım et!', 9, 3, 0], vuruldum: [['hk_vuruldum'], 'Ah, vuruldum!', 8, 10, 0],
  hava: [['hk_hava'], 'Dikkat, hava saldırısı!', 7, 30, 1], bomba: [['hk_bomba'], 'Dikkat, bomba!', 7, 6, 1], siper: [['hk_siper'], 'Siperlere gir!', 6, 9, 1], yat: [['hk_yat'], 'Yere yat!', 6, 9, 1],
  bayilt: [['hk_bayilt'], 'Düşman vuruldu!', 5.5, 2, 0],
  mermi: [['hk_mermi'], 'Mermim bitti, beni koru!', 5, 14, 0], sarjor: [['hk_sarjor'], 'Şarjör dolduruyorum, beni koru!', 4, 12, 0],
  dusman: [['hk_dusman_1', 'hk_dusman_2'], ['Düşman yaklaşıyor!', 'Yaklaşıyorlar!'], 3, 28, 1], hucum: [['hk_hucum'], 'Hücum!', 2, 22, 0], dayan: [['hk_dayanin'], 'Dayanın gardaşlarım!', 1, 40, 1] };
const GUR = .6, BOS = 4.5, r = (a, b) => a + Math.random() * (b - a), uz = (p, x, z) => Math.hypot(p.x - x, p.z - z);
// C: SESLER, sesDosya, settings, el() yazı öğesi, durum() → null (Çanakkale maçı değil) | { on: savaşta ve yerde mi, can, yere: bayıldı mı, sus: telsiz konuşuyor, tut: tören, p, an: vuran mermi zamanı }, nades(), hucum(), siperb(), kirmizi(), top() havan ve obüs mermileri, dusmanlar(), gorur(u), bak(u) → bakış yönüyle uyum
export function haykirKur(C) {
  const HAM = {}, son = {}, sn = {}, K = { sayac: Object.fromEntries(Object.keys(SOZ138).map(t => [t, 0])), gecmis: [], konus: null, sonHasar: -99 };
  let hz = null, zm = 0, bitti = -99, sira = [], sil = 0, onc = null, gor = null, araT = 0, yurT = 0, arT = 0, eY = null, yatS = 0, ucT = 0, say = new WeakSet();
  // sesler maça girerken sırayla okunur: oyunu yormaz
  K.hazirla = () => hz ||= (async () => { for (const [L] of Object.values(SOZ138)) for (const a of L) try { HAM[a] = await C.sesDosya(a); } catch { /* ses olmadan yazı görünür */ } })();
  K.yuklu = () => Object.keys(HAM).length;
  const yaz = s => { const e = C.el(); if (!e) return; e.textContent = '“' + s + '”'; e.classList.add('on'); clearTimeout(sil); sil = setTimeout(() => e.classList.remove('on'), 2600); };
  const kes = () => { const k = K.konus; K.konus = null; if (!k?.s) return; const t = C.SESLER.AC.currentTime; try { k.g.gain.setTargetAtTime(0, t, .04); k.s.stop(t + .25); } catch { /* */ } };
  async function cal(k, a, pan) { const AC = C.SESLER.AC, b = HAM[a]; if (!AC || AC.state !== 'running' || !b || C.settings.muted || !(sesV(C.settings, 'vol') > 0)) return;
    try { const B = await new Promise((t, h) => { const p = AC.decodeAudioData(b.slice(0), t, h); p?.then?.(t, h); }); if (K.konus !== k) return; const s = k.s = AC.createBufferSource(), g = k.g = AC.createGain(), p = pan && AC.createStereoPanner?.(); s.buffer = B; g.gain.value = GUR; s.connect(g); if (p) { p.pan.value = pan; g.connect(p); } const u = p || g; u.connect(C.SESLER.cikis('ortam')); k.bit = zm + B.duration; k.y[3] = +B.duration.toFixed(2); s.onended = () => { try { u.disconnect(); g.disconnect(); } catch { /* */ } if (K.konus === k) { K.konus = null; bitti = zm; } }; s.start(); } catch { /* çözülemeyen ses atlanır */ } }
  // de: söylenebiliyorsa söyler (true). ek: hemen ardından söylenecek tür
  K.de = (t, ek) => { const T = SOZ138[t], o = T[2], k0 = K.konus; if (zm - (son[t] ?? -999) < T[3]) return false;
    if (k0 && (o < 5 || o <= k0.o)) { if (o >= 4 && !sira.some(q => q.t === t)) sira.push({ t, ek, z: zm }); return false; } if (o < 4 && zm - bitti < BOS) return false;
    if (k0) kes(); son[t] = zm; K.sayac[t]++; const n = T[0].length, i = n > 1 ? sn[t] = ((sn[t] ?? -1) + 1) % n : 0, k = K.konus = { t, o, bit: zm + 3.6 }; K.gecmis.push(k.y = [t, +zm.toFixed(2), T[0][i], 0]); if (K.gecmis.length > 60) K.gecmis.shift(); yaz(Array.isArray(T[1]) ? T[1][i] : T[1]); sira = sira.filter(q => q.t !== t); if (ek) sira.push({ t: ek, z: zm + 2.5 }); cal(k, T[0][i], T[4] ? r(.2, .6) * (Math.random() < .5 ? -1 : 1) : 0); return true; };
  K.bayilt = () => { const d = C.durum(); if (d && d.p.alive && !d.tut && !d.yere) K.de('bayilt'); }; // (140) düşmanı sen bayılttın
  // bomba ya da hava saldırısı: sırayla "Siperlere gir" ve "Yere yat"; zaten yatıyorsa yalnız siper
  const kac = d => d.p.stance === 2 ? 'siper' : (yatS ^= 1) ? 'yat' : 'siper';
  const sifir = () => { sira = []; onc = gor = eY = null; yurT = 0; };
  K.adim = (dt = .25) => { zm += dt; const d = C.durum(); if (K.konus && zm > K.konus.bit + .6) { K.konus = null; bitti = zm; }
    if (!d) { if (K.konus) kes(); sifir(); arT = ucT = 0; return; } if (!hz) K.hazirla(); if (d.tut) { sifir(); return; }
    if (d.yere) { if (onc && !onc.yere) { sira = []; K.de('yardim'); } onc = { yere: 1 }; gor = eY = null; return; } // bayıldı
    if (d.ucak && ucT >= 0) { ucT += dt; if (ucT > 1.5 && (HAM.hk_kazamiz || ucT > 8)) { ucT = -1; K.de('kazamiz'); } }
    if (!d.on) { sifir(); return; }
    const p = d.p, q = p.pos, g = p.gun, m = p.ammo?.[g]?.[0], s = { can: d.can, g, m, dol: p.reload > 0 }; if (onc?.yere) onc = null;
    if (!arT) arT = zm + r(14, 26);
    if (onc) { // --- kendi durumu
      if (d.can > 0 && d.can <= 50 && onc.can > 50 && performance.now() - K.sonHasar < 1500) K.de('vuruldum');
      if (g === onc.g && m === 0 && onc.m > 0) K.de('mermi'); if (s.dol && !onc.dol && zm - (son.mermi ?? -99) > 5) K.de('sarjor'); }
    onc = s;
    // --- yakına düşen bomba: başkasının el bombası; siperden, havandan, toptan ve gökten gelenler
    for (const n of C.nades()) if (!n.sis && n.by !== p && !say.has(n) && n.m.position.distanceTo(q) < 12) { say.add(n); K.de('bomba', kac(d)); }
    for (const b of C.siperb()) if (!say.has(b) && uz(q, b.b.x, b.b.z) < 16) { say.add(b); K.de(kac(d)); }
    for (const b of C.top()) if (!say.has(b) && uz(q, b.tx, b.tz) < 20) { say.add(b); K.de(kac(d)); }
    for (const b of C.kirmizi()) if (!say.has(b) && uz(q, b.x, b.z) < 26) { say.add(b); K.de(kac(d)); }
    // --- jetler bombayı bıraktığı an
    for (const h of C.hucum()) { if (say.has(h)) continue; let f = 1e9, l = 0; for (const b of h.F) { if (b.tl < f) f = b.tl; if (b.tl > l) l = b.tl; } if (h.t < f) continue; say.add(h); const u = uz(q, h.x, h.z); if (h.t < l + 6 && u < 280) K.de('hava', u < 130 ? kac(d) : null); }
    // --- düşman: yalnız gerçekten görülen düşman söylenir (duvar arkasındaki ele verilmez)
    if ((araT -= dt) <= 0) { araT = zm - (son.dusman ?? -99) > SOZ138.dusman[3] ? .5 : 1; let L = []; for (const u of C.dusmanlar()) { if (!u.alive || u.downed || u.team === 'oyuncu') continue; const k = uz(q, u.pos.x, u.pos.z); if (k < 130 && C.bak(u) > .8) L.push([k, u]); } L.sort((a, b) => a[0] - b[0]); for (const [k, u] of L.slice(0, 2)) if (C.gorur(u)) { gor = { x: u.pos.x, z: u.pos.z, z0: zm }; if (!d.sus) K.de('dusman'); break; } }
    const hx = eY ? q.x - eY.x : 0, hz2 = eY ? q.z - eY.z : 0, hh = Math.hypot(hx, hz2) / dt; eY = { x: q.x, z: q.z }; K.iz = [gor && +(zm - gor.z0).toFixed(1), +hh.toFixed(1), +yurT.toFixed(1)];
    if (gor && zm - gor.z0 < 12 && hh > 1.2 && hh < 14) { const X = gor.x - q.x, Z = gor.z - q.z, u = Math.hypot(X, Z); yurT = u > 5 && (hx * X + hz2 * Z) / (hh * dt * u) > .8 ? yurT + dt : 0; if (yurT >= 1 && !d.sus && K.de('hucum')) yurT = 0; } else yurT = 0;
    // --- arada bir
    if (zm > arT && !d.sus) { if (K.de('dayan')) arT = zm + r(70, 110); /* (143) "Allah Allah" kaldırıldı; bu söz eski sıklığında kalır */ else arT = zm + 3; }
    // --- bekleyen söz (en önemlisi önce, 3 sn'den eskisi söylenmez)
    if (sira.length) { sira = sira.filter(x => zm - x.z < 3); if (!K.konus && sira.length) { sira.sort((a, b) => SOZ138[b.t][2] - SOZ138[a.t][2]); const x = sira.shift(); K.de(x.t, x.ek); } } };
  K.hal = C.durum; let sz = performance.now(); setInterval(() => { const n = performance.now(), d = (n - sz) / 1000; sz = n; K.adim(Math.min(1.5, d)); }, 250); return K; }
