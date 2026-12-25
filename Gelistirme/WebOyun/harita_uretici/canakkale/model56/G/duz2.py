p='/tmp/claude-0/s/063057783081/scratchpad/web/site/gemi56.js'; s=open(p).read()
def d(a,b):
    global s; assert s.count(a)==1,a; s=s.replace(a,b)
d("const DER = [","""// kıyıya yakın sığlıktaki ayrıntılar: batık yelkenli, yarı batık filika, şamandıra. [model, x, z, yükseklik, yön, öne eğim, yana yatma]; her öbek tek çizim
const EK = [[['batik', -860, -44, .1, .7, -.10, .32], ['filika', -772, -84, -.35, 2.1, .10, .42], ['samandira', -860, -76, 0, 0, .04, .10], ['samandira', -796, -108, 0, 1, -.05, -.08]], [['batik', 20, -708, .1, 2.6, -.12, -.30], ['filika', 52, -732, -.3, .5, .08, -.38], ['samandira', 20, -764, 0, .6, .05, .09]], [['batik', 748, 536, .1, -2.2, -.09, .34], ['filika', 676, 544, -.35, 1.2, .12, .4], ['samandira', 700, 584, 0, .2, -.04, .1], ['samandira', 772, 552, 0, .9, .06, -.07]]];
const DER = [""")
d("  function mat(harita, k)","""  function ekAg(sahne, L) { const P = [], N = [], T = [], R = [], I = [], v = new V3(), m = new THREE.Matrix4(), nm = new THREE.Matrix3(); let X = 0, Z = 0; for (const q of L) { X += q[1] / L.length; Z += q[2] / L.length; } for (const [ad, x, z, y, a, on, yan] of L) { let o = sahne.getObjectByName(ad + '_LOD0'); if (!o) continue; const g = o.geometry, a_ = g.attributes, o0 = P.length / 3; m.compose(_a.set(x - X, y, z - Z), _q.setFromEuler(_e.set(on, a, yan)), _bir).multiply(o.matrixWorld); nm.getNormalMatrix(m); for (let i = 0; i < a_.position.count; i++) { v.fromBufferAttribute(a_.position, i).applyMatrix4(m); P.push(v.x, v.y, v.z); v.fromBufferAttribute(a_.normal, i).applyMatrix3(nm).normalize(); N.push(v.x, v.y, v.z); T.push(a_.uv.getX(i), a_.uv.getY(i)); R.push(a_.color.getX(i), a_.color.getY(i), a_.color.getZ(i)); } for (let i = 0; i < g.index.count; i++) I.push(o0 + g.index.getX(i)); }
    const g = new THREE.BufferGeometry(); for (const [ad, L, n] of [['position', P, 3], ['normal', N, 3], ['uv', T, 2], ['color', R, 3]]) g.setAttribute(ad, new THREE.Float32BufferAttribute(L, n)); g.setIndex(I); g.computeBoundingSphere(); return [g, X, Z]; }
  function mat(harita, k)""")
d("mr = ek(h, sm(MV, MF, 0), 4); return true; }","mr = ek(h, sm(MV, MF, 0), 4); const em = new THREE.MeshLambertMaterial({ map: harita, vertexColors: true }); ey = EK.map(L => { const [g, x, z] = ekAg(A, L), o = new THREE.Mesh(g, em); o.position.set(x, 0, z); o.updateMatrix(); kok.add(o); return o; }); return true; }")
d("mr = null, dn = 0","mr = null, ey = null, dn = 0"); d("kok = A0 = gv = kp = dm = mr = null;","kok = A0 = gv = kp = dm = mr = ey = null;")
d("mr.visible = Z - sonM < 11; };","mr.visible = Z - sonM < 11; for (const o of ey) o.visible = !yer && Math.hypot(o.position.x - c.x, o.position.z - c.z) < 480 + Math.max(0, cam.far - 500); };")
open(p,'w').write(s)
import os
p='/tmp/claude-0/s/063057783081/scratchpad/web/site/boyut.js'; s=open(p).read(); import re; s=re.sub(r'"Gemi56":\d+','"Gemi56":%d'%os.path.getsize('/tmp/claude-0/s/063057783081/scratchpad/web/site/mj/Gemi56.json'),s); open(p,'w').write(s)
