# Model boyutları (gerçek ilerleme çubuğu) ve ağır dosya özetleri (güncellemede yalnız değişen dosya yeniden iner)
import os,sys,json,hashlib
K=sys.argv[1]; IK=any(f.endswith('.glb') for f in os.listdir(K+'/mj')); UZ='.glb' if IK else '.json'  # ikili paket (v28/boyut/ikili_paket.sh) mj içine .glb koyar
b={f[:-len(UZ)]:os.path.getsize(f'{K}/mj/{f}') for f in sorted(os.listdir(K+'/mj')) if f.endswith(UZ) and f!='Zombi.json'}
D=[os.path.getsize(f'{k}/{f}') for d in ('s','img') for k,_,L in os.walk(f'{K}/{d}') for f in L]
s='// üretilir: boyut.py\nexport const BOYUT = '+json.dumps(b,separators=(',',':'))+', DIGER = '+str(sum(D)//max(1,len(D)))+", BICIM = '"+('glb' if IK else 'json')+"'; // DIGER: ses ve görsellerin ortalama boyu; BICIM: model dosyası türü (ikili.js)\n"
p=K+'/boyut.js'
if not os.path.exists(p) or open(p).read()!=s: open(p,'w').write(s)
a={}
for d in ('mj','s','img','harita'):
    for kok,_,L in sorted(os.walk(f'{K}/{d}')):
        for f in sorted(L):
            q=f'{kok}/{f}'
            if f=='Zombi.json': continue
            a[os.path.relpath(q,K)]=hashlib.sha1(open(q,'rb').read()).hexdigest()[:10]
json.dump(a,open(K+'/agir.json','w'),separators=(',',':')); print(len(b),'model',sum(b.values())//10**6,'MB;',len(a),'ağır dosya')
