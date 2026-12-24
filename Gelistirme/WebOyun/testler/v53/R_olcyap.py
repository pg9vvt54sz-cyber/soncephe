# ölçüm kopyası: koy() türe göre üçgen sayar (n.TP), ağlar düğümünü bilir
p='/tmp/claude-0/s/063057783081/scratchpad/v53/'; s=open(p+'R/siperciz52.js').read()
def r(a,b):
    global s
    assert s.count(a)==1,(a[:80],s.count(a)); s=s.replace(a,b)
r("  function koy(B, o, d, golge, yar) {","  function koy(B, o, d, golge, yar) { const q0=B.k.ni+B.s.ni+B.t.ni; koy0(B, o, d, golge, yar); const n=say.cn; if (n) { const k=(golge?'g':'L')+n.d+(yar?'y':'')+' '+o.t+' '+(o.p||o.k?.p||o.ad||''), e=(n.TP??={})[k]??=[0,0]; e[0]++; e[1]+=(B.k.ni+B.s.ni+B.t.ni-q0)/3; } }\n  function koy0(B, o, d, golge, yar) {")
r("n.it ??= dugKur(n);","say.cn=n; n.it ??= dugKur(n);")
r("n.ag = yield* agYap(n, B);","n.ag = yield* agYap(n, B); for (const m of n.ag) m.userData.n = n;")
open(p+'t/R_olc_siperciz.js','w').write(s)
