import json, os, glob, sys, numpy as np
from PIL import Image
PROC='/home/user/SonCephe/Assets/SonCephe/Art/Map/Textures'
os.chdir(sys.argv[1])
man=json.load(open('dokular.json',encoding='utf-8'))
def dikis(f):
    """kenar satır/sütun farkı, iç komşu farkların en büyüğüne oranı (<=1: kenar sıradan bir çizgi)"""
    a=np.asarray(Image.open(f).convert('RGB')).astype(np.float32); r=[]
    for ax in (0,1):
        d=np.abs(np.roll(a,-1,ax)-a).mean(axis=(1-ax,2))   # d[-1] = sarma kenarı
        r.append(d[-1]/max(d[:-1].max(),1e-3))
    return max(r)
bad=[]
for ad,e in man['unity'].items():
    b=Image.open(f'unity/{ad}_BaseColor.jpg'); n=Image.open(f'unity/{ad}_Normal.png'); m=Image.open(f'unity/{ad}_MetallicSmoothness.png')
    ok = b.size==(1024,1024) and b.mode=='RGB' and n.size==(1024,1024) and n.mode=='RGB' and m.mode=='RGBA' and m.size==(512,512)
    ma=np.asarray(m); rgbeq = bool((ma[...,0]==ma[...,1]).all() and (ma[...,1]==ma[...,2]).all())
    nm=np.asarray(n).reshape(-1,3).mean(0); d=dikis(f'unity/{ad}_BaseColor.jpg'); dn=dikis(f'unity/{ad}_Normal.png'); dm=dikis(f'unity/{ad}_MetallicSmoothness.png')
    ex=all(os.path.exists(os.path.join(PROC,x)) for x in e['dosyalar'])
    dr=max(abs(x-y) for x,y in zip(e['ort_renk_once'],e['ort_renk']))
    f = not (ok and rgbeq and ex and max(d,dn,dm)<=1.1 and nm[2]>200 and abs(nm[0]-127.5)<3 and abs(nm[1]-127.5)<3)
    if f: bad.append(ad)
    print(f"{ad:15s} {'!!' if f else 'ok'} dikis={d:.2f}/{dn:.2f}/{dm:.2f} nort={nm.round(0)} renkfark={dr} sm={e['ort_puruzsuzluk']} mt={e['ort_metal']}")
tot=sum(os.path.getsize(f) for f in glob.glob('web/*'))
print('WEB', len(man['web']), 'toplam bayt', tot, 'dosya', len(glob.glob('web/*')))
for ad,e in man['web'].items():
    b=Image.open(f'web/{ad}.jpg'); d=dikis(f'web/{ad}.jpg'); s=f"{ad:13s} {b.size} dikis={d:.2f}"; f = b.size!=(512,512) or d>1.1
    if len(e['dosyalar'])>1:
        n=Image.open(f'web/{ad}_n.jpg'); nm=np.asarray(n.convert('RGB')).reshape(-1,3).astype(float); dn=dikis(f'web/{ad}_n.jpg'); s+=f" | n {n.size} ort={nm.mean(0).round(0)} std={nm.std(0).round(1)} dikis={dn:.2f}"
        f = f or n.size!=(256,256) or dn>1.1 or abs(nm.mean(0)[0]-127.5)>3 or abs(nm.mean(0)[1]-127.5)>3
    if f: bad.append(ad)
    print(('!! ' if f else 'ok ')+s)
print('SORUNLU:', bad)
