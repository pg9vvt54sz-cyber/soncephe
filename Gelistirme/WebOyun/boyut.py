# Model boyutları (gerçek ilerleme çubuğu) ve ağır dosya özetleri (güncellemede yalnız değişen dosya yeniden iner)
import os,sys,json,hashlib
K=sys.argv[1]; b={f[:-5]:os.path.getsize(f'{K}/mj/{f}') for f in sorted(os.listdir(K+'/mj')) if f.endswith('.json')}
s='// üretilir: boyut.py\nexport const BOYUT = '+json.dumps(b,separators=(',',':'))+';\n'
p=K+'/boyut.js'
if not os.path.exists(p) or open(p).read()!=s: open(p,'w').write(s)
a={}
for d in ('mj','s','img'):
    for f in sorted(os.listdir(f'{K}/{d}')):
        q=f'{K}/{d}/{f}'
        if os.path.isfile(q): a[f'{d}/{f}']=hashlib.sha1(open(q,'rb').read()).hexdigest()[:10]
json.dump(a,open(K+'/agir.json','w'),separators=(',',':')); print(len(b),'model',sum(b.values())//10**6,'MB;',len(a),'ağır dosya')
