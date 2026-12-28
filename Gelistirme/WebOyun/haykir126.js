// SON CEPHE – Çanakkale'de savunma haykırışı (sürüm 126). Sesler gerçek insan kayıtlarından (s/SES_LISANS_EK.md); yapay ses kullanılmaz.
// (137) “Vuruldum, çok kan akıyor” ve “Allah Allah” haykırışları, yazıları ve uzak sesleri kaldırıldı. Kalan: kısa sürede ağır hasar alınca “Dayanın!”.
import { sesV } from './sesler.js';
const SES = ['hk_dayan_1', 'hk_dayan_2'], SOZ = ['Dayanın aslanlarım!', 'Dayanın yiğitlerim, geçemezler!', 'Yerinizi bırakmayın aslanlarım!'], ARA = 42, GUR = .42;
export function haykirKur(C) { // C: SESLER, sesDosya, settings, durum() → null | { can, sus }, el: yazı öğesi
  const HAM = {}, sn = {}, K = { sayac: { dayan: 0 } }; let son = -99, can = 100, cT = 0, zm = 0, hz = null, sil = 0;
  K.hazirla = () => hz ||= Promise.all(SES.map(async a => { try { HAM[a] = await C.sesDosya(a); } catch { /* ses olmadan yazı görünür */ } }));
  const sec = (t, L) => { let i; do i = Math.random() * L.length | 0; while (L.length > 1 && i === sn[t]); sn[t] = i; return L[i]; };
  const yaz = () => { const e = C.el(); if (!e) return; e.textContent = '“' + sec('y', SOZ) + '”'; e.classList.add('on'); clearTimeout(sil); sil = setTimeout(() => e.classList.remove('on'), 2800); };
  const cal = async pan => { const AC = C.SESLER.AC, b = HAM[sec('s', SES)]; if (!AC || AC.state !== 'running' || !b || C.settings.muted || !(sesV(C.settings, 'vol') > 0)) return; try { const B = await new Promise((k, r) => { const p = AC.decodeAudioData(b.slice(0), k, r); p?.then?.(k, r); }), s = AC.createBufferSource(), g = AC.createGain(), p = AC.createStereoPanner?.(); s.buffer = B; g.gain.value = GUR; s.connect(g); if (p) { p.pan.value = pan; g.connect(p); } const u = p || g; u.connect(C.SESLER.cikis('ortam')); s.onended = () => { try { u.disconnect(); g.disconnect(); } catch { /* */ } }; s.start(); } catch { /* çözülemeyen ses atlanır */ } };
  K.de = () => { son = zm; K.sayac.dayan++; yaz(); return cal(Math.random() * 1.1 - .55); };
  K.adim = (dt = .25) => { zm += dt; const d = C.durum(); if (!d) { can = 100; cT = 0; return; } if (!hz) K.hazirla(); if (d.can > can) can = d.can; else if ((cT += dt) > 3) { cT = 0; can = d.can; } if (!d.sus && d.can > 0 && can - d.can > 22 && zm - son > ARA) { can = d.can; K.de(); } };
  K.hal = C.durum; setInterval(() => K.adim(), 250); return K; }
