import json,hashlib,subprocess,sys,os
from concurrent.futures import ThreadPoolExecutor as T
import urllib.parse as u
S=os.environ['SITE']; W=sys.argv[1]
def al(k,h=False): return subprocess.run(['curl','-s','--max-time','30']+(['-I'] if h else [])+[S+'/'+u.quote(k)],capture_output=True).stdout
a=json.loads(al('paket.json'))['dosyalar']; b=json.load(open(W+'/paket.json'))['dosyalar']
print('liste aynı', a==b, len(a))
K=[k for k in b if k.endswith(('.js','.css','.html'))]+['s/ses.bin']
with T(8) as t: R=list(t.map(lambda k:(k,hashlib.sha256(al(k)).digest()==hashlib.sha256(open(W+'/'+k,'rb').read()).digest()),K))
print('kod dosyası',len(R),'farklı',[k for k,v in R if not v])
print(al('game.js',True).decode()[:600])
print(al('indir/surum.json').decode()[:300])
