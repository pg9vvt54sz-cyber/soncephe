import json,subprocess,sys,os
from concurrent.futures import ThreadPoolExecutor
K='/tmp/claude-0/s/063057783081/scratchpad/v42/model/'
def g(u): return json.loads(subprocess.run(['curl','-s','-m','25',u],capture_output=True).stdout)
def al(a):
    try:
        u,p=a; os.makedirs(os.path.dirname(p),exist_ok=True)
        if os.path.exists(p) and os.path.getsize(p)>0: return
        subprocess.run(['curl','-s','-f','-m','100','-o',p,u],check=True)
    except Exception as e: print('HATA',a[1].split('/')[-1],str(e)[:60])
L=[]
def model(n,r='1k'):
    q=g('https://api.polyhaven.com/files/'+n)['gltf'][r]['gltf']; L.append((q['url'],K+n+'/'+n+'.gltf'))
    for f,i in q['include'].items():
        assert '..' not in f; L.append((i['url'],K+n+'/'+f))
def doku(n,r='1k'):
    d=g('https://api.polyhaven.com/files/'+n)
    for k,ad in (('Diffuse','d'),('nor_gl','n'),('arm','a')):
        if k in d: q=d[k].get(r,{}).get('jpg'); q and L.append((q['url'],K+'doku/'+n+'_'+ad+'.jpg'))
with ThreadPoolExecutor(12) as e:
    for a in sys.argv[1:]:
        t,n=a.split(':'); e.submit(model if t=='m' else doku,n)
with ThreadPoolExecutor(10) as e: list(e.map(al,L))
print(len(L),'dosya')
