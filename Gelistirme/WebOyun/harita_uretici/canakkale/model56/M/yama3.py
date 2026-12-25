W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
def y(f,L):
    s=open(W+f).read()
    for a,b in L: assert s.count(a)==1,(f,a,s.count(a)); s=s.replace(a,b)
    open(W+f,'w').write(s)
y('havanmodel56.js',[
("\n    for (const x of [-1, 1]) U.cubuk(R.koyu, 0, .008, .008, [x * .29, .055, pz - .07], [x * .29, .055, pz + .07], 5); }","}"),
("function mermiParca(U, pr, m, s, sade) {","function mermiParca(U, pr, m, s, sade, kanatsiz) {"),
("U.tornala(R.celik, pr, [[.012, -.17]","if (kanatsiz) return; /* sandıkta: altı samanın içinde */ U.tornala(R.celik, pr, [[.012, -.17]"),
("(b - .5) * .06), 7); // biri","(b - .5) * .06), 7, false, true); // biri"),
("Y + .10, -.20, 1.25)","Y + .10, .20, -1.25)"),
("Y + .105, -D / 2 - .055, 1.18); for","Y + .105, D / 2 + .055, -1.18); for"),
("Y + .112, -D / 2 - .068, 1.18);","Y + .112, D / 2 + .068, -1.18);"),
("ahsap: 0x7d6140, ahsap2: 0x634a2e","ahsap: 0x79644a, ahsap2: 0x5f4c36"),
])
