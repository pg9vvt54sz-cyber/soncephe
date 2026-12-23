import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(W+'hareket.js') as g:
    g.r("import * as THREE from 'three';\n","import * as THREE from 'three'; import { kosuKlip } from './kosuklip.js';\n")
    g.r("""const kos = o.Run_F, dep = o.Sprint_F; if (dep?.userData?.lib) { y.Sprint_F = adimBuk(dep, 'Sprint_F', kaynak, DEPAR.bos); y.Rifle_Sprint = adimBuk(dep, 'Rifle_Sprint', kaynak, DEPAR.tufek); } if (kos?.userData?.lib) { y.Run_F = adimBuk(kos, 'Run_F', kaynak, DEPAR.kosu); y.Kosu_Y = adimBuk(kos, 'Kosu_Y', kaynak, DEPAR.yavas); } if (o.Walk_F?.userData?.lib) y.Walk_F = adimBuk(o.Walk_F, 'Walk_F', kaynak, DEPAR.yuru);""",
"""if (o.Walk_F?.userData?.lib) y.Walk_F = adimBuk(o.Walk_F, 'Walk_F', kaynak, YURU); const ev = y.Walk_F ? evreBul(y.Walk_F, kaynak) : 0, pm = o.Sprint_F; for (const [k, ad] of KOSU) y[ad] = kosuKlip(k, ad, ev, pm); // koşu ve depar: gerçek insan kaydı (kosuklip.js), yürüyüşle aynı evrede""")
    g.x("export const DEPAR = {","// adım klipleri arasında","""const YURU = { boy: 1.26, tempo: 1.12, zip: 1.1, on: 0, egim: 0, diz: 0, kol: 1.1, omuz: 0, bas: 1, gergi: .992 }, KOSU = [['Sprint_F', 'Sprint_F'], ['Sprint_F', 'Rifle_Sprint'], ['Run_F', 'Run_F'], ['Kosu_Y', 'Kosu_Y'], ['Run_B', 'Run_B']];
// döngüde sol ayağın sağın önüne geçtiği an (0..1)
function evreBul(c, kaynak) { const { kok, K } = iskelet(kaynak), mx = new THREE.AnimationMixer(kok), a = mx.clipAction(c), N = 60; a.play(); let o = null; for (let i = 0; i <= N; i++) { a.time = Math.min(c.duration * i / N, c.duration - 1e-4); mx.update(0); kok.updateMatrixWorld(true); const d = K.Left_Foot.getWorldPosition(_a).z - K.Right_Foot.getWorldPosition(_b).z; if (o != null && o <= 0 && d > 0) return (i - d / (d - o)) / N; o = d; } return 0; }
// ivmeye göre gövde eğimi: hızlanırken öne, dururken geriye, dönerken içe yatar (kendisi, botlar ve uzaktakiler aynı hesap). Dönen: { x, z }
export function ivmeEgim(rig, v, yon, dt) { const E = rig.ivE ||= { v, a: 0, y: yon, w: 0, x: 0, z: 0 }, d = Math.max(dt, .004), k = r => 1 - Math.exp(-dt * r); E.a += (clamp((v - E.v) / d, -22, 22) - E.a) * k(14); E.v = v; let f = yon - E.y; f = Math.atan2(Math.sin(f), Math.cos(f)); E.y = yon; E.w += (clamp(f / d, -7, 7) - E.w) * k(9); E.x += (clamp(E.a * .0085, -.12, .13) - E.x) * k(12); E.z += (clamp(-E.w * v * .0042, -.13, .13) - E.z) * k(8); return E; }
""")
with F(W+'game.js') as g:
    g.r("import { hareketKur, EVRE, havaDurum,","import { hareketKur, EVRE, ivmeEgim, havaDurum,")
    g.r("if (this.cur === a) { this.curName = n; return; } const o = this.cur, ev =","if (this.cur === a) { this.curName = n; const e = this.esE; if (e) { if (e.getEffectiveWeight() > 0.01 && e.isRunning()) e.time = a.time / a.getClip().duration * e.getClip().duration; else this.esE = null; } return; } const o = this.cur, ev =")
    g.r("a.reset(); a.time = ev * a.getClip().duration;","this.esE = o && EVRE.test(n) && EVRE.test(this.curName || '') ? o : null; a.reset(); a.time = ev * a.getClip().duration;")
    g.r("Walk_B: Math.PI };","Walk_B: Math.PI, Run_B: Math.PI };")
    g.r("if ((fwdOnly || Math.abs(a) >= 2.35) && clips[base + '_B']) return [base + '_B',","if ((fwdOnly || Math.abs(a) >= 2.35) && clips[base + '_B']) return [fwdOnly && clips.Run_B ? 'Run_B' : base + '_B',")
    g.r("depar ? (H ? 7 : 6.3) * (geriMi ? 0.7 : 1)","depar ? (H ? HIZ.deparBos : HIZ.depar) * (geriMi ? 0.6 : 1)")
    g.r("(1.3 + ((H ? 5.2 : 4.7) - 1.3) * k)","(1.3 + ((H ? HIZ.kosuBos : HIZ.kosu) - 1.3) * k)")
    g.r("function updatePlayer(dt) {\n","const HIZ = { kosu: 4.9, kosuBos: 5.4, depar: 7.2, deparBos: 7.5 }; // m/sn (sunucu sınırı: V/mac.js durumAl)\nfunction updatePlayer(dt) {\n")
    g.r("'Pistol_Reload', 'Dive', 'Takla']);","'Pistol_Reload', 'Dive', 'Takla', 'Run_B']);")
with F(V+'mac.js') as g: g.r("'Dive', 'Takla'], AN =","'Dive', 'Takla', 'Run_B'], AN =")
