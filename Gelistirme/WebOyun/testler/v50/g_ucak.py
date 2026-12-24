import re,sys
f=sys.argv[1];w=int(sys.argv[3]) if len(sys.argv)>3 else 160
s=open(f,encoding='utf8').read();ln=0
last=-1
for m in re.finditer(sys.argv[2],s):
    if m.start()<last: continue
    a=max(0,m.start()-w);b=min(len(s),m.end()+w);last=b
    print('@%d L%d: '%(m.start(),s.count('\n',0,m.start())+1)+s[a:b].replace('\n','⏎'));print()
