import re,os
W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'; V='/home/user/SonCephe_VPS/sunucu/'
def d(f,L):
    s=open(f).read()
    for a,b in L:
        assert s.count(a)==1,(f,s.count(a),a[:100]); s=s.replace(a,b)
    open(f,'w').write(s)
def kes(s,a,b,y=''): i=s.index(a); j=s.index(b,i); return s[:i]+y+s[j:]
# hucum52 istemci
s=open(W+'hucum52.js').read()
s=s.replace("import { heliKur } from './heli52.js';\n","").replace("import { heliKur } from './heli52.js'; ","").replace(" import { gemiKur } from './gemi56.js';","")
s=kes(s,"K.heli = heliKur(","let iz = null, tp = null")
s=s.replace(" K.heli.guncelle(dt); K.gemi.guncelle(dt);","").replace("  K.heliYer = () => K.heli.yer(); // omuz füzesinin kilit çerçevesi için\n","").replace("K.heli.harita(g, tx, tz, b, mm); if (C.acik()) K.gemi.harita(g, tx, tz, b, mm); ","").replace(" K.heli.isindir(g); K.gemi.isindir(g);","").replace("K.heli.temizle(); K.gemi.temizle(); ","")
assert 'heli' not in s.replace('heliVur',''),re.findall('.{40}heli.{40}',s)
assert 'gemi' not in s; open(W+'hucum52.js','w').write(s)
s=open(W+'mac.js').read(); s=s.replace(" if (B.hl) C.HUCUM.heli.ac(B.hl, B.hly); if (B.gm) C.HUCUM.gemi.ac(B.gm, B.gmy);","")
i=s.index(" hl(m) { C.HUCUM.heli.ac"); j=s.index(" kask55(m)",i); print('CIKAN',s[i:j]); s=s[:i]+s[j:]; assert '.heli.' not in s and '.gemi.' not in s; open(W+'mac.js','w').write(s)
d(W+'telsiz56.js',[(" gemi: [3, 3, 6],",""),(" heli: [2, 2, 8],","")])
d(W+'fuzeatar52.js',[("if (h === 'heli') { const q = C.HUCUM()?.heliYer?.(); return q ? v.set(q.x, q.y, q.z) : null; } ",""),(" if (hedefYer('heli', _a)) bak('heli', _a.clone());","")])
s=open(V+'fuzeatar52.js').read()
s=kes(s,"const heli = M =>","\n","").replace("if (h === 'heli') { const q = heli(M); return q && { x: q.x, y: q.y, z: q.z }; } ","").replace("m.h === 'heli' || Number.isInteger(m.h)","Number.isInteger(m.h)").replace(" heli: 1400,","").replace("\n  if (hv) (M.hc || M.hucum).heliVur?.(FZ.heli, by); }"," }")
s=kes(s,"      const h = heli(M); if (h) {","\n"); open(V+'fuzeatar52.js','w').write(s); print(re.findall('.{60}heli.{40}|.{60}\\bhv\\b.{40}',s))
d(W+'haritalar.js',[("'ZirhliPaletli', 'Gemi56',","'ZirhliPaletli',")]); d(W+'paketler.js',[("'ZirhliPaletli', 'Gemi56',","'ZirhliPaletli',")]); 
s=open(W+'boyut.js').read(); s=re.sub(r'"Gemi56":\d+,','',s); open(W+'boyut.js','w').write(s)
# oyun
d(W+'game.js',[(", ...(haritaBilgi().hucum ? [['gmi', 'Topçu gemisi']] : [])",""),
 ("p.z = clamp(p.z, -HALFZ + 1, HALFZ - 1); } // BEK_Z","p.z = clamp(p.z, -HALFZ + 1, HALFZ - 1); if (buyukH && skip !== 'hava' && !(skip?.T?.jet && skip.havada) && SEHIR.icte(p) && player && (p === player.pos || skip && skip === player.vehicle)) sinirYaz(); } // BEK_Z"),
 ("if (p.chute) collide(p.pos, 0.45, p.pos.y);","if (p.chute) collide(p.pos, 0.45, p.pos.y, 'hava');"),
 ("-HALFZ + 3, HALFZ - 3);\n    const fren","-HALFZ + 3, HALFZ - 3); if (buyukH && p.pos.z < BEK_Z) sinirCek(p, alt, dt);\n    const fren"),
 ("(x, z) => SEHIR.al(x, z) > .5 : null","(x, z) => SEHIR.kara(x, z) : null"),
 ("  boxTop: (x, z, y) => boxTopAt(x, z, y), sinir: () => [HALF, HALFZ],","  boxTop: (x, z, y) => boxTopAt(x, z, y), sinir: () => [HALF, HALFZ], disari: (x, z) => buyukH && z < BEK_Z ? SEHIR.sinir(x, z) : -1e3,"),
 ("disarda: (x, z) => Math.abs(x) > HALF - 1.5","disarda: (x, z) => buyukH && z < BEK_Z && SEHIR.sinir(x, z) > 0 || Math.abs(x) > HALF - 1.5"),
])
s=open(W+'game.js').read(); a="function collide("; assert s.count(a)==1
s=s.replace(a,"""// harita sınırı (sürüm 64): ötesine geçilmez. Havadaki oyuncu yere inene kadar içeri çekilir; içeriden dışarı süzülemez.
let sinirT = 0; const sinirYaz = () => { const t = performance.now(); if (t < sinirT || state !== 'game') return; sinirT = t + 4000; msg('Harita sınırı', 1.4); };
function sinirCek(p, alt, dt) { const d = SEHIR.sinir(p.pos.x, p.pos.z) + 8; if (d <= 0) return; const q = _snr.copy(p.pos); if (!SEHIR.icte(q)) { q.x -= p.av.x * .5; q.z -= p.av.z * .5; } const x = q.x - p.pos.x, z = q.z - p.pos.z, l = Math.hypot(x, z) || 1, sn = Math.max(.6, alt / Math.max(4, -p.vel.y) * .65), dis = Math.max(0, -(p.av.x * x + p.av.z * z) / l), y = Math.min(d, (d / sn + dis) * dt); p.pos.x += x / l * y; p.pos.z += z / l * y; if (dis > 3 && d < 60) sinirYaz(); }
const _snr = new THREE.Vector3();
"""+a); open(W+'game.js','w').write(s)
s=open(W+'buyuk.js').read(); s=s.replace("M.icte = p =>","M.kara = (x, z) => A?.SN ? A.SN.u(x, z) < -14 : M.al(x, z) > .5; M.icte = p =>",1); open(W+'buyuk.js','w').write(s)
# hava araçları
d(W+'hava51.js',[("m = JET.ark; if (!v.havada || Math.abs(x) < X0 - m && Math.abs(z) < Z0 - m) return;","m = JET.ark, sd = C.disari?.(x, z) ?? -1e3; if (!v.havada || sd < 0 && Math.abs(x) < X0 - m && Math.abs(z) < Z0 - m) return;"),
 ("|| Math.abs(z) > Z0 - m && z * c > 0; if (!dis) return;","|| Math.abs(z) > Z0 - m && z * c > 0 || sd >= 0 && C.disari(x + s * 30, z + c * 30) > sd - 12; if (!dis) return;")])
