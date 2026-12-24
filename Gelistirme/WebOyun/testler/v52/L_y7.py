R='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
p=R+'buyuk.js'; s=open(p).read()
def d(a,b,n=1):
    global s
    assert s.count(a)==n,(s.count(a),a[:110]); s=s.replace(a,b)
d("import { tunelKur, araziKes, tunelVar } from './tunel51.js';","import { tunelKur, araziKes, tunelVar } from './tunel51.js'; import { kayaDuzey, kayaAg, kayaSec } from './kaya51.js';")
d("MT.kaya ??= LM({ map: o.material.map }); KG.push(g); } return KG; }","MT.kaya ??= LM({ map: o.material.map }); g.lv = kayaDuzey(s); KG.push(g); } return KG; }")
i=s.index("if (q) { const w = q.clone().applyMatrix4(matris(t, x, z, yaw, s)); if (t === 5)"); j=s.index("return g.children.length ? g : null; }",i)
s=s[:i]+"""if (!q) continue; const m = matris(t, x, z, yaw, s).clone(), w = q.clone().applyMatrix4(m); if (t === 5 && q.lv) { LB.push({ D: q.lv.map(ix => { const e = w.clone(); e.setIndex(new THREE.BufferAttribute(ix, 1)); return kutuUv(e, x, z); }) }); w.dispose(); } else if (t === 5) LB.push({ D: [kutuUv(w, x, z)] }); else if (q.lv) L.push({ g: w, L: q.lv }); else L.push({ D: [w] }); }
    for (const [P, mt] of [[LB, MT.kayaB], [L, MT.kaya]]) if (P.length) { const me = kayaAg(P, mt); me.castShadow = P === LB; me.userData.kaya = me.userData.oz = 1; g.add(me); } """+s[j:]
d("for (const q of b.o.children) q.visible = q.userData.cali ? dd < 130 * uzakK : true; } }","for (const q of b.o.children) if (q.userData.cali) q.visible = dd < 130 * uzakK; else if (b.o.visible) kayaSec(q, cx, cy, cz, kBuyut); } }")
d("tk = .3; plan(","tk = .3; kBuyut = cam.buyut || 1; plan(")
d("suM = null, TNL = null;","suM = null, TNL = null, kBuyut = 1;")
open(p,'w').write(s)
p=R+'game.js'; s=open(p).read()
d("  if (dog) dog.rig.mixer.update(dt);","  if (dog) { dog.rig.mixer.update(dt); kopekLod(dog.rig); }")
d("d.play('Dog_Sit'); lobby.dog = d; dizil(); }","d.play('Dog_Sit'); lobby.dog = d; kopekLod(d, 1); dizil(); }")
d("import { golgeKur } from './golge.js'; import { nesneLod, golgeGeo } from './hafif50.js';","import { golgeKur } from './golge.js'; import { nesneLod, golgeGeo } from './hafif50.js'; import { kopekLod } from './kopek51.js';")
open(p,'w').write(s)
