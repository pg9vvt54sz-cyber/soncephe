#!/usr/bin/env python3
"""Anahtar duruşların önizlemesi: onizle.py <çıktı klasörü> <klip…>  → kare.npz (film_ciz.py çizer). KARE=12"""
import json, os, sys
from poz import *; import hareketler as HR
def main():
    cik = sys.argv[1]; N_ = int(os.environ.get('KARE', 12)); g = K.Glb(ART + '/Karakter/Ali.glb'); dug = {b['i']: i for i, b in enumerate(L)}; sk = g.j['skins'][0]; IB = g.al(sk['inverseBindMatrices']).reshape(-1, 4, 4).transpose(0, 2, 1); PR = [p for n in g.j['nodes'] if 'mesh' in n for p in g.j['meshes'][n['mesh']]['primitives']]
    V, Y, JO, WE, of = [], [], [], [], 0
    for p in PR: v = g.al(p['attributes']['POSITION']); V.append(v); Y.append(g.al(p['indices']).astype(int).reshape(-1, 3) + of); of += len(v); JO.append(g.al(p['attributes']['JOINTS_0']).astype(int)); WE.append(g.al(p['attributes']['WEIGHTS_0']))
    V = np.concatenate(V); V = np.c_[V, np.ones(len(V))]; JO, WE = np.concatenate(JO), np.concatenate(WE); out = dict(yuz=np.concatenate(Y)); ust, kutu = [], {}
    for ad in sys.argv[2:]:
        x, H, Q, E, kac, bil = HR.KLIP[ad](); print(ad, f'{x[-1]:.3f} sn', 'uzanma', {a: v for a, v in kac.items() if v[0] > .004}, bil.get('not', '')); kutu[ad] = bil.get('kutu')
        for n, i in enumerate(np.linspace(0, len(x) - 1, N_).round().astype(int)):
            M = []
            for q in sk['joints']:
                m = np.eye(4)
                if q in dug: b = dug[q]; m[:3, :3] = qR(K.dunya(L, Q[i])[b]); m[:3, 3] = E[i][b]
                M.append(m)
            M = np.stack(M) @ IB; p = np.einsum('nk,nkij,nj->ni', WE, M[JO], V)[:, :3]; kz = E[i][0][2] if bil.get('kutu') else 0; p[:, 2] -= kz; p[:, 1] += bil.get('kenar', 0); a = f'{ad}|{n:02}'; out['g|' + a] = p.astype('f4'); ust.append(dict(a=a, t=float(x[i]), dur='', y=0, kok=[0, 0, kz], tas=0))
    out['bilgi'] = np.array(json.dumps(dict(kare=ust, silah={a: '' for a in sys.argv[2:]}, kutu=kutu))); os.makedirs(cik, exist_ok=True); np.savez(cik + '/kare.npz', **out)
if __name__ == '__main__': main()
