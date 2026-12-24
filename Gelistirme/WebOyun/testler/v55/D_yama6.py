S='/tmp/claude-0/s/063057783081/scratchpad'; W=S+'/web/site/'; V='/home/user/SonCephe_VPS/sunucu/'
def yama(f,L):
    s=open(f).read()
    for a,b in L:
        assert s.count(a)==1,(f,s.count(a),a[:90]); s=s.replace(a,b)
    open(f,'w').write(s)
yama(V+'can55.js',[("Çanakkale: iki doğma hakkı,","Çanakkale: bir kez canlanma hakkı,"),("const HAK = 2,","const HAK = 1,")])
yama(W+'can55.js',[
 ("S.hak = S.acik ? 2 : 0;","S.hak = S.acik ? 1 : 0;"),
 ("n > 0 ? `Kalan doğma hakkın: ${n}` : 'Son canın: bir daha vurulursan elenirsin'","n > 0 ? 'Bir kez canlanma hakkın var' : 'Son canın: bir daha düşersen elenirsin'"),
 ("if (B.al && !B.cnt && m.n < 2)","if (B.al && !B.cnt && m.n < 1)"),
 ("C.msg(hakYazi(S.hak), 3);","C.msg(S.kapali || S.hak > 0 ? hakYazi(S.hak) : 'Son canın! Yeniden canlanma hakkın kalmadı', 3.5);")])
f=S+'/v55/t/can_sunucu.cjs'
yama(f,[
 ("K('başta iki hak', a.can55 === 2 && b.can55 === 2);","K('başta bir hak', a.can55 === 1 && b.can55 === 1);"),
 ("!b.sonuc, [b.al, b.can55]); K('öldüren puan alır'","!b.sonuc, [b.al, b.can55]); K('öldüren puan alır'"),
 ("!M.takim[1].bitti && b.can55 === 1 &&","!M.takim[1].bitti && b.can55 === 0 &&"),
 ("rv.b < 6 && rv.n === 1, rv)","rv.b < 6 && rv.n === 0, rv)"),
 ("M.durumAl(b, pk(900, 5, 900, 2), T += 40); K('atlar;","M.durumAl(b, pk(b.x, b.y, b.z, 2), T += 40); K('atlar;"),
 ("""    oldur(M, b, a); K('ikinci ölüm: hak 0, revir', b.can55 === 0 && !!b.rv55 && a.kills === 3); M.mesaj(b, { k: 'sn', L: [['med', 1]] }, T); K('ikinci sandık ayrı', new Set(M.sandiklar.map(s => s[0])).size === M.sandiklar.length && M.sandiklar.length === 2, M.sandiklar.map(s => s[0])); K('sandıkta yalnız elindeki', son(a, 'sn').s[5][0][1] === 1);
    b.conn = null; git(M, 40); K('kopuk oyuncu da indirilir', b.al === 1 && b.durum === 3 && !b.uc55, [b.durum, b.uc55]); K('atlamayan c de indirildi', c.durum === 3, c.durum); oldur(M, b, a); K('üçüncü ölüm: elendi', !b.al && !b.rv55 && M.takim[1].bitti && a.kills === 4 && !!b.sonuc, [b.rv55]); K('aynı kişiden 3 puan', a.ol.filter(g => g === b.gid).length === 3, a.ol);
""","""    c.conn = null; git(M, 40); K('kopuk oyuncu da indirilir', c.al === 1 && c.durum === 3 && !c.uc55, [c.durum, c.uc55]); M.hasar(b, 100, a, 'mermi'); K('ikinci ölüm: bayılmadan elendi', !b.al && !b.dn && !b.rv55 && M.takim[1].bitti && a.kills === 3 && !!b.sonuc, [b.rv55, a.kills]); K('aynı kişiden 2 puan', a.ol.filter(g => g === b.gid).length === 2, a.ol); M.mesaj(b, { k: 'sn', L: [['med', 1]] }, T); K('ikinci sandık ayrı', new Set(M.sandiklar.map(s => s[0])).size === M.sandiklar.length && M.sandiklar.length === 2, M.sandiklar.map(s => s[0])); K('sandıkta yalnız elindeki', son(a, 'sn').s[5][0][1] === 1);
    c.can55 = 1;
"""),
 ("c55.hak === 2, son(h","c55.hak === 1, son(h"),
 ("{ const t1 = D0(), [M, ...U] = kur('canakkale', [4, 4, 4], 'manga', 1);","{ const t1 = D0(), [M, ...U] = kur('canakkale', [4, 4, 4], 'manga', 1); K('52 kişi, 13 takım', M.birim.length === 52 && M.takim.length === 13, [M.birim.length, M.takim.length]); for (const [m, n] of [['tekli', 52], ['ikili', 26]]) { const [Q] = kur('canakkale', [MODN[m]], m, 1); K(m + ' ' + n + ' takım', Q.takim.length === n && Q.birim.length === 52, [Q.takim.length]); }"),
 ("  const D0 = Date.now; let T","  const MODN = { tekli: 1, ikili: 2 }, D0 = Date.now; let T"),
 ("100 kişilik maç kendiliğinden","52 kişilik maç kendiliğinden")])
