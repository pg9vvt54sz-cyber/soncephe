import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import hgen_roads as HR
import bgen_run as RUN
from bgen_core import Acc
RUN.reset()
step = int(HR.CELL / HR.RES)
for cx, cy in ((3, 2), (4, 2)):
    Kc = HR.K[cy*step:(cy+1)*step, cx*step:(cx+1)*step]
    rects = [(cx*256 + a*HR.RES, cy*256 + b*HR.RES, cx*256 + c*HR.RES, cy*256 + d*HR.RES, k) for a, b, c, d, k in HR.runs_rects(Kc, 32)]
    acc = Acc(); col = Acc()
    HR.emit(acc, col, rects, 0, 0)
    RUN.make_obj(f'c{cx}{cy}', acc, (0, 0, 0))
sc = RUN.setup_render((960, 600)); sc.display.shading.color_type = 'TEXTURE'
RUN.render('/tmp/claude-0/s/063057783081/scratchpad/map/prev/kavsak_ust.png', (-1024, -640, 120), (-1024, -640, 0), ortho=60)
RUN.render('/tmp/claude-0/s/063057783081/scratchpad/map/prev/kavsak_persp.png', (-1040, -612, 26), (-1024, -640, 20), 26)
RUN.reset()
B = HR.LAY['kopruler'][0]
a, c = HR.bridge(B)
RUN.make_obj('kb', a, (0, 0, 0))
sc = RUN.setup_render((960, 600)); sc.display.shading.color_type = 'TEXTURE'
RUN.render('/tmp/claude-0/s/063057783081/scratchpad/map/prev/kopru.png', (45, 30, HR.H0 + 10), (0, 0, HR.H0 - 6), 26)
