import json,sys,collections
d=json.load(open(sys.argv[1])); P=d['par']; kare=d['kare']
from collections import defaultdict
th=defaultdict(lambda:defaultdict(int))
for e in P:
    if e.get('name') in('FunctionCall','FireAnimationFrame','UpdateLayoutTree','Layout'): th[(e['pid'],e['tid'])][e['name']]+=1
ana=max(th,key=lambda k:th[k].get('FireAnimationFrame',0)); ev=[e for e in P if (e['pid'],e['tid'])==ana and e.get('ph')=='X']; ev.sort(key=lambda e:(e['ts'],-e.get('dur',0)))
oz=defaultdict(float); say=defaultdict(int); st=[]
def kapa(e): pass
for e in ev:
    while st and st[-1][0]<=e['ts']: st.pop()
    du=e.get('dur',0)
    if st: oz[st[-1][1]]-=du
    oz[e['name']]+=du; say[e['name']]+=1; st.append((e['ts']+du,e['name']))
top=sum(v for k,v in oz.items() if k not in('RunTask','ThreadControllerImpl::RunTask'))
print('kare',kare,'saniyede',round(kare/d['sure']*1000,1),d['bilgi'],'dom',d['dom']); print('ana iş parçacığı, kare başına ms (öz süre):')
for k,v in sorted(oz.items(),key=lambda x:-x[1])[:22]: print(f'  {v/1000/kare:7.3f}  {say[k]/kare:7.2f}/kare  {k}')
# JS profili
prof=[e for e in P if e.get('name') in('Profile','ProfileChunk') and e['pid']==ana[0]]
grp=defaultdict(list)
for e in prof: grp[e.get('id')].append(e)
en=None
kim={}
for e in prof:
    if e['name']=='Profile': kim[e.get('id')]=e['tid']
for i,L in grp.items():
    if kim.get(i)!=ana[1]: continue
    N={}; S=[]; T=[]
    for e in L:
        a=e['args']['data']; c=a.get('cpuProfile',{})
        for n in c.get('nodes',[]): N[n['id']]=n
        S+=c.get('samples',[]); T+=a.get('timeDeltas',[])
    if en is None or len(S)>len(en[1]): en=(N,S,T)
N,S,T=en; self_=defaultdict(float); tot=defaultdict(float)
par={}
for i,n in N.items():
    par[i]=n.get('parent')
def ad(n): c=n['callFrame']; return f"{c['functionName'] or '(isimsiz)'} {c.get('url','').split('/')[-1].split('?')[0]}:{c.get('lineNumber',0)+1}"
for s,t in zip(S,T):
    self_[ad(N[s])]+=t; g=set(); i=s
    while i is not None:
        a=ad(N[i]); 
        if a not in g: tot[a]+=t; g.add(a)
        i=par.get(i)
n=int(sys.argv[2]) if len(sys.argv)>2 else 40
print('JS öz süre, kare başına ms:'); 
for k,v in sorted(self_.items(),key=lambda x:-x[1])[:n]: print(f'  {v/1000/kare:7.3f}  {k}')
print('JS toplam (içindekilerle):')
for k,v in sorted(tot.items(),key=lambda x:-x[1])[:n]: print(f'  {v/1000/kare:7.3f}  {k}')
