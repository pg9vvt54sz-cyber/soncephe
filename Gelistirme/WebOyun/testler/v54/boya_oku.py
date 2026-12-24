import json,sys
from collections import defaultdict,Counter
d=json.load(open(sys.argv[1])); P=d['par']; sn=d['sure']/1000; ek=d['VW']*d['VH']
say=Counter(e.get('name') for e in P); print('kare/sn',round(d['kare']/sn,1),{k:round(say[k]/sn,1) for k in('Paint','RasterTask','Layout','UpdateLayoutTree','Commit','PrePaint')})
B=defaultdict(lambda:[0,0.])
for e in P:
    if e.get('name')=='Paint' and e.get('ph')=='X':
        a=e['args'].get('data',{}); q=a.get('clip') or [0]*8; w=abs(q[2]-q[0]); h=abs(q[5]-q[1]); k=(a.get('nodeName','?'),round(w),round(h)); B[k][0]+=1; B[k][1]+=w*h
print('boyamalar (sn başına, ekran katı alan):')
for k,v in sorted(B.items(),key=lambda x:-x[1][1])[:16]: print(f'  {v[0]/sn:6.1f}/sn  {v[1]/sn/ek:6.2f}  {k}')
r=[e for e in P if e.get('name')=='RasterTask' and e.get('ph')=='X']; print('raster ms/sn',round(sum(e.get('dur',0) for e in r)/1000/sn,1),'adet/sn',round(len(r)/sn,1))
I=defaultdict(int); Y={}
for e in P:
    n=e.get('name','')
    if 'InvalidationTracking' in n:
        a=e['args'].get('data',{}); st=a.get('stackTrace') or []; f=' < '.join(f"{s.get('functionName') or '·'}@{s.get('url','').split('/')[-1].split('?')[0]}:{s.get('lineNumber')}" for s in st[:2]); k=(n.replace('InvalidationTracking',''),a.get('nodeName','?')[:60],a.get('reason','')[:44],f); I[k]+=1
print('nedenler:')
for k,v in sorted(I.items(),key=lambda x:-x[1])[:46]: print(f'  {v/sn:6.1f}/sn  {" | ".join(k)}')
