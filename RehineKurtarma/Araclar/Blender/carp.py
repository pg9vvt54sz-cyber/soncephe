import pickle,struct,sys
D=pickle.load(open('sehir.pkl','rb')); W=__import__('os').environ.get('REHINE_DEPO','.')+'/RehineKurtarma/Assets/Rehine/Resources/'
import os; os.makedirs(W,exist_ok=True)
n=D['nokta']; import math
def pen(o):
    a=math.radians(o['yaw']); k=o['boy'][1]/2-.12; p=o['p']; return ([p[0]-math.sin(a)*k,p[1],p[2]-math.cos(a)*k],o['yaw']+180,3)
N=[(o['p'],o['yaw'],0) for o in D['oda']]+[pen(o) for o in D['oda']]+[(c[:3],c[3]+180,1) for c in n['cati']]+[(c[:3],0,2) for c in n['ates']]
T={}
def tur(t): 
    if isinstance(t,int): return t
    return T.setdefault(t,len(T))
b=struct.pack('<5i',0x31484552,len(D['kutu']),len(D['rampa']),len(D['yigin']),len(N))
for k in D['kutu']: b+=struct.pack('<7fB',*[float(x) for x in k[:7]],tur(k[7]))
for k in D['rampa']: b+=struct.pack('<7f',*[float(x) for x in k])
for k in D['yigin']: b+=struct.pack('<5f',*[float(x) for x in k])
for p,y,t in N: b+=struct.pack('<4fB',*[float(x) for x in p],float(y),t)
open(W+'Carpisma.bytes','wb').write(b); print(len(b),T,len(N),{k:len(v) for k,v in n.items()},D['oda'][0])
