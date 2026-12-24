W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
p=W+'salin.js';s=open(p).read()
def d(a,b):
    global s
    assert s.count(a)==1,(s.count(a),a[:70]); s=s.replace(a,b)
d("k.startsWith('Crouch') ? 1 :","k.startsWith('Crouch') || k === 'Revive_Kneel' ? 1 :")
d("/^(Prone|Crouch|Idle|","/^(Prone|Crouch|Revive|Idle|")
d("E.gz = s === 3 ? 0 : .7; E.gy = s === 2 || E.sn === 2; }","E.gz = s === 3 ? 0 : .7; }")
d("if (gz) for (let tur = 0; tur < 2; tur++) YAN.forEach(y => {","if (gz) { B.Hips.getWorldPosition(_a); (B.Neck || B.Head).getWorldPosition(_b); const yk = 1 - ss(.35, .85, _b.sub(_a).normalize().y); /* gövde ne kadar yatık */ for (let tur = 0; tur < 2; tur++) YAN.forEach(y => {")
d(" if (E.gy) { A.getWorldPosition(_y); } if (g < .004) return;\n    if (!E.gy) { F.getWorldQuaternion(_fq); _u.y += g; bacakIK(U, A, F, _u.clone()); F.parent.getWorldQuaternion(_q).invert(); F.quaternion.copy(_q.multiply(_fq)); F.updateMatrixWorld(true); return; }\n    U.getWorldPosition(_a);"," if (g < .004) return; const gi = g * (1 - yk);\n    if (gi > .002) { F.getWorldQuaternion(_fq); _u.y += gi; bacakIK(U, A, F, _u.clone()); F.parent.getWorldQuaternion(_q).invert(); F.quaternion.copy(_q.multiply(_fq)); F.updateMatrixWorld(true); g -= gi; F.getWorldPosition(_u); } if (g < .002) return;\n    U.getWorldPosition(_a);")
d("Math.acos(clamp(_b.dot(_c), -1, 1))); });\n  for (let i = 0; i < L.length","Math.acos(clamp(_b.dot(_c), -1, 1))); }); }\n  for (let i = 0; i < L.length")
open(p,'w').write(s)
