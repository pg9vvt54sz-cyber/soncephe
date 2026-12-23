import sys,re
n=int(sys.argv[1]);pat=sys.argv[2]
for f in sys.argv[3:]:
    t=open(f,encoding='utf-8').read();last=-1
    for m in re.finditer(pat,t):
        if m.start()<last: continue
        a=max(0,m.start()-n);b=min(len(t),m.end()+n);last=b
        print(f"{f.split('/')[-1]}:{t.count(chr(10),0,m.start())+1}: …{t[a:b]}…".replace('\n','⏎'));print()
