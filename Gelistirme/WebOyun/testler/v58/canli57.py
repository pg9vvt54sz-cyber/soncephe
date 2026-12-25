# canlı sitedeki kod dosyaları depodakiyle birebir mi (salt okunur): SITE=https://... python3 -I canli57.py <web klasörü>
import os,sys,hashlib,urllib.request,concurrent.futures as c
W=sys.argv[1]; S=os.environ['SITE'].rstrip('/')
L=[f for f in sorted(os.listdir(W)) if f.endswith(('.js','.css','.html','.json'))]+['harita/canakkale.json','lib/three.module.js']
L=[f for f in L if os.path.isfile(W+'/'+f)]
def b(f):
    try:
        with urllib.request.urlopen(S+'/'+f,timeout=25) as r: return f,r.read()==open(W+'/'+f,'rb').read()
    except Exception as e: return f,str(e)[:80]
with c.ThreadPoolExecutor(4) as x: R=list(x.map(b,L))
print(len(R),'dosya, aynı',sum(r is True for _,r in R)); print([q for q in R if q[1] is not True][:12])
