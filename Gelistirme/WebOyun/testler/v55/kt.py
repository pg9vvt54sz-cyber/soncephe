import json,sys
T=json.load(open(sys.argv[1]))
for d in '0123':
    L=[(v[1],v[0],k) for k,v in T.items() if k[0]==d and not k.endswith(' yar')]; L.sort(reverse=True); t=sum(x[0] for x in L) or 1; print('LOD',d,'toplam',int(t)); print('  ',' | '.join(f'{k[2:]} n{n} {int(u)} ({u/t*100:.0f}%, {u/n:.0f})' for u,n,k in L[:16]))
