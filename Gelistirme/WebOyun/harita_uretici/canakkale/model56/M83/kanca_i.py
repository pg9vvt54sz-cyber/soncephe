W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
def d(f,L):
    s=open(W+f).read(); n=0
    for a,b in L:
        if b in s and (a not in b or s.count(b)): continue
        assert s.count(a)==1,(f,a[:90],s.count(a)); s=s.replace(a,b); n+=1
    if n: open(W+f,'w').write(s)
    print(f,n)
d('haritalar.js',[("'AskeriKamyon', 'Gemi56',","'AskeriKamyon', 'ZirhliPaletli', 'Gemi56',")])
d('paketler.js',[("'AskeriKamyon', 'Gemi56',","'AskeriKamyon', 'ZirhliPaletli', 'Gemi56',")])
d('bellek.js',[("|Durbunler|SiperTanki)$/","|Durbunler|SiperTanki|ZirhliPaletli)$/")])
d('tank52.js',[
("import { YANGIN } from './ates55.js';","import { YANGIN } from './ates55.js'; import { MG83 } from './tarama83.js';"),
("// aynı gövde, kulesinde ikiz taramalı tüfek (sunucu: mac.js ARAC_T.SiperTankiMG, hava51.js MGT)","// taramalı paletli araç: sürüşü, sesi, tozu buradan; modeli, taramacısı ve kamerası tarama83.js (sunucu: mac.js ARAC_T.SiperTankiMG, hava51.js MGT)"),
("export const SIPER_TANKI_MG = { ...SIPER_TANKI, ad: 'Taramalı Siper Tankı', model: 'SiperTanki', mgT: 1 };","export const SIPER_TANKI_MG = { ...SIPER_TANKI, ...MG83 };"),
("const r = EN * .48, uc = BOY / 2 - r;","const r = (v.T.en || EN) * .48, uc = (v.T.boy || BOY) / 2 - r;"),
("const k = T.s[i] / ADIM; T.u[i]","const k = T.s[i] / (v.T.adim || ADIM); T.u[i]"),
("(T.s[i] / .38) % (PI * 2); }\n","(T.s[i] / .38) % (PI * 2); } if (v.T.mgT) A.mg.yuru(v);\n"),
("w(rst(-.08, .08), 1.5 - Math.sin(v.eg.zx) * -2.1, -2.1, _a);","v.T.mgT ? w(1.04 + rst(-.05, .05), .95 + Math.sin(v.eg.zx) * 3.2, -3.2, _a) : w(rst(-.08, .08), 1.5 - Math.sin(v.eg.zx) * -2.1, -2.1, _a);"),
("return !!v?.T.siper && C.aim()","return !!v?.T.siper && !v.T.mgT && C.aim()"),
("V.find(v => v.T.siper && v.pl &&","V.find(v => v.T.siper && !v.T.mgT && v.pl &&"),
("  K.birak = () => { gizle(); durbun(false); };","  K.yarikAg = () => { const o = new THREE.Mesh(yarik(), icM()); o.frustumCulled = false; return o; }; // taramalının şoförü de aynı yarıktan bakar (tarama83.js)\n  K.birak = () => { gizle(); durbun(false); };"),
])
d('top51.js',[
("SiperTankiMG: 120 }, MGT = { ara: .085, serit: 120, dol: 4500, don: 3.2, kal: 1.8, alt: -.22, ust: .55 }; // MGT: Siper Tankının taramalısı (sunucu hava51.js MGT ile aynı)","SiperTankiMG: 300 }, MGT = { ara: .09, serit: 300, dol: 4500, don: 4.2, kal: 3, alt: -.22, ust: .55 }; // MGT: taramalı paletli araç (sunucu hava51.js MGT ile aynı; görüntüsü tarama83.js)"),
("const ciz = v => { const t = v.tu; if (!t?.G) return;","const ciz = v => { const t = v.tu; if (!t?.G) return; if (v.T.mgT) return A.mg.ciz(v);"),
("return v.T.siper ? s < 2 /* süren de yanındaki de atar */","return v.T.mgT ? s === 1 /* taramalı: şoför yalnız sürer */ : v.T.siper ? s < 2 /* süren de yanındaki de atar */"),
("s = o.clone().addScaledVector(d, t); C.alev(o, d, ''); C.tracer(o, s); mgSes(o, 0);","s = o.clone().addScaledVector(d, t); if (v?.T.mgT) { C.alev(o, d, 'M249', 2.2); A.mg.tepme(v); } else C.alev(o, d, ''); C.tracer(o, s); mgSes(o, 0);"),
("C.alev(o, d, ''); C.tracer(o, son); mgSes(o, 1); C.sars(.035, .08);","if (v.T.mgT) { C.alev(o, d, 'M249', 2.2); A.mg.tepme(v); } else C.alev(o, d, ''); C.tracer(o, son); mgSes(o, 1); C.sars(.035, .08);"),
("H.classList.toggle('on', ac); } if (!ac) return; const t","H.classList.toggle('on', ac); } A.mg.kutu(v, ac, MGT); if (!ac) return; if (v.T.mgT) { if (!(v.muB > performance.now()) && azN(v) <= 0) { v.muN = MGT.serit; if (dolduS) { dolduS = 0; play('surgu', v.pos, .7, .8, 20); } } return; } const t"),
("else if (v.T.mgT) { const kal = Math.max(0, (v.muB || 0) - t); if (!kal && azN(v) <= 0) { v.muN = MGT.serit; if (dolduS) { dolduS = 0; play('surgu', v.pos, .7, .8, 20); } } k = kal ? 1 - kal / MGT.dol : azN(v) / MGT.serit; yaz('e', tE, kal ? `ŞERİT DEĞİŞİYOR ${(kal / 1000).toFixed(1).replace('.', ',')} sn` : ''); } else {","else {"),
("`${top ? 'TOP' : v.T.mgT ? 'TARAMALI' : 'MAKİNELİ'} ${azN(v)}`","`${top ? 'TOP' : 'MAKİNELİ'} ${azN(v)}`"),
("be.T.mgT ? nisanMgK(be, dt) : nisanMg(be);","be.T.mgT ? A.mg.nisan(be, dt, N, MGT, MG.menzil) : nisanMg(be);"),
])
s=open(W+'top51.js').read(); i=s.find("  // Siper Tankının taramalısı: kule hızlı döner")
if i>0: j=s.index('\n',s.index('\n',i)+1)+1; assert 'function nisanMgK' in s[i:j]; open(W+'top51.js','w').write(s[:i]+s[j:]); print('nisanMgK çıktı')
d('arac.js',[
("TNK = A.tank = tankKur(A, C, X51),","TNK = A.tank = tankKur(A, C, X51), MGN = A.mg = taramaKur(A, C, X51),"),
("if (T.siper) { TNK.kur(this, h); TP.kur(this, h);","if (T.siper) { (T.mgT ? MGN : TNK).kur(this, h); TP.kur(this, h);"),
("(!!u.vehicle.T.hava || u.koltuk === 1 && TP.topMu(u.vehicle))","(!!u.vehicle.T.hava || !!u.vehicle.T.mgT || u.koltuk === 1 && TP.topMu(u.vehicle))"),
("A.poz = (u, dt, yaw, pitch, ayrinti = true) => { const v","A.poz = (u, dt, yaw, pitch, ayrinti = true) => { if (MGN.nis(u)) return MGN.poz(u, dt); u.cikS = 0; const v"),
("A.eller = (u, dt, ayrinti = true) => { const v","A.eller = (u, dt, ayrinti = true) => { if (MGN.nis(u)) { saydir(u.rig, false); return MGN.eller(u, dt, ayrinti); } const v"),
("A.gorunur = u => { const v","A.gorunur = u => { if (MGN.nis(u)) return true; const v"),
("A.sonYaw = null; q.rig.play('Vehicle_Driver', .2); return true; } if (A.sofor(q)","A.sonYaw = null; q.rig.play(MGN.nis(q) ? 'Rifle_Hold' : 'Vehicle_Driver', .2); return true; } if (A.sofor(q)"),
("A.kamera = (dt, ads) => { if (p().vehicle.T.siper && TNK","A.kamera = (dt, ads) => { if (MGN.kamera(dt, basGizle)) return true; if (p().vehicle.T.siper && !p().vehicle.T.mgT && TNK"),
("!!v?.T.siper && (q.koltuk || 0) < 2);","!!v?.T.siper && (v.T.mgT ? q.koltuk === 1 : (q.koltuk || 0) < 2));"),
("msg(TNK.ipucu(s, tel, v.T.mgT), 3.6)","msg((v.T.mgT ? MGN : TNK).ipucu(s, tel), 3.6)"),
("msg(s === 1 && (TP.topMu(v)","msg(s === 1 && v.T.mgT ? 'Taramalının başındasın' : s === 1 && (TP.topMu(v)"),
("if (v.T.siper) TNK.lod(v,","if (v.T.siper) (v.T.mgT ? MGN : TNK).lod(v,"),
("if (v.T.siper) TNK.hasarli(v, dt);","if (v.T.siper) (v.T.mgT ? MGN : TNK).hasarli(v, dt);"),
("TNK.guncelle(dt); A.say","TNK.guncelle(dt); MGN.guncelle(dt); A.say"),
("if (sonV && !v) { sonV.iceri?.(false); TNK.birak();","if (sonV && !v) { sonV.iceri?.(false); TNK.birak(); MGN.birak(sonV);"),
("if (t0 <= t1 && t0 < bt && t0 > 0) { bt = t0; bv = v; } }","if (t0 <= t1 && t0 < bt && t0 > 0) { bt = t0; bv = v; } if (v.T.mgT) { const k = MGN.isin(v, L, D, bt); if (k < bt) { bt = k; bv = v; } } }"),
])
s=open(W+'arac.js').read(); L=s.split('\n'); i=[k for k,l in enumerate(L) if "from './tank52.js'" in l]; assert len(i)==1
if 'tarama83' not in s: L[i[0]]+=" import { taramaKur } from './tarama83.js';"; open(W+'arac.js','w').write('\n'.join(L)); print('import')
d('game.js',[
("function rayUnit(u, origin, dir, best) { if (u !== player","function rayUnit(u, origin, dir, best) { if (u.vehicle?.T.mgT && !u.vehicle.bozuk) return null; /* taramalıdakini zırh korur: mermi araca değer (tarama83.js) */ if (u !== player"),
("return (firing ? (fp ? sx.fppOmuz : sx.tppOmuz) : (fp ? sx.fpp : sx.tpp)) / 100; }","return (firing ? (fp ? sx.fppOmuz : sx.tppOmuz) : (fp ? sx.fpp : sx.tpp)) / 100 * (player?.vehicle ? ARAC.mg.duyar() : 1); }"),
])
