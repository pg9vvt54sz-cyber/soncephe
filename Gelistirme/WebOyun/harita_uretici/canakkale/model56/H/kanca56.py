import sys
S='/tmp/claude-0/s/063057783081/scratchpad/'; W=S+'web/site/'; V='/home/user/SonCephe_VPS/sunucu/'
def y(f,L):
    s=open(f).read()
    for a,b in L:
        if b in s and a not in b: continue
        assert s.count(a)==1,(f,s.count(a),a[:90]); s=s.replace(a,b)
    open(f,'w').write(s)
y(W+'kale56.js',[("    c(xi, zA + 1.5 * q, zU, F[kt], F[kt] + 2.1); c(xi, -bos0 * q, zU, F[kt + 1], F[kt + 1] + .95); { const z","    c(xi, zA + 1.5 * q, zU, F[kt], F[kt] + 2.1); b(X - MEN, X + MEN, zU - .05, zU + .05, F[kt], F[kt + 1] - .4, 'tahta', 'korkuluk', { kt }); /* merdivenin altına girilmez */ if (kt === 2) { c(xi, -bos0 * q, zU, F[3], F[3] + .95); const z")])
for f,u in ((W+'arazi.js','js'),(V+'buyuk/arazi.mjs','mjs')):
    y(f,[("import { siperAc } from './siper52.%s'; //"%u,"import { kaleAc } from './kale56.%s'; import { siperAc } from './siper52.%s'; //"%(u,u)),
     ("  const SP = J.SIP ? siperAc(J, al) : null;","  const SP = J.SIP ? siperAc(J, al) : null, KALE = SP && J.kale ? kaleAc(J.kale) : null; if (SP) SP.KALE = KALE; // karargâh (haritanın ortası)"),
     ("for (const k of SP.KULE) koy(k[0], k[1], k); }","for (const k of SP.KULE) koy(k[0], k[1], k); if (KALE) { const al2 = (x, z) => { const k = kn(x, z); let L = YAPI.get(k); if (!L) YAPI.set(k, L = { E: [], K: [] }); L.B ||= []; L.F ||= []; return L; }; for (const b of KALE.K) al2((b.x0 + b.x1) / 2, (b.z0 + b.z1) / 2).B.push(b); for (const f of KALE.KT) al2((f.x0 + f.x1) / 2, (f.z0 + f.z1) / 2).F.push(f); } }"),
     ("if (!L) return; for (const k of L.K) SP.kuleKat(k, f);","if (!L) return; if (L.F) for (const q of L.F) f(q); for (const k of L.K) SP.kuleKat(k, f);"),
     ("if (L) { for (const e of L.E) esyaKutu(e, it);","if (L) { if (L.B) for (const b of L.B) it(b); for (const e of L.E) esyaKutu(e, it);"),
     ("  return { J, SP, YAPI,","  return { J, SP, KALE, YAPI,")])
