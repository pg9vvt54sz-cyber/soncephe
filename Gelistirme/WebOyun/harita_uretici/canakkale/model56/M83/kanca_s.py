V='/home/user/SonCephe_VPS/sunucu/'
def d(f,L):
    s=open(f).read()
    for a,b in L:
        if b in s: continue
        assert s.count(a)==1,(f,a[:70],s.count(a)); s=s.replace(a,b)
    open(f,'w').write(s)
d(V+'hava51.js',[
("MGT = { ara: .085, serit: 120, dol: 4500, hasar: 26, arac: 26, don: 3.2 } /* Siper Tankının taramalısı: 120'lik şerit, bitince 4,5 sn yeni şerit (istemci top51.js MGT) */","MGT = { ara: .09, serit: 300, dol: 4500, hasar: 26, arac: 26, don: 4.2 } /* taramalı paletli araç (tarama83.js): saniyede 11 atış, 300'lük şerit, bitince 4,5 sn yeni şerit (istemci top51.js MGT ile aynı) */"),
("const icinde = (M, u) => u.vh >= 0 && u.kol < 2 && !!M.arac[u.vh]?.t.siper,","const icinde = (M, u) => u.vh >= 0 && !!M.arac[u.vh]?.t.siper && (u.kol < 2 || !!M.arac[u.vh].t.tar) /* taramalıda dört kişi de zırhın içindedir */,"),
("const topcu = (a, s) => a.t.siper ? s === 0 || s === 1 /*","const topcu = (a, s) => a.t.tar ? s === 1 /* taramalı: şoför yalnız sürer, yanındaki atar */ : a.t.siper ? s === 0 || s === 1 /*"),
("const s = a.nis && a.kol.includes(a.nis) ? a.nis : a.kol[1] || u;","const s = a.t.tar ? u : a.nis && a.kol.includes(a.nis) ? a.nis : a.kol[1] || u;"),
])
s=open(V+'mac.js').read(); i=s.index('SiperTankiMG: {'); j=s.index('siper: 1 }',i)+len('siper: 1 }'); es=s[i:j]; ye="SiperTankiMG: { k: [[.42, .07, 1.25], [-.33, 1.25, .48], [.45, .03, -1], [-.45, .03, -1]], can: 2400, hv: 17, mg: HV.MGT.serit, yuk: 2.6, ucu: 2.2, r: 3, siper: 1, tar: 1 }"
print(es)
if 'tar: 1' not in es:
    s=open(V+'mac.js').read(); assert s.count(es)==1; open(V+'mac.js','w').write(s.replace(es,ye))
