import os
W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
def d(f,L):
    s=open(W+f).read()
    for a,b in L:
        if b in s: continue
        assert s.count(a)==1,(f,a,s.count(a)); s=s.replace(a,b)
    open(W+f,'w').write(s)
d('hucum52.js',[("import { YANGIN } from './ates55.js';","import { YANGIN } from './ates55.js'; import { gemiKur } from './gemi56.js';"),
 ("let iz = null, tp = null, gv = null, bv = null,","K.gemi = gemiKur({ ...C, toprak: (x, y, z) => K.toprak(x, y, z) }); /* topçu gemileri */ let iz = null, tp = null, gv = null, bv = null,"),
 ("K.heli.guncelle(dt); if (!C","K.heli.guncelle(dt); K.gemi.guncelle(dt); if (!C"),
 ("K.heli.harita(g, tx, tz, b, mm); for","K.heli.harita(g, tx, tz, b, mm); if (C.acik()) K.gemi.harita(g, tx, tz, b, mm); for"),
 ("K.heli.isindir(g); YANGIN","K.heli.isindir(g); K.gemi.isindir(g); YANGIN"),
 ("K.temizle = () => { K.heli.temizle();","K.temizle = () => { K.heli.temizle(); K.gemi.temizle();")])
d('game.js',[("const HUCUM = hucumKur({ scene, camera,","const HUCUM = hucumKur({ kapali: () => !!SEHIR.yeralti?.(camera.position.x, camera.position.z, camera.position.y), scene, camera,")])
d('mac.js',[("if (B.hl) C.HUCUM.heli.ac(B.hl, B.hly);","if (B.hl) C.HUCUM.heli.ac(B.hl, B.hly); if (B.gm) C.HUCUM.gemi.ac(B.gm, B.gmy);"),
 ("hl(m) { C.HUCUM.heli.ac(m.hl, m.hly); },","hl(m) { C.HUCUM.heli.ac(m.hl, m.hly); }, gm(m) { C.HUCUM.gemi.ac(m.gm, m.gmy); },")])
d('haritalar.js',[("'SiperTanki', 'SavasJeti',","'SiperTanki', 'SavasJeti', 'Gemi56',")]); d('paketler.js',[("'SiperTanki', 'SavasJeti',","'SiperTanki', 'SavasJeti', 'Gemi56',")])
d('boyut.js',[('"Groza":','"Gemi56":%d,"Groza":'%os.path.getsize(W+'mj/Gemi56.json'))])
d('LISANSLAR.md',[("- `Cadir55` (revir","- `Gemi56` (topçu gemisi): özgün tasarım; geometri ve doku tümüyle kodla üretildi (Türk bayrağı 2893 sayılı kanunun oranlarıyla).\n- `Cadir55` (revir")])
