import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(W+'yonetim.js') as g:
    g.r(", kay = () => D.s - Date.now(), don = D0 => { D0.kay = 0; D = D0; };",", don = R => { D = R; D.fark = D.s - Date.now(); }; don(D); // fark: sunucu saati − bu cihazın saati")
    g.r("kalan(b.bit - Date.now() - kayT)","kalan(b.bit - Date.now() - D.fark)")
    g.r("    let kayT = kay();\n","")
    g.r("don(R); kayT = kay(); S.gun","don(R); S.gun"); g.r("don(await dene({ is: 'banac' })); kayT = kay();","don(await dene({ is: 'banac' }));")
with F(W+'desen.js') as g:
    g.r("export const acikMi = (s, p, oz) => !!oz ||","// hk: yöneticinin bu hesaba gönderdiği eşyalar (sunucu/yonet.js). Anahtar her eşyanın açılma koşuluna yazılır: sandık, aynı adlı desenle birlikte açılmaz\nfor (const [h, T] of [['d', DESEN], ['k', KASA], ['b', BICAK], ['e', ELDIVEN]]) for (const id in T) T[id].sart = { ...T[id].sart, hk: h + '.' + id };\nexport const kilitliMi = s => !!(s.oz || s.kd || s.sv);\nexport const acikMi = (s, p, oz) => !!oz || !!p?.hk?.includes(s.hk) ||")
with F(W+'kademe.js') as g:
    g.r("return !!z && (z.s ? !!p?.cv?.includes(c) : enGrup(p) >= z.g); };","return !!z && (z.s ? !!p?.cv?.includes(c) : enGrup(p) >= z.g || !!p?.hk?.includes('c.' + c)); };")
with F(W+'kiyafet.js') as g:
    g.r("export const sahipMi = (e, sv) => sv >= e.sv;","let hakP = null; export const hakKur = p => { hakP = p; }; // p.hk: yöneticinin gönderdiği eşyalar (yonetim.js)\nexport const sahipMi = (e, sv) => sv >= e.sv || !!hakP?.hk?.includes(`y.${e.kat}.${e.id}`);")
with F(W+'garaj.js') as g:
    g.r("const acik = a => !ARACLAR[a].ozel || C.ozel(),","const acik = a => !ARACLAR[a].ozel || C.ozel() || !!C.prof.hk?.includes('a.' + a),")
with F(W+'arac.js') as g:
    g.r("(!ARACLAR[a].ozel || C.ozelMi()) ? a : ''","(!ARACLAR[a].ozel || C.ozelMi() || C.prof.hk?.includes('a.' + a)) ? a : ''")
with F(NV+'net-vps.js') as g:
    g.r("      if (m.t === 'baska' ||","      if (m.t === 'yon') { if (window.SC_YON) window.SC_YON(m); return; } // yönetici eşya gönderdi (yonetim.js)\n      if (m.t === 'baska' ||")
    g.r("    ses: function () { return req({ t: 'ses' }); },","    yon: function (o) { return req(Object.assign({ t: 'yon' }, o)); }, // ban ve eşya gönderme: yalnız yönetici hesapta, sunucu denetler\n    ses: function () { return req({ t: 'ses' }); },")
with F(W+'game.js') as g:
    g.r("import { gormeKur } from './gorme.js';","import { gormeKur } from './gorme.js'; import { yonetimKur } from './yonetim.js';")
    g.r("['kn', 'enk', 'cv', 'cr']) if","['kn', 'enk', 'cv', 'cr', 'hk']) if")
    g.r("autoHelmet: true, vibrate: true,","autoHelmet: true, vibrate: true, gorme: false,")
    g.r("  ayar: { TABS, sekme:","  ayar: { get TABS() { return YON.izin() ? [...TABS, ['yonetim', 'Yönetim']] : TABS; }, sekme:")
    g.r("    mikrofon: mikrofonHtml(),","    yonetim: YON.html(), mikrofon: mikrofonHtml(),")
    g.r("    genel: `${TGL('hideHelmet'","    genel: `${gorIzin() ? TGL('gorme', 'Görme · 75 metre', 'Yalnız yetkili hesapta. Yakındaki kişiler açıktaysa yeşil, engelin arkasındaysa kırmızı boyanır. Maçta iki parmakla iki kez dokununca da açılıp kapanır') : ''}${TGL('hideHelmet'")
    g.r("if (setTab === 'mikrofon') SOH.bagla(b, rerender);","if (setTab === 'mikrofon') SOH.bagla(b, rerender); if (setTab === 'yonetim') YON.bagla(b);")
    g.r("const GORME = gormeKur({ $, V3, camera, EK, msg,","const YON = yonetimKur({ prof, esc: t => esc(t), toast: t => state === 'lobby' ? toast(t) : msg(t, 3), onayla, geldi() { store.set('profil', prof); refreshProfile(); benDs(); kisiYolla(); if (['inv', 'prof', 'kad'].includes(SAYFA.acik)) SAYFA.yenile(); } }); // ban ve eşya gönderme (yonetim.js)\nconst GORME = gormeKur({ THREE, renderer, scene, los, ayar: v => { if (v === undefined) return !!settings.gorme; settings.gorme = v; saveSet(); }, govde: i => { const u = MC.acik ? MC.U.get(i)?.u : units.bots[i]; return u?.alive ? u.rig : null; }, $, V3, camera, EK, msg,")
    g.r("  renderer.render(scene, camera);\n  DS.ZAMAN","  renderer.render(scene, camera); if (state !== 'lobby') GORME.boya();\n  DS.ZAMAN")
with F(W+'index.html') as g:
    g.r('<link rel="stylesheet" href="stil29durbun.css">','<link rel="stylesheet" href="stil29durbun.css"><link rel="stylesheet" href="stil31yonetim.css">')
