import json,subprocess,sys,os
C=os.path.dirname(os.path.abspath(__file__))+'/../indir/'
def g(u): return json.loads(subprocess.run(['curl','-s','-m','25',u],capture_output=True).stdout)
for a in sys.argv[1:]:
    d=g('https://api.polyhaven.com/files/'+a)
    for k,s in (('Diffuse','d'),('nor_gl','n')):
        q=d[k]['2k'].get('jpg') or d[k]['2k'].get('png'); o=f'{C}{a}_{s}2.'+q['url'].split('.')[-1]; subprocess.run(['curl','-s','-m','60','-o',o,q['url']]); print(o.split('/')[-1],os.path.getsize(o)//1024,flush=True)
