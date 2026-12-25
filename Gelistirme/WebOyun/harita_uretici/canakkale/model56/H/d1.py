exec(open('/tmp/claude-0/s/063057783081/scratchpad/v56/H/kanca56.py').read().split("y(W+'kale56.js'")[0])
y(W+'kaleciz56.js',[
("vec3 t=texture2D(uTug,vMt*.42).rgb*vec3(1.05,.86,.74)*1.15;","vec3 t=texture2D(uTug,vMt*.42).rgb; t=mix(vec3(dot(t,vec3(.333))),t,.52)*vec3(1.02,.84,.72)*1.1;"),
("const mal = new THREE.MeshLambertMaterial({ map: T.siva, vertexColors: true }); mal.onBeforeCompile = s => {","const malz = icM => { const mal = new THREE.MeshLambertMaterial({ map: T.siva, vertexColors: true }); mal.onBeforeCompile = s => {"),
("replace('#include <opaque_fragment>', 'outgoingLight=mix(outgoingLight,vColor.rgb,gn);\\n#include <opaque_fragment>'); }; mal.customProgramCacheKey = () => 'kale56';","replace('#include <opaque_fragment>', (icM ? 'vec3 wn=inverseTransformDirection(normal,viewMatrix); outgoingLight=diffuseColor.rgb*(.80+.12*wn.y+.10*wn.x+.05*wn.z)*1.12;\\n' : '') + 'outgoingLight=mix(outgoingLight,vColor.rgb,gn);\\n#include <opaque_fragment>'); }; mal.customProgramCacheKey = () => 'kale56' + (icM ? 'i' : ''); return mal; }, mal = malz(0), malI = malz(1); /* iç: güneş duvardan geçmesin diye ışığı köşe renginden gelir (pencere + fener) */"),
("const mesh = (ag, ad) => { const m = new THREE.Mesh(ag.geo(), mal);","const mesh = (ag, ad, ml = mal) => { const m = new THREE.Mesh(ag.geo(), ml);"),
("mI = mesh(ic, 'kale_ic')","mI = mesh(ic, 'kale_ic', malI)"),
("return .44 + .42 * Math.exp(-d / 2.6); };","return .30 + .50 * Math.exp(-d / 2.4); };\n  const FEN = []; for (let kt = 0; kt < 3; kt++) for (const x of [-9, 0, 9]) FEN.push([bx + x, F[kt + 1] - 1, bz + (x ? 0 : -.2)]); const fener = (x, y, z) => { let a = 0; for (const f of FEN) if (Math.abs(f[1] - y) < 3.2) { const d = Math.hypot(x - f[0], (y - f[1]) * .8, z - f[2]); if (d < 9) a += .55 * Math.exp(-d / 2.1); } return a; };"),
("this.C.push(c[0], c[1], c[2]);","{ const f = this.fen ? this.fen(x, y, z) : 0; this.C.push(c[0] * (1 + f * 2), c[1] * (1 + f * 1.45), c[2] * (1 + f * .85)); }"),
("ic = new Ag(), kara = new Ag();","ic = new Ag(), kara = new Ag(); ic.fen = fener;"),
("const mT = new THREE.MeshLambertMaterial({ map: cuv, vertexColors: false }),","const mT = new THREE.MeshLambertMaterial({ map: cuv, vertexColors: false }), mTi = new THREE.MeshBasicMaterial({ map: cuv, color: '#8d8577' }),"),
("const m = new THREE.InstancedMesh(torbaG, mT, L.length);","const m = new THREE.InstancedMesh(torbaG, ad[0] === 'k' && ad !== 'k3' ? mTi : mT, L.length);"),
("for (const m of [mal, mT, mC, mF, mB.material]) { const g","for (const m of [mal, malI, mT, mTi, mC, mF, mB.material]) { const g"),
("const q = m === mT ? new THREE.InstancedMesh(g, m, 1) : new THREE.Mesh(g, m); if (m === mT)","const tr_ = m === mT || m === mTi, q = tr_ ? new THREE.InstancedMesh(g, m, 1) : new THREE.Mesh(g, m); if (tr_)"),
("for (const m of [mal, mT, mC, mF, mB.material]) m.dispose();","for (const m of [mal, malI, mT, mTi, mC, mF, mB.material]) m.dispose();"),
("TI, () => [1.5, 1.02, .46, 0])","TI, () => [.62, .52, .36, 0])"),
])
