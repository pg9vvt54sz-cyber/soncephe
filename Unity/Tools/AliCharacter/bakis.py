# klip sayfası: her satır bir klip, 8 kare, yandan ve önden iskelet. python bakis.py klipler.npz cikti.jpg [süz]
import numpy as np
from PIL import Image, ImageDraw
def ciz(L, yol, n=8, w=88, h=104):
    im = Image.new('RGB', (w * n * 2, h * len(L)), 'white'); G = ImageDraw.Draw(im); Z = [(['Hips', 'Spine', 'Chest', 'UpperChest', 'Neck', 'Head'], (30, 30, 30))]
    for y, c in (('Left_', (20, 90, 220)), ('Right_', (210, 60, 30))): Z += [(['Hips'] + [y + q for q in ('UpperLeg', 'LowerLeg', 'Foot', 'Toes')], c), (['UpperChest'] + [y + q for q in ('Shoulder', 'UpperArm', 'LowerArm', 'Hand')], c)]
    for s, (ad, kl) in enumerate(L):
        W, P = kl.fk()
        for g, e in ((0, 2), (1, 0)):
            for i in range(n):
                f = round(i * (kl.K - 1) / (n - 1)) if not kl.dongu else i * kl.K // n; ox = (g * n + i) * w + w / 2; oy = (s + 1) * h - 8; X = lambda k: (ox + (P[k][f][e]) * 84 * (1 if e == 2 else -1), oy - P[k][f][1] * 84); G.line([(ox - w / 2, oy), (ox + w / 2, oy)], fill=(190, 190, 190))
                for z, c in Z: G.line([X(k) for k in z], fill=c, width=2)
        G.text((2, s * h + 1), f'{ad} {kl.sure:.2f}s {kl.v:.2f}m/s', fill=(0, 0, 0))
    im.save(yol, quality=88)
