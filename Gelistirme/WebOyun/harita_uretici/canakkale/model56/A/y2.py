W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
import sys
def d(f,L):
    s=open(W+f).read()
    for a,b,*n in L:
        k=n[0] if n else 1
        assert s.count(a)==k,(f,s.count(a),a[:80]); s=s.replace(a,b)
    open(W+f,'w').write(s)
# ---- hava51.js: savaş uçağının sayıları ayrı
d('hava51.js',[
("import { kokpit51, kokpit51Guncel } from './kokpit51.js';","import { kokpit51, kokpit51Guncel } from './kokpit51.js'; import { JET, JET_TIP } from './arac56.js';"),
("UCAK = { en: 70, kalk: 25, stol: 17 };","UCAK = { en: 70, kalk: 25, stol: 17, oto: 33, yp: .19, al: 28 }; const tipi = T => T.jet ? JET_TIP : TIP[T.hava], ucus = T => T.jet ? JET : UCAK; // karargâhtaki savaş uçağı: arac56.js"),
("const T = v.T, t = TIP[T.hava], s = h.userData.size;","const T = v.T, t = tipi(T), s = h.userData.size;"),
("v.hx = T.hava === 1 ? 1.35 : .85;","v.hx = T.hava === 1 ? 1.35 : T.jet ? 1.2 : .85;"),
("v.pi ??= T.hava === 2 ? .19 : 0;","v.pi ??= T.hava === 2 ? ucus(T).yp : 0;"),
("const T = v.T, t = TIP[T.hava], yz = v.havada ? 1 : 0;","const T = v.T, t = tipi(T), yz = v.havada ? 1 : 0;"),
("const r = v.rot || 0, t = TIP[v.T.hava];","const r = v.rot || 0, t = tipi(v.T);"),
("pz = T.hava === 2 ? 1.45","pz = T.hava === 2 && !T.jet ? 1.45"),
("L = [...TIP[v.T.hava].cz.map","L = [...tipi(v.T).cz.map"),
("function ucakAdim(v, dt, i, by) { const sg = v.can > 0;","function ucakAdim(v, dt, i, by) { const sg = v.can > 0, U = ucus(v.T);"),
("const L = clamp((h - UCAK.stol) / (UCAK.kalk - UCAK.stol), 0, 1); v.alcak = alt < 28 && h < 44;","const L = clamp((h - U.stol) / (U.kalk - U.stol), 0, 1); v.alcak = alt < U.al && h < U.stol + 27;"),
("h += (v.gaz * UCAK.en - h) * (v.gaz * UCAK.en > h","h += (v.gaz * U.en - h) * (v.gaz * U.en > h"),
("const kalkis = h > UCAK.kalk && (i.u > 0 || h > 33);","const kalkis = h > U.kalk && (i.u > 0 || h > U.oto);"),
("(kalkis ? .16 : .19 * clamp(","(kalkis ? .16 : U.yp * clamp("),
("alt < 7 && h > UCAK.kalk ? .10 : 0; if (alt > TIP[2].tavan)","alt < 7 && h > U.kalk ? .10 : 0; if (alt > tipi(v.T).tavan)"),
("if (dus > .8 && h > UCAK.stol)","if (dus > .8 && h > U.stol)"),
("if (v.T.hava === 2 && Math.abs(mx) > .1) q.yaw -= mx * dt * 1.1;","if (v.T.hava === 2 && Math.abs(mx) > .1) q.yaw -= mx * dt * 1.1; if (v.T.jet) kenar(v, q, dt);"),
("  // pilotun karesi.","  // savaş uçağı harita kenarına gelince kendiliğinden içeri döner (hızlı uçak duvara çarpar gibi durmasın)\n  function kenar(v, q, dt) { const [X0, Z0] = C.sinir(), x = v.pos.x, z = v.pos.z, m = JET.ark; if (!v.havada || Math.abs(x) < X0 - m && Math.abs(z) < Z0 - m) return; const s = Math.sin(v.yaw), c = Math.cos(v.yaw), dis = Math.abs(x) > X0 - m && x * s > 0 || Math.abs(z) > Z0 - m && z * c > 0; if (!dis) return; const f = sar(Math.atan2(-x, -z) - (q.yaw + PI)); q.yaw += clamp(f, -1.4 * dt, 1.4 * dt); if (!(H.snT > performance.now())) { H.snT = performance.now() + 3000; msg('Harita sınırı · uçak içeri dönüyor', 1.6); } }\n  // pilotun karesi."),
("const q = p(), v = q.vehicle, t = TIP[v.T.hava], s = q.koltuk || 0, bir = q.fpp,","const q = p(), v = q.vehicle, t = tipi(v.T), s = q.koltuk || 0, bir = q.fpp,"),
("if (ic && !v.kokH) { v.kokH = kokpit51(v.T.hava); v.kasa.add(v.kokH); }","if (ic) H.kokpitKur(v);"),
("if (hl) { v.modelH.visible = !ic;","if (hl || v.T.jet) { v.modelH.visible = !ic;"),
("  const kb = { d: 0 }; H.kamera =","  H.kokpitKur = v => { if (v.kokH) return; v.kokH = kokpit51(v.T.hava); v.kokH.visible = false; v.kasa.add(v.kokH); }; const kb = { d: 0 }; H.kamera ="),
("v.muN ?? (hl ? 500 : 400)","v.muN ?? (hl ? 500 : v.T.jet ? 600 : 400)"),
("C.havayaBirak(new V3((v.vx || Math.sin(v.yaw) * (v.speed || 0)) * .5, 0, (v.vz || Math.cos(v.yaw) * (v.speed || 0)) * .5));","{ const hx = v.vx || Math.sin(v.yaw) * (v.speed || 0), hz = v.vz || Math.cos(v.yaw) * (v.speed || 0); C.havayaBirak(new V3(hx, 0, hz).multiplyScalar(.5).clampLength(0, 24)); }"),
("v.gaz = v.havada ? clamp(v.hizU / UCAK.en, .3, 1) : 0;","v.gaz = v.havada ? clamp(v.hizU / ucus(v.T).en, .3, 1) : 0;"),
("H.ipucu = (v, s, tel) => !v.T.hava","H.ipucu = (v, s, tel) => v.T.jet ? (tel ? 'Joystick ileri: gaz · hızlanınca YÜKSEL · bakış: dön · ATEŞ makineli · BOMBA' : 'W gaz · hızlanınca Boşluk ile kalk · C alçal · fare dön · sol tık makineli · B bomba') : !v.T.hava"),
("if (v.T.hava === 2 && !v.havada) v.pi += (.19 - v.pi)","if (v.T.hava === 2 && !v.havada) v.pi += (ucus(v.T).yp - v.pi)"),
])
d('top51.js',[
("KucukUcak: 400, SiperTankiMG: 120 }","KucukUcak: 400, SavasUcagi: 600, SiperTankiMG: 120 }"),
("ucu: v.T.hava === 1 ? [[0, .94, 7.9]] :","ucu: v.T.hava === 1 ? [[0, .94, 7.9]] : v.T.jet ? [[.95, 1.75, 4.6], [-.95, 1.75, 4.6]] :"),
])
d('arac.js',[
("import { tankKur, SIPER_TANKI, SIPER_TANKI_MG } from './tank52.js';","import { tankKur, SIPER_TANKI, SIPER_TANKI_MG } from './tank52.js'; import { arac56Kur, KAMYON, SAVAS_UCAGI } from './arac56.js';"),
("SiperTanki: SIPER_TANKI, // tank52.js (Çanakkale)","SiperTanki: SIPER_TANKI, // tank52.js (Çanakkale)\n  AskeriKamyon: KAMYON, SavasUcagi: SAVAS_UCAGI, // arac56.js (Çanakkale, karargâh)"),
("const h = C.normalized(ARAC_MODEL(gor)), s = h.userData.size;","const h = T.jet ? A56.model() : C.normalized(ARAC_MODEL(gor)), s = h.userData.size; if (T.kasa56) A56.kasa(this);"),
("H = v.T.kapali || v.T.hava ?","H = v.T.isinY ? v.T.isinY : v.T.kapali || v.T.hava ?"),
("taban = v.yaw + (m === 3 ? PI : 0)","taban = v.yaw + (m === 3 ? K[5] ?? PI : 0)"),
("(m === 3 ? PI : 0) + kd","(m === 3 ? K[5] ?? PI : 0) + kd"),
("'Bu araca yalnız karargâhı tutan takım ve ortakları biner'","'Önce karargâhı ele geçirin · yalnız tutan takım ve ortakları biner'"),
("TNK = A.tank = tankKur(A, C, X51);","TNK = A.tank = tankKur(A, C, X51), A56 = A.a56 = arac56Kur(A, C, X51); C.hava51Alt = v => v.pos.y - Math.max(C.groundAt(v.pos.x, v.pos.z, v.pos.y + .3), C.boxTop?.(v.pos.x, v.pos.z, v.pos.y + .3) ?? -99);"),
("c.toggle('a-kil', A.kilitli(q));","c.toggle('a-kil', A.kilitli(q)); A56.yuz(v);"),
("IZ.adim(dt); TP.guncelle(dt);","IZ.adim(dt); TP.guncelle(dt); A56.guncelle(dt);"),
("if (v.T.siper) TNK.lod(v, v === p()?.vehicle ? 0 : d);","if (v.T.siper) TNK.lod(v, v === p()?.vehicle ? 0 : d); else if (v.T.jet) A56.lod(v, d);"),
("A.dokun = () => { HV.dokun();","A.dokun = () => { HV.dokun(); A56.dokun();"),
("if (c === 'KeyF') { if (!e.repeat) A.in(); return true; }","if (c === 'KeyF') { if (!e.repeat) A.in(); return true; } if (A56.klavye(c)) return true;"),
("/^Digit([1-4])$/","/^Digit([1-8])$/"),
("await TNK.isindir(vehicles, derle);","await TNK.isindir(vehicles, derle); A56.isindir(vehicles);"),
("A.modelBirak = () => { isinan.clear();","A.modelBirak = () => { isinan.clear(); A56.modelBirak();"),
("A.temizle = () => { for (const v of vehicles) v.sil();","A.temizle = () => { A56.temizle(); for (const v of vehicles) v.sil();"),
])
d('kokpit.js',[("'ZirhliArac', 'TankCol', 'TankKutup', 'TankKizil'].map(a => [a, 1])","'ZirhliArac', 'TankCol', 'TankKutup', 'TankKizil', 'AskeriKamyon'].map(a => [a, 1])")])
d('mac.js',[("hvP(m) { C.arac.hava.patla(m); },","hvP(m) { C.arac.hava.patla(m); }, aYeni(m) { C.arac.a56.yeni(m); }, hbA(m) { C.arac.a56.hbA(m); }, hbM(m) { C.arac.a56.hbM(m); },")])
d('haritalar.js',[("'SavasJeti', 'Gemi56',","'SavasJeti', 'AskeriKamyon', 'Gemi56',")])
d('paketler.js',[("'SavasJeti', 'Gemi56',","'SavasJeti', 'AskeriKamyon', 'Gemi56',")])
d('game.js',[("ZirhliArac: ['m', 6.2],","ZirhliArac: ['m', 6.2], AskeriKamyon: ['m', 7],"),
("HARITALAR.canakkale.ek.includes(n) && !sivilMi(n))","HARITALAR.canakkale.ek.includes(n) && !sivilMi(n) && n !== 'AskeriKamyon')"),
("hvAl: '","hvBom: 'Uçak: bomba', hvAl: '"),
])
