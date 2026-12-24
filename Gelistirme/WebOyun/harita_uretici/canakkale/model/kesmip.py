# kesme_d: alfa kapsamı korunan mip zinciri (her kutucuk ayrı): uzakta tel/ot erimez, noktalara dağılmaz. Çıktı ara/kesme_mip_<k>.png
from parca import *
AR = KOK + '/ara/'; ES = .42
def yap():
    im = np.asarray(Image.open(AR + 'kesme_d.png').convert('RGBA'), 'f4') / 255; C, a = im[..., :3] ** 2.2, im[..., 3]; hed = {k: (a[y0:y1, x0:x1] > ES).mean() for k, (x0, y0, x1, y1) in KES.items()}; b = im.shape[0]; k = 0; L = []
    while b >= 1:
        o = a.copy()
        if k:
            for ad, (x0, y0, x1, y1) in KES.items():
                s = (slice(y0 >> k, max((y0 >> k) + 1, -(-y1 >> k))), slice(x0 >> k, max((x0 >> k) + 1, -(-x1 >> k)))); q = a[s]
                if q.size == 0 or hed[ad] > .97: continue
                e = np.quantile(q, 1 - hed[ad]); f = np.clip(ES / max(e, 1e-3), 1, 3.2); o[s] = np.clip(q * f, 0, 1)
        r = np.dstack([np.clip(C, 0, 1) ** (1 / 2.2), o]); f = f'{AR}kesme_mip_{k}.png'; Image.fromarray((r * 255 + .5).astype('u1'), 'RGBA').save(f); L.append(f)
        if b == 1: break
        ag = np.maximum(a, .02); kc = lambda q: q.reshape(b // 2, 2, b // 2, 2).mean((1, 3)); w = kc(ag); C = np.stack([kc(C[..., i] * ag) / w for i in range(3)], -1); a = kc(a); b //= 2; k += 1
    return L
if __name__ == '__main__': print(len(yap()), 'mip')
