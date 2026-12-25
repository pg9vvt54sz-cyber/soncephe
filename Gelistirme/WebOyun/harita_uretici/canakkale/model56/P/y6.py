import shutil
def yama(d,L):
    s=open(d).read()
    for a,b in L: assert s.count(a)==1,(d,s.count(a),a[:80]); s=s.replace(a,b)
    open(d,'w').write(s)
yama('profilsalon.js',[
("const G = { x: 0, y: 0, w: 1815, h: 866, t: 0, kay: 0, ist: 0 };","const G = { x: 0, y: 0, w: 1815, h: 866, t: 0, kay: 0, ist: 0, kart: 0 }, yx = i => { const Y = YER_S[i], x = Y.X + Y.n * G.t; return i === 3 && G.kart ? Math.min(x, G.x + G.kart * G.h / EK.H - 14 - (A?.S[3].en || Y.W) / 2 * (1 - .14 * G.t)) : x; }; // yx: silahın yatay yeri (sağ üstteki, karta değmez)"),
("a.t.position.copy(nokta(Y.X + Y.n * G.t, Y.Y, Y.D))","a.t.position.copy(nokta(yx(i), Y.Y, Y.D))"),
("const p = yer(Y.g[0] + Y.n * G.t, Y.g[1]);","const p = yer(Y.g[0] + Y.n * G.t, Y.g[1]);"),
("x = (Y.X + Y.n * G.t - A.P.x) * u, y = (Y.Y - A.P.y) * u;","x = (yx(i) - A.P.x) * u, y = (Y.Y - A.P.y) * u;"),
("function olcul() { gorus();","function olcul(kart) { if (kart) G.kart = kart; gorus();"),
("sinir(L / .9, .80, 1.12), Y.W * L * 1.5)","sinir(L / .9, .84, 1.12) * 1.06, Y.W * L * 1.55)"),
(".set(L * s * .59, Math.max(H * s * .62, L * s * .17), .030 * Y.D / 4, id ? .95 : .55)",".set(L * s * .57, Math.max(H * s * .60, L * s * .16), .026 * Y.D / 4, id ? .85 : .4)"),
("? .95 : .55) - b.w)","? .85 : .4) - b.w)"),
("opacity: .62, depthWrite","opacity: .54, depthWrite"),
("async ac(V) { gorus();","async ac(V, kart) { if (kart) G.kart = kart; gorus();")])
yama('profil50.js',[("const u = sal()?.olcul() || EK.H / 866; el.style.setProperty('--u', u.toFixed(4) + 'px'); return u; };","const u0 = sal()?.olcul() || EK.H / 866; el.style.setProperty('--u', u0.toFixed(4) + 'px'); const k = q('.gKart'); if (k) sal()?.olcul(k.offsetLeft); return u0; };"),
("yaz(); sal()?.ac(dizi())?.catch?.(() => {}); olc(); cek(); }","yaz(); olc(); sal()?.ac(dizi())?.catch?.(() => {}); cek(); }")])
for f in ('profilsalon.js','profil50.js','stil50prof.css'): shutil.copyfile(f,'/tmp/claude-0/s/063057783081/scratchpad/web/site/'+f)
