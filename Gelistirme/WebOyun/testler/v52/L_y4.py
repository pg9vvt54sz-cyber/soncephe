V='/home/user/SonCephe_VPS/sunucu/'
p=V+'buyukharita.js'; s=open(p).read()
def d(a,b,n=1):
    global s
    assert s.count(a)==n,(s.count(a),a[:100]); s=s.replace(a,b)
d("ENG[i] = 1; if (A.kopruY(mx, mz) > -90) continue;","ENG[i] = 1; if (A.kopruY(mx, mz) > -90) continue; { const t = A.tunBul(mx, mz); if (t && A.tunYan(t, mx, mz) < t.g) continue; } /* tünel siperlerinin yanından geçilir: 4 metrelik kaba ızgarayı kapatmaz */")
open(p,'w').write(s)
