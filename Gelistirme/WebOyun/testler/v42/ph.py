import json,subprocess,sys
def g(u): return json.loads(subprocess.run(['curl','-s','-m','25',u],capture_output=True).stdout)
for a in sys.argv[1:]:
    d=g('https://api.polyhaven.com/files/'+a); r=[]
    for k in ('gltf','blend','fbx'):
        q=d.get(k,{}).get('1k',{}).get(k)
        if q: r.append(f"{k} {(q['size']+sum(i['size'] for i in q.get('include',{}).values()))/1e6:.0f}MB")
    print(a,' '.join(r))
