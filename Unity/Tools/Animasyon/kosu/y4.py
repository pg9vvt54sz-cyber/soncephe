import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(W+'mac.js') as g:
    g.r("import { havaUzak, havaBitti } from './hareket.js';","import { havaUzak, havaBitti, ivmeEgim } from './hareket.js';")
    g.r("u.chute?.sil(); u.chute = null; u.rig.play(","u.chute?.sil(); u.chute = null; u.rig.root.rotation.x = u.rig.root.rotation.z = 0; u.rig.play(")
with F(V+'bot.js') as g:
    g.r("yuru(M, b, t.x, t.z, 3.6, dt); kos = 2; klip = 'Run_F'; }","const dp = d > 105; yuru(M, b, t.x, t.z, dp ? 6.2 : 4.6, dt); kos = 2; klip = dp ? 'Rifle_Sprint' : 'Run_F'; }")
    g.r("yuru(M, b, y.x, y.z, 3.4, dt); klip = 'Run_F'; }","yuru(M, b, y.x, y.z, 4.6, dt); klip = 'Run_F'; }")
    g.r("kal = yuru(M, b, q.x, q.z, kos ? 3.3 : 1.45, dt); klip = kos ? 'Run_F' : 'Walk_F';","dp = q.tur === 'bolge' || (kos && b.lider && b.lider !== b && Math.hypot(b.lider.x - b.x, b.lider.z - b.z) > 32), kal = yuru(M, b, q.x, q.z, dp ? 6 : kos ? 4.2 : 1.45, dt); klip = dp ? 'Rifle_Sprint' : kos ? 'Run_F' : 'Walk_F';")
