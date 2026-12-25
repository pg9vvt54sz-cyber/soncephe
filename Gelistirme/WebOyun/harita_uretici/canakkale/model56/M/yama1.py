W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
def y(f,L):
    s=open(W+f).read()
    for a,b in L: assert s.count(a)==1,(f,a,s.count(a)); s=s.replace(a,b)
    open(W+f,'w').write(s)
y('havan56.js',[
("_z = new V3(0, 0, 1);\n","_z = new V3(0, 0, 1), _ax = new V3(), _hd = new V3(), _il = new V3(), _sg = new V3(), _us = new V3();\n"),
("sg = _c.set(f.z, 0, -f.x).clone(), eg","sg = _sg.set(f.z, 0, -f.x), eg"),
("const ax = eksen(h, new V3()), hd = new V3(), il = new V3();","const ax = eksen(h, _ax), hd = _hd, il = _il;"),
("const us = _e.copy(ax).lerp(_y, san).normalize().clone();","const us = _us.copy(ax).lerp(_y, san).normalize();"),
(", get kullanan() { return K.ben >= 0; }, AY, P",", AY, P"),
])
y('sesler.js',[("'fuze_atis', 'fuze_bip',","'fuze_atis', 'havan_tunk', 'fuze_bip',"),("fuze|ilk_yardim|yardim_et","fuze|havan|ilk_yardim|yardim_et")])
y('serit.js',[("t === 'yumruk' ? 'yumruk' : t === 'arac' ?","t === 'yumruk' ? 'yumruk' : t === 'havan' ? 'havan' : t === 'arac' ?"),
("const IK = { bomba: S(","const IK = { havan: S('<path d=\"M2 21h20M6.500 19.500L14 4.500M12 11l6 8.500\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.200\" stroke-linecap=\"round\"/><path d=\"M4.300 18.600L12.200 2.800l3.400 1.700-7.900 15.800z\" fill=\"currentColor\"/>'), bomba: S(")])
y('mac.js',[("fzA(m) { C.FUZE.fzA(m); },","hvn(m) { C.HAVAN.hvn(m); }, hvnN(m) { C.HAVAN.hvnN(m); }, hvnA(m) { C.HAVAN.hvnA(m); }, hvnP(m) { C.HAVAN.hvnP(m); }, fzA(m) { C.FUZE.fzA(m); },"),
("if (B.kb) C.KIRMIZI.ac(B.kb, B.kby); if (B.hc)","C.HAVAN.savas(B.hvn); if (B.kb) C.KIRMIZI.ac(B.kb, B.kby); if (B.hc)")])
g=open(W+'game.js').read()
import re
print([l for l in g.split('\n') if 'fuzeKur' in l and 'import' in l][0][:200])
y('game.js',[
("const FUZE = fuzeKur({","const HAVAN = havanKur({ $, scene, camera, play, msg, explosion, TOUCH, player: () => player, MC: () => MC, HUCUM: () => HUCUM, state: () => state, groundAt: (x, z, y) => groundAt(x, z, y), rayBoxes: (o, d, u) => rayBoxes(o, d, u).t, setStance: s => setStance(s), holster: v => holster(v), nisanBirak: () => nisanBirak(), ates: () => mouseDown || !!btnHeld.fire, hudYenile: () => updateHud(true), duzen: () => editing, sars(a, t) { shake.a = Math.max(shake.a, a); shake.t = Math.max(shake.t, t); },\n  sprite: (tur, v, b, t, op) => tur === 'alev' ? sprite(flashTex, v, b, t, { add: true, grow: 3 }) : sprite(smokeTex, v, b, t, { color: 0xa9a297, grow: 1.6, vy: .5, op }) }); // siper havanı\nconst FUZE = fuzeKur({"),
("get FUZE() { return FUZE; }, kamoGiy,","get FUZE() { return FUZE; }, get HAVAN() { return HAVAN; }, kamoGiy,"),
("FUZE.temizle(); act = null;","FUZE.temizle(); HAVAN.temizle(); act = null;"),
("FUZE.guncelle(dtS); }","FUZE.guncelle(dtS); HAVAN.guncelle(dtS); }"),
("GIRIS.kamera(camera)) { VM.on = false;","GIRIS.kamera(camera) || HAVAN.kamera(camera, dt)) { VM.on = false;"),
("if (ARAC.oyuncu(dt, mx, my)) return; mx = my = L = 0; }\n","if (ARAC.oyuncu(dt, mx, my)) return; mx = my = L = 0; }\n  if (HAVAN.oyuncu(dt, L)) return; // siper havanında\n"),
("if (u.vehicle) ARAC.eller(u, mt, boy > 70); }","if (u.vehicle) ARAC.eller(u, mt, boy > 70); else if (HAVAN.acik) HAVAN.poz(u.rig, ben ? MC.B?.ben : u.d?.i, mt, ben ? 0 : d); }"),
("if (o.vehicle) ARAC.eller(o, dt); }","if (o.vehicle) ARAC.eller(o, dt); else if (HAVAN.acik) HAVAN.poz(o.rig, o.m?.i, dt, camera.position.distanceTo(o.rig.root.position)); }"),
("p.state !== 'ground') return null;\n  for (const o of NET.mates.values()) { const g = o.m?.g; if (g && g.dn","p.state !== 'ground') return null; if (HAVAN.ben >= 0) return { kind: 'hvn', ad: 'BIRAK' };\n  for (const o of NET.mates.values()) { const g = o.m?.g; if (g && g.dn"),
("if (sn) return { kind: 'sn', sn, ad: 'SANDIĞI AÇ' };\n","if (sn) return { kind: 'sn', sn, ad: 'SANDIĞI AÇ' };\n  const hv = HAVAN.yakin(p.pos); if (hv) return { kind: 'hvn', hv, ad: 'HAVANI KULLAN' };\n"),
("if (actCand.kind === 'sn') { SANDIK.ac(actCand.sn); return true; }","if (actCand.kind === 'sn') { SANDIK.ac(actCand.sn); return true; } if (actCand.kind === 'hvn') { HAVAN.tus(actCand.hv); return true; }"),
("HUCUM.harita(g, tx, tz, b, mm); ROTA","HUCUM.harita(g, tx, tz, b, mm); HAVAN.harita(g, tx, tz, b, mm); ROTA"),
("HUCUM.isindir(o => dG.add(o));","HUCUM.isindir(o => dG.add(o)); HAVAN.isindir(o => dG.add(o));"),
("window.__scL = { TEMPO,","window.__scL = { HAVAN, TEMPO,"),
])
s=open(W+'game.js').read(); a="import { fuzeKur }"; print(s.count(a), s.count("from './fuzeatar52.js'"))
