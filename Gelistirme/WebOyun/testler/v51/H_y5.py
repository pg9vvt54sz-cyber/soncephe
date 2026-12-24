W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
p=W+'hareket.js';s=open(p).read()
def d(a,b):
    global s
    assert s.count(a)==1,(s.count(a),a[:70]); s=s.replace(a,b)
d("if (o.Roll) y.Takla = kes(","for (const n of ['Prone_Crawl_F', 'Downed_Crawl']) if (o[n]) y[n] = donguKapat(o[n]); if (o.Roll) y.Takla = kes(")
d("export function sabitle(c) {","// döngünün sonu başıyla aynı olmayan kayıt (sürünme): son %38'inde ilk kareye yumuşak döner, yoksa kollar her turda tek karede 90° atlar\nexport function donguKapat(c, pay = .38) { const D = c.duration, q = new Q4(), h = new Q4(), y = new THREE.AnimationClip(c.name, D, c.tracks.map(t => { const v = Float32Array.from(t.values), n = t.getValueSize(); for (let i = 0; i < t.times.length; i++) { const u = clamp((t.times[i] / D - 1 + pay) / pay, 0, 1), k = u * u * (3 - 2 * u); if (!k) continue; if (n === 4) { q.fromArray(v, i * 4).slerp(h.fromArray(t.values, 0), k).toArray(v, i * 4); } else for (let j = 0; j < n; j++) v[i * n + j] += (t.values[j] - v[i * n + j]) * k; } return new t.constructor(t.name, Float32Array.from(t.times), v); })); y.userData = { ...c.userData }; return y; }\nexport function sabitle(c) {")
open(p,'w').write(s)
