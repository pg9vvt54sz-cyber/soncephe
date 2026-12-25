import re,os,shutil
W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'; V='/home/user/SonCephe_VPS/sunucu/'
def d(f,L,n=1):
    s=open(f).read()
    for a,b in L:
        assert s.count(a)==n,(f,s.count(a),a[:90]); s=s.replace(a,b)
    open(f,'w').write(s)
# ---- arazi: deniz yok; harita eski kıyının 14 m ötesinde biter
KOD='''
// Harita sınırı (sürüm 64): Çanakkale'de deniz kaldırıldı. Kara bittikten PAY metre sonra harita biter; ötesi yalnız görünen boş, düz topraktır ve kimse geçemez.
// u(x, z): sınıra uzaklık (m; + dışarıda). Karaya olan tam uzaklık 4 m'lik ızgarada tamsayıyla hesaplanır: telefon ve sunucuda birebir aynıdır.
const DUZ = .6, PAY = 14; // düzlüğün yüksekliği (m)
function sinirKur(H, W, N) { const e = DUZ * 64 | 0, A = 2, n = (N - 1) / A + 1, c = W / (n - 1), Y = W / 2, BUY = 1e7, g = new Int32Array(n * n), f = new Int32Array(n), v = new Int32Array(n), z = new Float64Array(n + 1), D = new Float32Array(n * n);
  for (let j = 0; j < n; j++) for (let i = 0; i < n; i++) g[j * n + i] = H[j * A * N + i * A] > e ? 0 : BUY;
  const tek = (b, ad) => { for (let i = 0; i < n; i++) f[i] = g[b + i * ad]; let k = 0; v[0] = 0; z[0] = -1e9; z[1] = 1e9; for (let q = 1; q < n; q++) { let s; for (;;) { const p = v[k]; s = (f[q] + q * q - f[p] - p * p) / (2 * q - 2 * p); if (s > z[k]) break; k--; } v[++k] = q; z[k] = s; z[k + 1] = 1e9; } k = 0; for (let q = 0; q < n; q++) { while (z[k + 1] < q) k++; const p = v[k]; g[b + q * ad] = Math.min(BUY, (q - p) * (q - p) + f[p]); } };
  for (let i = 0; i < n; i++) tek(i, n); for (let j = 0; j < n; j++) tek(j * n, 1); for (let i = 0; i < n * n; i++) D[i] = Math.sqrt(g[i]) * c - PAY;
  const u = (x, z) => { const a = kis((x + Y) / c, 0, n - 1.001), b = kis((z + Y) / c, 0, n - 1.001), i = a | 0, j = b | 0, p = a - i, q = b - j, k = j * n + i; return (D[k] * (1 - p) + D[k + 1] * p) * (1 - q) + (D[k + n] * (1 - p) + D[k + n + 1] * p) * q; };
  // dışarıda kalan noktayı en yakın sınıra getirir; p değişirse true
  const icte = p => { let d = u(p.x, p.z); if (d <= 0) return false; for (let t = 0; t < 12 && d > 0; t++) { const h = c * .5, gx = u(p.x + h, p.z) - u(p.x - h, p.z), gz = u(p.x, p.z + h) - u(p.x, p.z - h), l = Math.hypot(gx, gz) || 1; p.x -= gx / l * (d + .02); p.z -= gz / l * (d + .02); d = u(p.x, p.z); } return true; };
  return { u, icte }; }
export function araziAc(J, buf) {'''
f=W+'arazi.js'
d(f,[("\nexport function araziAc(J, buf) {",KOD),
 ("H[k] = p; } o = NN * 2;","H[k] = p; } o = NN * 2;\n  const SN = J.SIP ? sinirKur(H, W, N) : null; if (SN) { const e = DUZ * 64 | 0; for (let k = 0; k < NN; k++) if (H[k] < e) H[k] = e; /* suyun yeri düz topraktır; kıyıya konmuş tekne, iskele ve sudaki kayalar çıkar */ J.ESYA = J.ESYA.filter(q => !/^(Tekne|Iskele)$/.test(J.ESAD[q[0]]) && SN.u(q[1], q[2]) < -PAY + 1); }"),
 ("suda = (x, z) => al(x, z) < YUZME;","suda = SN ? (x, z) => SN.u(x, z) > 0 : (x, z) => al(x, z) < YUZME; // Çanakkale'de su yok: suda() \"harita dışı\" demektir"),
 ("const A_ = { J, SP,","const A_ = { J, SN, SP,"),
])
s=open(f).read(); s=s.replace("if (al(x, z) < 2.6 || egim(x, z) > .7","if (al(x, z) < 2.6 || egim(x, z) > .7"); s=s.replace("// Deniz yüzeyi y = 0'dır; suyun altında","// Çanakkale'de deniz yoktur (sinirKur). Başka haritada deniz yüzeyi y = 0'dır; suyun altında"); open(f,'w').write(s)
s=s.replace("'./kale56.js'","'./kale56.mjs'").replace("'./maki56.js'","'./maki56.mjs'").replace("'./siper52.js'","'./siper52.mjs'"); open(V+'buyuk/arazi.mjs','w').write(s)
# ---- buyuk.js
s=open(W+'buyuk.js').read()
i=s.index("M.derin = (x, z) =>"); print(s[i-60:i+60])
s=s.replace("M.derin = (x, z) =>","M.sinir = (x, z) => A?.SN ? A.SN.u(x, z) : -1e3; M.icte = p => !!A?.SN && A.SN.icte(p); M.derin = (x, z) =>",1)
s=s.replace("g.fillStyle = '#6fa6b8'; g.fillRect","g.fillStyle = cnkR ? '#2a241c' : '#6fa6b8'; g.fillRect",1).replace("M.haritaCiz = (g, X, k, N, Z, NY) => { if (!A) return;","M.haritaCiz = (g, X, k, N, Z, NY) => { if (!A) return; const cnkR = !!A.SN;",1)
open(W+'buyuk.js','w').write(s)
# ---- sunucu
d(V+'buyukharita.js',[("const A_SU = -.45; // botlar bundan derin suya girmez","const A_SU = -.45, SINIR_BOT = -3; // botlar bundan derin suya girmez; harita sınırına bu kadar yaklaşır (m)"),
 ("kara: (x, z) => A.al(x, z) > .5,","kara: (x, z) => A.SN ? A.SN.u(x, z) < -14 : A.al(x, z) > .5, sinir: A.SN ? A.SN.u : null,"),
 ("h = A.al(wx, wz); if (h < A_SU ||","h = A.al(wx, wz); if (h < A_SU || A.SN && A.SN.u(wx, wz) > SINIR_BOT ||"),
 ("if (A.al(wx + u, wz + v) < A_SU + .3) su = 1;","if (A.al(wx + u, wz + v) < A_SU + .3 || A.SN && A.SN.u(wx + u, wz + v) > SINIR_BOT) su = 1;"),
 ("if ((h < A_SU || (h > 3 && dik))","if ((h < A_SU || A.SN && A.SN.u(px, pz) > SINIR_BOT || (h > 3 && dik))")])
