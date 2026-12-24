import sys
from tankglb import *
ac = lambda f: np.asarray(Image.open(AR + f).convert('RGB'), 'f4') / 255
TD = dict(renk=ac('tank_d.png'), normal=ac('tank_n.png')); PD = dict(renk=ac('palet_d.png'), normal=ac('palet_n.png'))
def liste(d, t=(0, 0, 0), R=np.eye(3)): return [((q[0] + YP.get(k, 0)) @ R.T + A(t), q[1] @ R.T, q[2], q[3], PD if k.startswith('palet') else TD) for k, q in SON[d].items()]
if __name__ == '__main__':
    d = int(sys.argv[1]); L = liste(d); mod = sys.argv[2] if len(sys.argv) > 2 else 'dort'
    if mod == 'dort':
        a = ciz(L, (3.0, 1.75, 6.2), (0, 1.0, .1), 960, 620, 34, gunes=(-.5, .6, .62)); b = ciz(L, (6.5, 2.0, 1.2), (0, 1.0, -.1), 960, 620, 34, gunes=(.55, .6, .5)); c = ciz(L, (-3.6, 3.6, -5.6), (0, 1.0, -.2), 960, 620, 34, gunes=(-.55, .6, -.5)); e = ciz(L, (1.5, 1.7, 3.6), (0, 1.35, 0), 960, 620, 40, gunes=(-.5, .6, .62)); im = Image.new('RGB', (1920, 1240)); [im.paste(q, (i % 2 * 960, i // 2 * 620)) for i, q in enumerate((a, b, c, e))]; im.save(f'{KOK}/../g/O_tank_dok{d}.jpg', quality=88)
