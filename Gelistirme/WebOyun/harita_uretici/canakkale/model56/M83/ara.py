import sys,re,glob
# ara.py desen once sonra dosya...
d,o,s=re.compile(sys.argv[1]),int(sys.argv[2]),int(sys.argv[3])
for f in sys.argv[4:]:
    t=open(f,errors='ignore').read()
    for m in d.finditer(t):
        a=max(0,m.start()-o); print(f"## {f.split('/')[-1]}:{t.count(chr(10),0,m.start())+1}: ",t[a:m.end()+s].replace('\n','⏎'))
