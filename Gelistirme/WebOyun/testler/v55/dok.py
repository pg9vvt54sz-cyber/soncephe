import json,sys
R=json.load(open(sys.argv[1])); A={}; n=0
for ad in R:
    if len(sys.argv)>2 and sys.argv[2] not in ad: continue
    n+=1
    for k,(u,c) in R[ad][-1]['T'].items(): e=A.setdefault(k,[0,0]); e[0]+=u; e[1]+=c
for k,(u,c) in sorted(A.items(),key=lambda t:-t[1][0])[:int(sys.argv[3]) if len(sys.argv)>3 else 30]: print(u//n,round(c/n,1),k[:110])
