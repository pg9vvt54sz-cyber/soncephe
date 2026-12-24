S='/tmp/claude-0/s/063057783081/scratchpad'; W=S+'/web/site/'; V='/home/user/SonCephe_VPS/sunucu/'
def yama(f,L):
    s=open(f).read()
    for a,b in L:
        assert s.count(a)==1,(f,s.count(a),a[:90]); s=s.replace(a,b)
    open(f,'w').write(s)
yama(W+'game.js',[("if (d < 70) CESET.kare(u.rig, mt);","if (d < 70 && !(ben && C55.yatakta)) CESET.kare(u.rig, mt);")])
yama(W+'can55.js',[("get revirde() { return S.revirde; },","get revirde() { return S.revirde; }, get yatakta() { return S.revirde && S.H.has(ben()); }, topKat: () => S.rol.get(ben()) === 'tankci' ? .85 : 1, /* tankçı topu %15 hızlı doldurur (sunucu hava51.js) */")])
