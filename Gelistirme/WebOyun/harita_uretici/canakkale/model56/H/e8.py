exec(open('/tmp/claude-0/s/063057783081/scratchpad/v56/H/kanca56.py').read().split("y(W+'kale56.js'")[0])
y(V+'denetim.js',[
("function siperden(H, u, x, y, z, now) { const SP = H.SP; if (!SP) return false; if (SP.siperde(u.x, u.z, u.y) && SP.R.h - u.y > 1.5) u.sipT = [now, u.x, u.y, u.z]; const s = u.sipT; if (!s) return false;",
 "// Süre, kabul edilen son derin konumun geldiği andan sayılır (ağ ya da telefon takılınca iletiler gecikir); birikip aynı anda gelen iletilerde ara adımlar (en çok .8 m) kanıt sayılır. Yoksa dürüst oyuncu merdivenin ortasından geri çekilip düşüyordu.\nfunction siperden(H, u, x, y, z, now) { const SP = H.SP; if (!SP) return false; const on = u.sipZ ?? now; u.sipZ = now; if (SP.siperde(u.x, u.z, u.y) && SP.R.h - u.y > 1.5) u.sipT = [Math.max(on, now - 1500), u.x, u.y, u.z, 0, y]; const s = u.sipT; if (!s) return false; if (Math.abs(y - (s[4] ? s[5] : s[2])) <= .8) s[4]++; else s[4] = -99; s[5] = y;"),
("if (now - s[0] >= (yk < 2 ? 160 : 250)) { u.sipT = null; return false; } return true; }","if (now - s[0] >= (yk < 2 ? 160 : 250) || s[4] >= 3) { u.sipT = null; return false; } return true; }"),
])
