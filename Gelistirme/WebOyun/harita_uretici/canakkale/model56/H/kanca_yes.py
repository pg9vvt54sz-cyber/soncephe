exec(open('/tmp/claude-0/s/063057783081/scratchpad/v56/H/kanca56.py').read().split("y(W+'kale56.js'")[0])
y(W+'zemin52.js',[("c=mix(vec3(dot(c,vec3(.3,.5,.2))),c,.68)*.97;","""c=mix(vec3(dot(c,vec3(.3,.5,.2))),c,.68)*.97;
{ float kw=smoothstep(250.,560.,g.x*.55-g.y*.83+(n3-.5)*190.)*smoothstep(9.,34.,vW.y+(n1-.5)*18.); if(kw>.01){ float kp=smoothstep(.0,.20,kw*.80-(n1*.50+n2*.34+zH*.16+eg*.9+M.r*.28)); c=mix(c,vec3(.66,.71,.78)*(.86+.24*n2),kp); zH=mix(zH,.55+n2*.2,kp); zK*=1.-kp; } } // kuzeydoğu yükseklerinde yamalı kar (maki56.js karPay ile aynı bölge)""")])
y(W+'buyuk.js',[
("import { kaleCizKur } from './kaleciz56.js';","import { kaleCizKur } from './kaleciz56.js'; import { yesilKur } from './yesil56.js'; import { karPay } from './maki56.js';"),
("KLC = null, Z = null,","KLC = null, YSL = null, Z = null,"),
("if (A.KALE) KLC = kaleCizKur({ A, T, D, grup: G, uzak: () => uzakK }); }","if (A.KALE) KLC = kaleCizKur({ A, T, D, grup: G, uzak: () => uzakK }); YSL = yesilKur({ A, T, D, grup: G, uzak: () => uzakK }); }"),
("KLC?.plan(cx, cy, cz, uz, hava);","KLC?.plan(cx, cy, cz, uz, hava); YSL?.plan(cx, cy, cz, uz, hava);"),
("KLC?.guncelle(dt, t);","KLC?.guncelle(dt, t); YSL?.guncelle(dt, t, cam);"),
("KLC?.isindir(ekle);","KLC?.isindir(ekle); YSL?.isindir(ekle);"),
("KLC?.sil(); KLC = null;","KLC?.sil(); KLC = null; YSL?.sil(); YSL = null;"),
])
