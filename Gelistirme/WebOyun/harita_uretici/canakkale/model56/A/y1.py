V='/home/user/SonCephe_VPS/sunucu/'
def d(f,L):
    s=open(f).read()
    for a,b in L:
        assert s.count(a)==1,(s.count(a),a[:70]); s=s.replace(a,b)
    open(f,'w').write(s)
d(V+'hava51.js',[
("r: 5, mg: 400 } };","r: 5, mg: 400 }, ...require('./arac56.js').HAVA /* karargâhtaki savaş uçağı */ };"),
("a.hzO < 11 && y > zem + 6)","a.hzO < (a.t.hzAz || 11) && y > zem + 6)"),
])
d(V+'mac.js',[
("HV = require('./hava51.js'),","HV = require('./hava51.js'), A56 = require('./arac56.js') /* karargâh araçları */,"),
("...HV.TIP };","...HV.TIP, ...A56.TUR };"),
("const ad = ARAC_T[ad0] ? ad0 : 'ZirhliArac'","const ad = ARAC_T[ad0] && !A56.TUR[ad0] ? ad0 : 'ZirhliArac'"),
("    HV.koy(this);\n","    HV.koy(this); A56.koy(this);\n"),
("HV.adim(this, dt)","HV.adim(this, dt), A56.adim(this, dt)"),
("    case 'fz': return","    case 'hb': return A56.bomba(this, u, m, now); // savaş uçağının bombası\n    case 'fz': return"),
("if (this.kale && !this.kale.binebilir(u, a)) return yok('kale');","if (!ic && a.kale && !this.kale?.binebilir(u, a)) return yok('kale'); /* karargâh el değişince içindeki kalır, yenisi binemez */"),
("aracHasar(a, n, by, tur) { if (!(a.can > 0)","aracHasar(a, n, by, tur) { if (!(a.can > 0) || a.kale && this.kale?.d === 0 /* kalkanın içinde */"),
("HV.muh(this, a, u); if (!s && m.g","HV.muh(this, a, u); if (a.t.bom && !s) A56.bomBil(this, a, u); if (!s && m.g"),
])
