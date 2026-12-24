p='/tmp/claude-0/s/063057783081/scratchpad/web/site/game.js'; s=open(p).read()
def R(a,b):
    global s
    assert s.count(a)==1,(s.count(a),a); s=s.replace(a,b)
R("&& ((p.auto && !tek) || !p.trigPrev); if (trig) p.nisT = 0.9;","&& ((p.auto && !tek) || (p.tkB = trig && (p.tkB || !p.trigPrev))); if (!trig) p.tkB = false; /* sürgü çekilirken basılan tetik yutulmaz: parmak basılıysa silah hazır olunca bir kez ateş eder */ if (trig) p.nisT = 0.9;")
R("if (fireNow && p.cool <= 0) { const a = p.ammo[p.gun];","if (fireNow && p.cool <= 0) { p.tkB = false; const a = p.ammo[p.gun];")
open(p,'w').write(s)