d(V+'mac.js',[("|| Math.abs(x) > this.H.X || Math.abs(z) > this.H.Z) { if (now - (u.duzT || 0) > 400)","|| Math.abs(x) > this.H.X || Math.abs(z) > this.H.Z || !(ar && !sur) && u.durum === 3 && ds >= 3 && this.H.sinir?.(x, z) > 1.5) { if (now - (u.duzT || 0) > 400)")])
d(V+'hava51.js',[("|| Math.abs(x) > H.X || Math.abs(z) > H.Z) { if (now","|| Math.abs(x) > H.X || Math.abs(z) > H.Z || H.sinir?.(x, z) > 40 && H.sinir(x, z) > H.sinir(a.x, a.z) + .5 && !(y > zem + 6 && a.t.jet)) { if (now")])
d(V+'hucum52.js',[("const { Heli } = require('./heli52.js'), { Gemi } = require('./gemi56.js');\n",""),
 ("this.hk = new Heli(M); ",""),(" this.gemi = new Gemi(this); /* topçu gemileri (sonra'dan sonra kurulur) */ }"," }"),
 ("...this.hk.bilgi(), ...this.gemi.bilgi(), ",""),("  get heli() { return this.hk.hedef; } heliVur(hasar, by) { return this.hk.vur(hasar, by); } // omuz füzesi (fuzeatar52.js) // maça sonradan dönene","  // bilgi(): maça sonradan dönene"),
 ("this.hk.adim(); this.gemi.adim(); ","")])
for a in ('heli52.js','gemi56.js'):
    for D in (W,V): os.remove(D+a) # yedekleri v64/yedek'te
# ---- protokol 8
s=open(V+'server.js').read(); s=s.replace("if (!(m.v >= 7)) { /* 7:","if (!(m.v >= 8)) { /* 8: deniz yok, harita sınırı (64); 7:",1); open(V+'server.js','w').write(s)
p='/tmp/claude-0/s/063057783081/scratchpad/web/vps/net-vps.js'; d(p,[("v: 7, kisi","v: 8, kisi")])
