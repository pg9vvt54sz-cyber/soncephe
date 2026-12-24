D='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
def yama(f, L):
    s=open(D+f,encoding='utf8').read()
    for a,b in L:
        assert s.count(a)==1,(f,s.count(a),a[:80]); s=s.replace(a,b)
    open(D+f,'w',encoding='utf8').write(s)
s=open(D+'dokunma.js',encoding='utf8').read()
i=s.index("  // yalnız 'click' dinleyen butonlar: başka parmak"); j=s.index("  // çift dokunuşta yakınlaştırma")
eski=s[i:j]; assert eski.count('\n')==5,eski.count('\n')
yama('dokunma.js',[(eski,"  const TIK = tikKur({ oyunda }); // yalnız 'click' dinleyen butonlar: başka parmak ekrandayken de çalışır (lobi ve maç)\n"),
 ("BK.clear(); }","TIK.sil(); }"),
 ("export function dokunKur({ oyunda }) { const P = new Map(), IZ = [];","import { tikKur, avucKur } from './dokun.js';\nexport function dokunKur({ oyunda }) { const P = new Map(), IZ = [], AVUC = avucKur();"),
 ("const D = { P,","const D = { P, AVUC,"),
 ("D.birak([...P.keys()].filter(i => !c.has(i)));","D.birak([...P.keys()].filter(i => !c.has(i))); AVUC.sil(c);")])
yama('game.js',[
 ("for (const t of DOK.benim(e, J)) joyTut(t); e.preventDefault();","for (const t of DOK.benim(e, J)) if (joy.id == null || !DOK.AVUC.mi(t)) joyTut(t); e.preventDefault();"),
 ("const N = nok(t); if (joy.id == null && joyYakin(N)) { joyTut(t);","const N = nok(t), av = DOK.AVUC.yeni(t); if (joy.id == null && joyYakin(N) && !DOK.AVUC.mi(t)) { DOK.AVUC.M.delete(t.identifier); joyTut(t);"),
 ("joy.yan = t.identifier; } else lookTs.set(t.identifier, N); } e.preventDefault(); }","joy.yan = t.identifier; } else if (!av) lookTs.set(t.identifier, N); } e.preventDefault(); }"),
 ("else if (joy.id == null && J.contains(t.target)) joyTut(t);","else if (joy.id == null && J.contains(t.target) && !DOK.AVUC.mi(t)) joyTut(t);"),
 ("else if ($('look').contains(t.target)) lookTs.set(t.identifier, N); } }","else if ($('look').contains(t.target) && !DOK.AVUC.bekler(t, lookTs.size > 0)) lookTs.set(t.identifier, N); } }")])
yama('kaydir.js',[("cancelAnimationFrame(sur); T = null; if (!EK.don || ev.touches.length !== 1) return; const k = kaydirilan(ev.target); if (!k) return;","const sag = T && [...ev.touches].some(t => t.identifier === T.id); if (sag && T.on) return; /* ekranda duran başka parmak ya da avuç kaydırmayı bozmaz */ cancelAnimationFrame(sur); const k = EK.don && kaydirilan(ev.target); if (!k) { if (!sag) T = null; return; }")])
yama('canta.js',[("el.addEventListener('pointerdown', e => { if (S || e.button) return;","el.addEventListener('pointerdown', e => { if (S?.bas || e.button) return; /* sürüklemeyen, yalnız duran parmak ötekini engellemez */")])
yama('harita.js',[("cv.addEventListener('pointerdown', e => { e.preventDefault(); P.set(","cv.addEventListener('pointerdown', e => { e.preventDefault(); if (Math.max(e.width, e.height) > 124) return; /* avuç içi */ P.set(")])
s=open(D+'stil49.css',encoding='utf8').read(); assert 'v49 dokunma' not in s
open(D+'stil49.css','a',encoding='utf8').write("\n/* v49 dokunma: kenardan çekince sayfa yaylanmasın, liste sonunda arkadaki kaymasın */\nhtml, body { overscroll-behavior: none; }\n.snL, .yrL, #arS, #gorK { overscroll-behavior: contain; }\n")
