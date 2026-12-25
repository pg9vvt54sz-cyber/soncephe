import re,sys
f,pats=sys.argv[1],sys.argv[2:]
s=open(f).read()
for p in pats:
    for m in list(re.finditer(p,s))[:6]:
        a,b=max(0,m.start()-250),min(len(s),m.end()+900); print('--',p,s.count('\n',0,m.start())+1,m.start()); print(s[a:b].replace('\n','⏎')[:1300])
