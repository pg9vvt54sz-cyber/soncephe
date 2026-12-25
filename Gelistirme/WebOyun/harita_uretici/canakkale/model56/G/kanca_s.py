V='/home/user/SonCephe_VPS/sunucu/'
def d(f,L):
    s=open(f).read()
    for a,b in L:
        if b in s: continue
        assert s.count(a)==1,(f,a,s.count(a)); s=s.replace(a,b)
    open(f,'w').write(s)
d(V+'hucum52.js',[("const { Heli } = require('./heli52.js');","const { Heli } = require('./heli52.js'), { Gemi } = require('./gemi56.js');"),
 ("+process.env.HUCUM_ILK || (M.OTO || 0) + rnd(...AY.ilk); }","+process.env.HUCUM_ILK || (M.OTO || 0) + rnd(...AY.ilk); this.gemi = new Gemi(this); /* topçu gemileri (sonra'dan sonra kurulur) */ }"),
 ("return { ...this.hk.bilgi(), ","return { ...this.hk.bilgi(), ...this.gemi.bilgi(), "),
 ("adim() { this.hk.adim(); const M","adim() { this.hk.adim(); this.gemi.adim(); const M")])
