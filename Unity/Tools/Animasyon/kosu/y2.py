import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(W+'kavrama.js') as g:
    g.r("_b.subVectors(_dl, _c).normalize();\n","""{ const a = rig.cur, sv = a && /Sprint_F|Rifle_Sprint|^Run_/.test(klip) ? Math.min(1, Math.abs(a.timeScale)) : 0; S.sal = (S.sal || 0) + (sv - (S.sal || 0)) * r; if (S.sal > .01 && a) { const u = a.time / a.getClip().duration * 6.2832, s = Math.sin(u) * S.sal * sc, c = Math.cos(u * 2 + .7) * S.sal * sc; _dl.add(_b.set(s * .040, c * .016 + s * .030, s * .012).applyQuaternion(_q3)); _c.add(_b.set(s * .026, c * .020 - s * .022, -s * .020).applyQuaternion(_q3)); } } // koşu adımıyla silah iki elle birlikte sağa sola salınır
      _b.subVectors(_dl, _c).normalize();
""")
