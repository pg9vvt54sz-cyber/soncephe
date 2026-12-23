import os
import json,hashlib,subprocess,concurrent.futures as c,urllib.parse as u
P=json.load(open('/tmp/claude-0/s/063057783081/scratchpad/v31/canli.json')); R=json.load(open('/home/user/soncephe/web/paket.json')); print('liste farkı',sum(P['dosyalar'].get(k,[0,0])[1]!=v[1] for k,v in R['dosyalar'].items()), len(P['dosyalar']))
def g(k):
    b=subprocess.run(['curl','-s','--max-time','40',os.environ['SITE']+'/'+u.quote(k)],capture_output=True).stdout; return k,hashlib.sha256(b).hexdigest().startswith(R['dosyalar'][k][1]),len(b)
L=[k for k in R['dosyalar'] if k.endswith(('.js','.css','.html','.json')) and '/' not in k]
with c.ThreadPoolExecutor(8) as e: X=list(e.map(g,L))
print('kod dosyası',len(X),'farklı',[x[::2] for x in X if not x[1]])
