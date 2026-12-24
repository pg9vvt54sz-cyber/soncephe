S='/tmp/claude-0/s/063057783081/scratchpad'; W=S+'/web/site/'; V='/home/user/SonCephe_VPS/sunucu/'
def yama(f,L):
    s=open(f).read()
    for a,b in L:
        assert s.count(a)==1,(f,s.count(a),a[:90]); s=s.replace(a,b)
    open(f,'w').write(s)
G=[("export const tohumla = t =>","// Çanakkale'de yalnız lazer nişangâh ve 6x çıkar (sürüm 55): öbür türler aynı yerde bunlara döner, sıra ve kimlikler değişmez. 8x yalnız yardım sandığındaki AWM'nin üstünde gelir\nexport const cnkDurbun = k => k === 'x3' || k === 'yan' ? 'holo' : k === 'x4' || k === 'x8' ? 'x6' : k;\nexport const tohumla = t =>"),
 ("id: 'gk' + l.id.slice(1) }); // 8x yalnız keskin nişancıya takılır: tüfeğin yanında durur\n","id: 'gk' + l.id.slice(1) }); // 8x yalnız keskin nişancıya takılır: tüfeğin yanında durur\n  if (cnk) for (const l of L) l.kind = cnkDurbun(l.kind);\n"),
 ("export const botDurbun = (no, silah) => { const r = tohumla(no * 7919 + 13)(); return r < .62 ? null : r < .78 || DURBUNSUZ.includes(silah) ? 'holo' : r < .93 ? 'x3' : 'x4'; };","export const botDurbun = (no, silah, cnk) => { const r = tohumla(no * 7919 + 13)(), k = r < .62 ? null : r < .78 || DURBUNSUZ.includes(silah) ? 'holo' : r < .93 ? 'x3' : 'x4'; return cnk ? cnkDurbun(k) : k; };"),
 ("['w_AWM', 1], ['m_AWM', 25], ['x8', 1], ['helmet1', 1]","['w_AWM', 1], ['m_AWM', 15], ['helmet1', 1]"),
 ("export function botIcerik(silah, R) {","export function botIcerik(silah, R, cnk) {"),
 ("L.push([R() < 0.7 ? 'helmet2' : 'helmet3', 1]); return L; }","L.push([R() < 0.7 ? 'helmet2' : 'helmet3', 1]); if (cnk) for (const q of L) q[0] = cnkDurbun(q[0]); return L; }")]
yama(W+'ganimet.js',G); yama(V+'ganimet.mjs',G)
B=[("// Çanakkale (2×2 km, 100 kişi, 30 dk): ilk alan 7:00'de rastgele bir yerde belirir, son alan 30:00'da kapanır","// Çanakkale (2×2 km, 100 kişi, ~33 dk): ilk alan 9:00'da rastgele bir yerde belirir, son alan 32:50'de kapanır (sürüm 55)"),
 ("ASAMA_CANAKKALE = [[420, 240, 620, 0.3], [740, 120, 410, 0.7], [950, 100, 265, 1.2], [1130, 90, 165, 2.2], [1300, 80, 95, 3.5], [1450, 65, 50, 5.5], [1590, 55, 22, 8.5], [1730, 70, 0.1, 12]]","ASAMA_CANAKKALE = [[540, 260, 620, 0.3], [880, 130, 410, 0.7], [1095, 110, 265, 1.2], [1280, 95, 165, 2.2], [1450, 85, 95, 3.5], [1600, 70, 50, 5.5], [1740, 60, 22, 8.5], [1890, 80, 0.1, 12]]")]
yama(W+'bolge.js',B); yama(V+'bolge.mjs',B)
yama(V+'buyukharita.js',[("tempo: [[0, 1], [300, .88], [600, .74], [900, .57], [1200, .39], [1500, .2], [1680, .08], [1800, .02]], dropSon: 1560, secim: 1, hucum: 1","tempo: [[0, 1], [360, .89], [720, .75], [1040, .58], [1360, .4], [1660, .21], [1840, .08], [1970, .02]], dropSon: 1720, secim: 1, hucum: 1")])
yama(W+'haritalar.js',[("kisa: '100 oyuncu · yaklaşık 30 dakika · siperler","kisa: '100 oyuncu · yaklaşık 33 dakika · siperler"),("acik: '2 × 2 km · 100 oyuncu · yaklaşık 30 dakika', img: 'img/harita_canakkale","acik: '2 × 2 km · 100 oyuncu · yaklaşık 33 dakika', img: 'img/harita_canakkale"),("bolge: 'canakkale' /* kendi 30 dakikalık takvimi */, secim: 1, hucum: 1, dropSon: 1560","bolge: 'canakkale' /* kendi 33 dakikalık takvimi */, secim: 1, hucum: 1, dropSon: 1720")])
yama(V+'mac.js',[("GAN.botIcerik(u.silah, GAN.tohumla((this.id % 1e9) * 31 + u.i * 7919))","GAN.botIcerik(u.silah, GAN.tohumla((this.id % 1e9) * 31 + u.i * 7919), this.hr === 'canakkale')"),
 ("u.silah && GAN.botDurbun(u.i)","u.silah && GAN.botDurbun(u.i, null, this.hr === 'canakkale')"),
 ("if (l.kind[0] === 'w') u.silahli = 1;","if (l.kind[0] === 'w') { u.silahli = 1; if (l.kind === 'w_AWM' && id[0] === 'h' && this.hr === 'canakkale') u.elde.set('x8', (u.elde.get('x8') || 0) + 1); /* yardım sandığındaki AWM 8x takılı gelir */ }")])
yama(W+'mac.js',[("const botDu = (i, g) => ANA.indexOf(botDurbun(i, g)) + 1;","let cnk55 = false /* Çanakkale: yalnız lazer ve 6x */; const botDu = (i, g) => ANA.indexOf(botDurbun(i, g, cnk55)) + 1;"),
 ("const k = GUN_ID[a] && botDurbun(i, GUN_ID[a]);","const k = GUN_ID[a] && botDurbun(i, GUN_ID[a], cnk55);"),
 ("tohumla((M.B.mi % 1e9) * 31 + i * 7919)))","tohumla((M.B.mi % 1e9) * 31 + i * 7919), cnk55))"),
 ("M.basla = () => { const B = M.B; M.KAMO = {};","M.basla = () => { const B = M.B; cnk55 = B.hr === 'canakkale'; M.KAMO = {};")])
