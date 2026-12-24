S='/tmp/claude-0/s/063057783081/scratchpad'; W=S+'/web/site/'; V='/home/user/SonCephe_VPS/sunucu/'
def yama(f,L):
    s=open(f).read()
    for a,b in L:
        assert s.count(a)==1,(f,s.count(a),a[:90]); s=s.replace(a,b)
    open(f,'w').write(s)
yama(V+'hava51.js',[("< TOP.ara * .93) return muh(M, a, u);","< TOP.ara * .93 * (u.rol === 'tankci' ? .85 : 1)) return muh(M, a, u); /* tankçı topu %15 hızlı doldurur (can55.js) */")])
yama(W+'top51.js',[("v.muB = t + TOP.ara;","v.muB = t + TOP.ara * (C.topKat?.() ?? 1) /* tankçı rolü: %15 hızlı (can55.js) */;")])
yama(W+'game.js',[("const ARAC = aracKur({ iyiles:","const ARAC = aracKur({ topKat: () => C55.topKat(), iyiles:")])
