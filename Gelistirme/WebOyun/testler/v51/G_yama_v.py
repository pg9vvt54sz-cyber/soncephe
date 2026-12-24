V='/home/user/SonCephe_VPS/sunucu/'
def yama(f,L):
    s=open(f).read()
    for a,b in L:
        assert s.count(a)==1,(f,s.count(a),a[:90]); s=s.replace(a,b)
    open(f,'w').write(s)
yama(V+'mac.js',[
("const DN = require('./denetim.js'),","const KP = require('./kapi50.js'), DN = require('./denetim.js'),"),
("import('./bolge.mjs').then(m => { BLG = m; })]);","import('./bolge.mjs').then(m => { BLG = m; }), Promise.all([araziHazir, KP.hazir]).then(() => { if (ISIT) for (const h of HARITA) try { KP.sabit(h, haritaAl(h)); } catch (e) { console.error('kapılar hazırlanamadı:', h, e.message); } })]);"),
("this.kirmizi = this.blg ? new Kirmizi(this) : null; }","this.kirmizi = this.blg ? new Kirmizi(this) : null; this.kapi = KP.kapiKur(this); /* açılıp kapanan kapılar: bu maçın haritası kapıları da engel sayar (kapi50.js) */ }"),
("dolu: H.engel, X, Z, dis: H.dis","dolu: (H.duz || H).engel, X, Z, dis: H.dis"),
("mi: this.id, mod: this.mod,","mi: this.id, kp: this.kapi?.bilgi(), mod: this.mod,"),
("{ const j = this.H.sonIsin.i * 6, B = this.H.B,","{ const kb = this.H.sonIsin.kb, j = kb ? 0 : this.H.sonIsin.i * 6, B = kb || this.H.B,"),
("if (u.durum === 2 && ds >= 3) { u.durum = 3; } }","if (u.durum === 2 && ds >= 3) { u.durum = 3; } if (this.kapi && u.vh < 0) this.kapi.gecti(u, x0, z0); }"),
("    case 'dis': return this.dusBak(u, m, now);","    case 'dis': return this.dusBak(u, m, now);\n    case 'kapi': return this.kapi?.mesaj(u, m, now);"),
])
yama(V+'buyukharita.js',[("return { ad, buyuk: true,","return { ad, buyuk: true, evTarif: () => J.EV.map(M.evTarif),")])
yama(V+'bot.js',[("  const dx = hx - b.x, dz = hz - b.z, L = Math.hypot(dx, dz) || 1, v = hiz * b.hizC * dt,","  const kp = M.kapi; if (kp) { if (kp.bot(b, hx, hz)) { M.klip(b, b.silah ? 'Rifle_Hold' : 'Idle', .12); if (bak) b.yaw += aci(Math.atan2(hx - b.x, hz - b.z) - b.yaw) * Math.min(1, dt * 5); return L0; } const q = kp.dolan(b, hx, hz); if (q) { hx = q[0]; hz = q[1]; } } // kapı: kısa duraklama, aç, geç; açık kanadın ucundan dolaş\n  const dx = hx - b.x, dz = hz - b.z, L = Math.hypot(dx, dz) || 1, v = hiz * b.hizC * dt,")])
yama(V+'arena.js',[("    case 'dus': case 'izle':","    case 'kapi': return this.afaz === 'oyna' || this.afaz === 'don' ? super.mesaj(u, m, now) : undefined;\n    case 'dus': case 'izle':"),("  turBas() { const SN = this.AY.SN; this.tur++;","  turBas() { this.kapi?.sifirla(); const SN = this.AY.SN; this.tur++;")])
print('tamam')