# zemin: deniz yerine düz, boş toprak
s=open(W+'zemin52.js').read()
s=s.replace("Çanakkale zemini ve denizi (sürüm 52)","Çanakkale zemini (sürüm 52; deniz sürüm 64'te kaldırıldı)").replace("// Deniz 500 metre çizim sınırına takılmaz: haritanın kaba arazisi ve denizi kendi derinlik aralığında önce çizilir","// Uzak kara 500 metre çizim sınırına takılmaz: haritanın kaba arazisi ve çevresindeki boş düzlük kendi derinlik aralığında önce çizilir")
s=s.replace(", dal: 'z52_dalga.webp' }"," }").replace("t.colorSpace = k === 'dal' ? THREE.NoColorSpace : THREE.SRGBColorSpace;","t.colorSpace = THREE.SRGBColorSpace;")
s=kes(s,"  // su derinliği: 8 m'lik","  const U = { uMac")
s=s.replace("gb=ton>.34||vW.y<3.6;","gb=ton>.34;").replace(" (kumsalda ve kazılmış yerde ikisi de gerekir)"," (kazılmış yerde ikisi de gerekir)")
s=kes(s,"if(vW.y<3.4){ float ku","c*=.78+.50*")
s=kes(s,"  // ------------------------------------------------------------ deniz:","  // ------------------------------------------------------------ uzak katman",
"""  // ------------------------------------------------------------ harita dışı: haritanın kenar yüksekliğinde (0,6 m) boş toprak halka; geçilmez, üstünde hiçbir şey yoktur
  const DUZ = .6, halka = (dis, boy) => { const ic = W / 2 - 1, P = [], Q = [], I = []; for (const [x0, x1, z0, z1] of [[-dis, dis, -dis, -ic], [-dis, dis, ic, dis], [-dis, -ic, -ic, ic], [ic, dis, -ic, ic]]) { const a = Math.max(1, Math.ceil((x1 - x0) / boy)), b = Math.max(1, Math.ceil((z1 - z0) / boy)), k = P.length / 3; for (let j = 0; j <= b; j++) for (let i = 0; i <= a; i++) { P.push(x0 + (x1 - x0) * i / a, DUZ - .02, z0 + (z1 - z0) * j / b); Q.push(0, 1, 0); } for (let j = 0; j < b; j++) for (let i = 0; i < a; i++) { const q = k + j * (a + 1) + i; I.push(q, q + a + 1, q + 1, q + 1, q + a + 1, q + a + 2); } } const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(P, 3)); g.setAttribute('normal', new THREE.Float32BufferAttribute(Q, 3)); g.setIndex(I); return g; };
  const dis = new THREE.Mesh(halka(W / 2 + 620, 210), araziMat(false)); dis.matrixAutoUpdate = false; dis.receiveShadow = false;

""")
s=s.replace(" if (Math.max(P[a * 3 + 1], P[a * 3 + 4], P[(a + n) * 3 + 1], P[(a + n) * 3 + 4]) < -1.5) continue;","")
s=s.replace("su = new THREE.Mesh(new THREE.PlaneGeometry(UZ * 1.9, UZ * 1.9, 8, 8).rotateX(-Math.PI / 2), suMat(true))","su = new THREE.Mesh(halka(UZ * .7, 5200), ar.material)")
i=s.index("  return { U, uKes, mac, der,"); print(s[i:])
s=s.replace("return { U, uKes, mac, der, araziMat: () => araziMat(false), deniz, uzak,","return { U, uKes, mac, araziMat: () => araziMat(false), deniz: dis, uzak,").replace("[deniz, ...uzak.children]","[dis, ...uzak.children]").replace(" der.dispose();","")
s=re.sub(r"\n    guncelle\(dt, isik\) \{[^\n]*\},","\n    guncelle() {},",s); s=re.sub(r"\nconst uk = new THREE\.Color[^\n]*","",s)
for k in ('uDal','uDer','suMat','SU.','deniz.'): assert k not in s,k
open(W+'zemin52.js','w').write(s)
# ufuk: her yönde alçak dağ sırası
d(W+'gok52.js',[("w1 = max(s1, s2); // karşı kıyı güneşin iki yanında; güneşin altı açık deniz","w1 = max(max(s1, s2), .42); // her yönde uzak dağ sırası; güneşin iki yanında daha yüksek"),("karşı kıyının dağları","uzak dağ sırası")])
