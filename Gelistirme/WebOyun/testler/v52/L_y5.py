p='/tmp/claude-0/s/063057783081/scratchpad/v52/t/tunel51_pisir.mjs'; s=open(p).read()
i=s.index("zik = [["); j=s.index("J.TUN.at(-1).S = R0;")
s=s[:i]+"""zik = kucuk ? [[.2, -1, 'hurda'], [.5, 1, 'kum'], [.78, -1, 'hurda']] : [[.14, -1, 'hurda'], [.33, 1, 'hurda'], [.52, -1, 'kum'], [.7, 1, 'hurda'], [.87, -1, 'kum']]; // engeller sırayla iki yanda: karşı şerit araca hep açık kalır
    for (const [t, yn, tip] of zik) { const s = a + U * t; if (tip === 'hurda') { ek('hurda', s, yn * (g - 2.1), .25 * yn + (kar(s | 0, c, 5) - .5) * .5); ek('bar', s + 5.6, yn * (g - 1.9), PI2 + .1 * yn); } else { ek('kum', s, yn * (g - 2), PI2); ek('san', s - 2.6, yn * (g - 1.2), .3); ek('san', s - 3.8, yn * (g - 1.35), .1); ek('varil', s + 1.6, yn * (g - .9)); ek('varil', s + 2.2, yn * (g - 1.3)); } } ek('varil', a + U * .6, -g + 1.2); ek('varil', a + U * .6 + .7, -g + 1.4); ek('san', a + U * .42, g - 1.2, .2); """+s[j:]
open(p,'w').write(s)
p='/home/user/SonCephe_VPS/sunucu/buyukharita.js'; s=open(p).read()
def d(a,b,n=1):
    global s
    assert s.count(a)==n,(s.count(a),a[:100]); s=s.replace(a,b)
d("Y = q.yol.slice(0, 64).map(([i, j]) => [(ox + i + .5) * KS - X, (oz + j + .5) * KS - Z]);","Y = q.yol.slice(0, 64).map(([i, j]) => tunOrta((ox + i + .5) * KS - X, (oz + j + .5) * KS - Z));")
d("// Kısa mesafe: ince pencere.","const tunOrta = (x, z) => { const t = A.tunBul(x, z); return t ? t.yx ? [x, t.c] : [t.c, z] : [x, z]; }; // tünelde kaba yol orta çizgiden gider (siperler kenardadır)\n// Kısa mesafe: ince pencere.")
open(p,'w').write(s)
