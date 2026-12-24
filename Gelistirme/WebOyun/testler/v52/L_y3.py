V='/home/user/SonCephe_VPS/sunucu/'
p=V+'buyukharita.js'; s=open(p).read()
def d(a,b,n=1):
    global s
    assert s.count(a)==n,(s.count(a),a[:100]); s=s.replace(a,b)
d("mNo[b.mat] ?? 0, b.cit ? 2 : 0);","mNo[b.mat] ?? 0, b.cit ? 2 : b.gec ? 1 : 0);")
d("for (const k of A.KOP) A.kopruKutu(k, it); }","for (const k of A.KOP) A.kopruKutu(k, it); for (const t of A.TUN) A.tunelKutu(t, it, 1); }")
d("const engelMi = i => { const j = i * 6; if (RAY[i]) return false; const t = taban((B[j] + B[j + 1]) / 2, (B[j + 2] + B[j + 3]) / 2);","// Tünelde yol ızgarası tepenin üstünü değil tünelin içini gösterir: duvarlar engeldir, botlar tepeye çıkmadan içinden geçer.\nconst engelMi = i => { const j = i * 6; if (RAY[i]) return false; const mx = (B[j] + B[j + 1]) / 2, mz = (B[j + 2] + B[j + 3]) / 2, tn = A.tunBul(mx, mz), t = tn && B[j + 4] < tn.m ? tn.y : taban(mx, mz);")
d("(h > 3 && A.egim(wx, wz) > 1.05)) {","(h > 3 && A.egim(wx, wz) > 1.05 && !A.tunBul(wx, wz))) {")
d("const taban = (x, z) => A.yer(x, z), suda","const taban = (x, z) => A.yer(x, z), tabanY = (x, z, y) => A.yerY(x, z, y), suda")
d("engel, suda, yer, taban, mat,","engel, suda, yer, taban, tabanY, mat,")
open(p,'w').write(s)
p=V+'mac.js'; s=open(p).read()
d("const yr = this.H.taban ? this.H.taban(n.x, n.z) : 0;","const yr = this.H.tabanY ? this.H.tabanY(n.x, n.z, n.y) : this.H.taban ? this.H.taban(n.x, n.z) : 0;")
open(p,'w').write(s)
