exec(open('/tmp/claude-0/s/063057783081/scratchpad/v56/H/kanca56.py').read().split("y(W+'kale56.js'")[0])
Vv='/home/user/SonCephe_VPS/sunucu/'
for f,u in ((W+'arazi.js','js'),(Vv+'buyuk/arazi.mjs','mjs')):
    y(f,[("import { kaleAc } from './kale56.%s';"%u,"import { kaleAc } from './kale56.%s'; import { makiAc } from './maki56.%s';"%(u,u)),
    ("  return { J, SP, KALE, YAPI,","  const A_ = { J, SP, KALE, YAPI,"),
    ("dikd, enkazKutu, ozelKutu, citKutu, kopruKutu }; }","dikd, enkazKutu, ozelKutu, citKutu, kopruKutu }; if (SP) A_.MAKI = makiAc(A_); return A_; }")])
y(W+'yesil56.js',[("import { makiAc } from './maki56.js';\n",""),("A.MAKI ??= makiAc(A)","A.MAKI")])
y(S+'web/vps_build.sh',[("s#'./kale56.js'#'./kale56.mjs'#","s#'./kale56.js'#'./kale56.mjs'#; s#'./maki56.js'#'./maki56.mjs'#")])
y(Vv+'bot.js',[("function gorebilir(M, b, u, d) { const H = M.H;","""// maki çalısı (maki56.mjs): çömelmiş ya da yatmış kişi, boyunu örten çalının içindeyken 9 m'den uzaktaki bota görünmez; ateş edince 2 sn açığa çıkar
function calida(M, b, u) { const K = M.H.MAKI; if (!K || u.zid != null || u.vh >= 0 || !(u.durus > 0 || u.dn) || M.t - (u.atT ?? -9) < 2 || Math.hypot(u.x - b.x, u.z - b.z) < 9) return false; const g = K.gizli(u.x, u.z); return g.p > .3 && g.boy > (u.durus === 1 ? .95 : .4); }
function gorebilir(M, b, u, d) { const H = M.H; if (calida(M, b, u)) return false;""")])
