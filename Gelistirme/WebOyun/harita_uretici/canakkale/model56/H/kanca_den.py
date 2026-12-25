exec(open('/tmp/claude-0/s/063057783081/scratchpad/v56/H/kanca56.py').read().split("y(W+'kale56.js'")[0])
y('/home/user/SonCephe_VPS/sunucu/denetim.js',[
("module.exports = { kafaMi, cikis, bicak, dikey };","""// Siperden çıkış (sürüm 55): duvara tutunup tırmanmak 1,2 sn'den uzun sürer. Derin siper tabanından kenara, neredeyse yana gitmeden .3 sn'den kısa sürede "ışınlanan" konum kabul edilmez. Rampa ve merdiven etkilenmez.
function siperden(H, u, x, y, z, now) { const SP = H.SP; if (!SP) return false; if (SP.siperde(u.x, u.z, u.y) && SP.R.h - u.y > 1.5) u.sipT = [now, u.x, u.y, u.z]; const s = u.sipT; if (!s) return false; if (now - s[0] > 1500) { u.sipT = null; return false; }
  if (y - s[2] < 1.6 || SP.siperde(x, z, y) || Math.hypot(x - s[1], z - s[3]) > 2.6) return false; if ((u.sipB ??= now) && now - s[0] >= 300) { u.sipT = null; return false; } return true; }
module.exports = { kafaMi, cikis, bicak, dikey, siperden };"""),
])
s=open('/home/user/SonCephe_VPS/sunucu/denetim.js').read().replace("if ((u.sipB ??= now) && now - s[0] >= 300)","if (now - s[0] >= 300)");open('/home/user/SonCephe_VPS/sunucu/denetim.js','w').write(s)
y('/home/user/SonCephe_VPS/sunucu/mac.js',[("DN.dikey(this.H, u, x, y, z, yuk, gec, sur) ||","DN.dikey(this.H, u, x, y, z, yuk, gec, sur) || !ar && u.durum === 3 && DN.siperden(this.H, u, x, y, z, now) ||")])
