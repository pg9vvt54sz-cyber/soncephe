import sys,re
f,pat,a,b=sys.argv[1],sys.argv[2],int(sys.argv[3]),int(sys.argv[4]); s=open(f).read()
for m in list(re.finditer(pat,s))[:int(sys.argv[5]) if len(sys.argv)>5 else 6]: print('##',s.count('\n',0,m.start())+1,s[max(0,m.start()-a):m.end()+b].replace('\n','⏎'))
