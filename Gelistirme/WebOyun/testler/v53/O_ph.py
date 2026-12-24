# Poly Haven: hangi varlık kaç üçgen/MB
import json,subprocess,sys
def g(u): return json.loads(subprocess.run(['curl','-s','-m','25',u],capture_output=True).stdout)
A=g('https://api.polyhaven.com/assets?type=models')
for a in sys.argv[1:]:
    d=g('https://api.polyhaven.com/files/'+a); q=d.get('gltf',{}).get('1k',{}).get('gltf'); 
    m=A.get(a,{}); print(a,'poly',m.get('polycount'),'boy',m.get('dimensions'),'MB',round((q['size']+sum(i['size'] for i in q.get('include',{}).values()))/1e6,1) if q else None,'lod',m.get('lods'),flush=True)
