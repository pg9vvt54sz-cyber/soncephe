from oku import *
for a in ['Elif','EskiCan']:
    j,D=glb(a); m=j['materials']; print(a,json.dumps(m)[:700]); 
    for i in range(len(j['textures'])): 
        r=resim(j,D,i); print(i,r.size,r.mode); r.convert('RGB').resize((500,500)).save(f'{G}t_{a}_{i}.png')
    for M in j['meshes']:
        p=M['primitives'][0]['attributes']; q=ac(j,D,p['POSITION']); print(M['name'],q.min(0).round(3),q.max(0).round(3),{k:(j['accessors'][v]['componentType'],j['accessors'][v].get('normalized')) for k,v in p.items()})
for a in ['Can','Ali','Askim','Ahu','Aysun','Kumru']:
    j,D=glb(a); b=j['materials'][0]['pbrMetallicRoughness'].get('baseColorTexture'); r=resim(j,D,b['index']); print(a,r.size); r.convert('RGB').resize((500,500)).save(f'{G}t_{a}.png')
k=Image.new('RGB',(2000,1500)); import glob
for i,f in enumerate(['Elif_0','Elif_1','EskiCan_0','EskiCan_1','Can','Ali','Askim','Ahu','Aysun','Kumru']):
    try: k.paste(Image.open(f'{G}t_{f}.png'),(i%4*500,i//4*500))
    except Exception as e: print(f,e)
k.save(G+'dokular.jpg',quality=85)
