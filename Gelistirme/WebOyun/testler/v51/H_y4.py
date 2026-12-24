W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
p=W+'game.js';s=open(p).read()
def d(a,b):
    global s
    assert s.count(a)==1,(s.count(a),a[:70]); s=s.replace(a,b)
d("a.reset(); a.time = ev * a.getClip().duration; a.setLoop(once ? THREE.LoopOnce : THREE.LoopRepeat, Infinity); a.clampWhenFinished = once; a.enabled = true; a.setEffectiveWeight(1);\n    if (this.cur) a.crossFadeFrom(this.cur, fade, false); a.play(); this.cur = a;",
"const w0 = !once && a.enabled && a._loopCount > -2 && this.canli?.has(a) ? a.getEffectiveWeight() : 0; if (w0 < 0.02) { a.reset(); a.time = ev * a.getClip().duration; } a.paused = false; a.setLoop(once ? THREE.LoopOnce : THREE.LoopRepeat, Infinity); a.clampWhenFinished = once; a.enabled = true; a.setEffectiveWeight(1); a.play();\n    // yarıda kesilen geçiş: herkes o anki ağırlığından söner, toplam hep 1 kalır (ağırlık 1'e atlayınca gövde tek karede dönüyordu)\n    { const C = this.canli ||= new Set(), g = w0 < 0.02 ? 0 : w0, D = []; let t = 0; C.delete(a); for (const b of C) { const w = b.enabled ? b.getEffectiveWeight() : 0; if (w > 0.001) { D.push([b, w]); t += w; } else C.delete(b); } C.add(a); for (const [b, w] of D) if (fade > 0) { b.setEffectiveWeight(w * (1 - g) / t); b.fadeOut(fade); } else { b.stop(); C.delete(b); } if (D.length && fade > 0) { a._scheduleFading(fade, g, 1); a._effectiveWeight = g; } } this.cur = a;")
s=s.replace("a.enabled && a._loopCount > -2 && this.canli","a.enabled && this.canli")
open(p,'w').write(s)
