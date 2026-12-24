V='/home/user/SonCephe_VPS/sunucu/'
def yama(f,L):
    s=open(f).read()
    for a,b in L:
        assert s.count(a)==1,(f,s.count(a),a[:90]); s=s.replace(a,b)
    open(f,'w').write(s)
yama(V+'can55.js',[("if (L.length) return [i, L[Math.random() * L.length | 0]]; }","if (L.length) { const Y = YATAK.map((_, b) => b).filter(b => D.has(i * 6 + b)), k = L.filter(b => Y.some(q => Math.abs(q - b) === 2)); /* çadırda biri varsa aynı sıradaki komşu yatak: birbirlerini görürler */ const Q = k.length ? k : L; return [i, Q[Math.random() * Q.length | 0]]; } }")])
yama(V+'hava51.js',[("b: a.t.top && a.topT ? Math.max(0, TOP.ara - (Date.now() - a.topT))","b: a.t.top && a.topT ? Math.max(0, TOP.ara * (q.rol === 'tankci' ? .85 : 1) - (Date.now() - a.topT))")])
