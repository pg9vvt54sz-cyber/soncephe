# sonuc/<kar>_<tur>.json -> web/site/bicaktut.js
import json,os; from scipy.spatial.transform import Rotation as Ro; from kavra import *
q=lambda M:Ro.from_matrix(np.asarray(M)).as_quat(); E={}
for k in ('Erkek','Askim','Tererist','Can','Mert','Elif'):
    h=El(k,'Right')
    for n in ('komando','karambit','avci','kelebek','pala'):
        p=f'sonuc/i_{k}_{n}.json'
        if not os.path.exists(p): print('EKSİK',p); continue
        s=json.load(open(p))['R']; f=[]
        for b in range(1,16): par=0 if (b-1)%3==0 else b-1; f.append([round(float(v),3) for v in q(h.Q[par].T@np.array(s['X'][b-1])@h.Q[b])])
        E[f'{k}|{n}']={'R':{'p':[round(float(v),4) for v in s['p']],'q':[round(float(v),4) for v in q(np.array(s['R'])@h.Q[0])],'f':f}}
t='// ÜRETİLMİŞ DOSYA: her karakterin her bıçağı kavrayışı (bilek yeri ve 15 parmak kemiği), modellerin gerçek yüzeyinden hesaplandı.\n// Bıçak uzayı: +Z uç, +Y sırt, kabza ortası [0, .017, 0] (metre). Biçim tutus.js EL ile aynıdır.\nexport const TUT = '+json.dumps(E,separators=(',',':'))+';\n'
open('/tmp/claude-0/s/063057783081/scratchpad/web/site/bicaktut.js','w').write(t); print(len(E),len(t))
