# Poly Haven dokuları (1K jpg): Diffuse, nor_gl, Rough
import json,subprocess,sys,os
C=os.path.dirname(os.path.abspath(__file__))+'/../indir/'; os.makedirs(C,exist_ok=True)
def g(u): return json.loads(subprocess.run(['curl','-s','-m','25',u],capture_output=True).stdout)
for a in sys.argv[1:]:
    d=g('https://api.polyhaven.com/files/'+a)
    for k,s in (('Diffuse','d'),('nor_gl','n'),('Displacement','h')):
        o=f'{C}{a}_{s}.'+('jpg' if s!='h' else 'png'); 
        if os.path.exists(o): continue
        q=d.get(k,{}).get('1k',{}); q=q.get('jpg') or q.get('png')
        if not q: print('yok',a,k); continue
        if q['url'].endswith('png') and s!='h': o=o[:-3]+'png'
        subprocess.run(['curl','-s','-m','60','-o',o,q['url']]); print(o.split('/')[-1],os.path.getsize(o)//1024,flush=True)
