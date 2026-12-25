W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
def Y(f,L):
    s=open(W+f).read()
    for a,b in L:
        assert s.count(a)==1,(f,a[:70],s.count(a))
    for a,b in L: s=s.replace(a,b)
    open(W+f,'w').write(s)
Y('mac.js',[("hvnP(m) { C.HAVAN.hvnP(m); },","hvnP(m) { C.HAVAN.hvnP(m); }, obs(m) { C.OBUS.obs(m); }, obsN(m) { C.OBUS.obsN(m); }, obsD(m) { C.OBUS.obsD(m); }, obsA(m) { C.OBUS.obsA(m); }, obsP(m) { C.OBUS.obsP(m); },"),("C.HAVAN.savas(B.hvn);","C.HAVAN.savas(B.hvn); C.OBUS.savas(B.obs);")])
Y('sesler.js',[("'havan_tunk', ","'havan_tunk', 'obus_at', 'obus_kama', ")])
s=open(W+'sesler.js').read(); import re; print([s[m.start()-40:m.end()+40] for m in re.finditer('havan_tunk|havan',s)])
Y('serit.js',[("t === 'havan' ? 'havan'","t === 'havan' || t === 'obus' ? 'havan'")])
Y('game.js',[
("import { havanKur } from './havan56.js';","import { havanKur } from './havan56.js'; import { obusKur } from './obus56.js';"),
("const HAVAN = havanKur({ $,","const KURULU = { $,"),
(" op }) }); // siper havanı"," op }), dost: i => MC.uyeler.some(m => m.i === i) || K56.dost(i), obusVeri: () => SEHIR.veriAl?.()?.A?.J }, HAVAN = havanKur(KURULU), OBUS = obusKur(KURULU); // siper havanı ve topçu mevzisi"),
("  if (HAVAN.oyuncu(dt, L)) return; // siper havanında","  if (HAVAN.oyuncu(dt, L) || OBUS.oyuncu(dt, L)) return; OBUS.it(p.pos); // siper havanında ya da topta"),
("|| HAVAN.kamera(camera, dt)","|| HAVAN.kamera(camera, dt) || OBUS.kamera(camera, dt)"),
("else if (HAVAN.acik) HAVAN.poz(u.rig, ben ? MC.B?.ben : u.d?.i, mt, ben ? 0 : d);","else if (HAVAN.acik) { const no = ben ? MC.B?.ben : u.d?.i; HAVAN.poz(u.rig, no, mt, ben ? 0 : d); OBUS.poz(u.rig, no, mt, ben ? 0 : d); }"),
("HAVAN.isindir(o => dG.add(o));","HAVAN.isindir(o => dG.add(o)); OBUS.isindir(o => dG.add(o));"),
("if (HAVAN.ben >= 0) return { kind: 'hvn', ad: 'BIRAK' };","if (HAVAN.ben >= 0) return { kind: 'hvn', ad: 'BIRAK' }; if (OBUS.ben >= 0) return { kind: 'obs', ad: 'BIRAK' };"),
("if (hv) return { kind: 'hvn', hv, ad: 'HAVANI KULLAN' };","if (hv) return { kind: 'hvn', hv, ad: 'HAVANI KULLAN' }; const ob = OBUS.yakin(p.pos); if (ob) return { kind: 'obs', ob, ad: ob.ad };"),
("if (actCand.kind === 'hvn') { HAVAN.tus(actCand.hv); return true; }","if (actCand.kind === 'hvn') { HAVAN.tus(actCand.hv); return true; } if (actCand.kind === 'obs') { OBUS.tus(actCand.ob); return true; }"),
("HAVAN.temizle(); act = null;","HAVAN.temizle(); OBUS.temizle(); act = null;"),
("HAVAN.guncelle(dtS);","HAVAN.guncelle(dtS); OBUS.guncelle(dtS);"),
("HAVAN.harita(g, tx, tz, b, mm);","HAVAN.harita(g, tx, tz, b, mm); OBUS.harita(g, tx, tz, b, mm);"),
("get HAVAN() { return HAVAN; }","get HAVAN() { return HAVAN; }, get OBUS() { return OBUS; }"),
("window.__scL = { SALON, HAVAN,","window.__scL = { SALON, HAVAN, OBUS,"),
])
